using DYHardwareMonitor.Core;
using DYHardwareMonitor.Sensors;

namespace DYHardwareMonitor.Tests;

public class NetworkSpeedCalculatorTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 16, 20, 0, 0, TimeSpan.Zero);

    [Fact]
    public void FirstSample_ReturnsNullSpeed()
    {
        var calculator = new NetworkSpeedCalculator();

        var (download, upload) = calculator.Sample("eth0", 1_000_000, 500_000, Start);

        Assert.Null(download);
        Assert.Null(upload);
    }

    [Fact]
    public void SecondSample_CalculatesMegabitsPerSecond()
    {
        var calculator = new NetworkSpeedCalculator();
        calculator.Sample("eth0", 0, 0, Start);

        // 12,5 MB em 1 segundo = 100 Mbps; 1,25 MB = 10 Mbps.
        var (download, upload) = calculator.Sample(
            "eth0", 12_500_000, 1_250_000, Start.AddSeconds(1));

        Assert.Equal(100, download!.Value, precision: 1);
        Assert.Equal(10, upload!.Value, precision: 1);
    }

    [Fact]
    public void SessionTotals_AccumulateDeltas()
    {
        var calculator = new NetworkSpeedCalculator();
        calculator.Sample("eth0", 0, 0, Start);
        calculator.Sample("eth0", 1_073_741_824, 536_870_912, Start.AddSeconds(10));

        Assert.Equal(1, calculator.SessionDownloadedGb, precision: 2);
        Assert.Equal(0.5, calculator.SessionUploadedGb, precision: 2);
    }

    [Fact]
    public void InterfaceChange_ResetsBaselineWithoutNegativeSpeed()
    {
        var calculator = new NetworkSpeedCalculator();
        calculator.Sample("eth0", 10_000_000, 10_000_000, Start);

        var (download, upload) = calculator.Sample(
            "wifi", 100, 100, Start.AddSeconds(1));

        Assert.Null(download);
        Assert.Null(upload);
    }

    [Fact]
    public void CounterReset_ReturnsNullSpeed()
    {
        var calculator = new NetworkSpeedCalculator();
        calculator.Sample("eth0", 10_000_000, 10_000_000, Start);

        var (download, upload) = calculator.Sample(
            "eth0", 100, 100, Start.AddSeconds(1));

        Assert.Null(download);
        Assert.Null(upload);
    }

    [Fact]
    public void Formatter_FormatsNetworkValuesInPtBr()
    {
        Assert.Equal("85,0 Mbps", MetricFormatter.MegabitsPerSecond(85));
        Assert.Equal("120 Mbps", MetricFormatter.MegabitsPerSecond(120));
        Assert.Equal("0,04 Mbps", MetricFormatter.MegabitsPerSecond(0.04));
        Assert.Equal("N/D", MetricFormatter.MegabitsPerSecond(null));
        Assert.Equal("12 ms", MetricFormatter.Ping(12.4));
        Assert.Equal("N/D", MetricFormatter.Ping(null));
    }
}
