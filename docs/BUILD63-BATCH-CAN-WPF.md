# Cut Assistant Next – Batch-CAN für Windows 11

Lokale Prüffassung **1.0.3.63** im Entwicklungszweig `codex/build63-next`. Die veröffentlichte Version 1.0.3 Build 62 und ihre Pakete bleiben unverändert. Die dynamischen Shortcut-Tooltips wurden am 21.11.2026 bereits persönlich abgenommen.

## Benutzung

1. Film und Schnittbereiche in CAN wie gewohnt vorbereiten. MP4Box oder otr-can wählen, den Ausgabenamen prüfen und im Schnittdialog **In Batch** drücken. Der Auftrag wird übernommen, ohne automatisch zu starten.
2. Weitere Filme auf dieselbe Weise vorbereiten. Im Menü **Werkzeuge → Batch-CAN**, direkt nach Spotlight-CAN, lässt sich die Warteschlange jederzeit wieder öffnen.
3. Mit **Batch starten** werden die wartenden Aufträge der Reihe nach geschnitten. **Batch abbrechen** beendet den laufenden Auftrag kontrolliert. Die noch übrigen Aufträge bleiben als **Nicht gestartet** erhalten und können später gestartet werden.
4. Den gewünschten Auftrag auswählen, um Quelle, Ziel, Arbeitsordner, Status und Protokoll einzusehen. **Protokoll kopieren** übernimmt diesen Text in die Zwischenablage.

| Spalte | Was dort landet |
| --- | --- |
| **Schneiden** | Wartende und laufende Aufträge mit Motor, Ziel und Status. Soweit ein Motor einen gemessenen Fortschritt liefert, steht der Prozentwert für den aktuellen Arbeitsschritt. |
| **Prüfen** | Technisch fertige Filme. **Schnittprüfung öffnen** verwendet den vorhandenen CAN-Kontrollplayer. Erst **Als geprüft freigeben** mit Bestätigung entfernt den Eintrag aus der Übersicht. Die Filmdatei bleibt erhalten. |
| **Entscheidung erforderlich** | Belegtes Ziel, bestätigungspflichtige Vorbereitung oder Audiofehler mit einer konkret verfügbaren Alternative. Die Diagnose und die möglichen Schritte stehen beim Auftrag. Der Batch fährt mit den übrigen Aufträgen fort. |
| **Fehlgeschlagen** | Technische Probleme mit der Fehlermeldung und dem Protokoll. Ein bewusst beendeter Auftrag trägt hier den eigenen Status **Vom Anwender abgebrochen**. |

**Erneut einreihen** setzt nach einer Korrektur denselben vorbereiteten Auftrag ans Ende der Warteschlange. Bei einem belegten Ziel kann **Anderes Ziel …** einen freien MP4-Dateinamen übernehmen. Ein belegtes Ziel wird in dieser Prüffassung nie überschrieben. Nach einer Änderung von Film, Schnittbereichen, Motor oder Werkzeugpfaden wird ein neuer Auftrag über den normalen Schnittdialog vorbereitet.

AAC-Reparatur, bestätigungspflichtiges Umverpacken oder Konvertieren, MP4Box-Ausweichschnitt und eine notwendige Prüfung eines sehr kurzen MP4Box-Endbereichs bleiben in dieser ersten Fassung im Einzelschnitt. Batch-CAN zeigt die diagnostizierten Alternativen, startet sie aber nie unbeaufsichtigt. Die Einzelschnittdialoge verwenden ihre bestehenden Bestätigungen. Das Schließen des Batch-Fensters blendet es aus. Beim Beenden der Anwendung mit offenen Batch-Aufträgen fragt CAN ausdrücklich nach und wartet auf das kontrollierte Ende des laufenden Schnitts. Die Liste ist sitzungsgebunden. Fensterposition und Größe haben eine eigene Einstellungsdatei und nutzen die vorhandene Monitorprüfung.

## Technische Umsetzung

`CutRequestFactory` übernimmt die vollständig aufgelösten Behaltebereiche aus dem aktuellen Schnittplan in einen unveränderlichen `CutRequest`. Der Auftrag hält eine ID, Schnittmodell, Motor, Arbeitsordner, Quell- und Zielfilm und die Werkzeugkonfiguration fest. Die ursprüngliche Cutlist-Datei wird nach der Übernahme nicht mehr gelesen. Ein fehlender Quellfilm dagegen wird als technisches Problem eingestuft.

`SerialBatchCutQueue` nutzt weiterhin `ICutEngine` und die vorhandenen Schnittmotoren, TEMP-Prüfungen und sicheren Dateiübernahmen. Sie liefert für jede Aufgabe genau ein Ergebnis. Das Fenster verschiebt die Zeile anhand dieses Ergebnisses und hält Protokoll und Kontrollpunkte beim selben Auftrag. Die bestehende Audioprüfung in otr-can bewertet die Alternativen. Der Batch übernimmt nur die Diagnose und die verfügbaren Optionen und lässt vor dem nächsten Auftrag die Vorbereitungsdateien wieder bereinigen.

Die lokale App liegt unter `src/CutAssistantNext.App/bin/Release/net10.0-windows/CutAssistantNext.App.exe`. Der aus Build 62 übernommene otr-can-Motor im lokalen Programmordner ist bytegleich. FFmpeg, ffprobe, FFMS2 und MP4Box werden wie beim bisherigen CAN-Schnitt über die vorhandene Installation oder die Einstellungen gefunden.

## Prüfergebnisse

- Release-Build von CAN und Batch-Prototyp mit **0 Fehlern und 0 Warnungen**.
- Core **200/200**, Cutlists **80/80**, Media **421/421** mit nativer MP4Box-Matrix und App **1.593/1.597**. Die vier übrigen App-Tests betreffen Windows-Dateiberechtigungen. Dieselben vier Tests scheiterten mit identischen Meldungen bereits mit der Build-62-Testassembly in dieser Umgebung.
- Die neuen Prüfungen decken Menüposition, eindeutige Spaltenzuordnung, Entscheidung bei vorhandenem Ziel oder AAC-Zeitlücke, Weiterlauf bei fehlender Quelle, gelöschte Cutlist, kontrollierten Abbruch, Ausblenden des Fensters, Aufruf der Schnittprüfung und persönliche Freigabe mit erhaltener Ausgabedatei ab.
- Der native Versuch mit den vorhandenen Motoren lieferte **MP4Box erfolgreich → otr-can erfolgreich** und mit fehlender Quelle **technisch fehlgeschlagen → otr-can erfolgreich**. Alle drei Ausgaben waren per ffprobe prüfbar. Die Eingabe blieb unverändert und alle Auftragsverzeichnisse wurden bereinigt. Die AAC-Entscheidung wurde mit einem diagnostizierten Testangebot geprüft.

Die lokalen TRX-Berichte stehen in `.build/batch-final-results`, die Schnittprotokolle in `.build/batch-final-native`. Zur persönlichen Abnahme unter Windows 11 gehören die Bedienung mit eigenen Filmen, die Wiedergabe im Kontrollplayer und die Fensterposition bei der eigenen Monitorkonfiguration.
