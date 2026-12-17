using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Principal;
using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Sensors;

/// <summary>
/// Sensores reais do computador: uso e temperatura de CPU/GPU e VRAM via
/// LibreHardwareMonitorLib, RAM e rede via APIs do Windows, processos,
/// armazenamento e peças do PC reais (Sprint 3).
///
/// Sem permissão de administrador, alguns sensores de temperatura podem não
/// ser expostos: nesse caso a métrica fica nula ("N/D" na interface) e o
/// <see cref="StatusNotice"/> explica o motivo. Nenhum valor é inventado.
/// </summary>
public sealed class RealSensorProvider : ISensorProvider, IDisposable
{
    private readonly WindowsInventory _inventory = new();
    private readonly PresentMonFpsService _fps = new();
    private PcSpecs? _cachedSpecs;
    private double? _wmiCpuClockMhz;
    private DateTimeOffset _wmiCpuClockAt = DateTimeOffset.MinValue;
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

    /// <summary>Desligar o ping elimina o único tráfego externo do app.</summary>
    public bool PingEnabled { get; set; } = true;

    public string StatusNotice => IsAdministrator()
        ? "Sensores reais"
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
        var (frameStats, fpsApp) = _fps.Current();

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
            NetworkAdapterName: network.AdapterName,
            Fps: frameStats?.Fps,
            FrameTimeMs: frameStats?.FrameTimeMs,
            OnePercentLowFps: frameStats?.OnePercentLowFps,
            FpsApplication: fpsApp,
            CpuClockMhz: SensorSelection.CpuClockMhz(readings) ?? ReadWmiCpuClock(),
            GpuClockMhz: SensorSelection.GpuClockMhz(readings),
            CpuPowerWatts: SensorSelection.CpuPowerWatts(readings),
            GpuPowerWatts: SensorSelection.GpuPowerWatts(readings),
            FanRpm: SensorSelection.FanRpm(readings));
        _cachedAt = DateTimeOffset.Now;
        return _cachedSnapshot;
    }

    private double? ReadWmiCpuClock()
    {
        if (DateTimeOffset.Now - _wmiCpuClockAt > TimeSpan.FromSeconds(2))
        {
            _wmiCpuClockAt = DateTimeOffset.Now;
            _wmiCpuClockMhz = _inventory.ReadCpuClockMhz();
        }

        return _wmiCpuClockMhz;
    }

    public IReadOnlyList<ProcessUsage> ReadTopProcesses(int count = 5) =>
        _inventory.ReadTopProcesses(count);

    public IReadOnlyList<StorageVolume> ReadStorageVolumes() =>
        _inventory.ReadStorageVolumes();

    public PcSpecs ReadPcSpecs()
    {
        if (_cachedSpecs is not null)
        {
            return _cachedSpecs;
        }

        var readings = ReadAllSensors();
        var gpuName = readings
            .Where(r => r.HardwareType.StartsWith("Gpu", StringComparison.OrdinalIgnoreCase)
                        && !string.IsNullOrWhiteSpace(r.HardwareName))
            .OrderBy(r => r.HardwareType.Contains("Intel", StringComparison.OrdinalIgnoreCase) ? 1 : 0)
            .Select(r => r.HardwareName)
            .FirstOrDefault();

        _cachedSpecs = _inventory.ReadPcSpecs(
            SensorSelection.VramTotalGb(readings),
            gpuName);
        return _cachedSpecs;
    }

    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _fps.Dispose();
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
        if (!PingEnabled)
        {
            _pingMs = null;
            return;
        }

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
