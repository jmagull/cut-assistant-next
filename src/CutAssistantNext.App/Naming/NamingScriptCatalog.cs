using System.IO;
using System.Text.Json;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Naming;

internal sealed record NamingScript(string Id, string Name, string Description, int LanguageVersion, string Expression)
{
    public bool IsBuiltIn => Id.StartsWith("builtin-", StringComparison.Ordinal);
}

internal sealed record NamingScriptList(IReadOnlyList<NamingScript> Items, string? Warning = null);

internal sealed class NamingScriptCatalog
{
    private const int FileVersion = 1;
    private readonly string _path;

    private sealed record Document(int Version, List<NamingScript> Scripts);

    internal NamingScriptCatalog(string? path = null) =>
        _path = path ?? Path.Combine(Path.GetDirectoryName(NamingSettingsStore.GetDefaultSettingsFilePath())!,
            "naming-scripts.json");

    internal static IReadOnlyList<NamingScript> Examples { get; } = Array.AsReadOnly(new[]
    {
        Example("movie-year", "Film 1 – Titel und Erscheinungsjahr",
            "Verwendet ein vorhandenes Erscheinungsjahr.",
            """
            # Das Erscheinungsjahr ist vom Ausstrahlungsdatum unabhängig.
            join(" ", Name, ifPresent(ReleaseYear, "(" + ReleaseYear + ")", ""))
            """),
        Example("movie-date", "Film 2 – Titel und Ausstrahlungsdatum",
            "Formatiert das Ausstrahlungsdatum als TT.MM.JJJJ.",
            """
            # Bei unbekanntem Ausstrahlungsdatum bleibt nur der Titel.
            join(" ", Name, ifPresent(AirDate, "[" + date("dd.MM.yyyy") + "]", ""))
            """),
        Example("movie-edition", "Film 3 – Titel und Edition",
            "Ergänzt das bekannte Jahr und die vorhandene Edition.",
            """
            # Eine fehlende Edition erzeugt kein Trennzeichen.
            join(" - ", join(" ", Name, ifPresent(ReleaseYear, "(" + ReleaseYear + ")", "")), Edition)
            """),
        Example("series-number", "Serie 1 – Staffel und Folge",
            "Formatiert vollständige Nummern als S02E07.",
            """
            # Bei unvollständigen Nummern den Namen allein verwenden.
            join(" ", coalesce(Series, Name),
              ifPresent(Season, ifPresent(Episode, "S" + pad2(Season) + "E" + pad2(Episode), ""), ""))
            """),
        Example("series-title", "Serie 2 – Staffel, Folge und Folgentitel",
            "Ergänzt die Seriennummer und den Folgentitel.",
            """
            # Leere Felder erzeugen keine zusätzlichen Trennzeichen.
            join(" - ", join(" ", coalesce(Series, Name),
              ifPresent(Season, ifPresent(Episode, "S" + pad2(Season) + "E" + pad2(Episode), ""), "")), EpisodeTitle)
            """),
        Example("series-alternative", "Serie 3 – Alternative Nummerierung",
            "Verwendet die Schreibweise 02x07 mit Folgentitel.",
            """
            # Staffel und Folge mit x verbinden.
            join(" - ", join(" ", coalesce(Series, Name),
              ifPresent(Season, ifPresent(Episode, pad2(Season) + "x" + pad2(Episode), ""), "")), EpisodeTitle)
            """)
    });

    internal NamingScriptList Load()
    {
        try
        {
            return new(Examples.Concat(ReadOwn()).ToArray());
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        {
            return new(Examples, "Eigene Skripte konnten nicht geladen werden. " + error.Message);
        }
    }

    internal void Save(NamingScript script)
    {
        ValidateOwn(script);
        if (script.LanguageVersion != NamingScriptInterpreter.LanguageVersion)
            throw new ArgumentException("Die Sprachversion des Skripts wird nicht unterstützt.");
        NamingScriptInterpreter.Validate(script.Expression);
        Update(scripts =>
        {
            var index = scripts.FindIndex(item => item.Id == script.Id);
            if (index == -1) scripts.Add(script);
            else scripts[index] = script;
        });
    }

    internal void Delete(string id)
    {
        if (!Guid.TryParseExact(id, "N", out _))
            throw new ArgumentException("Mitgelieferte Beispiele sind schreibgeschützt.");
        Update(scripts => scripts.RemoveAll(item => item.Id == id));
    }

    private List<NamingScript> ReadOwn()
    {
        try
        {
            using var input = File.OpenRead(_path);
            var state = JsonSerializer.Deserialize<Document>(input);
            if (state is null || state.Version != FileVersion || state.Scripts is null ||
                state.Scripts.Any(s => s is null || !IsValidOwn(s)) ||
                state.Scripts.Select(s => s.Id).Distinct(StringComparer.Ordinal).Count() != state.Scripts.Count)
                throw new JsonException("Die Skriptdatei ist beschädigt oder verwendet eine unbekannte Dateiversion.");
            return state.Scripts;
        }
        catch (FileNotFoundException) { return []; }
        catch (DirectoryNotFoundException) { return []; }
    }

    private void Update(Action<List<NamingScript>> change)
    {
        var directory = Path.GetDirectoryName(_path)!;
        Directory.CreateDirectory(directory);
        using var gate = new FileStream(_path + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var scripts = ReadOwn();
        change(scripts);
        var temporary = Path.Combine(directory, $".naming-scripts-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(output, new Document(FileVersion, scripts),
                    new JsonSerializerOptions { WriteIndented = true });
                output.Flush(flushToDisk: true);
            }

            if (File.Exists(_path)) File.Replace(temporary, _path, null);
            else File.Move(temporary, _path);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static bool IsValidOwn(NamingScript script) =>
        Guid.TryParseExact(script.Id, "N", out _) && !string.IsNullOrWhiteSpace(script.Name) &&
        script.Description is not null && !string.IsNullOrWhiteSpace(script.Expression);

    private static void ValidateOwn(NamingScript script)
    {
        if (!IsValidOwn(script))
            throw new ArgumentException("Das eigene Skript benötigt einen Namen und einen Ausdruck.");
    }

    private static NamingScript Example(string id, string name, string description, string expression) =>
        new("builtin-" + id, name, description, NamingScriptInterpreter.LanguageVersion, expression);
}

internal enum NamingScriptTarget { MovieFileName, CutlistMovieName }

internal static class NamingScriptPreview
{
    internal static string Render(NamingScript script, NamingScriptContext context, NamingScriptTarget target)
    {
        if (script.LanguageVersion != NamingScriptInterpreter.LanguageVersion)
            throw new ArgumentException($"Sprachversion {script.LanguageVersion} wird nicht unterstützt.");
        var result = NamingScriptInterpreter.Evaluate(script.Expression, context);
        var fileName = OutputFileNameBuilder.BuildExactMovieFileName(result);
        return target == NamingScriptTarget.CutlistMovieName ? fileName[..^4] : fileName;
    }

    internal static string Describe(Exception error, string expression)
    {
        if (error is not NamingScriptException scriptError) return error.Message;
        var position = Math.Clamp(scriptError.Position, 0, expression.Length);
        var before = expression[..position];
        var lastNewline = before.LastIndexOf('\n');
        return $"Zeile {before.Count(c => c == '\n') + 1}, Spalte {position - lastNewline}. {scriptError.Message}";
    }
}
