using System.ComponentModel;
using System.Diagnostics;
using System.Text;

namespace Vidtuber.Core;

/// <summary>Result of a captured process run (FetchOutputDataProcess).</summary>
public sealed record CaptureResult(string StdOut, string StdErr, int ExitCode, bool Cancelled, string? StartError)
{
    public bool Failed => Cancelled || StartError is not null || ExitCode != 0;
}

/// <summary>Receives events from <see cref="ProcessRunner.DownloadAsync"/>. Called from worker threads.</summary>
public interface IDownloadSink
{
    /// <summary>A new URL starts ("URL 1/3").</summary>
    void OnCount(string count, string source);
    /// <summary>One line of yt-dlp output.</summary>
    void OnOutput(string line);
    /// <summary>yt-dlp exited with a non-zero code for the current URL.</summary>
    void OnUrlFailed(int exitCode);
    /// <summary>Current URL finished successfully.</summary>
    void OnUrlDone();
    /// <summary>The user stopped the process.</summary>
    void OnStopped();
    /// <summary>The process could not be started at all (fatal).</summary>
    void OnFatal(string message);
}

/// <summary>
/// Runs yt-dlp as an external process
/// (port of vt_threads/downloader_thread.py and get_output_thread.py).
/// </summary>
public static class ProcessRunner
{
    private static ProcessStartInfo CreateStartInfo(string commandLine)
    {
        var (exe, args) = CommandBuilder.Split(commandLine);
        var psi = new ProcessStartInfo(exe, args)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8,
            WorkingDirectory = AppPaths.AppDir,
        };
        // force UTF-8 output from yt-dlp (a Python program)
        psi.Environment["PYTHONIOENCODING"] = "utf-8";
        psi.Environment["PYTHONUTF8"] = "1";
        return psi;
    }

    private static void KillTree(Process p)
    {
        try
        {
            if (!p.HasExited) p.Kill(entireProcessTree: true);
        }
        catch (Exception ex) when (ex is InvalidOperationException or Win32Exception or NotSupportedException)
        {
            // already exited
        }
    }

    /// <summary>Runs a command and captures stdout/stderr (used for JSON metadata and --version).</summary>
    public static async Task<CaptureResult> CaptureAsync(string commandLine, CancellationToken ct = default)
    {
        using var proc = new Process { StartInfo = CreateStartInfo(commandLine) };
        try
        {
            proc.Start();
        }
        catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or FileNotFoundException)
        {
            return new CaptureResult("", "", -1, false, ex.Message);
        }

        using var reg = ct.Register(() => KillTree(proc));
        var outTask = proc.StandardOutput.ReadToEndAsync();
        var errTask = proc.StandardError.ReadToEndAsync();
        await Task.WhenAll(outTask, errTask).ConfigureAwait(false);
        await proc.WaitForExitAsync().ConfigureAwait(false);

        return new CaptureResult(outTask.Result, errTask.Result, proc.ExitCode, ct.IsCancellationRequested, null);
    }

    /// <summary>
    /// Downloads every URL in turn. <paramref name="commands"/>[i] is the yt-dlp
    /// command (without URL) for <paramref name="urls"/>[i]; the URL is appended quoted.
    /// </summary>
    public static async Task DownloadAsync(IReadOnlyList<string> commands, IReadOnlyList<string> urls,
        string logfile, IDownloadSink sink, CancellationToken ct)
    {
        var total = Math.Max(commands.Count, urls.Count);

        for (var i = 0; i < total; i++)
        {
            var url = i < urls.Count ? urls[i] : "";
            var opts = i < commands.Count ? commands[i] : "";
            var count = $"URL {i + 1}/{commands.Count}";
            sink.OnCount(count, $"Source: {url}");

            var cmd = $"{opts} \"{url}\"";
            LogFile.Info(logfile, $"INFO: {count}\nINFO: VIDTUBER COMMAND: {cmd}\n", url);

            using var proc = new Process { StartInfo = CreateStartInfo(cmd), EnableRaisingEvents = true };
            DataReceivedEventHandler handler = (_, e) =>
            {
                if (e.Data is null) return;
                sink.OnOutput(e.Data);
            };
            proc.OutputDataReceived += handler;
            proc.ErrorDataReceived += handler;

            try
            {
                proc.Start();
            }
            catch (Exception ex) when (ex is Win32Exception or InvalidOperationException or FileNotFoundException)
            {
                LogFile.Error(logfile, $"VIDTUBER: ERROR: {ex.Message}", useSep: false);
                sink.OnFatal(ex.Message);
                return;
            }

            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();

            using (ct.Register(() => KillTree(proc)))
            {
                await proc.WaitForExitAsync().ConfigureAwait(false);
            }

            if (ct.IsCancellationRequested)
            {
                LogFile.Error(logfile,
                    $"ERROR: VIDTUBER: STOP command received by signal event.\nTerminated process with PID {proc.Id}",
                    useSep: false);
                sink.OnStopped();
                return;
            }

            if (proc.ExitCode != 0)
            {
                LogFile.Error(logfile, $"[YT-DLP]: {proc.ExitCode}", useSep: false);
                sink.OnUrlFailed(proc.ExitCode);
                continue;
            }

            sink.OnUrlDone();
        }
    }
}
