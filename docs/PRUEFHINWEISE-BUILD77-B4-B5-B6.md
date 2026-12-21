# CAN 2.0 – Build 77 – B4/B5/B6: Kontrollplayer und persönliche Freigabe

Stand: 21.12.2026 · Entwicklungsprüffassung, persönliche Zwischenabnahme 9/14.

Ausgangsbasis: persönlich abgenommener B3/B9-Funktionsstand
`506c0d9c21eb04e20e6de23e99a86aea55f28db0`, gesicherter Abnahmecommit
`145f37ccb9092477b07a996c399232dee46c9e59`.
[B3/B9-Nachweise](PRUEFHINWEISE-BUILD77-B3-B9.md) ·
[Cluster-B-Konzept](KONZEPT-BUILD77-CLUSTER-B.md).

## Bedienung und Implementierung

- **Schließen**, Esc und Fensterschließkreuz beenden die aktuelle Prüfung
  neutral. Auch Programmende, Öffnen, Abspielen, Anfahren von Prüfstellen
  oder ein Fehler sind keine persönliche Freigabe.
- **Schließen und freigeben** ist eine ausdrückliche Einzelaktion. Keine
  zweite Ja/Nein-Frage; kein Default-Enter, keine Tab-/Tastatur-Freigabe.
  Der Player muss erfolgreich geöffnet und fehlerfrei sein. Auch seine
  asynchrone Freigabe/Entsorgung muss erfolgreich abgeschlossen sein.
- Einzelschnitt: Beim Schließen wird nur das zu dieser Prüfung gehörige
  Abschlussfenster mit geschlossen. „Schnittprüfung erneut öffnen“ bleibt
  im Hauptfenster verfügbar und zeigt den persönlichen Status des konkreten
  Ergebnisses. Neutrales Schließen setzt eine bestehende Freigabe nicht zurück.
- Batch: Zur sichtbaren Batch-Übersicht zurückkehren, wenn der Player beim
  Schließen aktiv war; bei einem zwischenzeitlichen Fensterwechsel keinen
  Fokus erzwingen. Die konkrete Auftragsreferenz wird beim Öffnen gespeichert;
  eine andere aktuelle Zeilenauswahl ändert den Freigabeadressaten nicht.
  „Als geprüft freigeben“ bleibt als ausdrückliche Aktion für persönlich
  extern geprüfte Filme erhalten. Bewertung und Upload bleiben separat.
- Korrektur: Erfolgreiches Öffnen des Kontrollplayers ist nur Voraussetzung
  für die spätere ausdrückliche Aktion, keine persönliche Freigabe. Die
  vorhandene Aktion „Geprüfte Korrektur übernehmen“ behält die
  Korrekturidentität und das bisherige Ergebnis; der Hinweis auf die
  Erhaltung der bisherigen Datei steht vor der Aktion. Die zweite gleiche
  Ja/Nein-Abfrage entfällt. Fehler, veraltete Korrekturen und fehlende
  Dateien sperren die Freigabe.

### Identität und Verantwortlichkeiten

Beim technischen Erfolg wird die vorhandene Ausgabeidentität übernommen oder
die SHA-256-Identität der tatsächlichen Ausgabe erfasst. Ohne gesicherte
Identität bleibt ein technisch erfolgreiches Ergebnis unfreigegeben. Der
Kontrollplayer prüft diese Identität bei der Ausgabeöffnung und hält einen
reinen Lesezugriff ohne Schreib-/Löschfreigabe während der Wiedergabe.
Bei ausdrücklicher Freigabe wird die konkrete Datei nach dem Schließen des
Players erneut vollständig per SHA-256 und Metadaten überprüft. Die Datei
bleibt bis zur Statusänderung lesend gesperrt. Vor und nach der
asynchronen Prüfung wird der konkrete Auftrags-/Korrekturstand erneut geprüft.
Mehrfachklicks und eine neutrale Schließanforderung während der noch
ausstehenden Freigabe dürfen keine weitere oder implizite Freigabe erzeugen.

Alle Änderungen betreffen Ergebnis-/Prüfkontext, Status, UI und
Freigabeentscheidung. Schnittmotoren, Audioverarbeitung, Schnittgrenzen,
Originalschutz und die B1/B2/B3/B9-Logik bleiben unverändert. Kein
automatischer Upload, keine automatische Bewertung; B7/B8 und LLC bleiben
zurückgestellt.

## Persönliche Abnahme (Zwischenstand 21.12.2026)

