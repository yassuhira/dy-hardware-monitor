namespace DYHardwareMonitor.Core;

/// <summary>Estado de uma métrica para exibição e alertas.</summary>
public enum AlertLevel
{
    Unavailable,
    Normal,
    Attention,
    Critical,
}

/// <summary>
/// Fotografia consolidada das métricas em um instante.
/// Valor nulo significa sensor indisponível e deve ser exibido como "N/D",
/// nunca como zero.
/// </summary>
public sealed record HardwareSnapshot(
    DateTimeOffset Timestamp,
    double? CpuUsagePercent,
    double? CpuTemperatureCelsius,
    double? GpuUsagePercent,
    double? GpuTemperatureCelsius,
    double? VramUsedGb,
    double? VramTotalGb,
    double? RamUsedGb,
    double? RamTotalGb,
    bool IsSimulated,
    double? DownloadMbps = null,
    double? UploadMbps = null,
    double? PingMs = null,
    double SessionDownloadedGb = 0,
    double SessionUploadedGb = 0,
    string? NetworkAdapterName = null,
    double? Fps = null,
    double? FrameTimeMs = null,
    double? OnePercentLowFps = null,
    string? FpsApplication = null,
    double? CpuClockMhz = null,
    double? GpuClockMhz = null,
    double? CpuPowerWatts = null,
    double? GpuPowerWatts = null,
    double? FanRpm = null)
{
    public double? RamUsagePercent =>
        RamUsedGb is { } used && RamTotalGb is { } total && total > 0
            ? used / total * 100.0
            : null;
}

public sealed record ProcessUsage(string Name, double CpuPercent, double RamGb)
{
    public string UsageText =>
        $"{MetricFormatter.Percent(CpuPercent)} CPU · {MetricFormatter.Gigabytes(RamGb)}";
}

public sealed record StorageVolume(string Letter, string Label, double UsedGb, double TotalGb)
{
    public double FreeGb => Math.Max(0, TotalGb - UsedGb);

    public double UsedPercent => TotalGb > 0 ? UsedGb / TotalGb * 100.0 : 0;

    public AlertLevel Level => AlertEvaluator.StorageLevel(UsedPercent);

    public string SummaryText => MetricFormatter.StorageSummary(this);

    public string FreeText => $"{MetricFormatter.Gigabytes(FreeGb, decimals: 0)} livres";
}

/// <summary>
/// Peças detectadas do computador. Por privacidade, este modelo não possui
/// nenhum campo de número de série ou identificador único de hardware.
/// </summary>
public sealed record PcSpecs(
    string Processor,
    string ProcessorDetails,
    string GraphicsCard,
    string GraphicsCardDetails,
    string Memory,
    string MemoryDetails,
    string Motherboard,
    string MotherboardDetails,
    string StorageSummary);
