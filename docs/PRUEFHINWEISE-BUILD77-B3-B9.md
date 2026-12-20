# CAN 2.0 – Build 77 – B3/B9: Speicherstandard für Batch-CAN

Stand: 20.12.2026 · Entwicklungsstand, keine Veröffentlichungsfreigabe.

## Ausgangspunkt und Umfang

B1/B2: Funktionsstand `a3a336e258b04feed9a467ad9ab485663a6fa493`;
persönliche Kurzabnahme und separate Sicherung
`acc923eefa20d0e9a6a38bf6a535b51ef72b2198`.
Siehe [B1/B2-Prüfhinweise](PRUEFHINWEISE-BUILD77-B1-B2.md).
Der Schutz bereits lokal vorhandener fremder Cutlists wurde dabei nicht erneut
persönlich geprüft. Weitere nicht ausgeführte Einzelprüfungen bleiben offen.

Nur B3 und der zugehörige Einstellungspunkt B9 werden umgesetzt. B4–B8,
Schnittmotoren, Tonfehlerentscheidungen, Originalschutz und B1/B2-Funktionslogik
bleiben unverändert. Kein Upload, keine Bewertung oder persönliche Freigabe
wird durch die Einstellung ausgelöst.

## Bedienung

In den **Cutlist-Einstellungen** steht der Abschnitt **Batch-CAN**:
**Bereits veröffentlichte Cutlists ohne lokale Kopie**.

* **Nachfragen**: Voreinstellung, bisheriger Entscheidungsdialog.
* **Lokal speichern**: direkt den vorhandenen geschützten Speicherdialog öffnen.
* **Direkt einreihen**: ohne zusätzliche Kopie und ohne zusätzliche Rückfrage.

Nach „Speichern“ wird die Auswahl dauerhaft in den vorhandenen Cutlist-Einstellungen
gespeichert. „Abbrechen“ übernimmt Änderungen nicht. Bei fehlendem oder ungültigem
Wert wird „Nachfragen“ verwendet; andere gültige Einstellungen bleiben erhalten.
Kein zusätzlicher Schalter am Button „In Batch“. Eine gewünschte lokale Kopie
kann jederzeit bewusst zuvor über „Cutlist erzeugen“ angelegt werden.

## Entscheidungsreihenfolge

| Zustand | Verhalten bei allen drei Einstellungen |
|---|---|
| Nach den bestehenden Kriterien passende lokale Cutlist | Direkt einreihen; keine zusätzliche Speicherung. |
| Veränderte, nicht lokal gesicherte vorhandene Cutlist | Bisherige ausdrückliche Entscheidung und Verlustwarnung; hat Vorrang auch bei vorhandenem Veröffentlichungsnachweis. |
| Bereits veröffentlicht, unverändert gegenüber dem erfassten Stand, keine passende lokale Datei | Nachfragen / direkt geschützten Speicherdialog öffnen / direkt einreihen, gemäß Einstellung. |
| Neu erstellt bzw. erforderlicher Nachweis fehlt | Speicherung zwingend; keine Umgehung durch die Einstellung. |
| Unklarer, inzwischen geänderter oder nicht passender Stand | Bestehende Aufnahme-, Schnittstands- und Herkunftsprüfung; keine Freigabe durch den Standard. |
| Speichern abgebrochen, fehlgeschlagen oder gespeicherter Stand nicht passend | Kein Auftrag. |

Die vorhandene Prüfung auf passende lokale Dateien erfolgt vor der Wahl des
Speicherwegs. Die Herkunfts- und Veröffentlichungsnachweise bleiben unverändert.
Das Einstellungsfeld ist ausschließlich eine Präferenz für den Speicherweg;
der Schreib- und Überschreibschutz gilt unverändert.

## Persönliche Abnahme (noch offen)

Mit der separaten Portable-Prüffassung arbeiten, möglichst mit Testaufnahmen.
Für die Fälle ohne passende lokale Cutlist nur Testdateien verwenden bzw. eine
tatsächlich fehlende lokale Kopie wählen – keine vorhandenen Cutlists löschen.
Vor jedem abhängigen Prüffall die gewählte Einstellung speichern und dieselbe
Aufnahme-/Schnittkonstellation sicherstellen.

