using DYHardwareMonitor.Sensors;

namespace DYHardwareMonitor.Tests;

public class SensorSelectionTests
{
    [Fact]
    public void CpuUsage_PrefersCpuTotal()
    {
        var readings = new[]
        {
            new SensorReading("Cpu", "CPU Core #1", "Load", 90),
            new SensorReading("Cpu", "CPU Total", "Load", 42),
        };

        Assert.Equal(42, SensorSelection.CpuUsagePercent(readings));
    }

    [Fact]
    public void CpuUsage_WithoutTotal_AveragesCores()
    {
        var readings = new[]
        {
            new SensorReading("Cpu", "CPU Core #1", "Load", 40),
            new SensorReading("Cpu", "CPU Core #2", "Load", 60),
        };

        Assert.Equal(50, SensorSelection.CpuUsagePercent(readings));
    }

    [Fact]
    public void CpuTemperature_PrefersPackageOverCores()
    {
        var readings = new[]
        {
            new SensorReading("Cpu", "CPU Core #1", "Temperature", 70),
            new SensorReading("Cpu", "CPU Package", "Temperature", 61),
        };

        Assert.Equal(61, SensorSelection.CpuTemperatureCelsius(readings));
    }

    [Fact]
    public void CpuTemperature_AmdTctlTdie_IsRecognized()
    {
        var readings = new[]
        {
            new SensorReading("Cpu", "Core (Tctl/Tdie)", "Temperature", 63),
        };

        Assert.Equal(63, SensorSelection.CpuTemperatureCelsius(readings));
    }

    [Fact]
    public void GpuMetrics_UseCoreLoadAndTemperature()
    {
        var readings = new[]
        {
            new SensorReading("GpuNvidia", "GPU Memory Controller", "Load", 30),
            new SensorReading("GpuNvidia", "GPU Core", "Load", 87),
            new SensorReading("GpuNvidia", "GPU Hot Spot", "Temperature", 84),
            new SensorReading("GpuNvidia", "GPU Core", "Temperature", 72),
        };

        Assert.Equal(87, SensorSelection.GpuUsagePercent(readings));
        Assert.Equal(72, SensorSelection.GpuTemperatureCelsius(readings));
    }

    [Fact]
    public void GpuUsage_PrefersD3d3dToMatchTaskManager()
    {
        // Caso real da demo: GPU Core marcava 30% enquanto o Gerenciador de
        // Tarefas mostrava 15% no motor 3D da mesma placa.
        var readings = new[]
        {
            new SensorReading("GpuNvidia", "GPU Core", "Load", 30),
            new SensorReading("GpuNvidia", "D3D 3D", "Load", 15),
        };

        Assert.Equal(15, SensorSelection.GpuUsagePercent(readings));
    }

    [Fact]
    public void Vram_ConvertsMegabytesToGigabytes()
    {
        var readings = new[]
        {
            new SensorReading("GpuNvidia", "GPU Memory Used", "SmallData", 6348.8),
            new SensorReading("GpuNvidia", "GPU Memory Total", "SmallData", 8192),
        };

        Assert.Equal(6.2, SensorSelection.VramUsedGb(readings)!.Value, precision: 1);
        Assert.Equal(8, SensorSelection.VramTotalGb(readings)!.Value, precision: 1);
    }

    [Fact]
    public void MissingSensor_ReturnsNullNeverZero()
    {
        var readings = Array.Empty<SensorReading>();

        Assert.Null(SensorSelection.CpuUsagePercent(readings));
        Assert.Null(SensorSelection.CpuTemperatureCelsius(readings));
        Assert.Null(SensorSelection.GpuUsagePercent(readings));
        Assert.Null(SensorSelection.GpuTemperatureCelsius(readings));
        Assert.Null(SensorSelection.VramUsedGb(readings));
        Assert.Null(SensorSelection.VramTotalGb(readings));
    }

    [Fact]
    public void NullSensorValue_IsIgnored()
    {
        var readings = new[]
        {
            new SensorReading("Cpu", "CPU Package", "Temperature", null),
        };

        Assert.Null(SensorSelection.CpuTemperatureCelsius(readings));
    }

    [Fact]
    public void ClocksPowerAndFan_AreSelected()
    {
        var readings = new[]
        {
            new SensorReading("Cpu", "CPU Core #1", "Clock", 4200),
            new SensorReading("Cpu", "CPU Core #2", "Clock", 4000),
            new SensorReading("Cpu", "Bus Speed", "Clock", 100),
            new SensorReading("Cpu", "CPU Package", "Power", 65),
            new SensorReading("GpuNvidia", "GPU Core", "Clock", 1830),
            new SensorReading("GpuNvidia", "GPU Package", "Power", 120),
            new SensorReading("GpuNvidia", "GPU Fan", "Fan", 1450),
            new SensorReading("Motherboard", "Fan #1", "Fan", 900),
        };

        Assert.Equal(4100, SensorSelection.CpuClockMhz(readings));
        Assert.Equal(1830, SensorSelection.GpuClockMhz(readings));
        Assert.Equal(65, SensorSelection.CpuPowerWatts(readings));
        Assert.Equal(120, SensorSelection.GpuPowerWatts(readings));
        Assert.Equal(1450, SensorSelection.FanRpm(readings));
    }
}
