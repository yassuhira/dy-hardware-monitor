namespace DYHardwareMonitor.Core;

/// <summary>
/// Regras de estado/alerta. Limites padrão do PRD; a configuração pelo
/// usuário e a histerese/cooldown entram na Sprint 3.
/// </summary>
public static class AlertEvaluator
{
    public const double TemperatureAttentionCelsius = 85;
    public const double TemperatureCriticalCelsius = 95;
    public const double StorageAttentionPercent = 85;
    public const double StorageCriticalPercent = 95;
    public const double RamAttentionPercent = 90;

    public static AlertLevel TemperatureLevel(
        double? celsius,
        double attention = TemperatureAttentionCelsius,
        double critical = TemperatureCriticalCelsius)
    {
        if (celsius is not { } value)
        {
            return AlertLevel.Unavailable;
        }

        if (value >= critical)
        {
            return AlertLevel.Critical;
        }

        return value >= attention ? AlertLevel.Attention : AlertLevel.Normal;
    }

    public static AlertLevel StorageLevel(
        double usedPercent,
        double attention = StorageAttentionPercent,
        double critical = StorageCriticalPercent)
    {
        if (usedPercent >= critical)
        {
            return AlertLevel.Critical;
        }

        return usedPercent >= attention ? AlertLevel.Attention : AlertLevel.Normal;
    }

    public static AlertLevel RamLevel(double? usedPercent)
    {
        if (usedPercent is not { } value)
        {
            return AlertLevel.Unavailable;
        }

        return value >= RamAttentionPercent ? AlertLevel.Attention : AlertLevel.Normal;
    }
}
