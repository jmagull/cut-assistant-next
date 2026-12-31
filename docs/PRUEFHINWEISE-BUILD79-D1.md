# CAN 2.0 – Build 79 – D1: Auto-Batch-CAN

Stand 31.12.2026. Basis: 986e918ad8358bda19caf6c85947d3fdb4c7217b (C4 persönlich im dokumentierten Umfang abgenommen), Branch can/build79-cluster-a-batch. Keine Änderungen an den drei Schnittmotoren, Build 77, main oder Tags. Keine Installation oder Veröffentlichung.

## Ablauf und Grenzen

- Grauer Button „Auto-Batch-CAN“ rechts neben „Videodatei laden“. Standardmotor unter Einstellungen → Batch-CAN, dauerhaft und separat gespeichert (otr-can Light; alternativ MP4Box oder otr-can).
- Eine oder mehrere Videodateien wählen. Eindeutige Aufnahmezuordnung, reguläre lokale/serverseitige Suche, Favoriten, ausdrückliche Auswahl, Bildratenumrechnung, Zeitgrenzen, Endbereichsprüfung, Namensmaske und Ziel-/TEMP-Einstellungen werden aus vorhandenen Diensten übernommen. Keine Veränderung der geladenen Aufnahme oder ungesicherter Schnittarbeit im Editor.
- Auto-Aufträge starten sofort, werden auch bei laufendem Schnitt angehängt und nach leerer Warteschlange neu gestartet. Bereits wartende manuelle Aufträge starten nicht allein durch Auto-Batch. Kein paralleler Schnittmotor und keine zweite Batch-Verwaltung.
- Batch-Fenster bleibt verborgen, bis es ausdrücklich geöffnet wird. Der bekannte rote Warnbalken bleibt während eines laufenden Schnitts statisch; Detailfortschritt und Protokolle im Batch-Fenster. Abschlussmeldung blau.
- Fehlt eine passende Cutlist oder wird die Auswahl abgebrochen, steht der Film mit Status „Übersprungen“ und Begründung in der Spalte „Fehlgeschlagen“; übersprungene Filme sind keine Fehler und werden in der Abschlussmeldung separat gezählt. Technische Probleme stehen in „Fehlgeschlagen“, offene Entscheidungen in „Entscheidung erforderlich“. Vorbereitungsnotizen ohne gültigen Schnittplan sind nicht ausführbar und können nicht automatisch neu eingereiht werden.
- A6 „Nachfragen“ und B3 „Nachfragen“ werden nicht still übergangen. Ist eine Entscheidung erforderlich, wird der Film zurückgestellt. Den Film bei Bedarf im normalen CAN-Ablauf bewusst neu vorbereiten. Bei „Lokal speichern“ wird nur eine unveränderte, exakt passende Server-Cutlist an einem freien Ziel als byteidentische Kopie gespeichert. Keine eigenmächtige Speicherung einer angepassten/fremden Vorlage oder Überschreiben. „Direkt einreihen“ erlaubt den zulässigen veröffentlichten Schnittstand ohne lokale Kopie. Bestehende eigene Uploadnachweise und Bewertungskontexte werden nur für spätere ausdrückliche Aktionen verwendet.
- Keine automatische persönliche Freigabe, Bewertung, Upload, Motorwahländerung, Offset-Korrektur oder vollständige Neukodierung. Ein expliziter Abbruch beendet auch die laufende Auto-Auftragsvorbereitung; noch wartende Aufträge starten danach nicht erneut ohne bewusstes Zutun. Technisch fertiggestellte Aufträge bleiben zur Prüfung.
- Ergänzung vom 31.12.: Erkannte individualisierte OTR-User-ID unabhängig von ihrer Länge, der Länderkennung und Qualität (einschließlich HQk) sowie AVI-Videodateien (Endung oder tatsächlicher AVI-Container) werden vor dem Auto-Schnitt ausgeschlossen. Die Suche nach AVI-Cutlists für zulässige MP4-Quellen bleibt erlaubt. Manuell werden individualisierte Aufnahmen weiterhin unterstützt; im hellblauen Medien-Statuskasten erscheint während der geladenen Aufnahme: „Individualisierte R-Group-Aufnahme: Schnittpunkte können gegenüber fremden Cutlists abweichen. Bitte sämtliche Schnittübergänge sorgfältig kontrollieren.“ Kein weiterer Dialog. C5 bleibt zurückgestellt.

