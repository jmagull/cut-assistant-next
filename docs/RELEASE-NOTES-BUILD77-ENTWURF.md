# Cut Assistant Next 2.0.0.77 – Release-Notes-Entwurf

**Noch nicht veröffentlicht.** Dieser Textbaustein ist für die nächste ausdrücklich freigegebene Veröffentlichung vorgesehen; die vollständigen Release Notes und Freigabenachweise werden erst nach Abschluss von Cluster B ergänzt.

## Wichtiger Anwenderhinweis

**Hinweis zu FFmpeg und otr-can Light:**

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Unter **Einstellungen → FFmpeg-Werkzeuge** beide EXE-Dateien aus demselben vollständigen Werkzeugpaket auswählen und die vorhandene Funktionsprüfung ausführen. Die erneute Schnittprüfung durch den Anwender bleibt erforderlich. Ein einzelner erfolgreich geprüfter Git-Build ist keine allgemeine Mindestversionsanforderung.

[Technischer Hintergrund und Prüfnachweis](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md)
