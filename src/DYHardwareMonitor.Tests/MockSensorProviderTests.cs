using DYHardwareMonitor.Core;
using DYHardwareMonitor.Sensors;

namespace DYHardwareMonitor.Tests;

public class MockSensorProviderTests
{
    [Fact]
    public void Snapshot_IsExplicitlyMarkedAsSimulated()
    {
        var provider = new MockSensorProvider(seed: 42);

        var snapshot = provider.ReadSnapshot();

        Assert.True(provider.IsSimulated);
        Assert.True(snapshot.IsSimulated);
    }

    [Fact]
    public void Snapshot_ValuesStayInPlausibleRanges()
    {
        var provider = new MockSensorProvider(seed: 42);

        for (var i = 0; i < 200; i++)
        {
            var snapshot = provider.ReadSnapshot();

            Assert.InRange(snapshot.CpuUsagePercent!.Value, 0, 100);
            Assert.InRange(snapshot.GpuUsagePercent!.Value, 0, 100);
            Assert.InRange(snapshot.CpuTemperatureCelsius!.Value, 0, 120);
            Assert.InRange(snapshot.GpuTemperatureCelsius!.Value, 0, 120);
            Assert.InRange(snapshot.RamUsagePercent!.Value, 0, 100);
        }
    }

    [Fact]
    public void SpecsExport_ContainsPartsAndNoSerialNumber()
    {
        var provider = new MockSensorProvider(seed: 42);

        var text = SpecsExporter.Format(provider.ReadPcSpecs(), provider.ReadStorageVolumes());

        Assert.Contains("Processador:", text);
        Assert.Contains("Placa de vídeo:", text);
        Assert.Contains("Memória RAM:", text);
        Assert.Contains("Placa-mãe:", text);
        Assert.Contains("Armazenamento:", text);
        Assert.DoesNotContain("serial", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("UUID", text, StringComparison.OrdinalIgnoreCase);
    }
}
