namespace CutAssistantNext.App.Controls;

internal sealed record BatchCompletionNotice(int Ready, int Decisions, int Failed, int Cancelled, int Waiting,
    string? RunError, int FollowUps = 0)
{
    internal string Heading => Ready > 0
        ? "Batch-Verarbeitung abgeschlossen – Ergebnisse zur Prüfung bereit."
        : "Batch-Verarbeitung abgeschlossen.";

    internal string Detail
    {
        get
        {
            var counts = new List<string>();
            if (Ready > 0) counts.Add($"Zur Prüfung: {Ready}");
            if (FollowUps > 0) counts.Add($"Cutlist-Schritte offen: {FollowUps}");
            if (Decisions > 0) counts.Add($"Entscheidungen offen: {Decisions}");
            if (Failed > 0) counts.Add($"Fehlgeschlagen: {Failed}");
            if (Cancelled > 0) counts.Add($"Abgebrochen: {Cancelled}");
            if (Waiting > 0) counts.Add($"Nicht gestartet: {Waiting}");
            var detail = string.Join(" · ", counts);
            return RunError is null ? detail : string.IsNullOrEmpty(detail) ? RunError : detail + "\n" + RunError;
        }
    }
}
