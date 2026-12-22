# CAN 2.0 – Build 77 – B3/B9: Speicherstandard für Batch-CAN

Stand: 20.12.2026 · Persönliche Abnahme erfolgreich, keine Veröffentlichungsfreigabe.

## Ausgangspunkt und Umfang

B1/B2: Funktionsstand `a3a336e258b04feed9a467ad9ab485663a6fa493`;
persönliche Kurzabnahme und separate Sicherung
`acc923eefa20d0e9a6a38bf6a535b51ef72b2198`.
Siehe [B1/B2-Prüfhinweise](PRUEFHINWEISE-BUILD77-B1-B2.md).
Der Schutz bereits lokal vorhandener fremder Cutlists wurde bei der ursprünglichen
B1/B2-Kurzabnahme nicht erneut persönlich geprüft; der konkrete Fall wurde
in der anschließenden B3/B9-Abnahme nachgeholt (Prüfpunkt 8).
Weitere nicht ausgeführte Einzelprüfungen bleiben offen.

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

## Persönliche Abnahme (20.12.2026)

**Nachtrag 22.12.2026:** Die 11 persönlich abgearbeiteten Punkte bleiben
bestanden. Die [zusammengeführte KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md)
führt die nicht einzeln bestätigten Einstellungs-/Abbruchvarianten mit
den aktuellen automatisierten Schutz-/Persistenznachweisen zusammen.
Keine zusätzliche künstliche persönliche Wiederholungsprüfung
erforderlich; keine rückwirkende persönliche Bestätigung von
Detailvarianten. Der vollständig grüne technische Regressionstest bleibt
offen.

Die persönliche Abnahme der Portable-Prüffassung auf Basis des Funktionscommits
`506c0d9c21eb04e20e6de23e99a86aea55f28db0` war erfolgreich:
**11 von 11 persönlich abgearbeiteten Prüfpunkten bestanden.** Die nachfolgende
Tabelle hält die tatsächlichen Rückmeldungen des Anwenders fest. Die ursprünglichen
Soll-Erwartungen bleiben zum Vergleich erhalten; nicht ausdrücklich bestätigte
Detailvarianten werden nicht als persönlich bestanden gewertet.

Mit der separaten Portable-Prüffassung arbeiten, möglichst mit Testaufnahmen.
Für die Fälle ohne passende lokale Cutlist nur Testdateien verwenden bzw. eine
tatsächlich fehlende lokale Kopie wählen – keine vorhandenen Cutlists löschen.
Vor jedem abhängigen Prüffall die gewählte Einstellung speichern und dieselbe
Aufnahme-/Schnittkonstellation sicherstellen.

