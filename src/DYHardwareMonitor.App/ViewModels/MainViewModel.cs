using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.App.ViewModels;

/// <summary>
/// ViewModel da barra e do painel expandido.
/// Consome apenas snapshots do <see cref="ISensorProvider"/>.
/// Fluidez: os sensores sao coletados a cada 750 ms e os valores exibidos
/// sao interpolados a cada 50 ms em direcao a leitura mais recente, para a
/// barra se mover de forma suave sem ficar frenetica.
/// </summary>
public sealed class MainViewModel : INotifyPropertyChanged
{
    private static readonly Brush NormalBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x3D, 0xDC, 0x97)));
    private static readonly Brush AttentionBrush = Freeze(new SolidColorBrush(Color.FromRgb(0xFF, 0xB6, 0x48)));
    private static readonly Brush CriticalBrush = Freeze(new SolidColorBrush(Color.FromRgb(0xFF, 0x5D, 0x6C)));
    private static readonly Brush UnavailableBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x9F, 0xB0, 0xC3)));

    private readonly ISensorProvider _provider;
    private readonly DispatcherTimer _timer;
    // Coleta a cada 750 ms: 80 amostras = 60 segundos de historico.
    private readonly HistoryBuffer _cpuHistory = new(capacity: 80);
    private readonly HistoryBuffer _gpuHistory = new(capacity: 80);
    private readonly HistoryBuffer _ramHistory = new(capacity: 80);
    private readonly HistoryBuffer _gpuTemperatureHistory = new(capacity: 80);

    private DateTimeOffset _lastCollect = DateTimeOffset.MinValue;
    private HardwareSnapshot? _target;
    private double? _dispCpuUsage;
    private double? _dispCpuTemperature;
    private double? _dispGpuUsage;
    private double? _dispGpuTemperature;
    private double? _dispVramUsedGb;
    private double? _dispRamUsedGb;
    private double? _dispDownloadMbps;
    private double? _dispUploadMbps;

    private bool _isExpanded = true;
    private bool _isClickThrough;
    private string _activeTab = "monitor";

    public int CollectionIntervalMs { get; set; } = 750;
    private string _feedbackText = string.Empty;

    public MainViewModel(ISensorProvider provider)
    {
        _provider = provider;
        Specs = provider.ReadPcSpecs();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) };
        _timer.Tick += (_, _) => OnTick();

        _ = UpdateAsync();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsSimulated => _provider.IsSimulated;

    public string BadgeText => IsSimulated ? "SIMULADO" : "SENSORES REAIS";

    public string StatusNotice => _provider.StatusNotice;

    public PcSpecs Specs { get; }

    public ObservableCollection<ProcessUsage> Processes { get; } = [];

    public ObservableCollection<StorageVolume> StorageVolumes { get; } = [];

    private readonly AlertTracker _alertTracker = new();

    public ObservableCollection<string> AlertHistory { get; } = [];

    public string AlertsTitle => AlertHistory.Count == 0
        ? "ALERTAS · NENHUM RECENTE"
        : "ALERTAS RECENTES";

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

    public bool IsClickThrough
    {
        get => _isClickThrough;
        set
        {
            if (SetField(ref _isClickThrough, value))
            {
                OnPropertyChanged(nameof(ClickThroughButtonText));
                OnPropertyChanged(nameof(ClickThroughToolTip));
            }
        }
    }

    public string ClickThroughButtonText => IsClickThrough ? "🔒" : "🔓";

    public string ClickThroughToolTip => IsClickThrough
        ? "Clique atravessa a barra; clique no cadeado para destravar"
        : "Travar: clique atravessa a barra";

    public string ExpandButtonText => IsExpanded ? "⤡" : "⛶";

    public string ExpandButtonToolTip =>
        IsExpanded ? "Recolher para a barra" : "Abrir visualização completa";

    public Visibility MonitorVisibility => _activeTab == "monitor" ? Visibility.Visible : Visibility.Collapsed;

    public Visibility SettingsVisibility => _activeTab == "settings" ? Visibility.Visible : Visibility.Collapsed;

    public Visibility PcVisibility => _activeTab == "pc" ? Visibility.Visible : Visibility.Collapsed;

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
    public string NetworkBarText { get; private set; } = MetricFormatter.Unavailable;
    public string DownloadText { get; private set; } = MetricFormatter.Unavailable;
    public string UploadText { get; private set; } = MetricFormatter.Unavailable;
    public string PingText { get; private set; } = MetricFormatter.Unavailable;
    public string NetworkSessionText { get; private set; } = string.Empty;
    public string NetworkAdapterText { get; private set; } = string.Empty;
    public string FpsText { get; private set; } = MetricFormatter.Unavailable;
    public string FrameTimeText { get; private set; } = MetricFormatter.Unavailable;
    public string OnePercentLowText { get; private set; } = MetricFormatter.Unavailable;
    public string CpuClockText { get; private set; } = MetricFormatter.Unavailable;
    public string GpuClockText { get; private set; } = MetricFormatter.Unavailable;
    public string CpuPowerText { get; private set; } = MetricFormatter.Unavailable;
    public string GpuPowerText { get; private set; } = MetricFormatter.Unavailable;
    public string FanText { get; private set; } = MetricFormatter.Unavailable;
    public string FpsApplicationText { get; private set; } =
        "Sem leitura: baixe o PresentMon com scripts\baixar-presentmon.ps1 e abra um jogo.";

    public Brush CpuTemperatureBrush { get; private set; } = UnavailableBrush;
    public Brush GpuTemperatureBrush { get; private set; } = UnavailableBrush;
    public Brush StatusBrush { get; private set; } = UnavailableBrush;

    public PointCollection SparkCpu { get; private set; } = [];
    public PointCollection SparkGpu { get; private set; } = [];
    public PointCollection SparkRam { get; private set; } = [];
    public PointCollection SparkGpuTemperature { get; private set; } = [];

    public void Start() => _timer.Start();

    /// <summary>Coleta imediata, usada ao voltar de suspensão.</summary>
    public void RefreshNow() => _ = UpdateAsync();

    public void ToggleExpanded() => IsExpanded = !IsExpanded;

    public void ShowMonitorTab() => SetTab("monitor");

    public void ShowPcTab() => SetTab("pc");

    public void ShowSettingsTab() => SetTab("settings");

    public string BuildSpecsText() =>
        SpecsExporter.Format(Specs, _provider.ReadStorageVolumes());

    private void SetTab(string tab)
    {
        _activeTab = tab;
        OnPropertyChanged(nameof(MonitorVisibility));
        OnPropertyChanged(nameof(PcVisibility));
        OnPropertyChanged(nameof(SettingsVisibility));
    }

    private bool _updating;

    private void OnTick()
    {
        if (DateTimeOffset.Now - _lastCollect >= TimeSpan.FromMilliseconds(CollectionIntervalMs))
        {
            _lastCollect = DateTimeOffset.Now;
            _ = UpdateAsync();
        }

        InterpolateAndFormat();
    }

    private void InterpolateAndFormat()
    {
        if (_target is null)
        {
            return;
        }

        _dispCpuUsage = Smooth(_dispCpuUsage, _target.CpuUsagePercent);
        _dispCpuTemperature = Smooth(_dispCpuTemperature, _target.CpuTemperatureCelsius);
        _dispGpuUsage = Smooth(_dispGpuUsage, _target.GpuUsagePercent);
        _dispGpuTemperature = Smooth(_dispGpuTemperature, _target.GpuTemperatureCelsius);
        _dispVramUsedGb = Smooth(_dispVramUsedGb, _target.VramUsedGb);
        _dispRamUsedGb = Smooth(_dispRamUsedGb, _target.RamUsedGb);
        // Rede sem interpolação: velocidade muda em rajadas e suavizar
        // fazia o número atrasar em relação ao Gerenciador de Tarefas.
        _dispDownloadMbps = _target.DownloadMbps;
        _dispUploadMbps = _target.UploadMbps;

        FormatDisplayed();
        OnPropertyChanged(string.Empty);
    }

    private static string FormatMbpsNumber(double? value) =>
        value is { } v
            ? v.ToString(v >= 100 ? "0" : v >= 1 ? "0.0" : "0.00", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))
            : MetricFormatter.Unavailable;

    private static double? Smooth(double? displayed, double? target)
    {
        if (target is null)
        {
            return null;
        }

        if (displayed is null)
        {
            return target;
        }

        var next = displayed.Value + (target.Value - displayed.Value) * 0.12;
        return Math.Abs(target.Value - next) < 0.05 ? target : next;
    }

    private void FormatDisplayed()
    {
        if (_target is null)
        {
            return;
        }

        CpuUsageText = MetricFormatter.Percent(_dispCpuUsage);
        CpuTemperatureText = MetricFormatter.Temperature(_dispCpuTemperature);
        GpuUsageText = MetricFormatter.Percent(_dispGpuUsage);
        GpuTemperatureText = MetricFormatter.Temperature(_dispGpuTemperature);
        VramText = MetricFormatter.UsedOfTotalGb(_dispVramUsedGb, _target.VramTotalGb);

        var ramPercent = _dispRamUsedGb is { } used && _target.RamTotalGb is { } total && total > 0
            ? used / total * 100.0
            : (double?)null;
        RamPercentText = MetricFormatter.Percent(ramPercent);
        RamGbText = MetricFormatter.UsedOfTotalGb(_dispRamUsedGb, _target.RamTotalGb);

        DownloadText = MetricFormatter.MegabitsPerSecond(_dispDownloadMbps);
        UploadText = MetricFormatter.MegabitsPerSecond(_dispUploadMbps);
        NetworkBarText = _dispDownloadMbps is null && _dispUploadMbps is null
            ? MetricFormatter.Unavailable
            : $"↓ {FormatMbpsNumber(_dispDownloadMbps)}  ↑ {FormatMbpsNumber(_dispUploadMbps)} Mbps";
        PingText = MetricFormatter.Ping(_target.PingMs);
        FpsText = _target.Fps is { } fps ? $"{fps:0}" : MetricFormatter.Unavailable;
        var ptBr = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
        CpuClockText = _target.CpuClockMhz is { } cpuMhz
            ? $"{(cpuMhz / 1000d).ToString("0.00", ptBr)} GHz"
            : MetricFormatter.Unavailable;
        GpuClockText = _target.GpuClockMhz is { } gpuMhz
            ? $"{gpuMhz.ToString("0", ptBr)} MHz"
            : MetricFormatter.Unavailable;
        CpuPowerText = _target.CpuPowerWatts is { } cpuW
            ? $"{cpuW.ToString("0", ptBr)} W"
            : MetricFormatter.Unavailable;
        GpuPowerText = _target.GpuPowerWatts is { } gpuW
            ? $"{gpuW.ToString("0", ptBr)} W"
            : MetricFormatter.Unavailable;
        FanText = _target.FanRpm is { } rpm
            ? $"{rpm.ToString("0", ptBr)} RPM"
            : MetricFormatter.Unavailable;
        FrameTimeText = _target.FrameTimeMs is { } frameMs
            ? $"{frameMs.ToString("0.0", System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))} ms"
            : MetricFormatter.Unavailable;
        OnePercentLowText = _target.OnePercentLowFps is { } low
            ? $"{low:0} FPS"
            : MetricFormatter.Unavailable;
        FpsApplicationText = _target.FpsApplication is { } app
            ? $"Aplicativo medido: {app}"
            : IsAdministrator()
                ? "Sem leitura ainda: abra um jogo ou vídeo e aguarde alguns segundos."
                : "Sem leitura: feche e abra o DY como administrador para medir o FPS.";
        NetworkSessionText =
            $"Sessão: ↓ {MetricFormatter.Gigabytes(_target.SessionDownloadedGb, decimals: 2)} · " +
            $"↑ {MetricFormatter.Gigabytes(_target.SessionUploadedGb, decimals: 2)}";
        NetworkAdapterText = _target.NetworkAdapterName ?? "Nenhum adaptador ativo";

        var cpuLevel = AlertEvaluator.TemperatureLevel(_dispCpuTemperature);
        var gpuLevel = AlertEvaluator.TemperatureLevel(_dispGpuTemperature);
        CpuTemperatureBrush = BrushFor(cpuLevel);
        GpuTemperatureBrush = BrushFor(gpuLevel);
        StatusBrush = BrushFor(Worst(cpuLevel, gpuLevel));
    }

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
        var firstSnapshot = _target is null;
        _target = snapshot;

        if (firstSnapshot)
        {
            _dispCpuUsage = snapshot.CpuUsagePercent;
            _dispCpuTemperature = snapshot.CpuTemperatureCelsius;
            _dispGpuUsage = snapshot.GpuUsagePercent;
            _dispGpuTemperature = snapshot.GpuTemperatureCelsius;
            _dispVramUsedGb = snapshot.VramUsedGb;
            _dispRamUsedGb = snapshot.RamUsedGb;
            _dispDownloadMbps = snapshot.DownloadMbps;
            _dispUploadMbps = snapshot.UploadMbps;
        }

        FormatDisplayed();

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

        var now = DateTimeOffset.Now;
        _alertTracker.Evaluate("Temperatura da CPU", snapshot.CpuTemperatureCelsius, 85, 95, " °C", now);
        _alertTracker.Evaluate("Temperatura da GPU", snapshot.GpuTemperatureCelsius, 85, 95, " °C", now);
        _alertTracker.Evaluate("Uso de RAM", snapshot.RamUsagePercent, 90, 97, "%", now);
        foreach (var volume in storage)
        {
            _alertTracker.Evaluate($"Armazenamento {volume.Letter}", volume.UsedPercent, 85, 95, "%", now);
        }

        ReplaceAll(AlertHistory, _alertTracker.History.Select(a => a.DisplayText).ToList());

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

    private static bool IsAdministrator()
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(identity)
                .IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch
        {
            return false;
        }
    }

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
