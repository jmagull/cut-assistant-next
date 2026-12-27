# Changelog

## 2.0.0.77 – in Entwicklung (unveröffentlicht)

### Zwei Usability-Korrekturen (27.12.2026)

Der Dateiname im Statuskasten der Medienanalyse ist vollständig oder teilweise markierbar und mit Strg+C kopierbar, aber nicht editierbar. Der Tastenkürzel-Dialog merkt sich die Breiten seiner vier Spalten unabhängig von den Tastenbelegungen – auch bei Abbrechen. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-USABILITY.md).

Nachkorrektur: Die Kopierfunktion ist persönlich abgenommen. Die Spaltenbreiten werden nun als tatsächlich dargestellte feste WPF-Breiten statt als relative Breitenregeln gesichert. [Prüfhinweise zur Nachkorrektur](docs/PRUEFHINWEISE-BUILD77-SPALTENBREITEN.md).

### Erneuter Upload korrigierter eigener Cutlists (27.12.2026)

Aufnahme, Serverkonto, Schnittbereiche und fachliche Cutlist-Angaben definieren eine Upload-Fassung. Eindeutige unveränderte Fassungen werden nicht erneut angeboten. Eine bewusst gespeicherte Metadatenkorrektur kann auch am passenden persönlich freigegebenen Auftrag in „Erledigt“ hochgeladen werden; neue Schnittgrenzen erfordern eine neue Schnittfreigabe. Die vorhandene Bestätigung, Schutz fremder Vorlagen, frühere Servereinträge und Sitzungszählung je bestätigter Fassung bleiben erhalten. Ältere reine Bereichsnachweise werden konservativ behandelt; explizit gespeicherte Revisionen einer nachweislich eigenen Vorgängerfassung erhalten ein gezieltes Angebot mit Hinweis. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-UPLOAD-KORREKTUR.md).

### Batch-CAN-Tableau (27.12.2026)

Fünf Spalten: Schneiden, Prüfen, Entscheidung erforderlich, Fehlgeschlagen, Erledigt. Persönlich freigegebene Filme wechseln unmittelbar nach „Erledigt“ und bleiben während der Sitzung erreichbar, auch wenn keine freiwilligen Serveraktionen verfügbar sind. Protokoll, erneute Schnittprüfung, freiwillige Bewertung/Upload und bewusstes Entfernen bleiben möglich. Neun fett dargestellte, farbige Statuszähler; erfolgreiche Bewertungen/Uploads werden je eindeutiger Cutlist einmal pro Sitzung gezählt. Historisch bestätigte Aktionen werden gekennzeichnet, ohne den Sitzungszähler zu erhöhen. B7/B8 und Tableau persönlich abgenommen. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-TABLEAU.md).

### Cluster B8 – Ausdrückliche Sammelfreigabe in Batch-CAN (26.12.2026)

In „Prüfen“ können persönlich kontrollierte Filme per Strg/Umschalt mehrfach ausgewählt werden. Die Schaltfläche **Ausgewählte Filme als persönlich geprüft freigeben (n)** zeigt die Anzahl der grundsätzlich freigabefähigen ausgewählten Aufträge. Ein Klick prüft jede festgehaltene Ausgabeidentität und gibt nur gültige Ausgaben frei; bei Teilfehlern bleiben die betreffenden Aufträge ungeprüft und werden mit Dateipfad gemeldet. Keine automatische Auswahl neu fertiggestellter Filme, kein automatisches Freigeben, kein zusätzlicher Bestätigungsdialog. B7-Abschlusslogik, Einzelfreigabe im Kontrollplayer und freiwillige Serveraktionen bleiben erhalten. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-B8.md).

### Cluster B7 – Freiwillige Cutlist-Bewertung (22.12.2026)

**Abschlusskorrektur (26.12.2026; historischer Stand vor Tableau):** Vollständig erledigte, persönlich freigegebene Batch-Aufträge verschwanden automatisch aus „Prüfen“. Freigegebene Aufträge mit freiwilligen Folgeaktionen blieben bis zu deren Abschluss oder bis zum ausdrücklichen Klick auf **Entfernen** erreichbar. Keine Löschung von Dateien, keine zusätzliche Bestätigung, kein Pflicht-Upload und keine Pflichtbewertung. Laufende Übertragungen und ungeprüfte Ergebnisse bleiben geschützt. Seit Tableau werden alle freigegebenen Filme in „Erledigt“ angezeigt.

Bewertbare fremde Server-Cutlists können freiwillig direkt über **Cutlist bewerten …** bewertet werden. Keine automatische Bewertungsabfrage beim Wechsel oder Beenden. Nach bestätigtem Versand schließt der vorhandene Editor automatisch; eine kurze Statusmeldung bestätigt den Erfolg. Abbruch sendet nichts. Bewertungen und Uploads sind optionale Aktionen, keine Pflichtschritte oder Beendigungshindernisse. Der Klick „Ohne Upload fortfahren“ entfällt. Persönliche Freigabe, Herkunfts-/Duplikatschutz und laufende Serveraktionen bleiben geschützt. B7 einschließlich Abschlusskorrektur persönlich abgenommen. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-B7.md).

### Bildzeitfehler – P1 (22.12.2026)

Bei eindeutig klassifizierten, doppelten oder rückwärts laufenden FFMS2-Bildzeiten bricht otr-can/otr-can Light vor dem Motorstart weiterhin sicher ab. Wenn eine zeitbasierte Schnittgrundlage nachgewiesen und MP4Box verfügbar ist, bietet CAN ausdrücklich einen keyframebasierten Schnitt mit denselben Behaltebereichen an (Einzelschnitt und Batch-CAN). MP4Box repariert die Bildzeitfehler nicht; Schnittgrenzen können abweichen. Persönliche Prüfung ist erforderlich. Keine automatische Motorwahl, Zeitstempelkorrektur oder Neukodierung. [Prüfhinweise und technischer Nachweis](docs/PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md).

### Werkzeugkompatibilität – Praxistest vom 21.12.2026

**Hinweis zu FFmpeg und otr-can Light:**

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Keine funktionale Änderung der Schnittlogik. Der bisherige Prüffall „Das Reich der Sonne“ wurde mit einem neueren, zusammengehörigen FFmpeg/ffprobe-Paar erfolgreich geschnitten. Der technische Kreuzvergleich zeigt Unterschiede in der ffprobe-Ausgabe für die letzte AAC-Paketdauer trotz gleicher effektiver Wiedergabedauer. Keine allgemeine Mindestversion aus diesem Einzelfall ableiten. Die konkret verantwortliche FFmpeg-Quellcodeänderung ist offen.

[Prüfbericht](docs/PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md) · [Release-Notes-Entwurf](docs/RELEASE-NOTES-BUILD77-ENTWURF.md)

Weitere Änderungen und die vollständige Abnahme von Build 77 werden vor der Veröffentlichung ergänzt. Die bisherigen veröffentlichten Versionshinweise bleiben in [Release Notes 2.0](docs/RELEASE-NOTES-2.0.md) erhalten.
