using System.Globalization;
using System.Text;

namespace Vidtuber.Core;

/// <summary>Port of vt_io/make_filelog.py.</summary>
public static class LogFile
{
    private const string Sep =
        "\n---------------------------------------------------------------------------------------------\n";

    private const string TemplateSep =
        "=============================================================================================";

    private static readonly object Gate = new();

    private static readonly UTF8Encoding Utf8NoBom = new(false);

    private static string Now() =>
        DateTime.Now.ToString(CultureInfo.CurrentCulture);

    private static void Append(string logfile, string text)
    {
        lock (Gate)
        {
            try { File.AppendAllText(logfile, text, Utf8NoBom); }
            catch (IOException) { /* logging must never break the app */ }
        }
    }

    /// <summary>Writes an information message (loginfo).</summary>
    public static void Info(string logfile, string info, string url, bool useSep = true) =>
        Append(logfile, $"{(useSep ? Sep : "\n")}DATE: {Now()}\nURL: \"{url}\"\n{info}\n");

    /// <summary>Writes an error message (logerror).</summary>
    public static void Error(string logfile, string err, bool useSep = true) =>
        Append(logfile, $"{(useSep ? Sep : "\n")}DATE: {Now()}\n{err}\n");

    /// <summary>Writes a raw line.</summary>
    public static void Raw(string logfile, string text) => Append(logfile, text);

    /// <summary>Initializes a log file from the template (make_log_template).</summary>
    public static string MakeTemplate(string logfile, bool overwrite = true)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(logfile)!);
        var text = $"{TemplateSep}\n\n[PROGRAM NAME]: Vidtuber\n\n[SESSION DATE]: {Now()}\n\n" +
                   $"[LOGFILE LOCATION]: \"{logfile}\"\n";
        lock (Gate)
        {
            if (overwrite) File.WriteAllText(logfile, text, Utf8NoBom);
            else File.AppendAllText(logfile, text, Utf8NoBom);
        }
        return logfile;
    }

    /// <summary>Empties all *.log files (clearlogfiles option).</summary>
    public static void ClearAll(string logDir)
    {
        if (!Directory.Exists(logDir)) return;
        foreach (var f in Directory.EnumerateFiles(logDir, "*.log"))
        {
            try { File.WriteAllText(f, string.Empty); } catch (IOException) { }
        }
    }
}
