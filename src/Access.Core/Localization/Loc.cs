using System.Globalization;

namespace Access.Core.Localization;

/// <summary>The numbers are saved in settings.json, so don't renumber.</summary>
public enum AppLanguage { System = 0, English = 1, Chinese = 2, Persian = 3 }

/// <summary>Something with its own name in each language, used as an argument of a message. ToString() is the English one.</summary>
public interface ILocalized { string Localized(); }

/// <summary>An exception whose message is shown to the user and can be translated. Message holds the English text.</summary>
public interface ILocalizedError { FormattableString Text { get; } }

public sealed class LocalizedException(FormattableString text) : InvalidOperationException(Loc.English(text)), ILocalizedError
{
    public FormattableString Text { get; } = text;
}

/// <summary>
/// Interface text in the chosen language. The English text written in the code is the key (as in gettext), so the code
/// stays readable and anything without a translation shows in English. Translations are in Translations.cs.
/// The activity log and the diagnostics report stay in English: they are read by whoever gets the bug report.
/// </summary>
public static class Loc
{
    /// <summary>What the user picked (System: follow Windows).</summary>
    public static AppLanguage Setting { get; private set; } = AppLanguage.System;
    /// <summary>The language in use; never System.</summary>
    public static AppLanguage Current { get; private set; } = AppLanguage.English;
    public static bool IsRightToLeft => Current == AppLanguage.Persian;

    /// <summary>Raised after the language in use changed.</summary>
    public static event Action? Changed;

    /// <summary>Alphabetical order in the current language (pinyin for Chinese).</summary>
    public static StringComparer Names { get; private set; } = StringComparer.InvariantCultureIgnoreCase;

    public static void SetLanguage(AppLanguage setting)
    {
        Setting = setting;
        var language = setting == AppLanguage.System ? FromCulture(CultureInfo.CurrentUICulture) : setting;
        if (language == Current) return;
        Current = language;
        Names = language switch
        {
            AppLanguage.Chinese => StringComparer.Create(CultureInfo.GetCultureInfo("zh-CN"), ignoreCase: true),
            AppLanguage.Persian => StringComparer.Create(CultureInfo.GetCultureInfo("fa-IR"), ignoreCase: true),
            _ => StringComparer.InvariantCultureIgnoreCase,
        };
        Changed?.Invoke();
    }

    public static AppLanguage FromCulture(CultureInfo culture) => culture.TwoLetterISOLanguageName switch
    {
        "zh" => AppLanguage.Chinese,
        "fa" => AppLanguage.Persian,
        _ => AppLanguage.English,
    };

    /// <summary>The translation of a fixed English text (or the text itself, if there is none).</summary>
    public static string T(string english) => Translate(english, Current);

    static string Translate(string english, AppLanguage language) =>
        language == AppLanguage.English || !Translations.Table.TryGetValue(english, out var t) ? english
        : language == AppLanguage.Chinese ? t.Chinese : t.Persian;

    /// <summary>The translation of an interpolated text: <c>Loc.F($"Switched to {place}.")</c> looks up "Switched to {0}.".</summary>
    public static string F(FormattableString text) => Format(text, Current);

    /// <summary>The same text in English, for logs and diagnostics.</summary>
    public static string English(FormattableString text) => Format(text, AppLanguage.English);

    static string Format(FormattableString text, AppLanguage language)
    {
        var args = text.GetArguments();
        var shown = new object?[args.Length];
        for (var i = 0; i < args.Length; i++) shown[i] = Argument(args[i], language);
        return string.Format(CultureInfo.InvariantCulture, Translate(text.Format, language), shown);
    }

    static object? Argument(object? arg, AppLanguage language)
    {
        var translate = language != AppLanguage.English;
        var s = arg switch
        {
            ILocalized l => translate ? l.Localized() : l.ToString(),
            FormattableString f => Format(f, language),
            ILocalizedError e => Format(e.Text, language),
            Exception e => e.Message,
            string str => str,
            _ => null,
        };
        if (s == null) return arg;
        return language == AppLanguage.Persian ? LeftToRight(s) : s;
    }

    /// <summary>
    /// Inside right-to-left text, keeps a Latin piece ("4.21 GB", an error message) in its own reading order by putting
    /// a left-to-right mark on either side. (WPF ignores the embedding characters, which would be the usual way.)
    /// Text that has right-to-left letters itself is left alone.
    /// </summary>
    public static string LeftToRight(string s) =>
        s.Length == 0 || s.Any(c => c is >= '\u0590' and <= '\u08FF') ? s : $"\u200E{s}\u200E";
}