| Nr. | Prüfschritt | Erwartung | Persönlicher Nachweis |
|---|---|---|---|
| 1 | Cutlist-Einstellungen öffnen | Abschnitt, Bezeichnung, drei Auswahlmöglichkeiten, korrekte Umlaute; übersichtliche Darstellung auch bei kleinerem Fenster. | **Bestanden:** Darstellung der neuen Batch-CAN-Einstellungen. Kleine Fenstergrößen nicht gesondert bestätigt. |
| 2 | „Nachfragen“ speichern, CAN neu starten | Auswahl wiederhergestellt; bei veröffentlichtem unverändertem Stand ohne lokale Kopie bisherige Wahlfrage; Schließkreuz bricht ab. | **Bestanden:** „Nachfragen“ einschließlich Neustart. Abbruch per Schließkreuz nicht gesondert bestätigt. |
| 3 | „Lokal speichern“ einstellen, neu starten, In Batch bei veröffentlichtem unverändertem Stand | Geschützter Speicherdialog ohne vorgeschaltete Frage. Abbrechen: kein Auftrag; erfolgreich speichern: passende Datei und genau ein Auftrag. | **Bestanden:** „Lokal speichern“ einschließlich Abbruch und erfolgreichem Einreihen. Neustart für diese Einstellung nicht gesondert bestätigt. |
| 4 | „Direkt einreihen“ einstellen, neu starten, gleicher Fall ohne passende lokale Kopie | Keine zusätzliche Rückfrage/Datei; genau ein Batch-Auftrag. Keine automatische Bewertung, Veröffentlichung oder Freigabe. | **Bestanden:** „Direkt einreihen“ ohne lokale Kopie. Neustart und separate Nachweise zu Bewertung, Upload und Freigabe nicht gesondert bestätigt. |
| 5 | Passende lokale Cutlist bei jeder Einstellung | Direkt einreihen ohne weitere Speicherung. | **Bestanden:** Vorrang vorhandener lokaler Cutlists bei allen drei Einstellungen. |
| 6 | Vorhandene Cutlist ändern, „Direkt einreihen“ eingestellt | Ausdrückliche Verlustwarnung bleibt. Abbrechen: kein Auftrag; ausdrückliches Einreihen nur entsprechend der bisherigen Entscheidung. | **Bestanden:** Verlustwarnung bei ungesicherten Schnittänderungen einschließlich Abbruch und ausdrücklichem Einreihen. |
| 7 | Neue Cutlist ohne Speichernachweis, jede Einstellung | Speichern erforderlich. Abbrechen: kein Auftrag. Erst erfolgreicher passender Speicherstand erlaubt Aufnahme. | **Bestanden:** Speicherpflicht bei neu erstellten Cutlists bei allen drei Einstellungen. Einzelne Abbruch-/Erfolgsvarianten nicht gesondert bestätigt. |
| 8 | Abweichende Aufnahme/Schnittgrenzen, geschützte fremde lokale Cutlist oder Überschreibkonflikt | Keine ungeprüfte Wiederverwendung oder Überschreibung; Schutzabfragen bleiben. | **Bestanden:** Überschreibschutz bereits lokal vorhandener fremder Cutlist von Ralf: „Nein“, Original-Cutlist unverändert, kein Batch-Auftrag. Andere Aufnahme-/Schnittstands- und Überschreibvarianten nicht gesondert bestätigt. |
| 9 | Bei „Direkt einreihen“ zuvor „Cutlist erzeugen“ und bewusst speichern | Lokale Kopie kann weiterhin erstellt werden; passende Datei wird anschließend verwendet. | **Bestanden:** Bewusst manuell gespeichert; Batch-Protokoll bestätigt die Verwendung der gespeicherten Cutlist. |
| 10 | Einstellung wechseln und Einstellungsdialog abbrechen | Ursprüngliche Einstellung bleibt erhalten. | **Bestanden:** Einstellungsänderung abgebrochen, nicht übernommen. |
| 11 | Lokale/Server-Cutlist laden, erfolgreich speichern, Schnitt- oder Tonfehlerfall | B1/B2-Status und Cluster-A-Entscheidungen wie zuvor; Schutzwarnungen bleiben. | **Bestanden:** Lokale/Server-Cutlist ohne OK-Dialog geladen, dezente Speicher-Statusmeldung akzeptiert; Sichtprüfung des Cluster-A-Tonfehlerdialogs im Batch-CAN anhand „Bon Appetit“ erfolgreich. Kein erneuter vollständiger funktionaler Schnitt-/Ton-Gegenlauf belegt. |

Der fremde lokale Cutlist-Schutz (Prüfpunkt 8) wurde im
[B1/B2-Prüfnachweis](PRUEFHINWEISE-BUILD77-B1-B2.md) als späterer persönlicher
Nachweis ergänzt. Nicht ausdrücklich durchgeführte Detailprüfungen und die
offenen funktionalen Cluster-A-Punkte bleiben unberührt. Die persönliche
Abnahme ersetzt keinen automatisierten vollständigen grünen Regressionstest.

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

Die persönliche B3/B9-Abnahme ist erfolgreich dokumentiert. Die eingefrorene
Portable-Prüffassung, das ursprüngliche ZIP und die automatisierten Nachweise
bleiben unverändert. Separate Abnahmesicherung mit aktualisierten Dokumenten,
bytegleicher Kopie des geprüften ZIP, Git-Bundle und SHA-256-Nachweis:
`artifacts/prueffassung-2.0.0-build77-cluster-b3-b9-abnahme-20261220`.
Kein erneuter Programmbuild, keine Veröffentlichung oder Übernahme in main.
