namespace Vidtuber.Core;

/// <summary>
/// Download options for a single URL ("API" form, see default_download_options
/// and build_args in vt_panels/downloader_gui.py).
/// </summary>
public sealed class DownloadOptions
{
    public string Format { get; set; } = "";
    public string AudioMultistreams { get; set; } = "";
    public string VideoMultistreams { get; set; } = "";
    public string CompatOpts { get; set; } = "youtube-dl";
    public bool ExtractAudio { get; set; }
    public string? AudioFormat { get; set; }          // FFmpegExtractAudio preferredcodec
    public bool EmbedThumbnail { get; set; }
    public bool EmbedSubtitle { get; set; }
    public bool AddMetadata { get; set; }
    public string? ExternalDownloader { get; set; }
    public string? ExternalDownloaderArgs { get; set; }
    public bool YesPlaylist { get; set; }
    public string? PlaylistItems { get; set; }
    public bool WriteSubtitles { get; set; }
    public List<string> SubtitlesLangs { get; set; } = new();
    public bool WriteAutomaticSub { get; set; }
    public bool SkipDownload { get; set; }
    public bool RestrictFilenames { get; set; }
    public bool WriteThumbnail { get; set; }
    public bool Overwrites { get; set; }
    public bool NoCheckCertificate { get; set; }
    public string Proxy { get; set; } = "";
    public string SocketTimeout { get; set; } = "30";
    public string Retries { get; set; } = "10";
    public string FragmentRetries { get; set; } = "10";
    public string GeoVerificationProxy { get; set; } = "";
    public string GeoBypass { get; set; } = "";
    public string GeoBypassCountry { get; set; } = "";
    public string GeoBypassIpBlock { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string VideoPassword { get; set; } = "";
    public string? CookieFile { get; set; }
    public string? WebBrowser { get; set; }
    public string WebBrowserOpt { get; set; } = "";
    public string FfmpegLocation { get; set; } = "";
    public string OutTmpl { get; set; } = "";

    public DownloadOptions Clone()
    {
        var c = (DownloadOptions)MemberwiseClone();
        c.SubtitlesLangs = new List<string>(SubtitlesLangs);
        return c;
    }
}

/// <summary>Builds yt-dlp command lines.</summary>
public static class CommandBuilder
{
    private static string Q(string s) => $"\"{s}\"";

    /// <summary>
    /// Port of from_api_to_cli(): converts options to the yt-dlp command line
    /// (without the URL, which is appended by the download runner).
    /// </summary>
    public static string FromApiToCli(DownloadOptions d, string execPath)
    {
        var args = new List<string> { Q(execPath) };

        if (!string.IsNullOrEmpty(d.Format))
        {
            var fmt = $"--format {Q(d.Format)}";
            if (!string.IsNullOrEmpty(d.AudioMultistreams)) fmt += " " + d.AudioMultistreams;
            if (!string.IsNullOrEmpty(d.VideoMultistreams)) fmt += " " + d.VideoMultistreams;
            args.Add(fmt);
        }

        args.AddRange(new[]
        {
            "--progress-template \"download-title:%(info.id)s-%(progress.eta)s\"",
            "--newline",
            $"--compat-options {Q(d.CompatOpts)}",
            "--ignore-errors",
            "--ignore-config",
            "--no-color",
        });

        if (d.ExtractAudio) args.Add("--extract-audio");
        if (!string.IsNullOrEmpty(d.AudioFormat)) args.Add($"--audio-format {d.AudioFormat}");
        if (d.EmbedThumbnail) args.Add("--embed-thumbnail");
        if (d.EmbedSubtitle) args.Add("--embed-subs");
        if (d.AddMetadata) args.Add("--embed-metadata");

        if (!string.IsNullOrWhiteSpace(d.ExternalDownloader))
        {
            args.Add($"--downloader {Q(d.ExternalDownloader)}");
            if (!string.IsNullOrWhiteSpace(d.ExternalDownloaderArgs))
            {
                var name = Path.GetFileName(d.ExternalDownloader);
                args.Add($"--downloader-args {Q($"{name}:{d.ExternalDownloaderArgs}")}");
            }
        }

        if (d.YesPlaylist)
        {
            args.Add("--yes-playlist");
            if (!string.IsNullOrEmpty(d.PlaylistItems))
                args.Add($"--playlist-items {Q(d.PlaylistItems)}");
        }
        else
        {
            args.Add("--no-playlist");
        }

        if (d.WriteSubtitles)
        {
            args.Add("--write-subs");
            if (d.SubtitlesLangs.Count > 0 && !string.IsNullOrEmpty(d.SubtitlesLangs[0]))
                args.Add($"--sub-langs {Q(string.Join(',', d.SubtitlesLangs))}");
            if (d.WriteAutomaticSub) args.Add("--write-auto-subs");
            if (d.SkipDownload) args.Add("--skip-download");
        }

        if (d.RestrictFilenames) args.Add("--restrict-filenames");
        if (d.WriteThumbnail) args.Add("--write-thumbnail");
        if (d.Overwrites) args.Add("--force-overwrites");
        if (d.NoCheckCertificate) args.Add("--no-check-certificates");
        if (!string.IsNullOrEmpty(d.Proxy)) args.Add($"--proxy {Q(d.Proxy)}");

        args.Add($"--socket-timeout {d.SocketTimeout}");
        args.Add($"--retries {d.Retries}");
        args.Add($"--fragment-retries {d.FragmentRetries}");

        if (!string.IsNullOrEmpty(d.GeoVerificationProxy))
            args.Add($"--geo-verification-proxy {Q(d.GeoVerificationProxy)}");

        var geo = $"{d.GeoBypass} {d.GeoBypassCountry} {d.GeoBypassIpBlock}".Trim();
        if (geo.Length > 0) args.Add($"--xff {Q(geo)}");

        if (!string.IsNullOrEmpty(d.Username))
        {
            args.Add($"--username {Q(d.Username)}");
            args.Add($"--password {Q(d.Password)}");
        }
        if (!string.IsNullOrEmpty(d.VideoPassword)) args.Add($"--video-password {Q(d.VideoPassword)}");
        if (!string.IsNullOrEmpty(d.CookieFile)) args.Add($"--cookies {Q(d.CookieFile)}");
        if (!string.IsNullOrEmpty(d.WebBrowser)) args.Add($"--cookies-from-browser {Q(d.WebBrowser + d.WebBrowserOpt)}");
        if (!string.IsNullOrEmpty(d.FfmpegLocation)) args.Add($"--ffmpeg-location {Q(d.FfmpegLocation)}");

        args.Add($"--output {Q(d.OutTmpl)}");
        return string.Join(' ', args) + " ";
    }

