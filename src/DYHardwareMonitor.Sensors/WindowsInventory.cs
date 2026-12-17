using System.Diagnostics;
using System.Management;
using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Sensors;

/// <summary>
/// Dados reais do Windows para a Sprint 3: processos que mais consomem,
/// armazenamento por unidade e detecção das peças do PC via WMI/CIM.
/// Nunca lê números de série, UUIDs ou identificadores únicos.
/// </summary>
public sealed class WindowsInventory
{
    private readonly Dictionary<int, (string Name, TimeSpan CpuTime)> _previousCpu = new();
    private DateTimeOffset _previousSampleAt = DateTimeOffset.MinValue;

    public IReadOnlyList<ProcessUsage> ReadTopProcesses(int count = 5)
    {
        var now = DateTimeOffset.Now;
        var elapsed = (now - _previousSampleAt).TotalSeconds;
        var current = new Dictionary<int, (string Name, TimeSpan CpuTime)>();
        var grouped = new Dictionary<string, (double Cpu, double RamGb)>(StringComparer.OrdinalIgnoreCase);

        foreach (var process in Process.GetProcesses())
        {
            try
            {
                var name = process.ProcessName;
                if (name is "Idle" or "System")
                {
                    continue;
                }

                var cpuTime = process.TotalProcessorTime;
                current[process.Id] = (name, cpuTime);

                var cpuPercent = 0d;
                if (elapsed > 0.1
                    && _previousCpu.TryGetValue(process.Id, out var previous)
                    && previous.Name == name
                    && cpuTime >= previous.CpuTime)
                {
                    cpuPercent = (cpuTime - previous.CpuTime).TotalSeconds
                                 / elapsed
                                 / Environment.ProcessorCount
                                 * 100d;
                }

                var ramGb = process.WorkingSet64 / (1024d * 1024 * 1024);
                grouped.TryGetValue(name, out var total);
                grouped[name] = (total.Cpu + cpuPercent, total.RamGb + ramGb);
            }
            catch
            {
                // Processo encerrou ou sem permissão de leitura: ignora.
            }
            finally
            {
                process.Dispose();
            }
        }

        _previousCpu.Clear();
        foreach (var entry in current)
        {
            _previousCpu[entry.Key] = entry.Value;
        }

        _previousSampleAt = now;

        return grouped
            .Select(pair => new ProcessUsage(
                pair.Key,
                Math.Round(pair.Value.Cpu, 1),
                Math.Round(pair.Value.RamGb, 2)))
            .OrderByDescending(p => p.CpuPercent)
            .ThenByDescending(p => p.RamGb)
            .Take(count)
            .ToList();
    }

    public IReadOnlyList<StorageVolume> ReadStorageVolumes()
    {
        var volumes = new List<StorageVolume>();

        foreach (var drive in DriveInfo.GetDrives())
        {
            try
            {
                if (!drive.IsReady
                    || drive.DriveType is not (DriveType.Fixed or DriveType.Removable))
                {
                    continue;
                }

                var totalGb = drive.TotalSize / (1024d * 1024 * 1024);
                var freeGb = drive.AvailableFreeSpace / (1024d * 1024 * 1024);
                var label = string.IsNullOrWhiteSpace(drive.VolumeLabel)
                    ? drive.DriveType == DriveType.Removable ? "Removível" : "Disco local"
                    : drive.VolumeLabel;

                volumes.Add(new StorageVolume(
                    Letter: drive.Name.TrimEnd('\\'),
                    Label: label,
                    UsedGb: Math.Round(totalGb - freeGb, 1),
                    TotalGb: Math.Round(totalGb, 1)));
            }
            catch
            {
                // Unidade removida durante a leitura: ignora.
            }
        }

        return volumes.OrderBy(v => v.Letter).ToList();
    }

    /// <summary>
    /// Clock atual da CPU via WMI, usado quando o sensor de hardware não
    /// expõe clock (comum sem administrador). É o valor que o Windows
    /// reporta, atualizado a cada consulta.
    /// </summary>
    public double? ReadCpuClockMhz()
    {
        var processor = QueryFirst(
            "SELECT CurrentClockSpeed FROM Win32_Processor");
        var mhz = Number(processor, "CurrentClockSpeed");
        return mhz is > 0 ? mhz : null;
    }

