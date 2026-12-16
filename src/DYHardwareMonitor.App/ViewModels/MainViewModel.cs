using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.App.ViewModels;

/// <summary>
/// ViewModel da barra e do painel expandido.
/// Consome apenas snapshots do <see cref="ISensorProvider"/>; na Sprint 0 o
/// provedor é o mock e a interface exibe o selo "SIMULADO".
/// </summary>
public sealed class MainViewModel : INotifyPropertyChanged
{
    private static readonly Brush NormalBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x3D, 0xDC, 0x97)));
    private static readonly Brush AttentionBrush = Freeze(new SolidColorBrush(Color.FromRgb(0xFF, 0xB6, 0x48)));
    private static readonly Brush CriticalBrush = Freeze(new SolidColorBrush(Color.FromRgb(0xFF, 0x5D, 0x6C)));
    private static readonly Brush UnavailableBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x9F, 0xB0, 0xC3)));

    private readonly ISensorProvider _provider;
    private readonly DispatcherTimer _timer;
    private readonly HistoryBuffer _cpuHistory = new();
    private readonly HistoryBuffer _gpuHistory = new();
    private readonly HistoryBuffer _ramHistory = new();
    private readonly HistoryBuffer _gpuTemperatureHistory = new();

    private bool _isExpanded = true;
    private bool _isMonitorTab = true;
    private string _feedbackText = string.Empty;

    public MainViewModel(ISensorProvider provider)
    {
        _provider = provider;
        Specs = provider.ReadPcSpecs();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) => _ = UpdateAsync();

        _ = UpdateAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsSimulated => _provider.IsSimulated;

    public string BadgeText => IsSimulated ? "SIMULADO" : "SENSORES REAIS";

    public string StatusNotice => _provider.StatusNotice;

    public PcSpecs Specs { get; }

    public ObservableCollection<ProcessUsage> Processes { get; } = [];

    public ObservableCollection<StorageVolume> StorageVolumes { get; } = [];

    public bool IsExpanded
    {
        get => _isExpanded;
        private set
        {
            if (SetField(ref _isExpanded, value))
            {
                OnPropertyChanged(nameof(PanelVisibility));
                OnPropertyChanged(nameof(ExpandButtonText));
            }
        }
    }

    public Visibility PanelVisibility => IsExpanded ? Visibility.Visible : Visibility.Collapsed;

    public string ExpandButtonText => IsExpanded ? "Recolher" : "Expandir";

    public Visibility MonitorVisibility => _isMonitorTab ? Visibility.Visible : Visibility.Collapsed;

    public Visibility PcVisibility => _isMonitorTab ? Visibility.Collapsed : Visibility.Visible;

    public string FeedbackText
    {
        get => _feedbackText;
        set => SetField(ref _feedbackText, value);
    }

    public string CpuUsageText { get; private set; } = MetricFormatter.Unavailable;
    public string CpuTemperatureText { get; private set; } = MetricFormatter.Unavailable;
    public string GpuUsageText { get; private set; } = MetricFormatter.Unavailable;
    public string GpuTemperatureText { get; private set; } = MetricFormatter.Unavailable;
    public string VramText { get; private set; } = MetricFormatter.Unavailable;
    public string RamPercentText { get; private set; } = MetricFormatter.Unavailable;
    public string RamGbText { get; private set; } = MetricFormatter.Unavailable;

    public Brush CpuTemperatureBrush { get; private set; } = UnavailableBrush;
    public Brush GpuTemperatureBrush { get; private set; } = UnavailableBrush;
    public Brush StatusBrush { get; private set; } = UnavailableBrush;

    public PointCollection SparkCpu { get; private set; } = [];
    public PointCollection SparkGpu { get; private set; } = [];
    public PointCollection SparkRam { get; private set; } = [];
    public PointCollection SparkGpuTemperature { get; private set; } = [];

    public void Start() => _timer.Start();

    public void ToggleExpanded() => IsExpanded = !IsExpanded;

    public void ShowMonitorTab() => SetTab(isMonitorTab: true);

    public void ShowPcTab() => SetTab(isMonitorTab: false);

    public string BuildSpecsText() =>
        SpecsExporter.Format(Specs, _provider.ReadStorageVolumes());

    private void SetTab(bool isMonitorTab)
    {
        _isMonitorTab = isMonitorTab;
        OnPropertyChanged(nameof(MonitorVisibility));
        OnPropertyChanged(nameof(PcVisibility));
    }

    private bool _updating;

    private async Task UpdateAsync()
    {
        if (_updating)
        {
            return;
        }

        _updating = true;
        try
        {
            // Coleta fora da thread de UI: ler sensores nunca pode travar
            // a barra nem o painel.
            var (snapshot, processes, storage) = await Task.Run(() =>
                (_provider.ReadSnapshot(),
                 _provider.ReadTopProcesses(),
                 _provider.ReadStorageVolumes()));

            ApplySnapshot(snapshot, processes, storage);
        }
        finally
        {
            _updating = false;
        }
    }

    private void ApplySnapshot(
        HardwareSnapshot snapshot,
        IReadOnlyList<ProcessUsage> processes,
        IReadOnlyList<StorageVolume> storage)
    {

        CpuUsageText = MetricFormatter.Percent(snapshot.CpuUsagePercent);
        CpuTemperatureText = MetricFormatter.Temperature(snapshot.CpuTemperatureCelsius);
        GpuUsageText = MetricFormatter.Percent(snapshot.GpuUsagePercent);
        GpuTemperatureText = MetricFormatter.Temperature(snapshot.GpuTemperatureCelsius);
        VramText = MetricFormatter.UsedOfTotalGb(snapshot.VramUsedGb, snapshot.VramTotalGb);
        RamPercentText = MetricFormatter.Percent(snapshot.RamUsagePercent);
        RamGbText = MetricFormatter.UsedOfTotalGb(snapshot.RamUsedGb, snapshot.RamTotalGb);

        var cpuLevel = AlertEvaluator.TemperatureLevel(snapshot.CpuTemperatureCelsius);
        var gpuLevel = AlertEvaluator.TemperatureLevel(snapshot.GpuTemperatureCelsius);
        CpuTemperatureBrush = BrushFor(cpuLevel);
        GpuTemperatureBrush = BrushFor(gpuLevel);
        StatusBrush = BrushFor(Worst(cpuLevel, gpuLevel));

        AddIfPresent(_cpuHistory, snapshot.CpuUsagePercent);
        AddIfPresent(_gpuHistory, snapshot.GpuUsagePercent);
        AddIfPresent(_ramHistory, snapshot.RamUsagePercent);
        AddIfPresent(_gpuTemperatureHistory, snapshot.GpuTemperatureCelsius);

        SparkCpu = ToPoints(_cpuHistory, min: 0, max: 100);
        SparkGpu = ToPoints(_gpuHistory, min: 0, max: 100);
        SparkRam = ToPoints(_ramHistory, min: 0, max: 100);
        SparkGpuTemperature = ToPoints(_gpuTemperatureHistory, min: 40, max: 105);

        ReplaceAll(Processes, processes);
        ReplaceAll(StorageVolumes, storage);

        OnPropertyChanged(string.Empty);
    }

    private static void AddIfPresent(HistoryBuffer buffer, double? value)
    {
        if (value is { } present)
        {
            buffer.Add(present);
        }
    }

    private static PointCollection ToPoints(HistoryBuffer buffer, double min, double max)
    {
        const double width = 220;
        const double height = 40;
        var values = buffer.Values.ToList();
        var points = new PointCollection();

        for (var i = 0; i < values.Count; i++)
        {
            var x = values.Count <= 1 ? 0 : i / (double)(values.Count - 1) * width;
            var ratio = Math.Clamp((values[i] - min) / (max - min), 0, 1);
            var y = height - 3 - ratio * (height - 6);
            points.Add(new Point(x, y));
        }

        points.Freeze();
        return points;
    }

    private static void ReplaceAll<T>(ObservableCollection<T> target, IReadOnlyList<T> source)
    {
        target.Clear();
        foreach (var item in source)
        {
            target.Add(item);
        }
    }

    private static AlertLevel Worst(AlertLevel first, AlertLevel second) =>
        (AlertLevel)Math.Max((int)first, (int)second);

    private static Brush BrushFor(AlertLevel level) => level switch
    {
        AlertLevel.Normal => NormalBrush,
        AlertLevel.Attention => AttentionBrush,
        AlertLevel.Critical => CriticalBrush,
        _ => UnavailableBrush,
    };

    private static Brush Freeze(Brush brush)
    {
        brush.Freeze();
        return brush;
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged(string? propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
