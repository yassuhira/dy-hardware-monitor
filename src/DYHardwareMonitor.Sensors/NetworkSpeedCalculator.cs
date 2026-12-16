namespace DYHardwareMonitor.Sensors;

/// <summary>
/// Calcula velocidade de rede a partir dos contadores acumulados de bytes
/// da interface. Trata troca de interface e reinício de contador sem gerar
/// velocidade negativa ou absurda.
/// </summary>
public sealed class NetworkSpeedCalculator
{
    private string? _interfaceId;
    private long _lastReceivedBytes;
    private long _lastSentBytes;
    private DateTimeOffset _lastSampleAt = DateTimeOffset.MinValue;
    private long _sessionReceivedBytes;
    private long _sessionSentBytes;

    public double SessionDownloadedGb => _sessionReceivedBytes / (1024d * 1024 * 1024);

    public double SessionUploadedGb => _sessionSentBytes / (1024d * 1024 * 1024);

    /// <returns>
    /// Download e upload em Mbps, ou nulos na primeira amostra e quando o
    /// contador reinicia ou a interface muda.
    /// </returns>
    public (double? DownloadMbps, double? UploadMbps) Sample(
        string interfaceId,
        long receivedBytes,
        long sentBytes,
        DateTimeOffset now)
    {
        var sameInterface = _interfaceId == interfaceId;
        var elapsedSeconds = (now - _lastSampleAt).TotalSeconds;

        double? downloadMbps = null;
        double? uploadMbps = null;

        if (sameInterface && elapsedSeconds > 0
            && receivedBytes >= _lastReceivedBytes
            && sentBytes >= _lastSentBytes)
        {
            var receivedDelta = receivedBytes - _lastReceivedBytes;
            var sentDelta = sentBytes - _lastSentBytes;

            _sessionReceivedBytes += receivedDelta;
            _sessionSentBytes += sentDelta;

            downloadMbps = receivedDelta * 8d / elapsedSeconds / 1_000_000d;
            uploadMbps = sentDelta * 8d / elapsedSeconds / 1_000_000d;
        }

        _interfaceId = interfaceId;
        _lastReceivedBytes = receivedBytes;
        _lastSentBytes = sentBytes;
        _lastSampleAt = now;

        return (downloadMbps, uploadMbps);
    }
}
