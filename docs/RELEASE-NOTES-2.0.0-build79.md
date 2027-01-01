# Cut Assistant Next 2.0 – Build 79

**Weniger Klicks, mehr Bedienkomfort – Auto & Silent.**

Produktversion **2.0.0.79** · Release-Tag `v2.0.0-build79`. Stand 01.01.2027: Funktions- und Paketabnahme abgeschlossen, endgültige Veröffentlichungsfreigabe erteilt. Basis: veröffentlichter Build 77, nicht Build 78.

## Was ist neu gegenüber Build 77?

### Batch-CAN bleibt ruhig
Auftragskarten und Zähler werden nur bei Änderungen aktualisiert. Auswahl, Scrollen und Fokus bleiben erhalten. Mehrere ausgewählte Cutlists lassen sich gemeinsam bestätigen und hochladen; Erfolg erscheint dezent statt in einem OK-Dialog. Alle erledigten Einträge lassen sich gemeinsam ausblenden, ohne Dateien zu löschen. Mit **In den Hintergrund** arbeitet dieselbe Batch-Sitzung weiter. Im Hauptfenster bleibt während des Schnitts nur die statische rote Warnzeile; Detailstatus und Protokoll ausschließlich im Batch-Fenster.

### Cutlists schneller finden und laden
Die lokale und die Server-Suche finden alle zulässigen Aufnahmequalitäten und User-IDs derselben OTR-Ausstrahlung. Exakte Treffer und alternative Schnittvorlagen bleiben unterscheidbar. Die User-ID wird nur für die Suche ausgeblendet, niemals aus Aufnahmedaten entfernt. Zwei unabhängige Ladeoptionen erlauben das direkte Laden zulässiger Größen-/Qualitätsabweichungen und automatische Bildratenumrechnung 25 ↔ 50 fps; beide stehen standardmäßig auf Nachfragen. Die vorhandenen Prüfungen und Hinweise bleiben bestehen. Unterschiedliche individualisierte Aufnahmen können abweichende Schnittpunkte haben: bitte persönlich kontrollieren.

### Deine Autoren, Deine Kommentare, Deine Cutlists
Autorenfavoriten werden mit hellgrüner Zeile und dunkelgrünem fettem Namen in lokalen wie serverseitigen Treffern dargestellt. Favoriten und Schnellbausteine können beliebig erweitert, direkt bearbeitet und per Ziehgriff sortiert werden. Schnellbausteine passen sich im Cutlist-Dialog der Fensterbreite an.
Eigene passende Cutlists können im Hauptfenster bearbeitet werden, auch nach Änderungen der Schnittgrenzen. Das gilt auch für nachweislich eigene Server-Cutlists, deren technische Angaben vom Server normalisiert wurden. In Batch-CAN sind redaktionelle Änderungen ohne erneuten Schnitt möglich; persönliche Freigaben bleiben bei rein redaktionellen Änderungen bestehen. Neue Schnittgrenzen erfordern erneuten Schnitt und persönliche Kontrolle. Uploads bleiben freiwillig; eine bestehende Serverfassung wird nicht automatisch ersetzt.

### Auto-Batch-CAN
Klicke neben „Videodatei laden“ auf Auto-Batch-CAN, wähle einen Film aus der automatisch aktualisierten Übersicht des eingestellten Quellordners und ordne ausdrücklich eine Cutlist zu. Mit „In Batch-CAN“ beginnt der Auftrag bei freiem Motor automatisch. Die Übersicht bleibt geöffnet; neue Filme können währenddessen vorbereitet werden. Nur MP4/AVI stehen in der Liste, standardmäßig neueste Datei zuerst. Die gewählte Sortierung, Auswahl und Scrollposition werden möglichst erhalten. In den Cutlist-Einstellungen bestimmst Du den Standardmotor (otr-can Light voreingestellt). AVI-Quellen und individualisierte R-Group-Aufnahmen einschließlich HQk werden vorerst nicht automatisch geschnitten. Eine fehlende Cutlist oder abgebrochene Auswahl erzeugt keinen künstlichen Auftrag. Manuelles Schneiden bleibt möglich. Auto-Batch übernimmt die Arbeit, nicht die Verantwortung: keine automatische Cutlist-Auswahl, Freigabe, Bewertung, Veröffentlichung oder Motorumschaltung.

## Installation und Portable
Windows 11 x64, .NET 10 Desktop Runtime x64 und Microsoft Visual C++ v14 Redistributable x64. Mitgeliefert: libmpv 0.41.0 und otr-can 0.1.7 einschließlich Light; GPAC/MP4Box, FFmpeg/ffprobe und FFMS2 separat einrichten. Die drei Schnittverfahren sind unverändert. Für Setup und Portable gelten dieselben Benutzereinstellungen; ein getrenntes Konto oder eine VM isoliert Testprofile.

- `CutAssistantNext-2.0.0-build79-Setup.exe`
- `CutAssistantNext-2.0.0-build79-Portable.zip`

Die eigentliche Programmdatei heißt weiterhin `CutAssistantNext.App.exe`. [Installation, Upgrade und Portable](INSTALLATION-2.0.md) · [Nutzeranleitung](NUTZERANLEITUNG.md) · [Werkzeughinweise](BUILD63-WERKZEUGE.md).

**FFmpeg-Hinweis:** Die unveränderte strenge Spur-Abwahl kann bei versionsabhängigen MP4-/AAC-Unterschieden abbrechen. Im Build-77-Praxisfall gelang der Schnitt mit FFmpeg-Git-Build 21.12.2026 (`2d91dece3c`); keine allgemeine Mindestversion daraus ableiten. FFmpeg und ffprobe aus demselben Build verwenden. MP4Box repariert keine vorhandenen Bildzeit-/Tonfehler.

## Prüfung und Ausblick
- Persönliche Funktionsabnahme im dokumentierten Umfang: abschließende 6/6; zusätzlich C4-Server-Nachprüfung 4/4.
- Vollständiger Release-Build: 0 Fehler, 0 Warnungen. Regression: 2.907/2.907, keine Fehler/übersprungenen Tests.
- Persönlicher NuGet-Liveabgleich am 31.12.2026: 11/11 Projekte einschließlich transitiver Abhängigkeiten; keine anfälligen Pakete, keine Warnungen/Abruffehler, Exitcode 0.
- Persönliche Paketabnahme vollständig abgeschlossen: Upgrade auf dem Arbeitsrechner, Setup/Realfilm/Deinstallation sowie frisch entpackte Portable-Version mit Auto-Batch-Realfilm in der Windows-11-VM. 18/18 Paketprüfsummen, 707/707 ZIP-Dateien und Portable-Manifestdateien; Dateiversion 2.0.0.79 und Exitcode 0 bestätigt. Endgültige Freigabe am 01.01.2027. [Finaler Abnahmenachweis](ABNAHMESTAND-BUILD79-RELEASE-20270101.md). Keine Windows-10-Kompatibilitätszusage.

[Prüfnachweise](PRUEFHINWEISE-BUILD79.md) · [Release-Vorbereitung](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md) · [Danksagung](DANKSAGUNG.md) · [Merkliste](CAN-2.0-MERKLISTE.md).