## Technische Nachweise

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen.
- Erster D1-Testlauf: 13/15 bestanden. Zwei WPF-Tests hatten den Start außerhalb des benötigten Dispatcher-Synchronisationskontexts aufgerufen. Testaufrufe korrigiert; keine Umgehung von Programmprüfungen. Nach zusätzlicher Mehrfachauswahl-/Abbruchabdeckung 17/17 bestanden.
- Vor der Ergänzung: gezielte Regression 806/806 bestanden (720 App, 80 Cutlists, 6 Core).
- Nach der Ergänzung: gezielter D1-/Quellenhinweis-Lauf 43/43 bestanden. Einschließlich Motorwahl und Persistenz, unabhängigem Ladeverhalten, lokalen Kopien, Server-Speicherstandard, Fremdschutz, unveränderten Daten, eindeutiger Quellenauswahl, AVI-Vorlagen, Mehrfachauswahl, automatisches Anfügen/Neustarten, Fehler-/Entscheidungsbehandlung, Abbruch, keine automatische Freigabe und verborgenes Batch-Fenster.
- Abschließende gezielte Regression: 832/832 bestanden (746 App, 80 Cutlists, 6 Core), 0 Fehler, 0 übersprungen. Die gezielten Tests sind darin enthalten, nicht zusätzlich gezählt. Keine vollständige Release-Regression, kein neuer Sicherheitsdatenabgleich, keine Realserver-Uploads.
- Die native Dateiauswahl, tatsächliche parallele Vorbereitung mehrerer Realfilme, Fensterverhalten im Arbeitsrechner und tatsächliche Schnittübergänge sind Gegenstand der persönlichen Abnahme. Automatisierte Warteschlangentests verwenden simulierte Schnittmotoren und temporäre Testdateien; sie sind keine persönliche Realfilmabnahme.

## Kompakte persönliche Prüfung

1. Einstellungen → Batch-CAN: otr-can Light als Default, zwischen den drei Motoren wechseln, nach CAN-Neustart gespeicherten Motor prüfen. Für einen reibungslosen Server-only-Autolauf bewusst „Direkt einreihen“ in den Cutlist-Einstellungen wählen; alternativ passende lokale Cutlists verwenden.
2. Zwei klassische MP4-Aufnahmen über Auto-Batch-CAN gleichzeitig auswählen. Jeweils die gewünschte Cutlist auswählen, Favoriten prüfen. Erster Schnitt startet sofort, während der nächste vorbereitet wird. Kein zusätzlicher Start-Klick, kein unerwartetes Batch-Fenster; Hauptfenster bleibt ruhig.
3. Während der Verarbeitung weitere klassische MP4-Aufnahme hinzufügen. Batch-CAN bewusst öffnen und in den Hintergrund bringen. Alle Aufträge, Fortschrittsdetails und Protokolle bleiben erhalten. Nach leerer Warteschlange weiteren Auto-Auftrag auswählen: startet erneut automatisch.
4. Eine individualisierte HQk-Aufnahme, eine ältere AVI-Datei und einen geeigneten MP4-Film gemeinsam auswählen: HQk und AVI werden mit Grund übersprungen, MP4 wird verarbeitet. Bei manueller Auswahl des HQk-Originals dezenten Hinweis prüfen; manuelles Schneiden und manuelles Einreihen bleiben möglich. AVI-Cutlist als Vorlage für eine zulässige MP4-Aufnahme weiterhin auswählbar.
5. Auswahl einer Cutlist bewusst abbrechen oder Film ohne Treffer wählen: nachvollziehbarer Status „Übersprungen“, weitere Filme laufen. Bei einer erforderlichen A6-/B3-Entscheidung oder belegtem Ziel wird der betroffene Auftrag zurückgestellt; keine automatische Bestätigung und kein Überschreiben.
6. Ergebnisse persönlich im Kontrollplayer prüfen. Keine automatische Freigabe, Bewertung oder Upload. Manuelle Freigabe, Bewertung, Upload, redaktionelle Bearbeitung und normaler Einzelschnitt weiterhin wie bisher.

Persönliche D1-Abnahme: offen. A–C4 bereits im jeweils dokumentierten Umfang abgenommen. Finale Setup-/Release-Paketierung, vollständige Regression und Veröffentlichung bleiben getrennt.

Portable: artifacts/prueffassung-2.0.0-build79-d1/Portable/CutAssistantNext.App.exe.
## Paketvorbereitung

Vorgänger-Manifest 693/693 SHA-256 bestätigt. 106 unveränderte Werkzeugdateien, drei CAN-Kernbibliotheken und vier libmpv-Bibliotheken byteidentisch zur C4-Prüffassung. Portable-App-DLL identisch zum geprüften Release-Build. EXE-Dateiversion 2.0.0.79; Produktversion 2.0.0+build.79.
