# Cut Assistant Next 1.0.3 Build 63

## Batch-CAN

Unter **Werkzeuge → Batch-CAN** laufen vorbereitete Filmaufträge nacheinander mit MP4Box oder otr-can. Vor **In Batch** braucht jeder Auftrag eine passende lokal gespeicherte Cutlist. Der Schnittdialog kann eine vorhandene unveränderte Cutlist übernehmen oder den Speicherdialog öffnen.

- **Schneiden** zeigt wartende und laufende Aufträge. Die rote Anzeige nennt Auftrag, Motor, Arbeitsschritt und gemessenen Fortschritt.
- **Prüfen** enthält fertige Filme. **Schnittprüfung öffnen** startet den Kontrollplayer. Erst die eigene Bestätigung gibt den Film frei.
- **Entscheidung erforderlich** hält einzelne Aufträge bei belegtem Ziel oder bestätigungspflichtiger Medienvorbereitung zurück. Mit **Anderes Ziel …** lassen sich Namenskonflikte beheben. Die übrigen ausführbaren Aufträge laufen weiter.
- **Fehlgeschlagen** zeigt Fehler und kontrollierte Abbrüche mit ihrem Protokoll. Aufeinanderfolgende gleiche Fortschrittsmeldungen erscheinen kompakt. Diagnosen bleiben vollständig sichtbar.

Beim Schließen des Batch-Fensters läuft ein aktiver Batch weiter. Das Fenster merkt sich seine Geometrie. Vor dem vollständigen Beenden von CAN warnt das Programm bei offenen Aufträgen. Die Warteschlange ist sitzungsgebunden. Gespeicherte Cutlists und fertige Ausgaben stehen auch nach einem Neustart zur Verfügung.

## Tastenkürzel

Die vier Tooltips für Videoanfang, Videoende, Schnittanfang und Schnittende zeigen die tatsächlich zugewiesenen Tastenkürzel. Individuelle Belegungen und die Bezeichnungen im Rot-/Grün-Modus werden berücksichtigt.

## Bekannte Grenzen

E-AC-3 und bestimmte Audio-/Video-Sonderfälle können eine Entscheidung im Einzelschnitt benötigen. Experimentelle Reparaturen erfordern eine ausdrückliche Bestätigung und laufen außerhalb des unbeaufsichtigten Batch-Betriebs. MP4Box kann an Keyframes von den gewünschten Schnittgrenzen abweichen. Bild, Ton und Übergänge vor der Freigabe kontrollieren.

Unter Windows 11 x64 werden die .NET 10 Desktop Runtime x64 und für otr-can das Visual C++ v14 Redistributable x64 benötigt. libmpv und otr-can sind enthalten. FFmpeg, ffprobe, GPAC/MP4Box und FFMS2 werden separat eingerichtet.

[Nutzeranleitung](NUTZERANLEITUNG.md) · [Batch-CAN](BUILD63-BATCH-CAN-WPF.md) · [Werkzeuge](BUILD63-WERKZEUGE.md) · [Tastenkürzel](BUILD63-TASTENKUERZEL.md)
