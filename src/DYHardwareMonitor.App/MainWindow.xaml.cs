using System.Windows;
using System.Windows.Input;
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
    private bool _monitorTabActive = true;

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
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        // Posição inicial: topo e centro da área de trabalho do monitor
        // principal. Posição configurável e múltiplos monitores são da
        // Sprint 2.
        var workArea = SystemParameters.WorkArea;
        Left = workArea.Left + (workArea.Width - ActualWidth) / 2;
        Top = workArea.Top + 8;

        _viewModel.Start();
        AnimateEntrance();
        StartAmbientAnimations();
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
        // Arrastar a barra na Sprint 0. O click-through e o modo de edição
        // chegam na Sprint 2.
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
        SwitchTab(monitorTab: true);

    private void PcTabButton_Click(object sender, RoutedEventArgs e) =>
        SwitchTab(monitorTab: false);

    private void SwitchTab(bool monitorTab)
    {
        if (_monitorTabActive == monitorTab)
        {
            return;
        }

        _monitorTabActive = monitorTab;

        MonitorTabButton.Style = (Style)FindResource(monitorTab ? "TabButtonSelected" : "TabButton");
        PcTabButton.Style = (Style)FindResource(monitorTab ? "TabButton" : "TabButtonSelected");

        if (monitorTab)
        {
            _viewModel.ShowMonitorTab();
            AnimateFadeSlide(MonitorView, 0, 1, 8, 0, milliseconds: 260);
        }
        else
        {
            _viewModel.ShowPcTab();
            AnimateFadeSlide(PcView, 0, 1, 8, 0, milliseconds: 260);
        }
    }

    private void CopySpecsButton_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(_viewModel.BuildSpecsText());
        _viewModel.FeedbackText = "Especificações copiadas.";
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    protected override void OnClosed(EventArgs e)
    {
        _provider.Dispose();
        base.OnClosed(e);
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
