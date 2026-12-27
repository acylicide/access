using System.Globalization;
using System.Text.RegularExpressions;
using Access.Core.Localization;
using Access.Core.Tunnel;
using Access.Core.Windscribe;

namespace Access.Tests;

/// <summary>Loc is global, so these and the sort tests must not run at the same time.</summary>
[CollectionDefinition("Language", DisableParallelization = true)]
public class LanguageCollection;

[Collection("Language")]
public class LocalizationTests : IDisposable
{
    public void Dispose() => Loc.SetLanguage(AppLanguage.English);

    static string SourceFolder()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "Access.sln"))) d = d.Parent;
        return Path.Combine(d!.FullName, "src");
    }

    static IEnumerable<(string File, string Text)> Sources(string pattern) =>
        Directory.EnumerateFiles(SourceFolder(), pattern, SearchOption.AllDirectories)
            .Where(f => !f.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}") && Path.GetFileName(f) is not ("Loc.cs" or "Translations.cs" or "Tr.cs" or "UiPreview.cs"))
            .Select(f => (Path.GetFileName(f), File.ReadAllText(f).Replace("\r\n", "\n")));

    /// <summary>Every {v:Tr …} in the XAML.</summary>
    static IEnumerable<(string File, string Key)> XamlTexts() =>
        from s in Sources("*.xaml")
        from Match m in Regex.Matches(s.Text, @"\{v:Tr (?:'(?<t>[^']*)'|(?<t>[^}]*))\}")
        select (s.File, m.Groups["t"].Value.Replace(@"\\", @"\"));

    /// <summary>
    /// Every string literal in a statement that hands text to Loc, with interpolations numbered as FormattableString does.
    /// </summary>
    static IEnumerable<(string File, string Key)> CodeTexts()
    {
        const string sinks = @"Loc\.[TF]\(|SetStatus\(|LocalizedException\(|WindscribeApiException\(\$|StatusNote = |_statusNote = |ExitNote = |ReportError\(|Tr\.Bind\(|Text\(""";
        foreach (var (file, text) in Sources("*.cs"))
            foreach (Match start in Regex.Matches(text, sinks))
            {
                var statement = text[start.Index..text.IndexOf(";\n", start.Index, StringComparison.Ordinal)];
                foreach (Match m in Regex.Matches(statement, @"(?<i>\$?)""(?<t>(?:\\.|\{[^{}]*(?:\{[^{}]*\}[^{}]*)*\}|[^""\\{])*)"""))
                {
                    var key = Regex.Unescape(m.Groups["t"].Value);
                    if (m.Groups["i"].Length > 0)
                    {
                        var n = 0;
                        key = Regex.Replace(key, @"\{[^{}]*(?:\{[^{}]*\}[^{}]*)*\}", _ => $"{{{n++}}}");
                    }
                    if (Regex.IsMatch(key, @"[A-Za-z]{3}.*[ .…]|^[A-Z][a-z]+$")) yield return (file, key);
                }
            }
    }

    /// <summary>Found by the scan but not for the user to read: the app's name, colour keys, log lines, server errors.</summary>
    static readonly string[] NotTranslated = { "Access", "Text", "Muted", "Sign-in failed: ", "Sign-in (puzzle) failed: ", "HTTP {0} from {1}" };

    [Fact]
    public void Every_text_in_the_app_is_translated()
    {
        var xaml = XamlTexts().ToList();
        var code = CodeTexts().ToList();
        Assert.True(xaml.Count > 40, $"only {xaml.Count} texts found in XAML");
        Assert.True(code.Count > 50, $"only {code.Count} texts found in code");
        var missing = xaml.Concat(code).Where(t => !Translations.Table.ContainsKey(t.Key) && !NotTranslated.Contains(t.Key)).Select(t => $"{t.File}: {t.Key}").Distinct().ToList();
        Assert.True(missing.Count == 0, "No translation for:\n" + string.Join("\n", missing));
    }

    [Fact]
    public void Translations_keep_the_placeholders()
    {
        static string Holes(string s) => string.Join(" ", Regex.Matches(s, @"\{\d+\}").Select(m => m.Value).Order());
        foreach (var (key, (zh, fa)) in Translations.Table)
        {
            Assert.False(string.IsNullOrWhiteSpace(zh) || string.IsNullOrWhiteSpace(fa), key);
            Assert.True(Holes(key) == Holes(zh) && Holes(key) == Holes(fa), key);
        }
    }

    [Theory]
    [InlineData("zh-CN", AppLanguage.Chinese)]
    [InlineData("zh-TW", AppLanguage.Chinese)]
    [InlineData("fa-IR", AppLanguage.Persian)]
    [InlineData("de-DE", AppLanguage.English)]
    public void Windows_language_picks_ours(string culture, AppLanguage expected) =>
        Assert.Equal(expected, Loc.FromCulture(CultureInfo.GetCultureInfo(culture)));

    [Fact]
    public void Messages_translate_the_country_but_logs_stay_english()
    {
        var place = new ConnectTarget("Germany", "DE", 1, "Frankfurt – Castle", Array.Empty<string>()).Place;
        FormattableString message = $"Connected: {place}";
        Loc.SetLanguage(AppLanguage.Chinese);
        Assert.Equal("已连接：德国 – Frankfurt – Castle", Loc.F(message));
        Assert.Equal("Connected: Germany – Frankfurt – Castle", Loc.English(message));
    }

    [Fact]
    public void Errors_translate_inside_other_messages()
    {
        Exception ex = new LocalizedException($"The tunnel engine is restarting. Try again in a moment.");
        Loc.SetLanguage(AppLanguage.Chinese);
        Assert.Equal("无法切换服务器：隧道引擎正在重启。请稍后再试。", Loc.F($"Couldn't switch servers: {ex}"));
        Assert.Equal("The tunnel engine is restarting. Try again in a moment.", ex.Message);
        Assert.Equal("无法切换服务器：boom", Loc.F($"Couldn't switch servers: {new Exception("boom")}"));
    }

    [Fact]
    public void Persian_keeps_latin_pieces_in_their_own_order()
    {
        Loc.SetLanguage(AppLanguage.Persian);
        Assert.Equal("\u200E4.21 GB\u200E از \u200E10 GB\u200E", Loc.F($"{"4.21 GB"} of {"10 GB"}"));
    }

    [Fact]
    public void Unknown_texts_show_in_english()
    {
        Loc.SetLanguage(AppLanguage.Persian);
        Assert.Equal("Atlantis", Loc.T("Atlantis"));
    }

    [Fact]
    public void Chinese_names_sort_by_pinyin()
    {
        Loc.SetLanguage(AppLanguage.Chinese);
        string[] names = { "Germany", "Austria", "France", "Belgium" };   // 德国 déguó, 奥地利 àodìlì, 法国 fǎguó, 比利时 bǐlìshí
        var sorted = names.OrderBy(n => n, ServerSort.Comparer<string>(ServerSortMode.NameAscending, Loc.T, _ => null, _ => 0));
        Assert.Equal(new[] { "Austria", "Belgium", "Germany", "France" }, sorted);
    }
}
