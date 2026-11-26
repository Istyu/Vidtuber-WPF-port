using System.Windows;
using System.Windows.Controls;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>Log file viewer (port of vt_dialogs/showlogs.py).</summary>
public partial class LogsWindow : Window
{
    private readonly string _dir;

    public LogsWindow(string logDir)
    {
        InitializeComponent();
        _dir = logDir;
        Reload(null);
    }

    /// <summary>Selects the given log file (e.g. "Downloader.log"), if it exists.</summary>
    public void SelectLog(string? fileName)
    {
        Reload(fileName);
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
    }

    private void Reload(string? select)
    {
        select ??= LstLogs.SelectedItem as string;
        LstLogs.Items.Clear();
        if (Directory.Exists(_dir))
        {
            foreach (var f in Directory.EnumerateFiles(_dir, "*.log").Select(Path.GetFileName).Order(StringComparer.OrdinalIgnoreCase))
                LstLogs.Items.Add(f!);
        }

        if (LstLogs.Items.Count == 0)
        {
            TxtLog.Text = "";
            return;
        }
        var idx = select is null ? -1 : LstLogs.Items.IndexOf(select);
        LstLogs.SelectedIndex = idx >= 0 ? idx : 0;
        ShowSelected(); // also when the selection did not change
    }

    private void ShowSelected()
    {
        if (LstLogs.SelectedItem is not string name)
        {
            TxtLog.Text = "";
            return;
        }
        try
        {
            using var fs = new FileStream(Path.Combine(_dir, name), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var sr = new StreamReader(fs, System.Text.Encoding.UTF8);
            TxtLog.Text = sr.ReadToEnd();
            TxtLog.ScrollToEnd();
        }
        catch (IOException ex)
        {
            TxtLog.Text = ex.Message;
        }
    }

    private void LstLogs_SelectionChanged(object sender, SelectionChangedEventArgs e) => ShowSelected();

    private void Refresh_Click(object sender, RoutedEventArgs e) => Reload(null);

    private void Clear_Click(object sender, RoutedEventArgs e)
    {
        if (LstLogs.SelectedItem is not string name)
        {
            MessageBox.Show(this, Loc.T("logs.select"), "Vidtuber", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (MessageBox.Show(this, Loc.F("logs.clear_confirm", name), Loc.T("logs.confirm_title"),
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;
        try
        {
            File.WriteAllText(Path.Combine(_dir, name), string.Empty);
        }
        catch (IOException ex)
        {
            MessageBox.Show(this, ex.Message, Loc.T("app.error_title"), MessageBoxButton.OK, MessageBoxImage.Error);
        }
        Reload(name);
    }

    private void OpenFolder_Click(object sender, RoutedEventArgs e)
    {
        var err = Util.OpenPath(_dir);
        if (err is not null)
            MessageBox.Show(this, err, Loc.T("app.error_title"), MessageBoxButton.OK, MessageBoxImage.Error);
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
