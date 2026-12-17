using System.Globalization;

namespace DYHardwareMonitor.Core;

/// <summary>Formatação de métricas em pt-BR, com "N/D" para sensor ausente.</summary>
public static class MetricFormatter
{
    public const string Unavailable = "N/D";

    private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

    public static string Percent(double? value) =>
        value is { } v ? $"{v.ToString("0", PtBr)}%" : Unavailable;

    public static string Temperature(double? celsius) =>
        celsius is { } v ? $"{v.ToString("0", PtBr)}°C" : Unavailable;

    public static string Gigabytes(double? value, int decimals = 1) =>
        value is { } v ? $"{v.ToString($"F{decimals}", PtBr)} GB" : Unavailable;

    public static string UsedOfTotalGb(double? usedGb, double? totalGb, int decimals = 1)
    {
        if (usedGb is not { } used || totalGb is not { } total)
        {
            return Unavailable;
        }

        var format = $"F{decimals}";
        return $"{used.ToString(format, PtBr)}/{total.ToString("0", PtBr)} GB";
    }

    public static string MegabitsPerSecond(double? value) =>
        value is { } v
            ? $"{v.ToString(v >= 100 ? "0" : v >= 1 ? "0.0" : "0.00", PtBr)} Mbps"
            : Unavailable;

    public static string Ping(double? milliseconds) =>
        milliseconds is { } v ? $"{v.ToString("0", PtBr)} ms" : Unavailable;

    public static string StorageSummary(StorageVolume volume) =>
        $"{volume.Letter} {volume.UsedGb.ToString("0", PtBr)} de {volume.TotalGb.ToString("0", PtBr)} GB " +
        $"· {volume.UsedPercent.ToString("0", PtBr)}% · {volume.FreeGb.ToString("0", PtBr)} GB livres";
}
