# Aktueller Projektstand

## Build 79 – funktional abgeschlossen, endgültige Release-Freigabe

Stand 01.01.2027. Persönliche Abschlussprüfung 6/6 einschließlich D1/C4-Feinschliff; Server-C4-Nachprüfung separat 4/4. Vollständiger Release-Build 0 Fehler/0 Warnungen; Regression 2.907/2.907, NuGet-Personenabgleich 11/11 ohne Sicherheitsmeldungen. Persönliche Setup-/Portable-Abnahme auf Arbeitsrechner und Windows-11-VM vollständig abgeschlossen. 18/18 Paketprüfsummen und 707/707 ZIP-/Portable-Manifestdateien in der VM bestätigt. Endgültige Freigabe 01.01.2027; Build 77 bleibt unverändert erhalten. [Finaler Abnahmenachweis](ABNAHMESTAND-BUILD79-RELEASE-20270101.md). [Release-Vorbereitung](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md) · [Release Notes](RELEASE-NOTES-2.0.0-build79.md).

## Cut Assistant Next 2.0 Build 77 – konsolidierter Entwicklungsstand

Stand 27.12.2026. Persönlich abgenommener Funktionscommit `882d5d160c5610eff851f8d90f01f01834296c20`, danach nur Dokumentation und Versionsmetadaten. Release-Build 2.0.0.77, 2.708/2.708 Tests bestanden; 7 historische NU1900-Warnungen. Persönlicher NuGet-Gegenlauf am 27.12.2026: 11/11 Projekte ohne Sicherheitsmeldungen, Warnungen oder Abruffehler. Persönliche Setup- und Portable-Abnahme erfolgreich abgeschlossen; 8/8 Paketsatzprüfsummen, 637/637 ZIP- und installierte Manifestdateien der Windows-11-VM bestätigt. Endgültige Release-Freigabe am 27.12.2026. [Konsolidierungsbericht](CAN-BUILD77-KONSOLIDIERUNG-20261227.md) · [Persönliche Abnahme](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md) · [Neuerungen](RELEASE-NOTES-2.0.0.md) · [Batch-CAN-Anleitung](BATCH-CAN-BUILD77.md).

## Cut Assistant Next 2.0 Build 76 – lokaler Paketsatz

Stand 17.12.2026. Die Dateiversion lautet **2.0.0.76**. Build 76 enthält die Korrektur des Überschreibschutzes für eigene lokale Cutlists. Die persönliche Abnahme wurde abgeschlossen. Die VM bestätigte alle 87 Paket- und 319 Programmdateien. Die Release Notes beschreiben die Änderungen gegenüber Build 73 und die dokumentierte Einschränkung bei wechselnder AC-3-Kanalkonfiguration. [Release Notes](RELEASE-NOTES-2.0.md) · [Windows-11-Paketabnahme](WINDOWS-11-ABNAHME-2.0.md)

## Cut Assistant Next 1.0.3 Build 63 – technische Abschlussprüfung

Stand 21.11.2026. Der Entwicklungszweig `codex/build63-next` enthält die lokale Prüffassung **1.0.3.63**. Acht Filme aus dem Neun-Aufträge-Batch wurden unter Windows 11 geschnitten, persönlich geprüft und freigegeben. Der neunte Auftrag wurde zur Entscheidung zurückgestellt. Die Abschlussfassung ergänzt die kompakte Fortschrittsanzeige im Batch-Protokoll. Build 62 ist die stabile GitHub-Ausgabe. [Entwicklungsbericht](BUILD63-BATCH-CAN-WPF.md) · [Abschluss- und Paketprüfbericht](BUILD63-ABSCHLUSS-UND-PAKETPRUEFUNG.md) · [Merkliste für CAN 2.0](CAN-2.0-MERKLISTE.md)

## Cut Assistant Next 1.0.3 Build 58 – vorbereiteter Release-Kandidat

Die lokale Prüffassung hat die Dateiversion **1.0.3.58** und ist für die abschließende Paketfreigabe vorbereitet. Die öffentliche GitHub-Latest-Version ist weiterhin [Build 54](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54).

- **MP4Box:** CAN importiert das erste Segment mit `-add`, hängt weitere mit `-cat` an und erzeugt die Ausgabe mit `-new`. Zuvor konnte GPAC bei gleichartigen AAC-Spuren beide Eingabespuren einer Zielspur zuordnen. Geprüft sind AAC, AAC+AC-3, AAC+AAC und AC-3+AC-3. Die bekannten Keyframe-Werbeblitzer können weiterhin auftreten. [Ursache, Paketvergleich und Praxistests](MP4BOX-WILD-CARD-ZUSAMMENFUEHRUNG-BUILD56.md)
- **Spotlight-CAN:** Einen offenen Entfernen-Bereich mit **Schnitt bis Videoende abschließen** bis zur tatsächlichen Dateidauer schließen. **Videoanfang** in CAN setzt die Grenze auf **00:00:00.000**. [Bedienung](SPOTLIGHT-README.md)
- **Cutlist-Bewertung:** Im damaligen Stand freiwillige Bewertung; siehe den aktuellen, persönlich abgenommenen Build-77-Workflow über **Cutlist bewerten …** ohne Abfrage beim Wechsel oder Beenden. [Bewertungsablauf B7](PRUEFHINWEISE-BUILD77-B7.md)
- **Schnittshuffle:** Einen vollständigen roten oder grünen Schnittbereich auswählen und mit **←** oder **→** zu seiner Grenze springen. Auswahl, Bearbeitungskante und gespeicherte Grenzen bleiben erhalten. [Schnittshuffle in den drei Ansichten](SCHNITTSHUFFLE-BUILD57.md)
- **Hauptplayer am Filmende:** Die Datei bleibt am tatsächlichen Ende geladen und der Player pausiert. Mit dem Slider zurück in den Film springen und Play betätigen. Der Anwender hat den Ablauf mit einem Realfilm in Build 58 bestätigt. [Fehleranalyse und Praxistest](PLAYER-FILMENDE-BUILD58.md)
- **Namensmaske:** Bei fremden Cutlists bleibt der übernommene Namensvorschlag zunächst erhalten. **Aus obigen Eingaben neu erzeugen** verwendet die aktuell gespeicherte Standardmaske. Bei eigenen Cutlists die gewünschten Namensbestandteile ausfüllen. Der Ausgabedateiname bleibt im Schneidedialog frei bearbeitbar.

[Prüfhinweise zu Build 58](PRUEFHINWEISE-BUILD58.md) · [Historische Build-56-Prüfhinweise](PRUEFHINWEISE-BUILD56.md)

## Cut Assistant Next 1.0.3 Build 54 – öffentliche stabile Version

Aktueller gemeinsamer Stand im ursprünglichen Repository **cut-assistant-next**; nach ausdrücklicher persönlicher Freigabe vom **08.11.2026** in `main` übernommen und als stabile [GitHub-Latest-Version](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54) veröffentlicht. Dateiversion **1.0.3.54**, libmpv **0.41.0**, mitgelieferter otr-can **0.1.6-audio-diag.1**. Alte Funktionszweige sind historische Quellen; es gibt eine gemeinsame CAN-Version.

