# Build 77 – P1: MP4Box-Fallback bei nicht eindeutigen Bildzeiten

Stand: 22.12.2026 · unveröffentlichte Portable-Prüffassung 2.0.0.77.

**Nachtrag nach der persönlichen Prüfung:** Der Anwender hat die sechs
zusammengefassten Praxisfälle des zuletzt vorgelegten Prüfsatzes mit
„alles check :-)“ bestätigt. Die persönliche P1-Praxisabnahme im bestätigten
Umfang ist erfolgreich abgeschlossen. Nicht individuell bestätigte
Sonderfallvarianten sind nicht nachträglich als persönlich bestanden
zu werten; die technischen Nachweise genügen für die betreffenden
Sonderfälle. Siehe die
[zusammengeführte KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md).

## Entwicklungsbasis und Abgrenzung

Der B4/B5/B6-Zwischenstand einschließlich der akzeptierten technischen Prüfung Nr. 10 wurde vor der Umsetzung separat gesichert: `d80435aea0ed4ebef171f5bfe105c8427fc1db70`. Das vollständige Git-Bundle unter `artifacts/sicherung-build77-b4-b5-b6-vor-p1-20261222/build77-vor-p1.bundle` wurde verifiziert (SHA-256 `772B0FD77E48C3B88BD37C87184F4458E22EB9A8CFE58609D533FE48C073D42F`).

B4/B5/B6 zum Zeitpunkt der P1-Umsetzung: neun der 14 Punkte persönlich bestanden, Nr. 10 ausschließlich technisch akzeptiert, Nr. 11–14 und die optische Nachprüfung von Nr. 9 noch offen. Die spätere risikoorientierte Abnahmeentscheidung steht im verlinkten KISS-Bericht. B7/B8 und LosslessCut waren bei der P1-Umsetzung zurückgestellt.

## Umsetzung und Sicherheitsgrenzen

- Die strenge FFMS2-Prüfung bleibt identisch; nur die bisherige Ausnahme für doppelte/rückläufige Mikrosekunden erhält eine typisierte Ursache. Der Motor startet weiterhin nicht.
- Eine separate Qualifikation liest den vollständigen Bild- und Keyframeindex, gleicht die Videopaketanzahl und Laufzeit ab und prüft, ob die Behaltebereiche auf einem hinreichend eindeutigen Zeitraster mit verwendbaren Keyframes liegen. Kein Angebot bei ungültigen Werten, fehlenden/verkürzten Indizes, unplausiblen Zeitsprüngen, nicht sicheren Endbereichen oder unklarer Zuordnung. Nominal 25/50 fps, maximal vier Intervalle Abweichung vom nominellen Raster, maximal drei Intervalle Vorwärtssprung bzw. eines rückwärts. Diese bewusst konservativen Grenzen sind **keine** neue otr-can-Freigabe oder allgemeine Reparatur.
- Der gemeinsame Dialog verwendet die tatsächlich ausgeführte Motorbezeichnung, identischen Text, ausdrückliche MP4Box-Auswahl, den sichtbaren Warnhinweis, technische Details links und Abbrechen rechts. Die normale Audioentscheidung bleibt unverändert. Enter, Escape bzw. Schließen dürfen keinen Motorwechsel bewirken.
- Einzel: nach geschützter Bereinigung Neustart nur bei ausdrücklicher Auswahl. Batch: nur der konkrete Auftrag wechselt zu „Entscheidung erforderlich“; nach Auswahl wartet derselbe Auftrag bis zum nächsten Batch-Start. Andere Aufträge laufen unabhängig weiter.
- Originalidentität (SHA-256 und Metadaten), unveränderter Schnittplan, Zielidentität und Überschreibentscheidung werden erneut überprüft. Bei AVI wird die MP4-Kopie erneut verlustfrei vorbereitet, Paketanzahl und Struktur verifiziert und die vollständigen FFMS2-Zeit-/Keyframe-Dateien müssen exakt mit dem zuvor geprüften Versuch übereinstimmen. Keine temporären Pfade aus dem alten Versuch wiederverwenden.
- Batch-CAN bietet hierfür bei unterstützter H.264-AVI ausdrücklich eine verlustfreie Vorbereitung an; ohne Zustimmung kein Einreihen. Bestätigungspflichtige MP3-Umkodierung des regulären otr-can bleibt in Batch wie bisher zurückgestellt. MP4Box muss mit ffprobe verfügbar sein, bei AVI zusätzlich mit zusammengehörigem FFmpeg/ffprobe und FFMS2. Speicherbedarf und Zielprüfung werden erneut geprüft.
- Regulärer geschützter MP4Box-Ausgabepfad und unveränderte Schnittbereiche; keine automatische Neukodierung, keine Bildzeitreparatur, kein automatischer Wechsel. Keine automatische persönliche Freigabe, Bewertung oder Veröffentlichung.

