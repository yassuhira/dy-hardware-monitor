using System.IO;
using System.Text.Json;

namespace DYHardwareMonitor.App;

/// <summary>
/// Preferências do overlay salvas localmente em
/// %AppData%\DYHardwareMonitor\settings.json. Nada sai do computador.
/// </summary>
public sealed record OverlaySettings(
    double? Left,
    double? Top,
    bool ClickThrough,
    int IntervalMs = 750,
    double Opacity = 1.0,
    string Accent = "turquesa",
    bool ReducedMotion = false,
    bool PingEnabled = true,
    bool ShowNetwork = true)
{
    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "DYHardwareMonitor",
        "settings.json");

    public static OverlaySettings Load()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonSerializer.Deserialize<OverlaySettings>(json)
                       ?? new OverlaySettings(null, null, false);
            }
        }
        catch
        {
            // Arquivo corrompido ou inacessível: volta ao padrão sem travar.
        }

        return new OverlaySettings(null, null, false);
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this));
        }
        catch
        {
            // Sem permissão de escrita: o aplicativo segue funcionando,
            // apenas não lembra a posição na próxima abertura.
        }
    }
}