Spotlight-CAN ist unter **Werkzeuge → Spotlight-CAN – Visuelle Werbesuche** integriert: Werbeblöcke anhand von Vorschaubildern grob markieren, bestätigte Schnittbereiche direkt an CAN übergeben und dort mit Player/Frame-Lupe präzisieren. Größe, Position und Maximierungszustand werden über CAN-Neustarts erhalten. Mehrmonitor-/DPI-Korrektur hält das Fenster bei geänderter Bildschirmkonfiguration sichtbar. Die Detailsuche hat standardmäßig zwei Sekunden Bildabstand; den letzten Bereich bei Bedarf in CAN mit **Videoende** bis zum tatsächlichen Dateiende abschließen.

Der normale otr-can-Audiomodus prüft streng und verändert bei einem Fehler keine Samples. Bei geeigneten Befunden stehen Abbrechen, ein ausdrücklich bestätigter vollständiger MP4Box-Neustart, Tonspur-Abwahl bei Mehrspurdateien oder **AAC-Zeitlücken reparieren (experimentell)** zur Wahl. Die Reparatur benötigt ausdrückliche Zustimmung, ergänzt nur nachgewiesene unterstützte Lücken positionsgenau mit Stille und prüft den gesamten Schnitt unabhängig. Keine allgemeine Sampletoleranz, keine automatische Reparatur und keine Wiederherstellung verlorener Originaltöne.

Der passende Motor liegt ausschließlich unter **`tools/otr-can/otr_can.exe`** relativ zur Anwendung; gespeicherte Werkzeugpfade werden nicht überschrieben. Für eine ZIP den vollständigen Inhalt in einen frischen Ordner entpacken. Die Portable-Fassung verwendet wie das Setup CANs Benutzereinstellungen unter dem lokalen Windows-Benutzerprofil. Beim Setup-Upgrade können alte `runtime`-Dateien verbleiben; sie werden nicht verwendet.

Voraussetzungen: **Windows 11 x64**, **.NET 10 Desktop Runtime x64**, für otr-can **Microsoft Visual C++ v14 Redistributable x64**. FFmpeg/ffprobe, GPAC/MP4Box und FFMS2/ffmsindex separat einrichten; keine Windows-Codec-Pakete erforderlich. Windows 10 ist nicht persönlich validiert. Bild, jede Tonspur und Schnittübergänge weiterhin selbst kontrollieren. QUICK AND COPY führt keine samplegenaue Tonprüfung aus; AVI bleibt experimentell.

**Cut Assistant Next 1.0.3 Build 54 wurde persönlich erfolgreich geprüft.** Insbesondere Setup in der Windows-VM: Grey’s Anatomy regulär sowie NCIS Sydney – Breathless, S02E07 nach ausdrücklich bestätigter AAC-Reparatur; Bild, Ton und Drei-Sekunden-Vorschau positiv. Die weitergehende persönliche Setup-/ZIP-/Spotlight-/Mehrspur-/Klebecenter-Abnahme von Build 53 bleibt separat zugeordnet.

[Downloads](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54) · [Release Notes](RELEASE-NOTES-1.0.3.md) · [Spotlight-Anleitung](SPOTLIGHT-README.md) · [Abnahme und Veröffentlichung](RELEASE-1.0.3-BUILD54-PUBLISHED-20261108.md). Die folgenden datierten Entwicklungsstände und alten Prüffassungen sind historische Nachweise, keine aktuelle Installationsanleitung.


## 05.11.2026 – Cut Assistant Next 1.0.3 Build 52 eingefroren

Build 52 verbindet die bestätigte Tonspur-Abwahl mit dem experimentellen AAC-Reparaturweg. Persönlich bestätigt sind der John-Wick-Dialog, der NCIS-Praxistest und beide Klebeverfahren. Der lokale Paketsatz enthält Setup, Portable-ZIP und Quellen. [Freeze, Voraussetzungen und Nachweise](FREEZE-1.0.3-BUILD52.md)

## 05.11.2026 – CAN 1.0.3 Build 51

Die lokale Prüffassung enthält Spotlight-CAN mit dynamischer Laufzeit und die drei Entscheidungen nach einem otr-can-Tonfehler. Der vollständige AAC-Reparaturlauf mit NCIS Sydney sowie reguläre Filmschnitte wurden persönlich geprüft. Setup, Portable-ZIP und Quellen gehören zum lokalen Paketsatz dieser Fassung. [Paketübersicht](PAKETE-BUILD51-20261105.md) · [Praxisprotokoll](AUDIO-DREI-OPTIONEN-20261105.md)

## 03.11.2026 – CAN 1.0.3 eingefroren, Commit und Push beauftragt

Der Nutzer bestätigt die korrigierte Power-User-2-Darstellung mit geladenem Christmas-Cookbook-Film erneut positiv: **„Ich glaube das sieht sehr gut aus :-)“**. +10 Bilder und beide Keyframe-Buttons liegen auf gleicher Höhe. Danach ausdrücklicher Auftrag, README und Dokumentation abzugleichen, zu committen und zu pushen; **dieser Stand ist eingefroren, Veröffentlichung erst nach gesonderter Freigabe**. Version **1.0.3**, Buildzähler **48**, keine neuen Pakete. [Freeze, Prüfungen und Grenzen](FREEZE-1.0.3-20261103.md).

## 03.11.2026 – Christmas Cookbook mit otr-can in Power-User 2 bestanden

Vier Behalteintervalle, **121724 Videopakete**, **233710080 AAC-Samples**, rechnerisch **01:21:08.960**. Nutzer bestätigt **Ton, Bild, Schnitt und Drei-Sekunden-Vorschau** persönlich positiv. Danach Schließen von CAN und Wechsel in die separate Ausrichtungskorrektur angekündigt; deren persönliche Abnahme noch nicht daraus abgeleitet. [Praxisnachweis](CHRISTMAS-COOKBOOK-PRAXISTEST-20261103.md). Reiner Dokumentationsnachtrag; letzter technischer Stand 1728 bestandene Tests, Version 1.0.3 / Zähler 48.

## 03.11.2026 – Playerbuttons in Power-User 2 auf gleicher Höhe

