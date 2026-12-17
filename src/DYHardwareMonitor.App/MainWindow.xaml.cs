using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using Microsoft.Win32;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using DYHardwareMonitor.App.ViewModels;
using DYHardwareMonitor.Sensors;

namespace DYHardwareMonitor.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;
    private readonly RealSensorProvider _provider;
    private bool _panelAnimating;
    private bool _exitRequested;
    private bool _trayHintShown;
    private string _activeTab = "monitor";
    private OverlaySettings _settings = OverlaySettings.Load();
    private System.Windows.Forms.NotifyIcon? _trayIcon;
    private System.Windows.Forms.ToolStripMenuItem? _trayClickThroughItem;
    private readonly DispatcherTimer _savePositionTimer = new()
    {
        Interval = TimeSpan.FromMilliseconds(600),
    };

    public MainWindow()
    {
        InitializeComponent();

        // Sprint 1: sensores reais de CPU, GPU, VRAM e RAM. Processos,
        // armazenamento e peças continuam de exemplo, identificados na
        // interface, até a Sprint 3.
        _provider = new RealSensorProvider();
        _viewModel = new MainViewModel(_provider);
        DataContext = _viewModel;

        Loaded += OnLoaded;
        _savePositionTimer.Tick += (_, _) =>
        {
            _savePositionTimer.Stop();
            SaveSettings();
        };
        LocationChanged += (_, _) =>
        {
            _savePositionTimer.Stop();
            _savePositionTimer.Start();
        };
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Sprint 2: restaura a posição salva (limitada à área visível de
        // todos os monitores) ou centraliza no topo do monitor principal.
        if (_settings.Left is { } savedLeft && _settings.Top is { } savedTop)
        {
            Left = savedLeft;
            Top = savedTop;
            ClampToVisibleArea();
        }
        else
        {
            CenterTopOnCurrentMonitor();
        }

        // O painel nunca passa da altura útil da tela: o excedente rola
        // dentro dele, em vez de empurrar a barra para fora.
        PanelScroll.MaxHeight = Math.Max(
            320,
            SystemParameters.WorkArea.Height - 150);

        SetupTrayIcon();
        ApplySettings();
        ApplyClickThrough(_settings.ClickThrough);

        SystemEvents.PowerModeChanged += OnPowerModeChanged;
        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;

        _viewModel.Start();
        if (_settings.ReducedMotion)
        {
            RootPanel.Opacity = 1;
            if (RootPanel.RenderTransform is TranslateTransform translate)
            {
                translate.Y = 0;
            }
        }
        else
        {
            AnimateEntrance();
            StartAmbientAnimations();
        }
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        var handle = new WindowInteropHelper(this).Handle;
        var source = HwndSource.FromHwnd(handle);
        source?.AddHook(WindowMessageHook);

        // Atalhos globais: Ctrl+Shift+H mostra/oculta, Ctrl+Shift+L alterna
        // o clique atravessa. Funcionam mesmo com outro aplicativo em foco.
        RegisterHotKey(handle, HotkeyToggleVisibility, ModifierControlShift, VkH);
        RegisterHotKey(handle, HotkeyToggleClickThrough, ModifierControlShift, VkL);
    }

    /// <summary>Entrada suave: a barra desliza de cima com fade.</summary>
    private void AnimateEntrance()
    {
        AnimateFadeSlide(RootPanel, fromOpacity: 0, toOpacity: 1, fromY: -14, toY: 0, milliseconds: 420);
    }

    /// <summary>
    /// Animações ambientes discretas: pulso do ponto de status e brilho do
    /// logo. São leves de propósito, para o monitor não consumir o PC que
    /// ele vigia. A opção de reduzir animações entra nas configurações
    /// (Sprint 4).
    /// </summary>
    private void StartAmbientAnimations()
    {
        if (StatusDot.RenderTransform is ScaleTransform scale)
        {
            var pulse = new DoubleAnimation(1, 1.35, TimeSpan.FromMilliseconds(900))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut },
            };
            scale.BeginAnimation(ScaleTransform.ScaleXProperty, pulse);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, pulse);
        }

        var glow = new DoubleAnimation(0.35, 0.8, TimeSpan.FromMilliseconds(1600))
        {
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever,
            EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut },
        };
        LogoGlow.BeginAnimation(DropShadowEffect.OpacityProperty, glow);
    }

    private void BarBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // Arrastar a barra move o overlay; a posição é salva ao soltar.
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void ExpandButton_Click(object sender, RoutedEventArgs e)
    {
        if (_panelAnimating)
        {
            return;
        }

        _panelAnimating = true;

        if (_viewModel.IsExpanded)
        {
            // Recolher: anima a saída e só então esconde o painel.
            AnimateFadeSlide(
                PanelBorder,
                fromOpacity: 1,
                toOpacity: 0,
                fromY: 0,
                toY: -10,
                milliseconds: 200,
                onCompleted: () =>
                {
                    _viewModel.ToggleExpanded();
                    PanelBorder.Opacity = 1;
                    SetTranslateY(PanelBorder, 0);
                    _panelAnimating = false;
                });
        }
        else
        {
            // Expandir: mostra o painel e anima a entrada.
            _viewModel.ToggleExpanded();
            AnimateFadeSlide(
                PanelBorder,
                fromOpacity: 0,
                toOpacity: 1,
                fromY: -10,
                toY: 0,
                milliseconds: 300,
                onCompleted: () => _panelAnimating = false);
        }
    }

    private void MonitorTabButton_Click(object sender, RoutedEventArgs e) =>
        SwitchTab("monitor");

    private void PcTabButton_Click(object sender, RoutedEventArgs e) =>
        SwitchTab("pc");

    private void SettingsTabButton_Click(object sender, RoutedEventArgs e) =>
        SwitchTab("settings");

    private void SwitchTab(string tab)
    {
        if (_activeTab == tab)
        {
            return;
        }

        _activeTab = tab;

        MonitorTabButton.Style = (Style)FindResource(tab == "monitor" ? "TabButtonSelected" : "TabButton");
        PcTabButton.Style = (Style)FindResource(tab == "pc" ? "TabButtonSelected" : "TabButton");
        SettingsTabButton.Style = (Style)FindResource(tab == "settings" ? "TabButtonSelected" : "TabButton");

        var (view, show) = tab switch
        {
            "pc" => ((FrameworkElement)PcView, (Action)_viewModel.ShowPcTab),
            "settings" => ((FrameworkElement)SettingsView, (Action)_viewModel.ShowSettingsTab),
            _ => ((FrameworkElement)MonitorView, (Action)_viewModel.ShowMonitorTab),
        };
        show();
        if (!_settings.ReducedMotion)
        {
            AnimateFadeSlide(view, 0, 1, 8, 0, milliseconds: 260);
        }
    }

    // ---------- Sprint 4: ajustes ----------

    private void ApplySettings()
    {
        _viewModel.CollectionIntervalMs = _settings.IntervalMs;
        _provider.PingEnabled = _settings.PingEnabled;
        BarBorder.Opacity = _settings.Opacity;
        PanelBorder.Opacity = _settings.Opacity;
        NetworkCapsule.Visibility = _settings.ShowNetwork
            ? Visibility.Visible
            : Visibility.Collapsed;
        NetworkColumn.Width = _settings.ShowNetwork
            ? new GridLength(1.45, GridUnitType.Star)
            : new GridLength(0);

        var (from, to, label) = _settings.Accent switch
        {
            "azul" => ("#38BDF8", "#2563EB", "Azul"),
            "ambar" => ("#FBBF24", "#F472B6", "Âmbar"),
            _ => ("#37D5C4", "#7C6CFF", "Turquesa"),
        };
        // Substitui o pincel inteiro: o recurso original do XAML é
        // congelado pelo WPF e alterar suas cores derrubava o aplicativo
        // ao abrir. Com DynamicResource, a troca reflete na tela.
        Resources["AccentGradient"] = new LinearGradientBrush(
            (Color)ColorConverter.ConvertFromString(from),
            (Color)ColorConverter.ConvertFromString(to),
            new Point(0, 0),
            new Point(1, 1));

        LogoGlow.Color = (Color)ColorConverter.ConvertFromString(from);

        IntervalButton.Content = $"{_settings.IntervalMs} ms";
        OpacityButton.Content = $"{_settings.Opacity * 100:0}%";
        AccentButton.Content = label;
        ShowNetworkButton.Content = _settings.ShowNetwork ? "Sim" : "Não";
        PingButton.Content = _settings.PingEnabled ? "Sim" : "Não";
        MotionButton.Content = _settings.ReducedMotion ? "Sim" : "Não";
    }

    private void UpdateSettings(Func<OverlaySettings, OverlaySettings> change)
    {
        _settings = change(_settings);
        ApplySettings();
        SaveSettings();
    }

    private void IntervalButton_Click(object sender, RoutedEventArgs e) =>
        UpdateSettings(s => s with
        {
            IntervalMs = s.IntervalMs switch { 500 => 750, 750 => 1000, _ => 500 },
        });

    private void OpacityButton_Click(object sender, RoutedEventArgs e) =>
        UpdateSettings(s => s with
        {
            Opacity = s.Opacity >= 1.0 ? 0.85 : s.Opacity >= 0.85 ? 0.7 : 1.0,
        });

    private void AccentButton_Click(object sender, RoutedEventArgs e) =>
        UpdateSettings(s => s with
        {
            Accent = s.Accent switch { "turquesa" => "azul", "azul" => "ambar", _ => "turquesa" },
        });

    private void ShowNetworkButton_Click(object sender, RoutedEventArgs e) =>
        UpdateSettings(s => s with { ShowNetwork = !s.ShowNetwork });

    private void PingButton_Click(object sender, RoutedEventArgs e) =>
        UpdateSettings(s => s with { PingEnabled = !s.PingEnabled });

    private void MotionButton_Click(object sender, RoutedEventArgs e) =>
        UpdateSettings(s => s with { ReducedMotion = !s.ReducedMotion });

    private void CopySpecsButton_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(_viewModel.BuildSpecsText());
        _viewModel.FeedbackText = "Especificações copiadas.";
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => HideToTray();

    /// <summary>
    /// O X esconde a barra e mantém o aplicativo na bandeja, como um
    /// overlay deve se comportar. Fechar de verdade é pelo menu da
    /// bandeja, em Sair.
    /// </summary>
    private void HideToTray()
    {
        Hide();

        if (!_trayHintShown && _trayIcon is not null)
        {
            _trayHintShown = true;
            _trayIcon.ShowBalloonTip(
                4000,
                "DY Hardware Monitor",
                "A barra foi ocultada e o aplicativo continua na bandeja. " +
                "Ctrl+Shift+H mostra de novo; para fechar, menu da bandeja > Sair.",
                System.Windows.Forms.ToolTipIcon.Info);
        }
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!_exitRequested)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        base.OnClosing(e);
    }

    private void ClickThroughButton_Click(object sender, RoutedEventArgs e) =>
        ApplyClickThrough(!_viewModel.IsClickThrough);

    protected override void OnClosed(EventArgs e)
    {
        SaveSettings();
        SystemEvents.PowerModeChanged -= OnPowerModeChanged;
        SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;

        var handle = new WindowInteropHelper(this).Handle;
        UnregisterHotKey(handle, HotkeyToggleVisibility);
        UnregisterHotKey(handle, HotkeyToggleClickThrough);

        if (_trayIcon is not null)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }

        _provider.Dispose();
        base.OnClosed(e);
    }

    // ---------- Sprint 2: overlay ----------

    private const int HotkeyToggleVisibility = 1;
    private const int HotkeyToggleClickThrough = 2;
    private const uint ModifierControlShift = 0x0001 | 0x0004 | 0x4000; // Ctrl+Shift+NoRepeat
    private const uint VkH = 0x48;
    private const uint VkL = 0x4C;
    private const int WmHotkey = 0x0312;
    private const int WmNcHitTest = 0x0084;
    private const int HtClient = 1;
    private const int HtTransparent = -1;
    private const int GwlExStyle = -20;
    private const long WsExTransparent = 0x00000020;
    private const long WsExLayered = 0x00080000;
    private const long WsExToolWindow = 0x00000080;

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr handle, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr handle, int id);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr handle, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr handle, int index, IntPtr newLong);

    private IntPtr WindowMessageHook(
        IntPtr handle, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == WmNcHitTest && _viewModel.IsClickThrough)
        {
            // Com a barra travada, tudo atravessa o clique, exceto o
            // próprio cadeado, que continua clicável para destravar.
            var screenX = (short)(lParam.ToInt64() & 0xFFFF);
            var screenY = (short)((lParam.ToInt64() >> 16) & 0xFFFF);
            var point = PointFromScreen(new Point(screenX, screenY));
            var lockTopLeft = LockButton.TranslatePoint(new Point(0, 0), this);
            var overLock = point.X >= lockTopLeft.X
                           && point.X <= lockTopLeft.X + LockButton.ActualWidth
                           && point.Y >= lockTopLeft.Y
                           && point.Y <= lockTopLeft.Y + LockButton.ActualHeight;

            handled = true;
            return new IntPtr(overLock ? HtClient : HtTransparent);
        }

        if (message == WmHotkey)
        {
            switch (wParam.ToInt32())
            {
                case HotkeyToggleVisibility:
                    ToggleVisibility();
                    handled = true;
                    break;
                case HotkeyToggleClickThrough:
                    ApplyClickThrough(!_viewModel.IsClickThrough);
                    handled = true;
                    break;
            }
        }

        return IntPtr.Zero;
    }

    /// <summary>Mostra a barra de volta, usado pela instância única.</summary>
    public void ShowFromTray()
    {
        Show();
        Topmost = true;
        Activate();
    }

    private void ToggleVisibility()
    {
        if (IsVisible)
        {
            Hide();
        }
        else
        {
            Show();
            Topmost = true;
        }
    }

    /// <summary>
    /// Com o clique atravessa ligado, os cliques chegam ao jogo ou
    /// aplicativo atrás da barra. O cadeado continua clicável para
    /// destravar; Ctrl+Shift+L e o menu da bandeja também funcionam.
    /// O efeito é feito no teste de clique (WM_NCHITTEST), não no estilo
    /// da janela, justamente para o cadeado seguir respondendo.
    /// </summary>
    private void ApplyClickThrough(bool enabled)
    {
        // Travar com o painel aberto deixava a visualização completa
        // bloqueando a tela sem responder ao clique. Ao travar, recolhe
        // para a barra: o modo travado é só para acompanhar os números.
        if (enabled && _viewModel.IsExpanded)
        {
            _viewModel.ToggleExpanded();
        }

        _viewModel.IsClickThrough = enabled;
        if (_trayClickThroughItem is not null)
        {
            _trayClickThroughItem.Checked = enabled;
        }

        var handle = new WindowInteropHelper(this).Handle;
        if (handle == IntPtr.Zero)
        {
            return;
        }

        var style = GetWindowLongPtr(handle, GwlExStyle).ToInt64()
                    | WsExLayered
                    | WsExToolWindow;
        style &= ~WsExTransparent;
        SetWindowLongPtr(handle, GwlExStyle, new IntPtr(style));

        SaveSettings();
    }

    private void SetupTrayIcon()
    {
        var menu = new System.Windows.Forms.ContextMenuStrip();

        var toggleItem = new System.Windows.Forms.ToolStripMenuItem(
            "Mostrar / ocultar (Ctrl+Shift+H)");
        toggleItem.Click += (_, _) => Dispatcher.Invoke(ToggleVisibility);
        menu.Items.Add(toggleItem);

        _trayClickThroughItem = new System.Windows.Forms.ToolStripMenuItem(
            "Clique atravessa a barra (Ctrl+Shift+L)")
        {
            CheckOnClick = true,
            Checked = _settings.ClickThrough,
        };
        _trayClickThroughItem.Click += (_, _) =>
            Dispatcher.Invoke(() => ApplyClickThrough(_trayClickThroughItem.Checked));
        menu.Items.Add(_trayClickThroughItem);

        var centerItem = new System.Windows.Forms.ToolStripMenuItem(
            "Centralizar no topo deste monitor");
        centerItem.Click += (_, _) => Dispatcher.Invoke(() =>
        {
            Show();
            CenterTopOnCurrentMonitor();
            SaveSettings();
        });
        menu.Items.Add(centerItem);

        menu.Items.Add(new System.Windows.Forms.ToolStripSeparator());

        var exitItem = new System.Windows.Forms.ToolStripMenuItem("Sair");
        exitItem.Click += (_, _) => Dispatcher.Invoke(() =>
        {
            _exitRequested = true;
            Close();
        });
        menu.Items.Add(exitItem);

        _trayIcon = new System.Windows.Forms.NotifyIcon
        {
            Icon = System.Drawing.Icon.ExtractAssociatedIcon(
                       Environment.ProcessPath ?? string.Empty)
                   ?? System.Drawing.SystemIcons.Application,
            Text = "DY Hardware Monitor",
            ContextMenuStrip = menu,
            Visible = true,
        };
        _trayIcon.DoubleClick += (_, _) => Dispatcher.Invoke(ToggleVisibility);
    }

    private void CenterTopOnCurrentMonitor()
    {
        var handle = new WindowInteropHelper(this).Handle;
        var screen = handle != IntPtr.Zero
            ? System.Windows.Forms.Screen.FromHandle(handle)
            : System.Windows.Forms.Screen.PrimaryScreen;
        var workArea = screen?.WorkingArea
                       ?? new System.Drawing.Rectangle(0, 0, 1920, 1080);

        // WorkingArea vem em pixels; a janela usa unidades independentes
        // de DPI, então converte pela matriz da tela atual.
        var source = PresentationSource.FromVisual(this);
        var transform = source?.CompositionTarget?.TransformFromDevice
                        ?? Matrix.Identity;
        var topLeft = transform.Transform(new Point(workArea.Left, workArea.Top));
        var bottomRight = transform.Transform(
            new Point(workArea.Right, workArea.Bottom));

        Left = topLeft.X + (bottomRight.X - topLeft.X - ActualWidth) / 2;
        Top = topLeft.Y + 8;
    }

    private void ClampToVisibleArea()
    {
        var left = SystemParameters.VirtualScreenLeft;
        var top = SystemParameters.VirtualScreenTop;
        var right = left + SystemParameters.VirtualScreenWidth;
        var bottom = top + SystemParameters.VirtualScreenHeight;

        Left = Math.Clamp(Left, left - ActualWidth + 80, right - 80);
        Top = Math.Clamp(Top, top, bottom - 40);
    }

    private void OnPowerModeChanged(object sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume)
        {
            Dispatcher.Invoke(() =>
            {
                ClampToVisibleArea();
                Topmost = true;
                _viewModel.RefreshNow();
            });
        }
    }

    private void OnDisplaySettingsChanged(object? sender, EventArgs e) =>
        Dispatcher.Invoke(ClampToVisibleArea);

    private void SaveSettings()
    {
        _settings = _settings with
        {
            Left = Left,
            Top = Top,
            ClickThrough = _viewModel.IsClickThrough,
        };
        _settings.Save();
    }

    private static void AnimateFadeSlide(
        FrameworkElement element,
        double fromOpacity,
        double toOpacity,
        double fromY,
        double toY,
        int milliseconds,
        Action? onCompleted = null)
    {
        var duration = TimeSpan.FromMilliseconds(milliseconds);
        var easing = new CubicEase { EasingMode = EasingMode.EaseOut };

        var fade = new DoubleAnimation(fromOpacity, toOpacity, duration)
        {
            EasingFunction = easing,
        };
        if (onCompleted is not null)
        {
            fade.Completed += (_, _) => onCompleted();
        }

        element.BeginAnimation(OpacityProperty, fade);

        if (element.RenderTransform is TranslateTransform translate)
        {
            var slide = new DoubleAnimation(fromY, toY, duration)
            {
                EasingFunction = easing,
            };
            translate.BeginAnimation(TranslateTransform.YProperty, slide);
        }
    }

    private static void SetTranslateY(FrameworkElement element, double y)
    {
        if (element.RenderTransform is TranslateTransform translate)
        {
            translate.BeginAnimation(TranslateTransform.YProperty, null);
            translate.Y = y;
        }
    }
}
