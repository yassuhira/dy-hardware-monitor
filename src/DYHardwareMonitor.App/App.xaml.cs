using System.IO;
using System.Windows;

namespace DYHardwareMonitor.App;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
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
