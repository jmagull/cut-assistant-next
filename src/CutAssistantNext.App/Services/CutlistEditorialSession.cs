using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

/// <summary>Edits an identified own Cutlist, preserving the original INI and unrelated metadata.</summary>
internal sealed class CutlistEditorialSession
{
    private readonly byte[] _original;
    private readonly CutlistUploadHistory _history;
    private readonly bool _owned;
    private readonly bool _newFile;
    internal string Path { get; }
    internal CutlistDocument Document { get; }
    internal bool CreatesNewFile => _newFile;

    private CutlistEditorialSession(string path, byte[] bytes, CutlistDocument document, CutlistUploadHistory history,
        bool owned, bool newFile = false)
        => (Path, _original, Document, _history, _owned, _newFile) = (path, bytes, document, history, owned, newFile);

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

    internal static CutlistEditorialSession OpenServerCopy(string path, string source, long? sourceSize,
        byte[] bytes, CutlistUploadHistory history)
    {
        var target = CutlistOutputTargetResolver.ResolveSaveAs(path);
        var document = CutlistFileReader.ReadBytes(bytes);
        if (sourceSize is null || sourceSize != document.General.OriginalFileSizeBytes ||
            !string.Equals(System.IO.Path.GetFileName(source), document.General.ApplyToFile, StringComparison.OrdinalIgnoreCase) ||
            !history.IsOwn(document) || history.ReadForeignOrigin(document) == CutlistRangeSnapshot.Fingerprint(document.Cuts))
            throw new InvalidDataException("Nur eine nachweislich eigene, genau passende Server-Cutlist kann bearbeitet werden.");
        // An identical own local copy can be edited in place. Any other existing
        // file may contain independent changes; never replace it using server bytes.
        if (target.Exists)
        {
            if ((File.GetAttributes(target.FilePath) & FileAttributes.ReparsePoint) != 0)
                throw new IOException("Die Cutlist existiert bereits. Bitte unter einem freien Dateinamen speichern.");
            var localBytes = File.ReadAllBytes(target.FilePath);
            if (!localBytes.AsSpan().SequenceEqual(bytes))
            {
                CutlistDocument local;
                try { local = CutlistFileReader.ReadBytes(localBytes, maximumCuts: 10000); }
                catch (Exception error) when (error is FormatException or InvalidDataException or ArgumentException)
                { throw new IOException("Die Cutlist existiert bereits. Bitte unter einem freien Dateinamen speichern.", error); }
                if (!history.IsOwn(local) || !CutlistServerOwnership.SameOwnRevision(local, document) ||
                    history.ReadForeignOrigin(local) != history.ReadForeignOrigin(document))
                    throw new IOException("Die Cutlist existiert bereits. Bitte unter einem freien Dateinamen speichern.");
                // Preserve technical options and unknown local metadata rather than
                // overwriting the original with the normalized server representation.
                return new(target.FilePath, localBytes, local, history, owned: true);
            }
        }
        return new(target.FilePath, bytes, document, history, owned: true, newFile: !target.Exists);
    }

    internal CutlistDocument Save(CutlistInfoMetadata info, IReadOnlyList<CutlistKeepSegment>? cuts = null,
        bool claimEditedLegacy = false)
    {
        var edited = Rewrite(_original, Document.Info, info);
        var oldRange = CutlistRangeSnapshot.Fingerprint(Document.Cuts);
        var expectedRange = cuts is null ? oldRange : CutlistRangeSnapshot.Fingerprint(cuts);
        if (expectedRange != oldRange) edited = RewriteRanges(edited, Document, cuts!);
        var result = CutlistFileReader.ReadBytes(edited);
        if (CutlistRangeSnapshot.Fingerprint(result.Cuts) != expectedRange ||
            result.General.ApplyToFile != Document.General.ApplyToFile ||
            result.General.OriginalFileSizeBytes != Document.General.OriginalFileSizeBytes)
            throw new InvalidDataException("Die Aufnahmezuordnung oder Schnittgrenzen würden verändert.");
        var temp = Path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            if (_newFile)
            {
                WriteTemporary();
                File.Move(temp, Path, overwrite: false);
                RecordOwnership();
                return result;
            }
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
            WriteTemporary();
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
            RecordOwnership();
            return result;
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }

        static IOException Changed() => new("Die Cutlist wurde seit dem Öffnen verändert. Bitte erneut laden.");

        void WriteTemporary()
        {
            using var output = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            output.Write(edited);
            output.Flush(flushToDisk: true);
        }

