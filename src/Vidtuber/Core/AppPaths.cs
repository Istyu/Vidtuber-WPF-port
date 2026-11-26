namespace Vidtuber.Core;

/// <summary>
/// Application data locations (port of vt_sys/configurator.py).
///
/// Portable mode (default, like the original portable edition): everything is kept in
/// a "portable_data" folder next to the executable:
///     portable_data\settings.json
///     portable_data\log\
///     portable_data\cache\
///     portable_data\Media\Downloads\
/// If that folder can not be created (e.g. the program is installed under
/// Program Files), %APPDATA%\vidtuber is used instead.
/// </summary>
public static class AppPaths
{
    public const string AppName = "Vidtuber";
    public const string PortableDirName = "portable_data";

    public static string AppDir { get; } =
        Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory);

    public static bool IsPortable { get; } = DetectPortable();

    public static string ConfDir { get; } = IsPortable
        ? Path.Combine(AppDir, PortableDirName)
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "vidtuber");

    public static string ConfFile => Path.Combine(ConfDir, "settings.json");

    public static string LogDir => Path.Combine(ConfDir, "log");

    public static string CacheDir => Path.Combine(ConfDir, "cache");

    /// <summary>Folder searched first for yt-dlp.exe / ffmpeg.exe.</summary>
    public static string BinDir => Path.Combine(AppDir, "bin");

    public static string DefaultDownloadDir
    {
        get
        {
            if (IsPortable)
                return Path.Combine(ConfDir, "Media", "Downloads");
            var profile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            var downloads = Path.Combine(profile, "Downloads");
            return Directory.Exists(downloads) ? downloads : profile;
        }
    }

    private static bool DetectPortable()
    {
        var dir = Path.Combine(AppDir, PortableDirName);
        if (Directory.Exists(dir)) return true;
        try
        {
            Directory.CreateDirectory(dir);
            return true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            return false; // read-only location: fall back to %APPDATA%
        }
    }

    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(ConfDir);
        Directory.CreateDirectory(LogDir);
        Directory.CreateDirectory(Path.Combine(CacheDir, "tmp"));
    }

    /// <summary>In portable mode, paths inside the program folder are stored relative to it.</summary>
    public static string ToStored(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !IsPortable || !Path.IsPathRooted(path)) return path ?? "";
        var full = Path.GetFullPath(path);
        var root = AppDir + Path.DirectorySeparatorChar;
        return full.StartsWith(root, StringComparison.OrdinalIgnoreCase)
            ? Path.GetRelativePath(AppDir, full)
            : full;
    }

    /// <summary>Resolves a stored (possibly relative) path against the program folder.</summary>
    public static string FromStored(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return path ?? "";
        if (Path.IsPathRooted(path)) return path;
        // bare executable names (e.g. "yt-dlp") are left for the PATH lookup
        if (!path.Contains('\\') && !path.Contains('/')) return path;
        return Path.GetFullPath(path, AppDir);
    }
}
