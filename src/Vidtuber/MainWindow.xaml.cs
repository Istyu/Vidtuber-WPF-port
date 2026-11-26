using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;
using Vidtuber.Core;
using Vidtuber.Views;

namespace Vidtuber;

/// <summary>Main frame (port of vt_main/main_frame.py).</summary>
public partial class MainWindow : Window
{
    private enum Page { Urls, Download, Process }

    private Page _page = Page.Urls;
    private Page _pageBeforeProcess = Page.Download;
    private bool _restarting;
    private bool _autoClosing;

    public static readonly Brush YellowBg = new SolidColorBrush(Color.FromRgb(0xBD, 0x9F, 0x00));
    public static readonly Brush ErrorBg = new SolidColorBrush(Color.FromRgb(0xD2, 0x1E, 0x1E));
    public static readonly Brush WhiteFg = new SolidColorBrush(Color.FromRgb(0xFB, 0xF4, 0xF4));

    public MainWindow()
    {
        InitializeComponent();
        RestoreWindowPlacement();

        var logsCmd = new System.Windows.Input.RoutedCommand();
        CommandBindings.Add(new System.Windows.Input.CommandBinding(logsCmd, (_, _) => ShowLogs(null)));
        InputBindings.Add(new System.Windows.Input.KeyBinding(logsCmd, System.Windows.Input.Key.L,
            System.Windows.Input.ModifierKeys.Control));

        UrlPage.Attach(this);
        DownloadPage.Attach(this);
        ProcessPage.Attach(this);

        Loaded += (_, _) =>
        {
            ShowPage(Page.Urls);
            CheckExecutables();
        };
    }

    /// <summary>URLs and data retrieved with yt-dlp (data_url in the Python code).</summary>
    public ObservableCollection<UrlInfo> DataUrl => UrlPage.Items;

    public AppSettings Settings => App.Settings;

    // ------------------------------------------------------------------
    // status bar
    // ------------------------------------------------------------------
    public void StatusMsg(string msg, Brush? background = null, Brush? foreground = null)
    {
        StatusText.Text = msg;
        StatusBarMain.Background = background ?? SystemColors.ControlBrush;
        StatusText.Foreground = foreground ?? SystemColors.ControlTextBrush;
    }

    public void StatusReady() => StatusMsg(Loc.T("status.ready"));

    // ------------------------------------------------------------------
    // panel switching
    // ------------------------------------------------------------------
    private void ShowPage(Page page)
    {
        _page = page;
        UrlPage.Visibility = page == Page.Urls ? Visibility.Visible : Visibility.Collapsed;
        DownloadPage.Visibility = page == Page.Download ? Visibility.Visible : Visibility.Collapsed;
        ProcessPage.Visibility = page == Page.Process ? Visibility.Visible : Visibility.Collapsed;
        UpdateButtons();
    }

    public void UpdateButtons()
    {
        var running = ProcessPage.IsRunning;
        var busy = running || UrlPage.IsFetching;
        var hasUrls = DataUrl.Count > 0;

        BtnBack.IsEnabled = !busy && _page != Page.Urls;
        BtnForward.IsEnabled = !busy && hasUrls && _page == Page.Urls;
        BtnStart.IsEnabled = !busy && hasUrls && _page == Page.Download;
        BtnStop.IsEnabled = running;
        BtnClear.IsEnabled = !busy && hasUrls && _page == Page.Urls;

        MenuPaste.IsEnabled = !busy && _page == Page.Urls;
        MenuDelete.IsEnabled = !busy && _page == Page.Urls && UrlPage.HasSelection;
        MenuClearAll.IsEnabled = !busy && hasUrls && _page == Page.Urls;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (_page == Page.Process)
        {
            ShowPage(_pageBeforeProcess);
            StatusReady();
        }
        else if (_page == Page.Download)
        {
            ShowPage(Page.Urls);
            StatusReady();
        }
    }

    private void Forward_Click(object sender, RoutedEventArgs e)
    {
        if (_page != Page.Urls || DataUrl.Count == 0) return;
        ShowPage(Page.Download);
        DownloadPage.OnShown();
    }

    // ------------------------------------------------------------------
    // URL list notifications (changes_in_progress)
    // ------------------------------------------------------------------
    public void UrlListChanged()
    {
        DownloadPage.ClearDataList(changed: true);
        UpdateButtons();
    }

    // ------------------------------------------------------------------
    // processing
    // ------------------------------------------------------------------
    private void Start_Click(object sender, RoutedEventArgs e)
    {
        if (_page == Page.Download) DownloadPage.OnStart();
    }

    private void Stop_Click(object sender, RoutedEventArgs e)
    {
        if (!ProcessPage.IsRunning) return;
        ProcessPage.Stop();
        StatusMsg(Loc.T("status.stopping"), YellowBg, Brushes.Black);
    }

