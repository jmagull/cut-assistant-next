# Cut Assistant Next – Tooltips und erster Batch-Versuch

Basis des lokalen Entwicklungszweigs `codex/build63-next` ist der veröffentlichte Tag `v1.0.3-build62`, Commit `87c6ffa8c9fc0b97f9b62d180b5e29ace4990fca`. Die lokale Validierung verwendet `CanBuildNumber=63`.

## Anzeige der aktiven Schnittkürzel

Die vier vorhandenen Schaltflächen verwenden die aktive `PlaybackShortcuts`-Belegung. CAN aktualisiert die Tooltips beim Start und beim Übernehmen des Dialogs für Tastenkürzel. Entfernte Belegungen ergeben eine Beschriftung ohne Tastenkürzel. Der Tooltip ist auch bei deaktiviertem Button sichtbar, etwa ohne Film. Standard, Power-User 1 und Power-User 2 verschieben dieselben Buttons. Der Rot-/Grün-Wechsel und die Tastaturaktionen bleiben unabhängig von der Anzeige.

## Befund zum Einzelschnitt

| Schritt | Vorhandener Einstieg | Für einen späteren Batch-Dialog |
| --- | --- | --- |
| Film, Schnittbereiche und Ausgabe wählen | `MainWindow.ShowCutOutputAsync`, `MovieOutputTargetResolver` und `CutRequestFactory` | Vor dem Einreihen auflösen. `CutRequestFactory` normalisiert den Schnittplan mit dem vorhandenen Behaltebereichsaufbau. |
| Auftrag festhalten | `CutRequest` enthält absolute Quell-, Arbeitsdatei- und Zielpfade, kopierte Behaltebereiche, Bildrate, TEMP-Verzeichnis und Überschreibfreigabe | Motor und Werkzeugkonfiguration explizit zuordnen. Im Prototyp sind Werkzeugpfade beim Aufruf festgelegt. |
| Schneiden und fertige Datei prüfen | `ICutEngine.RunWithResultAsync`, `Mp4BoxCutService` und `OtrCanCutService` | Die Dienste benötigen kein WPF-Fenster. Sie melden `CutProgressUpdate`, akzeptieren einen Abbruchtoken und geben `CutResult` zurück. Die bestehenden Dienste und Medienworkflows übernehmen Speicherplatzprüfung, TEMP-Bereinigung und geschützte Zielübernahme. |
| Entscheidungen abfragen | WPF-Dialoge für Überschreiben, Video-/Audio-Vorbereitung, sehr kurzen MP4Box-Endabschnitt und Wiederherstellung bei Audiofehlern | Entscheidungen als Teil der Auftragsvorbereitung oder einzeln während der Ausführung abbilden. Insbesondere einen anderen Motor erst nach expliziter Entscheidung verwenden. |
| Fertigen Film kontrollieren | `CutCompletionViewModel` und WPF-Abschlussdialog | Ergebnis und Prüfstellen sind über `CutResult` verfügbar. Automatischen Kontrollplayer-Start getrennt betrachten. |

Für den ersten Versuch verwendet `SerialBatchCutQueue` vorbereitete MP4-Schnittaufträge und die bestehenden Sperren der Schnittdienste. Die Warteschlange kopiert die übergebene Liste beim Start. Sie erstellt pro Auftrag einen Motor, wartet auf dessen Abschluss und hält Status, Fehler, Ergebnis und Protokoll getrennt. Bestehende Ziele und Aufträge mit Überschreibfreigabe werden im Prototyp abgelehnt. Scheitert ein Auftrag, bleibt sein Fehler beim Auftrag und der nächste startet. Ein Abbruch beendet den laufenden Auftrag über seinen Abbruchtoken. Danach erhalten wartende Aufträge den Status `NotStarted`.

Der Prototyp verwendet die direkte Schnittausführung für die vorbereitete AAC/MP4-Testdatei. Abweichende Eingaben mit erforderlicher Vorbereitung oder kurzer Endbereichsprüfung sowie interaktive Audio-Wiederherstellung bleiben Aufgaben für die spätere Auftragsvorbereitung. Der Hauptfensterablauf verwendet weiterhin seine bisherigen Dialoge. Eine Batch-Oberfläche, parallele Schnitte und Wiederaufnahme nach einem Programmneustart sind spätere Schritte.

## Konsolenversuch wiederholen

Das Projekt liegt unter `tools/prototypes/BatchCan` und ist getrennt von der Produktoberfläche. Als Eingabe dient die synthetische Build-62-Datei `two-aac-keyframes.mp4` aus `evidence/external-native/input`. Sie muss zwei AAC-Spuren und die vorbereiteten Bereiche von 0 bis 2 und von 4 bis 6 Sekunden enthalten.

```powershell
dotnet run --project .\tools\prototypes\BatchCan\BatchCan.csproj -c Release `
  -p:CanBuildNumber=63 -- `
  $Ausgabeordner $Testdatei $MP4Box $OtrCan $FfmsIndex $Ffmpeg $Ffprobe
```

Das Programm legt einen eigenen Unterordner für die Resultate an. Es führt zuerst MP4Box und otr-can erfolgreich hintereinander aus. Anschließend provoziert es einen Fehler mit einem fehlenden Eingang und prüft den folgenden otr-can-Auftrag. Der zweite Auftrag hat jeweils eigene Quell- und Zielangaben. Mit ffprobe werden zwei AAC-Spuren und etwa vier Sekunden Dauer pro fertiger Ausgabe geprüft. Der Lauf protokolliert den Zustand jedes Auftrags und überprüft die unveränderte Quelldatei sowie die TEMP-Bereinigung.

## Prüfergebnisse vom 21.11.2026

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build der Solution und des Prototyps | 0 Fehler, 0 Warnungen |
| Tooltip- und Warteschlangentests | 5/5 bestanden. Der WPF-Test prüft Standardwerte, individuelle Belegungen, Entfernen und Zurücksetzen sowie alle drei Ansichten mit beiden Schnittmodi. Die Warteschlangentests prüfen die Reihenfolge, eingefrorene Aufträge, Fehlerzuordnung, Weiterlauf, Abbruch und Zieldateischutz. |
| Nativer Batch mit MP4Box und otr-can | Erst `Succeeded → Succeeded`, dann `Failed → Succeeded`. Drei Ausgaben mit ffprobe geprüft, keine Ausgabe für den fehlgeschlagenen Auftrag. Quelle und TEMP-Bereinigung bestätigt. |
| Core und Cutlists | 200/200 und 80/80 bestanden |
| Media mit aktivierter nativer MP4Box-Matrix | 421/421 bestanden |
| App-Gesamtlauf | 1.587/1.591 bestanden. Die vier ACL-Tests scheiterten mit denselben Meldungen auch in der vorhandenen Build-62-Testassembly in derselben Ausführungsumgebung. |

Die TRX-Dateien der fünf fokussierten Prüfungen, der nativen Media-Suite und des Build-62-ACL-Vergleichs liegen im lokalen Entwicklungsordner unter `.build/test-results`. Die vier Batch-Auftragsprotokolle liegen unter `.build/batch-native`. Die persönliche Prüfung des neuen Entwicklungsstands auf einem regulären Windows-Desktop steht aus.
