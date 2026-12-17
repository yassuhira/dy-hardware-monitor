using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Tests;

public class FrameStatsTests
{
    [Fact]
    public void SteadySixtyFps_ComputesStats()
    {
        var frames = Enumerable.Repeat(16.67, 120).ToList();
        var stats = FrameStats.FromFrameTimes(frames);
        Assert.NotNull(stats);
        Assert.Equal(60, stats!.Fps, precision: 0);
        Assert.Equal(60, stats.OnePercentLowFps, precision: 0);
    }

    [Fact]
    public void Stutters_DragOnePercentLowDown()
    {
        var frames = Enumerable.Repeat(16.67, 99).Append(100).ToList();
        var stats = FrameStats.FromFrameTimes(frames);
        Assert.NotNull(stats);
        Assert.True(stats!.OnePercentLowFps < 20);
        Assert.True(stats.Fps > 50);
    }

    [Fact]
    public void Parser_ReadsPresentMonV2Csv()
    {
        var parser = new PresentMonCsvParser();
        Assert.True(parser.TryParseHeader("Application,ProcessID,FrameTime,CPUFrameTime"));
        var frame = parser.TryParseLine("game.exe,1234,16.67,5.0");
        Assert.NotNull(frame);
        Assert.Equal("game.exe", frame!.Value.Application);
        Assert.Equal(16.67, frame.Value.FrameTimeMs, precision: 2);
    }

    [Fact]
    public void Parser_ReadsPresentMonV1Csv()
    {
        var parser = new PresentMonCsvParser();
        Assert.True(parser.TryParseHeader("Application,MsBetweenPresents,MsUntilDisplayed"));
        var frame = parser.TryParseLine("game.exe,8.33,10.0");
        Assert.NotNull(frame);
        Assert.Equal(8.33, frame!.Value.FrameTimeMs, precision: 2);
    }
}
