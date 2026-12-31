# Changelog

## 2.0.0.79 – C4-Server-Nachkorrektur (Prüffassung, 31.12.2026)

- Eigene passende Server-Cutlists auch bei serverseitig normalisierten technischen Angaben anhand konkreter Eigentums- und Uploadnachweise erkennen. Vorlagenherkunft, Metadaten, Fremdschutz und Überschreibschutz bleiben erhalten; keine automatische Veröffentlichung.
- Gezielte Tests: 153/153 bestanden; Release-Build 0 Fehler und 0 Warnungen. Lokale C4-Schnittkorrektur „Liftoff“ persönlich bestanden, Server-Nachprüfung am 31.12.2026 mit 4/4 bestätigten Prüfpunkten bestanden. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD79-C4-SERVER.md).

## 2.0.0.79 – Gemeinsamer D1/C4-Feinschliff (Prüffassung, 31.12.2026)

- Auto-Batch-Filmübersicht: nur MP4/AVI, Datum neben dem Filmnamen, tatsächliches Dateiänderungsdatum im Format TT.MM.JJJJ, neueste Dateien zuerst. Sortierbare Spalten, inkrementelle Aktualisierung mit Auswahl-/Scroll-Erhalt. Statische rote Warnzeile statt animiertem Fortschritt; Details ausschließlich in Batch-CAN.
- Eigene passende lokale und nachweislich eigene Server-Cutlists bleiben auch nach Änderung der Schnittgrenzen bearbeitbar. Vorhandene Angaben bleiben im Dialog erhalten; reine Metadatenkorrekturen behalten die Filmfreigabe, korrigierte Schnittgrenzen benötigen einen neuen Schnitt und eine neue persönliche Freigabe. Geschützte lokale Speicherung und freiwilliger Versionsupload bleiben erhalten.
- Gezielt geprüft: 856/856 bestanden, 0 Fehler, 0 übersprungen; Release-Build 0 Fehler und 0 Warnungen. [Gemeinsame Prüfhinweise](docs/PRUEFHINWEISE-BUILD79-D1-C4-FEINSCHLIFF.md). Persönliche Nachprüfung offen.

## 2.0.0.79 - D1 (Prüffassung, 31.12.2026)

- Auto-Batch-CAN nutzt die bestehende Batch-Warteschlange: Beim Öffnen erscheint unmittelbar die Filmübersicht des unter Einstellungen → Standardordner festgelegten Quellordners. Neue Videodateien werden automatisch ergänzt; kein zusätzlicher Dateiauswahldialog, kein Ordnerwechsel- oder Aktualisieren-Button. Film markieren und „Cutlist auswählen …“ anklicken (oder Film doppelklicken); der bekannte Cutlist-Auswahldialog mit lokalen und Server-Cutlists sowie Autorenfavoriten öffnet sich nur bei Bedarf. Erst „In Batch-CAN“ erteilt den Auftrag; der Schnitt startet bei freiem Motor automatisch. Die Filmtabelle zeigt ausschließlich MP4/AVI mit Dateiänderungsdatum (neueste zuerst, individuell sortierbar). Während des Schnitts erscheint die statische rote Warnzeile; Detailfortschritt bleibt in Batch-CAN. Bereits eingereihte Filme sind gekennzeichnet und vor doppeltem Einreihen geschützt. „Auto-Batch-CAN verlassen“ schließt nur die Arbeitsoberfläche. Unter Einstellungen → Cutlists → Batch-CAN ist der Standardmotor dauerhaft wählbar. Nicht eingereihte Aufnahmen (R-Group, AVI, keine passende Cutlist, abgebrochene Auswahl oder nicht abgeschlossene Vorbereitung) bleiben mit Begründung ausschließlich in der Filmübersicht. AVI-Vorlagen für geeignete MP4-Quellen bleiben erlaubt. Tatsächlich erteilte Aufträge mit Fehlern oder notwendigen Entscheidungen bleiben in Batch-CAN. Keine automatische Freigabe, Bewertung, Veröffentlichung oder Motorumschaltung. Manuelles Schneiden bleibt möglich; bei individualisierten Originalen erscheint der bekannte Hinweis auf möglicherweise abweichende Schnittpunkte.
- Erste D1-Praxis: drei automatische Schnitte erfolgreich, Bewertungs-/Uploadhistorie erkannt, persönliche Freigabe weiterhin notwendig, R-Group ausgeschlossen. Verfeinerte Filmübersicht: automatische Quellordneranzeige, bekannter Cutlist-Dialog, echter Batch-Fortschritt und wartende Aufträge; Motor-Dropdown und keine künstlichen Batch-Aufträge. Gezielte Regression: 848/848 bestanden. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD79-D1-FILMUEBERSICHT.md). Persönliche Nachprüfung und vollständige Release-Regression offen.

