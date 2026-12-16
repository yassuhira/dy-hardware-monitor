using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Sensors;

/// <summary>
/// Fonte de dados SIMULADOS da Sprint 0, usada para validar estrutura e
/// visual antes dos sensores reais (Sprint 1). Todo snapshot sai marcado
/// com IsSimulated = true e a interface exibe o selo "SIMULADO".
/// Nenhum valor daqui representa hardware real.
/// </summary>
public sealed class MockSensorProvider : ISensorProvider
{
    private readonly Random _random;

    private double _cpuUsage = 42;
    private double _cpuTemperature = 61;
    private double _gpuUsage = 87;
    private double _gpuTemperature = 72;
    private double _vramUsedGb = 6.2;
    private double _ramUsedGb = 11.4;

    public MockSensorProvider(int? seed = null)
    {
        _random = seed is { } value ? new Random(value) : new Random();
    }

    public bool IsSimulated => true;

    public string StatusNotice => "Dados simulados (desenvolvimento)";

    public HardwareSnapshot ReadSnapshot()
    {
        _cpuUsage = Walk(_cpuUsage, target: 42, amplitude: 7, min: 4, max: 99);
        _cpuTemperature = Walk(_cpuTemperature, target: 61, amplitude: 2.4, min: 35, max: 105);
        _gpuUsage = Walk(_gpuUsage, target: 87, amplitude: 5, min: 2, max: 100);
        _gpuTemperature = Walk(_gpuTemperature, target: 72, amplitude: 2.2, min: 35, max: 110);
        _vramUsedGb = Walk(_vramUsedGb, target: 6.2, amplitude: 0.25, min: 0.5, max: 8);
        _ramUsedGb = Walk(_ramUsedGb, target: 11.4, amplitude: 0.4, min: 2, max: 15.8);

        return new HardwareSnapshot(
            Timestamp: DateTimeOffset.Now,
            CpuUsagePercent: _cpuUsage,
            CpuTemperatureCelsius: _cpuTemperature,
            GpuUsagePercent: _gpuUsage,
            GpuTemperatureCelsius: _gpuTemperature,
            VramUsedGb: _vramUsedGb,
            VramTotalGb: 8,
            RamUsedGb: _ramUsedGb,
            RamTotalGb: 16,
            IsSimulated: true,
            DownloadMbps: 82 + _random.NextDouble() * 18,
            UploadMbps: 11 + _random.NextDouble() * 4,
            PingMs: 11 + _random.NextDouble() * 5,
            SessionDownloadedGb: 1.24,
            SessionUploadedGb: 0.18,
            NetworkAdapterName: "Ethernet (simulado)");
    }

    public IReadOnlyList<ProcessUsage> ReadTopProcesses(int count = 5)
    {
        var processes = new List<ProcessUsage>
        {
            new("Jogo em execução (simulado)", Math.Round(_gpuUsage * 0.38), 3.8),
            new("Navegador (simulado)", 12, 2.1),
            new("Discord (simulado)", 5, 0.6),
            new("DY Hardware Monitor", 1, 0.1),
        };

        return processes
            .OrderByDescending(p => p.CpuPercent)
            .Take(Math.Max(0, count))
            .ToList();
    }

    public IReadOnlyList<StorageVolume> ReadStorageVolumes() =>
    [
        new StorageVolume("C:", "SSD NVMe 1 TB (simulado)", UsedGb: 612, TotalGb: 931),
        new StorageVolume("D:", "HDD 2 TB (simulado)", UsedGb: 1580, TotalGb: 1820),
    ];

    public PcSpecs ReadPcSpecs() => new(
        Processor: "AMD Ryzen 5 5600 (exemplo)",
        ProcessorDetails: "6 núcleos / 12 threads · clock base 3,5 GHz · cache 32 MB",
        GraphicsCard: "NVIDIA GeForce RTX 4060 (exemplo)",
        GraphicsCardDetails: "8 GB VRAM GDDR6 · principal · driver 566.36",
        Memory: "16 GB DDR4 3200 MT/s (exemplo)",
        MemoryDetails: "2x8 GB · dual channel · 2 de 4 slots ocupados",
        Motherboard: "ASUS TUF Gaming B550M-Plus (exemplo)",
        MotherboardDetails: "Chipset AMD B550 · BIOS 3607",
        StorageSummary: "SSD NVMe 1 TB + HDD 2 TB (exemplo)");

    private double Walk(double value, double target, double amplitude, double min, double max)
    {
        var next = value + (target - value) * 0.18 + (_random.NextDouble() - 0.5) * amplitude;
        return Math.Clamp(next, min, max);
    }
}
