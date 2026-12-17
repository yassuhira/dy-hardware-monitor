using LibreHardwareMonitor.Hardware;

namespace DYHardwareMonitor.Sensors;

/// <summary>
/// Único ponto que toca a LibreHardwareMonitorLib. Fica isolado nesta
/// classe para a biblioteca de hardware só ser carregada no Windows, quando
/// estes métodos são chamados de fato.
/// </summary>
internal static class LibreHardwareReader
{
    public static object Open()
    {
        var computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
        };
        computer.Open();
        return computer;
    }

    public static IReadOnlyList<SensorReading> Read(object computerObject)
    {
        var computer = (Computer)computerObject;
        var readings = new List<SensorReading>();

        foreach (var hardware in computer.Hardware
                     .OrderBy(h => GpuPriority(h.HardwareType)))
        {
            Collect(hardware, readings);
        }

        return readings;
    }

    public static void Close(object? computerObject)
    {
        (computerObject as Computer)?.Close();
    }

    private static void Collect(IHardware hardware, List<SensorReading> readings)
    {
        hardware.Update();

        foreach (var sensor in hardware.Sensors)
        {
            readings.Add(new SensorReading(
                HardwareType: hardware.HardwareType.ToString(),
                Name: sensor.Name,
                HardwareName: hardware.Name,
                SensorType: sensor.SensorType.ToString(),
                Value: sensor.Value));
        }

        foreach (var subHardware in hardware.SubHardware)
        {
            Collect(subHardware, readings);
        }
    }

    /// <summary>GPU dedicada antes da integrada na escolha dos sensores.</summary>
    private static int GpuPriority(HardwareType type) => type switch
    {
        HardwareType.GpuNvidia => 0,
        HardwareType.GpuAmd => 0,
        HardwareType.GpuIntel => 1,
        _ => 2,
    };
}