    /// <summary>Port of drag_and_drop_command_build(): command to fetch URL metadata as JSON.</summary>
    public static string DumpJsonCommand(AppSettings s)
    {
        var args = new List<string>
        {
            Q(s.YtDlpCmd),
            "--newline",
            "--compat-options \"youtube-dl\"",
            "--ignore-errors",
            "--ignore-config",
            "--no-color",
            "--restrict-filenames",
        };
        if (s.SslCertificate) args.Add("--no-check-certificates");
        if (!string.IsNullOrEmpty(s.Proxy)) args.Add($"--proxy {Q(s.Proxy)}");
        args.Add($"--socket-timeout {s.TimeoutDL}");
        args.Add($"--retries {s.RetriesDL}");
        if (!string.IsNullOrEmpty(s.GeoVerificationProxy))
            args.Add($"--geo-verification-proxy {Q(s.GeoVerificationProxy)}");
        var geo = $"{s.GeoBypass} {s.GeoBypassCountry} {s.GeoBypassIpBlock}".Trim();
        if (geo.Length > 0) args.Add($"--xff {Q(geo)}");
        if (!string.IsNullOrEmpty(s.Username))
        {
            args.Add($"--username {Q(s.Username)}");
            args.Add($"--password {Q(s.Password)}");
        }
        if (!string.IsNullOrEmpty(s.VideoPassword)) args.Add($"--video-password {Q(s.VideoPassword)}");
        if (s.SelectCookieFile && !string.IsNullOrWhiteSpace(s.CookieFile)) args.Add($"--cookies {Q(s.CookieFile)}");
        if (s.AutogenCookieFile) args.Add($"--cookies-from-browser {Q(s.WebBrowser + s.WebBrowserOpt)}");
        args.Add("--flat-playlist");
        args.Add("--dump-single-json");
        return string.Join(' ', args) + " ";
    }

    /// <summary>Common options taken from the settings (default_download_options).</summary>
    public static DownloadOptions DefaultOptions(AppSettings s, SubtitleOptions subs)
    {
        return new DownloadOptions
        {
            CompatOpts = "youtube-dl",
            AddMetadata = s.AddMetadata,
            EmbedThumbnail = s.EmbedThumbnails,
            WriteThumbnail = s.EmbedThumbnails,
            EmbedSubtitle = subs.EmbedSubtitle,
            CookieFile = s.SelectCookieFile && !string.IsNullOrWhiteSpace(s.CookieFile) ? s.CookieFile : null,
            WebBrowser = s.AutogenCookieFile ? s.WebBrowser : null,
            WebBrowserOpt = s.AutogenCookieFile ? s.WebBrowserOpt : "",
            ExternalDownloader = s.ExternalDownloader,
            ExternalDownloaderArgs = s.ExternalDownloaderArgs,
            WriteSubtitles = subs.WriteSubtitles,
            SubtitlesLangs = new List<string>(subs.SubtitlesLangs),
            WriteAutomaticSub = subs.WriteAutomaticSub,
            SkipDownload = subs.SkipDownload,
            RestrictFilenames = s.RestrictFname,
            Overwrites = s.OverwriteDlFiles,
            NoCheckCertificate = s.SslCertificate,
            Proxy = s.Proxy,
            SocketTimeout = s.TimeoutDL,
            Retries = s.RetriesDL,
            FragmentRetries = s.RetriesFragDL,
            Username = s.Username,
            Password = s.Password,
            VideoPassword = s.VideoPassword,
            GeoVerificationProxy = s.GeoVerificationProxy,
            GeoBypass = s.GeoBypass,
            GeoBypassCountry = s.GeoBypassCountry,
            GeoBypassIpBlock = s.GeoBypassIpBlock,
            FfmpegLocation = s.FfmpegCmd,
        };
    }

    /// <summary>
    /// Splits a full command line into executable and argument string.
    /// The executable may be quoted.
    /// </summary>
    public static (string Exe, string Args) Split(string cmd)
    {
        cmd = cmd.Trim();
        if (cmd.StartsWith('"'))
        {
            var end = cmd.IndexOf('"', 1);
            if (end < 0) return (cmd.Trim('"'), "");
            return (cmd[1..end], cmd[(end + 1)..].Trim());
        }
        var sp = cmd.IndexOf(' ');
        return sp < 0 ? (cmd, "") : (cmd[..sp], cmd[(sp + 1)..].Trim());
    }
}
