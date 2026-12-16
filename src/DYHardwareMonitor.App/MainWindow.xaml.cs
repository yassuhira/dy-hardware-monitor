using System.Windows;
using System.Windows.Input;
using DYHardwareMonitor.App.ViewModels;
using DYHardwareMonitor.Sensors;

namespace DYHardwareMonitor.App;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        // Sprint 0: provedor simulado, identificado na interface pelo selo
        // "SIMULADO". A Sprint 1 troca esta linha pelo provedor de sensores
        // reais, sem mudar a interface.
        _viewModel = new MainViewModel(new MockSensorProvider());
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

    private void ExpandButton_Click(object sender, RoutedEventArgs e) =>
        _viewModel.ToggleExpanded();

    private void MonitorTabButton_Click(object sender, RoutedEventArgs e) =>
        _viewModel.ShowMonitorTab();

    private void PcTabButton_Click(object sender, RoutedEventArgs e) =>
        _viewModel.ShowPcTab();

    private void CopySpecsButton_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(_viewModel.BuildSpecsText());
        _viewModel.FeedbackText = "Especificações copiadas.";
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
