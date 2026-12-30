using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

/// <summary>Edits only editorial INI values; the original cut and all unrecognised data are retained.</summary>
internal sealed class CutlistEditorialSession
{
    private readonly byte[] _original;
    private readonly CutlistUploadHistory _history;
    private readonly bool _owned;
    internal string Path { get; }
    internal CutlistDocument Document { get; }

    private CutlistEditorialSession(string path, byte[] bytes, CutlistDocument document, CutlistUploadHistory history, bool owned)
        => (Path, _original, Document, _history, _owned) = (path, bytes, document, history, owned);

    internal static CutlistEditorialSession Open(string path, string source, long? sourceSize, string rangeKey,
        string? protectedPath, CutlistUploadHistory history, CutlistSettings settings, string? ownDirectory)
    {
        if (!System.IO.Path.IsPathFullyQualified(path) ||
            !string.Equals(System.IO.Path.GetExtension(path), ".cutlist", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(path, protectedPath, StringComparison.OrdinalIgnoreCase) ||
            (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidDataException("Diese Cutlist ist geschützt und kann nicht bearbeitet werden.");
        path = System.IO.Path.GetFullPath(path);
        var bytes = File.ReadAllBytes(path);
        var document = CutlistFileReader.ReadBytes(bytes);
        var owned = history.IsOwn(document);
        var origin = history.ReadForeignOrigin(document);
        if (!string.Equals(System.IO.Path.GetFileName(source), document.General.ApplyToFile, StringComparison.OrdinalIgnoreCase) ||
            sourceSize is null || document.General.OriginalFileSizeBytes != sourceSize ||
            CutlistRangeSnapshot.Fingerprint(document.Cuts) != rangeKey ||
            origin == rangeKey ||
            !LocalCutlistImport.CanOverwriteSource(path, CutlistRecordingMatch.Exact, false,
                (owned, origin), document.Info.Author, settings.DefaultAuthor, ownDirectory))
            throw new InvalidDataException("Nur eine eigene, genau zu dieser Aufnahme und diesem Schnittstand passende Cutlist kann bearbeitet werden.");
        return new(path, bytes, document, history, owned);
    }

    internal CutlistDocument Save(CutlistInfoMetadata info)
    {
        var edited = Rewrite(_original, Document.Info, info);
        var result = CutlistFileReader.ReadBytes(edited);
        if (CutlistRangeSnapshot.Fingerprint(result.Cuts) != CutlistRangeSnapshot.Fingerprint(Document.Cuts) ||
            result.General.ApplyToFile != Document.General.ApplyToFile ||
            result.General.OriginalFileSizeBytes != Document.General.OriginalFileSizeBytes)
            throw new InvalidDataException("Die Aufnahmezuordnung oder Schnittgrenzen würden verändert.");
        var temp = Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            if ((File.GetAttributes(Path) & FileAttributes.ReparsePoint) != 0)
                throw Changed();
            // Verify while denying concurrent writers. Windows requires the handle
            // closed for replacement; the atomic backup below checks that race too.
            using (var current = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                if (current.Length != _original.Length) throw Changed();
                var bytes = new byte[_original.Length];
                current.ReadExactly(bytes);
                if (!bytes.AsSpan().SequenceEqual(_original)) throw Changed();
            }
            if (edited.AsSpan().SequenceEqual(_original)) return Document;
            using (var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                output.Write(edited);
                output.Flush(flushToDisk: true);
            }
            if (!File.ReadAllBytes(Path).AsSpan().SequenceEqual(_original)) throw Changed();
            var backup = temp + ".bak";
            File.Replace(temp, Path, backup);
            if (!File.ReadAllBytes(backup).AsSpan().SequenceEqual(_original))
            {
                // A concurrent replacement won the race. Do not lose that file;
                // restore it if our just-written version is still present.
                if (File.ReadAllBytes(Path).AsSpan().SequenceEqual(edited))
                    File.Replace(backup, Path, null);
                else throw new IOException("Die Cutlist wurde gleichzeitig geändert. Die vorherige Datei wurde gesichert: " + backup);
                throw Changed();
            }
            File.Delete(backup);
            if (_owned)
            {
                var origin = _history.ReadForeignOrigin(Document);
                if (origin is null || _history.RememberForeignOrigin(result, origin)) _history.RememberOwn(result);
            }
            return result;
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }

        static IOException Changed() => new("Die Cutlist wurde seit dem Öffnen verändert. Bitte erneut laden.");
    }

    internal static byte[] Rewrite(byte[] bytes, CutlistInfoMetadata before, CutlistInfoMetadata after)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encodings = new Encoding[] { new UTF32Encoding(false, true, true), new UTF32Encoding(true, true, true),
            new UTF8Encoding(true, true), new UnicodeEncoding(false, true, true), new UnicodeEncoding(true, true, true) };
        var encoding = encodings.FirstOrDefault(e => bytes.AsSpan().StartsWith(e.GetPreamble()));
        var bom = encoding?.GetPreamble() ?? [];
        string content;
        if (encoding is not null) content = encoding.GetString(bytes, bom.Length, bytes.Length - bom.Length);
        else
        {
            encoding = new UTF8Encoding(false, true);
            try { content = encoding.GetString(bytes); }
            catch (DecoderFallbackException)
            {
                encoding = Encoding.GetEncoding(1252, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
                content = encoding.GetString(bytes);
            }
        }
        var changes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        Add("Author", before.Author, after.Author);
        Add("SuggestedMovieName", before.SuggestedMovieName, after.SuggestedMovieName);
        Add("RatingByAuthor", before.RatingByAuthor.ToString(CultureInfo.InvariantCulture), after.RatingByAuthor.ToString(CultureInfo.InvariantCulture));
        Add("UserComment", before.UserComment, after.UserComment);
        Flag("EPGError", before.EpgError, after.EpgError);
        Add("ActualContent", before.ActualContent, after.ActualContent);
        Flag("MissingBeginning", before.MissingBeginning, after.MissingBeginning);
        Flag("MissingEnding", before.MissingEnding, after.MissingEnding);
        Flag("MissingVideo", before.MissingVideo, after.MissingVideo);
        Flag("MissingAudio", before.MissingAudio, after.MissingAudio);
        Flag("OtherError", before.OtherError, after.OtherError);
        Add("OtherErrorDescription", before.OtherErrorDescription, after.OtherErrorDescription);
        if (after.RatingByAuthor is < 0 or > 5) throw new InvalidDataException("Bitte eine Bewertung von 0 bis 5 wählen.");
        if (changes.Count == 0) return bytes;
        var lines = Regex.Matches(content, @"[^\r\n]*(?:\r\n|\n|\r|$)").Select(m => m.Value).Where(v => v.Length > 0).ToArray();
        var eol = Regex.Match(content, @"\r\n|\r|\n").Value;
        if (eol.Length == 0) eol = Environment.NewLine;
        var output = new StringBuilder();
        var inInfo = false;
        var sectionCount = 0;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var line in lines)
        {
            var trimmed = line.Trim();
            if (trimmed.StartsWith('[') && trimmed.EndsWith(']'))
            {
                if (inInfo) AppendMissing();
                inInfo = string.Equals(trimmed, "[Info]", StringComparison.OrdinalIgnoreCase);
                if (inInfo && ++sectionCount > 1) throw new InvalidDataException("Mehrdeutige Info-Abschnitte in der Cutlist.");
            }
            var separator = line.IndexOf('=');
            if (inInfo && separator >= 0 && changes.TryGetValue(line[..separator].Trim(), out var value))
            {
                var key = line[..separator].Trim();
                if (!seen.Add(key)) throw new InvalidDataException("Mehrdeutige Angaben in der Cutlist: " + key);
                output.Append(line[..(separator + 1)]).Append(value).Append(Regex.Match(line, @"(?:\r\n|\r|\n)$").Value);
            }
            else output.Append(line);
        }
        if (inInfo) AppendMissing();
        if (sectionCount != 1) throw new InvalidDataException("Kein eindeutiger Info-Abschnitt gefunden.");
        return [.. bom, .. encoding.GetBytes(output.ToString())];

        void AppendMissing()
        {
            foreach (var pair in changes.Where(pair => !seen.Contains(pair.Key)))
            {
                if (output.Length > 0 && output[^1] is not ('\r' or '\n')) output.Append(eol);
                output.Append(pair.Key).Append('=').Append(pair.Value).Append(eol);
            }
        }
        void Add(string key, string? old, string? value)
        {
            if ((old ?? "") == (value ?? "")) return;
            // Cutlist INI stores one value per line. Keep multiline input as one comment line.
            changes[key] = (value ?? "").Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ');
        }
        void Flag(string key, bool old, bool value) => Add(key, old ? "1" : "0", value ? "1" : "0");
    }
}