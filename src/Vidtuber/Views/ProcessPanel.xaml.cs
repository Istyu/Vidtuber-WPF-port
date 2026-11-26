using System.Globalization;
using System.Media;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>
/// Output log panel for the download process
/// (port of vt_panels/long_task_ytdlp.py).
/// </summary>
public partial class ProcessPanel : UserControl, IDownloadSink
{
    private static readonly Brush TxtDefault = Freeze(Color.FromRgb(0xE0, 0xE0, 0xE0));
    private static readonly Brush TxtHeader = Freeze(Color.FromRgb(0xFF, 0xFF, 0xFF));
    private static readonly Brush Debug = Freeze(Color.FromRgb(0x9C, 0xB4, 0xC8));
    private static readonly Brush Info = Freeze(Color.FromRgb(0x5A, 0xA9, 0xE6));
    private static readonly Brush Warn = Freeze(Color.FromRgb(0xE5, 0xB8, 0x4A));
    private static readonly Brush Err0 = Freeze(Color.FromRgb(0xF0, 0x6A, 0x6A));
    private static readonly Brush Err1 = Freeze(Color.FromRgb(0xFF, 0x45, 0x45));
    private static readonly Brush Abort = Freeze(Color.FromRgb(0xFF, 0x8C, 0x1A));
    private static readonly Brush Success = Freeze(Color.FromRgb(0x5C, 0xD6, 0x6E));

    private static readonly Regex PercentRx = new(@"(\d{1,3}(?:\.\d+)?)%", RegexOptions.Compiled);

    private MainWindow _main = null!;
    private CancellationTokenSource? _cts;
    private string? _logfile;
    private int _count;
    private int _failed;
    private bool _fatal;

    public bool IsRunning { get; private set; }

    public ProcessPanel()
    {
        InitializeComponent();
    }

    public void Attach(MainWindow main) => _main = main;

    private static Brush Freeze(Color c)
    {
        var b = new SolidColorBrush(c);
        b.Freeze();
        return b;
    }

    // ------------------------------------------------------------------
    // run / stop
    // ------------------------------------------------------------------
    public async Task RunAsync(IReadOnlyList<string> commands, IReadOnlyList<string> urls)
    {
        if (IsRunning) return;

        OutputDoc.Blocks.Clear();
        ProgressLabel.Text = "";
        Progress.Value = 0;
        BtnViewLog.IsEnabled = false;
        _count = _failed = 0;
        _fatal = false;
        _logfile = LogFile.MakeTemplate(Path.Combine(AppPaths.LogDir, "Downloader.log"));
        _cts = new CancellationTokenSource();
        IsRunning = true;

        var stopped = false;
        try
        {
            await Task.Run(() => ProcessRunner.DownloadAsync(commands, urls, _logfile, this, _cts.Token));
            stopped = _cts.IsCancellationRequested;
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            IsRunning = false;
        }

        // the sink callbacks are posted with BeginInvoke: let them finish first
        await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.Background);
        EndProc(stopped);
    }

    public void Stop()
    {
        _cts?.Cancel();
    }

    /// <summary>Port of end_proc().</summary>
    private void EndProc(bool stopped)
    {
        if (_fatal)
        {
            Append($"\n{Loc.T("proc.fatal")}\n", TxtHeader);
            _main.StatusMsg(Loc.T("status.fatal"), MainWindow.ErrorBg, MainWindow.WhiteFg);
            SystemSounds.Hand.Play();
        }
        else if (stopped)
        {
            Append($"\n{Loc.T("proc.interrupted")}\n", Abort);
            _main.StatusMsg(Loc.T("status.interrupted"));
        }
        else if (_failed == 0)
        {
            Append(Loc.T("proc.completed") + "\n", TxtHeader);
            _main.StatusMsg(Loc.T("status.completed"));
            Progress.Value = 100;
            SystemSounds.Asterisk.Play();
        }
        else if (_failed >= _count)
        {
            Append(Loc.T("proc.all_failed") + "\n", TxtHeader);
            _main.StatusMsg(Loc.T("status.all_failed"), MainWindow.ErrorBg, MainWindow.WhiteFg);
            SystemSounds.Hand.Play();
        }
        else
        {
            Append(Loc.T("proc.unfinished") + "\n", TxtHeader);
            _main.StatusMsg(Loc.T("status.unfinished"), MainWindow.YellowBg, Brushes.Black);
            SystemSounds.Exclamation.Play();
        }

        Append("\n", TxtDefault);
        BtnViewLog.IsEnabled = true;
    }

    // ------------------------------------------------------------------
    // IDownloadSink (called from a worker thread)
    // ------------------------------------------------------------------
    void IDownloadSink.OnCount(string count, string source) => Post(() =>
    {
        _count++;
        Progress.Value = 0;
        ProgressLabel.Text = "";
        Append($"\n{count}\n", TxtHeader, bold: true);
        Append($"{source}\n", Debug);
    });

    void IDownloadSink.OnOutput(string line) => Post(() => OnYtDlpLine(line));

    void IDownloadSink.OnUrlFailed(int exitCode) => Post(() =>
    {
        _failed++;
        Append($"\n{Loc.F("proc.url_failed", exitCode)}\n", Err1);
    });

    void IDownloadSink.OnUrlDone() => Post(() =>
    {
        Progress.Value = 100;
        Append(Loc.T("proc.url_done") + "\n", Success);
    });

    void IDownloadSink.OnStopped() => Post(() =>
    {
        _failed++;
        Append($"\n{Loc.T("proc.stop_received")}\n", Abort);
    });

    void IDownloadSink.OnFatal(string message) => Post(() =>
    {
        _fatal = true;
        Append($"\n{message}\n", Err1);
    });

    private void Post(Action action) => Dispatcher.BeginInvoke(action);

    /// <summary>Port of youtubedl_exec(): colors the yt-dlp output.</summary>
    private void OnYtDlpLine(string output)
    {
        if (output.Contains("[download] Destination:"))
        {
            Append(output + "\n", Debug);
            return;
        }
        if (output.Contains("[download]") || output.StartsWith("download-title:", StringComparison.Ordinal))
        {
            ProgressLabel.Text = output.Trim();
            var m = PercentRx.Match(output);
            if (m.Success && double.TryParse(m.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var pct))
                Progress.Value = Math.Clamp(pct, 0, 100);
            return;
        }

        Brush color = TxtDefault;
        if (output.Contains("WARNING:")) color = Warn;
        else if (output.Contains("[info]")) color = Info;
        else if (output.Contains("ERROR:")) color = Err0;
        Append(output + "\n", color);

        if (_logfile is not null) LogFile.Raw(_logfile, $"[YT_DLP]: {output}\n");
    }

    private void Append(string text, Brush color, bool bold = false)
    {
        if (OutputDoc.Blocks.LastBlock is not Paragraph para)
        {
            para = new Paragraph();
            OutputDoc.Blocks.Add(para);
        }
        var run = new Run(text) { Foreground = color };
        if (bold) run.FontWeight = FontWeights.Bold;
        para.Inlines.Add(run);

        // keep the document from growing without limits
        if (para.Inlines.Count > 5000) para.Inlines.Remove(para.Inlines.FirstInline);
        Output.ScrollToEnd();
    }

    private void ViewLog_Click(object sender, RoutedEventArgs e) => _main.ViewLog("Downloader.log");

    private void OpenDir_Click(object sender, RoutedEventArgs e) => _main.OpenPath(App.Settings.DirDownload);
}
