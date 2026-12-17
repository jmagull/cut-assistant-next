using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace CutAssistantNext.Core.Naming;

public sealed record NamingScriptContext(
    string OriginalName, string? Name, string? Series, string? Season, string? Episode,
    string? EpisodeTitle, string? ReleaseYear, DateOnly? AirDate, string? AirTime,
    string? Sender, string? Edition)
{
    private static readonly Regex SeriesNamePattern = new(
        @"^(?<title>.+?)_(?:S(?<season>[0-9]{1,3})E(?<episode>[0-9]{1,4})|(?<season>[0-9]{1,3})x(?<episode>[0-9]{1,4}))_[0-9]{2}.[0-9]{2}.[0-9]{2}_",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.NonBacktracking);

    public static NamingScriptContext From(NameTemplateContext context, string? originalName = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        var fileName = (originalName ?? context.OriginalName ?? "").Replace('\\', '/').Split('/')[^1];
        var name = context.Name;
        string? releaseYear = null;
        string? edition = null;
        // Honor an explicit title annotation. The broadcast year is a separate field.
        if (name is { Length: <= NamingScriptInterpreter.MaxTextLength } &&
            Regex.Match(name, @"^(?<title>.+?) \((?<year>[0-9]{4})\)(?:\s+-\s+(?<edition>.+))?$", RegexOptions.NonBacktracking) is { Success: true } match)
        {
            name = match.Groups["title"].Value;
            releaseYear = match.Groups["year"].Value;
            edition = match.Groups["edition"] is { Success: true } group ? group.Value : null;
        }

        var series = context.Series;
        var season = context.Season;
        var episode = context.Episode;
        var episodeTitle = context.EpisodeTitle;
        if (fileName.Length <= NamingScriptInterpreter.MaxTextLength && SeriesNamePattern.Match(fileName) is { Success: true } seriesMatch)
        {
            season = PresentOr(season, seriesMatch.Groups["season"].Value);
            episode = PresentOr(episode, seriesMatch.Groups["episode"].Value);
            var raw = seriesMatch.Groups["title"].Value;
            if (OtrFileNameParser.TryParse(fileName, out var fromFile) && string.Equals(name, fromFile.Name, StringComparison.Ordinal))
            {
                // In this OTR form a final double underscore separates the episode title.
                var separator = raw.LastIndexOf("__", StringComparison.Ordinal);
                if (separator > 0 && separator + 2 < raw.Length)
                {
                    episodeTitle = PresentOr(episodeTitle, Normalize(raw[(separator + 2)..]));
                    raw = raw[..separator];
                }
                name = Normalize(raw);
            }
            series = PresentOr(series, name);
        }

        var validDate = DateOnly.TryParseExact(
            $"{context.Year}-{context.Month}-{context.Day}", "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var airDate);
        var airTime = !string.IsNullOrEmpty(context.Hour) && !string.IsNullOrEmpty(context.Minute)
            ? $"{context.Hour}:{context.Minute}" : null;
        return new(fileName, name, series, season, episode,
            episodeTitle, releaseYear, validDate ? airDate : null, airTime, context.Sender, edition);
    }

    private static string? PresentOr(string? value, string? fallback) =>
        string.IsNullOrWhiteSpace(value) ? fallback : value;

    private static string Normalize(string name) =>
        string.Join(' ', name.Split('_', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
}

public sealed class NamingScriptException(string message, int position)
    : Exception(message)
{
    public int Position { get; } = position;
}

public static class NamingScriptInterpreter
{
    public const int LanguageVersion = 1;
    public const int MaxScriptBytes = 8192;
    public const int MaxTextLength = 4096;
    private const int MaxNodes = 256;
    private const int MaxDepth = 24;
    private const int MaxPatternLength = 256;

    public static string Evaluate(string expression, NamingScriptContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return AsText(Evaluate(Parse(expression), context));
    }

    public static void Validate(string expression) => _ = Parse(expression);

    private static Node Parse(string expression)
    {
        ArgumentNullException.ThrowIfNull(expression);
        if (Encoding.UTF8.GetByteCount(expression) > MaxScriptBytes)
            throw new NamingScriptException("Das Skript darf höchstens 8 KiB belegen.", 0);
        return new Parser(expression).Parse();
    }

    private static object Evaluate(Node node, NamingScriptContext context)
    {
        try
        {
            return node switch
            {
                Literal l => l.Value,
                Field f => ReadField(f.Name, context),
                Concatenation c => Join("", c.Items.Select(item => Evaluate(item, context))),
                Call c => EvaluateCall(c, context),
                _ => throw new InvalidOperationException()
            };
        }
        catch (ArgumentException error)
        {
            throw new NamingScriptException(error.Message, node.Position);
        }
        catch (FormatException error)
        {
            throw new NamingScriptException(error.Message, node.Position);
        }
        catch (NotSupportedException)
        {
            throw new NamingScriptException("Dieser reguläre Ausdruck verwendet eine nicht unterstützte Konstruktion.", node.Position);
        }
        catch (RegexMatchTimeoutException)
        {
            throw new NamingScriptException("Der reguläre Ausdruck hat die Zeitgrenze überschritten.", node.Position);
        }
    }

    private static string ReadField(string field, NamingScriptContext c) => Limit((field switch
    {
        "OriginalName" => c.OriginalName,
        "Name" => c.Name,
        "Series" => c.Series,
        "Season" => c.Season,
        "Episode" => c.Episode,
        "EpisodeTitle" => c.EpisodeTitle,
        "Year" or "ReleaseYear" => c.ReleaseYear,
        "AirDate" => c.AirDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        "AirTime" => c.AirTime,
        "Sender" => c.Sender,
        "Edition" => c.Edition,
        _ => throw new ArgumentException($"Unbekanntes Feld „{field}“.")
    }) ?? "");

    private static object EvaluateCall(Call call, NamingScriptContext context)
    {
        var args = call.Args;
        object Value(int i) => Evaluate(args[i], context);
        string Text(int i) => AsText(Value(i));
        int Number(int i, int max)
        {
            if (int.TryParse(Text(i), NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value <= max)
                return value;
            throw new ArgumentException($"Argument {i + 1} von {call.Name} muss eine ganze Zahl zwischen 0 und {max} sein.");
        }

        return call.Name switch
        {
            "if" => Value(0) is bool test ? Value(test ? 1 : 2)
                : throw new ArgumentException("if erwartet als erstes Argument eine Bedingung."),
            "ifPresent" => Value(Present(Text(0)) ? 1 : 2),
            "coalesce" => args.Select(arg => AsText(Evaluate(arg, context))).FirstOrDefault(Present) ?? "",
            "text" => Text(0),
            "trim" => Text(0).Trim(),
            "upper" => Limit(Text(0).ToUpperInvariant()),
            "lower" => Limit(Text(0).ToLowerInvariant()),
            "pad" => Pad(Text(0), Number(1, 32)),
            "pad2" => Pad(Text(0), 2),
            "contains" => Text(0).Contains(Text(1), StringComparison.Ordinal),
            "equals" => string.Equals(Text(0), Text(1), StringComparison.Ordinal),
            "join" => Join(Text(0), args.Skip(1).Select(arg => Evaluate(arg, context)).Where(v => Present(AsText(v)))),
            "replace" => Replace(Text(0), Text(1), Text(2)),
            "substring" => Part(Text(0), Number(1, MaxTextLength), Number(2, MaxTextLength)),
            "date" => FormatDate(context.AirDate, Text(0)),
            "regexReplace" => ReplaceRegex(Text(0), Text(1), Text(2)),
            _ => throw new InvalidOperationException()
        };
    }

    private static bool Present(string value) => !string.IsNullOrWhiteSpace(value);
    private static string AsText(object value) => value switch
    {
        string s => Limit(s), bool b => b ? "true" : "false",
        int i => i.ToString(CultureInfo.InvariantCulture), _ => throw new InvalidOperationException()
    };

    private static string Limit(string value)
    {
        if (value.Length > MaxTextLength)
            throw new ArgumentException($"Ein Text darf höchstens {MaxTextLength} Zeichen umfassen.");
        return value;
    }

    private static void Append(StringBuilder into, ReadOnlySpan<char> text)
    {
        if (into.Length + text.Length > MaxTextLength)
            throw new ArgumentException($"Ein Text darf höchstens {MaxTextLength} Zeichen umfassen.");
        into.Append(text);
    }

    private static string Join(string separator, IEnumerable<object> items)
    {
        var builder = new StringBuilder();
        var first = true;
        foreach (var item in items)
        {
            if (!first) Append(builder, separator);
            Append(builder, AsText(item));
            first = false;
        }
        return builder.ToString();
    }

    private static string Pad(string value, int length)
    {
        if (value.Length == 0) return "";
        if (!value.All(char.IsAsciiDigit))
            throw new ArgumentException("pad und pad2 erwarten eine nichtnegative Zahl.");
        return value.PadLeft(length, '0');
    }

    private static string Part(string value, int start, int length)
    {
        if (start > value.Length || length > value.Length - start)
            throw new ArgumentException("substring liegt außerhalb des Textes.");
        return value.Substring(start, length);
    }

    private static string Replace(string value, string find, string replacement)
    {
        if (find.Length == 0) throw new ArgumentException("replace benötigt einen Suchtext.");
        var result = new StringBuilder();
        var start = 0;
        for (var index = value.IndexOf(find, start, StringComparison.Ordinal);
             index >= 0; index = value.IndexOf(find, start, StringComparison.Ordinal))
        {
            Append(result, value.AsSpan(start, index - start));
            Append(result, replacement);
            start = index + find.Length;
        }
        Append(result, value.AsSpan(start));
        return result.ToString();
    }

    private static string FormatDate(DateOnly? date, string format)
    {
        if (format.Length is < 2 or > 32 || !format.Any(c => c is 'd' or 'M' or 'y') ||
            format.Any(c => c is not ('d' or 'M' or 'y' or '.' or '-' or '_' or ' ')))
            throw new ArgumentException("date erwartet ein Datumsmuster aus d, M, y, Leerzeichen, Punkt, Bindestrich oder Unterstrich.");
        return date?.ToString(format, CultureInfo.InvariantCulture) ?? "";
    }

    private static string ReplaceRegex(string value, string pattern, string replacement)
    {
        if (pattern.Length is < 1 or > MaxPatternLength || replacement.Length > MaxPatternLength)
            throw new ArgumentException("Regex-Muster und Ersatz dürfen höchstens 256 Zeichen umfassen.");
        var regex = new Regex(pattern, RegexOptions.NonBacktracking | RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(100));
        var result = new StringBuilder();
        var start = 0;
        var count = 0;
        for (var match = regex.Match(value); match.Success; match = match.NextMatch())
        {
            if (++count > 512) throw new ArgumentException("Der reguläre Ausdruck hat mehr als 512 Treffer.");
            Append(result, value.AsSpan(start, match.Index - start));
            Append(result, match.Result(replacement));
            start = match.Index + match.Length;
        }
        Append(result, value.AsSpan(start));
        return result.ToString();
    }

    private abstract record Node(int Position);
    private sealed record Literal(int Position, object Value) : Node(Position);
    private sealed record Field(int Position, string Name) : Node(Position);
    private sealed record Call(int Position, string Name, List<Node> Args) : Node(Position);
    private sealed record Concatenation(int Position, List<Node> Items) : Node(Position);

    private sealed class Parser(string source)
    {
        private int _position;
        private int _nodes;

        internal Node Parse()
        {
            var expression = ParseExpression(1);
            SkipSpace();
            if (_position != source.Length) throw Error("Unerwartetes Zeichen.", _position);
            return expression;
        }

        private Node ParseExpression(int depth)
        {
            if (depth > MaxDepth) throw Error("Ausdrücke dürfen höchstens 24 Ebenen tief sein.", _position);
            var first = ParseAtom(depth);
            if (!Take('+')) return first;
            var items = new List<Node> { first };
            do { items.Add(ParseAtom(depth)); } while (Take('+'));
            Count(first.Position);
            return new Concatenation(first.Position, items);
        }

        private Node ParseAtom(int depth)
        {
            SkipSpace();
            var start = _position;
            Count(start);
            if (Take('('))
            {
                var nested = ParseExpression(depth + 1);
                Require(')');
                return nested;
            }
            if (Peek == '"') return new Literal(start, ParseString());
            if (char.IsAsciiDigit(Peek))
            {
                while (char.IsAsciiDigit(Peek)) _position++;
                if (int.TryParse(source.AsSpan(start, _position - start), NumberStyles.None, CultureInfo.InvariantCulture, out var number))
                    return new Literal(start, number);
                throw Error("Die Zahl ist zu groß.", start);
            }
            if (!char.IsAsciiLetter(Peek)) throw Error("Text, Feld oder Funktion erwartet.", start);
            _position++;
            while (char.IsAsciiLetterOrDigit(Peek)) _position++;
            var name = source[start.._position];
            if (!Take('('))
                return name switch
                {
                    "true" => new Literal(start, true),
                    "false" => new Literal(start, false),
                    "OriginalName" or "Name" or "Series" or "Season" or "Episode" or "EpisodeTitle" or "Year" or
                    "ReleaseYear" or "AirDate" or "AirTime" or "Sender" or "Edition" => new Field(start, name),
                    _ => throw Error($"Unbekanntes Feld „{name}“.", start)
                };

            var args = new List<Node>();
            if (!Take(')'))
            {
                do { args.Add(ParseExpression(depth + 1)); } while (Take(','));
                Require(')');
            }
            var (min, max) = name switch
            {
                "text" or "trim" or "upper" or "lower" or "pad2" or "date" => (1, 1),
                "pad" or "contains" or "equals" => (2, 2),
                "replace" or "substring" or "if" or "ifPresent" or "regexReplace" => (3, 3),
                "join" => (2, 32),
                "coalesce" => (1, 32),
                _ => throw Error($"Unbekannte Funktion „{name}“.", start)
            };
            if (args.Count < min || args.Count > max)
                throw Error(min == max ? $"{name} erwartet {min} Argument(e)." : $"{name} erwartet {min} bis {max} Argumente.", start);
            return new Call(start, name, args);
        }

        private string ParseString()
        {
            var start = _position++;
            var text = new StringBuilder();
            while (_position < source.Length)
            {
                var character = source[_position++];
                if (character == '"') return text.ToString();
                if (character == '\\')
                {
                    if (_position == source.Length) break;
                    character = source[_position++] switch
                    {
                        '"' => '"', '\\' => '\\',
                        _ => throw Error("Nur \\\\ und \\\" werden als Escape-Sequenzen unterstützt.", _position - 1)
                    };
                }
                if (char.IsControl(character)) throw Error("Steuerzeichen sind in Textliteralen unzulässig.", _position - 1);
                if (text.Length == MaxTextLength) throw Error("Das Textliteral ist zu lang.", start);
                text.Append(character);
            }
            throw Error("Das Textliteral ist nicht geschlossen.", start);
        }

        private void Count(int start)
        {
            if (++_nodes > MaxNodes) throw Error("Ein Skript darf höchstens 256 Ausdrucksknoten umfassen.", start);
        }

        private char Peek => _position < source.Length ? source[_position] : '\0';

        private bool Take(char expected)
        {
            SkipSpace();
            if (Peek != expected) return false;
            _position++;
            return true;
        }

        private void Require(char expected)
        {
            if (!Take(expected)) throw Error($"„{expected}“ erwartet.", _position);
        }

        private void SkipSpace()
        {
            while (_position < source.Length)
            {
                if (char.IsWhiteSpace(Peek)) { _position++; continue; }
                if (Peek != '#') return;
                while (_position < source.Length && Peek is not ('\r' or '\n')) _position++;
            }
        }

        private static NamingScriptException Error(string message, int position) => new(message, position);
    }
}
