using System.Windows;
using System.Windows.Threading;

namespace Vidtuber.Views;

/// <summary>
/// Countdown dialog (port of CountDownDlg in vt_dialogs/widget_utils.py):
/// when the time is up it closes with OK, unless the user cancels it.
/// </summary>
public partial class CountDownWindow : Window
{
    private readonly string _message;
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    private int _remaining;

    private CountDownWindow(string title, string message, int seconds)
    {
        InitializeComponent();
        Title = title;
        _message = message;
        _remaining = seconds;
        UpdateText();
        _timer.Tick += (_, _) =>
        {
            _remaining--;
            if (_remaining <= 0)
            {
                _timer.Stop();
                DialogResult = true;
                return;
            }
            UpdateText();
        };
        Loaded += (_, _) => _timer.Start();
        Closed += (_, _) => _timer.Stop();
    }

    private void UpdateText() => TxtMessage.Text = string.Format(_message, _remaining);

    private void Ok_Click(object sender, RoutedEventArgs e) => DialogResult = true;

    /// <summary>Shows the countdown; returns true when it expired or OK was pressed.</summary>
    public static bool Ask(Window owner, string title, string message, int seconds)
    {
        var dlg = new CountDownWindow(title, message, seconds);
        if (owner.IsVisible) dlg.Owner = owner;
        else dlg.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        return dlg.ShowDialog() == true;
    }
}