Persönliche Sichtprüfung der neuen Ansicht und roten Vormerkung positiv; Nutzer testet weiter. Gemeldete um 4 DIP höher stehende Keyframe-Buttons gegenüber +10 Bildern nur in Power-User 2 korrigiert. Vier WPF-DPI-Fälle und nativer Test mit geladenem Film bestätigen gleiche Ober-/Unterkante. **1728 Tests bestanden**, Build ohne Warnungen/Fehler. Separate Korrekturfassung; laufende Nutzerfassung, Version 1.0.3 und Zähler 48 unverändert. [Nachtrag und Bildnachweis](POWER-USER-2-IMPLEMENTIERUNG-20261103.md#nachtrag-03112026--persönliche-sichtprüfung-und-buttonausrichtung).

## 03.11.2026 – Power-User 2 implementiert und technisch geprüft

Dritte dauerhafte Auswahl **Standard / Power-User 1 / Power-User 2** im bestehenden Darstellungsdialog. Gleiche Controls, kompakte Viererreihe unter dem Player, Suche daneben/darunter, fett rote/grüne Vormerkzeile und größere rechte Tabelle. Keine Umdeutung des Schnittplans beim Wechsel.

**Release-Build 0 Warnungen/0 Fehler; 1724 Tests bestanden** (200 Core, 80 Cutlists, 390 Media, 1054 App). Zusätzlich zwölf native Prüffallgruppen mit synthetischem Film und zwei Tonspuren: HWND, Wiedergabe und Spur erhalten; beide Schnittmodi, echter Esc-Weg, Lupe, AVI-/MP4-Wechsel und WPF-DPI bis 200 % geprüft. Vier tatsächliche WPF-Bildnachweise im [Abschlussbericht](POWER-USER-2-IMPLEMENTIERUNG-20261103.md). Windows-Skalierung/Hochkontrast wurden nicht global umgestellt; physische Monitorwechsel und persönliche Bedienabnahme bleiben offen.

Version **1.0.3**, Zähler **48**, Motoren und veröffentlichter 1.0.2-Build-48-Paketsatz unverändert; sechs Archive/Programme gegen SHA256SUMS bestätigt. Kein Commit/Push/Paket/Release. Entwicklungsbuild zur persönlichen Abnahme bereit.

## 03.11.2026 – Santa Tell Me im grünen Modus positiv geprüft

Vier Behaltebereiche, **01:21:24.120** geplante Ausgabe; grüner Editor und Bestätigungsdialog im Screenshot, gespeicherte Cutlist 1.0.3 und Servereintrag passend. MP4Box schließt vier Segmente, Zusammenfügen und Schnittstellenprüfung mit „Fertig.“ ab; otr-can 0.1.6 verifiziert **122103 Videopakete** und **234437760 AAC-Samples** (Stereo/48000 Hz). Nutzer bestätigt **Ton, Bild, Schnitt und Drei-Sekunden-Vorschau**. Persönliche Wiederaufnahme begonnener Arbeit bleibt getrennt offen. [Detaillierter Praxisnachweis](SANTA-TELL-ME-GRUENER-PRAXISTEST-20261103.md).

Dieser Nachtrag aktualisiert die zuvor noch offene grüne Filmabnahme.

## 03.11.2026 – CAN 1.0.3 lokal umgesetzt und dokumentiert

**03.11.2026 – lokale Entwicklung CAN 1.0.3, Buildzähler 48.** Gemeinsame Server-/Lokal-Cutlist-Tabelle und die Schnittmodi Rot/Entfernen und Grün/Behalten mit dynamischer Vorschau sind umgesetzt. Release-Build ohne Warnungen/Fehler, **1.709/1.709 Tests** bestanden. Keine neue Paketierung oder Veröffentlichung. Öffentlich bleibt der dokumentierte stabile Stand **CAN 1.0.2 Build 48** vom 01.11.2026.

[Entwicklungsnotizen 1.0.3](RELEASE-NOTES-1.0.3.md) · [Cutlist-Tabelle](CUTLIST-TABELLE-IMPLEMENTIERUNG-20261103.md) · [Schnittmodi und Vorschau](SCHNITTMODI-TIMELINE-20261103.md).

Persönlich bestätigt: gemeinsame Tabelle und vereinheitlichte Daueranzeige mit NCIS Sydney; Chicago Fire mit otr-can 0.1.6 einschließlich Schnitt, Bild, Tonspur 1 und 2 sowie Drei-Sekunden-Vorschau. Die späteren Screenshots bestätigen die roten/grünen Markierungen und in beiden Modi dieselbe geplante Dauer **00:39:28.320**. Sie belegen keinen zusätzlichen Filmschnitt im grünen Modus und keine vollständige Wiederaufnahmeprüfung.

Aktuell offen: persönliche Wiederaufnahme eines gespeicherten Zwischenstands sowie gegebenenfalls neue Paket-/VM-Prüfungen nach gesondertem Auftrag. Der grüne vollständige Filmschnitt ist inzwischen mit Santa Tell Me persönlich positiv gemeldet. Keine Fertig-/Unfertig-Erkennung aus Schnittanzahl oder Position.

Die folgende Veröffentlichung und die datierten Einträge dokumentieren die unveränderten früheren Stände.

**01.11.2026: CAN 1.0.2 Build 48 ist als stabile Latest-Version veröffentlicht.** [Release v1.0.2-build48](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.2-build48), App-Dateiversion **1.0.2.48**. Build 47 bleibt unverändert als stabile Vorgängerversion erhalten. Motor **otr-can 0.1.6**, Wiedergabe **libmpv 0.41.0**, .NET 10/WPF für Windows 11 x64.

Der Kontrollplayer bleibt nach natürlichem Filmende und fehlgeschlagenem Tonspurwechsel navigierbar. Reguläre Tonspurwechsel erhalten Position und Play/Pause-Zustand; bewusste Prüfstellen-Navigation behält den Drei-Sekunden-Vorlauf. Native Property-Fehler sind auffangbar.

Paketprüfung: **1634/1634 Tests**, zusätzlich **1362 Tests gegen finale Produktbibliotheken** und **32/32 native/WPF-Kontrollen** in sechs Prozessen; Release-Build ohne Warnungen/Fehler. Der Nutzer bestätigt die korrigierte Entwicklungsfassung persönlich mit **Ghosts – Weihnachtsgeister, Teil 1 und Teil 2** für den ursprünglichen EOF-Absturzfall, Tonspurwechsel und Navigation. Neue Setup-/Portable-/VM-Abnahmen werden daraus nicht abgeleitet.

**Persönlicher Setup-Nachtrag 01.11.2026:** Veröffentlichtes Build-48-Setup installiert und mit der comedy-Testdatei geprüft; Nutzer bestätigt **„alles bestens :-)“**. Damit liegt zusätzlich eine positive persönliche Setup-Prüfung vor. [Nachweis und genauer Umfang](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-01112026--setup-persönlich-positiv-geprüft).

**02.11.2026 – AVI-Altfall mit Setup Build 48 auf dem Arbeitsrechner positiv:** „A ’90s Christmas – Eine weihnachtliche Zeitreise“, H.264/MP3, 25 fps. AVI → MP4-Arbeitsdatei → MP4Box mit vier Behaltebereichen und abgeschlossener Schnittstellenprüfung. Ton/Bild/Schnitt/3-Sekunden-Check persönlich bestanden. FFmpeg-Zeitstempelwarnungen dokumentiert; keine allgemeine AVI-Reparatur abgeleitet. [Praxisnachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--avi-altfall-auf-dem-arbeitsrechner-positiv-geprüft).

