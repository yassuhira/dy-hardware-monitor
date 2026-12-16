using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Tests;

public class MetricFormatterTests
{
    [Fact]
    public void Percent_FormatsInPtBr()
    {
        Assert.Equal("42%", MetricFormatter.Percent(42.4));
    }

    [Fact]
    public void Percent_NullSensor_ShowsUnavailableNeverZero()
    {
        Assert.Equal("N/D", MetricFormatter.Percent(null));
        Assert.Equal("N/D", MetricFormatter.Temperature(null));
        Assert.Equal("N/D", MetricFormatter.UsedOfTotalGb(null, 16));
    }

    [Fact]
    public void Temperature_FormatsCelsius()
    {
        Assert.Equal("72°C", MetricFormatter.Temperature(72.4));
    }

    [Fact]
    public void UsedOfTotalGb_UsesCommaDecimalSeparator()
    {
        Assert.Equal("11,4/16 GB", MetricFormatter.UsedOfTotalGb(11.4, 16));
    }
}

public class AlertEvaluatorTests
{
    [Theory]
    [InlineData(60, AlertLevel.Normal)]
    [InlineData(85, AlertLevel.Attention)]
    [InlineData(95, AlertLevel.Critical)]
    public void TemperatureLevel_RespectsThresholds(double celsius, AlertLevel expected)
    {
        Assert.Equal(expected, AlertEvaluator.TemperatureLevel(celsius));
    }

    [Fact]
    public void TemperatureLevel_Null_IsUnavailable()
    {
        Assert.Equal(AlertLevel.Unavailable, AlertEvaluator.TemperatureLevel(null));
    }

    [Theory]
    [InlineData(66, AlertLevel.Normal)]
    [InlineData(87, AlertLevel.Attention)]
    [InlineData(96, AlertLevel.Critical)]
    public void StorageLevel_RespectsThresholds(double usedPercent, AlertLevel expected)
    {
        Assert.Equal(expected, AlertEvaluator.StorageLevel(usedPercent));
    }
}

public class HistoryBufferTests
{
    [Fact]
    public void Add_KeepsOnlyTheMostRecentSamples()
    {
        var buffer = new HistoryBuffer(capacity: 3);

        buffer.Add(1);
        buffer.Add(2);
        buffer.Add(3);
        buffer.Add(4);

        Assert.Equal(new[] { 2d, 3d, 4d }, buffer.Values);
        Assert.Equal(3, buffer.Average);
        Assert.Equal(4, buffer.Max);
    }

    [Fact]
    public void EmptyBuffer_HasNoAverageOrMax()
    {
        var buffer = new HistoryBuffer();

        Assert.Null(buffer.Average);
        Assert.Null(buffer.Max);
    }
}

public class StorageVolumeTests
{
    [Fact]
    public void UsedPercentAndFreeGb_AreCalculated()
    {
        var volume = new StorageVolume("C:", "SSD", UsedGb: 612, TotalGb: 931);

        Assert.Equal(319, volume.FreeGb);
        Assert.Equal(65.7, volume.UsedPercent, precision: 1);
        Assert.Equal(AlertLevel.Normal, volume.Level);
    }

    [Fact]
    public void NearlyFullVolume_IsAttention()
    {
        var volume = new StorageVolume("D:", "HDD", UsedGb: 1580, TotalGb: 1820);

        Assert.Equal(AlertLevel.Attention, volume.Level);
    }
}
