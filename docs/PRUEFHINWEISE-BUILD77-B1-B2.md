# Cut Assistant Next 2.0.0.77 – Cluster B1/B2, persönliche Kurzabnahme

Stand: 19.12.2026. Gesicherte Funktionsbasis Cluster A:
`7e438d2d55c210cc2a8ed3ce3dbb9a61e64c4621`. Das abgestimmte Bedienkonzept
einschließlich der vereinfachten Sammelfreigabe wurde bei
`7bf5d64b5bd23c37c1c5c33a0e1aa95644755876` dokumentiert.
In diesem Schritt werden ausschließlich B1 und B2 umgesetzt.

## Änderungen

- **B1:** Lokale Cutlists und Server-Cutlists verwenden denselben vorhandenen
  Importpfad. Nach erfolgreicher Übernahme einschließlich aller fachlichen
  Prüfungen erscheint „Cutlist geladen.“ bzw. „Cutlist umgerechnet und geladen.“.
  Es gibt keine zusätzliche modale Erfolgsbestätigung.
- **B2:** Nach erfolgreichem sicherem Speichern einschließlich Aktualisierung
  des Arbeitsstands schließt der bestehende Speicherdialog. Im Hauptfenster
  erscheint „Cutlist gespeichert: [Dateiname]“ (nur Dateiname, nicht der
  vollständige Pfad). Der bereits bestätigungsfreie Batch-Speicherpfad bleibt
  unverändert.
- Beide nutzen denselben kleinen Statusbereich oberhalb des scrollbaren
  Hauptinhalts neben der bestehenden Batch-Statusfunktion. Damit bleibt die
  Rückmeldung unabhängig von der Position im Hauptfenster sichtbar. Kein
  zusätzliches Fenster, kein Fokuswechsel durch die Meldung, kein Signalton.
- Normale Erfolgsmeldungen bleiben ungefähr vier Sekunden sichtbar. Eine neue
  Aktion ersetzt die vorherige Erfolgsanzeige; eine verspätete Erfolgsmeldung
  eines älteren Vorgangs kann diese nicht wieder anzeigen. Der normale
  Analyse-/Dateistatus, der AVI-Hinweis und die Fehleranzeige werden nicht
  überschrieben. Fachliche Bildratenhinweise bleiben bis zum nächsten
  erfolgreichen Cutlist-Import oder Filmwechsel lesbar, auch nach dem Speichern.

Keine Änderung an Herkunfts-, Größen-, Qualitäts- oder Bildratenprüfungen,
dem Schutz fremder und ungesicherter Cutlists, dem Überschreibschutz, der
tatsächlichen Schreiblogik, den Schnittmotoren, den Tonfehlerentscheidungen
oder den Batch-Entscheidungen. B3–B9 bleiben zurückgestellt. Keine neue
Einstellung.

## Persönliche Kurzabnahme (20.12.2026)

**Nachtrag 22.12.2026:** Die persönlichen Ergebnisse einschließlich
des nachgeholten Fremd-Cutlist-Überschreibschutzes gelten unverändert.
Die [zusammengeführte KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md)
ordnet die nicht einzeln bestätigten Fehler-/Timer-/Bildraten-/
Vorlagenvarianten den vorhandenen technischen Nachweisen zu. Keine
zusätzliche künstliche persönliche Prüfung erforderlich. Die realen
NTFS-Berechtigungstests und ein vollständig grüner Regressionstest
bleiben technisch offen. Keine rückwirkende persönliche Bestätigung
der nicht ausgeführten Einzelprüfungen.

Die Portable-Prüffassung separat aus ihrem eigenen Ordner starten:
`artifacts/prueffassung-2.0.0-build77-cluster-b1-b2/Portable/CutAssistantNext.App.exe`.
Die Version bleibt **2.0.0.77**. Bitte nur mit Test-/Arbeitskopien eigener
Cutlists prüfen, fremde Vorlagen nicht überschreiben.