**02.11.2026 – derselbe AVI-Altfall auch mit otr-can bestanden:** Setup auf dem Arbeitsrechner, Build 48 aus der laufenden Prüfrunde. otr-can 0.1.6 bestätigt 181220 eindeutige, aufsteigende Quellbildzeiten, 119713 Ausgabepakete und 229848960 decodierte Tonsamples; MP3 einmal nach AAC-LC kodiert. Nutzer bestätigt Ton/Bild/Schnitt/Drei-Sekunden-Vorschau. „A ’90s Christmas“ damit mit beiden Schnittmotoren positiv geprüft. [otr-can-Nachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--derselbe-avi-altfall-auch-mit-otr-can-bestanden).

**02.11.2026 – Venom: The Last Dance mit MP4Box positiv:** sechs Behaltebereiche, beide Tonspuren, Bild/Schnitt und Drei-Sekunden-Vorschau persönlich bestanden; **Tonwechsel auch am Videoende bestätigt**. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfrunde fortgeführt. Schnittstellenprüfung bis „Fertig.“; Zusatzprüfungen wegen gleicher Bildzeiten an Übergängen 1, 3, 4 und 5 dokumentiert. [Mehrspur-Praxisnachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--venom-mit-zwei-tonspuren-und-tonwechsel-am-videoende-bestanden).

**02.11.2026 – Venom auch mit otr-can positiv:** sechs Behaltebereiche, 132191 Videopakete und je 253806720 decodierte Samples für beide Stereotonspuren (AAC/AC-3, 48000 Hz) verifiziert. Schnitt/Bild/beide Tonspuren, **Tonwechsel auch am Videoende** und Drei-Sekunden-Vorschau persönlich bestanden. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfrunde fortgeführt; damit beide Motorwege für Venom positiv. [otr-can-Mehrspurnachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--venom-auch-mit-otr-can-und-beiden-tonspuren-bestanden).

**02.11.2026 – Navy CIS mit MP4Box positiv:** 5plus-HD-Aufnahme vom 01.11.2026, zwei Behaltebereiche, Zusammenfügen und Schnittstellenprüfung bis „Fertig.“. Schnitt/Bild/Ton/Drei-Sekunden-Vorschau persönlich bestanden. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfrunde fortgeführt. [Praxisnachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--navy-cis-mit-mp4box-bestanden).

**02.11.2026 – Navy CIS auch mit otr-can positiv:** zwei Behaltebereiche, 61483 Videopakete und je 118047360 decodierte Samples für AAC und AC-3 (Stereo/48000 Hz) laut Motor verifiziert. Ton einschließlich Tonspurwechsel, Schnitt und Drei-Sekunden-Vorschau persönlich bestanden. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfrunde fortgeführt. [otr-can-Nachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--navy-cis-auch-mit-otr-can-und-tonspurwechsel-bestanden).

**Navy-CIS-Cutlist am 02.11.2026 zugeordnet:** **S23E18 „Die Edna-Dateien“**, 25 fps, zwei Behaltebereiche, vorgesehener Motor otr-can 0.1.6. Berechnete 61483 Bilder und 118047360 Samples je Spur stimmen mit dem otr-can-Protokoll überein; MP4Box-Aufrufenden jeweils 40 ms früher. [Cutlist-Abgleich](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--navy-cis-cutlist-abgeglichen).

[Build-48-Freeze](FREEZE-1.0.2-BUILD48-20261101.md) · [Korrektur und Nachweise](KONTROLLPLAYER-TONSPUR-KORREKTUR-20261101.md) · [Release Notes](RELEASE-NOTES-1.0.2.md) · [Nutzeranleitung](NUTZERANLEITUNG.md) · [Build 47 bleibt erhalten](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.2-build47)

Klebecenter, MP4Box, otr-can, Cutlists und Namensmasken bleiben funktional unverändert. QUICK übernimmt bestätigte kompatible AAC-/AC-3-Spurpaare ohne Neukodierung; erkannte MP4Box-Filmteile sperren AUDIO-ENTHUSIAST. .NET 10 Desktop Runtime x64 und externe Werkzeuge bleiben separat einzurichten. AVI und die dokumentierten MP4Box-/Werbeblitzer-Grenzen bleiben bestehen.

## Build 48: Quell- und Paketzuordnung

Buildzähler über den vorhandenen vollständigen Build genau einmal von 47 auf 48 erhöht. Release-Commit und Tagziel **5afa5ff099d3b5e2f0586ce5899aafde6feabf58**, exakt daraus gebauter Snapshot ohne Overlay. **716 manifestierte Quellen / 717 Quellen-ZIP-Dateien**, **250 Portable-Dateien**, acht Release-Assets vor/nach Veröffentlichung mit GitHub-Digests geprüft. Vier lokale Produktions-Lockänderungen erhalten und ausgeschlossen. [Paketbericht](RELEASE-1.0.2-BUILD48-RESULT.md), [Veröffentlichungsnachweis](RELEASE-1.0.2-BUILD48-PUBLISHED-20261101.md).

## Datierte Entwicklungshistorie

Die folgenden Einträge bewahren ihren damaligen Stand. Ältere Angaben wie „öffentlich Build 41“, „Buildzähler 46“ oder noch fehlende Freigaben sind historische Aussagen und werden durch den aktuellen Überblick oben abgelöst.

<details>
<summary>Frühere Zwischenstände und datierte Nachträge</summary>