## Reale technische Prüfungen (keine persönliche Abnahme)

Die Produktionsprüfung der aus der Analyse vom 22.12.2026 stammenden unveränderten vollständigen FFMS2-Listen wurde mit `tools/Test-Build77-FrameTimeFallback.ps1` wiederholt. Nachweise im Prüffassungsordner:

| Fall | Strikte Bildzeitprüfung | Separate Alternative |
|---|---|---|
| Gletschergrab AVI, 377.445 Bilder | Bild 257, 5.180.000 µs doppelt | qualifiziert, Original-Cutlist 423,76 s / 6475,28 s |
| Gletschergrab vorbereitete MP4 | identischer Fehler | qualifiziert, gleiche Cutlist |
| Star Wars – Die letzten Jedi AVI, 482.403 Bilder | Bild 257, 5.180.000 µs doppelt | qualifiziert, synthetischer 60-s-Behaltebereich ab 420 s (keine zugehörige Cutlist verwendet) |
| Ein Kronprinz zu Weihnachten AVI | 181.161 gültige Bildzeiten (25 fps) | nicht erforderlich |
| Bon Appetit MP4 | 374.995 gültige Bildzeiten (50 fps) | nicht erforderlich |

Ein realer MP4Box-Gegenlauf mit der vorhandenen verifizierten Gletschergrab-MP4-Arbeitskopie über den regulären `Mp4BoxCutWorkflow` samt neuer Zielprüfung und Original-Cutlist ergab die **separate** Datei `Gletschergrab-MP4Box-Regressionsausgabe.mp4` (1.824.637.250 Byte, 323.699 H.264- und 269.750 MP3-Pakete). Der normale MP4Box-Prüfstellenanalysator kann wegen „Verworfene Bilder innerhalb des Films sind nicht eindeutig zuzuordnen“ die tatsächlichen Prüfpositionen nicht bestätigen. Der bestehende Warnhinweis/geschätzte Prüfpositionen bleiben erhalten; dies ist keine Freigabe der Bildzeiten oder persönliche Prüfung. Der Gegenlauf prüft den realen MP4Box-Pfad, nicht die komplette neue UI-Entscheidung/erneute AVI-Vorbereitung; diese war zum Zeitpunkt des technischen Gegenlaufs persönlich noch zu testen und wurde später im Rahmen der zusammenfassenden P1-Praxisrückmeldung bestätigt. Star Wars wurde in diesem technischen Gegenlauf nur mit den realen Indexdaten, nicht mit einer neuen vollständigen Schnittausgabe geprüft.

SHA-256 aller sechs vorhandenen Original-/Cutlist-/Bestandsdateien stimmt mit dem vorherigen Analysestand überein; die verwendete Arbeitskopie blieb ebenfalls byteidentisch. Nachweise: `frame-time-replay.json`, `native-mp4box-gletschergrab.json`, `native-output-probe.json`, `native-output-analysis-error.txt`, `native-input-identities.json`. Keine Aufnahmen im Portable-ZIP oder Git.

## Automatisierte Prüfung

