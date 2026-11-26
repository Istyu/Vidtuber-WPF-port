using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>
/// Preferences dialog (port of vt_dialogs/settings_vidtuber.py and settings_ytdlp.py).
/// Works on a copy of the settings; <see cref="Result"/> is valid when DialogResult is true.
/// </summary>
public partial class SettingsWindow : Window
{
    private readonly AppSettings _s;
    private bool _loading = true;
    private int _probeGen;

    public AppSettings Result => _s;

    public SettingsWindow(AppSettings current)
    {
        InitializeComponent();
        _s = current.Clone();
        _s.AutoExit = current.AutoExit; // session-only, not part of the JSON clone
        _s.Shutdown = current.Shutdown;
        LoadValues();
        _loading = false;
        UpdateExecStatus();
    }

    private void LoadValues()
    {
        // language: index 0 = system default, then the supported languages
        CmbLanguage.Items.Add(Loc.T("lang.default"));
        foreach (var (_, name) in Loc.Languages) CmbLanguage.Items.Add(name);
        var langIdx = Array.FindIndex(Loc.Languages,
            x => string.Equals(x.Code, _s.LocaleName, StringComparison.OrdinalIgnoreCase));
        CmbLanguage.SelectedIndex = langIdx + 1; // -1 (not found / Default) -> 0

        TxtOutDir.Text = _s.DirDownload;
        ChkPlaylistSub.IsChecked = _s.PlaylistSubfolder;
        ChkIncludeId.IsChecked = _s.IncludeIdName;
        ChkRestrict.IsChecked = _s.RestrictFname;
        ChkOverwrite.IsChecked = _s.OverwriteDlFiles;
        ChkMetadata.IsChecked = _s.AddMetadata;
        ChkThumb.IsChecked = _s.EmbedThumbnails;
        ChkWarnExit.IsChecked = _s.WarnExiting;
        ChkClearLogs.IsChecked = _s.ClearLogFiles;
        ChkClearCache.IsChecked = _s.ClearCache;
        ChkAutoExit.IsChecked = _s.AutoExit && !_s.Shutdown;
        ChkShutdown.IsChecked = _s.Shutdown;

        TxtYtDlp.Text = _s.YtDlpCmd;
        TxtFfmpeg.Text = _s.FfmpegCmd;
        TxtFfprobe.Text = _s.FfprobeCmd;
        LblBinHint.Text = Loc.F("set.bin_hint", AppPaths.BinDir);

        TxtProxy.Text = _s.Proxy;
        TxtTimeout.Text = _s.TimeoutDL;
        TxtRetries.Text = _s.RetriesDL;
        TxtFragRetries.Text = _s.RetriesFragDL;
        ChkNoCert.IsChecked = _s.SslCertificate;
        TxtExtDl.Text = _s.ExternalDownloader ?? "";
        TxtExtDlArgs.Text = _s.ExternalDownloaderArgs ?? "";

        TxtUser.Text = _s.Username;
        PwdPassword.Password = _s.Password;
        PwdVideo.Password = _s.VideoPassword;
        ChkCookieFile.IsChecked = _s.SelectCookieFile;
        TxtCookieFile.Text = _s.CookieFile;
        ChkCookieBrowser.IsChecked = _s.AutogenCookieFile;
        CmbBrowser.Text = _s.WebBrowser;
        TxtBrowserOpt.Text = _s.WebBrowserOpt;

        TxtGeoProxy.Text = _s.GeoVerificationProxy;
        TxtGeoBypass.Text = _s.GeoBypass;
        TxtGeoCountry.Text = _s.GeoBypassCountry;
        TxtGeoIp.Text = _s.GeoBypassIpBlock;
    }

    // ------------------------------------------------------------------
    // executables
    // ------------------------------------------------------------------
    private async void UpdateExecStatus()
    {
        LblYtDlpStatus.Text = Status(TxtYtDlp.Text);
        LblFfmpegStatus.Text = Status(TxtFfmpeg.Text);
        LblFfprobeStatus.Text = Status(TxtFfprobe.Text);

        static string Status(string cmd) =>
            Executables.Which(cmd) is { } p ? Loc.F("set.found", p) : Loc.T("set.not_found");

        // check that ffmpeg really starts (ignore results of outdated probes)
        var gen = ++_probeGen;
        var cmd = TxtFfmpeg.Text;
        if (Executables.Which(cmd) is null) return;
        var err = await Executables.ProbeAsync(cmd);
        if (gen == _probeGen && err is not null)
            LblFfmpegStatus.Text = Loc.F("set.ffmpeg_problem", Executables.Which(cmd), err);
    }

