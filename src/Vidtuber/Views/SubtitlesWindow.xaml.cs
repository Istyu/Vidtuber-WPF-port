using System.Windows;
using Vidtuber.Core;

namespace Vidtuber.Views;

/// <summary>Subtitle options (port of vt_dialogs/subtitles_editor.py).</summary>
public partial class SubtitlesWindow : Window
{
    public SubtitleOptions Result { get; private set; }

    public SubtitlesWindow(SubtitleOptions current)
    {
        InitializeComponent();
        Result = current.Clone();
        ChkWrite.IsChecked = current.WriteSubtitles;
        TxtLangs.Text = string.Join(",", current.SubtitlesLangs);
        ChkAuto.IsChecked = current.WriteAutomaticSub;
        ChkEmbed.IsChecked = current.EmbedSubtitle;
        ChkSkip.IsChecked = current.SkipDownload;
        Options.IsEnabled = current.WriteSubtitles;
    }

    private void ChkWrite_Changed(object sender, RoutedEventArgs e)
    {
        if (Options is not null) Options.IsEnabled = ChkWrite.IsChecked == true;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        var write = ChkWrite.IsChecked == true;
        Result = new SubtitleOptions
        {
            WriteSubtitles = write,
            SubtitlesLangs = TxtLangs.Text
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .ToList(),
            WriteAutomaticSub = write && ChkAuto.IsChecked == true,
            EmbedSubtitle = write && ChkEmbed.IsChecked == true,
            SkipDownload = write && ChkSkip.IsChecked == true,
        };
        DialogResult = true;
    }
}
