namespace DYHardwareMonitor.Core;

/// <summary>
/// Fonte de métricas e inventário de hardware.
/// A interface consome apenas snapshots e modelos do Core; ela nunca lê
/// sensores diretamente. Isso permite trocar a implementação (mock na
/// Sprint 0, sensores reais a partir da Sprint 1) sem tocar na UI.
/// </summary>
public interface ISensorProvider
{
    /// <summary>True quando os dados são simulados (desenvolvimento/testes).</summary>
    bool IsSimulated { get; }

    HardwareSnapshot ReadSnapshot();

    IReadOnlyList<ProcessUsage> ReadTopProcesses(int count = 5);

    IReadOnlyList<StorageVolume> ReadStorageVolumes();

    PcSpecs ReadPcSpecs();
}