Mit der separaten Portable-Prüffassung **2.0.0.77** und eigenen
Testaufnahmen bzw. Testkopien arbeiten. Laut ausdrücklichem Anwenderbericht
sind die Punkte 1–9 persönlich bestanden (9/14); Punkte 10–14 bleiben offen.
Die optische Nachkorrektur aus Punkt 9 ist separat persönlich nachzuprüfen.
Keine echten Originaldateien verändern; gezielte Dateiveränderungen nur
mit entbehrlichen Testausgaben durchführen.

| Nr. | Prüfschritt | Erwartung | Status |
|---|---|---|---|
| 1 | Einzelschnitt erfolgreich erstellen, Kontrollplayer aus Abschlussfenster öffnen. | Zwei Schaltflächen, eindeutige Statusanzeige „Schnitt fertig – persönliche Prüfung ausstehend“; Öffnen/Abspielen ändert nichts. | Persönlich bestanden |
| 2 | „Schließen“, Esc und Fensterschließkreuz jeweils testen. | Nur Player und zugehöriges Abschlussfenster schließen; Hauptfenster bleibt; keine persönliche Freigabe. | Persönlich bestanden |
| 3 | Erneute Schnittprüfung öffnen, Film persönlich prüfen, „Schließen und freigeben“. | Keine zusätzliche Ja/Nein-Abfrage, persönlicher Status „Persönlich geprüft und freigegeben“. | Persönlich bestanden |
| 4 | Erneut öffnen und neutral schließen. | Bereits bestätigter Status bleibt; neue Ausgabe beginnt mit ausstehender persönlicher Prüfung. | Persönlich bestanden |
| 5 | Im Player Enter/Esc, Doppelklick und Wechsel zu anderem Fenster prüfen. | Keine Tastatur-Freigabe; höchstens eine ausdrückliche Freigabe, kein ungeplanter Fokuswechsel. | Persönlich bestanden |
| 6 | Zwei Batch-Filme schneiden, ersten öffnen, im Batch-Fenster zweiten auswählen, ersten Player neutral schließen. | Rückkehr zur Batch-Übersicht, beide weiterhin persönlich ungeprüft; kein falscher Bezug. | Persönlich bestanden |
| 7 | Ersten Batch-Film persönlich im Player prüfen, anderen Auftrag auswählen, „Schließen und freigeben“. | Nur erster Film freigegeben; Haupt-/Batch-Fenster bleiben. Keine Bewertungs-/Upload-Automatik. | Persönlich bestanden |
| 8 | Zweiten Film extern persönlich prüfen und „Als geprüft freigeben“ klicken. | Genau der ausdrücklich gewählte Film freigegeben, keine zweite Ja/Nein-Frage. | Persönlich bestanden |
| 9 | Testausgabe nach Schnitt, vor Öffnen/externem Freigabeklick umbenennen bzw. verändern. | Keine Freigabe fehlender oder veränderter Ausgabe. Keine Auswirkung auf andere Aufträge. | Bestanden; optische Nachprüfung offen |
| 10 | Geeigneten Player-Fehler mit Testausgabe hervorrufen. | Keine persönliche Freigabe aus fehlerhaftem Player; nachvollziehbarer Fehlerhinweis. | Offen |
| 11 | Test-Batch-Auftrag überarbeiten und in neue Datei schneiden; Korrekturprüfung neutral schließen. | Bisheriger Film bleibt erhalten, kein automatisches Übernehmen. | Offen |
| 12 | Korrektur persönlich prüfen und „Schließen und freigeben“ bzw. „Geprüfte Korrektur übernehmen“ wählen. | Ausschließlich konkrete gültige Korrektur übernehmen; Hinweis auf erhaltenen bisherigen Film; keine redundante Bestätigung, beide Dateien vorhanden. | Offen |
| 13 | Mit zwei Bildschirmen Player/Abschluss-/Batch-Fenster positionieren und erneut öffnen. | Persistente Geometrie, Fokus nur zur passenden sichtbaren Übersicht, kein Schließen fremder Ergebnisfenster. | Offen |
| 14 | B1/B2 laden/speichern, B3/B9-Speicherstandard/Schutz und Cluster-A-Tonfehlerdialog kontrollieren. | Bisheriges Verhalten unverändert; Schutzabfragen, Tonentscheidungen, Originalschutz bleiben. | Offen |

Die persönliche Sicht-/Funktionsabnahme ist nicht durch automatisierte Tests
ersetzbar. Insbesondere die nicht ausdrücklich bestätigten Detailprüfungen aus
Cluster A und B1/B2/B3/B9 bleiben korrekt offen.

### Optische Nachkorrektur zu Punkt 9