- Release-Build 2.0.0.77: **0 Fehler**, sieben bekannte NU1900-Warnungen (NuGet-Sicherheitsdatenbank in dieser Umgebung nicht erreichbar).
- Gezielte Tests: **142/142** (84 App, 58 Media), einschließlich typisiertem Fehler, vollständiger Alternativqualifikation, ungültigen Nachweisen, ausdrücklicher Wahl/Abbruch, nachträglich veränderten Quellen/Zielen, fehlenden Werkzeugen, Batch-Auftragszuordnung, nächstem Batch-Start, Mehrfachklick, gemeinsamem Dialog und sichtbarem Warnhinweis im kompakten Layout.
- Vollständiger abschließender Regressionstest: **2.693 Tests**, davon **2.687 bestanden**, **4 fehlgeschlagen**, **2 übersprungen**. Core 221/221, Media 429/431 (2 übersprungen), App 1957/1961, Cutlists 80/80. Keine neue reproduzierbare Regression festgestellt.
- Vier bereits aus den vorherigen Prüfsätzen bekannte Fehler der Windows-Berechtigungs-/ACL-Tests: `MovieOutputTargetResolverTests.RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind`, `CutlistAutomaticSaveTests.RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions`, `Build62SettingsTests.WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe`, `WorkingDirectoryInfoTests.MissingReadPermissionIsReportedAndAclIsRestored`. Die drei bisherigen Prozess-Tests (zwei ToolProbeRunner, ein CutToolRunner) bestanden diesmal. Ein vorheriger, abgebrochener Lauf zeigte einen WPF-Zeitüberschreitungsfehler in `NamingScriptCatalogTests.ClosingEditorPersistsPlacementAndSplitterIndependentlyOfScriptSave`; im abschließenden vollständigen Lauf bestanden sämtliche Naming-Tests. Diese Beobachtung bleibt als nicht reproduzierte Zeitüberschreitung dokumentiert.
- Unverändert übersprungen: `Mp4BoxRunnerConcatIntegrationTests.ConcatenatesThreeSegmentsWithAllStreamsInOriginalOrder` und `Mp4BoxRunnerConcatIntegrationTests.TailSplitReportsMissingOutputOrKeepsOneValidFrame`. Ein vollständig grüner Lauf in uneingeschränkter Umgebung bleibt erforderlich.
- Logs und TRX: `build-final.log`, `test-targeted-final*`, `test-full-final*`. Der frühere abgebrochene Lauf liegt getrennt unter `test-full*`.

## Ursprüngliche persönliche Prüfanleitung (Stand vor der Rückmeldung)

1. CAN-Prüffassung starten, Version 2.0.0.77 kontrollieren, auf bestehende Werkzeugkonfiguration achten. Für jede neue Ausgabe einen **neuen freien Namen** verwenden.
2. „Gletschergrab“ (AVI mit Original-Cutlist) in **otr-can Light** im Einzelschnitt starten, verlustfreie Vorbereitung bestätigen. Bildzeitdialog kontrollieren: korrekter Titel, gleiche Frage wie beim Tonfehlerdialog, Warntext vollständig sichtbar, technische Details links, Abbrechen rechts. Details müssen den FFMS2-Fehler bei Bild 257 enthalten.
3. Abbrechen, Escape und X jeweils prüfen: keine neue Ausgabe und kein automatischer Motorwechsel. Erneut starten und ausdrücklich „Mit MP4Box schneiden“ wählen. Vorhandenes Original und alte Ausgabe bleiben erhalten. Schnitt, Ton, Synchronität und alle Übergänge im Kontrollplayer persönlich prüfen; geschätzte Prüfpositionen beachten. Normales Schließen gibt nicht frei.
4. „Gletschergrab“ in Batch-CAN aufnehmen, die verlustfreie Vorbereitung bewusst bestätigen. Mit mindestens einem anderen Auftrag starten: nur Gletschergrab erhält die Entscheidung, der andere Auftrag läuft normal weiter. Dialoggestaltung wie im Einzelschnitt, zusätzlich Hinweis für den nächsten Batch-Start. Abbruch lässt keinen neuen Auftrag entstehen; erneutes Öffnen und ausdrückliche Wahl reiht nur den betroffenen Auftrag erneut ein. Erst beim nächsten Batch-Start erfolgt MP4Box, unveränderte Behaltebereiche.
5. „Star Wars – Die letzten Jedi“ mit passender Cutlist wiederholen. Keine Sonderbehandlung für Filmnamen. Bei unverfügbarer Alternative keinesfalls eine MP4Box-Schaltfläche oder einen automatischen Start anbieten; Werkzeugkonfiguration danach wiederherstellen.
6. Gültige AVI „Ein Kronprinz zu Weihnachten“ und gültige 50-fps-MP4 „Bon Appetit“: kein Bildzeit-Fallback. Bei Bon Appetit ggf. die unveränderte Tonfehlerentscheidung inklusive ausdrücklicher Spur-Abwahl prüfen.
7. Mit gesondertem Testziel Überschreibschutz und erneute Zielprüfung prüfen: nach Bildzeitentscheidung in der Batch-Warteschlange eine separate Testdatei am Ziel anlegen, danach Start muss schützen; niemals vorhandene echte Schnittergebnisse verändern.
8. Die noch offenen B4/B5/B6-Prüfungen getrennt anhand der bisherigen Prüfanleitung fortsetzen.

Keine Veröffentlichung. Die persönliche P1-Praxisabnahme wurde nach Vorlage
des Prüfsatzes bestätigt (siehe Nachtrag oben); der vollständig grüne
Regressionstest bleibt offen. Die ausführliche historische Anleitung
dient der Nachvollziehbarkeit und ist keine erneute Pflichtliste.
