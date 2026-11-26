using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>One row of the format code list.</summary>
public sealed class FormatRow
{
    public bool Checked { get; set; }
    public bool IsFirst { get; init; }
    public string Id { get; init; } = "";
    public string Url { get; init; } = "";
    public string Title { get; init; } = "";
    public string Ext { get; init; } = "";
    public string Resolution { get; init; } = "";
    public string VCodec { get; init; } = "";
    public string Fps { get; init; } = "";
    public string ACodec { get; init; } = "";
    public string Lang { get; init; } = "";
    public string Size { get; init; } = "";
}

/// <summary>
/// Main interface to yt-dlp options
/// (port of vt_panels/downloader_gui.py and vt_panels/formatcode_id.py).
/// </summary>
public partial class DownloaderPanel : UserControl
{
    private enum Mode { Combined = 0, ByResolution = 1, SplitAV = 2, AudioOnly = 3, FormatCodes = 4 }

    // Labels are translation keys (or plain text, which Loc.T returns unchanged).
    private static readonly (string Label, string Value)[] VPComp =
    {
        ("q.best_avail", ""),
        ("q.format18", "18"),
        ("q.worst_avail", "worstvideo+worstaudio/worst"),
    };

    private static readonly (string Label, string Value)[] VRes =
    {
        ("1080p", "best*[height=1080]"),
        ("720p", "best*[height=720]"),
        ("480p", "best*[height=480]"),
        ("360p", "best*[height=360]"),
        ("240p", "best*[height=240]"),
        ("144p", "best*[height=144]"),
    };

    private static readonly (string Label, string Value)[] VQual =
    {
        ("q.best_video", "bestvideo"),
        ("q.worst_video", "worstvideo"),
    };

    private static readonly (string Label, string Value)[] AQual =
    {
        ("q.best_audio", "bestaudio"),
        ("q.worst_audio", "worstaudio"),
    };

    private static readonly (string Label, string Value)[] AFormats =
    {
        ("Auto", "best"), ("wav", "wav"), ("mp3", "mp3"), ("aac", "aac"),
        ("m4a", "m4a"), ("vorbis", "vorbis"), ("opus", "opus"), ("flac", "flac"),
    };

    private MainWindow _main = null!;
    private bool _suppress;
    private string _quality = "best";
    private SubtitleOptions _subs = new();

    /// <summary>Playlist indexes per URL: (playlist items, yes-playlist).</summary>
    private readonly Dictionary<string, (string Items, bool YesPlaylist)> _playlistIndx = new();

    private readonly ObservableCollection<FormatRow> _formatRows = new();

    public DownloaderPanel()
    {
        InitializeComponent();
        foreach (var (label, _) in AQual) CmbAQuality.Items.Add(Loc.T(label));
        foreach (var (label, _) in AFormats) CmbAFormat.Items.Add(label);
        FormatList.ItemsSource = _formatRows;
    }

    public void Attach(MainWindow main)
    {
        _main = main;
        var s = App.Settings;
        _subs = s.SubtitlesOptions.Clone();

        _suppress = true;
        CmbVFormat.SelectedIndex = Math.Clamp(s.VideoFormat, 0, CmbVFormat.Items.Count - 1);
        CmbAFormat.SelectedIndex = Math.Clamp(s.AudioFormat, 0, CmbAFormat.Items.Count - 1);
        CmbAQuality.SelectedIndex = 0;
        CmbMode.SelectedIndex = Math.Clamp(s.DownloadMode, 0, CmbMode.Items.Count - 1);
        ChkMerge.IsChecked = s.MergeSingleFile;
        ChkBest.IsChecked = s.OnlyBestQuality;
        _suppress = false;

        UpdateSubtitlesButton();
    }

    public void SaveState(AppSettings s)
    {
        s.DownloadMode = Math.Max(0, CmbMode.SelectedIndex);
        s.VideoFormat = Math.Max(0, CmbVFormat.SelectedIndex);
        s.AudioFormat = Math.Max(0, CmbAFormat.SelectedIndex);
        s.SubtitlesOptions = _subs.Clone();
        s.MergeSingleFile = ChkMerge.IsChecked == true;
        s.OnlyBestQuality = ChkBest.IsChecked == true;
    }

    private Mode CurrentMode => (Mode)Math.Max(0, CmbMode.SelectedIndex);

    /// <summary>Called when the panel becomes visible.</summary>
    public void OnShown() => ApplyMode(statusMsg: true);

    /// <summary>Port of clear_data_list().</summary>
    public void ClearDataList(bool changed)
    {
        if (_main is null) return;
        if (_main.DataUrl.Count == 0 || changed)
        {
            _playlistIndx.Clear();
            BtnPlaylist.ClearValue(BackgroundProperty);
            _formatRows.Clear();
        }
    }

