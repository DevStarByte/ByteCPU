using System.Globalization;

namespace ByteGPU.Sim;

/// <summary>
/// Translations. Text is written in English in the code and looked up here by that English text,
/// so anything without a translation simply shows in English. The German tables live in Sim/Lang.
/// </summary>
public static class Loc
{
    public static readonly (string Code, string Name)[] Languages = [("en", "English"), ("de", "Deutsch")];

    /// <summary>"en" or "de".</summary>
    public static string Language { get; set; } = "en";

    public static bool German => Language == "de";

    /// <summary>The language to start in when the player never picked one: German on a German system.</summary>
    public static string SystemDefault() =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "de" ? "de" : "en";

    static Dictionary<string, string>? de;
    static Dictionary<string, string> De => de ??= De_.Build();

    /// <summary>The text in the current language.</summary>
    public static string T(string english)
    {
        if (!German || string.IsNullOrEmpty(english)) return english;
        return De.TryGetValue(english, out var t) ? t : english;
    }

    /// <summary>Translate a format string, then fill it: <c>F("Lesson {0}", n)</c>.</summary>
    public static string F(string englishFormat, params object?[] args) =>
        string.Format(CultureInfo.InvariantCulture, T(englishFormat), args);
}

/// <summary>
/// The German tables, one per part of the game (each in its own file in Sim/Lang). Keys are the exact
/// English text; format strings keep their {0} placeholders.
/// </summary>
static partial class De_
{
    public static Dictionary<string, string> Build()
    {
        var all = new Dictionary<string, string>();
        foreach (var table in new[] { Shell, Library, Guides, Content, Game, Screens })
            foreach (var (en, de) in table)
                all.TryAdd(en, de);
        return all;
    }
}
