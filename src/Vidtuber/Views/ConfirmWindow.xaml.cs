using System.Windows;

namespace Vidtuber.Views;

/// <summary>Shows and lets edit the commands before starting (port of confirm_dialog.py).</summary>
public partial class ConfirmWindow : Window
{
    public sealed class Entry
    {
        public string Header { get; init; } = "";
        public string Command { get; set; } = "";
    }

    private readonly IReadOnlyList<string> _original;
    private readonly IReadOnlyList<string> _urls;

    public List<string> Result { get; private set; } = new();

    public ConfirmWindow(IReadOnlyList<string> commands, IReadOnlyList<string> urls)
    {
        InitializeComponent();
        _original = commands;
        _urls = urls;
        Fill(commands);
    }

    private void Fill(IReadOnlyList<string> commands)
    {
        Items.ItemsSource = commands
            .Select((c, i) => new Entry
            {
                Header = $"{i + 1}. {(i < _urls.Count ? _urls[i] : "")}",
                Command = c.TrimEnd(),
            })
            .ToList();
    }

    private void Reset_Click(object sender, RoutedEventArgs e) => Fill(_original);

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        var entries = (List<Entry>)Items.ItemsSource;
        // keep the trailing space convention of from_api_to_cli
        Result = entries.Select(x => x.Command.Trim() + " ").ToList();
        if (Result.Any(r => r.Trim().Length == 0))
        {
            MessageBox.Show(this, Core.Loc.T("msg.cmd_empty"), "Vidtuber", MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }
}
