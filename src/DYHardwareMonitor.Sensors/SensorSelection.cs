namespace DYHardwareMonitor.Sensors;

/// <summary>Leitura bruta de um sensor, desacoplada da biblioteca de hardware.</summary>
public sealed record SensorReading(
    string HardwareType,
    string Name,
    string SensorType,
    double? Value,
    string HardwareName = "");

/// <summary>
/// Escolhe, entre os sensores expostos pelo hardware, os que representam
/// cada métrica da barra. Nomes variam por fabricante (Intel, AMD, NVIDIA),
/// então a seleção usa prioridades e nunca inventa valor: sem sensor
/// correspondente, o resultado é nulo e a interface mostra "N/D".
/// </summary>
public static class SensorSelection
{
    public static double? CpuUsagePercent(IReadOnlyList<SensorReading> readings)
    {
        var total = Find(readings, IsCpu, "Load", "CPU Total");
        if (total is not null)
        {
            return total;
        }

        var cores = readings
            .Where(r => IsCpu(r) && r.SensorType == "Load" && r.Value is not null
                        && r.Name.StartsWith("CPU Core", StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Value!.Value)
            .ToList();

        return cores.Count > 0 ? cores.Average() : null;
    }

    public static double? CpuTemperatureCelsius(IReadOnlyList<SensorReading> readings) =>
        Find(readings, IsCpu, "Temperature",
            "CPU Package",
            "Core (Tctl/Tdie)",
            "CPU Core",
            "Core Max",
            "Core Average")
        ?? First(readings, IsCpu, "Temperature");

    public static double? GpuUsagePercent(IReadOnlyList<SensorReading> readings) =>
        // "D3D 3D" primeiro para acompanhar o Gerenciador de Tarefas do
        // Windows, que mostra o motor 3D. O sensor "GPU Core" da NVIDIA
        // mede a utilizacao geral do chip e costuma marcar mais alto
        // (exemplo real: 30% no GPU Core contra 15% no motor 3D).
        Find(readings, IsGpu, "Load", "D3D 3D", "GPU Core", "GPU Total")
        ?? First(readings, IsGpu, "Load");

    public static double? GpuTemperatureCelsius(IReadOnlyList<SensorReading> readings) =>
        Find(readings, IsGpu, "Temperature", "GPU Core", "GPU")
        ?? First(readings, IsGpu, "Temperature");

    /// <summary>VRAM usada em GB. A biblioteca expõe memória de GPU em MB.</summary>
    public static double? VramUsedGb(IReadOnlyList<SensorReading> readings) =>
        MegabytesToGigabytes(
            Find(readings, IsGpu, "SmallData", "GPU Memory Used")
            ?? Find(readings, IsGpu, "Data", "GPU Memory Used"));

    /// <summary>VRAM total em GB. A biblioteca expõe memória de GPU em MB.</summary>
    public static double? VramTotalGb(IReadOnlyList<SensorReading> readings) =>
        MegabytesToGigabytes(
            Find(readings, IsGpu, "SmallData", "GPU Memory Total")
            ?? Find(readings, IsGpu, "Data", "GPU Memory Total"));

    /// <summary>Clock médio dos núcleos da CPU, em MHz.</summary>
    public static double? CpuClockMhz(IReadOnlyList<SensorReading> readings)
    {
        var cores = readings
            .Where(r => IsCpu(r) && r.SensorType == "Clock" && r.Value is > 0
                        && r.Name.StartsWith("CPU Core", StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Value!.Value)
            .ToList();
        if (cores.Count > 0)
        {
            return cores.Average();
        }

        var others = readings
            .Where(r => IsCpu(r) && r.SensorType == "Clock" && r.Value is > 200
                        && !r.Name.Contains("Bus", StringComparison.OrdinalIgnoreCase))
            .Select(r => r.Value!.Value)
            .ToList();
        return others.Count > 0 ? others.Average() : null;
    }

    public static double? GpuClockMhz(IReadOnlyList<SensorReading> readings) =>
        Find(readings, IsGpu, "Clock", "GPU Core", "GPU Shader", "GPU")
        ?? First(readings, IsGpu, "Clock");

    public static double? CpuPowerWatts(IReadOnlyList<SensorReading> readings) =>
        Find(readings, IsCpu, "Power", "CPU Package", "Package", "CPU PPT", "CPU Cores")
        ?? First(readings, IsCpu, "Power");

    public static double? GpuPowerWatts(IReadOnlyList<SensorReading> readings) =>
        Find(readings, IsGpu, "Power", "GPU Package", "GPU Total", "GPU Power", "GPU")
        ?? First(readings, IsGpu, "Power");

    /// <summary>Maior rotação de ventoinha exposta, em RPM.</summary>
    public static double? FanRpm(IReadOnlyList<SensorReading> readings)
    {
        var fans = readings
            .Where(r => r.SensorType == "Fan" && r.Value is > 0)
            .Select(r => r.Value!.Value)
            .ToList();
        return fans.Count > 0 ? fans.Max() : null;
    }

    private static double? MegabytesToGigabytes(double? megabytes) =>
        megabytes is { } value ? value / 1024.0 : null;

    private static bool IsCpu(SensorReading reading) =>
        reading.HardwareType == "Cpu";

    private static bool IsGpu(SensorReading reading) =>
        reading.HardwareType.StartsWith("Gpu", StringComparison.OrdinalIgnoreCase);

    private static double? Find(
        IReadOnlyList<SensorReading> readings,
        Func<SensorReading, bool> hardware,
        string sensorType,
        params string[] preferredNames)
    {
        foreach (var name in preferredNames)
        {
            var match = readings.FirstOrDefault(r =>
                hardware(r)
                && r.SensorType == sensorType
                && r.Value is not null
                && string.Equals(r.Name, name, StringComparison.OrdinalIgnoreCase));

            if (match is not null)
            {
                return match.Value;
            }
        }

        return null;
    }

    private static double? First(
        IReadOnlyList<SensorReading> readings,
        Func<SensorReading, bool> hardware,
        string sensorType) =>
        readings.FirstOrDefault(r =>
            hardware(r) && r.SensorType == sensorType && r.Value is not null)?.Value;
}