        void RecordOwnership()
        {
            if (!_owned && !(claimEditedLegacy && oldRange != expectedRange)) return;
            var origin = _history.ReadForeignOrigin(Document) ?? (!_owned ? oldRange : null);
            if (origin is null || _history.RememberForeignOrigin(result, origin))
                if (origin != expectedRange) _history.RememberOwn(result);
        }
    }

    private static (Encoding Encoding, byte[] Bom, string Content) Decode(byte[] bytes)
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
        return (encoding, bom, content);
    }

    // Rewrite only the interval sections and their count. In particular, don't
    // regenerate the rest of the document from the lossy parsed model.
    private static byte[] RewriteRanges(byte[] bytes, CutlistDocument original, IReadOnlyList<CutlistKeepSegment> cuts)
    {
        if (cuts.Count == 0) throw new InvalidDataException("Die Cutlist benötigt mindestens einen Behaltebereich.");
        var (encoding, bom, content) = Decode(bytes);
        var eol = Regex.Match(content, @"\r\n|\r|\n").Value;
        if (eol.Length == 0) eol = Environment.NewLine;
        var sections = Regex.Matches(content, @"(?:\A|(?<=[\r\n]))[ \t]*\[(?<name>[^\]\r\n]+)\][ \t]*(?:\r\n|\n|\r|$)")
            .Cast<Match>().ToArray();
        var oldCuts = new Dictionary<int, string>();
        var output = new StringBuilder();
        if (sections.Length > 0) output.Append(content.AsSpan(0, sections[0].Index));
        var cutSectionNames = new Regex(@"^Cut(?<number>[0-9]+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var insertedAt = -1;
        var generalCount = 0;
        for (var i = 0; i < sections.Length; i++)
        {
            var section = sections[i];
            var name = section.Groups["name"].Value.Trim();
            var body = content[(section.Index + section.Length)..(i + 1 < sections.Length ? sections[i + 1].Index : content.Length)];
            var cut = cutSectionNames.Match(name);
            if (cut.Success)
            {
                if (!int.TryParse(cut.Groups["number"].Value, out var index) || !oldCuts.TryAdd(index, body))
                    throw new InvalidDataException("Mehrdeutige Schnittbereiche in der Cutlist.");
                if (insertedAt < 0) insertedAt = output.Length;
                continue;
            }
            output.Append(section.Value);
            if (name.Equals("General", StringComparison.OrdinalIgnoreCase))
            {
                if (++generalCount != 1) throw new InvalidDataException("Mehrdeutige General-Abschnitte in der Cutlist.");
                var countPattern = new Regex(@"(?i)(?:\A|(?<=[\r\n]))([ \t]*NoOfCuts[ \t]*=)[^\r\n]*");
                if (countPattern.Matches(body).Count != 1) throw new InvalidDataException("Keine eindeutige Schnittanzahl in der Cutlist.");
                body = countPattern.Replace(body, m => m.Groups[1].Value + cuts.Count.ToString(CultureInfo.InvariantCulture));
            }
            output.Append(body);
        }
        if (generalCount != 1 || insertedAt < 0) throw new InvalidDataException("Die Schnittbereiche fehlen in der Cutlist.");

        var rewritten = new StringBuilder();
        var used = new HashSet<int>();
        // A legacy empty end marker is not a keep interval. Don't guess its relationship to another interval.
        var canMap = oldCuts.Count == original.Cuts.Count && Enumerable.Range(0, oldCuts.Count).All(oldCuts.ContainsKey);
        var mapping = new int?[cuts.Count];
        if (canMap)
        {
            // Preserve unchanged sections even when their position in the file changes.
            for (var i = 0; i < cuts.Count; i++)
                for (var j = 0; j < original.Cuts.Count; j++)
                    if (!used.Contains(j) && Same(cuts[i], original.Cuts[j]))
                    {
                        mapping[i] = j;
                        used.Add(j);
                        break;
                    }
            for (var i = 0; i < cuts.Count; i++)
            {
                if (mapping[i] is not null) continue;
                var match = Enumerable.Range(0, original.Cuts.Count).Where(j => !used.Contains(j))
                    .Select(j => (Index: j, Overlap: Math.Min(cuts[i].End.Ticks, original.Cuts[j].End.Ticks) -
                        Math.Max(cuts[i].Start.Ticks, original.Cuts[j].Start.Ticks)))
                    .Where(x => x.Overlap > 0).OrderByDescending(x => x.Overlap).FirstOrDefault();
                if (match.Overlap > 0) { mapping[i] = match.Index; used.Add(match.Index); }
            }
        }
        for (var i = 0; i < cuts.Count; i++)
        {
            rewritten.Append("[Cut").Append(i).Append(']').Append(eol);
            if (mapping[i] is int old && Same(cuts[i], original.Cuts[old]))
                rewritten.Append(oldCuts[old]);
            else
            {
                rewritten.Append("Start=").Append(Seconds(cuts[i].Start)).Append(eol);
                rewritten.Append("Duration=").Append(Seconds(cuts[i].Duration)).Append(eol);
                if (mapping[i] is int previous)
                    // Any old frame-number representation is stale after moving a boundary.
                    // CAN's normal writer uses exact seconds; other section data is retained.
                    rewritten.Append(Regex.Replace(oldCuts[previous],
                        @"(?i)(?:\A|(?<=[\r\n]))[ \t]*(?:Start|Duration|StartFrame|DurationFrames)[ \t]*=[^\r\n]*(?:\r\n|\n|\r|$)", ""));
            }
            if (rewritten[^1] is not ('\r' or '\n')) rewritten.Append(eol);
            rewritten.Append(eol);
        }
        output.Insert(insertedAt, rewritten.ToString());
        return [.. bom, .. encoding.GetBytes(output.ToString())];

        static bool Same(CutlistKeepSegment a, CutlistKeepSegment b) => a.Start == b.Start && a.Duration == b.Duration;
        static string Seconds(TimeSpan time) => (time.Ticks / (decimal)TimeSpan.TicksPerSecond)
            .ToString("0.##########", CultureInfo.InvariantCulture);
    }

    internal static byte[] Rewrite(byte[] bytes, CutlistInfoMetadata before, CutlistInfoMetadata after)
    {
        var (encoding, bom, content) = Decode(bytes);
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