## 2.0.0.79 – C4 (Prüffassung, 30.12.2026)

- „Cutlist bearbeiten“ im Hauptfenster und in Batch-CAN für eigene passende lokale Cutlists. Der vorhandene Dialog übernimmt die redaktionellen Angaben und C3-Schnellbausteine. Kein erneuter Schnitt, unveränderte Freigaben, Statusmeldung statt OK-Dialog.
- Die lokale Bearbeitung erhält alle nicht veränderten Angaben, unbekannte Metadaten und Schnittgrenzen. Herkunft, Aufnahmezuordnung und Schutz vor zwischenzeitlich geänderten Dateien werden geprüft.
- Geänderte veröffentlichbare Fassungen können ausdrücklich über den bestehenden Upload-Workflow erneut gesendet werden; keine automatische Veröffentlichung oder nicht verifizierte Server-Aktualisierung. Technische Regression 789/789 bestanden. C4 persönlich am 30.12.2026 im dokumentierten Umfang abgenommen (Hauptfenster und Batch-CAN). [Prüfhinweise](docs/PRUEFHINWEISE-BUILD79-C4.md).

## 2.0.0.79 – Cluster A (Prüffassung, 29.12.2026)

- Batch-CAN aktualisiert die bestehenden Statuszähler und Auftragskarten inkrementell; unveränderte Inhalte werden nicht neu aufgebaut. Auswahl und Protokollposition bleiben bei Aktualisierungen anderer Aufträge erhalten.
- Mehrfachauswahl in „Erledigt“: ausgewählte, hochladbare Cutlist-Fassungen gemeinsam bestätigen und nacheinander übertragen. Erfolg im Statusbereich, Fehler pro Auftrag und in der Zusammenfassung; keine zusätzlichen OK-Dialoge. Der Herkunfts- und Duplikatschutz bleibt erhalten.
- „Erledigte entfernen“ blendet abgeschlossene Auftragseinträge gemeinsam aus, ohne Dateien zu löschen oder Sitzungszähler zurückzusetzen. Offene Aufträge und laufende Vorgänge bleiben geschützt.
- „In den Hintergrund“ behält die aktuelle Batch-Sitzung und einen laufenden Schnitt bei; Wiederöffnung über das Hauptfenster. Das Verhalten beim Anwendungsende bleibt unverändert.
- Basis ist der veröffentlichte Build 77. Build 78 wird übersprungen; keine Änderungen an den Schnittmotoren. Persönliche Abnahme von Cluster A am 29.12.2026: 5/5 bestanden; gezielte automatisierte Regression: 232/232 bestanden. [Prüf- und Abnahmenachweis](docs/PRUEFHINWEISE-BUILD79-CLUSTER-A.md). Noch nicht veröffentlicht.

### A6 – Weniger Cutlist-Laderückfragen

