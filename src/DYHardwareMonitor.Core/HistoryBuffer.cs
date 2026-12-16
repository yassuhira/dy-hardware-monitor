namespace DYHardwareMonitor.Core;

/// <summary>
/// Histórico circular das últimas amostras de uma métrica.
/// Com coleta de 1 segundo e capacidade 60, representa os últimos 60 segundos
/// exibidos nos mini-gráficos do painel expandido.
/// </summary>
public sealed class HistoryBuffer
{
    private readonly Queue<double> _values = new();

    public HistoryBuffer(int capacity = 60)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "A capacidade deve ser positiva.");
        }

        Capacity = capacity;
    }

    public int Capacity { get; }

    public IReadOnlyCollection<double> Values => _values;

    public void Add(double value)
    {
        _values.Enqueue(value);
        while (_values.Count > Capacity)
        {
            _values.Dequeue();
        }
    }

    public double? Average => _values.Count == 0 ? null : _values.Average();

    public double? Max => _values.Count == 0 ? null : _values.Max();
}