| Nr. | Prüfschritt | Erwartung | Persönlicher Nachweis |
|---|---|---|---|
| 1 | Eine eindeutig passende lokale Cutlist laden. | Schnittgrenzen übernommen; „Cutlist geladen.“ ohne OK; nach ca. 4 s ausgeblendet. | **Bestanden:** Laden ohne OK-Dialog, Status akzeptiert. |
| 2 | Eine passende Server-Cutlist laden. | Gleiches Verhalten wie lokal. Noch erforderliche Herkunfts-/Bewertungs-/Schutzentscheidungen bleiben unverändert. | **Bestanden:** Laden ohne OK-Dialog, Status akzeptiert. |
| 3 | Eine eindeutig zugeordnete 25-/50-fps-Vorlage laden und die Umrechnung ausdrücklich bestätigen. | „Cutlist umgerechnet und geladen.“; Hinweis zur Kontrolle der Schnittübergänge bleibt lesbar. Ablehnen darf keine Erfolgsmeldung erzeugen. | **Bestanden:** 25 → 50 fps einschließlich Warnhinweis. Ablehnen der Umrechnung nicht gesondert erneut geprüft. |
| 4 | Eine Cutlist ohne verlässlich angegebene Bildrate laden, wenn vorhanden. | Der fachliche Bildratenhinweis bleibt nach dem Ausblenden der Erfolgsmeldung sichtbar. | Nicht persönlich erneut geprüft/gemeldet. |
| 5 | Eine neue eigene Cutlist speichern und anschließend „Speichern unter“ mit einem eigenen Testnamen verwenden. | Die tatsächlich geschriebenen Dateien existieren und sind erneut ladbar; der Speicherdialog schließt jeweils ohne OK; Status zeigt den korrekten Dateinamen einschließlich Umlauten. | **Speicher-Status akzeptiert.** „Speichern unter“, erneutes Laden und Dateinamenvarianten nicht gesondert bestätigt. |
| 6 | Eine bestehende eigene Cutlist speichern – einmal Nein, einmal bewusst Ja beim Überschreiben. | Nein: kein Schreiben und kein Erfolg; Ja: sichere Speicherung und korrektes Statusfeedback. | **Bestanden:** Überschreibschutz bei Nein und Ja. |
| 7 | Eine fremde/umgerechnete Vorlage bzw. Cutlist anderer Qualität schützen; ungesicherte Schnittarbeit beim Laden nicht verwerfen. | Schutz-/Warnungsdialoge bleiben; keine Anzeige eines tatsächlich nicht erfolgten Erfolgs. | **Bestanden:** Schutz ungesicherter Schnittarbeit bei B1/B2; Schutz einer bereits lokal vorhandenen fremden Cutlist im späteren B3/B9-Prüffall 8 persönlich nachgewiesen (siehe Nachtrag). Weitere Vorlagenvarianten nicht gesondert bestätigt. |
| 8 | Einen Lade- oder Speicherfehler mit einer Testdatei bzw. einem nicht nutzbaren Testziel auslösen. | Fehler weiterhin angezeigt; keine neue Erfolgsmeldung; gespeicherte Originaldatei bzw. aktueller Schnittstand geschützt. | Nicht persönlich erneut geprüft/gemeldet. |
| 9 | Bei kleiner Fenstergröße im Hauptinhalt nach unten scrollen, laden/speichern und kurz darauf einen weiteren Vorgang auslösen. | Status oben weiterhin sichtbar, Texte gut lesbar, neuer Erfolg nicht durch alten Timer verkürzt; keine Überdeckung von Analyse-/Fehleranzeige, kein Fokuswechsel oder Signalton. | **Dezente Statusmeldungen akzeptiert.** Besondere Fenstergrößen, Timer- und Parallelfälle nicht gesondert persönlich bestätigt. |
| 10 | Film wechseln und einen vorhandenen fachlichen Hinweis beobachten. | Vorherige Cutlist-Meldung und Hinweis verschwinden; neue Analyse/Datei hat ihren eigenen unveränderten Status. | Nicht persönlich erneut geprüft/gemeldet. |

Die persönliche Kurzabnahme von B1/B2 am **20.12.2026** war erfolgreich.
Sie bezieht sich auf den geprüften Programmstand
`a3a336e258b04feed9a467ad9ab485663a6fa493`. Eine lediglich vom Server
geladene Cutlist liegt nicht automatisch als lokale Datei vor; deshalb
war diese ursprüngliche Kurzabnahme noch kein erneuter persönlicher
Nachweis des Schutzes bereits lokal vorhandener fremder Cutlists.
Nicht durchgeführte oder nicht gesondert bestätigte Prüfungen werden
nicht als persönlich bestanden gewertet.
Der bereits gesicherte Paketsatz vom 19.12.2026 bleibt unverändert.

### Nachtrag – persönlich nachgeholter Prüffall (20.12.2026)

