# Cut Assistant Next 2.0 – Fensterreihenfolge beim Schließen von Batch-CAN

## Befund vom 26.11.2026

Auf 2.0.0.68 liefen sechs Batch-Schnitte erfolgreich. Das CAN-Hauptfenster lag auf Bildschirm 1 vor anderen Anwendungen. Nach dem Schließen des Batch-Fensters auf Bildschirm 2 lag das Hauptfenster wiederholt dahinter. Der betreffende Übergang ist das Schließen des Fensters nach dem Schnitt. Die bereits bestandene Prüfung des Batch-Abschlusses deckte diesen Übergang nur teilweise ab.

Das Batch-Fenster besitzt das Hauptfenster als WPF-`Owner`. Beim Schließen per Fensterkreuz wird `Closing` abgebrochen und `Hide()` an den Dispatcher übergeben. Die Schaltfläche **Schließen** rief `Hide()` direkt auf. Das Fenster mitsamt Warteschlange bleibt dadurch verfügbar. `Closed` wird erst beim tatsächlichen Beenden ausgelöst. Am Punkt des Ausblendens verließ sich 2.0.0.68 auf die Windows-Auswahl des nächsten Vordergrundfensters. Windows kann beim Ausblenden eines aktiven Fensters ein anderes Fenster aktivieren. [Win32-Dokumentation zu ShowWindow](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-showwindow)

Die synthetische WPF-Probe lief mit je einem Fenster auf zwei erkannten 1.920-×-1.080-Bildschirmen und bestätigte die native Owner-Zuordnung. Dabei meldete WPF `Batch.IsActive=true`, obwohl Win32 ein fremdes Fenster im Vordergrund sah. In dieser Situation blieb die Fremdanwendung beim Ausblenden im Vordergrund. Die konkret gemeldete Verschiebung hinter ein anderes Fenster ließ sich in der Probe nicht nachstellen. Welches Fenster Windows in der persönlichen Testsitzung auswählte, bleibt ohne dortigen Verlauf offen.

## Korrektur in 2.0.0.69

Fensterkreuz und Schaltfläche verwenden denselben Schließpfad. Hat Batch-CAN beim Schließwunsch und beim tatsächlichen Ausblenden den nativen Windows-Vordergrund, versucht CAN vorher, den sichtbaren, bedienbaren und nicht minimierten Owner über die vorhandene WPF-Aktivierung zu aktivieren. Der Vordergrund wird direkt vor der Übergabe erneut geprüft, weil der Dispatcher zwischenzeitlich einen Anwendungswechsel verarbeiten kann. Der Kontrollplayer verwendet dieselbe Grundidee mit einer zweiten Prüfung vor dem Schließen. Der Batch-Abschluss selbst aktualisiert weiterhin nur den Hinweis und die Auftragsübersicht.

WPF-Aktivierung, Tastaturfokus und Reihenfolge sind getrennte Merkmale. Die Fensterprobe erfasst den tatsächlichen Windows-Vordergrund, das oberste Fenster zum Tastaturfokus, die Reihenfolge sichtbarer, nicht minimierter Fenster und die Owner-Beziehung. Windows entscheidet weiterhin, ob eine Aktivierung zulässig ist. [WPF-Dokumentation zu Window.Activate](https://learn.microsoft.com/dotnet/api/system.windows.window.activate)

## Gezielter Gegenversuch

1. Hauptfenster auf Bildschirm 1 vor eine andere Anwendung legen. Batch-CAN öffnen und auf Bildschirm 2 verschieben.
2. Einen Batch-Lauf beenden lassen. Zuerst **Schließen**, dann nach dem Wiederöffnen das Fensterkreuz prüfen. Das Hauptfenster soll auf Bildschirm 1 wieder erreichbar sein. Der Abschlusshinweis soll sichtbar bleiben.
3. Den Lauf wiederholen und vor dem Abschluss bewusst in einer anderen Anwendung weiterarbeiten. Diese soll bei Abschluss Tastaturfokus und Vordergrund behalten.
4. Falls die Reihenfolge abweicht, aus einem PowerShell-Fenster den Beobachter starten. Der Beobachter läuft auch mit der archivierten 2.0.0.68 und schreibt eine neue Textdatei unter `%TEMP%`. Im laufenden Vergleich zuerst CAN wieder bewusst aktivieren und dann den Schließversuch ausführen.

```powershell
$can = Get-Process -Name CutAssistantNext.App
.\Trace-CanBatchWindow.ps1 -ProcessId $can.Id -Seconds 90
```

Bei mehreren CAN-Prozessen zuerst den gewünschten Prozess anhand seiner ID auswählen. Die Messung verwendet relative Fensterränge ab 0. `HauptfensterRangAmMonitor` zählt nur Fenster, die Windows dem Bildschirm des Hauptfensters zuordnet. Rang `-1` kennzeichnet ein unsichtbares, minimiertes oder nicht vorhandenes Fenster. Das Protokoll enthält weder fremde Fenstertitel noch Tastatureingaben. Die Anwendungsdateien und Pakete können beim Vergleich liegen bleiben.
