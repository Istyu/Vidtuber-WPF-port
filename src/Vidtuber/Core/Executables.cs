namespace Vidtuber.Core;

/// <summary>
/// Locates external executables (replacement of shutil.which and
/// of the first-run wizard's auto-detection).
/// </summary>
public static class Executables
{
    /// <summary>
    /// Resolves a command (absolute/relative path or bare name) to a full path,
    /// or returns null when it can not be found.
    /// </summary>
    public static string? Which(string? cmd)
    {
        if (string.IsNullOrWhiteSpace(cmd)) return null;
        cmd = cmd.Trim().Trim('"');

        if (cmd.Contains('\\') || cmd.Contains('/') || Path.IsPathRooted(cmd))
        {
            var full = Path.GetFullPath(cmd, AppPaths.AppDir);
            if (File.Exists(full)) return full;
            if (!Path.HasExtension(full) && File.Exists(full + ".exe")) return full + ".exe";
            return null;
        }

        var names = Path.HasExtension(cmd) ? new[] { cmd } : new[] { cmd + ".exe", cmd + ".cmd", cmd + ".bat", cmd };
        // bin\, the original Vidtuber layout (YT-DLP\bin, FFMPEG\bin), the app folder, then PATH
        var dirs = new List<string>
        {
            AppPaths.BinDir,
            Path.Combine(AppPaths.AppDir, "YT-DLP", "bin"),
            Path.Combine(AppPaths.AppDir, "FFMPEG", "bin"),
            AppPaths.AppDir,
        };
        dirs.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "")
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries));

        foreach (var dir in dirs)
        {
            foreach (var name in names)
            {
                try
                {
                    var p = Path.Combine(dir.Trim().Trim('"'), name);
                    if (File.Exists(p)) return p;
                }
                catch (ArgumentException) { /* invalid PATH entry */ }
            }
        }
        return null;
    }

    /// <summary>
    /// Checks that an executable can really be started (e.g. a "shared" ffmpeg build
    /// whose DLLs are missing exits with STATUS_DLL_NOT_FOUND).
    /// Returns null when it works, otherwise an error description.
    /// </summary>
    public static async Task<string?> ProbeAsync(string? cmd, string versionArg = "-version")
    {
        var path = Which(cmd);
        if (path is null) return Loc.T("probe.not_found");

        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        var res = await ProcessRunner.CaptureAsync($"\"{path}\" {versionArg}", cts.Token).ConfigureAwait(false);
        if (res.StartError is not null) return res.StartError;
        if (res.Cancelled) return Loc.T("probe.no_response");
        return res.ExitCode switch
        {
            0 => null,
            unchecked((int)0xC0000135) => Loc.T("probe.dll_missing"),
            unchecked((int)0xC000007B) => Loc.T("probe.bad_arch"),
            _ => Loc.F("probe.exit_code", res.ExitCode),
        };
    }

    /// <summary>Fills in empty executable paths by searching bin\, the app folder and PATH.</summary>
    public static void AutoDetect(AppSettings s)
    {
        if (!s.YtDlpIsLocal && Which(s.YtDlpCmd) is null)
            s.YtDlpCmd = Which("yt-dlp") ?? "";
        if (!s.FfmpegIsLocal && Which(s.FfmpegCmd) is null)
            s.FfmpegCmd = Which("ffmpeg") ?? "";
        if (!s.FfprobeIsLocal && Which(s.FfprobeCmd) is null)
            s.FfprobeCmd = Which("ffprobe") ?? "";
    }
}