    // ------------------------------------------------------------------
    // mode / quality (on_choicebox, on_vquality, on_quality ...)
    // ------------------------------------------------------------------
    private void CmbMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || _main is null) return;
        ApplyMode(statusMsg: true);
    }

    private void Quality_Changed(object sender, SelectionChangedEventArgs e)
    {
        if (_suppress || _main is null) return;
        UpdateQuality();
    }

    private void ApplyMode(bool statusMsg)
    {
        var mode = CurrentMode;
        CmbVQuality.IsEnabled = mode is Mode.Combined or Mode.ByResolution or Mode.SplitAV;
        CmbVFormat.IsEnabled = mode == Mode.ByResolution;
        CmbAQuality.IsEnabled = mode is Mode.SplitAV or Mode.AudioOnly;
        CmbAFormat.IsEnabled = mode == Mode.AudioOnly;

        var list = mode switch
        {
            Mode.Combined => VPComp,
            Mode.ByResolution => VRes,
            Mode.SplitAV => VQual,
            _ => null,
        };
        if (list is not null)
        {
            _suppress = true;
            CmbVQuality.Items.Clear();
            foreach (var (label, _) in list) CmbVQuality.Items.Add(Loc.T(label));
            CmbVQuality.SelectedIndex = 0;
            _suppress = false;
        }

        var isFc = mode == Mode.FormatCodes;
        HintText.Text = Loc.T($"dl.hint{(int)mode}") + (isFc ? "" : Loc.T("dl.load_hint"));

        if (isFc)
        {
            if (statusMsg) _main.StatusReady();
            LoadFormatCodes();
            return;
        }
        UpdateQuality();
    }

    private static string ValueAt((string Label, string Value)[] list, int index) =>
        list[Math.Clamp(index, 0, list.Length - 1)].Value;

    private void UpdateQuality()
    {
        var vq = CmbVQuality.SelectedIndex;
        var aq = ValueAt(AQual, CmbAQuality.SelectedIndex);

        switch (CurrentMode)
        {
            case Mode.Combined:
                _quality = ValueAt(VPComp, vq);
                _main.StatusMsg(Loc.F("status.quality", _quality.Length > 0 ? _quality : Loc.T("q.default_best")));
                break;
            case Mode.ByResolution:
                var vformat = CmbVFormat.SelectedItem is ComboBoxItem ci ? ci.Content as string : "Auto";
                _quality = ValueAt(VRes, vq) + (vformat == "Auto" ? "" : $"[ext={vformat}]");
                _main.StatusMsg(Loc.F("status.quality", _quality));
                break;
            case Mode.SplitAV:
                _quality = $"{ValueAt(VQual, vq)},{aq}";
                _main.StatusMsg(Loc.F("status.quality", _quality));
                break;
            case Mode.AudioOnly:
                _quality = $"{aq}/worst";
                _main.StatusMsg(Loc.F("status.quality_fmt", _quality, CmbAFormat.SelectedItem));
                break;
        }
    }

    // ------------------------------------------------------------------
    // format codes (on_format_codes, set_formatcode, get_formatcode)
    // ------------------------------------------------------------------
    private void ReloadFormats_Click(object sender, RoutedEventArgs e)
    {
        _formatRows.Clear();
        LoadFormatCodes();
    }
    /// <summary>Returns false if some URLs do not provide format codes.</summary>
    private bool LoadFormatCodes()
    {
        if (_formatRows.Count > 0) return true;

        var unsupported = _main.DataUrl.Where(u => u.Formats.Count == 0).Select(u => u.Url).ToList();
        if (unsupported.Count > 0)
        {
            MessageBox.Show(_main, Loc.F("msg.fc_unsupported", string.Join("\n", unsupported)),
                Loc.T("title.fc_unsupported"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }

        foreach (var info in _main.DataUrl)
        {
            for (var i = 0; i < info.Formats.Count; i++)
            {
                var f = info.Formats[i];
                _formatRows.Add(new FormatRow
                {
                    IsFirst = i == 0,
                    Id = f.Id, Url = info.Url, Title = info.Title, Ext = f.Ext, Resolution = f.Resolution,
                    VCodec = f.VCodec, Fps = f.Fps, ACodec = f.ACodec, Lang = f.Lang, Size = f.Size,
                });
            }
        }
        return true;
    }

    /// <summary>
    /// Port of get_formatcode(): returns one format string per URL (or null when
    /// some URL has no selection) and the multistream options.
    /// </summary>
    private (List<string>? Codes, string AMerge, string VMerge) GetFormatCode()
    {
        var merge = ChkMerge.IsChecked == true;
        var sep = merge ? "+" : ",";
        var sepAny = ChkBest.IsChecked == true ? "/" : sep;
        var amerge = merge ? "--audio-multistreams" : "";
        var vmerge = merge ? "--video-multistreams" : "";

        var codes = new List<string>();
        foreach (var info in _main.DataUrl)
        {
            var rows = _formatRows.Where(r => r.Checked && r.Url == info.Url).ToList();
            var video = rows.Where(r => !r.Resolution.Contains("audio only") && r.Ext != "mhtml").Select(r => r.Id).ToList();
            var audio = rows.Where(r => r.Resolution.Contains("audio only")).Select(r => r.Id).ToList();
            var mhtml = rows.Where(r => !r.Resolution.Contains("audio only") && r.Ext == "mhtml").Select(r => r.Id).ToList();

            var parts = new List<string>();
            if (video.Count > 0) parts.Add(string.Join(sepAny, video));
            if (audio.Count > 0) parts.Add(string.Join(sepAny, audio));
            string? code = parts.Count > 0 ? string.Join(sep, parts) : null;
            if (mhtml.Count > 0)
            {
                var h = string.Join(",", mhtml);
                code = code is null ? h : $"{code},{h}";
            }
            if (code is null) return (null, amerge, vmerge);
            codes.Add(code);
        }
        return (codes, amerge, vmerge);
    }

    // ------------------------------------------------------------------
    // dialogs
    // ------------------------------------------------------------------
    private void Playlist_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new PlaylistWindow(_main.DataUrl, _playlistIndx) { Owner = _main };
        if (dlg.ShowDialog() != true) return;

        _playlistIndx.Clear();
        foreach (var kv in dlg.Result) _playlistIndx[kv.Key] = kv.Value;
        if (_playlistIndx.Count > 0) BtnPlaylist.Background = (System.Windows.Media.Brush)FindResource("AccentBrush");
        else BtnPlaylist.ClearValue(BackgroundProperty);
    }

    private void Subtitles_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SubtitlesWindow(_subs) { Owner = _main };
        if (dlg.ShowDialog() == true) _subs = dlg.Result;
        UpdateSubtitlesButton();
    }

    private void UpdateSubtitlesButton()
    {
        if (_subs.WriteSubtitles) BtnSubtitles.Background = (System.Windows.Media.Brush)FindResource("AccentBrush");
        else BtnSubtitles.ClearValue(BackgroundProperty);
    }

    // ------------------------------------------------------------------
    // start (on_start, build_args, to_processing)
    // ------------------------------------------------------------------
    public void OnStart()
    {
        var s = App.Settings;
        if (_main.DataUrl.Count == 0) return;
        if (!_main.EnsureYtDlp()) return;

        var data = CommandBuilder.DefaultOptions(s, _subs);
        var mode = CurrentMode;
        var id = s.IncludeIdName ? "%(title).100s-%(id)s" : "%(title).100s";
        var outtmpl = $"{id}.%(ext)s";
        var formatQuality = _quality;
        List<string> codes = new();

        switch (mode)
        {
            case Mode.SplitAV:
                outtmpl = $"{id}.f%(format_id)s.%(ext)s";
                break;
            case Mode.AudioOnly:
                data.ExtractAudio = true;
                data.AudioFormat = ValueAt(AFormats, CmbAFormat.SelectedIndex);
                break;
            case Mode.FormatCodes:
                if (_formatRows.Count == 0)
                {
                    MessageBox.Show(_main, Loc.T("msg.fc_missing"),
                        Loc.T("title.fc_missing"), MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                var (fc, amerge, vmerge) = GetFormatCode();
                if (fc is null)
                {
                    MessageBox.Show(_main, Loc.T("msg.fc_incomplete"),
                        Loc.T("title.fc_incomplete"), MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                formatQuality = "";
                outtmpl = $"{id}.f%(format_id)s.%(ext)s";
                codes = fc;
                data.AudioMultistreams = amerge;
                data.VideoMultistreams = vmerge;
                break;
        }

        // build_args
        var subdir = s.PlaylistSubfolder ? "%(uploader)s/%(playlist_title)s/%(playlist_index)s - " : "";
        var urls = _main.DataUrl.Select(u => u.Url).ToList();
        var commands = new List<string>();
        var outDir = s.DirDownload.Replace('\\', '/');

        for (var i = 0; i < urls.Count; i++)
        {
            var opt = data.Clone();
            if (_playlistIndx.TryGetValue(urls[i], out var pl))
            {
                opt.OutTmpl = $"{outDir}/{subdir}{outtmpl}";
                opt.PlaylistItems = string.IsNullOrEmpty(pl.Items) ? null : pl.Items;
                opt.YesPlaylist = pl.YesPlaylist;
            }
            else
            {
                opt.OutTmpl = $"{outDir}/{outtmpl}";
                opt.YesPlaylist = false;
            }
            var code = i < codes.Count ? codes[i] : "";
            opt.Format = code.Length > 0 ? code : formatQuality;
            commands.Add(CommandBuilder.FromApiToCli(opt, s.YtDlpCmd));
        }

        // to_processing: confirmation dialog with editable commands
        var dlg = new ConfirmWindow(commands, urls) { Owner = _main };
        if (dlg.ShowDialog() != true) return;

        var final = dlg.Result;
        if (!final.SequenceEqual(commands) &&
            MessageBox.Show(_main, Loc.T("msg.args_changed"),
                Loc.T("title.args_changed"), MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _main.SwitchToProcessing(final, urls);
    }
}
