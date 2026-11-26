using System.Diagnostics;

namespace Vidtuber.Core;

/// <summary>Port of vt_threads/shutdown.py (Windows only: "shutdown /s /t 1").</summary>
public static class SystemShutdown
{
    /// <summary>Turns off the system. Returns true on success; details go to Shutdown.log.</summary>
    public static bool ShutdownSystem()
    {
        var logfile = LogFile.MakeTemplate(Path.Combine(AppPaths.LogDir, "Shutdown.log"));
        const string args = "/s /t 1";
        LogFile.Error(logfile, $"INFO: VIDTUBER COMMAND: shutdown {args}");

        try
        {
            var psi = new ProcessStartInfo("shutdown.exe", args)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            using var proc = Process.Start(psi);
            if (proc is null)
            {
                LogFile.Error(logfile, "VIDTUBER: ERROR: shutdown.exe could not be started");
                return false;
            }
            var stdoutTask = proc.StandardOutput.ReadToEndAsync();
            var stderrTask = proc.StandardError.ReadToEndAsync();
            if (!proc.WaitForExit(5000))
            {
                try { proc.Kill(); } catch (InvalidOperationException) { }
            }
            var stdout = stdoutTask.Wait(1000) ? stdoutTask.Result.Trim() : "";
            var stderr = stderrTask.Wait(1000) ? stderrTask.Result.Trim() : "";
            if (stderr.Length > 0) LogFile.Error(logfile, $"STDERR: {stderr}");
            if (stdout.Length > 0) LogFile.Error(logfile, $"STDOUT: {stdout}");
            return proc.HasExited && proc.ExitCode == 0;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or IOException)
        {
            LogFile.Error(logfile, $"VIDTUBER: ERROR: {ex.Message}");
            return false;
        }
    }
}
