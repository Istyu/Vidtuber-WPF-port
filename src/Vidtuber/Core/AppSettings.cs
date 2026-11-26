using System.Text.Json;
using System.Text.Json.Serialization;

namespace Vidtuber.Core;

/// <summary>Subtitle options (see subtitles_options in settings_manager.py).</summary>
public sealed class SubtitleOptions
{
    [JsonPropertyName("writesubtitles")] public bool WriteSubtitles { get; set; }
    [JsonPropertyName("subtitleslangs")] public List<string> SubtitlesLangs { get; set; } = new();
    [JsonPropertyName("writeautomaticsub")] public bool WriteAutomaticSub { get; set; }
    [JsonPropertyName("embedsubtitle")] public bool EmbedSubtitle { get; set; }
    [JsonPropertyName("skip_download")] public bool SkipDownload { get; set; }

    public SubtitleOptions Clone() => new()
    {
        WriteSubtitles = WriteSubtitles,
        SubtitlesLangs = new List<string>(SubtitlesLangs),
        WriteAutomaticSub = WriteAutomaticSub,
        EmbedSubtitle = EmbedSubtitle,
        SkipDownload = SkipDownload,
    };
}

/// <summary>
/// User settings, stored as JSON. The key names are the same as in the
/// original Python ConfigManager (vt_sys/settings_manager.py), so the
/// structure stays familiar and compatible.
/// </summary>
public sealed class AppSettings
{
    public const double Version = 3.0;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        WriteIndented = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
    };

    [JsonPropertyName("confversion")] public double ConfVersion { get; set; } = Version;

    // --- executables
    [JsonPropertyName("yt-dlp_cmd")] public string YtDlpCmd { get; set; } = "";
    [JsonPropertyName("ytdlp_islocal")] public bool YtDlpIsLocal { get; set; }
    [JsonPropertyName("ffmpeg_cmd")] public string FfmpegCmd { get; set; } = "";
    [JsonPropertyName("ffmpeg_islocal")] public bool FfmpegIsLocal { get; set; }
    [JsonPropertyName("ffprobe_cmd")] public string FfprobeCmd { get; set; } = "";
    [JsonPropertyName("ffprobe_islocal")] public bool FfprobeIsLocal { get; set; }

    // --- general
    [JsonPropertyName("dirdownload")] public string DirDownload { get; set; } = "";
    [JsonPropertyName("warnexiting")] public bool WarnExiting { get; set; } = true;
    [JsonPropertyName("window_size")] public int[] WindowSize { get; set; } = { 900, 620 };
    [JsonPropertyName("window_position")] public int[] WindowPosition { get; set; } = { -1, -1 };
    [JsonPropertyName("clearlogfiles")] public bool ClearLogFiles { get; set; }
    [JsonPropertyName("clearcache")] public bool ClearCache { get; set; }
    /// <summary>"Default" (system language), "en_US", "de_DE" or "hu_HU".</summary>
    [JsonPropertyName("locale_name")] public string LocaleName { get; set; } = "Default";
    [JsonPropertyName("subtitles_options")] public SubtitleOptions SubtitlesOptions { get; set; } = new();

    // --- downloader panel state
    [JsonPropertyName("download_mode")] public int DownloadMode { get; set; }
    [JsonPropertyName("video_format")] public int VideoFormat { get; set; }
    [JsonPropertyName("audio_format")] public int AudioFormat { get; set; }
    [JsonPropertyName("merge_single_file")] public bool MergeSingleFile { get; set; } = true;
    [JsonPropertyName("only_best_quality")] public bool OnlyBestQuality { get; set; }

    // --- network
    [JsonPropertyName("external_downloader")] public string? ExternalDownloader { get; set; }
    [JsonPropertyName("external_downloader_args")] public string? ExternalDownloaderArgs { get; set; }
    [JsonPropertyName("proxy")] public string Proxy { get; set; } = "";
    [JsonPropertyName("timeoutDL")] public string TimeoutDL { get; set; } = "20";
    [JsonPropertyName("retriesDL")] public string RetriesDL { get; set; } = "10";
    [JsonPropertyName("retriesfragDL")] public string RetriesFragDL { get; set; } = "10";

    // --- authentication
    [JsonPropertyName("username")] public string Username { get; set; } = "";
    [JsonPropertyName("password")] public string Password { get; set; } = "";
    [JsonPropertyName("videopassword")] public string VideoPassword { get; set; } = "";

    // --- geo restriction
    [JsonPropertyName("geo_verification_proxy")] public string GeoVerificationProxy { get; set; } = "";
    [JsonPropertyName("geo_bypass")] public string GeoBypass { get; set; } = "";
    [JsonPropertyName("geo_bypass_country")] public string GeoBypassCountry { get; set; } = "";
    [JsonPropertyName("geo_bypass_ip_block")] public string GeoBypassIpBlock { get; set; } = "";

    // --- cookies
    [JsonPropertyName("select_cookie_file")] public bool SelectCookieFile { get; set; }
    [JsonPropertyName("cookiefile")] public string CookieFile { get; set; } = "";
    [JsonPropertyName("autogen_cookie_file")] public bool AutogenCookieFile { get; set; }
    [JsonPropertyName("webbrowser")] public string WebBrowser { get; set; } = "firefox";
    [JsonPropertyName("webbrowserOPT")] public string WebBrowserOpt { get; set; } = "";

    // --- file options
    [JsonPropertyName("playlistsubfolder")] public bool PlaylistSubfolder { get; set; } = true;
    [JsonPropertyName("ssl_certificate")] public bool SslCertificate { get; set; }
    [JsonPropertyName("add_metadata")] public bool AddMetadata { get; set; }
    [JsonPropertyName("embed_thumbnails")] public bool EmbedThumbnails { get; set; }
    [JsonPropertyName("overwr_dl_files")] public bool OverwriteDlFiles { get; set; }
    [JsonPropertyName("include_ID_name")] public bool IncludeIdName { get; set; }
    [JsonPropertyName("restrict_fname")] public bool RestrictFname { get; set; } = true;

    // --- name space only (not stored): "these settings remain active until the
    //     application is closed" (settings_vidtuber.py, Exit and Shutdown tab)
    [JsonIgnore] public bool AutoExit { get; set; }
    [JsonIgnore] public bool Shutdown { get; set; }

    public AppSettings Clone() =>
        JsonSerializer.Deserialize<AppSettings>(JsonSerializer.Serialize(this, JsonOpts), JsonOpts)!;

    /// <summary>Copies every stored (non JsonIgnore) property from <paramref name="other"/>.</summary>
    public void CopyFrom(AppSettings other)
    {
        foreach (var p in typeof(AppSettings).GetProperties())
        {
            if (!p.CanWrite || Attribute.IsDefined(p, typeof(JsonIgnoreAttribute))) continue;
            p.SetValue(this, p.GetValue(other));
        }
    }

    /// <summary>Loads settings; on missing or corrupt file the defaults are returned.</summary>
    public static AppSettings Load(string path)
    {
        AppSettings? settings = null;
        try
        {
            if (File.Exists(path))
                settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), JsonOpts);
        }
        catch (JsonException)
        {
            // corrupt file: rename it and fall back to defaults
            try { File.Move(path, path + ".bak", overwrite: true); } catch (IOException) { }
        }

        settings ??= new AppSettings();
        settings.SubtitlesOptions ??= new SubtitleOptions();
        settings.SubtitlesOptions.SubtitlesLangs ??= new List<string>();
        if (settings.WindowSize is not { Length: 2 }) settings.WindowSize = new[] { 900, 620 };
        if (settings.WindowPosition is not { Length: 2 }) settings.WindowPosition = new[] { -1, -1 };

        // portable mode stores paths relative to the program folder
        settings.DirDownload = AppPaths.FromStored(settings.DirDownload);
        settings.YtDlpCmd = AppPaths.FromStored(settings.YtDlpCmd);
        settings.FfmpegCmd = AppPaths.FromStored(settings.FfmpegCmd);
        settings.FfprobeCmd = AppPaths.FromStored(settings.FfprobeCmd);
        settings.CookieFile = AppPaths.FromStored(settings.CookieFile);

        // equivalent of ConfigManager.default_outputdirs()
        if (string.IsNullOrWhiteSpace(settings.DirDownload) || !Directory.Exists(settings.DirDownload))
        {
            settings.DirDownload = AppPaths.DefaultDownloadDir;
            Directory.CreateDirectory(settings.DirDownload);
        }
        return settings;
    }

    public void Save(string path)
    {
        ConfVersion = Version;
        var stored = Clone();
        stored.DirDownload = AppPaths.ToStored(DirDownload);
        stored.YtDlpCmd = AppPaths.ToStored(YtDlpCmd);
        stored.FfmpegCmd = AppPaths.ToStored(FfmpegCmd);
        stored.FfprobeCmd = AppPaths.ToStored(FfprobeCmd);
        stored.CookieFile = AppPaths.ToStored(CookieFile);

        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, JsonSerializer.Serialize(stored, JsonOpts), new System.Text.UTF8Encoding(false));
    }
}