    /// <summary>Port of switch_to_processing().</summary>
    public async void SwitchToProcessing(IReadOnlyList<string> commands, IReadOnlyList<string> urls)
    {
        _pageBeforeProcess = _page == Page.Process ? _pageBeforeProcess : _page;
        ShowPage(Page.Process);
        StatusMsg(Loc.T("status.downloading"));

        var task = ProcessPage.RunAsync(commands, urls);
        UpdateButtons();
        await task;
        ProcessTerminated();
    }

    /// <summary>Port of process_terminated(): optional system shutdown or auto exit.</summary>
    private void ProcessTerminated()
    {
        UpdateButtons();
        if (ProcessPage.IsRunning) return;

        if (Settings.Shutdown) AutoShutdown();
        else if (Settings.AutoExit) AutoExitApp();
    }

    private void AutoExitApp()
    {
        if (!CountDownWindow.Ask(this, Loc.T("cd.exit_title"), Loc.T("cd.exit_msg"), 10)) return;
        _autoClosing = true;
        Close();
    }

    private void AutoShutdown()
    {
        if (!CountDownWindow.Ask(this, Loc.T("cd.shutdown_title"), Loc.T("cd.shutdown_msg"), 5)) return;

        // save everything first (write_option_before_exit)
        SaveWindowState();
        if (SystemShutdown.ShutdownSystem()) return;

        MessageBox.Show(this, Loc.T("msg.shutdown_error"), Loc.T("app.error_title"),
            MessageBoxButton.OK, MessageBoxImage.Error);
        ShowLogs("Shutdown.log");
    }

    // ------------------------------------------------------------------
    // menu: file
    // ------------------------------------------------------------------
    private void OpenDownloads_Click(object sender, RoutedEventArgs e) => OpenPath(Settings.DirDownload);

    private void ChangeOutputDir_Click(object sender, RoutedEventArgs e) => ChangeOutputDir();