    public PcSpecs ReadPcSpecs(double? vramTotalGb, string? gpuNameFromSensors)
    {
        var processor = QueryFirst("SELECT Name, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed FROM Win32_Processor");
        var graphics = QueryAll("SELECT Name, DriverVersion FROM Win32_VideoController")
            .OrderByDescending(row => IsDedicatedGpu(Text(row, "Name")) ? 1 : 0)
            .FirstOrDefault();
        var memoryModules = QueryAll("SELECT Capacity, Speed, SMBIOSMemoryType FROM Win32_PhysicalMemory");
        var board = QueryFirst("SELECT Manufacturer, Product FROM Win32_BaseBoard");

        var processorName = Clean(Text(processor, "Name")) ?? "Não detectado";
        var cores = Number(processor, "NumberOfCores");
        var threads = Number(processor, "NumberOfLogicalProcessors");
        var clockMhz = Number(processor, "MaxClockSpeed");
        var processorDetails = JoinDetails(
            cores is { } c ? $"{c:0} núcleos" : null,
            threads is { } t ? $"{t:0} threads" : null,
            clockMhz is { } mhz and > 0 ? $"até {mhz / 1000d:0.0} GHz".Replace('.', ',') : null);

        var graphicsName = Clean(gpuNameFromSensors)
                           ?? Clean(Text(graphics, "Name"))
                           ?? "Não detectada";
        var driver = Clean(Text(graphics, "DriverVersion"));
        var graphicsDetails = JoinDetails(
            vramTotalGb is { } vram ? $"{vram:0} GB de VRAM" : null,
            driver is not null ? $"driver {driver}" : null);

        var totalMemoryGb = memoryModules.Sum(row => Number(row, "Capacity") ?? 0)
                            / (1024d * 1024 * 1024);
        var memorySpeed = memoryModules
            .Select(row => Number(row, "Speed"))
            .FirstOrDefault(speed => speed is > 0);
        var memoryType = memoryModules
            .Select(row => MemoryTypeName(Number(row, "SMBIOSMemoryType")))
            .FirstOrDefault(type => type is not null);
        var memoryName = totalMemoryGb > 0
            ? $"{totalMemoryGb:0} GB{(memoryType is null ? string.Empty : $" {memoryType}")}"
            : "Não detectada";
        var memoryDetails = JoinDetails(
            memoryModules.Count > 0 ? $"{memoryModules.Count} módulo(s)" : null,
            memorySpeed is { } speed ? $"{speed:0} MT/s" : null);

        var boardName = JoinDetails(
            Clean(Text(board, "Manufacturer")),
            Clean(Text(board, "Product")));
        var storage = ReadStorageVolumes();
        var storageSummary = storage.Count == 0
            ? "Não detectado"
            : string.Join(" · ", storage.Select(v =>
                $"{v.Letter} {v.TotalGb:0} GB ({v.UsedPercent:0}% usado)"));

        return new PcSpecs(
            Processor: processorName,
            ProcessorDetails: processorDetails,
            GraphicsCard: graphicsName,
            GraphicsCardDetails: graphicsDetails,
            Memory: memoryName,
            MemoryDetails: memoryDetails,
            Motherboard: string.IsNullOrWhiteSpace(boardName) ? "Não detectada" : boardName,
            MotherboardDetails: "Detectada via Windows (WMI), sem número de série",
            StorageSummary: storageSummary);
    }

    private static bool IsDedicatedGpu(string? name) =>
        name is not null
        && (name.Contains("NVIDIA", StringComparison.OrdinalIgnoreCase)
            || name.Contains("GeForce", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Radeon", StringComparison.OrdinalIgnoreCase)
            || name.Contains("RTX", StringComparison.OrdinalIgnoreCase)
            || name.Contains("GTX", StringComparison.OrdinalIgnoreCase));

    private static string? MemoryTypeName(double? smbiosType) => smbiosType switch
    {
        20 => "DDR",
        21 => "DDR2",
        24 => "DDR3",
        26 => "DDR4",
        34 => "DDR5",
        _ => null,
    };

    private static Dictionary<string, object?>? QueryFirst(string query) =>
        QueryAll(query).FirstOrDefault();

    private static List<Dictionary<string, object?>> QueryAll(string query)
    {
        var rows = new List<Dictionary<string, object?>>();
        if (!OperatingSystem.IsWindows())
        {
            return rows;
        }

        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (var item in searcher.Get())
            {
                using var managementObject = (ManagementObject)item;
                var row = new Dictionary<string, object?>();
                foreach (var property in managementObject.Properties)
                {
                    row[property.Name] = property.Value;
                }

                rows.Add(row);
            }
        }
        catch
        {
            // WMI indisponível: a tela mostra "Não detectado", sem inventar.
        }

        return rows;
    }

    private static string? Text(Dictionary<string, object?>? row, string key) =>
        row is not null && row.TryGetValue(key, out var value)
            ? value?.ToString()
            : null;

    private static double? Number(Dictionary<string, object?>? row, string key)
    {
        if (row is null || !row.TryGetValue(key, out var value) || value is null)
        {
            return null;
        }

        try
        {
            return Convert.ToDouble(value);
        }
        catch
        {
            return null;
        }
    }

    private static string? Clean(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        return string.Join(' ', value.Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    private static string JoinDetails(params string?[] parts) =>
        string.Join(" · ", parts.Where(part => !string.IsNullOrWhiteSpace(part)));
}
