using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Tests;

public class AlertTrackerTests
{
    private static readonly DateTimeOffset Start = new(2026, 12, 16, 22, 0, 0, TimeSpan.Zero);

    [Fact]
    public void CrossingLimit_FiresOnceUntilRearmedByHysteresis()
    {
        var tracker = new AlertTracker();

        Assert.NotNull(tracker.Evaluate("GPU", 86, 85, 95, " °C", Start));
        // Oscilando em volta do limite não dispara de novo.
        Assert.Null(tracker.Evaluate("GPU", 84, 85, 95, " °C", Start.AddMinutes(1)));
        Assert.Null(tracker.Evaluate("GPU", 87, 85, 95, " °C", Start.AddMinutes(2)));
        // Cai abaixo de 80 (limite - histerese): rearme.
        Assert.Null(tracker.Evaluate("GPU", 79, 85, 95, " °C", Start.AddMinutes(3)));
        // Mas o período de espera de 5 minutos ainda segura a repetição.
        Assert.Null(tracker.Evaluate("GPU", 88, 85, 95, " °C", Start.AddMinutes(4)));
        Assert.Null(tracker.Evaluate("GPU", 70, 85, 95, " °C", Start.AddMinutes(5)));
        Assert.NotNull(tracker.Evaluate("GPU", 96, 85, 95, " °C", Start.AddMinutes(6)));
        Assert.Equal(AlertLevel.Critical, tracker.History[0].Level);
        Assert.Equal(2, tracker.History.Count);
    }

    [Fact]
    public void MissingValue_NeverFires()
    {
        var tracker = new AlertTracker();
        Assert.Null(tracker.Evaluate("CPU", null, 85, 95, " °C", Start));
        Assert.Empty(tracker.History);
    }
}
