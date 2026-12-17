namespace DYHardwareMonitor.Core;

public sealed record AlertEvent(DateTimeOffset At, string Message, AlertLevel Level)
{
    public string DisplayText => $"{At:HH:mm} · {Message}";
}

/// <summary>
/// Alertas com histerese e espera: um alerta só dispara ao cruzar o limite,
/// só rearme depois de cair abaixo do limite menos a histerese, e não
/// repete a mesma métrica dentro do período de espera. Evita a tela
/// piscando alerta quando o valor oscila em volta do limite.
/// </summary>
public sealed class AlertTracker
{
    private sealed class MetricState
    {
        public bool Active;
        public DateTimeOffset LastFiredAt = DateTimeOffset.MinValue;
    }

    private readonly Dictionary<string, MetricState> _states = new();
    private readonly List<AlertEvent> _history = [];
    private readonly TimeSpan _cooldown;
    private readonly double _hysteresis;

    public AlertTracker(TimeSpan? cooldown = null, double hysteresis = 5)
    {
        _cooldown = cooldown ?? TimeSpan.FromMinutes(5);
        _hysteresis = hysteresis;
    }

    public IReadOnlyList<AlertEvent> History => _history;

    public AlertEvent? Evaluate(
        string metric,
        double? value,
        double attentionLimit,
        double criticalLimit,
        string unit,
        DateTimeOffset now)
    {
        if (value is not { } current)
        {
            return null;
        }

        var state = _states.TryGetValue(metric, out var existing)
            ? existing
            : _states[metric] = new MetricState();

        if (state.Active && current < attentionLimit - _hysteresis)
        {
            state.Active = false;
        }

        if (current < attentionLimit || state.Active)
        {
            return null;
        }

        if (now - state.LastFiredAt < _cooldown)
        {
            state.Active = true;
            return null;
        }

        state.Active = true;
        state.LastFiredAt = now;

        var level = current >= criticalLimit ? AlertLevel.Critical : AlertLevel.Attention;
        var label = level == AlertLevel.Critical ? "crítico" : "atenção";
        var alert = new AlertEvent(
            now,
            $"{metric} em {current:0}{unit} ({label})",
            level);

        _history.Insert(0, alert);
        if (_history.Count > 10)
        {
            _history.RemoveAt(_history.Count - 1);
        }

        return alert;
    }
}