**31.10.2026 – Brilliant Minds mit Build 46 / Setup / Arbeitsrechner positiv:** S01E11 „Die andere Frau“, 5plus HQ vom 30.10.2026, 25 fps, laut Cutlist MP4Box 26.07, drei Behaltebereiche. Schnitt-/Zusammenfügungsprotokoll mit allen drei Abschnittsprüfungen bis „Fertig.“; an Übergang 1 dekodierter neuer Anfang wegen gleicher Bildzeit zusätzlich geprüft. Bild/Ton/Schnitt/Drei-Sekunden-Vorschau persönlich bestanden. Dritter aktueller Arbeits-PC-Praxisfall; Code und Pakete unverändert. [Nachweis](PRAXISTESTS-20261031.md#fall-3-brilliant-minds-s01e11--die-andere-frau-5plus-hq-25-fps).

**31.10.2026 – Doc S02E18 mit Build 46 / Setup / Arbeitsrechner positiv:** Laufende Testumgebung gemäß letzter Nutzerangabe fortgeführt. 5plus-HQ-Aufnahme vom 30.10.2026, Cutlist mit **25 fps**, **MP4Box 26.07** und zwei Behaltebereichen. Bild/Ton/Schnitt/Drei-Sekunden-Vorschau persönlich bestanden; laut Cutlist-Kommentar Werbung vollständig entfernt. Eigenständiger Praxisfall neben Rocky Horror, getrennt von Build-47-VM/Portable dokumentiert. [Nachweis](PRAXISTESTS-20261031.md#fall-2-doc-s02e18--orientierung-5plus-hq-25-fps).

**31.10.2026 – Rocky-Horror-Praxischeck mit Build 46 / Setup / Arbeitsrechner positiv:** Zuordnung vom Nutzer nachträglich präzisiert. arte-HD-Aufnahme vom 30.10.2026, Cutlist mit **50 fps**, einem Behaltebereich und vorgesehenem Motor **otr-can 0.1.6**. Ton/Bild/Schnitt/Drei-Sekunden-Vorschau persönlich bestanden. Cutlist-Kommentar nennt keine Werbung und keinen verbliebenen arte-Vorspann-Blitzer. Getrennt von Build-47-VM/Portable dokumentiert; keine vollständige Paket-Endabnahme. [Praxisnachweis](PRAXISTESTS-20261031.md#fall-1-the-rocky-horror-picture-show-arte-hd-50-fps).

**31.10.2026 – Build-47-Portable: Furiosa-Sperre und weitere Läufe positiv:** MP4Box-Sperre auch für Furiosa persönlich bestätigt. otr-can → QUICK AND COPY mit AAC und AC-3 in **41,93 s**, Ton/Bild/Schnitt/Drei-Sekunden-Vorschau persönlich bestanden; Herkunft vom Nutzer ausdrücklich geklärt. Eigener angehängter otr-can → AUDIO-ENTHUSIAST-Lauf technisch erfolgreich in **5:26,37 min**, **387448320 Samples**, Klebestelle **01:54:18.320**, Dauer **02:14:31.840**. Persönliche Kontrolle dieses letzten Laufs nicht separat zugeordnet. Drei Portable-Läufe dokumentiert, ZIP-Endabnahme offen. [Portable-Nachweise](VM-PORTABLE-BUILD47-20261031.md#abnahmestand).

**31.10.2026 – Portable-ZIP Build 47 in der VM begonnen:** Nach „jetzt zip“ eigener John-Wick-MP4Box-/QUICK-Lauf mit AAC und AC-3 erfolgreich in **28,61 s**. AUDIO-ENTHUSIAST-Sperrhinweis sichtbar; Ton, Bild und Drei-Sekunden-Vorschau persönlich bestanden. Ausgabeübernahme und Bereinigung laut Protokoll positiv, technische Hinweise erhalten. Erster Portable-Fall bestätigt; weitere Fälle/ZIP-Endabnahme offen. Keine Setup-Deinstallation daraus abgeleitet. [Portable-Bericht](VM-PORTABLE-BUILD47-20261031.md).

**31.10.2026 – VM-Setup Build 47, drei Wege bestätigt:** Nutzer hält fest: **MP4Box mit QUICK AND COPY; otr-can mit QUICK AND COPY und AUDIO-ENTHUSIAST**. Neuer otr-can-QUICK-Mehrspurlauf in **42,79 s**, Bild/Ton/Drei-Sekunden-Vorschau positiv. Furiosa-otr-can mit AUDIO-ENTHUSIAST in **5:37,95 min**, **387448320 Samples**, Klebestelle **01:54:18.320**, Dauer **02:14:31.840** technisch geprüft; Bild/Ton persönlich bestanden. Drei Verarbeitungsläufe und Sperr-/Dateiwechselchecks positiv; vollständige VM-Endabnahme, Deinstallation und Portable separat offen. [VM-Bericht](VM-SETUP-BUILD47-20261031.md#vom-nutzer-festgehaltene-verfahrenszuordnung).

**31.10.2026 – VM-Dialogwechsel bestätigt:** Furiosa-MP4Box-Paar zeigt die AUDIO-ENTHUSIAST-Sperrmeldung; nach Auswahl des otr-can-Paars verschwindet sie. Zwei Screenshots und persönliche Bestätigung positiv. Kein weiterer Verarbeitungslauf; AUDIO-ENTHUSIAST benötigt weiterhin seine beiden Tonspurauswahlen. [VM-Nachweis](VM-SETUP-BUILD47-20261031.md#zusätzlicher-dialogcheck-von-mp4box-zu-otr-can-wechseln).

**31.10.2026 – VM-Setup Build 47 persönlich begonnen:** Nutzer bestätigt die neue MP4Box-Sperre für AUDIO-ENTHUSIAST. QUICK AND COPY mit beiden deutschen AAC-/AC-3-Stereospuren (48000 Hz) erfolgreich in **27,83 s**, Bild/Ton/Drei-Sekunden-Vorschau persönlich positiv. Hinweise in der Meckerecke erhalten, Ausgabeübernahme und Bereinigung laut Protokoll erfolgreich. Weitere VM-Fälle, Endabnahme, Deinstallation und Portable-ZIP bleiben offen; Build-46-Nachweise getrennt erhalten. [VM-Bericht](VM-SETUP-BUILD47-20261031.md).

**31.10.2026 – Build-47-Pakete erstellt und geprüft:** Setup, Portable-ZIP, CAN-/Motor-/libmpv-Quellen und Prüfsummen unter **artifacts/release-1.0.2-build47**. 1593 Pakettests plus 1321 Tests gegen finale Produkt-DLLs, native Herkunfts-/Dialogprüfung und zwei Dialoggrößen positiv. 705 manifestierte Quellen/706 Quellen-ZIP-Dateien, 250 Portable-Dateien vollständig geprüft; acht Auslieferungsdateien und 706 Snapshot-Dateien schreibgeschützt. Alle 376 Produkt-/Testdateien seit Auftrag und 58 geschützte Ursprungsdateien unverändert. Dialog persönlich bestätigt, neue persönliche Paketabnahme offen. Build 46 erhalten, kein Commit/Push/Release. [Prüfbericht und Prüfsummen](RELEASE-1.0.2-BUILD47-RESULT.md).

**31.10.2026 – Build-47-Dialogcheck bestätigt, Pakete beauftragt:** Nutzer bestätigt die MP4Box-Sperre mit zwei John-Wick-Teilen und beauftragt Setup, Portable-ZIP und Quellen. Bestätigten Produktcode und Buildnummer 47 unverändert in separaten Snapshot übernehmen, daraus Pakete erstellen und prüfen; frühere Build-46-Auslieferung erhalten. Neue persönliche Paketabnahme offen, keine Veröffentlichung oder Git-Aktion beauftragt. [Paketbericht](RELEASE-1.0.2-BUILD47-RESULT.md).

**31.10.2026 – Entwicklungsbuild 47:** Nutzerentscheidung umgesetzt: AUDIO-ENTHUSIAST bei erkanntem GPAC/MP4Box-Filmteil gesperrt, einschließlich Tonspurauswahl; sichtbarer Hinweis bei den Startknöpfen verweist auf QUICK AND COPY. Container-Kennung unabhängig vom Dateinamen lesen; Sperre auch für gemischte Paare und im Dienst. Release-Rebuild ohne Warnungen/Fehler, **1593 Tests**, native Furiosa-/otr-can-Erkennung und zwei Dialoggrößen geprüft. Buildzähler jetzt **47**; neue persönliche Dialog-/Paketabnahme offen. Build-46-Pakete und deren laufende VM-Prüfung bleiben getrennt erhalten; keine neuen Pakete oder Veröffentlichung. [Umsetzung und Grenzen](MP4BOX-AUDIO-ENTHUSIAST-SPERRE-20261031.md).

**31.10.2026 – Furiosa / MP4Box auch lokal vor AUDIO-ENTHUSIAST abgewiesen:** Die jetzt im Screenshot benannten Dateien (Teil 1 mit `22_09`) lesend analysiert. Beide H.264-Videos sind progressiv und beginnen bei null, melden aber nominell 25 fps bei abweichender mittlerer Bildrate. Das verletzt die aktuelle strenge Bildvorprüfung. AAC zusätzlich etwa 21,271 bzw. 14,083 ms kürzer als Bild; H.264-Konfigurationshashes verschieden. Tonauffüllung allein löst diesen Fall nicht; keine Produktänderung umgesetzt. Separater lokaler Befund, kein weiterer VM-Erfolg. [Messwerte und Lösungsumfang](FURIOSA-MP4BOX-AUDIO-ENTHUSIAST-20261031.md).

**31.10.2026 – offener VM-Befund Build 46:** AUDIO-ENTHUSIAST weist zwei MP4Box-Teile bereits im Auswahldialog mit der blauen Meldung zu gleichen Bild-/Tonzeiträumen ab null ab. Nutzer bestätigt: kein Lauf startet. Strenge Metadaten-Vorprüfung im Code identifiziert; konkrete Start-/Endabweichung dieses Dateipaars noch nicht gemessen. Frühere MP4Box-Protokolle mit 40 ms kürzerem Ton sind ein Hinweis. Drei positive Funktionsfälle bleiben bestehen; Prüfrunde läuft, Produktcode unverändert. [Diagnosestand](VM-SETUP-BUILD46-20261031.md#offener-befund-zwei-mp4box-teile-mit-audio-enthusiast).

**31.10.2026 – VM-Setup Build 46, dritter Funktionsfall positiv:** QUICK AND COPY mit John Wick Kapitel 4 Teil 1/2 und jeweils einer AAC-Stereospur (Deutsch, 48000 Hz) erfolgreich in **28,88 s**. Ton, Bild und Drei-Sekunden-Vorschau persönlich bestätigt. Gewählte Spuren ohne Neukodierung vorbereitet und verbunden; Audio-DTS-Warnung und Laufzeitunterschied in der Meckerecke erhalten, Ausgabeübernahme und Bereinigung erfolgreich. Drei Funktionsfälle und Installation positiv; VM-Prüfrunde weiterhin laufend. [Nachweis](VM-SETUP-BUILD46-20261031.md#fall-3-quick-and-copy-mit-einer-aac-spur).

**31.10.2026 – VM-Setup Build 46, zweiter Funktionsfall positiv:** AUDIO-ENTHUSIAST mit John Wick Kapitel 4 Teil 1/2 und AAC/AAC erfolgreich in **00:05:54.41**; Bild, Ton und Drei-Sekunden-Vorschau persönlich bestätigt. **457399680 Tonsamples**, Klebestelle **01:57:37.120**, Gesamtdauer **02:38:49.160** technisch geprüft; Ausgabeübernahme und Bereinigung erfolgreich. Installation und beide Klebeverfahren damit positiv gemeldet; die VM-Prüfrunde läuft weiter. [Nachweis](VM-SETUP-BUILD46-20261031.md#fall-2-audio-enthusiast-mit-john-wick-kapitel-4).

**31.10.2026 – VM-Setuprunde Build 46 begonnen:** Installation von CAN 1.0.2 Build 46 persönlich bestätigt und im Screenshot sichtbar. QUICK AND COPY mit beiden bestätigten AAC-/AC-3-Stereopaaren (Deutsch, 48000 Hz) erfolgreich in **30,03 s**; Ton, Bild, Schnitt/Klebestelle und Drei-Sekunden-Vorschau persönlich positiv. Technische Hinweise in der Meckerecke erhalten, Ausgabeübernahme und Bereinigung laut Protokoll erfolgreich. Nutzer testet weiter; Deinstallation und Portable-ZIP Build 46 noch nicht bestätigt. [Laufender VM-Bericht](VM-SETUP-BUILD46-20261031.md).

**30.10.2026 – weiterer persönlicher Schnittcheck bestanden:** „John Wick – Kapitel 3“ (HD-MP4 vom 20.10.2026), sechs Behaltebereiche, mit MP4Box und otr-can 0.1.6 jeweils Schnitt/Ton/Bild/Drei-Sekunden-Vorschau positiv. Beide Erfolgsprotokolle liegen vor: MP4Box-Schnittstellenprüfung aller sechs Abschnitte abgeschlossen; otr-can verifiziert 183126 Videopakete und je 351601920 decodierte Samples für AAC und AC-3 (jeweils Stereo/48000 Hz) sowie die finale MP4. CAN-Buildnummer und Installationsvariante bleiben offen. [Testergebnis](TESTPLAN.md#weiterer-fall-john-wick--kapitel-3).

**30.10.2026 – persönliche Schnittprüfung bestätigt:** „Das Weihnachtsschloss“ mit otr-can 0.1.6: Bild, Ton, Schnittübergänge und Drei-Sekunden-Vorschau erfolgreich geprüft; der Nutzer bestätigt dieselben Prüfpunkte auch für den MP4Box-Schnitt. Das übermittelte otr-can-Protokoll bestätigt fünf Behaltebereiche, 134128 Videopakete und 257525760 verifizierte Tonsamples einer AAC-Stereospur mit 48000 Hz. CAN-Buildnummer und Installationsvariante sind nicht angegeben; der MP4Box-Lauf ist persönlich bestätigt, ohne eigenes technisches Protokoll. [Testergebnis](TESTPLAN.md#persönliche-schnittprüfung-am-30102026).

**29.10.2026 – Entwicklungsbuild 46:** Nutzerkorrektur umgesetzt: QUICK ist pragmatischer FFmpeg-Concat mit Streamcopy, bestätigter AAC-/AC-3-Mehrspurzuordnung und **Meckerecke – technische Hinweise**. Warnungen, H.264-Hashunterschiede und Sampleabweichungen allein verhindern den Erfolg nicht. Keine zusätzlichen Vollprüfungen. Mindestprüfung, Originalschutz, Protokoll, Phasenzeiten und Drei-Sekunden-Kontrolle bleiben; QUICK-Übergang ausdrücklich angenähert. AUDIO-ENTHUSIAST unverändert. **1576 Tests**, **27 native QUICK-Fälle**, **21 bisherige native Fälle** positiv, neun Neukodierungsausgaben bytegleich. Reale MP4Box-/otr-can-Furiosa-Mehrspurläufe und John-Wick-AAC technisch erfolgreich. Zwei eigene MP4Box-QUICK-Läufe mit AAC+AC-3 persönlich auf Bild/Ton/Klebestelle/Drei-Sekunden-Vorschau bestätigt: Furiosa 23,74 s und anschließend John Wick 16,44 s. Das doppelte Furiosa-Protokoll zählt weiterhin als ein Lauf. Stand jetzt auf Nutzerauftrag eingefroren: Setup/ZIP/Quellen vollständig erstellt, technisch geprüft und schreibgeschützt; Quellstand nach Paketprüfung committet und gepusht. Veröffentlichung erst nach neuer Ansage. [Paketbericht](RELEASE-1.0.2-BUILD46-RESULT.md). [Aktueller Nachweis](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md).

**Historische Diagnose vor der Nutzerkorrektur:** Die [MP4Box-Furiosa-Diagnose](KLEBECENTER-MP4BOX-FURIOSA-DIAGNOSE-20261029.md) und [manuelle Referenzprüfung](KLEBECENTER-MP4BOX-REFERENZPRUEFUNG-20261029.md) erklären die Ablehnung in Build 45. Die nachfolgende verbindliche Korrektur hebt deren strenge QUICK-Abbruchregeln und Rücksprache-Sperre ausdrücklich auf. Eingefrorene Build-45-Pakete bleiben unverändert.

**29.10.2026 – Entwicklungsbuild 45:** Checkbox um „nur bei übereinstimmendem Tonformat“ ergänzt, Hinweis auf einmalige Zuordnung und Abwahl nicht benötigter Paare. Nur Beschriftung/Textumbruch; Logik und Motor unverändert. 1552 Tests und vier native Anzeigen-/Auswahlfälle positiv. Hinweis persönlich bestätigt; Stand und Pakete als Build 45 erstellt, technisch geprüft und schreibgeschützt eingefroren; neue persönliche Paketabnahme offen. [Paketbericht](RELEASE-1.0.2-BUILD45-RESULT.md). [Nachweis und laufende Setup-Prüfrunde](KLEBECENTER-TONSPURHINWEIS-20261029.md).

**Nachtrag 29.10.2026 – Entwicklungsbuild 44:** separaten Tonspurkopie-Menüeintrag aus dem Klebecenter entfernt; Auswahl weiterhin direkt beim Zusammenfügen. Nur Menüänderung, Kopierdienst und beide Klebeverfahren unverändert. Menü vom Nutzer persönlich bestätigt; Setup/Portable/Quellen für Build 44 jetzt erstellt und technisch geprüft; persönliche Paketabnahme offen. Build-43-Pakete bleiben erhalten. [Paketbericht](RELEASE-1.0.2-BUILD44-RESULT.md). Spätere Werkzeugrubrik mit Tonspurkopie, Martins Werbebildervorschau und Untertitelanzeige auf der [Merkliste](SETUP-MERKLISTE.md).

**Abgleich 28.10.2026: CAN 1.0.2 Build 41 · otr-can 0.1.6 · libmpv 0.41.0 · .NET 10/WPF · Windows 11 x64.** [Versionen](VERSIONEN.md), [Nutzeranleitung](NUTZERANLEITUNG.md).

## Versionen und Auslieferung

| Bereich | Aktueller Stand |
|---|---|
| Öffentlich dokumentierter stabiler Stand | CAN 1.0.2 Build 41, veröffentlicht als v1.0.2 / Latest; Rücknahme von 1.0.1 bleibt dokumentiert |
| Veröffentlichter Paketsatz | CAN 1.0.2 Build 41; App-Dateiversion 1.0.2.41 |
| Lokaler Freeze/Paketauftrag | Build 46: bestätigtes pragmatisches QUICK und Meckerecke eingefroren; Setup/ZIP/Quellen technisch geprüft und schreibgeschützt, Quellstand committet/gepusht. Veröffentlichung gesperrt bis erneuter Ansage; Build 45 erhalten |
| Schnittmotor / Wiedergabe | otr-can 0.1.6 / libmpv 0.41.0 |
| Build-41-Paketprüfung | 1489/1489 Tests, zusätzlich 925 App-/292 Medientests gegen finale DLLs; 0 Warnungen/Fehler |
| Native Laufzeitnachweise | Build 41: 21 Klebecenter-Fälle einschließlich Bereinigung; frühere Notfall-/Kopiefälle aus Build 39 bleiben separat dokumentiert |
| Änderung Build 41 | nur Klebecenter-Bereinigung und vier Regressionstests; Medienverarbeitung und Motor unverändert |
| Persönliche Klebecenter-Erfolge | John Wick AC-3/AAC und AAC/AAC; zusätzlich Furiosa nach zwei eigenen otr-can-Schnitten, alle Prüfstellen positiv |
| Build-40-Setup auf Arbeits-PC | Hinweis 0.1.6 sichtbar bestätigt; nach angekündigtem Umstieg beide Furiosa-otr-can-Schnitte und Klebecenter persönlich positiv; keine pauschale VM-/Portable-Abnahme |
| VM-Setup Build 40 | acht Schnittfälle plus Furiosa-Klebecenter: neun Funktionstests positiv; anschließend Deinstallation bestätigt und Wechsel zur ZIP-Prüfung |
| VM-Deinstallation | persönlich „deinstallation check“; Klebecenter-Diagnoseordner mit protocol.txt verbleibt gemäß bisheriger Aufräumregel im Filmordner |
| VM-Portable Build 40 | drei Fälle: Grey’s Anatomy/MP4Box, Teufelsbrigade AVI/otr-can und Furiosa-Klebecenter AAC/AAC positiv; persönliche ZIP-Prüfung mit „damit zip check“ abgeschlossen |
| Build-41-Setup auf Arbeits-PC | John Wick: temporäre Datei weg, Bild/Ton/Schnitt/Drei-Sekunden-Vorschau und Klebecenter persönlich positiv |
| Weitere Aufgaben | neue Build-41-ZIP-/VM-Prüfung getrennt offen; weitere Varianten nach Bedarf |
| Veröffentlichung | [v1.0.2 / Latest](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.2), 27.10.2026; acht Assets vollständig gegen SHA-256 geprüft |

Pakete unter **artifacts/release-1.0.2-build41**: Setup, Portable, exakte CAN-Quellen, passende Motor-/libmpv-Quellen, Relink und Prüfsummen. Frühere Pakete erhalten. [Paketbericht](RELEASE-1.0.2-BUILD41-RESULT.md), [Release Notes](RELEASE-NOTES-1.0.2.md).

## Umgesetzte Funktionen

- **Klebecenter → Filmteile zusammenfügen …**: Dateien und Reihenfolge direkt wählen. Lokal ab Build 43 ausdrücklich QUICK AND COPY oder AUDIO-ENTHUSIAST wählen; mehrere bestätigte AAC-/AC-3-Paare nur im Kopierweg. Keine Vorbereitungskopie erforderlich. Ab Build 44 entfällt der zusätzliche Tonspurkopie-Menüeintrag; der Dienst bleibt für später erhalten.
- Passendes H.264-Video bleibt in beiden Verfahren unverändert. AUDIO-ENTHUSIAST verwendet unverändert eine Spur je Teil und durchgehende AAC-LC-Neukodierung; hier dürfen die Quellcodecs verschieden sein. QUICK AND COPY benötigt kompatible Codecpaare und übernimmt bestätigte AAC-/AC-3-Spuren ohne Neukodierung; technische Auffälligkeiten stehen ab Build 46 als Hinweise in der Meckerecke. [Umsetzung und Grenzen](KLEBECENTER-QUICK-COPY-20261028.md).
- Verfahrensabhängige Prüfung, Abbruch und Schutz vorhandener Dateien. Abschlussdialog mit Anfang, bei QUICK angenäherter Klebestelle und Ende; Kontrollplayer mit drei Sekunden Vorlauf.
- Ausdrücklicher AAC-Notfallweg beim otr-can-Schnitt bleibt enthalten. Gesunde Aufträge behalten alle Spuren; Spurverlust nur nach bestätigter Auswahl.
- Cutlist-Metadaten weisen den vorgesehenen Schnittmotor samt ermittelter Version aus.

[Klebecenter](KLEBECENTER-20261027.md), [AAC-Notfallweg](OTR-CAN-AAC-NOTFALLWEG-20261026.md), [historische Einzelkopie Build 38](TONSPURAUSWAHL-FILMTEILE-20261026.md).

## Bestätigte John-Wick-Läufe

Teil 1 mit zwei Tonspuren, Teil 2 mit Audio-Korrektur: Teil 1 wahlweise AC-3-Spur 2 oder AAC-Spur 1; Teil 2 AAC-Spur 1. Jeweils Deutsch/Stereo/48000 Hz. Beide eigenen Läufe technisch und persönlich positiv: **457399680 Tonsamples**, Dauer **02:38:49.160**, Klebestelle **01:57:37.120**, Vorlauf **01:57:34.120**. Die technische Referenz belegt zusätzlich **238229 unveränderte Videopakete**.

Die zweite AAC/AAC-Rückmeldung erfolgte in der angekündigten Arbeits-PC-Setuprunde vor dem Wechsel zu Build 40. Ihr Protokoll enthält keine CAN-Buildanzeige; daraus wird keine pauschale Installationsabnahme abgeleitet. Für Build 40 ist der korrigierte Hinweis sichtbar bestätigt.


## Furiosa: großer Praxislauf in der Build-40-Setuprunde

Nach dem angekündigten Wechsel zu Setup Build 40 bestätigt der Nutzer beide otr-can-Schnitte von Furiosa Teil 1/2 sowie das Klebecenter und alle Prüfstellen. Beide gewählten Spuren AAC/Deutsch/Stereo/48000 Hz. Vollständiges Klebeprotokoll erfolgreich: **387448320 Tonsamples**, Dauer **02:14:31.840**, Klebestelle **01:54:18.320**, Vorlauf **01:54:15.320**. Damit ist der Arbeits-PC-Funktionslauf der Setup-Prüfrunde positiv gemeldet; zusätzliche VM-/Portable-/Deinstallationsvarianten werden daraus nicht abgeleitet. [Praxisbericht](FURIOSA-KLEBECENTER-PRAXIS-20261027.md).

## Versionshinweis, Quellen und Dokumentation

Build 39 enthielt bereits Motor 0.1.6, nannte im Voraussetzungstext aber 0.1.5. Build 40 berichtigt die Zeile und prüft sie gegen den tatsächlichen Motor. Die Mindestangabe „MP3-Unterstützung ab 0.1.5“ bleibt richtig.

Quellsnapshots: Basiscommit **1631aa7367a328bf86fd291a54a6c62f8731626f** plus dokumentierte uncommittete Arbeitsänderungen (**IncludesWorkingTreeChanges=true**). Vier lokale Produktions-Lockänderungen sind erhalten und aus den Snapshots ausgeschlossen. Der lokale Buildzähler steht auf **46**. Die aktuelle QUICK-Weiterentwicklung ist separat von den eingefrorenen Build-45-Paketen.

Die gezielte Bereinigung wird als eigener Paketsatz Build 41 ausgeliefert. Frühere Pakete, Quellenarchive und Prüfsummen bleiben erhalten. Paketdokumente zeigen ihren Erstellungsstand; datierte Berichte und frühere Motorversionen sind historische Nachweise.

## Nächster Schritt und Grenzen

Arbeits-PC- und neun VM-Funktionsfälle sowie VM-Deinstallation persönlich positiv gemeldet. Build-40-Portable-Prüfung persönlich abgeschlossen. Die daraufhin beauftragte Bereinigung ist in Build 41 technisch geprüft; persönliche Setup-Prüfung der Korrektur auf dem Arbeitsrechner mit John Wick positiv; neue ZIP-/VM-Prüfung getrennt offen. Ursache früherer Furiosa-Rechnerstillstände ungeklärt; spätere Erfolge belegen keine gezielte Behebung. AVI experimentell; MP4Box-/Vera-/Werbeblitzer-Grenzen bestehen fort. Veröffentlichung, Commit und Push sind am 27.10.2026 nach ausdrücklicher Freigabe erfolgt.

## VM-Setuptest begonnen

Erster Fall **Die Teufelsbrigade AVI → MP4-Arbeitsdatei → MP4Box, sechs Abschnitte** technisch abgeschlossen und persönlich für Ton/Schnitt/Bild/Drei-Sekunden-Vorschau bestätigt. Nutzer testet weiter; keine vollständige VM-Endabnahme behauptet. [Laufender VM-Bericht](VM-SETUP-BUILD40-20261027.md).

## VM: zweiter Motorweg bestätigt

Die Teufelsbrigade AVI auch mit otr-can 0.1.6 persönlich positiv: sechs Abschnitte, 182574 Videopakete und 350542080 Tonsamples technisch verifiziert; MP3 einmal nach AAC-LC kodiert. Nutzer bestätigt Ton/Bild/Schnitt/Drei-Sekunden-Vorschau und testet weiter. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).

## Portable-ZIP in der VM begonnen

Nach bestätigter Setup-Deinstallation zur ZIP-Prüfung gewechselt. Grey’s Anatomy MP4 mit MP4Box, drei Abschnitte und alle Schnittstellenprüfungen erfolgreich; Bild/Ton/Schnitt/Drei-Sekunden-Vorschau persönlich positiv. Getrennter Portable-Nachweis, kein daraus abgeleiteter Gesamtabschluss. [Portable-Bericht](VM-PORTABLE-BUILD40-20261027.md).

## Bereinigung ab Build 41

Nach Erfolg Arbeitsordner entfernen; bei Fehler/Abbruch Diagnose erhalten. Gesperrte oder fremde Inhalte bleiben mit Meldung erhalten. Keine automatische Löschung alter Arbeitsordner. [Umsetzung und Nachweise](KLEBECENTER-BEREINIGUNG-20261027.md).

## Veröffentlichungsabschluss

Release-Tag v1.0.2 zeigt auf den gepushten Programmstand; acht Assets öffentlich mit identischen Prüfsummen. [Nachweis](RELEASE-1.0.2-PUBLISHED-20261027.md).

## Lokale Weiterentwicklung am 28.10.2026

Phasenzeiten und direkte RF64-Zusammensetzung nach Freigabe umgesetzt und geprüft; Veröffentlichung bleibt Build 41. [Messung, Tests und Grenzen](KLEBECENTER-PHASENZEITEN-RF64-20261028.md).


</details>