| Nr. | Prüfschritt | Erwartung | Status |
|---|---|---|---|
| 1 | Cutlist-Einstellungen öffnen | Abschnitt, Bezeichnung, drei Auswahlmöglichkeiten, korrekte Umlaute; übersichtliche Darstellung auch bei kleinerem Fenster. | Offen |
| 2 | „Nachfragen“ speichern, CAN neu starten | Auswahl wiederhergestellt; bei veröffentlichtem unverändertem Stand ohne lokale Kopie bisherige Wahlfrage; Schließkreuz bricht ab. | Offen |
| 3 | „Lokal speichern“ einstellen, neu starten, In Batch bei veröffentlichtem unverändertem Stand | Geschützter Speicherdialog ohne vorgeschaltete Frage. Abbrechen: kein Auftrag; erfolgreich speichern: passende Datei und genau ein Auftrag. | Offen |
| 4 | „Direkt einreihen“ einstellen, neu starten, gleicher Fall ohne passende lokale Kopie | Keine zusätzliche Rückfrage/Datei; genau ein Batch-Auftrag. Keine automatische Bewertung, Veröffentlichung oder Freigabe. | Offen |
| 5 | Passende lokale Cutlist bei jeder Einstellung | Direkt einreihen ohne weitere Speicherung. | Offen |
| 6 | Vorhandene Cutlist ändern, „Direkt einreihen“ eingestellt | Ausdrückliche Verlustwarnung bleibt. Abbrechen: kein Auftrag; ausdrückliches Einreihen nur entsprechend der bisherigen Entscheidung. | Offen |
| 7 | Neue Cutlist ohne Speichernachweis, jede Einstellung | Speichern erforderlich. Abbrechen: kein Auftrag. Erst erfolgreicher passender Speicherstand erlaubt Aufnahme. | Offen |
| 8 | Abweichende Aufnahme/Schnittgrenzen, geschützte fremde lokale Cutlist oder Überschreibkonflikt | Keine ungeprüfte Wiederverwendung oder Überschreibung; Schutzabfragen bleiben. | Offen |
| 9 | Bei „Direkt einreihen“ zuvor „Cutlist erzeugen“ und bewusst speichern | Lokale Kopie kann weiterhin erstellt werden; passende Datei wird anschließend verwendet. | Offen |
| 10 | Einstellung wechseln und Einstellungsdialog abbrechen | Ursprüngliche Einstellung bleibt erhalten. | Offen |
| 11 | Lokale/Server-Cutlist laden, erfolgreich speichern, Schnitt- oder Tonfehlerfall | B1/B2-Status und Cluster-A-Entscheidungen wie zuvor; Schutzwarnungen bleiben. | Offen |

Nach der Prüfung kann „Nachfragen“ wieder eingestellt werden. Technische
und persönliche Abnahme sind getrennt zu dokumentieren; Build 77 bleibt
unveröffentlicht.

## Automatisierte technische Prüfung

- Release-Build .NET SDK 10.0.303, Version 2.0.0.77: 0 Fehler, 6 bekannte
  NU1900-Warnungen (NuGet-Sicherheitsdatenbank in der Ausführungsumgebung nicht erreichbar).
- Gezielte B3/B9-, Einstellungen-, WPF- und Arbeitsstandsprüfungen: 80/80 bestanden.
- Erweiterte App-Regression: 638/639 bestanden, 1 bekannte Fehler, 0 übersprungen.
- Vollständige Regression: 2626/2635 bestanden, 7 bekannte Fehler, 2 übersprungen.
- Gegenüber B1/B2: 37 zusätzliche bestandene Tests; identische Fehler- und Skip-Namen, keine neu festgestellten Fehler.

Die bekannten Fehler betreffen vier NTFS-ACL-Prüfungen sowie drei Prüfungen
zur Prozess-/Streambehandlung in der eingeschränkten Ausführungsumgebung:
- CutAssistantNext.App.Tests.Services.CutlistAutomaticSaveTests.RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions
- CutAssistantNext.App.Tests.Services.Cutting.MovieOutputTargetResolverTests.RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind
- CutAssistantNext.App.Tests.Settings.Build62SettingsTests.WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe
- CutAssistantNext.App.Tests.Settings.WorkingDirectoryInfoTests.MissingReadPermissionIsReportedAndAclIsRestored
- CutAssistantNext.Media.Tests.Tools.CutToolRunnerTests.CancellationTerminatesChildProcessBeforeReturning
- CutAssistantNext.Media.Tests.Tools.ToolProbeRunnerTests.ConcurrentReadersAvoidDeadlockOnLargeHelpOutput
- CutAssistantNext.Media.Tests.Tools.ToolProbeRunnerTests.ReadsBothOutputStreamsAndPreservesFailureExitCode

Unverändert übersprungene native MP4Box-Integrationstests:
- CutAssistantNext.Media.Tests.Cutting.Mp4BoxRunnerConcatIntegrationTests.ConcatenatesThreeSegmentsWithAllStreamsInOriginalOrder
- CutAssistantNext.Media.Tests.Cutting.Mp4BoxRunnerConcatIntegrationTests.TailSplitReportsMissingOutputOrKeepsOneValidFrame

Die Ergebnisse entsprechen dem eingefrorenen B1/B2-Vergleich (und dessen
Cluster-A-Gegenlauf); die Fehler wurden nicht ausgeblendet oder gelöscht.
Ein vollständiger grüner Lauf in uneingeschränkter Umgebung bleibt erforderlich.

### Portable-Prüfsatz

- 17 Programmdateien bytegleich zum getesteten Release-Build.
- 106 Werkzeugdateien bytegleich zum vorherigen gesicherten B1/B2-Prüfsatz.
- ZIP, Dateimanifest, TRX-Berichte, Buildprotokoll, Git-Bundle und SHA-256-Nachweis
  werden separat im B3/B9-Prüfsatz abgelegt.

Die persönliche B3/B9-Abnahme ist offen; keine Veröffentlichung oder Übernahme in main.