    public void ChangeOutputDir()
    {
        var dlg = new OpenFolderDialog
        {
            Title = Loc.T("dlg.choose_outdir"),
            InitialDirectory = Settings.DirDownload,
        };
        if (dlg.ShowDialog(this) == true)
        {
            Settings.DirDownload = dlg.FolderName;
            UrlPage.SetOutputDir(dlg.FolderName);
            App.SaveSettings();
        }
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    // ------------------------------------------------------------------
    // menu: edit
    // ------------------------------------------------------------------
    private void Paste_Click(object sender, RoutedEventArgs e) => UrlPage.PasteFromClipboard();

    private void DeleteSelected_Click(object sender, RoutedEventArgs e) => UrlPage.DeleteSelected();

    private void ClearAll_Click(object sender, RoutedEventArgs e) => UrlPage.ClearAll();

    // ------------------------------------------------------------------
    // menu: tools
    // ------------------------------------------------------------------
    private bool CheckYtDlp()
    {
        if (Executables.Which(Settings.YtDlpCmd) is not null) return true;
        MessageBox.Show(this, Loc.T("err.ytdlp_missing"), Loc.T("app.error_title"),
            MessageBoxButton.OK, MessageBoxImage.Error);
        return false;
    }

    public bool EnsureYtDlp() => CheckYtDlp();

    private async void YtDlpVersion_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckYtDlp()) return;
        var res = await ProcessRunner.CaptureAsync($"\"{Settings.YtDlpCmd}\" --version");
        var text = res.StartError ?? (res.StdOut + res.StdErr).Trim();
        MessageBox.Show(this, Loc.F("msg.ytdlp_version", text, Settings.YtDlpCmd), "Vidtuber",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private async void YtDlpUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (!CheckYtDlp() || ProcessPage.IsRunning) return;
        if (MessageBox.Show(this, Loc.T("msg.ytdlp_update_confirm"), "Vidtuber",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        Cursor = System.Windows.Input.Cursors.Wait;
        StatusMsg(Loc.T("status.ytdlp_updating"));
        try
        {
            var res = await ProcessRunner.CaptureAsync($"\"{Settings.YtDlpCmd}\" -U");
            var text = res.StartError ?? (res.StdOut + res.StdErr).Trim();
            MessageBox.Show(this, text, Loc.T("title.ytdlp_update"), MessageBoxButton.OK,
                res.Failed ? MessageBoxImage.Warning : MessageBoxImage.Information);
        }
        finally
        {
            Cursor = null;
            StatusReady();
        }
    }

    private void OpenLogs_Click(object sender, RoutedEventArgs e) => ShowLogs(null);

    private LogsWindow? _logsWindow;

    /// <summary>Shows the log viewer (a single, non-modal instance), optionally selecting a log file.</summary>
    public void ShowLogs(string? fileName)
    {
        if (_logsWindow is null)
        {
            _logsWindow = new LogsWindow(AppPaths.LogDir) { Owner = this };
            _logsWindow.Closed += (_, _) => _logsWindow = null;
            _logsWindow.Show();
        }
        _logsWindow.SelectLog(fileName);
    }

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (ProcessPage.IsRunning || UrlPage.IsFetching) return;
        var oldLocale = Settings.LocaleName;
        var dlg = new SettingsWindow(Settings) { Owner = this };
        if (dlg.ShowDialog() != true) return;

        App.Settings.CopyFrom(dlg.Result);
        App.Settings.AutoExit = dlg.Result.AutoExit;   // session-only options
        App.Settings.Shutdown = dlg.Result.Shutdown;
        UrlPage.SetOutputDir(Settings.DirDownload);
        App.SaveSettings();
        DownloadPage.ClearDataList(changed: true);
        StatusMsg(Loc.T("status.settings_saved"));

        if (Settings.LocaleName != oldLocale)
        {
            // ask in the newly chosen language
            Loc.Init(Settings.LocaleName);
            var restart = MessageBox.Show(this, Loc.T("msg.restart_lang"), "Vidtuber",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
            Loc.Init(oldLocale); // the running UI keeps its language until the restart
            if (restart) RestartApp();
        }
    }

    /// <summary>Closes this instance (saving its state) and starts a new one.</summary>
    private void RestartApp()
    {
        _restarting = true;
        Close();
        if (IsLoaded && IsVisible)
        {
            _restarting = false; // closing was cancelled
            return;
        }
        App.StartNewInstance();
    }

    // ------------------------------------------------------------------
    // menu: help
    // ------------------------------------------------------------------
    private void ProjectPage_Click(object sender, RoutedEventArgs e) =>
        OpenPath("https://github.com/jeanslack/Vidtuber");

    private void YtDlpDocs_Click(object sender, RoutedEventArgs e) =>
        OpenPath("https://github.com/yt-dlp/yt-dlp#usage-and-options");

    private void About_Click(object sender, RoutedEventArgs e)
    {
        var ver = typeof(App).Assembly.GetName().Version?.ToString(3) ?? "0.1.0";
        MessageBox.Show(this, Loc.F("about.text", ver, AppPaths.ConfFile), Loc.T("menu.about"),
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    // ------------------------------------------------------------------
    // helpers
    // ------------------------------------------------------------------
    public void OpenPath(string path)
    {
        var err = Util.OpenPath(path);
        if (err is not null)
            MessageBox.Show(this, err, Loc.T("app.error_title"), MessageBoxButton.OK, MessageBoxImage.Error);
    }

    public void ViewLog(string fileName) => ShowLogs(fileName);

    private async void CheckExecutables()
    {
        var missing = new List<string>();
        if (Executables.Which(Settings.YtDlpCmd) is null) missing.Add("yt-dlp");
        if (Executables.Which(Settings.FfmpegCmd) is null) missing.Add("ffmpeg");
        if (Executables.Which(Settings.FfprobeCmd) is null) missing.Add("ffprobe");

        if (missing.Count == 0)
        {
            // ffmpeg exists, but does it start? (e.g. "shared" build without its DLLs)
            var err = await Executables.ProbeAsync(Settings.FfmpegCmd);
            if (err is null) return;
            StatusMsg(Loc.T("status.ffmpeg_broken"), YellowBg, Brushes.Black);
            MessageBox.Show(this, Loc.F("msg.ffmpeg_broken", err, Settings.FfmpegCmd),
                "Vidtuber", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var names = string.Join(", ", missing);
        StatusMsg(Loc.F("status.missing_exe", names), ErrorBg, WhiteFg);
        MessageBox.Show(this, Loc.F("msg.missing_exe", names, AppPaths.BinDir),
            "Vidtuber", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void RestoreWindowPlacement()
    {
        var size = Settings.WindowSize;
        Width = Math.Max(MinWidth, size[0]);
        Height = Math.Max(MinHeight, size[1]);

        var pos = Settings.WindowPosition;
        var vs = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
        if (pos[0] >= 0 && pos[1] >= 0 && vs.Contains(new Point(pos[0] + 50, pos[1] + 20)))
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = pos[0];
            Top = pos[1];
        }
        else
        {
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (ProcessPage.IsRunning)
        {
            if (Settings.AutoExit)
            {
                ProcessPage.Stop();
            }
            else if (MessageBox.Show(this, Loc.T("msg.running_exit"), "Vidtuber",
                         MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                ProcessPage.Stop();
            }
            else
            {
                e.Cancel = true;
                return;
            }
        }
        else if (Settings.WarnExiting && !Settings.AutoExit && !_restarting && !_autoClosing &&
                 MessageBox.Show(this, Loc.T("msg.confirm_exit"), "Vidtuber",
                     MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
        {
            e.Cancel = true;
            return;
        }

        UrlPage.CancelFetch();
        _logsWindow?.Close();
        SaveWindowState();

        if (Settings.ClearLogFiles) LogFile.ClearAll(AppPaths.LogDir);
        if (Settings.ClearCache) Util.ClearCache(Path.Combine(AppPaths.CacheDir, "tmp"));
    }

    private void SaveWindowState()
    {
        var bounds = WindowState == WindowState.Normal ? new Rect(Left, Top, Width, Height) : RestoreBounds;
        Settings.WindowSize = new[] { (int)bounds.Width, (int)bounds.Height };
        Settings.WindowPosition = new[] { (int)bounds.Left, (int)bounds.Top };
        DownloadPage.SaveState(Settings);
        App.SaveSettings();
    }
}