Fehler im unteren Batch-Statusbereich fett und dunkelrot wie der Kontrollplayer
(`#B91C1C`) darstellen. Bei fehlender/nicht erreichbarer, nicht lesbarer oder
veränderter Ausgabe einen verständlichen deutschen Hinweis samt konkretem
Ausgabepfad anzeigen. Normale Statusmeldungen bleiben grau und normal gewichtet.
Keine Änderung der Identitäts-, Originalschutz- oder Freigabeentscheidung.
Die persönlich bestandene Sicherheitsprüfung 9 bleibt davon unabhängig.

Umgesetzt am 21.12.2026 ausschließlich in der Anzeige von Batch-CAN;
der Kontrollplayer und die Identitätsprüfer blieben unverändert.
Gezielte WPF-Tests: fehlende Ausgabe beim Öffnen/bei Freigabe,
veränderte Ausgabe mit gleichem Zeitstempel und gleicher Länge,
Zuordnung des Fehlers auch bei zwischenzeitlichem Zeilenwechsel,
Farb-/Gewichtswechsel und Zurücksetzen auf den normalen Status.

- Release-Build 2.0.0.77: 0 Fehler, 7 bekannte NU1900-Warnungen
  (nicht erreichbare NuGet-Sicherheitsdatenbank; ein zusätzlicher temporärer
  WPF-Projekt-Hinweis). Der erste parallele Aufruf lieferte Exit 1 ohne
  Compilerfehler; der Einzelprozess-Gegenlauf war erfolgreich.
- Gezielte Tests: 5/5 bestanden.
- Vollständige Regression: 2.650/2.659 bestanden, 7 unverändert bekannte
  Umgebungsfehler und 2 unverändert übersprungene Tests (identische Namen
  wie unten dokumentiert), drei zusätzliche bestandene Tests.
  Ein vollständig grüner Lauf bleibt offen.
- Persönliche Nachprüfung: mit der separaten Status-Prüffassung unter
  `artifacts/prueffassung-2.0.0-build77-cluster-b4-b5-b6-status/Portable`
  eine entbehrliche, erfolgreich geschnittene, noch ungeprüfte Testausgabe
  wie in Punkt 9 vorübergehend umbenennen bzw. in einer Testkopie ändern.
  Sichtbar: dunkles Rot, Fettdruck, deutscher Hinweis, konkreter Dateipfad.
  Kein Film wird freigegeben; nach Wechsel zur normalen Queue-Anzeige
  ist der Status wieder grau. Die bereits geprüfte Portable-Fassung
  bleibt separat erhalten. Keine absichtliche Playerstörung in dieser Fassung.
- Status-Portable: Version 2.0.0.77 bestätigt, 17 Programmdateien bytegleich
  zum Release-Build, App-DLL bytegleich zur getesteten DLL, 106 Werkzeugdateien
  bytegleich zu B4/B5/B6, vollständiges Dateimanifest 256/256 per SHA-256
  geprüft. Der erste Dateikopiervorgang wurde durch einen Konsolenpufferfehler
  unterbrochen; die separate Kopie anschließend vollständig vervollständigt
  und geprüft. Die ursprüngliche Fassung wurde nicht geändert.

### Prüfpunkt 10: Vorschlag für eine getrennte Fehler-Prüffassung (noch offen)

Keine Ausgabedatei umbenennen, ersetzen, sperren oder beschädigen: das würde
lediglich die Identitäts-/Zugriffsprüfung aus Punkt 9 wiederholen. Auch nicht
die globale libmpv-DLL, den PATH, die reguläre Installation oder Treiber
manipulieren; das könnte bereits den Hauptplayer oder den Programmstart treffen.

Vorgeschlagen wird eine einmalige, klar als Diagnose gekennzeichnete
separate Portable-Prüffassung, ausschließlich mit Testaufnahmen und
eigenem temporären Benutzer-/Einstellungsbereich. Der vorhandene
`CutReviewController` besitzt eine Fensterfabrik; `CutReviewWindow` erhält
einen `IMediaPlayerService`, und `MpvMediaPlayerService` kann einen
`ILibMpvClient` erhalten. Der reguläre Hauptplayer bleibt unangetastet.

1. Zwei kleine Testfilme erfolgreich in den Batch schneiden, Ausgabeidentitäten
   erfassen lassen. Vor dem Versuch SHA-256 und Dateimetadaten festhalten.
