using System.Diagnostics;
using DYHardwareMonitor.Core;

namespace DYHardwareMonitor.Sensors;

/// <summary>
/// FPS e frametime via PresentMon (Intel, código aberto), que lê eventos
/// ETW do Windows sem injetar nada no jogo. O executável do PresentMon fica
/// embutido no executável e extraído para a pasta de dados na primeira
/// abertura (a pasta tools ao lado continua tendo prioridade);
/// sem ele, o FPS aparece como N/D e nada quebra.
/// </summary>
public sealed class PresentMonFpsService : IDisposable
{
    private static readonly string[] IgnoredApps =
        ["dwm.exe", "explorer.exe", "DYHardwareMonitor.exe", "PresentMon.exe"];

    private readonly object _gate = new();
    private readonly Dictionary<string, Queue<(DateTimeOffset At, double Ms)>> _frames =
        new(StringComparer.OrdinalIgnoreCase);
    private Process? _process;
    private DateTimeOffset _lastStartAttempt = DateTimeOffset.MinValue;
    private bool _disposed;

    public bool IsAvailable => FindPresentMon() is not null;

    public (FrameStats? Stats, string? Application) Current()
    {
        EnsureStarted();

        lock (_gate)
        {
            var cutoff = DateTimeOffset.Now - TimeSpan.FromSeconds(2);
            string? bestApp = null;
            List<double>? bestFrames = null;

            foreach (var (app, queue) in _frames)
            {
                while (queue.Count > 0 && queue.Peek().At < cutoff)
                {
                    queue.Dequeue();
                }

                if (queue.Count >= 10 && (bestFrames is null || queue.Count > bestFrames.Count))
                {
                    bestApp = app;
                    bestFrames = queue.Select(frame => frame.Ms).ToList();
                }
            }

            return bestFrames is null
                ? (null, null)
                : (FrameStats.FromFrameTimes(bestFrames), bestApp);
        }
    }

    private void EnsureStarted()
    {
        if (_disposed || !OperatingSystem.IsWindows())
        {
            return;
        }

        if (_process is { HasExited: false })
        {
            return;
        }

        // Se o PresentMon nao estava ao lado na primeira tentativa, ou se
        // ele encerrou (por exemplo, sessao ETW ocupada), tenta de novo a
        // cada poucos segundos em vez de desistir para sempre.
        if (DateTimeOffset.Now - _lastStartAttempt < TimeSpan.FromSeconds(5))
        {
            return;
        }

        _lastStartAttempt = DateTimeOffset.Now;
        _headerSeen = false;
        var exe = FindPresentMon();
        if (exe is null)
        {
            return;
        }

        try
        {
            _process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = exe,
                    Arguments = "--output_stdout --stop_existing_session",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                },
                EnableRaisingEvents = true,
            };
            _process.OutputDataReceived += OnOutputLine;
            _process.Start();
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();
        }
        catch
        {
            _process = null;
        }
    }

    private readonly PresentMonCsvParser _parser = new();
    private bool _headerSeen;

    private void OnOutputLine(object sender, DataReceivedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(e.Data))
        {
            return;
        }

        if (!_headerSeen)
        {
            _headerSeen = _parser.TryParseHeader(e.Data);
            return;
        }

        if (_parser.TryParseLine(e.Data) is not { } frame)
        {
            return;
        }

        if (IgnoredApps.Contains(frame.Application, StringComparer.OrdinalIgnoreCase))
        {
            return;
        }

        lock (_gate)
        {
            if (!_frames.TryGetValue(frame.Application, out var queue))
            {
                queue = new Queue<(DateTimeOffset, double)>();
                _frames[frame.Application] = queue;
            }

            queue.Enqueue((DateTimeOffset.Now, frame.FrameTimeMs));
            while (queue.Count > 600)
            {
                queue.Dequeue();
            }
        }
    }

    private static string? FindPresentMon()
    {
        var baseFolder = AppContext.BaseDirectory;
        var candidates = new[]
        {
            Path.Combine(baseFolder, "tools", "PresentMon.exe"),
            Path.Combine(baseFolder, "PresentMon.exe"),
            Path.Combine(Directory.GetCurrentDirectory(), "tools", "PresentMon.exe"),
        };

        foreach (var candidate in candidates)
        {
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        foreach (var folder in new[] { Path.Combine(baseFolder, "tools"), baseFolder })
        {
            try
            {
                if (Directory.Exists(folder))
                {
                    var match = Directory.GetFiles(folder, "PresentMon*.exe")
                        .FirstOrDefault();
                    if (match is not null)
                    {
                        return match;
                    }
                }
            }
            catch
            {
                // Pasta inacessível: segue para o próximo candidato.
            }
        }

        return ExtractEmbeddedPresentMon();
    }

    /// <summary>
    /// Extrai o PresentMon embutido no executavel para a pasta de dados
    /// do aplicativo, para o FPS funcionar sem a pasta tools ao lado.
    /// </summary>
    private static string? ExtractEmbeddedPresentMon()
    {
        try
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DYHardwareMonitor", "tools");
            var target = Path.Combine(folder, "PresentMon.exe");
            if (File.Exists(target) && new FileInfo(target).Length > 0)
            {
                return target;
            }

            using var stream = typeof(PresentMonFpsService).Assembly
                .GetManifestResourceStream("DYHardwareMonitor.PresentMon.exe");
            if (stream is null)
            {
                return null;
            }

            Directory.CreateDirectory(folder);
            using var file = File.Create(target);
            stream.CopyTo(file);
            return target;
        }
        catch
        {
            return null;
        }
    }

    public void Dispose()
    {
        _disposed = true;
        try
        {
            if (_process is { HasExited: false })
            {
                _process.Kill(entireProcessTree: true);
            }
        }
        catch
        {
            // Processo já encerrado.
        }

        _process?.Dispose();
    }
}
