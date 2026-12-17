using System.IO;
using System.Windows;

namespace DYHardwareMonitor.App;

public partial class App : Application
{
    private Mutex? _singleInstanceMutex;
    private EventWaitHandle? _showSignal;

    protected override void OnStartup(StartupEventArgs e)
    {
        // Instância única: abrir de novo só traz a barra existente para a
        // frente, em vez de empilhar vários aplicativos iguais.
        _singleInstanceMutex = new Mutex(
            initiallyOwned: true,
            "DYHardwareMonitor.SingleInstance",
            out var isFirstInstance);

        if (!isFirstInstance)
        {
            try
            {
                using var signal = EventWaitHandle.OpenExisting(
                    "DYHardwareMonitor.ShowExisting");
                signal.Set();
            }
            catch
            {
                // A primeira instância pode estar fechando; nada a fazer.
            }

            Shutdown();
            return;
        }

        _showSignal = new EventWaitHandle(
            initialState: false,
            EventResetMode.AutoReset,
            "DYHardwareMonitor.ShowExisting");
        ThreadPool.RegisterWaitForSingleObject(
            _showSignal,
            (_, _) => Dispatcher.Invoke(() =>
            {
                if (MainWindow is MainWindow window)
                {
                    window.ShowFromTray();
                }
            }),
            state: null,
            millisecondsTimeOutInterval: Timeout.Infinite,
            executeOnlyOnce: false);

        base.OnStartup(e);

        // Nunca fechar em silêncio: registra o erro e avisa na tela.
        DispatcherUnhandledException += (_, args) =>
        {
            try
            {
                var folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "DYHardwareMonitor");
                Directory.CreateDirectory(folder);
                File.AppendAllText(
                    Path.Combine(folder, "erro.log"),
                    $"{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss} {args.Exception}\n\n");
            }
            catch
            {
                // Se nem o log puder ser gravado, o aviso abaixo ainda aparece.
            }

            MessageBox.Show(
                "O DY Hardware Monitor encontrou um erro inesperado.\n\n" +
                args.Exception.Message +
                "\n\nDetalhes em %AppData%\\DYHardwareMonitor\\erro.log",
                "DY Hardware Monitor",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            args.Handled = true;
        };
    }
}