2. Nur für den ersten gewählten Kontrollplayer und nur beim ersten tatsächlichen
   Laden gezielt einen echten nativen libmpv-Fehler herbeiführen: ein
   diagnostischer, weiterleitender Client soll den nativen Ladebefehl nach
   erfolgreich durchlaufenem `OpenVerifiedAsync` mit einem bewusst ungültigen
   lokalen Ladeparameter (z. B. erzwungenem nicht vorhandenen Demuxer) ausführen.
   Die konkrete Variante ist erst in der isolierten Testfassung gegen die
   mitgelieferte libmpv-Version nachzuweisen. Keine künstliche Freigabesperre
   und keine vorgetäuschte Identitätsprüfung; den realen Fehler/Exception bzw.
   `MediaPlayerState.Error` durch den normalen Kontrollplayerpfad verarbeiten.
3. Kontrollplayer: verständlicher Fehlerhinweis; „Schließen und freigeben“
   nicht ausführbar. Neutral schließen; der erste Film bleibt persönlich
   ungeprüft, der zweite unverändert. Kein Upload, keine Bewertung.
4. Den Fehlerauslöser einmalig automatisch deaktivieren bzw. die unveränderte
   reguläre Prüffassung verwenden; zweiten Auftrag normal öffnen und ggf.
   ausdrücklich freigeben. SHA-256/Metadaten der Testausgaben erneut vergleichen.
5. Den nativen Fehler, erfolgreiche Identitätsprüfung vor dem Fehler,
   Freigabestatus beider Aufträge und die Wiederherstellung protokollieren.
   Nur wenn alle Nachweise vorliegen, Punkt 10 persönlich als bestanden markieren.

Dies ist ausschließlich ein Vorschlag. Die konkrete Diagnosefassung, ihr
Schalter und der native Fehlerauslöser wurden noch nicht umgesetzt oder
persönlich geprüft. Die vorhandenen automatisierten Playerfehler-Tests
(`CutReviewApprovalUiTests.cs`, Szenarien `load-failure`, `player-error`
und `dispose-failure`) bleiben getrennte technische Nachweise.

## Automatisierte technische Prüfung

- Release-Build .NET SDK 10.0.303, Version 2.0.0.77: 0 Fehler, 6 bekannte
  NU1900-Warnungen (NuGet-Sicherheitsdatenbank in der Ausführungsumgebung nicht erreichbar).
- Gezielte B4/B5/B6-, Kontrollplayer-, Batch- und Layoutprüfungen: 177/177 bestanden.
- Erweiterte App-Regression: 752/753 bestanden, 1 bekannte Fehler, 0 übersprungen.
- Vollständige Regression: 2647/2656 bestanden, 7 bekannte Fehler, 2 übersprungen.
- Gegenüber B3/B9: 21 zusätzliche bestandene Tests; identische Fehler- und Skip-Namen, keine neu festgestellten Fehler im abschließenden Lauf.

Der erste gezielte Testlauf wurde durch einen falschen Dispatcher-Kontext
des neuen simulierten Batch-Klicks im Testaufbau abgebrochen. Der Test
wurde auf den echten WPF-Dispatcher-Ereignisablauf umgestellt, nicht
entfernt oder übersprungen. Der abschließende Lauf ist maßgeblich;
das erste Protokoll bleibt als Nachweis erhalten.

Die bekannten Fehler betreffen vier NTFS-ACL-Prüfungen sowie drei Prüfungen
zur Prozess-/Streambehandlung in dieser eingeschränkten Ausführungsumgebung:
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

Ein vollständiger grüner Lauf in uneingeschränkter Umgebung bleibt erforderlich.

### Portable-Prüfsatz

- 17 Programmdateien bytegleich zum getesteten Release-Build.
- 106 Werkzeugdateien bytegleich zum vorherigen gesicherten B3/B9-Prüfsatz.
- ZIP, Dateimanifest, TRX-Berichte, Buildprotokoll, Git-Bundle und SHA-256-Nachweis
  werden separat im B4/B5/B6-Prüfsatz abgelegt.

Die persönliche B4/B5/B6-Abnahme ist mit 9/14 Zwischenstand noch nicht
abgeschlossen; keine Veröffentlichung oder Übernahme in main.

### Separater Praxisfall vom 21.12.2026

„Das Reich der Sonne“ wurde nach ausdrücklicher Abwahl der fehlerhaften AC3-Spur mit dem neueren FFmpeg/ffprobe-Paar erfolgreich framegenau geschnitten und technisch übernommen. Das ist ein Werkzeugkompatibilitätsnachweis, keine persönliche Filmfreigabe und keine Abnahme eines B4/B5/B6-Prüfpunkts. [Technischer Prüfnachweis](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md). Die automatisierten Regressionsergebnisse und offenen persönlichen Prüfpunkte bleiben unverändert.
