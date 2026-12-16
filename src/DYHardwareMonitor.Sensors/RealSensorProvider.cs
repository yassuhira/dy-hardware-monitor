using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Principal;
using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Sensors;

/// <summary>
/// Sensores reais do computador (Sprint 1): uso e temperatura de CPU/GPU e
/// VRAM via LibreHardwareMonitorLib, RAM via API do Windows.
///
/// Processos, armazenamento e peças do PC continuam vindo do provedor de
/// exemplo, identificados como tal na interface, até a Sprint 3.
///
/// Sem permissão de administrador, alguns sensores de temperatura podem não
/// ser expostos: nesse caso a métrica fica nula ("N/D" na interface) e o
/// <see cref="StatusNotice"/> explica o motivo. Nenhum valor é inventado.
/// </summary>
public sealed class RealSensorProvider : ISensorProvider, IDisposable
{
    private readonly MockSensorProvider _examples = new();
    private readonly object _gate = new();
    private readonly NetworkSpeedCalculator _networkSpeed = new();
    private double? _pingMs;
    private DateTimeOffset _lastPingAt = DateTimeOffset.MinValue;
    private int _pingInFlight;
    private HardwareSnapshot? _cachedSnapshot;
    private DateTimeOffset _cachedAt = DateTimeOffset.MinValue;
    // object de propósito: o tipo Computer só é tocado no Windows, para a
    // biblioteca de hardware nem ser carregada em outros sistemas.
    private object? _computer;
    private bool _openFailed;
    private bool _disposed;

    public bool IsSimulated => false;

    public string StatusNotice => IsAdministrator()
        ? "Sensores reais · peças e processos ainda são exemplo"
        : "Sensores reais · execute como administrador se alguma temperatura aparecer como N/D";

    public HardwareSnapshot ReadSnapshot()
    {
        // Cache curto: a interface pode pedir com frequencia para manter a
        // fluidez, sem reler o hardware a cada pedido.
        if (_cachedSnapshot is not null
            && DateTimeOffset.Now - _cachedAt < TimeSpan.FromMilliseconds(300))
        {
            return _cachedSnapshot;
        }

        var readings = ReadAllSensors();
        var (ramUsedGb, ramTotalGb) = ReadRam();
        var network = ReadNetwork();
        EnsurePingUpdated();

        _cachedSnapshot = new HardwareSnapshot(
            Timestamp: DateTimeOffset.Now,
            CpuUsagePercent: SensorSelection.CpuUsagePercent(readings),
            CpuTemperatureCelsius: SensorSelection.CpuTemperatureCelsius(readings),
            GpuUsagePercent: SensorSelection.GpuUsagePercent(readings),
            GpuTemperatureCelsius: SensorSelection.GpuTemperatureCelsius(readings),
            VramUsedGb: SensorSelection.VramUsedGb(readings),
            VramTotalGb: SensorSelection.VramTotalGb(readings),
            RamUsedGb: ramUsedGb,
            RamTotalGb: ramTotalGb,
            IsSimulated: false,
            DownloadMbps: network.DownloadMbps,
            UploadMbps: network.UploadMbps,
            PingMs: _pingMs,
            SessionDownloadedGb: _networkSpeed.SessionDownloadedGb,
            SessionUploadedGb: _networkSpeed.SessionUploadedGb,
            NetworkAdapterName: network.AdapterName);
        _cachedAt = DateTimeOffset.Now;
        return _cachedSnapshot;
    }

    // Sprint 3 substitui estes três métodos por dados reais.
    public IReadOnlyList<ProcessUsage> ReadTopProcesses(int count = 5) =>
        _examples.ReadTopProcesses(count);

    public IReadOnlyList<StorageVolume> ReadStorageVolumes() =>
        _examples.ReadStorageVolumes();

    public PcSpecs ReadPcSpecs() => _examples.ReadPcSpecs();

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            try
            {
                LibreHardwareReader.Close(_computer);
            }
            catch
            {
                // Fechar a biblioteca nunca deve derrubar o aplicativo.
            }
        }
    }

    private IReadOnlyList<SensorReading> ReadAllSensors()
    {
        lock (_gate)
        {
            if (_disposed || _openFailed || !OperatingSystem.IsWindows())
            {
                return [];
            }

            try
            {
                _computer ??= LibreHardwareReader.Open();
                return LibreHardwareReader.Read(_computer);
            }
            catch
            {
                // Driver/biblioteca indisponível: métricas viram N/D e o
                // aplicativo continua funcionando com o que tiver (RAM).
                _openFailed = true;
                return [];
            }
        }
    }

    private (double? DownloadMbps, double? UploadMbps, string? AdapterName) ReadNetwork()
    {
        try
        {
            var adapter = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up
                            && n.NetworkInterfaceType != NetworkInterfaceType.Loopback
                            && n.NetworkInterfaceType != NetworkInterfaceType.Tunnel
                            && n.Supports(NetworkInterfaceComponent.IPv4)
                            && n.GetIPProperties().GatewayAddresses.Count > 0)
                .OrderByDescending(n => n.Speed)
                .FirstOrDefault();

            if (adapter is null)
            {
                return (null, null, null);
            }

            var statistics = adapter.GetIPStatistics();
            var (download, upload) = _networkSpeed.Sample(
                adapter.Id,
                statistics.BytesReceived,
                statistics.BytesSent,
                DateTimeOffset.Now);

            return (download, upload, adapter.Name);
        }
        catch
        {
            return (null, null, null);
        }
    }

    /// <summary>
    /// Ping de latência a cada 5 segundos, em segundo plano, para um
    /// resolvedor público. É a única medição que gera tráfego externo;
    /// a opção de desligar entra nas configurações (Sprint 4).
    /// </summary>
    private void EnsurePingUpdated()
    {
        if (DateTimeOffset.Now - _lastPingAt < TimeSpan.FromSeconds(5)
            || Interlocked.Exchange(ref _pingInFlight, 1) == 1)
        {
            return;
        }

        _lastPingAt = DateTimeOffset.Now;
        _ = Task.Run(() =>
        {
            try
            {
                using var ping = new Ping();
                var reply = ping.Send("1.1.1.1", timeout: 1000);
                _pingMs = reply.Status == IPStatus.Success
                    ? reply.RoundtripTime
                    : null;
            }
            catch
            {
                _pingMs = null;
            }
            finally
            {
                Interlocked.Exchange(ref _pingInFlight, 0);
            }
        });
    }

    private static (double? UsedGb, double? TotalGb) ReadRam()
    {
        if (!OperatingSystem.IsWindows())
        {
            return (null, null);
        }

        var status = new MemoryStatusEx
        {
            Length = (uint)Marshal.SizeOf<MemoryStatusEx>(),
        };

        if (!GlobalMemoryStatusEx(ref status) || status.TotalPhysical == 0)
        {
            return (null, null);
        }

        const double bytesPerGb = 1024d * 1024 * 1024;
        var totalGb = status.TotalPhysical / bytesPerGb;
        var usedGb = (status.TotalPhysical - status.AvailablePhysical) / bytesPerGb;
        return (usedGb, totalGb);
    }

    private static bool IsAdministrator()
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch
        {
            return false;
        }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}
