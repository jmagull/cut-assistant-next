# Changelog

## 2.0.0.79 – endgültige Release-Freigabe (01.01.2027)

- **A1–A5:** ruhigere, inkrementell aktualisierte Batch-CAN-Karten und Statusbereiche mit Auswahl-/Scroll-/Fokuserhalt; Cutlist-Sammelupload nach einer Bestätigung; Erfolg im Statusbereich statt OK-Dialog; alle erledigten Auftragseinträge gemeinsam entfernen, ohne Dateien zu löschen; Batch in den Hintergrund bringen und dieselbe Sitzung wieder öffnen.
- **A6/A7:** zwei unabhängige persistente Cutlist-Ladeoptionen: Nachfragen/Direkt laden bei zulässigen Größen-/Qualitätsabweichungen, Nachfragen/Automatisch umrechnen bei 25 ↔ 50 fps. Beide Standardwerte sind Nachfragen. Hinweise bleiben sichtbar, technische Schutzmechanismen unverändert. Im Hauptfenster nur statischer roter Batch-Warnhinweis, Detailfortschritt ausschließlich in Batch-CAN.
- **B:** Server- und lokale Suche über alle zulässigen Aufnahmequalitäten und individualisierten User-IDs derselben Ausstrahlung. Der Suchtext endet unmittelbar vor der eindeutig erkannten terminalen User-ID; klassische Suche bleibt erhalten. Alte Qualitätsfilter werden nicht mehr angewandt. Exakte Treffer bleiben von alternativen Schnittvorlagen getrennt; kein automatischer Offset.
- **C1/C2:** automatisch versionierte Setup-/Portable-Dateinamen; die Programmdatei behält ihren Namen. Öffentliche [TODO.md](TODO.md) dokumentiert die erledigten und zurückgestellten Wünsche.
- **C3:** beliebig viele direkt editierbare Autorenfavoriten und Schnellbausteine mit Plus/Minus, Ziehgriffen und dauerhaft gespeicherter Reihenfolge. Favoritenzeilen hellgrün, Autorenname dunkelgrün/fett, aktive Auswahl weiterhin eindeutig. Schnellbausteine brechen im Erzeugungs-/Bearbeitungsdialog um und bleiben erreichbar.
- **C4:** eigene passende lokale und nachweislich eigene Server-Cutlists im Hauptfenster bearbeiten, auch nach Grenzänderungen; eigene redaktionelle Angaben in Batch-CAN bearbeiten. Bekannte Angaben, Herkunft und technische Metadaten erhalten. Rein redaktionelle Änderungen erhalten die Filmfreigabe; neue Schnittgrenzen erfordern neuen Schnitt und persönliche Kontrolle. Fremdschutz und freiwilliger Versionsupload bleiben erhalten; kein ungeprüftes Server-Update. Serverseitig normalisierte eigene Fassungen über konkrete Eigentums-/Uploadnachweise erkennen.
- **D1:** Auto-Batch-CAN nutzt die bestehende Warteschlange. Automatisch aktualisierte Filmübersicht im konfigurierten Quellordner (MP4/AVI, tatsächliches Änderungsdatum, neueste zuerst, individuell sortierbar). Nach eigener Cutlist-Auswahl und „In Batch-CAN“ beginnt der Schnitt automatisch im Hintergrund. Standardmotor in Cutlist-Einstellungen (otr-can Light voreingestellt). Keine künstlichen Aufträge für nicht eingereihte Filme. AVI und individualisierte R-Group-Originale sind vorerst von Auto-Batch ausgeschlossen; manuelles Schneiden bleibt möglich. Keine automatische Freigabe, Bewertung, Veröffentlichung oder Motorumschaltung.
- **Qualitätssicherung:** persönliche Funktionsabnahme im dokumentierten Umfang abgeschlossen, abschließende Prüfung 6/6 und Server-C4-Nachprüfung 4/4. Vollständige Regression 2.907/2.907, 0 Fehler/übersprungen; Release-Build 0 Fehler/0 Warnungen. Persönlicher NuGet-Abgleich 11/11 einschließlich transitiver Abhängigkeiten ohne Sicherheitsmeldungen/Fehler. Setup-Upgrade auf dem Arbeitsrechner, Setup/Realfilm/Deinstallation und Portable/Auto-Batch-Realfilm in der Windows-11-VM persönlich bestanden; 18/18 Paketprüfsummen, 707/707 ZIP- und Portable-Manifestdateien, Version 2.0.0.79, Exitcode 0. Endgültige Veröffentlichung am 01.01.2027 ausdrücklich freigegeben. [Finaler Abnahmenachweis](docs/ABNAHMESTAND-BUILD79-RELEASE-20270101.md).

[Release Notes](docs/RELEASE-NOTES-2.0.0-build79.md) · [Entwicklungs- und Prüfnachweise](docs/PRUEFHINWEISE-BUILD79.md) · [Konsolidierungsbericht](docs/CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md). Die datierten Entwicklungsberichte erhalten die Zwischenstände und gezielten Testläufe.

