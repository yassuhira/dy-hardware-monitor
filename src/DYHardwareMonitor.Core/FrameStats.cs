namespace DYHardwareMonitor.Core;

public sealed record FrameStats(double Fps, double FrameTimeMs, double OnePercentLowFps)
{
    /// <summary>
    /// Calcula FPS, frametime médio e 1% low a partir dos tempos de quadro
    /// recentes. O 1% low é o FPS correspondente à média dos 1% piores
    /// quadros, o número que melhor representa as engasgadas.
    /// </summary>
    public static FrameStats? FromFrameTimes(IReadOnlyList<double> frameTimesMs)
    {
        var valid = frameTimesMs.Where(ms => ms > 0 && ms < 1000).ToList();
        if (valid.Count < 10)
        {
            return null;
        }

        var averageMs = valid.Average();
        var worstCount = Math.Max(1, (int)Math.Ceiling(valid.Count * 0.01));
        var worstAverageMs = valid.OrderByDescending(ms => ms).Take(worstCount).Average();

        return new FrameStats(
            Fps: 1000d / averageMs,
            FrameTimeMs: averageMs,
            OnePercentLowFps: 1000d / worstAverageMs);
    }
}

/// <summary>
/// Lê linhas CSV do PresentMon (v1 e v2): identifica as colunas pelo
/// cabeçalho e extrai aplicativo e tempo de quadro de cada linha.
/// </summary>
public sealed class PresentMonCsvParser
{
    private int _applicationIndex = -1;
    private int _frameTimeIndex = -1;

    public bool TryParseHeader(string line)
    {
        var columns = line.Split(',').Select(c => c.Trim()).ToList();
        _applicationIndex = columns.FindIndex(c =>
            c.Equals("Application", StringComparison.OrdinalIgnoreCase));
        _frameTimeIndex = columns.FindIndex(c =>
            c.Equals("FrameTime", StringComparison.OrdinalIgnoreCase)
            || c.Equals("MsBetweenPresents", StringComparison.OrdinalIgnoreCase)
            || c.Equals("msBetweenPresents", StringComparison.OrdinalIgnoreCase));
        return _applicationIndex >= 0 && _frameTimeIndex >= 0;
    }

    public (string Application, double FrameTimeMs)? TryParseLine(string line)
    {
        if (_applicationIndex < 0 || _frameTimeIndex < 0)
        {
            return null;
        }

        var columns = line.Split(',');
        if (columns.Length <= Math.Max(_applicationIndex, _frameTimeIndex))
        {
            return null;
        }

        var application = columns[_applicationIndex].Trim();
        if (application.Length == 0
            || !double.TryParse(
                columns[_frameTimeIndex].Trim(),
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture,
                out var frameTimeMs)
            || frameTimeMs <= 0
            || frameTimeMs >= 1000)
        {
            return null;
        }

        return (application, frameTimeMs);
    }
}