    private void TxtYtDlp_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_loading) return;
        _s.YtDlpIsLocal = true;
        UpdateExecStatus();
    }

    private void TxtFfmpeg_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_loading) return;
        _s.FfmpegIsLocal = true;
        UpdateExecStatus();
    }

    private void TxtFfprobe_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_loading) return;
        _s.FfprobeIsLocal = true;
        UpdateExecStatus();
    }

    private void AutoFfprobe_Click(object sender, RoutedEventArgs e)
    {
        var found = Executables.Which("ffprobe") ?? "";
        TxtFfprobe.Text = found;
        _s.FfprobeIsLocal = false;
        if (found.Length == 0) NotFound("ffprobe");
    }

    private void BrowseFfprobe_Click(object sender, RoutedEventArgs e)
    {
        if (BrowseExe("ffprobe", TxtFfprobe.Text) is { } p) TxtFfprobe.Text = p;
    }

    // "exit the application" and "shutdown the system" exclude each other
    private void ChkAutoExit_Checked(object sender, RoutedEventArgs e) => ChkShutdown.IsChecked = false;

    private void ChkShutdown_Checked(object sender, RoutedEventArgs e) => ChkAutoExit.IsChecked = false;

    private void AutoYtDlp_Click(object sender, RoutedEventArgs e)
    {
        var found = Executables.Which("yt-dlp") ?? "";
        TxtYtDlp.Text = found;
        _s.YtDlpIsLocal = false;
        if (found.Length == 0) NotFound("yt-dlp");
    }

    private void AutoFfmpeg_Click(object sender, RoutedEventArgs e)
    {
        var found = Executables.Which("ffmpeg") ?? "";
        TxtFfmpeg.Text = found;
        _s.FfmpegIsLocal = false;
        if (found.Length == 0) NotFound("ffmpeg");
    }

    private void NotFound(string name) =>
        MessageBox.Show(this, Loc.F("msg.exe_not_found_auto", name), "Vidtuber",
            MessageBoxButton.OK, MessageBoxImage.Information);

    private void BrowseYtDlp_Click(object sender, RoutedEventArgs e)
    {
        if (BrowseExe("yt-dlp", TxtYtDlp.Text) is { } p) TxtYtDlp.Text = p;
    }

    private void BrowseFfmpeg_Click(object sender, RoutedEventArgs e)
    {
        if (BrowseExe("ffmpeg", TxtFfmpeg.Text) is { } p) TxtFfmpeg.Text = p;
    }

    private string? BrowseExe(string name, string current)
    {
        var dlg = new OpenFileDialog
        {
            Title = Loc.F("dlg.exe_location", name),
            Filter = Loc.F("dlg.exe_filter", name),
        };
        var dir = Path.GetDirectoryName(Executables.Which(current) ?? "");
        if (!string.IsNullOrEmpty(dir)) dlg.InitialDirectory = dir;
        return dlg.ShowDialog(this) == true ? dlg.FileName : null;
    }

    // ------------------------------------------------------------------
    // other browse buttons
    // ------------------------------------------------------------------
    private void BrowseOutDir_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFolderDialog { Title = Loc.T("set.outdir").TrimEnd(':') };
        if (Directory.Exists(TxtOutDir.Text)) dlg.InitialDirectory = TxtOutDir.Text;
        if (dlg.ShowDialog(this) == true) TxtOutDir.Text = dlg.FolderName;
    }

    private void BrowseCookie_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new OpenFileDialog
        {
            Title = Loc.T("dlg.cookie_title"),
            Filter = Loc.T("dlg.cookie_filter"),
        };
        if (dlg.ShowDialog(this) == true)
        {
            TxtCookieFile.Text = dlg.FileName;
            ChkCookieFile.IsChecked = true;
        }
    }

    // ------------------------------------------------------------------
    // OK
    // ------------------------------------------------------------------
    private static bool IsInt(string s, int min) =>
        int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) && v >= min;

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (!Directory.Exists(TxtOutDir.Text.Trim()))
        {
            Warn(Loc.T("msg.outdir_missing"));
            return;
        }
        if (!IsInt(TxtTimeout.Text, 1) || !IsInt(TxtRetries.Text, 0) || !IsInt(TxtFragRetries.Text, 0))
        {
            Warn(Loc.T("msg.int_fields"));
            return;
        }
        if (ChkCookieFile.IsChecked == true && !File.Exists(TxtCookieFile.Text.Trim()))
        {
            Warn(Loc.T("msg.cookie_missing"));
            return;
        }

        _s.LocaleName = CmbLanguage.SelectedIndex > 0
            ? Loc.Languages[CmbLanguage.SelectedIndex - 1].Code
            : Loc.Default;

        _s.DirDownload = TxtOutDir.Text.Trim();
        _s.PlaylistSubfolder = ChkPlaylistSub.IsChecked == true;
        _s.IncludeIdName = ChkIncludeId.IsChecked == true;
        _s.RestrictFname = ChkRestrict.IsChecked == true;
        _s.OverwriteDlFiles = ChkOverwrite.IsChecked == true;
        _s.AddMetadata = ChkMetadata.IsChecked == true;
        _s.EmbedThumbnails = ChkThumb.IsChecked == true;
        _s.WarnExiting = ChkWarnExit.IsChecked == true;
        _s.ClearLogFiles = ChkClearLogs.IsChecked == true;
        _s.ClearCache = ChkClearCache.IsChecked == true;
        _s.AutoExit = ChkAutoExit.IsChecked == true;
        _s.Shutdown = ChkShutdown.IsChecked == true;

        _s.YtDlpCmd = TxtYtDlp.Text.Trim().Trim('"');
        _s.FfmpegCmd = TxtFfmpeg.Text.Trim().Trim('"');
        _s.FfprobeCmd = TxtFfprobe.Text.Trim().Trim('"');

        _s.Proxy = TxtProxy.Text.Trim();
        _s.TimeoutDL = TxtTimeout.Text.Trim();
        _s.RetriesDL = TxtRetries.Text.Trim();
        _s.RetriesFragDL = TxtFragRetries.Text.Trim();
        _s.SslCertificate = ChkNoCert.IsChecked == true;
        _s.ExternalDownloader = string.IsNullOrWhiteSpace(TxtExtDl.Text) ? null : TxtExtDl.Text.Trim();
        _s.ExternalDownloaderArgs = string.IsNullOrWhiteSpace(TxtExtDlArgs.Text) ? null : TxtExtDlArgs.Text.Trim();

        _s.Username = TxtUser.Text.Trim();
        _s.Password = PwdPassword.Password;
        _s.VideoPassword = PwdVideo.Password;
        _s.SelectCookieFile = ChkCookieFile.IsChecked == true;
        _s.CookieFile = TxtCookieFile.Text.Trim();
        _s.AutogenCookieFile = ChkCookieBrowser.IsChecked == true;
        _s.WebBrowser = string.IsNullOrWhiteSpace(CmbBrowser.Text) ? "firefox" : CmbBrowser.Text.Trim();
        _s.WebBrowserOpt = TxtBrowserOpt.Text.Trim();

        _s.GeoVerificationProxy = TxtGeoProxy.Text.Trim();
        _s.GeoBypass = TxtGeoBypass.Text.Trim();
        _s.GeoBypassCountry = TxtGeoCountry.Text.Trim();
        _s.GeoBypassIpBlock = TxtGeoIp.Text.Trim();

        if (Executables.Which(_s.YtDlpCmd) is null &&
            MessageBox.Show(this, Loc.T("msg.ytdlp_save_anyway"), "Vidtuber",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
            return;

        DialogResult = true;
    }

    private void Warn(string msg) =>
        MessageBox.Show(this, msg, "Vidtuber", MessageBoxButton.OK, MessageBoxImage.Warning);
}
