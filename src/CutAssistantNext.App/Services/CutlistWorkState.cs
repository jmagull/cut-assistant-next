using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed class CutlistWorkState
{
    private CutlistRangeSnapshot? _protectedStand;
    internal string? ForeignOrigin { get; private set; }
    internal string? ProtectedLocalPath { get; private set; }
    private CutlistRangeSnapshot? _serverStand;
    private CutlistRangeSnapshot? _importedStand;
    private CutlistRangeSnapshot? _savedStand;
    private bool _own;
    private bool _restoredUnsaved;
    internal string? ImportedLocalPath { get; private set; }
    internal CutlistDocument? ImportedDocument { get; private set; }
    internal CutlistDocument? SavedDocument { get; private set; }
    internal byte[]? EditableServerBytes { get; private set; }

    internal void Reset()
    {
        _protectedStand = null;
        ForeignOrigin = null;
        ProtectedLocalPath = null;
        _serverStand = null;
        _importedStand = null;
        _savedStand = null;
        ImportedLocalPath = null;
        ImportedDocument = null;
        SavedDocument = null;
        EditableServerBytes = null;
        _own = false;
        _restoredUnsaved = false;
    }

    internal void Start(CutPlan plan)
    {
        Reset();
        _protectedStand = CutlistRangeSnapshot.FromPlan(plan);
        _own = true;
    }

    internal void Import(CutPlan original, bool fromServer, bool own, string? foreignOrigin, string? localPath,
        bool protectLocalSource, CutlistDocument? document = null, byte[]? ownServerBytes = null)
    {
        Reset();
        _protectedStand = CutlistRangeSnapshot.FromPlan(original);
        _importedStand = _protectedStand;
        ImportedLocalPath = localPath;
        EditableServerBytes = fromServer && own && !protectLocalSource ? ownServerBytes : null;
        ImportedDocument = localPath is null && EditableServerBytes is null ? null : document;
        _serverStand = fromServer ? _protectedStand : null;
        _own = own && (!fromServer || EditableServerBytes is not null);
        ForeignOrigin = fromServer && !_own ? _protectedStand.Key : foreignOrigin ?? (_own ? null : _protectedStand.Key);
        ProtectedLocalPath = protectLocalSource ? localPath : null;
    }

    internal bool NeedsProtection(CutPlanViewModel editor) => editor.PendingStart.HasValue ||
        (editor.MediaDuration > TimeSpan.Zero && (_restoredUnsaved
            ? !CanUseServerSnapshot(editor.CreateCutPlanSnapshot())
            : _protectedStand is { } reference
            ? HasChanged(editor.CreateCutPlanSnapshot(), reference)
            : editor.RemoveSegments.Count > 0));

    private bool HasChanged(CutPlan plan, CutlistRangeSnapshot reference)
    {
        var current = CutlistRangeSnapshot.FromPlan(plan);
        return current != reference && current != _serverStand;
    }

    internal void Saved(CutPlan plan, CutlistDocument? document = null)
    {
        _protectedStand = CutlistRangeSnapshot.FromPlan(plan);
        _savedStand = _protectedStand;
        SavedDocument = document;
        _own = true;
        EditableServerBytes = null;
        _restoredUnsaved = false;
    }

    internal void EditorialSaved(CutPlan plan, CutlistDocument document)
    {
        _savedStand = CutlistRangeSnapshot.FromPlan(plan);
        SavedDocument = document;
        if (_protectedStand == _savedStand) _restoredUnsaved = false;
        // An editorial save is not permission to claim somebody else's cut.
    }

    internal sealed record Snapshot(CutlistRangeSnapshot? Server, CutlistRangeSnapshot? Imported,
        CutlistRangeSnapshot? Saved, bool Own, string? ForeignOrigin, string? ProtectedLocalPath,
        string? ImportedLocalPath, CutlistDocument? ImportedDocument, CutlistDocument? SavedDocument,
        byte[]? EditableServerBytes = null);

    internal Snapshot Capture() => new(_serverStand, _importedStand, _savedStand, _own, ForeignOrigin,
        ProtectedLocalPath, ImportedLocalPath, ImportedDocument, SavedDocument, EditableServerBytes);

    internal void Restore(Snapshot snapshot, CutPlan plan, bool protectedStand)
    {
        Reset();
        _serverStand = snapshot.Server;
        _importedStand = snapshot.Imported;
        _savedStand = snapshot.Saved;
        _own = snapshot.Own;
        ForeignOrigin = snapshot.ForeignOrigin;
        ProtectedLocalPath = snapshot.ProtectedLocalPath;
        ImportedLocalPath = snapshot.ImportedLocalPath;
        ImportedDocument = snapshot.ImportedDocument;
        SavedDocument = snapshot.SavedDocument;
        EditableServerBytes = snapshot.EditableServerBytes;
        if (protectedStand) _protectedStand = CutlistRangeSnapshot.FromPlan(plan);
        else _restoredUnsaved = true;
    }

    internal bool CanUseServerSnapshot(CutPlan plan) => _serverStand?.Matches(plan) == true;

    internal bool IsEditedExisting(CutlistRangeSnapshot current) =>
        (_importedStand is not null || _savedStand is not null) && current != _importedStand && current != _savedStand;

    internal bool CanClaimOwn(CutPlan plan) => ForeignOrigin is { } foreign
        ? foreign != CutlistRangeSnapshot.FromPlan(plan).Key
        : _own;
}

internal sealed record CutlistRangeSnapshot(TimeSpan Duration, string Key)
{
    internal static CutlistRangeSnapshot FromPlan(CutPlan plan) =>
        new(plan.MediaDuration, Fingerprint(CutlistKeepSegmentBuilder.Build(plan)));

    internal bool Matches(CutPlan plan) => this == FromPlan(plan);

    internal static bool MatchesEditor(CutlistDocument document, CutPlanViewModel editor) =>
        editor.PendingStart is null && editor.MediaDuration > TimeSpan.Zero &&
        Fingerprint(document.Cuts) == FromPlan(editor.CreateCutPlanSnapshot()).Key;

    internal static string Fingerprint(IReadOnlyList<CutlistKeepSegment> cuts)
    {
        var text = new StringBuilder();
        TimeSpan? start = null;
        var end = TimeSpan.Zero;
        foreach (var cut in cuts)
        {
            if (start.HasValue && cut.Start != end)
            {
                Append(start.Value, end);
                start = null;
            }
            start ??= cut.Start;
            end = cut.End;
        }
        if (start.HasValue) Append(start.Value, end);
        return Hash(text.ToString());

        void Append(TimeSpan first, TimeSpan last) => text.Append(first.Ticks.ToString(CultureInfo.InvariantCulture))
            .Append(':').Append(last.Ticks.ToString(CultureInfo.InvariantCulture)).Append('\n');
    }

    internal static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
