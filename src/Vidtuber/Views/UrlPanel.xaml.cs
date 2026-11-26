using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>URL list panel (port of vt_panels/textdrop.py).</summary>
public partial class UrlPanel : UserControl
{
    private MainWindow _main = null!;
    private CancellationTokenSource? _cts;

    public ObservableCollection<UrlInfo> Items { get; } = new();

    public bool IsFetching { get; private set; }

    public bool HasSelection => UrlList.SelectedItems.Count > 0;

    public UrlPanel()
    {
        InitializeComponent();
    }

    public void Attach(MainWindow main)
    {
        _main = main;
        SetOutputDir(App.Settings.DirDownload);
    }

    public void SetOutputDir(string path) => TxtOutputDir.Text = path;

    // ------------------------------------------------------------------
    // input: drag & drop, paste, manual entry
    // ------------------------------------------------------------------
    private void UrlList_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = !IsFetching && (e.Data.GetDataPresent(DataFormats.UnicodeText) ||
                                    e.Data.GetDataPresent(DataFormats.Text))
            ? DragDropEffects.Copy
            : DragDropEffects.None;
        e.Handled = true;
    }

    private async void UrlList_Drop(object sender, DragEventArgs e)
    {
        var text = e.Data.GetData(DataFormats.UnicodeText) as string ?? e.Data.GetData(DataFormats.Text) as string;
        if (!string.IsNullOrWhiteSpace(text)) await AddUrlsAsync(text);
    }

    public async void PasteFromClipboard()
    {
        if (IsFetching) return;
        string text;
        try
        {
            text = Clipboard.ContainsText() ? Clipboard.GetText() : "";
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            return; // clipboard busy
        }
        if (!string.IsNullOrWhiteSpace(text)) await AddUrlsAsync(text);
    }

    private async void Add_Click(object sender, RoutedEventArgs e)
    {
        var text = TxtUrl.Text;
        if (string.IsNullOrWhiteSpace(text)) return;
        TxtUrl.Clear();
        await AddUrlsAsync(text);
    }

    private void TxtUrl_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) Add_Click(sender, e);
    }

    private void UrlList_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.V && Keyboard.Modifiers == ModifierKeys.Control)
        {
            PasteFromClipboard();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete && Keyboard.Modifiers == ModifierKeys.Shift)
        {
            ClearAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Delete)
        {
            DeleteSelected();
            e.Handled = true;
        }
    }

    // ------------------------------------------------------------------
    // data retrieval (dropUpdate + ytdlp_dump_single_json)
    // ------------------------------------------------------------------
    public async Task AddUrlsAsync(string text)
    {
        if (IsFetching || !_main.EnsureYtDlp()) return;

        var tokens = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        var logfile = LogFile.MakeTemplate(Path.Combine(AppPaths.LogDir, "Drag_And_Drop.log"));
        var errors = false;
        var rejected = new List<string>();
        var added = 0;

        _cts = new CancellationTokenSource();
        IsFetching = true;
        FetchBar.Visibility = Visibility.Visible;
        UrlList.IsEnabled = TxtUrl.IsEnabled = BtnAdd.IsEnabled = BtnChangeDir.IsEnabled = false;
        _main.UpdateButtons();

        try
        {
            foreach (var url in tokens)
            {
                if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || string.IsNullOrEmpty(uri.Host))
                {
                    rejected.Add(url);
                    continue;
                }
                if (Items.Any(i => i.Url == url)) continue;

                FetchText.Text = Loc.F("url.fetching_url", url);
                _main.StatusMsg(Loc.T("url.fetching"));

                var cmd = CommandBuilder.DumpJsonCommand(App.Settings) + $"\"{url}\"";
                LogFile.Info(logfile, $"INFO: VIDTUBER COMMAND: {cmd}", url);

                var res = await ProcessRunner.CaptureAsync(cmd, _cts.Token);

                if (res.Cancelled)
                {
                    LogFile.Error(logfile, "WARNING: [VIDTUBER]: STOP command received by signal event.", useSep: false);
                    break;
                }
                if (res.StartError is not null)
                {
                    LogFile.Error(logfile, $"[VIDTUBER]: ERROR: {res.StartError}", useSep: false);
                    errors = true;
                    break;
                }
                if (!string.IsNullOrWhiteSpace(res.StdErr))
                    LogFile.Error(logfile, $"[YT-DLP]: {res.StdErr}", useSep: false);
                if (res.ExitCode != 0)
                {
                    errors = true;
                    continue;
                }

                UrlInfo info;
                try
                {
                    info = UrlInfo.Parse(url, res.StdOut);
                }
                catch (JsonException ex)
                {
                    LogFile.Error(logfile, $"[VIDTUBER]: JSON Decoding ERROR: {ex.Message}", useSep: false);
                    errors = true;
                    continue;
                }

                info.Index = Items.Count + 1;
                Items.Add(info);
                added++;
            }
        }
        finally
        {
            _cts.Dispose();
            _cts = null;
            IsFetching = false;
            FetchBar.Visibility = Visibility.Collapsed;
            UrlList.IsEnabled = TxtUrl.IsEnabled = BtnAdd.IsEnabled = BtnChangeDir.IsEnabled = true;
        }

        if (added > 0)
        {
            UrlList.SelectedIndex = Items.Count - 1;
            UrlList.ScrollIntoView(UrlList.SelectedItem);
            _main.UrlListChanged();
        }
        _main.UpdateButtons();
        _main.StatusReady();

        if (rejected.Count > 0)
        {
            MessageBox.Show(_main,
                Loc.F("msg.rejected", string.Join("\n", rejected.Take(15)) + (rejected.Count > 15 ? "\n..." : "")),
                "Vidtuber", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        if (errors)
        {
            if (MessageBox.Show(_main, Loc.T("msg.fetch_errors"), "Vidtuber", MessageBoxButton.YesNo, MessageBoxImage.Error) == MessageBoxResult.Yes)
            {
                _main.ViewLog("Drag_And_Drop.log");
            }
        }
    }

    public void CancelFetch() => _cts?.Cancel();

    private void CancelFetch_Click(object sender, RoutedEventArgs e) => CancelFetch();

    // ------------------------------------------------------------------
    // list editing
    // ------------------------------------------------------------------
    public void DeleteSelected()
    {
        if (IsFetching || UrlList.SelectedItems.Count == 0) return;
        var selected = UrlList.SelectedItems.Cast<UrlInfo>().ToList();
        var firstIndex = UrlList.SelectedIndex;
        foreach (var item in selected) Items.Remove(item);
        Renumber();
        if (Items.Count > 0) UrlList.SelectedIndex = Math.Clamp(firstIndex - 1, 0, Items.Count - 1);
        _main.UrlListChanged();
    }

    public void ClearAll()
    {
        if (IsFetching || Items.Count == 0) return;
        Items.Clear();
        _main.UrlListChanged();
    }

    private void Renumber()
    {
        for (var i = 0; i < Items.Count; i++) Items[i].Index = i + 1;
        UrlList.Items.Refresh();
    }

    private void UrlList_SelectionChanged(object sender, SelectionChangedEventArgs e) => _main?.UpdateButtons();

    // ------------------------------------------------------------------
    // context menu
    // ------------------------------------------------------------------
    private void ContextMenu_Opened(object sender, RoutedEventArgs e)
    {
        CtxPaste.IsEnabled = !IsFetching;
        CtxDelete.IsEnabled = !IsFetching && HasSelection;
        CtxClear.IsEnabled = !IsFetching && Items.Count > 0;
        CtxCopy.IsEnabled = CtxOpen.IsEnabled = UrlList.SelectedItem is not null;
    }

    private void Paste_Click(object sender, RoutedEventArgs e) => PasteFromClipboard();
    private void Delete_Click(object sender, RoutedEventArgs e) => DeleteSelected();
    private void Clear_Click(object sender, RoutedEventArgs e) => ClearAll();

    private void CopyUrl_Click(object sender, RoutedEventArgs e)
    {
        if (UrlList.SelectedItem is UrlInfo info)
        {
            try { Clipboard.SetText(info.Url); }
            catch (System.Runtime.InteropServices.ExternalException) { }
        }
    }

    private void OpenUrl_Click(object sender, RoutedEventArgs e)
    {
        if (UrlList.SelectedItem is UrlInfo info) _main.OpenPath(info.Url);
    }

    private void ChangeDir_Click(object sender, RoutedEventArgs e) => _main.ChangeOutputDir();
}
