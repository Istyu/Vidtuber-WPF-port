using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>Playlist indexing (port of vt_dialogs/playlist_indexing.py).</summary>
public partial class PlaylistWindow : Window
{
    public sealed class Row : INotifyPropertyChanged
    {
        private bool _enabled;
        private string _items = "";

        public bool Enabled { get => _enabled; set => Set(ref _enabled, value); }
        public string Url { get; init; } = "";
        public string Title { get; init; } = "";
        public string UrlType { get; init; } = "";
        public string Items { get => _items; set => Set(ref _items, value); }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Set<T>(ref T field, T value, [CallerMemberName] string? name = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value)) return;
            field = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    private readonly List<Row> _rows;
    private bool _statusIsError;

    /// <summary>url -> (playlist items, yes-playlist)</summary>
    public Dictionary<string, (string Items, bool YesPlaylist)> Result { get; } = new();

    public PlaylistWindow(IEnumerable<UrlInfo> urls, IReadOnlyDictionary<string, (string Items, bool YesPlaylist)> current)
    {
        InitializeComponent();
        _rows = urls.Select(u =>
        {
            var has = current.TryGetValue(u.Url, out var v);
            return new Row
            {
                Url = u.Url,
                Title = u.Title,
                UrlType = u.UrlType,
                Enabled = has && v.YesPlaylist,
                Items = has ? v.Items : "",
            };
        }).ToList();
        RowsGrid.ItemsSource = _rows;
        UpdateAddControls();
    }

    // ------------------------------------------------------------------
    // Index / Range controls
    // ------------------------------------------------------------------
    private void RowsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) => UpdateAddControls();

    private void UpdateAddControls()
    {
        var sel = RowsGrid.SelectedItem is Row;
        TxtIndex.IsEnabled = BtnAddIndex.IsEnabled = TxtRange.IsEnabled = BtnAddRange.IsEnabled = sel;
    }

    private void Digits_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !e.Text.All(char.IsAsciiDigit);

    /// <summary>on_index: the range end follows the start index.</summary>
    private void TxtIndex_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (TxtRange is null) return; // during InitializeComponent
        if (ReadNumber(TxtIndex) is { } start && (ReadNumber(TxtRange) is not { } end || end <= start))
            TxtRange.Text = (start + 1).ToString(CultureInfo.InvariantCulture);
    }

    private static int? ReadNumber(TextBox box) =>
        int.TryParse(box.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var v) && v > 0 ? v : null;

    private void AddIndex_Click(object sender, RoutedEventArgs e)
    {
        if (RowsGrid.SelectedItem is not Row row) return;
        if (ReadNumber(TxtIndex) is not { } idx)
        {
            ShowStatus(Loc.T("pl.err_number"), error: true);
            return;
        }
        AddEntry(row, idx, idx, idx.ToString(CultureInfo.InvariantCulture));
        if (!_statusIsError) ShowStatus(Loc.F("pl.added_index", idx), error: false);
    }

    private void AddRange_Click(object sender, RoutedEventArgs e)
    {
        if (RowsGrid.SelectedItem is not Row row) return;
        if (ReadNumber(TxtIndex) is not { } from || ReadNumber(TxtRange) is not { } to)
        {
            ShowStatus(Loc.T("pl.err_number"), error: true);
            return;
        }
        if (from > to)
        {
            ShowStatus(Loc.F("pl.err_range", from, to), error: true);
            return;
        }
        AddEntry(row, from, to, $"{from}-{to}");
        if (!_statusIsError) ShowStatus(Loc.F("pl.added_range", from, to), error: false);
    }


    /// <summary>Appends an index or range to the row (check_duplicated_indexes + on_add_*).</summary>
    private void AddEntry(Row row, int from, int to, string entry)
    {
        RowsGrid.CommitEdit();
        var current = Util.NormalizePlaylistItems(row.Items);
        if (current.Length > 0)
        {
            var err = Util.ValidatePlaylistItems(current);
            if (err is not null)
            {
                ShowStatus(err, error: true);
                return;
            }
            var existing = ExpandItems(current);
            if (Enumerable.Range(from, to - from + 1).Any(existing.Contains))
            {
                ShowStatus(from == to ? Loc.F("pl.err_idx_exists", entry) : Loc.F("pl.err_range_exists", entry),
                    error: true);
                return;
            }
        }
        row.Items = current.Length > 0 ? $"{current},{entry}" : entry;
        row.Enabled = true; // adding an index auto-checks the row
        _statusIsError = false;
    }

    private static HashSet<int> ExpandItems(string items)
    {
        var set = new HashSet<int>();
        foreach (var part in items.Split(',', StringSplitOptions.RemoveEmptyEntries))
        {
            var se = part.Split('-');
            var a = int.Parse(se[0], CultureInfo.InvariantCulture);
            var b = se.Length > 1 ? int.Parse(se[1], CultureInfo.InvariantCulture) : a;
            for (var i = a; i <= b; i++) set.Add(i);
        }
        return set;
    }

    private void ShowStatus(string msg, bool error)
    {
        _statusIsError = error;
        LblStatus.Text = msg;
        LblStatus.Foreground = error ? Brushes.Red : SystemColors.ControlTextBrush;
    }

    private void Readme_Click(object sender, RoutedEventArgs e) =>
        MessageBox.Show(this, Loc.T("pl.readme_text"), Loc.T("pl.readme"), MessageBoxButton.OK,
            MessageBoxImage.Information);

    // ------------------------------------------------------------------
    // buttons
    // ------------------------------------------------------------------
    private void ClearAll_Click(object sender, RoutedEventArgs e)
    {
        RowsGrid.CancelEdit();
        foreach (var r in _rows)
        {
            r.Enabled = false;
            r.Items = "";
        }
        TxtIndex.Text = "1";
        TxtRange.Text = "2";
        ShowStatus(Loc.T("pl.add_group"), error: false);
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        RowsGrid.CommitEdit();
        RowsGrid.CommitEdit();

        foreach (var r in _rows)
        {
            var items = Util.NormalizePlaylistItems(r.Items);
            // unchecked rows are skipped; a typed index implies downloading the playlist
            if (!r.Enabled && items.Length == 0) continue;

            var err = Util.ValidatePlaylistItems(items);
            if (err is not null)
            {
                MessageBox.Show(this, $"{r.Url}\n\n{err}", "Vidtuber", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Result[r.Url] = (items, true);
        }
        DialogResult = true;
    }
}
