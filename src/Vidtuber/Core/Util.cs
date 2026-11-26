using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Vidtuber.Core;

/// <summary>Port of selected helpers from vt_utils/utils.py.</summary>
public static partial class Util
{
    private static readonly string[] Units = { "B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB", "ZiB", "YiB" };

    /// <summary>Human readable size, e.g. 9909043.2 -> "9.45MiB".</summary>
    public static string FormatBytes(double num)
    {
        if (num <= 0.0) return "0.00B";
        var exponent = (int)Math.Log(num, 1024.0);
        exponent = Math.Clamp(exponent, 0, Units.Length - 1);
        var value = num / Math.Pow(1024.0, exponent);
        return value.ToString("0.00", CultureInfo.InvariantCulture) + Units[exponent];
    }

    /// <summary>Milliseconds to "HH:MM:SS" (or "HH:MM:SS.mmm").</summary>
    public static string IntegerToTime(long integer, bool mills = true, bool rnd = false)
    {
        integer = Math.Max(integer, 0);
        if (!mills && rnd)
        {
            var remainder = integer % 1000;
            integer = remainder >= 500 ? integer + 1000 - remainder : integer - remainder;
        }
        var minutes = Math.DivRem(integer, 60000, out var secRemainder);
        var hours = Math.DivRem(minutes, 60, out minutes);

        if (mills)
        {
            var sec = (secRemainder / 1000.0).ToString("00.000", CultureInfo.InvariantCulture);
            return $"{hours:00}:{minutes:00}:{sec}";
        }
        return $"{hours:00}:{minutes:00}:{secRemainder / 1000:00}";
    }

    /// <summary>Opens a file or folder with the default application.</summary>
    public static string? OpenPath(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            return null;
        }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException or FileNotFoundException)
        {
            return ex.Message;
        }
    }

    [GeneratedRegex(@"^\s*\d+(\s*-\s*\d+)?(\s*,\s*\d+(\s*-\s*\d+)?)*\s*$")]
    private static partial Regex PlaylistItemsRegex();

    /// <summary>
    /// Validates a playlist index string such as "1,3,5-8".
    /// Returns null if valid, otherwise an error message.
    /// </summary>
    public static string? ValidatePlaylistItems(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (!PlaylistItemsRegex().IsMatch(text))
            return Loc.F("pl.err_format", text);

        var seen = new HashSet<int>();
        foreach (var part in text.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int start, end;
            if (part.Contains('-'))
            {
                var se = part.Split('-', StringSplitOptions.TrimEntries);
                start = int.Parse(se[0], CultureInfo.InvariantCulture);
                end = int.Parse(se[1], CultureInfo.InvariantCulture);
                if (start > end) return Loc.F("pl.err_range", start, end);
            }
            else
            {
                start = end = int.Parse(part, CultureInfo.InvariantCulture);
            }
            for (var i = start; i <= end; i++)
            {
                if (!seen.Add(i)) return Loc.F("pl.err_dup", i);
            }
        }
        return null;
    }

    /// <summary>Normalizes "1, 3 , 5 - 8" to "1,3,5-8".</summary>
    public static string NormalizePlaylistItems(string text) =>
        Regex.Replace(text ?? "", @"\s+", "");
}

public static partial class Util
{
    /// <summary>Deletes the content of the cache tmp folder (clearcache option, see gui_app.py OnExit).</summary>
    public static void ClearCache(string tmpDir)
    {
        if (!Directory.Exists(tmpDir)) return;
        foreach (var f in Directory.EnumerateFiles(tmpDir))
        {
            try { File.Delete(f); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
        foreach (var d in Directory.EnumerateDirectories(tmpDir))
        {
            try { Directory.Delete(d, recursive: true); } catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }
    }
}