## 2.0.0.77 – endgültige Release-Freigabe (27.12.2026)

Persönliche Funktionsabnahme abgeschlossen. Vollständiger Release-Regressionslauf: 2.708/2.708 bestanden, 0 Fehler, 0 übersprungen; 7 NU1900-Warnungen beim Abruf der NuGet-Sicherheitsdaten. Der persönliche NuGet-Gegenlauf am 27.12.2026 bestätigte 11/11 Projekte einschließlich transitiver Abhängigkeiten ohne anfällige Pakete, Warnungen oder Abruffehler (Exitcode 0). Persönliche Setup- und Portable-Abnahme erfolgreich; Installation, Start, Einstellungen und Deinstallation geprüft, 8/8 Paketprüfsummen und 637/637 installierte Manifestdateien in der Windows-11-VM bestätigt. Endgültige Release-Freigabe am 27.12.2026. [Release Notes](docs/RELEASE-NOTES-2.0.0.md) · [Konsolidierungsbericht](docs/CAN-BUILD77-KONSOLIDIERUNG-20261227.md).

### Zwei Usability-Korrekturen (27.12.2026)

Der Dateiname im Statuskasten der Medienanalyse ist vollständig oder teilweise markierbar und mit Strg+C kopierbar, aber nicht editierbar. Der Tastenkürzel-Dialog merkt sich die Breiten seiner vier Spalten unabhängig von den Tastenbelegungen – auch bei Abbrechen. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-USABILITY.md).

Nachkorrektur: Die Kopierfunktion ist persönlich abgenommen. Die Spaltenbreiten werden nun als tatsächlich dargestellte feste WPF-Breiten statt als relative Breitenregeln gesichert; Wiederherstellung nach vollständigem CAN-Neustart persönlich erfolgreich nachabgenommen. [Prüfhinweise zur Nachkorrektur](docs/PRUEFHINWEISE-BUILD77-SPALTENBREITEN.md).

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

### Cluster B4/B5/B6 – Kontrollplayer und ausdrückliche persönliche Freigabe (21.–22.12.2026)

**Schließen** bzw. Esc/X beendet die Prüfung neutral; **Schließen und freigeben** gibt nur die konkret zugeordnete erfolgreich erzeugte unveränderte Ausgabe frei. Im Einzelschnitt schließt der zugehörige Abschlussdialog mit, Batch-CAN bleibt geöffnet. Erneute Prüfung möglich, keine zweite Ja-/Nein-Abfrage bei ausdrücklicher Freigabe oder Übernahme der geprüften Korrektur; bisheriger Film bleibt erhalten. Fehlerhafte/fehlende/veränderte Ausgaben und Playerfehler verhindern Freigabe. Batch-Fehlerhinweise deutsch, fett, dunkelrot und mit Dateipfad. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-B4-B5-B6.md).

### Cluster B3/B9 – Speicherstandard vor Einreihen (20.12.2026)

In den Cutlist-Einstellungen persistenter Standard **Nachfragen** (Voreinstellung), **Lokal speichern** oder **Direkt einreihen** für bereits veröffentlichte unveränderte Cutlists ohne lokale Kopie. Passende lokale Cutlist hat Vorrang, bestehende Verlustwarnung, Speicherpflicht bei eigenen neuen Schnittständen und Fremd-/Überschreibschutz bleiben erhalten. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-B3-B9.md).

### Cluster B1/B2 – Erfolgreiches Cutlist-Laden und -Speichern (20.12.2026)

Nicht blockierende einheitliche Statusmeldung anstelle redundanter OK-Abfrage bei erfolgreichem lokalem oder serverseitigem Laden (einschließlich Bildratenumrechnung) und erfolgreichem Speichern. Fehler bzw. wichtige Hinweise haben Vorrang. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-B1-B2.md).

### Cluster A – sichere Spur-Abwahl und Tonfehlerentscheidung (19.–20.12.2026)

Verfügbare MP4Box-Alternative bei geeignetem Light-Tonfehler, geprüfte Spur-Abwahl nach ausdrücklicher Zustimmung mit strenger Paket-/Zeitstempelverifikation und Unterstützung des 20-ms-Rasters bei nachgewiesen konstanten 50 fps. Einheitlicher Dialog für Einzel- und Batch-Schnitt mit tatsächlichem Verfahrensnamen, konkreten fehlerhaften/verbleibenden Spuren, zwei gleichwertigen Optionen und sichtbarem Hinweis auf Grenzen von MP4Box. Nur betroffener Auftrag wird nach Zustimmung für nächsten Batch-Start eingereiht. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-CLUSTER-A.md).

Die bisherigen veröffentlichten Versionshinweise bleiben in [Release Notes 2.0 – Build 76 und frühere Stände](docs/RELEASE-NOTES-2.0.md) erhalten.