- Unter Einstellungen → Cutlists → Cutlist laden lassen sich zwei Rückfragen unabhängig konfigurieren: abweichende Mediendateigröße (**Nachfragen / Direkt laden**) und Bildratenumrechnung 25 ↔ 50 fps (**Nachfragen / Automatisch umrechnen und laden**).
- Standard für bestehende und neue Profile: jeweils Nachfragen. Die gespeicherten Werte gelten für lokale und Server-Cutlists; bei beiden Abweichungen werden beide Statusinformationen angezeigt. Die Warnung zur Dateigröße bleibt bis zum nächsten erfolgreichen Import oder Medienwechsel sichtbar.
- Nachkorrektur: „Direkt laden“ berücksichtigt nun auch eindeutig zugeordnete alternative Aufnahmequalitäten/Container, sowohl bei direkt geöffneten lokalen Cutlists als auch bei lokalen und Server-Suchergebnissen. Der entsprechende Hinweis erscheint im Statusbereich. Bei beiden aktiven Automatiken entfallen alle rein informativen Rückfragen zu Größe, Qualität/Container und 25/50-fps-Umrechnung.
- Unveränderte technische Prüfung, Aufnahmezuordnung, Umrechnungsalgorithmus, Original-, Herkunfts- und Überschreibschutz; kein pauschaler Expertenmodus. A1–A5 bleiben persönlich abgenommen; A6-Einstellungen, Umrechnung 25 → 50 fps und Statusdarstellung persönlich akzeptiert. Nachkorrektur am 29.12.2026 persönlich mit 6/6 Prüfpunkten abgenommen, einschließlich aller vier Einstellungskombinationen, direktem lokalen Laden und CAN-Neustart. Gezielte automatisierte Regression 637/637 bestanden, keine Fehler/übersprungenen Tests. [Prüf- und Abnahmenachweis A6](docs/PRUEFHINWEISE-BUILD79-A6.md).

### A7 – Ruhiges Hauptfenster bei laufendem Batch-CAN

- Statischer roter, fetter Warnhinweis „BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!“. Auftrag, Schnittmotor, Fortschrittsbalken, technische Statusmeldungen und Protokoll ausschließlich im Batch-Fenster. Keine Aktualisierung der Hauptfensteranzeige bei Auftrags-/Fortschrittswechseln.
- Nach Abschluss oder Abbruch wird der Warnhinweis entfernt; bisherige Abschlussmeldung, Hintergrundverarbeitung, Beendigungsschutz und separate Cutlist-Statushinweise bleiben unverändert. Persönliche A7-Abnahme am 29.12.2026: 3/3 bestanden. Gezielte automatisierte Regression 638/638 bestanden. [Prüf- und Abnahmenachweis A7](docs/PRUEFHINWEISE-BUILD79-A7.md).

### Cluster B – Benutzer- und qualitätsübergreifende Cutlist-Suche (Server und lokal)

- Für strukturell gültige individualisierte OTR-Namen genau eine Serversuche mit dem vollständigen Ausstrahlungsnamen vor der terminalen User-ID. Variable User-ID-Längen, Länder- und Qualitätskennungen; klassische Suchlogik unverändert.
- Ergebnisse derselben Ausstrahlung nach vollständigem Titel-/Folgenblock, Datum, Startzeit, Sender, Dauer und OTR-Länderkennung filtern; ID-Deduplizierung erhalten. Neue Formatkennungen wie HQk anzeigen.
- Andere Aufnahmen ausdrücklich als Vorlagen kennzeichnen. Beim Herunterladen den konkret angebotenen Originalnamen strikt prüfen. A6-Einstellungen, geprüfte 25/50-fps-Umrechnung, fremde Herkunft, Bewertung, Upload und tatsächliche Aufnahmeidentität erhalten. Keine automatische Zeitachsenanpassung. Die benutzerübergreifende Serversuche wurde am 29.12.2026 mit „The Christmas Chalet“ persönlich erfolgreich erprobt.
- Ergänzung: Die lokale Suche verwendet dieselben Ausstrahlungs- und Qualitätskriterien in den bisherigen Suchordnern (eigener Cutlist-Ordner und Aufnahmeordner, nicht rekursiv). Lokale Vorlagen verwenden die gleichen A6-Hinweise und bleiben vor Überschreiben und unverändertem Upload geschützt. Vollständigen Originalnamen und unveränderte Dateiinhalte vor der Übernahme prüfen. Persönliche Suche am 29.12.2026 erfolgreich: beide User-IDs wechselseitig serverseitig und lokal („The Christmas Chalet“), HQ/HQk („Eine Weihnachtsgala für Olivia“), korrekte Kennzeichnung sowie klassischer OTR-Fall und Witty-Cutlist („Konklave“). Zum Tagesabschluss 694/694 gezielte Tests bestanden; persönlicher Import einer Vorlage mit anderer User-ID und Entfernung des alten Qualitätsfilters waren zunächst offen. [Prüfhinweise Cluster B](docs/PRUEFHINWEISE-BUILD79-CLUSTER-B.md).

