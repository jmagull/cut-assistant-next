# Medienwerkzeuge für Cut Assistant Next 2.0 Build 79

| Werkzeug | Aufgabe | Einrichtung |
| --- | --- | --- |
| libmpv 0.41.0 | Wiedergabe | Mitgeliefert |
| otr-can 0.1.7 einschließlich otr-can Light | Bildgenauer Schnitt unterstützter Quellen | Mitgeliefert unter `tools/otr-can/otr_can.exe`. Benötigt Visual C++ v14 Redistributable x64. |
| FFmpeg und ffprobe | Medienanalyse, Vorbereitung und otr-can | Separat einrichten und unter **Einstellungen → FFmpeg-Werkzeuge** prüfen. |
| GPAC/MP4Box | Schneller Schnitt ohne Neukodierung | Separat einrichten und unter **Einstellungen → Schnittanwendung** prüfen. |
| FFMS2 mit ffmsindex und zugehörigen DLLs | Indexierung für otr-can | Separat einrichten und unter **Einstellungen → OTR-CAN-Werkzeuge** prüfen. |

Batch-CAN verwendet die vorhandene Werkzeugkonfiguration. Bei geeigneten Ton- oder Bildzeitfehlern zeigt CAN die technisch verfügbaren Alternativen einheitlich im Einzel- und Batch-Schnitt an. Im Einzelbetrieb startet die Alternative erst nach ausdrücklicher Auswahl; im Batch wird der betroffene Auftrag für den nächsten Start eingereiht. Die MP4Box-Grenzen an Keyframes gelten auch im Batch. Kontrolliere Bild, Ton, Synchronität und Übergänge vor der Freigabe.

[Voraussetzungen und Bezugsquellen](../installer/HINWEIS-DOTNET-UND-WERKZEUGE.txt) · [Batch-CAN-Anleitung](BATCH-CAN-BUILD77.md)

## Ergänzung für Build 77 (Entwicklung, 21.12.2026)

**Hinweis zu FFmpeg und otr-can Light:**

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Beide EXE-Pfade in **Einstellungen → FFmpeg-Werkzeuge** auf das neu gewählte, vollständige Werkzeugpaket einstellen und gemeinsam prüfen. Die bestehende Funktionsprüfung prüft einen H.264-Streamcopy-Referenzfall; ein positives Ergebnis deckt noch nicht jeden AAC-Grenzfall ab. Die Prüfung während jedes tatsächlichen Schnitts bleibt verbindlich. Bei erneutem Fehler die angebotenen sicheren Alternativen bewusst auswählen; MP4Box repariert keine vorhandenen Tonfehler.

Keine neue allgemeine Mindestversion und keine Änderung der bisherigen Versionsprüfung. [Technischer Vergleich und Vorschlag zur Erweiterung der Funktionsprüfung](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md).

Build 79 verwendet unverändert die Motorimplementierungen von Build 77. Automatisierter Regressionsstand 31.12.2026: GPAC 26.07-rev0-ga07cbfff-master und FFmpeg/ffprobe 2026-10-12-git-615b07170e; 106/106 mitgelieferte Motor-Dateien und vier libmpv-DLLs byteidentisch zu Build 77. Externe Werkzeuge bleiben individuell konfiguriert; keine neue Mindestversion. [Release-Prüfbericht](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md).
