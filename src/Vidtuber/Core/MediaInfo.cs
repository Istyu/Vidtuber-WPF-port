using System.Globalization;
using System.Text.Json;

namespace Vidtuber.Core;

/// <summary>A single format code row (see dump_formats in io_tools.py).</summary>
public sealed class FormatInfo
{
    public string Id { get; init; } = "";
    public string Ext { get; init; } = "";
    public string Resolution { get; init; } = "";
    public string VCodec { get; init; } = "";
    public string Fps { get; init; } = "";
    public string ACodec { get; init; } = "";
    public string Lang { get; init; } = "";
    public string Size { get; init; } = "";
}

/// <summary>Data retrieved for one URL with `--flat-playlist --dump-single-json`.</summary>
public sealed class UrlInfo
{
    /// <summary>1-based position in the URL list (display only).</summary>
    public int Index { get; set; }
    public string Url { get; init; } = "";
    public string Title { get; init; } = "Unknown Title";
    public string Duration { get; init; } = "N/A";
    public string Domain { get; init; } = "Unknown Domain";
    public string UrlType { get; init; } = "Unknown Type";
    public List<FormatInfo> Formats { get; } = new();

    /// <summary>Port of ytdlp_dump_single_json + dump_formats.</summary>
    public static UrlInfo Parse(string url, string json)
    {
        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        string duration = "N/A";
        if (root.TryGetProperty("duration", out var d) && d.ValueKind == JsonValueKind.Number)
            duration = Util.IntegerToTime((long)Math.Round(d.GetDouble()) * 1000, mills: false);

        var info = new UrlInfo
        {
            Url = url,
            Title = Str(root, "title", "Unknown Title"),
            Domain = Str(root, "webpage_url_domain", "Unknown Domain"),
            UrlType = Str(root, "webpage_url_basename", "Unknown Type"),
            Duration = duration,
        };

        if (root.TryGetProperty("formats", out var formats) && formats.ValueKind == JsonValueKind.Array)
        {
            foreach (var f in formats.EnumerateArray())
            {
                var parts = Str(f, "format", "N/A").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var resolution = parts.Length > 1
                    ? string.Join(' ', parts.Skip(1)).Replace("-", "").Trim()
                    : "N/A";

                string size = "";
                if (f.TryGetProperty("filesize", out var fs) && fs.ValueKind == JsonValueKind.Number)
                    size = Util.FormatBytes(fs.GetDouble());

                info.Formats.Add(new FormatInfo
                {
                    Id = Str(f, "format_id", "None"),
                    Ext = Str(f, "ext", "N/A"),
                    Resolution = resolution,
                    VCodec = NoneToEmpty(Str(f, "vcodec", "")),
                    Fps = NoneToEmpty(Str(f, "fps", "")),
                    ACodec = NoneToEmpty(Str(f, "acodec", "")),
                    Lang = NoneToEmpty(Str(f, "language", "")),
                    Size = size,
                });
            }
        }
        return info;
    }

    private static string NoneToEmpty(string s) =>
        s.Equals("none", StringComparison.OrdinalIgnoreCase) ? "" : s;

    /// <summary>Returns the property as string whatever its JSON type is.</summary>
    private static string Str(JsonElement el, string name, string fallback)
    {
        if (!el.TryGetProperty(name, out var v)) return fallback;
        return v.ValueKind switch
        {
            JsonValueKind.String => v.GetString() ?? fallback,
            JsonValueKind.Number => v.TryGetInt64(out var i)
                ? i.ToString(CultureInfo.InvariantCulture)
                : v.GetDouble().ToString(CultureInfo.InvariantCulture),
            JsonValueKind.True => "True",
            JsonValueKind.False => "False",
            JsonValueKind.Null => "None",
            _ => v.GetRawText(),
        };
    }
}
