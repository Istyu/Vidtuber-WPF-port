using System.Globalization;
using System.Windows.Markup;

namespace Vidtuber.Core;

/// <summary>
/// Simple localization (replacement of the gettext catalogs of the original program).
/// Supported languages: English (en), German (de), Hungarian (hu).
/// The language is chosen once at startup; changing it needs a restart,
/// as in the original program.
/// </summary>
public static class Loc
{
    /// <summary>Value of the "locale_name" setting meaning "use the system language".</summary>
    public const string Default = "Default";

    /// <summary>Selectable languages: setting value -> native display name.</summary>
    public static readonly (string Code, string Name)[] Languages =
    {
        ("en_US", "English"),
        ("de_DE", "Deutsch"),
        ("hu_HU", "Magyar"),
    };

    private static int _index; // 0 = en, 1 = de, 2 = hu

    /// <summary>Two-letter code of the active language.</summary>
    public static string Current => _index switch { 1 => "de", 2 => "hu", _ => "en" };

    /// <summary>
    /// Sets the language from a locale name such as "Default", "en_US", "de_DE", "hu_HU"
    /// (the original program's canonical form; "de" or "hu-HU" also work).
    /// </summary>
    public static void Init(string? localeName)
    {
        var name = string.IsNullOrWhiteSpace(localeName) || localeName == Default
            ? CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
            : localeName;

        _index = name.ToLowerInvariant()[..Math.Min(2, name.Length)] switch
        {
            "de" => 1,
            "hu" => 2,
            _ => 0,
        };
    }

    /// <summary>Translates a key; falls back to English, then to the key itself.</summary>
    public static string T(string key)
    {
        if (!Strings.Table.TryGetValue(key, out var s)) return key;
        var text = s[_index];
        return string.IsNullOrEmpty(text) ? s[0] : text;
    }

    /// <summary>Translates a key and formats it with string.Format.</summary>
    public static string F(string key, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, T(key), args);
}

/// <summary>
/// XAML markup extension: <c>Text="{l:Tr menu.file}"</c>.
/// </summary>
[MarkupExtensionReturnType(typeof(string))]
public sealed class TrExtension : MarkupExtension
{
    public TrExtension() { }

    public TrExtension(string key) => Key = key;

    [ConstructorArgument("key")]
    public string Key { get; set; } = "";

    public override object ProvideValue(IServiceProvider serviceProvider) => Loc.T(Key);
}
