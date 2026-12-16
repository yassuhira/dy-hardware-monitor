using System.Text;

namespace DYHardwareMonitor.Core;

/// <summary>
/// Gera o texto de especificações para copiar/exportar.
/// Contém apenas modelo e características das peças: nenhum número de série,
/// UUID, nome de usuário ou nome do computador.
/// </summary>
public static class SpecsExporter
{
    public static string Format(PcSpecs specs, IReadOnlyList<StorageVolume> storage)
    {
        var builder = new StringBuilder();
        builder.AppendLine("Meu PC");
        builder.AppendLine($"Processador: {specs.Processor} ({specs.ProcessorDetails})");
        builder.AppendLine($"Placa de vídeo: {specs.GraphicsCard} ({specs.GraphicsCardDetails})");
        builder.AppendLine($"Memória RAM: {specs.Memory} ({specs.MemoryDetails})");
        builder.AppendLine($"Placa-mãe: {specs.Motherboard} ({specs.MotherboardDetails})");
        builder.AppendLine($"Armazenamento: {specs.StorageSummary}");

        foreach (var volume in storage)
        {
            builder.AppendLine($"  {MetricFormatter.StorageSummary(volume)}");
        }

        return builder.ToString().TrimEnd();
    }
}
