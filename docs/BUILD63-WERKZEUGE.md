# Medienwerkzeuge für Cut Assistant Next 1.0.3 Build 63

| Werkzeug | Aufgabe | Einrichtung |
| --- | --- | --- |
| libmpv 0.41.0 | Wiedergabe | Mitgeliefert |
| otr-can 0.1.6-audio-diag.1 | Bildgenauer Schnitt unterstützter Quellen | Mitgeliefert unter `tools/otr-can/otr_can.exe`. Benötigt Visual C++ v14 Redistributable x64. |
| FFmpeg und ffprobe | Medienanalyse, Vorbereitung und otr-can | Separat einrichten und unter **Einstellungen → FFmpeg-Werkzeuge** prüfen. |
| GPAC/MP4Box | Schneller Schnitt ohne Neukodierung | Separat einrichten und unter **Einstellungen → Schnittanwendung** prüfen. |
| FFMS2 mit ffmsindex und zugehörigen DLLs | Indexierung für otr-can | Separat einrichten und unter **Einstellungen → OTR-CAN-Werkzeuge** prüfen. |

Batch-CAN verwendet die vorhandene Werkzeugkonfiguration. Bei E-AC-3 oder einem bestätigungspflichtigen Audio-/Video-Sonderfall kannst du den Film im Einzelschnitt prüfen und gegebenenfalls den angebotenen MP4Box-Wechsel bestätigen. Die bisherigen MP4Box-Grenzen an Keyframes gelten auch im Batch. Kontrolliere Bild, Ton und Übergänge vor der Freigabe.

[Voraussetzungen und Bezugsquellen](../installer/HINWEIS-DOTNET-UND-WERKZEUGE.txt) · [Batch-CAN-Anleitung](BUILD63-BATCH-CAN-WPF.md)
