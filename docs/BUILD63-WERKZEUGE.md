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

## Ergänzung für Build 77 (Entwicklung, 21.12.2026)

**Hinweis zu FFmpeg und otr-can Light:**

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Beide EXE-Pfade in **Einstellungen → FFmpeg-Werkzeuge** auf das neu gewählte, vollständige Werkzeugpaket einstellen und gemeinsam prüfen. Die bestehende Funktionsprüfung prüft einen H.264-Streamcopy-Referenzfall; ein positives Ergebnis deckt noch nicht jeden AAC-Grenzfall ab. Die Prüfung während jedes tatsächlichen Schnitts bleibt verbindlich. Bei erneutem Fehler die angebotenen sicheren Alternativen bewusst auswählen; MP4Box repariert keine vorhandenen Tonfehler.

Keine neue allgemeine Mindestversion und keine Änderung der bisherigen Versionsprüfung. [Technischer Vergleich und Vorschlag zur Erweiterung der Funktionsprüfung](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md).