In der anschließend persönlich geprüften Portable-Prüffassung B3/B9
(Funktionscommit `506c0d9c21eb04e20e6de23e99a86aea55f28db0`) wurde
der Überschreibschutz einer bereits lokal vorhandenen fremden Cutlist
von Ralf überprüft: Bei „Nein“ blieb die Original-Cutlist unverändert
und es entstand kein Batch-Auftrag. Dieser konkrete Prüffall ist
**persönlich bestanden**. Zudem wurden das Laden lokaler und Server-Cutlists
ohne OK-Dialog sowie die dezente Speicher-Statusmeldung erneut akzeptiert.
Siehe [B3/B9-Prüfhinweise, Prüfpunkte 8 und 11](PRUEFHINWEISE-BUILD77-B3-B9.md#persönliche-abnahme-20122026).

Dies ist ein Nachweis am späteren B3/B9-Funktionsstand, kein rückwirkender
Test der eingefrorenen B1/B2-Binärdateien. Andere fremde, umgerechnete
oder qualitätsabweichende Vorlagen, weitere Überschreibentscheidungen
und nicht berichtete Details werden dadurch nicht als bestanden gewertet.

Die persönlichen Funktionsrestpunkte von Cluster A sind weiterhin in
[PRUEFHINWEISE-BUILD77-CLUSTER-A.md](PRUEFHINWEISE-BUILD77-CLUSTER-A.md)
ausgewiesen. Dieser B1/B2-Schritt ersetzt keine persönliche Abnahme von
Cluster A und enthält keine Freigabe zur Veröffentlichung.

## Technischer Nachweis

Der Release-Build, die gezielten automatisierten Tests, der vollständige
Regressionslauf, der Vergleich mit den bekannten Prüfumgebungsfehlern und
die Paketprüfungen werden im Abschlussnachweis dieses Prüfpakets erfasst.

### Automatisierte Ergebnisse (19.12.2026)

| Prüfung | Ergebnis |
|---|---|
| Restore (.NET SDK 10.0.303) | Erfolgreich; NuGet-Audit offline |
| Vollständiger Release-Rebuild 2.0.0.77 | 0 Fehler; 6 NU1900-Warnungen zur nicht erreichbaren NuGet-Sicherheitsrisikoabfrage |
| Gezielter UI-Lauf (CutlistFeedbackUiTests, CutlistRatingUiTests) | 30/30 bestanden |
| Erweiterter Cutlist-/App-/Fenster-/Batch-Regressionslauf | 635 bestanden, 1 bekannter NTFS-Prüfumgebungsfehler |
| Vollständiger Solution-Lauf | 2589 bestanden, 7 fehlgeschlagen, 2 übersprungen (gesamt 2598) |
| Vergleich mit gesichertem Cluster A | Exakt dieselben sieben fehlgeschlagenen Tests; sieben zusätzliche bestandene Tests, keine neue Fehlergruppe |
| Portable-Programmdateien / mitgelieferte Werkzeuge | 17 Programmdateien bytegleich mit dem getesteten Release-Build, 106 Werkzeugdateien bytegleich mit Cluster A |

Die neuen automatisierten UI-Tests prüfen die gemeinsame nicht fokussierbare Anzeige, genaue Texte (einschließlich Umlauten), Timer-Neustart, fachliche Hinweise, überholte Rückmeldungen/Filmwechsel und die tatsächlichen lokalen und Server-Importpfade ohne OK-Dialog. Bestehende Schutz- und Speichertests wurden ausgeführt. Der persönliche Nachweis vom 20.12.2026 ist oben separat dokumentiert.

Die bekannten NTFS- und Windows-Kindprozess-Fehler werden nicht als bestanden gewertet; der vollständige Testlauf bleibt technisch nicht vollständig grün. Ein vollständig grüner Regressionstest in uneingeschränkter Umgebung ist weiterhin offen. Abgleich der fehlgeschlagenen Testnamen mit Cluster A:

- CutAssistantNext.App.Tests.Services.CutlistAutomaticSaveTests.RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions
- CutAssistantNext.App.Tests.Services.Cutting.MovieOutputTargetResolverTests.RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind
- CutAssistantNext.App.Tests.Settings.Build62SettingsTests.WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe
- CutAssistantNext.App.Tests.Settings.WorkingDirectoryInfoTests.MissingReadPermissionIsReportedAndAclIsRestored
- CutAssistantNext.Media.Tests.Tools.CutToolRunnerTests.CancellationTerminatesChildProcessBeforeReturning
- CutAssistantNext.Media.Tests.Tools.ToolProbeRunnerTests.ConcurrentReadersAvoidDeadlockOnLargeHelpOutput
- CutAssistantNext.Media.Tests.Tools.ToolProbeRunnerTests.ReadsBothOutputStreamsAndPreservesFailureExitCode

Der vorherige Cluster-A-Paketsatz bleibt unverändert. Die aktuelle Portable-Prüffassung ist lokal unter dem oben genannten Pfad bereitgestellt; ZIP, Git-Bundle, detaillierte Testprotokolle, PRUEFNACHWEIS.json und SHA-256-Manifeste befinden sich im selben Prüfpaketordner.