- Abschluss am 30.12.2026: Bei „The Christmas Chalet“ wurde die HQ-Cutlist von Ralf erfolgreich als Schnittvorlage für die eigene HQk-Aufnahme mit anderer User-ID übernommen. MP4Box, otr-can und otr-can Light persönlich freigegeben (Bild, Ton, Übergänge und keine Werbeblitzer). Server- und lokale Suche berücksichtigen stets alle zulässigen Qualitäten. Die alte Einstellung `IncludeOtherQualities` und ihre Checkbox entfallen; frühere gespeicherte Werte sind wirkungslos. A6, Aufnahmeidentität, Vorlagen-/Qualitätskennzeichnung, Bildratenumrechnung und Schnittmotoren bleiben unverändert. [Abschlussnachweis](docs/ABNAHMESTAND-BUILD79-CLUSTER-B-ABSCHLUSS-20261230.md).

### C1/C3 – Versionierte Pakete, Autorenfavoriten und dynamische Schnellbausteine (30.12.2026)

- Setup und Portable-ZIP erhalten künftig die tatsächliche Produktversion inklusive Buildnummer im Dateinamen (z. B. CutAssistantNext-2.0.0-build79-Setup.exe bzw. CutAssistantNext-2.0.0-build79-Portable.zip). Paketierung, lokale Veröffentlichungsprüfung, Herkunftsmanifest und Prüfsummen verwenden die neue Namenskonvention. Bisherige Releases unverändert.
- Einstellungen → Cutlists → Autorenfavoriten: beliebig viele Autoren, Hinzufügen/Entfernen, dauerhafte Speicherung; leere und doppelte Namen werden ignoriert. Vergleich ohne Beachtung der Groß-/Kleinschreibung. In lokalen und Server-Ergebnissen sind Favoritenzeilen hellgrün und Autorennamen dunkelgrün/fett; aktive Auswahl hat Vorrang. Keine Sortier-, Filter- oder Auswahländerung.
- Schnellbausteine beliebig erweitern oder entfernen. Die bisherigen Texte inklusive des optionalen sechsten Bausteins werden in der bisherigen Reihenfolge übernommen; leere Einträge werden nicht angeboten. Automatische Zeilenumbrüche unter dem Kommentarfeld und vertikaler Dialogscroll erhalten die Bedienbarkeit.
- C3-Nachkorrektur: Ziehgriff ⠿ und blaue Einfügemarkierung in beiden Einstellungslisten. Verschieben innerhalb der eigenen Liste, auch über längere Listen mit vertikalem Scrollen; geänderte Reihenfolge wird beim Speichern übernommen. Beispiele Yoda, LukeSkywalker und ObiWan sind nun echte editierbare Texte in einem uninitialisierten leeren Profil; bestehende Favoriten bleiben erhalten und eine nach der Migration bewusst leer gespeicherte Liste bleibt leer. Abbrechen verwirft Änderungen.
- [Prüfhinweise C1/C3](docs/PRUEFHINWEISE-BUILD79-C1-C3.md), [C3-Nachkorrektur](docs/PRUEFHINWEISE-BUILD79-C3-REIHENFOLGE.md). C3 persönlich mit 6/6 Prüfpunkten am 30.12.2026 abgenommen; gezielte technische Regression 708/708 bestanden. [C3-Abschlussnachweis](docs/ABNAHMESTAND-BUILD79-C3-ABSCHLUSS-20261230.md). C3 abgeschlossen; C1 finale Paketprüfung und Veröffentlichung bleiben offen. Schnittmotoren unverändert.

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
