using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.Core.Tests.Naming;

public sealed class NamingScriptInterpreterTests
{
    private const string Recording = "NCIS__Sydney__Breathless_S02E07_26.11.03_22-15_sat1_55_TVOON_DE.HQ.mp4";
    private static readonly NamingScriptContext Context =
        NamingScriptContext.From(NameTemplateContextFactory.Create(Recording), @"C:\Private\Test\" + Recording);

    [Theory]
    [InlineData("""join(" - ", Series, EpisodeTitle)""", "NCIS Sydney - Breathless")]
    [InlineData("""join(" ", Series, "S" + pad2(Season) + "E" + pad(Episode, 2))""", "NCIS Sydney S02E07")]
    [InlineData("""if(contains(OriginalName, "TVOON"), upper(Sender), lower(Name))""", "SAT1")]
    [InlineData("""replace(substring("Ärger xyz", 0, 5), "Ä", "Ü")""", "Ürger")]
    [InlineData("""date("dd.MM.yyyy") + " " + AirTime""", "03.11.2026 22:15")]
    [InlineData("""coalesce(Edition, ReleaseYear, trim("  Ersatz  "))""", "Ersatz")]
    [InlineData("""ifPresent(ReleaseYear, substring("", 2, 3), Series)""", "NCIS Sydney")]
    [InlineData("""regexReplace("A__B____C", "_+", " ")""", "A B C")]
    [InlineData("""regexReplace("A02X", "([0-9]+)", "[$1]")""", "A[02]X")]
    [InlineData("""text(12) + " " + text(true) + " " + lower("ÄÖÜ")""", "12 true äöü")]
    public void LanguageWorksOnActualOtrNamingContext(string expression, string expected) =>
        Assert.Equal(expected, NamingScriptInterpreter.Evaluate(expression, Context));

    [Fact]
    public void UsesExplicitReleaseYearAndEditionButNeverTheBroadcastYear()
    {
        var source = NameTemplateContextFactory.Create("Blade_Runner_26.11.17_22-00_swiss1_125_TVOON_DE.HD.mp4");
        var explicitContext = NamingScriptContext.From(source with { Name = "Blade Runner (1982) - Final Cut" });
        Assert.Equal("Blade Runner|1982|Final Cut|2026-11-17",
            NamingScriptInterpreter.Evaluate("""join("|", Name, ReleaseYear, Edition, AirDate)""", explicitContext));
        Assert.Equal("", NamingScriptInterpreter.Evaluate("ReleaseYear", NamingScriptContext.From(source)));
        Assert.Equal(Recording, Context.OriginalName);
    }

    [Fact]
    public void PreservesExplicitMetadataOverOriginalFileNameParsing()
    {
        var context = NamingScriptContext.From(NameTemplateContextFactory.Create(Recording) with
        {
            Name = "Mein Serienname", Season = "3", Episode = "11", EpisodeTitle = "Mein Titel"
        });
        Assert.Equal("Mein Serienname S03E11 - Mein Titel",
            NamingScriptInterpreter.Evaluate("""Series + " S" + pad2(Season) + "E" + pad2(Episode) + " - " + EpisodeTitle""", context));
    }

    [Theory]
    [InlineData("""File.ReadAllText("C:\\test")""")]
    [InlineData("""if(false, Environment, "")""")]
    [InlineData("""upper()""")]
    [InlineData("""regexReplace("aaa", "(a)\\1", "b")""")]
    [InlineData("""regexReplace("abc", "(?<=a)b", "x")""")]
    [InlineData("""replace("abc", "", "a")""")]
    [InlineData("""substring("a", 1, 2)""")]
    [InlineData("""date("HH:mm")""")]
    public void RejectsInvalidAndUnapprovedOperations(string expression) =>
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Evaluate(expression, Context));

    [Fact]
    public void ReportsPositionAndEnforcesResourceLimits()
    {
        Assert.Equal(12, Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Validate("# Kommentar\nUnknown")).Position);
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Validate("#" + new string('Ä', 4096)));
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Validate(
            string.Concat(Enumerable.Repeat("trim(", 24)) + "Name" + new string(')', 24)));
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Validate(
            string.Join("+", Enumerable.Repeat("Name", 257))));
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Evaluate(
            """replace(OriginalName, "x", "xxxxxxxxxx")""", Context with { OriginalName = new string('x', 4096) }));
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Evaluate(
            "regexReplace(Name, \"" + new string('a', 257) + "\", \"x\")", Context));
        Assert.Throws<NamingScriptException>(() => NamingScriptInterpreter.Evaluate(
            """regexReplace(OriginalName, "x", "y")""", Context with { OriginalName = new string('x', 513) }));
    }
}
