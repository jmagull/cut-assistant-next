# Entwicklungstagebuch

## Cut Assistant Next 1.0.3 Build 54 – stabile Version

Aktueller gemeinsamer Stand im ursprünglichen Repository **cut-assistant-next**; nach ausdrücklicher persönlicher Freigabe vom **08.11.2026** in `main` übernommen und als stabile [GitHub-Latest-Version](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54) veröffentlicht. Dateiversion **1.0.3.54**, libmpv **0.41.0**, mitgelieferter otr-can **0.1.6-audio-diag.1**. Alte Funktionszweige sind historische Quellen; es gibt eine gemeinsame CAN-Version.

Spotlight-CAN ist unter **Werkzeuge → Spotlight-CAN – Visuelle Werbesuche** integriert: Werbeblöcke anhand von Vorschaubildern grob markieren, bestätigte Schnittbereiche direkt an CAN übergeben und dort mit Player/Frame-Lupe präzisieren. Größe, Position und Maximierungszustand werden über CAN-Neustarts erhalten. Mehrmonitor-/DPI-Korrektur hält das Fenster bei geänderter Bildschirmkonfiguration sichtbar. Die Detailsuche hat standardmäßig zwei Sekunden Bildabstand; den letzten Bereich bei Bedarf in CAN mit **Videoende** bis zum tatsächlichen Dateiende abschließen.

Der normale otr-can-Audiomodus prüft streng und verändert bei einem Fehler keine Samples. Bei geeigneten Befunden stehen Abbrechen, ein ausdrücklich bestätigter vollständiger MP4Box-Neustart, Tonspur-Abwahl bei Mehrspurdateien oder **AAC-Zeitlücken reparieren (experimentell)** zur Wahl. Die Reparatur benötigt ausdrückliche Zustimmung, ergänzt nur nachgewiesene unterstützte Lücken positionsgenau mit Stille und prüft den gesamten Schnitt unabhängig. Keine allgemeine Sampletoleranz, keine automatische Reparatur und keine Wiederherstellung verlorener Originaltöne.

Der passende Motor liegt ausschließlich unter **`tools/otr-can/otr_can.exe`** relativ zur Anwendung; gespeicherte Werkzeugpfade werden nicht überschrieben. Für eine ZIP den vollständigen Inhalt in einen frischen Ordner entpacken. Die Portable-Fassung verwendet wie das Setup CANs Benutzereinstellungen unter dem lokalen Windows-Benutzerprofil. Beim Setup-Upgrade können alte `runtime`-Dateien verbleiben; sie werden nicht verwendet.

Voraussetzungen: **Windows 11 x64**, **.NET 10 Desktop Runtime x64**, für otr-can **Microsoft Visual C++ v14 Redistributable x64**. FFmpeg/ffprobe, GPAC/MP4Box und FFMS2/ffmsindex separat einrichten; keine Windows-Codec-Pakete erforderlich. Windows 10 ist nicht persönlich validiert. Bild, jede Tonspur und Schnittübergänge weiterhin selbst kontrollieren. QUICK AND COPY führt keine samplegenaue Tonprüfung aus; AVI bleibt experimentell.

**Cut Assistant Next 1.0.3 Build 54 wurde persönlich erfolgreich geprüft.** Insbesondere Setup in der Windows-VM: Grey’s Anatomy regulär sowie NCIS Sydney – Breathless, S02E07 nach ausdrücklich bestätigter AAC-Reparatur; Bild, Ton und Drei-Sekunden-Vorschau positiv. Die weitergehende persönliche Setup-/ZIP-/Spotlight-/Mehrspur-/Klebecenter-Abnahme von Build 53 bleibt separat zugeordnet.

[Downloads](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54) · [Release Notes](RELEASE-NOTES-1.0.3.md) · [Spotlight-Anleitung](SPOTLIGHT-README.md) · [Abnahme und Veröffentlichung](RELEASE-1.0.3-BUILD54-PUBLISHED-20261108.md). Die folgenden datierten Entwicklungsstände und alten Prüffassungen sind historische Nachweise, keine aktuelle Installationsanleitung.


## 05.11.2026 – Cut Assistant Next 1.0.3 Build 52 lokal eingefroren

Persönlich bestätigt sind der Tonspur-Dialog bei John Wick, der NCIS-Praxistest und beide John-Wick-Klebeläufe. Der Build-52-Paketsatz verwendet die geprüften Programmdateien und die aktuelle Dokumentation. [Freeze und Prüfnachweis](FREEZE-1.0.3-BUILD52.md)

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

**Abschluss des Dokumentationsauftrags:** 19 Markdown-Dateien abgeglichen, einschließlich neuer Entwicklungsnotizen 1.0.3. README, Anleitung, Status, Versionsübersicht, Testplan, Merkliste und Architektur aktualisiert; persönliche Screenshots ergänzt, historische Berichte eingeordnet. Lokale Verweisziele der bearbeiteten Dokumente ohne fehlende Dateien geprüft. Erneuter Release-Build **0 Warnungen/0 Fehler**, alle **1709 Tests bestanden**, keine übersprungen. 396 Produkt-/Test-/Versionsdateien einschließlich Buildzähler per SHA-256 gegenüber dem Beginn der reinen Dokumentationspflege unverändert. Nachweise unter `.build/docs-update-20261103/` (Buildprotokoll, TRX, Dokumentations-/Hashprüfung). Kein Commit, Push, Paketbau oder Release.

Die folgende Veröffentlichung und die datierten Einträge dokumentieren die unveränderten früheren Stände.

**01.11.2026 – CAN 1.0.2 Build 48 als stabile Latest-Version veröffentlicht.** Kontrollplayer-EOF-Absturz und Positionssprung korrigiert; 1634 Pakettests, 1362 finale DLL-Tests, 32 native/WPF-Kontrollen und persönliche Ghosts-Teil-1-/Teil-2-Abnahme. Build 47 und ältere datierte Nachweise bleiben erhalten. [Veröffentlichung](RELEASE-1.0.2-BUILD48-PUBLISHED-20261101.md), [Paketprüfung](RELEASE-1.0.2-BUILD48-RESULT.md). Die folgenden datierten Angaben bewahren ihren damaligen Stand.

## 02.11.2026 – Navy-CIS-Cutlist zugeordnet und Zahlen abgeglichen

Vom Nutzer benannte Cutlist nur gelesen: Navy CIS **S23E18 „Die Edna-Dateien“**, 25 fps, zwei Behaltebereiche, otr-can 0.1.6 vorgesehen. Geplante 2459,32 s entsprechen 61483 Bildern und bei 48000 Hz 118047360 Samples je Spur, passend zum otr-can-Protokoll. MP4Box-Aufrufenden jeweils 40 ms vor den Cutlist-Endwerten. Cutlist-Kommentar nennt vollständig entfernte Werbung und alternativ MP4Box/GPAC 26.07. [Details](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--navy-cis-cutlist-abgeglichen). Nur Dokumentation ergänzt; Cutlist unverändert.

## 02.11.2026 – Navy CIS auch mit otr-can und Tonspurwechsel bestanden

otr-can 0.1.6: zwei Behaltebereiche, 157431 eindeutige, aufsteigende Quellbildzeiten, 61483 Videopakete und je 118047360 decodierte Samples für AAC und AC-3 (Stereo/48000 Hz) laut Protokoll verifiziert; finale MP4-Prüfung und Schnitt erfolgreich abgeschlossen. Nutzer bestätigt Ton einschließlich Tonspurwechsel, Schnitt und Drei-Sekunden-Vorschau persönlich. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfumgebung fortgeführt. [Separater otr-can-Nachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--navy-cis-auch-mit-otr-can-und-tonspurwechsel-bestanden). Nur Dokumentation ergänzt.

## 02.11.2026 – Navy CIS mit MP4Box persönlich bestanden

5plus-HD-Aufnahme vom 01.11.2026: zwei MP4Box-Behaltebereiche (577,84–1861,32 s und 2605,68–3781,44 s), Zusammenfügen und Schnittstellenprüfung beider Abschnitte bis „Fertig.“. Nutzer bestätigt Schnitt, Bild, Ton und Drei-Sekunden-Vorschau. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfumgebung fortgeführt. [Praxisnachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--navy-cis-mit-mp4box-bestanden). Nur Dokumentation ergänzt.

## 02.11.2026 – Venom auch mit otr-can und Tonwechsel am Videoende bestanden

otr-can 0.1.6 schließt denselben Venom-Film mit sechs Behaltebereichen erfolgreich ab: 307482 eindeutige, aufsteigende Quellbildzeiten, 132191 Videopakete und je 253806720 decodierte Samples für Ton 1 (AAC) und Ton 2 (AC-3), beide Stereo/48000 Hz, laut Protokoll verifiziert. Nutzer bestätigt Schnitt, Bild, beide Tonspuren, Tonwechsel auch am Videoende und Drei-Sekunden-Vorschau auch hier positiv. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfumgebung fortgeführt; beide Motorwege für Venom damit bestanden. [Separater otr-can-Nachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--venom-auch-mit-otr-can-und-beiden-tonspuren-bestanden). Nur Dokumentation ergänzt.

## 02.11.2026 – Venom: beide Tonspuren und Tonwechsel am Videoende bestanden

„Venom: The Last Dance“ (4plus-HD-MP4 vom 01.11.2026), sechs MP4Box-Behaltebereiche, zwei Tonspuren, Zusammenfügen und vollständige Schnittstellenprüfung bis „Fertig.“. Nutzer bestätigt Schnitt, Bild, Ton 1 und Ton 2, Tonwechsel auch am Videoende und Drei-Sekunden-Vorschau. Setup Build 48 auf dem Arbeitsrechner aus der laufenden Prüfumgebung fortgeführt. Hinweise zu gleichen Bildzeiten und dekodierter Anfangsprüfung an Übergängen 1, 3, 4 und 5 erhalten. [Praxisnachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--venom-mit-zwei-tonspuren-und-tonwechsel-am-videoende-bestanden). Nur Dokumentation ergänzt.

## 02.11.2026 – AVI-Altfall auch mit otr-can persönlich bestanden

„A ’90s Christmas – Eine weihnachtliche Zeitreise“ nach dem MP4Box-Erfolg jetzt auch mit otr-can 0.1.6: vier Behaltebereiche, 181220 Quellbildzeiten eindeutig und aufsteigend, 119713 Videopakete und 229848960 Tonsamples verifiziert, finale MP4-Prüfung erfolgreich. MP3-Stereo einmal vollständig nach AAC-LC kodiert. Nutzer bestätigt Ton, Bild, Schnitt, Drei-Sekunden-Vorschau und Setup auf dem Arbeitsrechner; Build 48 aus der laufenden Prüfumgebung fortgeführt. Damit beide Motorwege für diesen Altfall persönlich positiv. [Getrennter otr-can-Nachweis](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--derselbe-avi-altfall-auch-mit-otr-can-bestanden). Nur Dokumentation ergänzt; bestehende Änderungen erhalten.

## 02.11.2026 – AVI-Altfall mit Setup Build 48 auf dem Arbeitsrechner bestanden

„A ’90s Christmas – Eine weihnachtliche Zeitreise“ (srtl-HQ-AVI vom 06.12.2025, H.264/MP3, 25 fps): FFmpeg-Streamcopy in eine geprüfte MP4-Arbeitsdatei, vier MP4Box-Segmente, Zusammenfügen und Schnittstellenprüfung bis „Fertig.“. Nutzer bestätigt Ton, Bild, Schnitt und 3-Sekunden-Check sowie ausdrücklich Setup / Arbeitsrechner / Build 48. Fehlende AVI-Zeitstempel laut FFmpeg als Warnbefund erhalten; kein allgemeiner AVI-Freigabenachweis. [Details im Paketbericht](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-02112026--avi-altfall-auf-dem-arbeitsrechner-positiv-geprüft). Nur Dokumentation ergänzt; vorbestehende Änderungen erhalten.

## 01.11.2026 – Build-48-Setup persönlich positiv bestätigt

Der Nutzer meldet nach der Veröffentlichung: **„setup installiert und mit der commedy-Testdatei geprüft, alles bestens :-)“**. Installation des veröffentlichten Setups und anschließende Prüfung mit der comedy-Testdatei damit persönlich positiv. Nicht auf beide zuvor geprüften Ghosts-Dateien oder weitere Installationsumgebungen ausgeweitet. [Paketbericht](RELEASE-1.0.2-BUILD48-RESULT.md#nachtrag-01112026--setup-persönlich-positiv-geprüft) und Projektstand ergänzt. Ausschließlich Dokumentation; Produktcode, Buildnummer, Release-Tag und eingefrorene Pakete unverändert.

## 31.10.2026 – Build 47 veröffentlicht, acht Uploads identisch geprüft

Nutzerauftrag Freeze/Commit/Push/Veröffentlichung abgeschlossen. Release-Commit **ae6cc93d263a6d70eb16b3102960e3d094ab38f0** und annotierter Tag **v1.0.2-build47** gepusht; stabile Latest-Veröffentlichung am **2026-10-31T16:54:06Z**, Release-ID **430061255**. Acht Uploads vor und nach Freischaltung anhand Größe/SHA-256 identisch zu den eingefrorenen lokalen Dateien. Alter Release v1.0.2/Build 41 samt acht Assets unverändert erhalten. README, zentrale Dokumentation und Abnahmestände abgeglichen; Produktcode, Pakete, Buildnummer 47 und vier lokale Produktions-Lockänderungen erhalten. Abschließender Dokumentationsnachtrag wird separat auf main gesichert. [Veröffentlichungsnachweis](RELEASE-1.0.2-BUILD47-PUBLISHED-20261031.md).

## 31.10.2026 – Build 47 zur Veröffentlichung freigegeben

Nach den dokumentierten Setup-/Portable-Funktionsläufen und aktuellen Arbeitsrechner-Praxistests beauftragt der Nutzer ausdrücklich Freeze, vollständigen Dokumentationsabgleich, Commit, Push und Veröffentlichung. Unveränderter geprüfter Build-47-Paketsatz wird unter v1.0.2-build47 veröffentlicht; v1.0.2/Build 41 bleibt erhalten. Produktcode, Buildzähler 47 und acht Paketdateien unverändert; vier vorbestehende Produktions-Lockänderungen werden nicht committed. Tatsächliche Testumfänge bleiben getrennt: Build-47-VM/Portable sowie Arbeits-PC-Praxis mit Build 46. [Release-Nachweis](RELEASE-1.0.2-BUILD47-PUBLISHED-20261031.md).

## 31.10.2026 – Brilliant Minds: dritter aktueller Arbeits-PC-Praxisfall bestanden

Nutzer benennt Brilliant-Minds-Cutlist und MP4Box-Protokoll und meldet Bild/Ton/Schnitt/Drei-Sekunden-Vorschau als „top“. Laufende Umgebung Build 46 / Setup / Arbeitsrechner fortgeführt. Cutlist: S01E11 Die andere Frau, 5plus HQ vom 30.10.2026, 25 fps, MP4Box 26.07, drei Behaltebereiche; geplante Gesamtdauer 2401,680 s, rechnerische Übergänge 867,320 und 2056,560 s, keine gemessenen Ausgabezeiten. Protokoll bestätigt drei Schnitte, Zusammenfügen und alle drei Abschnittsprüfungen mit Abschluss „Fertig.“; an Übergang 1 gleiche Bildzeit und zusätzliche Prüfung des dekodierten neuen Anfangs. Dritter positiver aktueller Praxisfall nach Rocky Horror und Doc. Nur Praxisbericht, Testplan, Projektstand, Tagebuch und Build-46-Paketbericht ergänzt; Cutlist, Code und Pakete unverändert. [Nachweis](PRAXISTESTS-20261031.md#fall-3-brilliant-minds-s01e11--die-andere-frau-5plus-hq-25-fps).

## 31.10.2026 – Doc S02E18: MP4Box-Praxischeck persönlich bestanden

Nutzer benennt Doc-Cutlist (S02E18 Orientierung, 5plus HQ vom 30.10.2026) und bestätigt Bild, Ton, Schnitt und Drei-Sekunden-Vorschau. Laufende Umgebung **Build 46 / Setup / Arbeitsrechner** gemäß letzter Nutzerangabe fortgeführt. Cutlist nur gelesen: CAN 1.0.2, 25 fps, MP4Box 26.07, zwei Behaltebereiche 584,200–1925,240 s und 2618,560–3768,720 s; geplante Gesamtdauer 2491,200 s, rechnerischer Übergang 1341,040 s. Kommentar nennt vollständig entfernte Werbung. Planwerte sind keine gemessenen MP4Box-Ausgabezeiten; separates Motorprotokoll fehlt. Nur Praxisbericht, Testplan, Projektstand, Tagebuch und Build-46-Paketbericht ergänzt; Cutlist, Code und Pakete unverändert. [Nachweis](PRAXISTESTS-20261031.md#fall-2-doc-s02e18--orientierung-5plus-hq-25-fps).

## 31.10.2026 – The Rocky Horror Picture Show: aktueller 50-fps-Praxischeck bestanden

Nach Ankündigung aktueller Praxistests benennt der Nutzer seine Rocky-Horror-Cutlist (arte HD, Aufnahme vom 30.10.2026) und bestätigt Ton, Bild, Schnitt und Drei-Sekunden-Vorschau. Cutlist lesend geprüft: CAN 1.0.2, 50 fps, 16:9, vorgesehener Motor otr-can 0.1.6, ein Behaltebereich ab 374,300 s für 5720,660 s (berechnetes Ende 6094,960 s; geplant 286033 Bilder). Kommentar nennt keine Werbung und keinen verbliebenen arte-Vorspann-Blitzer. Nutzer präzisiert anschließend ausdrücklich **Build 46, Setup auf dem Arbeitsrechner**; getrennt von Build-47-VM/Portable zugeordnet. Kein separates Motorprotokoll oder tatsächliche Ausgabebildzählung behauptet. Praxisbericht, Testplan, Projektstand, Tagebuch und Build-46-Paketbericht ergänzt; Cutlist, Code und Pakete unverändert. [Nachweis](PRAXISTESTS-20261031.md#fall-1-the-rocky-horror-picture-show-arte-hd-50-fps).

## 31.10.2026 – Build-47-Portable: Furiosa-Sperre, otr-can-QUICK und Enthusiast-Protokoll

Screenshot zeigt Furiosa-MP4Box-Teile mit Sperrhinweis; Nutzer bestätigt die Ablehnung. Neuer QUICK-Lauf vom Nutzer ausdrücklich **otr-can-Teilen** zugeordnet: AAC und AC-3 erhalten, Concat 35,6650356 s, gesamt **41,9317889 s** (Anzeige **00:00:41.93**). Codec-Framegrößen- und Audio-DTS-Warnung erhalten, Ton/Bild/Schnitt/Drei-Sekunden-Vorschau persönlich positiv. Angehängter eigener Furiosa-otr-can-AUDIO-ENTHUSIAST-Lauf mit AAC/AAC technisch vollständig erfolgreich: **387448320 Samples**, Klebestelle **01:54:18.320**, Dauer **02:14:31.840**, gesamt **326,3726217 s** (Anzeige **00:05:26.37**). Übernahme/Bereinigung jeweils erfolgreich. Persönliche Kontrolle des Enthusiast-Laufs nicht separat zugeordnet; ZIP-Endabnahme offen. Nur Portable-Bericht, Testplan, Projektstand, Tagebuch und Paketbericht ergänzt; Produktcode und Pakete unverändert. [Nachweise](VM-PORTABLE-BUILD47-20261031.md#abnahmestand).

## 31.10.2026 – Build-47-Portable in der VM: erster MP4Box-/QUICK-Fall positiv

Nutzer meldet „jetzt zip“. Screenshot zeigt John Wick Kapitel 4 Teil 1/2 MP4Box und den AUDIO-ENTHUSIAST-Sperrhinweis. QUICK mit AAC und AC-3, jeweils Deutsch/Stereo/48000 Hz, ohne Neukodierung erfolgreich. Concat **23,2481585 s**, Ausgabe-SHA-256 **4,3739011 s**, Gesamt **28,6188598 s** (Anzeige **00:00:28.61**). Ausgabeprüfung, Übernahme und Bereinigung erfolgreich; Codec-Framegrößenwarnung und Laufzeitunterschiede bleiben in der Meckerecke. Ton/Bild/Drei-Sekunden-Vorschau persönlich bestätigt. Separater erster Portable-Fall; keine ZIP-Endabnahme oder Setup-Deinstallation vorweggenommen. Nur Portable-/Setup-Bericht, Testplan, Projektstand, Tagebuch und Paketbericht ergänzt; Code und Pakete unverändert. [Portable-Nachweis](VM-PORTABLE-BUILD47-20261031.md).

## 31.10.2026 – Build-47-VM: alle drei vorgesehenen Verfahrenswege positiv gemeldet

Nach dem MP4Box-/QUICK-Fall neuer otr-can-QUICK-Lauf mit AAC und AC-3 erfolgreich in **42,7975635 s** (Anzeige **00:00:42.79**), Bild/Ton/Drei-Sekunden-Vorschau bestätigt. Meckerecke enthält Codec-Framegrößenwarnung und korrigierten Audio-DTS. Zusätzlich angehängter Furiosa-otr-can-AUDIO-ENTHUSIAST-Lauf mit AAC/AAC vollständig erfolgreich: **387448320 Samples**, Klebestelle **01:54:18.320**, Dauer **02:14:31.840**, Gesamt **337,9512008 s** (Anzeige **00:05:37.95**), Ausgabeübernahme/Bereinigung erfolgreich. Nutzer bestätigt hierfür Bild/Ton und fasst ausdrücklich zusammen: MP4Box → QUICK AND COPY; otr-can → QUICK AND COPY und AUDIO-ENTHUSIAST. Drei eigene Verarbeitungsläufe plus Dialogchecks dokumentiert; keine vollständige VM-/Portable-/Deinstallationsabnahme vorweggenommen. Nur VM-Bericht, Testplan, Projektstand, Tagebuch und Paketbericht ergänzt; Code und Pakete unverändert. [Zuordnung und Nachweise](VM-SETUP-BUILD47-20261031.md#vom-nutzer-festgehaltene-verfahrenszuordnung).

## 31.10.2026 – Build-47-VM: Sperrhinweis verschwindet beim Wechsel zu otr-can

Nutzer bestätigt „bild 2 ist die Meldung weg :-)“. Erster Screenshot: Furiosa Teil 1/2 MP4Box mit sichtbarem Sperrhinweis. Zweiter Screenshot: Furiosa Teil 1/2 otr-can, Hinweis entfernt. Aktualisierung beim Ersetzen des Dateipaars damit persönlich bestätigt. Der weiter ausgegraute AUDIO-ENTHUSIAST-Knopf ist kein Nachweis einer verbleibenden Herkunftssperre; dessen zusätzliche Tonspurauswahlen sind im Ausschnitt nicht gezeigt. Kein neuer Verarbeitungslauf oder zusätzlicher Film-/Toncheck daraus abgeleitet. Nur VM-Bericht, Testplan, Projektstand, Tagebuch und Paketbericht ergänzt; Code und Pakete unverändert. [Nachweis](VM-SETUP-BUILD47-20261031.md#zusätzlicher-dialogcheck-von-mp4box-zu-otr-can-wechseln).

## 31.10.2026 – Build-47-VM-Setup: MP4Box-Sperre und QUICK persönlich bestanden

Nutzer bestätigt „setup bei MP4Box wird Audio-Enthusiast blockiert“. Anschließender QUICK-Mehrspurlauf mit AAC und AC-3, Deutsch/Stereo/48000 Hz, ohne Neukodierung erfolgreich: Concat **22,9306532 s**, Ausgabe-SHA-256 **4,3915923 s**, Gesamt **27,8317790 s** (Anzeige **00:00:27.83**). Meckerecke erhält Codec-Framegrößenwarnung und Laufzeitunterschiede; Ausgabeprüfung, Übernahme und Bereinigung erfolgreich. Persönlicher QUICK-/Bild-/Ton-/Drei-Sekunden-Check positiv. Ein Funktionslauf und Sperrverhalten im neuen VM-Setup bestätigt; weitere VM-Fälle, Endabnahme, Deinstallation und Portable-ZIP nicht vorweggenommen. Nur Arbeitsdokumentation ergänzt; Produktcode, Buildnummer 47 und Pakete unverändert. [VM-Bericht](VM-SETUP-BUILD47-20261031.md).

## 31.10.2026 – Build 47: Setup, ZIP und Quellen vollständig geprüft

Pakete aus manifestiertem Snapshot erstellt: Basis 3aa00a138565c043b34fcb959f2c28d937f83b0b plus 17 Arbeitsänderungen, 705 manifestierte Dateien/706 Quellen-ZIP-Dateien und 250 Portable-Nutzdateien. Locked-Mode-Restore, Release-Build, 1593 Tests und Publish erfolgreich, 0 Warnungen/Fehler. Zusätzlich 934 App-/387 Medientests gegen finale Produkt-DLLs positiv; Paketdialog mit realen MP4Box-/otr-can-Dateien und zwei Größen geprüft. Setup mit Inno Setup 7 erstellt; App-Dateiversion 1.0.2.47, Motor 0.1.6 und Fähigkeiten korrekt. Bestehende Setup-Versionsressource führt nur Produktversion 1.0.2, Build im Anzeigenamen/Dateinamen und in der App; zusätzliche Dateiversionsannahme entsprechend korrigiert, ohne Paketänderung. Quellen-/ZIP-Manifeste und alle sechs Assets byteweise/SHA-256 geprüft. Acht Auslieferungsdateien und 706 Snapshot-Dateien schreibgeschützt; 376 Produkt-/Testdateien und 58 geschützte Ursprungsdateien unverändert. Vorbestehende Locks und alte Pakete erhalten; keine Git- oder Veröffentlichungsaktion. Persönlicher Dialogcheck positiv, neue Setup-/ZIP-/VM-Abnahme offen. [Paketbericht](RELEASE-1.0.2-BUILD47-RESULT.md).

## 31.10.2026 – Build-47-Dialog persönlich bestätigt, Setup/ZIP/Quellen beauftragt

Nutzer meldet „check :-)“ und beauftragt „setup, zip, src erstellen“. Screenshots zeigen beide John-Wick-Kapitel-4-MP4Box-Teile und die korrekte Sperre von AUDIO-ENTHUSIAST samt Tonspurauswahl; Hinweis auf QUICK sichtbar. QUICK-Zuordnungsbestätigung noch offen, Startknopf deshalb korrekt deaktiviert. Persönlicher Dialogcheck positiv, keine neue Paket-Endabnahme daraus abgeleitet. Paketauftrag separat als Build 47 bei unverändertem Produktcode; Build-46-Pakete und Nutzeränderungen erhalten. Kein Commit/Push/Release beauftragt. [Umfang](FREEZE-1.0.2-BUILD47-20261031.md), [Prüfbericht](RELEASE-1.0.2-BUILD47-RESULT.md).

## 31.10.2026 – Build 47: AUDIO-ENTHUSIAST für erkannte MP4Box-Filmteile gesperrt

Nutzerentscheidung umgesetzt, statt den strengen Motor für MP4Box-Zeitachsen zu erweitern: asynchrone, begrenzte GPAC-Containerkennung ohne Dateinamenraten; Dialog sperrt AUDIO-ENTHUSIAST und seine Tonspurauswahl bei mindestens einem erkannten MP4Box-Teil. Hinweis steht dauerhaft bei den Startknöpfen und verweist auf QUICK. Herkunft wird beim Tauschen/Ersetzen mitgeführt; Dienst prüft nochmals vor Medienverarbeitung. Fehlende/entfernte Kennung bleibt unbekannt, technische Prüfungen unverändert. Keine neue Produktionsabhängigkeit. Formatierung, Restore und vorgesehener vollständiger Release-Rebuild **47** ohne Warnungen/Fehler, **1593 Tests** (17 neue), native Realdatei-Erkennung und zwei Dialoggrößen positiv. Eingefrorene Build-46-Pakete und bisherige Nutzeränderungen erhalten; neue persönliche Prüfung offen. Keine Setup-/ZIP-Paketierung oder Git-/Releaseaktion. [Nachweis](MP4BOX-AUDIO-ENTHUSIAST-SPERRE-20261031.md).

## 31.10.2026 – Furiosa: weitere AUDIO-ENTHUSIAST-Ablehnung lokal eingegrenzt

Neue Screenshots benennen lokale Furiosa-MP4Box-Teile, Teil 1 mit `22_09`; blaue Meldung verlangt durchgehende 25/50 fps ab null. Beide Dateien nur per ffprobe-Metadaten untersucht: H.264/progressiv/Start null, aber nominell 25/1 bei abweichenden mittleren Bildraten. Das erklärt die Ablehnung im aktuellen Parser. AAC etwa 21,271 bzw. 14,083 ms kürzer als Bild; unterschiedliche H.264-Konfigurationshashes. Damit reicht die zuvor beschriebene Tonauffüllung allein für diesen Fall nicht aus. Eigener lokaler Nachweis getrennt von der VM und von der früheren anders benannten Teil-1-Datei; keine Byteidentität oder neue vollständige Paket-/Decoderprüfung behauptet. Filmgrößen/Änderungszeiten unverändert. Nur Diagnosebericht, Projektstand, Testplan und Tagebuch ergänzt; keine Produktkorrektur. [Befund und Nachweise](FURIOSA-MP4BOX-AUDIO-ENTHUSIAST-20261031.md).

## 31.10.2026 – AUDIO-ENTHUSIAST lehnt zwei MP4Box-Teile vor dem Start ab

Nutzer meldet nach drei erfolgreichen VM-Funktionsfällen ein Problem mit zwei MP4Box-Teilen. Screenshot zeigt die blaue Meldung „Bild und gewählte Tonspur müssen denselben vollständigen Zeitraum ab null haben; eine automatische Zeitkorrektur erfolgt nicht.“ Nachfrage bestätigt: „es passiert nichts sondern die blaue Meldung kommt“. Im Quellcode als Ablehnung der Metadaten-Vorprüfung im Auswahldialog identifiziert, vor Ausgabewahl/Dienststart. Keine fehlende QUICK-Bestätigung als Ursache des AUDIO-ENTHUSIAST-Starts. Frühere MP4Box-Messwerte mit je 40 ms kürzerem Ton passen zur strengen Laufzeitbedingung; aktuelle Dateipfade und konkrete auslösende Metadatenbedingung noch nicht nachgewiesen. Als offenen Befund dokumentiert, kein weiterer Erfolg gezählt; keine Produktänderung oder Lockerung von Prüfungen. [VM-Diagnosestand](VM-SETUP-BUILD46-20261031.md#offener-befund-zwei-mp4box-teile-mit-audio-enthusiast).

## 31.10.2026 – VM-Setup Build 46: QUICK mit einer AAC-Spur positiv

Dritter eigener Funktionsfall: John Wick Kapitel 4 Teil 1/2, jeweils Spur 1 AAC/Deutsch/Stereo/48000 Hz. Vorbereitung per Streamcopy in 4,560 und 4,426 s, Concat 14,285 s, Gesamt **28,8817387 s** (Anzeige **00:00:28.88**). Audio-DTS-Warnung (338741760 nach 338742272, durch FFmpeg auf 338742273 geändert) bleibt in der Meckerecke erhalten. Bild-/Teilesumme 9529,160000 s, Ausgabe-Ton-/Containerdauer 9529,181333 s; keine samplegenaue QUICK-Tonprüfung. Ausgabeübernahme und Bereinigung erfolgreich. Nutzer bestätigt Ton, Bild und Drei-Sekunden-Vorschau. Drei persönliche Funktionsfälle und Installation positiv, VM-Prüfrunde weiterhin laufend. Nur VM-Bericht, Testplan, Projektstand und Tagebuch ergänzt; Produktcode, Buildnummer und Pakete unverändert. [Nachweis](VM-SETUP-BUILD46-20261031.md#fall-3-quick-and-copy-mit-einer-aac-spur).

## 31.10.2026 – VM-Setup Build 46: AUDIO-ENTHUSIAST ebenfalls positiv

Zweiter Funktionsfall der laufenden VM-Setuprunde: John Wick Kapitel 4 Teil 1.mp4 und Teil 2.mp4, jeweils Spur 1 AAC/Deutsch/Stereo/48000 Hz. Bild unverändert, vollständige Tondekodierung, samplegenaue RF64-Verbindung mit Vergleich und einmalige durchgehende AAC-LC-Kodierung bei 192 kbit/s. Technische Nachprüfungen einschließlich finaler Samplezahl und sechs Sekunden um die Klebestelle erfolgreich: **457399680 Tonsamples**, Klebestelle **01:57:37.120**, Dauer **02:38:49.160**. AAC-Kodierung 228,412 s, Gesamt **354,4070075 s** (Anzeige **00:05:54.41**); Ausgabeübernahme und Bereinigung erfolgreich. Nutzer bestätigt ausdrücklich Bild, Ton und Drei-Sekunden-Vorschau. Installation und beide Klebeverfahren positiv; gesamte VM-Prüfrunde bleibt laufend. Nur Dokumentation ergänzt, Produktcode/Buildnummer/Pakete unverändert. [VM-Bericht](VM-SETUP-BUILD46-20261031.md#fall-2-audio-enthusiast-mit-john-wick-kapitel-4).

## 31.10.2026 – VM-Setup Build 46 installiert, erster QUICK-Mehrspurfall bestanden

Nutzer bestätigt Setup-Installation von 1.0.2 Build 46; Screenshot zeigt dieselbe Version. Klebecenter QUICK AND COPY mit AAC und AC-3, jeweils Deutsch/Stereo/48000 Hz, bestätigter Zuordnung und ohne entfallende Spuren erfolgreich. Zweiter Filmteil im Screenshot: John Wick Kapitel 4 Teil 2 MP4Box.mp4. Concat **25,587 s**, Ausgabe-SHA-256 **4,164 s**, gesamt **30,0369156 s** (Anzeige **00:00:30.03**). Meckerecke bewahrt Codec-Framegrößenwarnung und Laufzeitunterschiede; Ausgabeprüfung, Übernahme und Bereinigung laut Protokoll positiv. Nutzer bestätigt Ton/Bild/Schnitt/Drei-Sekunden-Vorschau und „ich teste weiter“. Installation und ein Funktionsfall persönlich bestanden; weitere VM-Fälle, Deinstallation und Portable-ZIP noch offen. Produktcode, Buildnummer 46 und eingefrorene Pakete unverändert. [VM-Bericht](VM-SETUP-BUILD46-20261031.md).

## 30.10.2026 – John Wick Kapitel 3 mit beiden Schnittmotoren persönlich bestanden

Weiterer eigener Praxisfall nach „Das Weihnachtsschloss“: Der Nutzer bestätigt „Bei beiden Schnitt, ton, Bild, 3 Sekunden Vorschau check“. HD-MP4 vom 20.10.2026, sechs Behaltebereiche. Übermitteltes otr-can-0.1.6-Protokoll: 352507 eindeutige, aufsteigende Bildzeiten, 183126 verifizierte Videopakete, AAC und AC-3 jeweils Stereo/48000 Hz mit je 351601920 verifizierten decodierten Samples und kontinuierlichen rohen PTS; finale MP4 einschließlich aller Bild-/Tonpakete, PTS/DTS, Padding und Decoderkonfigurationen verifiziert. Angehängtes MP4Box-Protokoll: sechs Abschnitte geschnitten/zusammengefügt, anschließende Schnittstellenprüfung aller Abschnitte mit „Fertig.“ abgeschlossen; an Übergang 2 und 3 zusätzliche Prüfung des dekodierten neuen Anfangs bei gleicher Bildzeit. CAN-Buildnummer und Installationsvariante bleiben offen; keine gesonderte persönliche Hörbewertung je Tonspur behauptet. Nur die drei Dokumentationsdateien ergänzt. [Testergebnis](TESTPLAN.md#weiterer-fall-john-wick--kapitel-3).

## 30.10.2026 – OTR-CAN- und MP4Box-Schnitt persönlich bestanden

Der Nutzer bestätigt Bild, Ton, Schnittübergänge und Drei-Sekunden-Vorschau für beide Schnittmotoren ausdrücklich als erfolgreich und beauftragt die Aufnahme als Testergebnis. OTR-CAN-Referenz: „Das Weihnachtsschloss“, HQ-MP4 vom 29.10.2026, Motor 0.1.6, fünf Behaltebereiche, 134128 geprüfte Videopakete und 257525760 geprüfte Tonsamples (AAC, Stereo, 48000 Hz). Finale MP4 laut Protokoll einschließlich Bild-/Tonpaketen, PTS/DTS, Padding und Decoderkonfigurationen verifiziert. Für MP4Box liegt die persönliche Bestätigung vor; ein separates Protokoll wurde nicht übermittelt. CAN-Buildnummer und Setup-/Portable-/VM-Zuordnung bleiben offen. Nur Dokumentation; keine neue Paketabnahme oder Veröffentlichungsfreigabe daraus abgeleitet. [Testergebnis](TESTPLAN.md#persönliche-schnittprüfung-am-30102026).

Dokumentationsänderung geprüft: Restore erfolgreich, Release-Build mit unveränderter Buildnummer 46 ohne Warnungen/Fehler, alle **1576 Tests** bestanden (200 Core, 72 Cutlists, 375 Media, 929 App; keine übersprungen). Erste eingeschränkte Prüfaufrufe scheiterten an Windows-Zugriffsrechten; Wiederholung mit den nötigen Rechten erfolgreich. Formatprüfung mit `git diff --check` fehlerfrei; nur die drei Dokumentationsdateien geändert, vorhandene lokale Produktions-Lockänderungen erhalten. Eingefrorene Auslieferungspakete unverändert.

## 29.10.2026 – Build 46: Commit und Push abgeschlossen, Veröffentlichung gesperrt

Geprüften und eingefrorenen Build-46-Stand mit **f60e480d12bc87263d1c3f28ef05ddba502c57ec** committet und nach origin/main gepusht. Remote-Hash stimmt überein. Abschließender Dokumentationsnachtrag ergänzt den Git-Nachweis; keine Änderung der 373 Produkt-/Testdateien, Pakete oder Buildnummer. Vier vorbestehende Produktions-Lockänderungen unverändert außerhalb des Commits. Keine Tags, Assets oder Releases erstellt; Veröffentlichung ausschließlich nach erneuter Ansage. [Paketbericht](RELEASE-1.0.2-BUILD46-RESULT.md).

## 29.10.2026 – Build-46-Paketsatz vollständig geprüft und schreibgeschützt

Setup, Portable und Quellen ausschließlich aus manifestiertem Snapshot erstellt: 697 Quelldateien/698 Quellen-ZIP-Dateien, 250 Portable-Dateien. 1576 Pakettests plus 1304 Tests gegen finale DLLs, 27 native QUICK-/21 Enthusiast-Fälle, neun bytegleiche Neukodierungsausgaben und vier Hinweisfälle sowie Menü-/Dialog-/Playerprüfungen positiv. Datei-/Motorversion 1.0.2.46/0.1.6 bestätigt; Quellen, Lizenzen und Prüfsummen vorhanden. Acht Auslieferungsdateien und 698 Snapshot-Dateien schreibgeschützt; alle 373 Produkt-/Testdateien und 50 geschützten Ursprungsdateien unverändert. Persönliche Entwicklungsfälle positiv; neue Setup-/Portable-/VM-Abnahme separat offen. Commit/Push folgen gemäß Auftrag; Veröffentlichung erst nach neuer Ansage. [Paketbericht](RELEASE-1.0.2-BUILD46-RESULT.md).

## 29.10.2026 – Build 46 eingefroren, Paketierung und Git-Abgleich beauftragt

Nach zwei persönlichen positiven MP4Box-Mehrspurläufen Auftrag zum Freeze, Dokumentationsabgleich, Setup/Portable/Quellen und anschließend Commit/Push. Produktlogik und Buildzähler 46 unverändert gesichert; Motor 0.1.6, libmpv 0.41.0. Vier vorbestehende Produktions-Locks erhalten und ausgeschlossen, frühere Pakete gesichert. Veröffentlichung erst nach erneuter Ansage. [Paketprüfung](RELEASE-1.0.2-BUILD46-RESULT.md).

## 29.10.2026 – Build 46: John Wick aus neuen MP4Box-Teilen persönlich positiv

Nach Neuerzeugung beider Teile mit MP4Box QUICK AND COPY mit AAC und AC-3 gemeinsam erfolgreich. Concat 12,190 s, Dateiidentität 3,973 s, insgesamt **16,440 s** (Anzeige 16,43 s). Ausgabe **John Wick Kapitel 4 MP4Box - zusammengefügt.mp4**, berechneter Übergang 01:57:34.480, Ausgabedauer 02:38:46.397. Nutzer bestätigt Ton/Bild/Übergang/Klebestelle/Drei-Sekunden-Vorschau. Warnungen und Laufzeitunterschiede in der Meckerecke, Ausgabeprüfung und Bereinigung erfolgreich. Eigenständiger zweiter persönlicher MP4Box-Mehrspurfall nach Furiosa; ältere John-Wick-AAC-Referenz bleibt getrennt. Nur Dokumentation, Code/Build 46/Pakete unverändert; keine Git- oder Releaseaktion. [Nachtrag](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md#john-wick-neue-mp4box-teile-mit-beiden-tonspuren-persönlich-bestätigt).

## 29.10.2026 – Build 46: eigener QUICK-Mehrspurlauf persönlich positiv

Nutzer bestätigt Bild, Ton, Klebestelle und Drei-Sekunden-Vorschau. Protokoll: AAC und AC-3 gemeinsam per Streamcopy, Concat 16,779 s, Dateiidentität 6,129 s, gesamt **23,740 s**; Ausgabeprüfung, Übernahme und Bereinigung erfolgreich. Meckerecke enthält Werkzeugwarnung sowie Bildraten-/H.264-/Laufzeithinweise, ohne den Erfolg zu blockieren. Zweimal identisches Protokoll zählt als ein Lauf. Keine gesonderte Hörbewertung jeder Spur oder pauschale Paketabnahme behauptet. Nur Dokumentation, Code/Buildzähler 46/Pakete unverändert; kein Commit/Push/Release. [Praxisnachtrag](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md#persönlicher-build-46-praxislauf-bestätigt).

## 29.10.2026 – Build 46: QUICK klebt, Meckerecke protokolliert

Nach verbindlicher Nutzerkorrektur pragmatisches FFmpeg concat/Streamcopy umgesetzt: bestätigte kompatible Mehrspurzuordnung erhalten, keine Vollton-/Vollvideo-/Paketprüfung im QUICK-Produktweg. Vorhandene Zeitstempel-/H.264-/Laufzeithinweise und sämtliche Werkzeugwarnungen in eigenem Abschnitt „Meckerecke – technische Hinweise“; Warnungen allein führen nicht zum Abbruch. Echte Prozess-/Lese-/Zuordnungsfehler und Originalschutz bleiben. AUDIO-ENTHUSIAST, RF64 und strenge Prüfungen bytegleich zur gesicherten Basis. Build 46 mit 0 Warnungen/Fehlern, 1576 Tests, 27 nativen QUICK-Fällen und 21 bisherigen Fällen positiv; neun Enthusiast-Ausgaben bytegleich zu Build 45. Furiosa MP4Box mit AAC+AC-3 in 20,28 s Produktgesamtzeit, otr-can in 19,58 s, John Wick nur AAC in 21,93 s. Eigener Nutzerlauf anschließend in 23,74 s persönlich positiv bestätigt; siehe Nachtrag oben. Keine Pakete, Commits, Pushes oder Releases. Frühere Rücksprache-Sperre durch neuen Auftrag aufgehoben; historische Diagnose bleibt. [Nachweis](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md).

## 29.10.2026 – MUCH MORE QUICK AND COPY: Referenzprüfung verlangt Rücksprache

Vollständigen Entwicklungsauftrag eingelesen, Git-/Quell-/Paketstand gesichert und manuellen Furiosa-MP4Box-Film technisch geprüft. 201566 Video-NAL-Folgen und wirksame SPS/PPS sowie 377950 AAC-/251960 AC-3-Nutzpakete erhalten; vollständige Decodierung durchgeführt. Zwei Konflikte: Decoder-Präsentationszeit bei etwa 37:40 um 397/48000 s rückläufig, bereits in Quelle vorhanden; AAC-Ausgabe +4093 Samples / 85,271 ms gegenüber getrennten Quellen, oberhalb bisheriger 3072-Sample-/80-ms-Grenze. Gemäß Auftragsabschnitt 9 vor Produktänderungen Rücksprache erforderlich. Keine Implementierung, keine neue Buildnummer; Code, Locks, Motor und eingefrorene Pakete unverändert. [Messungen und nächster Prüfpunkt](KLEBECENTER-MP4BOX-REFERENZPRUEFUNG-20261029.md).

## 29.10.2026 – Furiosa-MP4Box-Ablehnung konkret nachgestellt

Lokale Eingabepfade aus Nutzerscreenshot mit finalen unveränderten Build-45-DLLs geprüft. Beide MP4Box-Dateien an Bildvorprüfung abgewiesen; vollständige Paketzeiten zeigen neun bzw. drei Abweichungen vom 40-ms-Raster. Zusätzliche Unterschiede bei Audio-/Video-Endzeiten und H.264-Decoderkonfigurationen. otr-can-Vergleichsdateien bestehen die Vorprüfung und haben exaktes Raster. Kein allgemeiner MP4Box-Ausschluss oder Beweis fehlender Bilder. VM-otr-can-QUICK für Furiosa auf Bild/Ton/Übergang persönlich positiv, AAC und AC-3 erhalten. Produktcode und eingefrorene Pakete unverändert; ausschließlich Diagnose und Dokumentation. [Befund und Grenzen](KLEBECENTER-MP4BOX-FURIOSA-DIAGNOSE-20261029.md).

## 29.10.2026 – Build 45 vollständig paketiert und eingefroren

Setup, Portable, exakte CAN-Quellen, passende Motor-/libmpv-Quellen und Prüfsummen aus manifestiertem Snapshot erstellt. Produktcode und Zähler 45 bei Paketierung unverändert. 1552 Pakettests, zusätzlich 1280 Tests gegen finale DLLs, 28 QUICK-/21 AUDIO-ENTHUSIAST-Nativfälle und vier native Hinweisfälle bestanden; Menü/Dialog und echte AAC-/AC-3-Umschaltung geprüft. 690 manifestierte Quelldateien, 691 Quellen-ZIP-Dateien und 250 Portable-Dateien vollständig verglichen. Acht Auslieferungsdateien plus 691 Snapshot-Dateien schreibgeschützt eingefroren. Neue persönliche Paketabnahme offen, bisherige zehn Build-44-Setup-Fälle und neuer Hinweis separat bestätigt. Motor 0.1.6; kein Commit, Push oder Release. [Freeze und Prüfsummen](RELEASE-1.0.2-BUILD45-RESULT.md).

## 29.10.2026 – Build-45-Hinweis persönlich bestätigt, Freeze und Pakete beauftragt

Nutzer bestätigt den klareren Tonspurhinweis anhand des Build-45-Screenshots und beauftragt Setup/ZIP/Quellen sowie Einfrieren des aktuellen Stands. Produktquellen bei Paketierung unverändert, Dateiversion 1.0.2.45 und Motor 0.1.6. Neue Pakete separat; zehn Build-44-Setup-Funktionstests ersetzen keine neue Paketabnahme. Keine neue Git-/Veröffentlichungsfreigabe. [Freeze](FREEZE-1.0.2-BUILD45-20261029.md).

## 29.10.2026 – John Wick AUDIO-ENTHUSIAST persönlich positiv

Bild, Ton und Übergang bestätigt; technische Prüfung 457399680 Samples, Klebestelle 01:57:37.120, Dauer 02:38:49.160, Verarbeitungszeit 00:05:30.21. Zwei bytegleiche Anhänge als einen weiteren Lauf gezählt: zehn positive Setup-Funktionsfälle auf dem Arbeitsrechner, John Wick mit beiden Klebeverfahren. Nutzer kündigt Wechsel zu Build 45 an; lokale Entwicklungs-EXE vorhanden, Setup/ZIP weiterhin Build 44. Keine neue Code-/Paket-/Git-Aktion oder vollständige Paketabnahme. [Nachweis](KLEBECENTER-TONSPURHINWEIS-20261029.md#john-wick--audio-enthusiast-persönlich-bestätigt).

## 29.10.2026 – Build-44-Setup: John Wick QUICK auf Ton und Übergang positiv

Auf dem Arbeitsrechner John Wick Kapitel 4 mit gemeinsamer AAC-Spur erfolgreich zusammengefügt. 446682 unveränderte AAC-Pakete, 457401216 Ausgabesamples gegenüber Referenz 457399680, erklärte +1536 Samples / 32 ms; Laufzeit 00:01:20.34. Nutzer bestätigt Ton und Übergang. Zwei bytegleiche Anhänge zählen als ein Lauf: acht HD-Schnittfälle plus dieser Klebecenter-Fall ergeben neun positive Setup-Funktionstests. Keine zusätzliche Furiosa-/Bild-/Gesamtabnahme behauptet. Nur Dokumentation; laufende Setup-Prüfrunde und Pakete Build 44 bleiben erhalten. [Nachweis](KLEBECENTER-TONSPURHINWEIS-20261029.md#john-wick--quick-and-copy-persönlich-bestätigt).

## 29.10.2026 – Build 45: Tonspurpaar-Hinweis ergänzt

Auf Nutzerwunsch Checkbox „Dieses Tonspurpaar übernehmen (nur bei übereinstimmendem Tonformat)“ mit Textumbruch; zusätzlicher Hinweis auf einmalige Zuordnung und Abwahl nicht benötigter Paare. Nur JoinDialog.xaml geändert, beide Medienverfahren/Schutzregeln unverändert. Release 0 Warnungen/Fehler, 1552 Tests und vier native WPF-Fälle (John Wick/Furiosa, 680/900 DIP) positiv, sichtbaren Text geprüft. Acht HD-Setup-Schnittfälle auf dem Arbeitsrechner persönlich positiv; laufender Klebecenter-Test noch ohne Gesamtabschluss. Build-44-Pakete unverändert, keine neue Paketierung oder Git-/Releaseaktion. [Nachweis](KLEBECENTER-TONSPURHINWEIS-20261029.md).

## 29.10.2026 – Build-44-Pakete erstellt und technisch geprüft

Nach persönlicher Menü-Abnahme separater Setup-/Portable-/Quellensatz aus manifestiertem Snapshot erstellt. Dateiversion 1.0.2.44, unverändert otr-can 0.1.6 und libmpv 0.41.0. 1552 Pakettests, zusätzlich 1280 Tests gegen finale DLLs sowie 28 QUICK-/21 AUDIO-ENTHUSIAST-Nativfälle bestanden. Kompiliertes Menü mit genau einem Zusammenfügen-Eintrag, Dialogbestätigung und echte AAC-/AC-3-Playerumschaltung geprüft. 687 Quellmanifest-/688 Quellen-ZIP-Dateien und 250 Portable-Dateien vollständig geprüft; passende Drittquellen und Prüfsummen dabei. Alte Pakete, Locks, Produktquellen und Zähler 44 unverändert. Neue persönliche Setup-/Portable-/VM-Abnahme offen; keine Veröffentlichung oder Git-Aktion. [Paketbericht](RELEASE-1.0.2-BUILD44-RESULT.md).

## 29.10.2026 – Build-44-Menü persönlich bestätigt, Pakete beauftragt

Nutzer bestätigt die Menüvereinfachung mit „tip top gecheckt“ und beauftragt Setup, ZIP, Quellen und weitere passende Pakete. Herstellung separat als Build 44; beide Klebeverfahren und Motor otr-can 0.1.6 unverändert. Neue Paketabnahme gesondert offen; keine Veröffentlichung oder Git-Aktion. [Paketumfang](FREEZE-1.0.2-BUILD44-20261029.md).

## 29.10.2026 – Build 44: Klebecenter-Menü vereinfacht

Auf Nutzerwunsch nur den Eintrag **Tonspur für Filmteile auswählen …** aus MainWindow.xaml entfernt. Tonspurwahl direkt im Zusammenfügen-Dialog bleibt, eigenständiger Kopierdienst unverändert für eine mögliche spätere Werkzeugrubrik erhalten. Martins Werbebildervorschau und Untertitelanzeige auf der Merkliste; noch keine Umsetzung dieser Werkzeuge. Release-Rebuild **0 Warnungen/0 Fehler**, **1552/1552 Tests**, keine übersprungen. Menüstruktur und vollständige Unverändertheit aller übrigen Produkt-/Testquellen, acht ursprünglicher Lockdateien und 24 Auslieferungsdateien der Builds 40/41/43 geprüft. Erste Wiederherstellung im Locked Mode wegen vorbestehender Test-Locks für win-x64 abgelehnt; anschließend isolierter Restore erfolgreich, Original-Locks unverändert. Zähler 43 → 44 nur nach erfolgreichem Build. Vorhandene Build-43-Pakete unverändert; kein Setup-/ZIP-Neubau, Commit, Push oder Release. Persönliche Prüfung des neuen Menüs offen. [Vormerkung](SETUP-MERKLISTE.md), [Bedienung](NUTZERANLEITUNG.md).

## 28.10.2026 – Build-43-Pakete erstellt und technisch geprüft

Setup, Portable und Quellen nach Nutzerauftrag aus eigenem manifestierten Snapshot erstellt, unverändert otr-can 0.1.6 / libmpv 0.41.0. 1552 Pakettests und zusätzlich 1280 Tests gegen finale DLLs positiv; 28 QUICK- und 21 bisherige native Fälle sowie Paketdialog und echte Tonspurumschaltung bestanden. 685 Quellenmanifest-Dateien, 686 Quellen-ZIP-Dateien und 250 Portable-Dateien vollständig abgeglichen. Motor-/libmpv-Quellen und Prüfsummen dabei. Nutzer-Locks, Code und Zähler 43 erhalten; alte Pakete unverändert. Persönliche neue Setup-/Portable-/VM-Abnahme offen. Keine Veröffentlichung oder Git-Aktion. [Paketbericht](RELEASE-1.0.2-BUILD43-RESULT.md).

## 28.10.2026 – Build 43: QUICK AND COPY mit bestätigter Mehrspurzuordnung

Zwei bewusst gewählte Verfahren umgesetzt. QUICK AND COPY erhält kompatible AAC-/AC-3-Paare ohne Neukodierung und zeigt eng nachgewiesene Tonabweichungen; Zuordnung und entfallende Spuren müssen bestätigt werden. AUDIO-ENTHUSIAST und eigenständiger Tonspurkopiedienst bytegleich zur Build-42-Basis; Einzelkopie zusätzlich wieder im Menü. Tonspurwahl im Kontrollplayer mit echten libmpv-IDs. 1552 Tests, 28 native QUICK-Fälle, 21 alte native Fälle und neun bytegleiche Neukodierungsausgaben positiv. Echte finale Referenzen: John Wick nur AAC; Furiosa AAC und AC-3 gemeinsam. John-Wick-Gesamtvergleich unter gleichen Grenzen: 309,11 s Neukodierung / 87,15 s QUICK; Furiosa QUICK zweispurig 138,36 s. Persönliche neue Bild-/Hörabnahme offen. Keine Pakete/Commit/Push/Veröffentlichung, Motor 0.1.6 und bestehende Locks unverändert. [Umsetzung und Grenzen](KLEBECENTER-QUICK-COPY-20261028.md).

## 28.10.2026 – Klebecenter: Phasenzeiten und direkte RF64-Zusammensetzung

Nach Freigabe zuerst den unveränderten Ablauf instrumentiert, dann joined.pcm samt zusätzlicher RF64-Kopie ersetzt. Vollständiger Header-/Samplezahl-/Payload-Readback bleibt erhalten. Entwicklungsbuild 42 ohne Warnungen/Fehler; 1505 Tests positiv, 21 native Fälle je Variante plus zwei Zusatzläufe. Neun erfolgreiche MP4s byteidentisch. 4,3-GB-PCM-Test: Median 14,19 → 11,54 s, 18,7 % weniger für diesen Schritt, 8,6 GB weniger I/O; RF64 über 4 GiB byteidentisch. Keine Gesamtfilm-Beschleunigung daraus abgeleitet. Motor 0.1.6 und Veröffentlichung Build 41 unverändert; keine Pakete/Commit/Push/Veröffentlichung. [Nachweis](KLEBECENTER-PHASENZEITEN-RF64-20261028.md).


## 27.10.2026 – CAN 1.0.2 Build 41 veröffentlicht

Nach ausdrücklicher Freigabe Commit/Push und Veröffentlichung abgeschlossen. **[v1.0.2 / Latest](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.2)**, Release-Commit **6f4c3dc**. Alle acht Uploadgrößen und GitHub-SHA-256-Prüfsummen entsprechen den unveränderten geprüften Assets. Motor **otr-can 0.1.6** direkt und im ZIP geprüft. README, Anleitung und Klebecenter-Hinweise aktualisiert, Überinstallationspfad erklärt. Vier Nutzer-Lockänderungen erhalten und nicht committed. [Veröffentlichungsnachweis](RELEASE-1.0.2-PUBLISHED-20261027.md).


## 27.10.2026 – CAN 1.0.2 Build 41 zur Veröffentlichung freigegeben

Nutzer beauftragt Commit, Push und Veröffentlichung sowie aktuelle README/Dokumentation und Klebecenter-Anleitung. Geprüfter Motor unverändert otr-can 0.1.6; Überinstallationen müssen den gespeicherten Motorpfad auf die mitgelieferte tools/otr-can/otr_can.exe setzen. Setup-Abnahme auf dem Arbeitsrechner einschließlich Bereinigung positiv. Eingefrorene, persönlich geprüfte Build-41-Pakete bleiben unverändert; aktuelle Arbeitsdokumente ergänzen die Veröffentlichungsfreigabe. Vier vorbestehende lokale Produktions-Lockänderungen bleiben außerhalb des Commits. Veröffentlichung wird nach erfolgreichem Upload gesondert nachgewiesen.


## 27.10.2026 – Build-41-Setup auf Arbeitsrechner persönlich bestätigt

John Wick im Setup auf dem Arbeitsrechner geprüft: temporäre Datei weg, Bild, Ton, Schnitt, Drei-Sekunden-Vorschau und Klebecenter positiv. Damit ist die Erfolgsbereinigung persönlich im Setup bestätigt. Keine neue ZIP-/VM- oder persönliche Fehler-/Abbruchprüfung daraus abgeleitet. Nur Arbeitsdokumentation ergänzt; Code, eingefrorene Pakete, Prüfsummen und Zähler 41 unverändert, keine Veröffentlichung. [Prüfstand](KLEBECENTER-BEREINIGUNG-20261027.md).


## 27.10.2026 – Klebecenter-Bereinigung als Build 41

Beauftragte Korrektur umgesetzt: nach Erfolg Arbeitsordner entfernen, bei Fehler/Abbruch Diagnose behalten; fremde oder gesperrte Inhalte erhalten und melden. Release-Build ohne Warnungen/Fehler, 1489 Entwicklungstests positiv. Neue Pakete erstellt: 1489 Pakettests, zusätzlich 1217 Tests gegen finale DLLs und 21 native Klebecenter-Fälle positiv. Endgültiger Paketsatz samt Quellen/Prüfsummen geprüft und schreibgeschützt. Persönliche Prüfung der neuen Bereinigung noch offen; keine Veröffentlichung. [Nachweis](KLEBECENTER-BEREINIGUNG-20261027.md).


## 27.10.2026 – VM-Portable: Klebecenter positiv, ZIP-Prüfung abgeschlossen

Furiosa AAC/AAC mit unverändertem Bild verbunden: 387448320 Tonsamples, Klebestelle 01:54:18.320, Dauer 02:14:31.840. Technische Abschlussprüfungen erfolgreich. Nutzer bestätigt Bild, Ton, Klebestelle und Drei-Sekunden-Vorschau sowie ausdrücklich „damit zip check“. Drei Portable-Fälle persönlich positiv; ZIP-Prüfrunde abgeschlossen. Erfolgs-Protokollbereinigung bleibt vorgemerkt. Keine Code-/Paket-/Zähleränderung oder Veröffentlichung. [Portable-Bericht](VM-PORTABLE-BUILD40-20261027.md).


## 27.10.2026 – VM-Portable: Teufelsbrigade AVI mit otr-can positiv

Zweiter Portable-Fall persönlich bestätigt: Bild, Ton, Schnitt und Drei-Sekunden-Vorschau. Sechs Abschnitte; 182574 Videopakete und 350542080 Tonsamples geprüft, MP3 einmal als AAC-LC kodiert. Finale Paket-/Zeitprüfung bestanden. AVI-Vorbereitungshinweise zu fehlenden ursprünglichen Videozeitstempeln im Bericht erhalten. Zwei Portable-Fälle dokumentiert, Gesamtabschluss weiterhin offen. Nur Dokumentation; Code, Pakete und Buildzähler unverändert. [Portable-Bericht](VM-PORTABLE-BUILD40-20261027.md).


## 27.10.2026 – Portable-ZIP in der VM: erster MP4Box-Fall positiv

Nach Setup-Deinstallation Wechsel zur ZIP-Prüfung. Grey’s Anatomy – Durchs Feuer mit MP4Box in drei Abschnitten geschnitten, alle Abschnittsprüfungen abgeschlossen, „Fertig.“. Bild/Ton/Schnitt/Drei-Sekunden-Vorschau persönlich bestätigt. Erster Portable-Fall getrennt von neun Setup-Funktionstests erfasst; noch kein ZIP-Gesamtabschluss. Nur Dokumentation, Code/Pakete/Zähler unverändert. [Portable-Bericht](VM-PORTABLE-BUILD40-20261027.md).


## 27.10.2026 – VM-Deinstallation bestätigt, Diagnoseordner als Rest beobachtet

Nutzer meldet „deinstallation check“. Im Filmordner bleibt .can-join-1c228393a3cc469488f215ef90f82288/protocol.txt. Quellcodeprüfung bestätigt die bewusste Protokollaufbewahrung auch nach Erfolg; große Zwischenfilme/PCM-Dateien werden bereinigt. Deinstaller löscht keine solchen Filmordner. Als Verbesserung vorgemerkt: Erfolgs-Protokollordner bereinigen, Fehlerdiagnose erhalten; noch nicht umgesetzt. Keine Nutzerdateien gelöscht, keine Code-/Paket-/Zähleränderung. Portable-Abnahme offen. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: Klebecenter persönlich positiv

Neunter Funktionsfall: beide in der VM geschnittenen Furiosa-Teile mit AAC-Spur 1 (Deutsch/Stereo/48000 Hz) verbunden. Vollständige technische Prüfung erfolgreich, 387448320 Tonsamples, 02:14:31.840 Dauer, Klebestelle 01:54:18.320, Vorlauf 01:54:15.320. Nutzer bestätigt Bild/Ton/Klebestelle/Drei-Sekunden-Vorschau. Damit acht Schnittfälle plus Klebecenter in der VM positiv. Gesamtabschluss, Portable und Deinstallation nicht vorweggenommen. Nur Dokumentation, keine Code-/Paket-/Zähleränderung. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: Furiosa Teil 2 auch mit otr-can positiv

Achter Schnittfall: 165004 Quellframes, zwei Behalteabschnitte, 30338 Videopakete; AAC und AC-3 je mit 58248960 Samples bei 48000 Hz technisch verifiziert. Finaler MP4-Paket-/Zeit-/Padding-/Konfigurationsvergleich erfolgreich. Nutzer bestätigt Bild/Schnitt/Ton/Drei-Sekunden-Vorschau und testet weiter. Teufelsbrigade, Grey’s Anatomy und beide Furiosa-Teile damit jeweils mit beiden Motoren positiv. Noch kein daraus abgeleiteter VM-Klebecenter-/Portable-/Deinstallationsabschluss. Nur Dokumentation, Code/Pakete/Zähler unverändert. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: Furiosa Teil 2 mit MP4Box positiv

Siebter VM-Fall: Furiosa Teil 2 HD direkt mit MP4Box in zwei Abschnitten geschnitten und zusammengefügt, beide Abschnittsprüfungen abgeschlossen, „Fertig.“. Nutzer bestätigt Bild/Schnitt/Ton/Drei-Sekunden-Vorschau und ausdrücklich weiteres Testen. Kein daraus abgeleiteter otr-can-Teil-2-/Klebecenter-VM-Test; Prüfrunde bleibt laufend. Nur Dokumentation, Code/Pakete/Zähler unverändert. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: Furiosa HD auch mit otr-can positiv

Sechster VM-Fall: 307470 Furiosa-Quellframes indexiert, fünf Abschnitte, 171458 Videopakete geprüft; AAC- und AC-3-Stereospur je mit 329199360 Samples bei 48000 Hz und kontinuierlicher Rohzeitachse verifiziert. Finaler MP4-Paket-/Zeit-/Padding-/Konfigurationsvergleich erfolgreich. Nutzer bestätigt Bild/Schnitt/Ton/Drei-Sekunden-Vorschau und testet weiter. Damit AVI, HQ-MP4 und HD je mit beiden Motoren positiv. Nur Dokumentation; weitere VM-Prüfung offen. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: Furiosa HD mit MP4Box positiv

Fünfter VM-Fall: Furiosa Teil 1 HD mit MP4Box, fünf Abschnitte geschnitten und zusammengefügt, alle Abschnittsprüfungen abgeschlossen. Am ersten Übergang Meldung zur begrenzten Zuordnung geringfügig überlappender Bildzeiten; Abschluss „Fertig.“. Nutzer bestätigt Bild/Ton/Schnitt/Drei-Sekunden-Vorschau und testet weiter. Keine vollständige VM-Endabnahme, keine Code-/Paket-/Zähleränderung. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: vierter Motor-/Formatfall positiv

Grey’s Anatomy MP4 auch mit otr-can 0.1.6 erfolgreich: 119927 Quellframes, drei Behalteabschnitte, 60651 Videopakete und 116449920 Tonsamples bei 48000 Hz verifiziert; abschließende MP4-Prüfung erfolgreich. Nutzer bestätigt Ton/Schnitt/Bild/Drei-Sekunden-Vorschau und testet weiter. Damit AVI und MP4 je mit MP4Box und otr-can positiv, Prüfrunde insgesamt weiter laufend. Nur Dokumentation, keine Code-/Paket-/Zähleränderung. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: Grey’s Anatomy MP4 mit MP4Box positiv

Dritter VM-Fall: Greys_Anatomy_-_Die_jungen_Aerzte__Durchs_Feuer_26.09.30_20-15_sixx_55_TVOON_DE.HQ.mp4 direkt mit MP4Box in drei Abschnitten geschnitten und zusammengefügt; alle Abschnittsprüfungen abgeschlossen, „Fertig.“. Nutzer bestätigt Ton/Bild/Schnitt/Drei-Sekunden-Vorschau und testet weiter. Prüfrunde nicht pauschal abgeschlossen; Code/Pakete/Zähler unverändert. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: auch otr-can-AVI-/MP3-Weg positiv

Die Teufelsbrigade AVI mit otr-can 0.1.6 nach verlustfreier MP4-Vorbereitung geschnitten. 263694 Quellframes indexiert, sechs Keeps, 182574 Videopakete sowie 350542080 Tonsamples verifiziert; MP3 einmal nach AAC-LC/Stereo/48000 Hz/192 kbit/s kodiert. Nutzer bestätigt Ton/Bild/Schnitt/Drei-Sekunden-Vorschau und „test weiter“. VM-Prüfrunde bleibt laufend; keine vollständige Portable-/Deinstallationsabnahme. Nur Dokumentation, keine Code-/Paket-/Zähleränderung. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – VM-Setup: erster AVI-/MP4Box-Fall positiv, Prüfung läuft

Die Teufelsbrigade als klassische H.264-/MP3-AVI verlustfrei in MP4-Arbeitsdatei vorbereitet; 263694 übernommene Bilder und erfolgreiche Paket-/Stream-/Zeitprüfung. MP4Box schneidet sechs Abschnitte, prüft sie und endet mit „Fertig.“. Nutzer bestätigt Ton, Schnitt, Bild und Drei-Sekunden-Vorschau; „teste weiter“. Kein neuer otr-can-Fall oder vollständige VM-/Portable-/Deinstallationsabnahme daraus abgeleitet. Originalzeitstempelwarnungen bleiben im Nachweis erhalten. Nur Praxisdokumentation geändert. [VM-Bericht](VM-SETUP-BUILD40-20261027.md).


## 27.10.2026 – Furiosa: beide otr-can-Schnitte und Klebecenter positiv

**Zusätzliche Nutzerbestätigung: „und kein absturz“** – der gemeldete vollständige Praxislauf verlief ohne Absturz. Kein daraus abgeleiteter Nachweis einer behobenen früheren Freeze-Ursache.

Nutzer bestätigt nach Wechsel zu Setup Build 40 beide Furiosa-Teile mit otr-can geschnitten, anschließend im Klebecenter mit AAC-Spur 1 je Teil verbunden, alle Prüfstellen kontrolliert. Vollständiges Erfolgsprotokoll: 387448320 Samples, 02:14:31.840 Gesamtdauer, 01:54:18.320 Klebestelle, Vorlauf 01:54:15.320. Arbeits-PC-Funktionslauf der Setup-Prüfrunde positiv; keine zusätzliche VM-/Portable-/Deinstallationsabnahme und keine behauptete Behebung der ungeklärten Freeze-Ursache. Nur Dokumentation, keine Paket-/Code-/Zähleränderung. [Praxisbericht](FURIOSA-KLEBECENTER-PRAXIS-20261027.md).


## 27.10.2026 – Dokumentation auf Build 40 abgeglichen

Aktuelle Zuordnung: **CAN 1.0.2 Build 40, otr-can 0.1.6, libmpv 0.41.0**. Eigene AC-3/AAC- und AAC/AAC-Klebecenter-Läufe mit Bild/Ton/Übergang positiv bestätigt. Screenshot bestätigt den korrigierten Build-40-Setuphinweis, vollständige neue Setup-/Portable-/VM-Abnahme offen. Architektur, Anforderungen, Bedienung, Merkliste, Testplan, Release Notes, Berichte und READMEs abgeglichen. Frühere Einzelkopie und datierte Entwicklungsstände als Historie erkennbar. [Versionsübersicht](VERSIONEN.md).

Nur Arbeitsdokumentation geändert. Kein neuer Build/Testlauf, keine Paketänderung, kein Zählerwechsel, kein Commit/Push oder Release. Vorhandene Build-40-Nachweise unverändert; Links, Versionskonsistenz und geschützte Dateien werden gesondert geprüft. Die nachfolgenden datierten Einträge beschreiben ihre jeweiligen damaligen Stände.


## 27.10.2026 – Build 40: Voraussetzungstext berichtigt und Paketabgleich ergänzt

Neue Setup-/Portable-/Quellpakete getrennt von Build 39. Infotext korrekt 0.1.6; tatsächlicher Motor bereits zuvor 0.1.6. 1485 Pakettests und zusätzlich 1213 Tests gegen finale Produkt-DLLs bestanden, Release ohne Warnungen/Fehler. 361 Anwendungs-/Testquellen bytegleich zu Build 39; dessen 31 native Nachweise nicht erneut ausgeführt. 660 Manifest-Quelldateien, 661 Quellen-ZIP-Dateien und 250 Portable-Dateien geprüft. Frühere Pakete/Lockänderungen erhalten, Zähler nach Erfolg 39 → 40. Neue persönliche Paketabnahme offen; keine Veröffentlichung oder Commit/Push. [Paketbericht](RELEASE-1.0.2-BUILD40-RESULT.md).


## 27.10.2026 – Voraussetzungstext korrigiert, Build 40 in Vorbereitung

Der Nutzer entdeckt im Setuphinweis die veraltete Angabe „otr-can 0.1.5“. Die tatsächlich beigelegte Build-39-EXE meldet **otr_can 0.1.6**; der Motor war bereits korrekt. Korrigiert wurde **installer/HINWEIS-DOTNET-UND-WERKZEUGE.txt** auf 0.1.6. **tools/package-release.ps1** prüft nun zusätzlich, dass die im Installer/Portable-Hinweis genannte Version zur erwarteten und danach tatsächlich geprüften Motorversion passt. Keine Laufzeit-/Klebecenter-/Motoränderung. Neue Pakete als Build 40 getrennt von Build 39; keine Veröffentlichung oder automatischer Commit/Push.


## 27.10.2026 – CAN 1.0.2 Build 39 paketiert und eingefroren

Setup, Portable, exakte CAN-Quellen, unveränderte Motor-/libmpv-Quellen, Relink und Prüfsummen getrennt von Build 38 erstellt. 1485/1485 Pakettests, zusätzlich 925 App-/288 Medientests gegen finale Produkt-DLLs sowie 21 native Klebecenter- und zehn bisherige native Notfall-/Kopiefälle bestanden. Release ohne Warnungen/Fehler; 658 Manifest-Quelldateien, 659 Quellen-ZIP-Dateien und 250 Portable-Dateien vollständig geprüft. Appversion 1.0.2.39. Alte Pakete und vier Lockänderungen erhalten; Zähler erst nach Erfolg 38 → 39. Eigener John-Wick-Klebecenter-Lauf mit AC-3/AAC und Bild/Ton/Übergang persönlich bestätigt. Neue Setup-/Portable-/VM-Abnahme offen. Keine Veröffentlichung oder Commit/Push. [Paketbericht](RELEASE-1.0.2-BUILD39-RESULT.md).


## 27.10.2026 – Klebecenter persönlich bestätigt, Build 39 zur Paketierung beauftragt

Eigener vollständiger Klebecenter-Lauf mit John Wick Kapitel 4: Teil 1 Spur 2 AC-3, Teil 2 Spur 1 AAC; jeweils Deutsch/Stereo/48000 Hz. Erfolgsprotokoll, Prüfdialog und kopierte Abschlussinformationen mit 457399680 Samples, 02:38:49.160 Gesamtdauer und 01:57:37.120 Klebestelle. Anschließend „Alles super check“ und Auftrag für Setup, ZIP und weitere Quellenpakete. Herstellung als neuer Build 39 getrennt von Build 38; keine Veröffentlichung oder automatischer Commit/Push. Neue Installer-/Portable-/VM-Abnahme bleibt gesondert offen. [Paketumfang](FREEZE-1.0.2-BUILD39-20261027.md).


## 27.10.2026 – Klebecenter integriert, persönliche Abnahme offen

Neues Menü **Klebecenter** ersetzt **Tonspuren** im Entwicklungsstand. Auswahl zweier bereits geschnittener MP4-Dateien und ihrer Reihenfolge, anschließend Tonspur je Teil direkt im selben Dialog; keine zusätzliche Einzelkopie erforderlich. Geprüfte Verarbeitung mit unverändertem Video, samplegenau verbundenem PCM und einmaligem durchgehendem AAC-LC-Encoding. Vorhandener Kontrollplayer mit tatsächlicher Klebestelle und drei Sekunden Vorlauf.

**1485/1485 Tests**, Release **0 Warnungen/0 Fehler**, 21 native Klebecenter-Fälle und zehn bisherige native Notfall-/Tonspurkopiefälle bestanden; Dialog gerendert und Auswahl/Tausch geprüft. John Wick direkt aus dem zweispurigen Teil 1 mit expliziter AAC-Spur technisch erfolgreich: 238229 Videopakete, 457399680 Tonsamples, Gesamtdauer 02:38:49.160, Klebestelle 01:57:37.120. Persönliche Prüfung dieser neuen Ausgabe offen. Bestehende Pakete/Buildzähler 38, Motor 0.1.6 und vier Lockänderungen erhalten; keine neue Paketierung, kein Commit/Push oder Release. [Details und erste Grenzen](KLEBECENTER-20261027.md).

Die nachfolgenden datierten Angaben beschreiben ihre jeweiligen damaligen Paket-/Entwicklungsstände.

## 26.10.2026 – AAC-Notfallweg, manuelle Tonspurkopie und bestätigter Klebe-Referenzfall

Nach AC-3-Decoderfehler bei John Wick Kapitel 4 Teil 2 einen ausdrücklich bestätigten AAC-Notfallweg in CAN integriert und als Build 37 paketiert. Der Nutzer bestätigt den vollständigen realen Rückfrage-/Prüf-/Schnittablauf. Keine Reparatur der defekten AC-3-Spur und keine Übernahme des nicht bestandenen separaten AC-3-Versuchs.

Build 38 ergänzt **Tonspuren → Tonspur für Filmteile auswählen …**: zusätzliche vollständig geprüfte Kopie ohne Neukodierung und ohne Anwenden der Schnittliste. Der Nutzer bestätigt den realen manuellen Ablauf mit Teil 1 durch Erfolgsprotokoll und Abschlussmeldung. Paketstand: 1446 Tests, zusätzlich 925 App-/249 Medientests gegen finale DLLs, zehn native Fälle; Release ohne Warnungen/Fehler. Neue Portable-/VM-/Deinstallationsfälle und persönliche Fehlerfallprüfungen bleiben offen.

Anschließend beide vorbereiteten Teile separat mit FFmpeg zu **John Wick Kapitel 4 mit Audio Korrektur.mp4** zusammengefügt. Bild unverändert, Ton samplegenau vorbereitet und einmal durchgehend als AAC-LC/Stereo/48000 Hz/192 kbit/s kodiert. 238229 Videopakete, 457399680 Tonsamples, kontinuierliche Audiozeitstempel und Übergangsdecode geprüft. Individuelles AAC-Padding und ein vor der Ausgabe korrigierter Bildzeitversatz dokumentiert. Der Nutzer bestätigt den sauberen Übergang.

Arbeitsdokumentation auf den aktuellen Stand gebracht; ältere Prüfstände als historisch kenntlich gemacht. Nur Dokumentation geändert, kein neuer Produktbuild oder Release; bestehende Pakete und Prüfsummen erhalten. Klebecenter für den 27.10.2026 vorgemerkt: Teile auswählen, Reihenfolge und Tonspuren abstimmen, zusammenfügen und prüfen. Die CAN-Integration des Zusammenfügens ist noch offen.

[Aktueller Stand](AKTUELLER-STAND.md), [Paketbericht Build 38](RELEASE-1.0.2-BUILD38-RESULT.md), [Klebecenter-Referenz](JOHN-WICK-4-KLEBECENTER-REFERENZ-20261026.md).

## 25.10.2026 – Build 36: Cutlist-Motorzuordnung und Paketierung

Build 36 ergänzt die sichtbare Motorwahl beim Erzeugen einer Cutlist und die korrekten otr-can-Angaben. Setup, Portable und Quellen technisch geprüft: 1416 Pakettests und 898 zusätzliche App-Tests gegen finale Paketbibliotheken. Nutzerbestätigung zu Setup und lokal geladener/neu erzeugter Peppermint-Cutlist liegt vor; neue VM-/Portable-Fälle sind daraus nicht abgeleitet. [Paketbericht](RELEASE-1.0.2-BUILD36-RESULT.md).

## 22.10.2026 – Build-35-Pakete aus eingefrorenem Quellcommit fertig

Setup und Portable für **1.0.2 · Build 35** aus **c9e6ebf1368a47211bc0ca22243d6e6138e20959** erstellt, unverändert otr-can 0.1.6/libmpv 0.41.0. Vollständiger Paketbuild/Publish ohne Warnungen/Fehler; **1411 Pakettests**, 40 isolierte Tests, 893 App-Tests gegen finale Paketbibliotheken, elf Motor-Paketprüfungen und drei native kleine synthetische Übergangsprüfungen bestanden. 250 Portable-Dateien, 623 Quellen-ZIP-Dateien und alle Nutzpaket-Prüfsummen geprüft. 146 erfasste Alt-/Lock-/Einstellungsdateien erhalten; Buildzähler erst danach auf 35 übernommen.

Paketbericht und persönliche Prüfübergabe ergänzt. Kein neuer Großdateilauf, keine Installationsänderung. Neue Setup-/VM-/Portable-Abnahme bleibt offen. Commit/Push vom Nutzer beauftragt; **Veröffentlichung erst ab Sonntag, 25.10.2026, nach ausdrücklicher Freigabe**. Keine Uploads, automatischen Termine oder Release-Tags. [Paketnachweis](RELEASE-1.0.2-BUILD35-RESULT.md).
## 22.10.2026 – Geprüften Stand für 1.0.2 Build 35 eingefroren

Auf ausdrücklichen Nutzerauftrag Funktions-Freeze, neue Pakete, Commit und Push vorbereiten. Versionskennung 1.0.2; Build 35 erst nach erfolgreichem Paketbuild übernehmen. Bestehende Pakete und vier lokale Produktions-Lockänderungen erhalten. Release Notes und Freeze-Unterlagen ergänzt. Veröffentlichung frühestens **25.10.2026**, zusätzlich ausdrücklich freizugeben; keine automatische Veröffentlichung oder Tag-Erstellung. [Freeze und Umfang](FREEZE-1.0.2-20261022.md).

## 22.10.2026 – Zwei zusätzliche otr-can-Wiederholungen mit Furiosa erfolgreich gemeldet

Nutzer bestätigt **„2 weiter otr-can läufe mit mad mxx check bei allen parametern“**. Zwei zusätzliche persönliche Erfolge für Bild, Ton, Schnitt und Drei-Sekunden-Vorlauf ergänzt. Aktuelle Serie damit drei positiv gemeldete Läufe, davon einer mit vollständigem Abschlussprotokoll; keine neuen Einzelprotokolle für die Wiederholungen. Keine ungeprüfte Übernahme von Paket-/Samplezahlen oder Annahme einer identischen CAN-Sitzung.

Praxisbericht, Freeze-Nachtrag, Status und Tagebuch ergänzt; keine Code-/Werkzeugänderung, kein eigener Medienlauf oder neuer Build/Test. Buildnummer 34 und Release-Status erhalten; Freeze-Ursache weiterhin offen. [Prüfumfang](OTR-CAN-FURIOSA-PRAXIS-20261022.md#zwei-weitere-positive-nutzerläufe-am-22102026).

## 22.10.2026 – Furiosa mit otr-can: persönlicher Erfolg und vollständiges Abschlussprotokoll

Nutzer meldet **„Bild, Ton, schnitt, 3 sekunden check“** nach Furiosa-Schnitt mit **otr-can 0.1.6**. Fünf Framebereiche ergeben rechnerisch **171458 Bilder / 6858,320 s** und **329199360 Samples je 48-kHz-Spur**. Das Protokoll bestätigt genau diese Video-/Audiozahlen, beide Stereo-Spuren AAC/AC3 sowie finale native MP4-/CAN-Prüfungen. Beginn 583,200 s; letzter geschützter Freeze-Auftrag ab 579,960 s bleibt getrennt, Ursache weiterhin offen.

Eigenen Praxisbericht und datierten Freeze-Nachtrag erstellt, Status/Tagebuch ergänzt. Kein eigener Schnitt, keine Ressourcenmessung oder Code-/Werkzeugänderung, kein neuer Build/Test. Buildnummer 34, bestehende Nachweise und Release-Status erhalten. [Prüfbericht](OTR-CAN-FURIOSA-PRAXIS-20261022.md).

## 22.10.2026 – Fire Country HQ: Schnitt, Bild, Ton und Sprung bestätigt

Nutzerrückmeldung **„Schnitt, Bild, Ton, 3 Sekunden Sprung check“** zur MP4Box-Ausgabe **Fire Country – Todesfalle, S3E14** (HQ, 3plus, Aufnahme 21.10.2026). Das Protokoll zeigt drei Segmente, gleiche Bildzeiten mit dekodierter Anfangsprüfung an beiden inneren Übergängen und **„Fertig.“** Weiterer persönlich erfolgreicher Praxisfall für den bestehenden Prüfweg, diesmal HQ; kein zusätzliches Überlappungsmuster protokolliert.

Integrationsbericht, Status und Tagebuch ergänzt. Kein Code-/Build-/Testlauf; vorhandene Testnachweise, Buildnummer 34 und Release-Status unverändert. [Prüfumfang](MP4BOX-UEBERGANGSINTEGRATION-20261022.md#weiterer-praxisfall-fire-country--todesfalle-s3e14).

## 22.10.2026 – S.W.A.T. mit otr-can: Bild, Ton, Vorlauf und Schnitt bestätigt

Der Nutzer übermittelt das erfolgreiche CAN-Protokoll für **S.W.A.T. – Der Schatz der Santa Clara** mit **otr-can 0.1.6** und bestätigt **„Bild, ton, 3-sekunden check, schnitt check“**. Drei Behalteabschnitte ergeben rechnerisch 59632 Bilder beziehungsweise 2385,280 s; Motorprüfung mit **59632 Videopaketen** und **114493440 dekodierten Audiosamples bei 48 kHz** stimmt dazu. Finale native MP4-Prüfung und CAN-Ausgabeprüfung abgeschlossen. Keine zusätzliche vollständige Videodekodierung aus der optionalen Standardmeldung abgeleitet.

Eigener Praxisbericht, Status und Tagebuch ergänzt; kein weiterer Film-/Motorlauf, keine Codeänderung oder erneuter Build/Test. Bestehende Testnachweise, Buildnummer 34 und Release-Status unverändert. Vorherige MP4Box-Bestätigung bleibt mit ihrem eigenen Prüfumfang dokumentiert; Systemfreeze-Ursache weiterhin offen. [Prüfbericht](OTR-CAN-SWAT-PRAXIS-20261022.md).

## 22.10.2026 – S.W.A.T.: Schnitt, Ton und Vorlauf persönlich bestätigt

Nutzerrückmeldung **„Schnitt, Ton, 3 Sekunden check“** zur MP4Box-Ausgabe **S.W.A.T. – Der Schatz der Santa Clara** (HD, 3plus, Aufnahme 21.10.2026). Mitgeliefertes Protokoll: drei Segmente, gleiche Bildzeit am zweiten Übergang mit dekodierter Anfangsprüfung, alle Abschnitte geprüft, **„Fertig.“** Weiterer erfolgreicher Praxisfall des bestehenden Prüfwegs nach der Integration; keine neue kleine Überlappung gemeldet. Eine zusätzliche ausdrückliche Bildabnahme wurde nicht genannt.

Integrationsbericht, Status und Tagebuch ergänzt; kein Code-/Build-/Testlauf. Vorhandener technischer Nachweis unverändert **1411/1411 Solution-Tests, 40/40 isolierte Tests, vier von vier native Furiosa-Prüfungen**. Buildnummer 34 und Release-Status erhalten. [Praxisfall](MP4BOX-UEBERGANGSINTEGRATION-20261022.md#weiterer-praxisfall-swat--der-schatz-der-santa-clara).

## 22.10.2026 – Persönliche Abnahme der integrierten MP4Box-Kontrolle

Nach eigenem Furiosa-Schnitt bestätigt der Nutzer **„Bild, Ton, Schnitt, 3 Sekunden check“**. Das mitgelieferte Protokoll enthält fünf Segmente, die neue Überlappungszuordnung am ersten Übergang und den Abschluss **„Fertig.“** Persönliche Prüfung im regulären CAN damit im gemeldeten Umfang erfolgreich dokumentiert; keine zusätzliche vollständige Bildzählung oder Einzeltonspurmessung unterstellt.

Reiner Dokumentationsnachtrag in Integrationsbericht, Status und Tagebuch. Kein neuer Code-/Build-/Testlauf; Nachweis unverändert **1411/1411 Solution-Tests, 40/40 isolierte Tests, vier von vier native Prüfungen**. Buildnummer 34 und Release-Status erhalten. Bekannter Bildankerbefund sowie frühere Systemhänger bleiben offen. [Abnahme im Integrationsbericht](MP4BOX-UEBERGANGSINTEGRATION-20261022.md#persönliche-prüfung-im-regulären-can-am-22102026).

## 22.10.2026 – Begrenzte Übergangszuordnung im regulären MP4Box-Schnitt umgesetzt

Nach dem Folgeauftrag die analysierte H.264-Überlappung eng begrenzt unterstützt: komplette geordnete Pakethashes, streng aufsteigende DTS, passendes Teilintervall der Paketdauern und fünf unmittelbar bestätigte Decoderanker. Ergebnisvertrag um `Located` ergänzt; Ausgabeidentität bleibt Pflicht. Regulärer MP4Box-Service, Abschlussmodell und Kontrollstatus verwenden die zugeordneten Ausgabezeiten mit transparentem Hinweis. Vorhandene Rückfälle und Negativtests bleiben erhalten.

**1411/1411 Solution-Tests und 40/40 isolierte Tests**, Release-Build ohne Warnungen/Fehler; betroffene Quellen formatiert und geprüft. Zusätzlicher echter Furiosa-Schnitt über den App-Service und vier native Prüfungen des tatsächlichen Ergebnisses erfolgreich. Der bekannte erste alte Bildanker bleibt unbeobachtet, keine neue persönliche Ton-/Bildabnahme unterstellt. Vier geprüfte Produktbibliotheken entsprechen dem finalen Build per Hash. Acht Lockdateien und Buildzähler 34 unverändert, kein Versionswechsel, keine Paketierung/Veröffentlichung. Frühere Systemhänger bleiben ungeklärt. [Integrationsbericht](MP4BOX-UEBERGANGSINTEGRATION-20261022.md).

## 22.10.2026 – Persönliche Furiosa-Prüfung im separaten Kontrollplayer erfolgreich

Nutzerrückmeldung **„Schnitt, Bild, Ton und 3 Sekunden check“** nach dem angebotenen Vier-Übergangs-Prüflauf. Persönliche Schnitt-/Bild-/Ton-/Vorlaufprüfung damit positiv bestätigt. Der technische Befund zur letzten alten Referenz am ersten Übergang bleibt bestehen; keine weitere Bildzählung, Einzeltonspur- oder Synchronitätsmessung unterstellt.

Reiner Dokumentationsnachtrag in Prüfbericht, Status und Tagebuch, kein neuer Build/Testlauf. Bisheriger Nachweis unverändert **40/40 Prototyptests, 1385/1385 Regressionstests**, Release ohne Warnungen/Fehler. Keine Produktintegration oder Releasefreigabe; Build 34 bleibt Draft und die Systemfreeze-Ursache offen. [Persönliche Abnahme im dokumentierten Umfang](MP4BOX-LIBMPV-KONTROLLE-20261022.md#persönliche-prüfung-am-22102026).

## 22.10.2026 – Separaten libmpv-Prüfplayer für die Furiosa-Diagnose vorbereitet

Nach ausdrücklichem Auftrag aktuelle CAN-Kontrollquellen in separatem Werkzeug wiederverwendet. Alle vier Diagnosekandidaten mit echten libmpv-Kontexten geprüft: exakte Drei-Sekunden-Seek-Aufträge, fortgesetzte Wiedergabe über den Übergang und pixelgleiche neue Originalbilder im lokalen Schrittfenster. Die letzte alte Referenz am ersten Übergang wurde dabei nicht beobachtet und bleibt als Einschränkung dokumentiert. Keine allgemeine Freigabe überlappender Zeitachsen.

**40/40 Prototyptests und 1385/1385 vorhandene Regressionstests**, vollständiger Release-Build ohne Warnungen/Fehler, acht Lockdateien und Buildzähler unverändert. Die zunächst folgende persönliche Vorlauf-/Tonkontrolle ist inzwischen im oben genannten Umfang positiv bestätigt. Keine Änderung am produktiven Schnitt-/Playercode, keine neuen Filmschnitte, keine Paketierung oder Releasefreigabe. [Prüfbericht und Grenzen](MP4BOX-LIBMPV-KONTROLLE-20261022.md).

## 22.10.2026 – MP4Box-Übergangsdiagnose als separater Prototyp

Auf Freigabe einen eigenständigen .NET-10-Diagnoseprototyp mit Tests erstellt; Original, vorhandene fertige MP4Box-Datei und Cutlist werden ausschließlich gelesen. Vollständige Furiosa-Zuordnung von **171218 Paketen**, einschließlich 109 anhand beider Nachbaranker aufgelöster Wiederholungen. Erster Übergang zeigt auch in der Decoderfolge einen Rücksprung der PTS um **8,270833 ms**. Planabweichungen aller vier Ausgabeanfänge erklären die ungenauen Drei-Sekunden-Sprünge. Kein pauschaler Zeitabzug und keine Aufhebung der produktiven Überlappungsprüfung.

**29/29 neue Prototyptests, 1385/1385 vorhandene Tests**, Release ohne Warnungen/Fehler. Buildnummer 34 und bestehende Nutzeränderungen bleiben erhalten. Keine neuen Schnitte, Motor-/Playeränderung, Paketierung, Commit-/Push-/Tag-Erstellung oder Releasefreigabe. Die drei früheren Systemhänger bleiben offen; positive Tests vom 21.10. sind getrennte persönliche Anwenderbefunde. Als nächster kleiner Schritt ist ein isolierter libmpv-Bildvergleich der Diagnosekandidaten vorgesehen. [Bericht und Prüfgrenzen](MP4BOX-UEBERGANGSDIAGNOSE-20261022.md).

## 18.10.2026 – CAN 1.0.0 als erste stabile Latest-Version veröffentlicht

**Cut Assistant Next 1.0.0 · Build 32** auf ausdrücklichen Nutzerauftrag **öffentlich und stabil als Latest** veröffentlicht, kein Entwurf/keine Vorabversion. Annotierter Tag **v1.0.0** am tatsächlich gebauten Quellcommit **3e2ac03dfe4a701ecbc95c80cc06ff2527309b9f**, Motor otr-can 0.1.5 unverändert. Persönliche Produktiv-/VM-Setup-/Deinstallations-/Portable-Abnahme vor Veröffentlichung im jeweils gemeldeten Umfang dokumentiert.

**Alle sieben Uploads vor/nach Freigabe** über Namen, Bytezahl und SHA-256-Digest geprüft; Release Notes, Quellpin und Latest-Status bestätigt. Acht frühere öffentliche Releases, bestehende Tags und 70 ältere lokale Release-Dateien unverändert. Neue Pakete identisch zum eingefrorenen abgenommenen Satz. Acht lokale Lockdateien und Buildzähler 32 erhalten, vier bestehende Produktions-Lockänderungen ausgeschlossen. Kein neuer Build/Versionswechsel/Neuverpacken, Paketnachweis weiterhin **1347/1347 Tests**, Release ohne Warnungen/Fehler. [Stabiles Release](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.0), [Veröffentlichungsnachweis](RELEASE-PUBLICATION-1.0.0.md).

## 18.10.2026 – Stabile Veröffentlichung CAN 1.0.0 ausdrücklich freigegeben

Nach persönlich abgeschlossener Setup-/Deinstallations-/Portable-Abnahme in der VM beauftragt der Nutzer ausdrücklich **Veröffentlichung**. Die seit dem letzten Push ergänzten persönlichen Prüfungen werden gesichert. Veröffentlichung unveränderter sieben Dateien aus `artifacts/release-1.0.0-build32` als **stabile Version 1.0.0 · Build 32**, keine Vorabversion, als Latest vorgesehen. Annotierter Tag **v1.0.0** muss auf den tatsächlich gebauten Quellcommit **3e2ac03dfe4a701ecbc95c80cc06ff2527309b9f** zeigen.

Vor Freigabe im Entwurf vollständiger Abgleich aller GitHub-Assetnamen, Größen und SHA-256-Digests; anschließend erneut öffentlich prüfen. Bestehende RC-Releases/Tags/Archive bleiben erhalten. Vier vorbestehende Produktions-Lockänderungen bleiben außerhalb des Commits; kein Versions-/Buildwechsel, Neuverpacken oder neuer Motor. Technischer Paketnachweis unverändert 1347/1347 Tests, Release ohne Warnungen/Fehler; kein erneuter Build für den Veröffentlichungsschritt. [Veröffentlichungsnachweis](RELEASE-PUBLICATION-1.0.0.md).

## 18.10.2026 – Portable/ZIP in der VM persönlich erfolgreich; Paketabnahme abgeschlossen

Nach erfolgreichem VM-Setup und Deinstallation bestätigt der Nutzer jetzt **Portable/ZIP**: **Umstellen auf einen anderen otr-can-Pfad check**; **MP4 mit MP4Box und otr-can check, Bild und Ton check, Halbierungssprung check**; **AVI mit MP4Box und otr-can check**. Damit sind die vorgesehenen persönlichen **Setup-/Deinstallations-/Portable-Praxistests in der VM** für **CAN 1.0.0 · Build 32** gemeldet.

Die persönliche Bild-/Tonbestätigung steht im neuen Bericht unter MP4; keine zusätzliche getrennte AVI-Bild-/Ton- oder Schutzsperrenprüfung für Portable daraus abgeleitet. Die entsprechenden AVI-Prüfungen des Setup-Laufs bleiben separat dokumentiert. Bekannte AVI-/MP4Box-Grenzen bleiben transparent erhalten.

Abnahmestand in README, Anleitung, Release-/Freeze-Unterlagen und Übergabe geschlossen. Nur Repository-Dokumentation geändert; eingefrorene Pakete samt beigelegten Dokumenten, Quellpin, Code, acht Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf; Paketnachweis weiterhin **1347/1347 Tests**, Release ohne Warnungen/Fehler. **Tag und stabile Veröffentlichung bleiben gesondert freizugeben.** [Paket-/Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 18.10.2026 – VM-Setup und Deinstallation persönlich erfolgreich; Portable folgt

Der Nutzer meldet die **VM-Setup-Prüfung** für **CAN 1.0.0 · Build 32**: **Darstellungswechsel check**; bei **AVI MP4Box und otr-can check, Bild und Ton check, Frame-Lupe geblockt check, Halbierungssprung geblockt check**. Bei **MP4 „Frame Lupe doppel check“**; erfolgreiche Schnittprotokolle mit beiden Motoren liegen vor. **Deinstallation: check. Jetzt kommt ZIP** – Portable ist angekündigt und noch nicht persönlich abgenommen.

AVI-Fall **Die Teufelsbrigade**, sechs Behalteabschnitte: beide Motoren erfolgreich; otr-can 0.1.5 nach einmaliger Indexierung von 263694 Frames mit **182574** geprüften Videopaketen und **350542080** geprüften Audiosamples bei 48 kHz, MP3 → AAC-LC Stereo 192 kbit/s. Die FFmpeg-Vorbereitung enthält weiterhin Zeitstempelwarnungen; diese bleiben transparent dokumentiert. MP4-Fall **Grey’s Anatomy – Durchs Feuer**, drei Behalteabschnitte: MP4Box fertig, otr-can mit **60651** geprüften Videopaketen und **116449920** geprüften Stereo-AAC-Samples, Endmux erfolgreich. Keine zusätzliche aufgeschlüsselte persönliche MP4-Bild-/Tonabnahme aus der reinen Logausgabe abgeleitet.

**VM-Setup und Deinstallation sind damit persönlich bestätigt. Portable/ZIP bleibt offen.** Abnahmestand in README, Anleitung, Release-/Freeze-Unterlagen und VM-Übergabe aktualisiert. Nur Dokumentation geändert; eingefrorene Pakete, Code, Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf; technischer Paketnachweis weiterhin 1347/1347 Tests und Release ohne Warnungen/Fehler. Tag und Veröffentlichung bleiben gesondert freizugeben. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 18.10.2026 – Toxic Folge 6: Keyframe-Grenzen sowie Bild und Ton beider Ausgaben geprüft

**Toxic Folge 6 S1E6 (HQ, Aufnahme 17.10.2026)**: Zwei MP4Box-Läufe mit je einem Behalteabschnitt und Abschluss **„Fertig.“**. Zuerst **`-splitx 653.02:3449.48`**, anschließend **`-splitx 653.82:3446.74`**. Der Nutzer bestätigt **„Anfang und Ende auf Key-Frames gesetzt :-)“**. Die zweite Anforderung beginnt 0,800 s später und endet 2,740 s früher; angeforderte Behaltedauer **2792,920 s = 00:46:32.920**, keine gemessene Ausgabedauer.

Keyframe-Auswahl an beiden Grenzen und technischer Abschluss beider Läufe dokumentiert. Anschließend bestätigt der Nutzer ausdrücklich **„Bild und Ton in beiden Fällen check :-)“**: Bild und Ton beider MP4Box-Ausgaben persönlich positiv geprüft. Ein otr-can-Ergebnis für Folge 6 wurde hier nicht mitgeliefert. Keine zusätzliche technische Keyframe-/IDR-Diagnose durchgeführt. Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Code, Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf; Paketnachweis weiterhin 1347/1347 Tests. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 18.10.2026 – Toxic Folge 5: MP4Box mit Lupe korrigiert, gewählte Ausgabe blitzfrei

**Toxic Folge 5 S1E5 (HQ, Aufnahme 17.10.2026)**: MP4Box zunächst mit Werbeblitzer am Anfang. Der Nutzer setzt den Vorspannbeginn anschließend mit der **Frame-Lupe auf Keyframe 28.258** und bestätigt das neue MP4Box-Ergebnis als **werbeblitzerfrei**. Er wählt ausdrücklich diesen MP4Box-Schnitt, da laut seiner Bewertung nur der Vorspann betroffen ist. **otr-can in beiden Varianten persönlich in Ordnung**. Das nachgereichte positive MP4Box-Ergebnis beruht auf der persönlichen Rückmeldung; der gezeigte MP4Box-Aufruf `565.18:3042.58` belegt nicht den exakten Aufruf nach der Korrektur.

Vorliegendes OTR-Protokoll: eine Indexierung, **209972** gültige Quellframes, Behalteabschnitt **565.180–3042.600 s**, **123871** verifizierte Videopakete; Stereo-AAC, 48 kHz, **118916160** verifizierte dekodierte Samples. Abschließende MP4-Prüfung erfolgreich. Konsistente Sollausgabe **2477,420 s = 00:41:17.420**. Ein technischer OTR-Lauf protokolliert; die zweite Variante ist persönlich bestätigt. Keine allgemeine MP4Box-/Keyframe-Garantie daraus abgeleitet.

Nur Abnahmedokumentation und Benutzerhinweis ergänzt; Programm/Motoren, eingefrorene Pakete, Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf, Paketnachweis weiterhin 1347/1347 Tests. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 18.10.2026 – Toxic Folge 4: MP4Box-Anfangsblitzer, otr-can am Anfang blitzfrei

**Toxic Folge 4 S1E4 (HQ, Aufnahme 17.10.2026)**: MP4Box beendet den einzelnen Behalteabschnitt **`-splitx 570.12:3202.3`** mit „Fertig.“; persönliche Rückmeldung **„Werbeblitzer am Anfang“**. Der otr-can-0.1.5-Lauf endet samt abschließender MP4-Prüfung erfolgreich; der Nutzer bestätigt **„Keine Blitzer am Anfang“**.

OTR-Protokoll: eine Indexierung, **223494** gültige Quellframes, ein Behalteabschnitt **570.120–3202.320 s**, **131610** verifizierte Videopakete; Stereo-AAC, 48 kHz, **126345600** verifizierte dekodierte Samples. Konsistente Sollausgabe **2632,200 s = 00:43:52.200**. OTR-Endzeit 0,020 s später als die MP4Box-Anforderung; kein vollständig identischer A/B-Plan behauptet. Die persönliche Qualitätsbestätigung bezieht sich ausdrücklich auf den Anfang.

Weitere persönliche MP4Box-Präzisionsgrenze dokumentiert; keine zusätzliche Bild-/Paketdiagnose durchgeführt. Nur Abnahmedokumentation und Benutzerhinweis ergänzt; eingefrorene Pakete, Code, Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf; Paketnachweis weiterhin 1347/1347 Tests. VM-/Portable-/Deinstallationsabnahme bleibt gesondert. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Heutige Praxistestrunde beendet; Commit und Push freigegeben

Der Nutzer beendet die heutige Testrunde und beauftragt ausdrücklich **Commit und Push**. Gesichert werden der vorbereitete 1.0-Quellstand sowie die persönlichen Abnahmen: Produktiv-Setup, Drag & Drop, beide Ansichten und problemloser Wechsel, Halbierungssuche, Frame-Lupe, Schutzdialog und die dokumentierten Filmtests. Der Doc-Zwischenstand mit unfertiger Cutlist ist aufgelöst; die fertige Cutlist läuft mit beiden Motoren persönlich problemlos. Bekannte Radical-/Toxic-Folge-1-MP4Box-Befunde bleiben dokumentiert.

Paketquellpin bleibt **3e2ac03dfe4a701ecbc95c80cc06ff2527309b9f**, **1.0.0 · Build 32**, otr-can 0.1.5. Eingefrorene Archive/Prüfsummen, Buildzähler und acht lokale Lockdateien erhalten; vier vorbestehende Produktions-Lockänderungen ausdrücklich außerhalb des Commits. Abschließender Git-Ausführungsnachweis lokal unter `.build/commit-push-20261017`. Kein neuer Build/Testlauf für die reine Abnahmedokumentation; bestehender Paketnachweis **1347/1347 Tests**, Release ohne Warnungen/Fehler. **Neue VM-/Setup-/Deinstallations-/Portable-Abnahme sowie Tag und Veröffentlichung bleiben gesonderte Schritte.**

## 17.10.2026 – Brilliant Minds mit drei Abschnitten und beiden Motoren persönlich erfolgreich

**Brilliant Minds (HQ, Aufnahme 16.10.2026)**: MP4Box schneidet drei Abschnitte und fügt sie erfolgreich zusammen. Persönlich bestätigt **„ohne blitzer“**. Der anschließende otr-can-0.1.5-Lauf ist vollständig erfolgreich; Rückmeldung **„auc alle prima“** als positive Gesamtbewertung dokumentiert.

OTR-Protokoll: eine Indexierung, **179998** gültige Quellframes, **60103** verifizierte Videopakete; eine Stereo-AAC-Spur, 48 kHz, **115397760** verifizierte dekodierte Samples. Abschließende MP4-Prüfung erfolgreich. Konsistente Sollausgabe **2404,120 s = 00:40:04.120**. OTR-Endzeiten jeweils 0,040 s später als die MP4Box-Anforderungen; kein vollständig identischer A/B-Plan behauptet.

Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Code, Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf; technischer Paketnachweis weiterhin 1347/1347 Tests. Keine weitere VM-/Portable-/Deinstallationsabnahme gemeldet. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Doc S02E16 mit fertiger Cutlist: beide Motoren persönlich erfolgreich

Der Nutzer stellt klar, dass die vorherige Cutlist noch nicht fertig war. Mit dem nun gesetzten Schluss-Schnitt enden die beiden Behaltebereiche für otr-can bei **2180.000 s** und **3737.160 s**, statt den zweiten Abschnitt bis ans Videoende laufen zu lassen. MP4Box-Protokoll mit `582.96:2179.96` und `2842.36:3737.12` samt Zusammenfügen erfolgreich. Der Nutzer bestätigt **„Beide ohne probleme“**.

otr-can **0.1.5**: eine Indexierung, **157446** gültige Quellframes, zwei Behalteabschnitte, **62296** verifizierte Videopakete; Stereo-AAC, 48 kHz, **119608320** verifizierte dekodierte Samples. Abschließende MP4-/Zeitstempel-/Padding-/Decoderkonfigurationsprüfung erfolgreich. Konsistente Sollausgabe **2491,840 s = 00:41:31.840**. Die MP4Box-Endanforderungen liegen jeweils 0,040 s früher; kein identischer A/B-Plan behauptet.

Die frühere Abbruchdiagnose betrifft die **unfertige Cutlist**, nicht den jetzt erfolgreichen finalen Filmtest. Merksatz: **Cutlist einschließlich Schlussbereich vollständig erstellen; alle behaltenen Bereiche müssen von den Originaltonspuren abgedeckt sein.** Bei dieser Aufnahme war der Schluss-Schnitt nötig; kein allgemeiner Zwang zu einem Schluss-Schnitt bei jeder Datei. Kein Programm-/Motorfehler im finalen Doc-Test nachgewiesen. Diagnosebericht, Anleitung, README und Abnahmestand entsprechend korrigiert.

Nur Dokumentation geändert; eingefrorene Pakete, Code, acht Lockdateien und Buildzähler erhalten. Kein neuer CAN-Build/Testlauf, technischer Paketnachweis weiterhin 1347/1347 Tests. VM-/Portable-/Deinstallationsabnahme bleibt gesondert. [Finaler Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md), [historischer Zwischenstand und Auflösung](DOC-S02E16-AUDIOENDE-20261017.md).

## 17.10.2026 – Historischer Doc-Zwischenstand: unfertige Cutlist bis zum Videoende

Der nachgereichte otr-can-Lauf scheitert nach erfolgreicher Videoverifikation an **242520960 erwarteten / 242483328 vorhandenen PCM-Samples**. Das unveränderte Original hat **6297.840 s Video**, aber nur **6297.056 s Stereo-AAC-Ton bei 48 kHz**: **0,784 s = 37632 Samples fehlen am Schluss**. Unabhängige Dekodierung mit dem unveränderten Motorfilter reproduziert die Samplezahl exakt, ohne Warnungen. Die strenge PCM-Prüfung stoppt den Auftrag; kein erfolgreiches otr-can-Endergebnis für den ursprünglichen Plan.

Rein diagnostisch geprüfte Variante: Behalte-Ende **01:44:57.040** liefert exakt die erwarteten **242482560** Samples. Dafür würden **20 Videobilder / 0,8 s Schluss** entfallen; keine Cutliständerung und kein vollständiger neuer Filmschnitt durchgeführt. Kein automatisches Auffüllen oder Lockern der Prüfung. MP4Box bleibt persönlich mit „Alles prima“ bestätigt.

Nachträglich vom Nutzer als **unfertige Cutlist** eingeordnet; der anschließende finale Doc-Test mit Schluss-Schnitt ist mit beiden Motoren persönlich erfolgreich. Dieser Eintrag bewahrt ausschließlich den historischen Zwischenstand und seine technische Erklärung. Original, Anwendung/Motor, eingefrorene Pakete, acht Lockdateien und Buildzähler erhalten. Keine neue Release-/VM-Abnahme; technischer Paketnachweis weiterhin 1347/1347 Tests, kein neuer CAN-Build/Testlauf für die Dokumentation. [Ursache, Audioprüfungen und begrenzte Variante](DOC-S02E16-AUDIOENDE-20261017.md).

## 17.10.2026 – Doc S02E16 mit MP4Box persönlich positiv geprüft

**Doc S02E16 (HQ, Aufnahme 16.10.2026)**: Das bereitgestellte MP4Box-Protokoll zeigt zwei Behalteabschnitte **582.96–2179.96 s** und **2842.36–6297.8 s**, anschließendes Zusammenfügen und Abschluss **„Fertig.“**. Der Nutzer bestätigt anschließend ausdrücklich **„Alles prima“**. MP4Box damit für diesen Praxisfall persönlich positiv geprüft.

Der Nutzer kündigt **„Jetzt kommt otr-cn“** an; der otr-can-Test dieses Falls steht zum Zeitpunkt dieses Eintrags noch aus. Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Programmcode, Lockdateien und Buildzähler erhalten. Kein neuer Build/Testlauf; technischer Paketnachweis weiterhin 1347/1347 Tests. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Toxic Folge 3: MP4Box persönlich positiv, otr-can technisch erfolgreich

**Toxic Folge 3 S1E3 (HQ, Aufnahme 16.10.2026)**: MP4Box beendet den einzelnen Behalteabschnitt **`-splitx 747.3:3222.76`** mit „Fertig.“; persönliche Rückmeldung **„MP4Box prima“**. Der otr-can-0.1.5-Lauf ist laut Protokoll ebenfalls erfolgreich abgeschlossen; eine zusätzliche persönliche Bewertung dieser otr-can-Ausgabe wurde in dieser Nachricht noch nicht ausdrücklich genannt.

OTR-Protokoll: eine Indexierung, **239975** gültige Quellframes, Behalteabschnitt **747.300–3222.780 s**, **123774** verifizierte Videopakete; Stereo-AAC, 48 kHz, **118823040** geprüfte dekodierte Samples. Konsistente Sollausgabe aus Protokollwerten: **2475,480 s = 00:41:15.480**. OTR-Endzeit **0,020 s** später als im MP4Box-Aufruf; kein identischer A/B-Plan behauptet.

Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Code, Lockdateien und Buildzähler erhalten. Kein neuer Build/Testlauf, technischer Paketnachweis weiterhin 1347/1347 Tests. Bekannte frühere MP4Box-Befunde und offene Paket-/VM-Prüfpunkte unverändert. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Toxic Folge 2 mit beiden Motoren persönlich erfolgreich geprüft

**Toxic Folge 2 S1E2 (HQ, Aufnahme 16.10.2026)**: MP4Box beendet den einzelnen Behalteabschnitt **`-splitx 511.84:2931.26`** mit „Fertig.“; der Nutzer bestätigt **„Keine Blitzer“**. Der anschließende otr-can-0.1.5-Lauf ist ebenfalls erfolgreich, persönliche Rückmeldung **„auch alles prima“**.

OTR-Protokoll: eine Indexierung, **194968** gültige Quellframes, ein Behalteabschnitt **511.840–2931.280 s**, **120972** verifizierte Videopakete; Stereo-AAC, 48 kHz, **116133120** geprüfte dekodierte Samples. Konsistente Sollausgabe aus Protokollwerten: **2419,440 s = 00:40:19.440**. Die OTR-Endzeit liegt **0,020 s** nach dem MP4Box-Aufruf; kein vollständig identischer A/B-Plan behauptet. Der frühere Blitzer bei **Toxic Folge 1** ist ein anderer Testfall und bleibt dokumentiert.

Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Programmcode, Lockdateien und Buildzähler erhalten. Kein neuer Build/Testlauf; technischer Paketnachweis weiterhin 1347/1347 Tests. Keine weitere VM-/Portable-/Deinstallationsabnahme gemeldet. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Beide Ansichten und problemloser Wechsel persönlich bestätigt

Der Nutzer bestätigt **„sieht beides gut aus, umschalten klappt ohne probleme“** mit zwei Screenshots aus **CAN 1.0.0 · Build 32**. Standard- und Power-User-Ansicht zeigen **Winter Spring Summer or Fall** mit Frame **47.524**, Position **00:31:40**, sechs identischen Schnittbereichen und angezeigter Schnittdauer **01:28:50.160**. Auch Lautstärke **74 %** und Halbierungssuchweite **1 Frame** stimmen sichtbar überein. Beide Darstellungen und der Ansichtswechsel sind damit persönlich positiv geprüft.

Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Programmcode, Lockdateien und Buildzähler erhalten. Technischer Paketnachweis weiterhin 1347/1347 Tests und Release ohne Warnungen/Fehler; kein neuer Build/Testlauf für diesen Nachtrag. Die gesonderte Windows-11-VM-/Portable-/Deinstallationsabnahme bleibt offen. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Halbierungssuche und Frame-Lupe persönlich bestätigt

Der Nutzer meldet **„halbierungssuche check“** und **„Framelupe check“**. Damit sind **Halbierungssuche und Frame-Lupe** für den aktuellen CAN-1.0.0-Build-32-Praxislauf persönlich positiv geprüft.

Nur Abnahmedokumentation ergänzt; Programmcode, eingefrorene Pakete, Prüfsummen, Lockdateien und Buildzähler erhalten. Technischer Paketnachweis weiterhin **1347/1347 Tests**, Release **0 Warnungen/0 Fehler**; kein neuer Build oder Testlauf für diesen Dokumentationsnachtrag. [Paket-/Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Winter Spring Summer or Fall mit beiden Motoren persönlich positiv geprüft

Weiterer realer HQ-Filmtest: **Winter Spring Summer or Fall**, Aufnahme vom 16.10.2026. MP4Box-Protokoll enthält fünf `-splitx`-Aufrufe und anschließendes Zusammenfügen bis **„Fertig.“**. Der Nutzer bestätigt **„Alles in Ordnung keine Blitzer“**, außerdem **„ort-can auch alles ok“** (otr-can).

otr-can **0.1.5**: eine FFMS2-Indexierung, **194972** gültige Quellframes, fünf Behalteabschnitte, **133254** geprüfte Videopakete. Eine Stereo-AAC-Spur mit 48 kHz und **255847680** geprüften dekodierten Samples, abschließende MP4-Paket-/Zeitstempelprüfung erfolgreich. Aus Protokollwerten berechnet: **5330,160 s (01:28:50.160)** Sollausgabe. Die fünf OTR-Endzeiten liegen jeweils 0,040 s hinter den im MP4Box-Aufruf übergebenen Endzeiten; daher kein vollständig identischer A/B-Schnittplan behauptet.

Persönlicher positiver Filmtest dokumentiert; keine zusätzliche vollständige Decoder-, Tonspur-Einzel- oder VM-/Portable-/Deinstallationsabnahme daraus abgeleitet. Bekannte Radical-/Toxic-MP4Box-Befunde bleiben bestehen. Nur Dokumentation geändert; eingefrorene Pakete, Code, Lockdateien und Buildzähler erhalten. Kein neuer Build oder Testlauf; technischer Paketnachweis weiterhin 1347/1347 Tests. Der Nutzer testet weiter. [Abnahmebericht und Abschnittsvergleich](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Schutzdialog beim Videowechsel persönlich geprüft

Der Nutzer bestätigt **„Prüfdialog check“** mit Screenshot des Dialogs **„Videodatei wechseln“** in CAN **1.0.0 · Build 32**. Sichtbar sind die Rückfrage zum Laden einer anderen Datei und Verwerfen der aktuellen Schnittarbeit, der Hinweis auf vorheriges Speichern der Cutlist sowie **Ja/Nein**. Damit ist die angezeigte Schutzrückfrage persönlich geprüft. Eine tatsächlich gewählte Antwort oder das nachfolgende Verhalten wurde in dieser Rückmeldung nicht getrennt bestätigt.

Paketbericht, Status und Tagebuch ergänzt. Technischer Nachweis der Ja-/Nein-/Zustandserhaltung bleibt der vorhandene automatisierte/native Prüfstand; kein neuer Build oder Testlauf für diesen Dokumentationsnachtrag. Eingefrorene Pakete, Programmcode, Lockdateien und Buildzähler erhalten; VM-/Portable-/Deinstallationsabnahme weiterhin offen. [Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 17.10.2026 – Toxic in der Power-User-Ansicht geprüft; Drag & Drop erneut bestätigt

Persönlicher Praxislauf mit **Toxic Folge 1 S1E1 (HQ, Aufnahme 16.10.2026)** in der Profi-/Power-User-Darstellung. MP4Box-Aufruf mit **`-splitx 746.3:3104.8`** beendet den einzigen Behalteabschnitt erfolgreich; der Nutzer meldet jedoch **einen Blitzer am Filmanfang**. Mit **otr-can 0.1.5 kein Blitzer am Anfang, alles prima**. Im vom Nutzer bereitgestellten Cutlist-Server-Screenshot sind die otr-can-Ausgabe als blitzfrei und **Bild, Ton und alle Schnittübergänge als geprüft** vermerkt. Einzelne Tonspuren sind nicht getrennt beschrieben; keine zusätzliche technische Bild-/Paketdiagnose durchgeführt.

Zusätzlich ausdrücklich bestätigt: **„video in Player gezogen check :-)“**. Drag & Drop damit erneut im persönlichen Praxislauf positiv gemeldet. Die gemeldeten Prüfungen sind nicht als VM-/Portable-/Deinstallationsabnahme bezeichnet; diese Prüfpunkte bleiben offen. Der erfolgreiche MP4Box-Prozesslauf und seine Bildqualität bleiben getrennt bewertet, die bestehende Präzisionsgrenze ist um den konkreten Toxic-Fall ergänzt.

Nur Dokumentation ergänzt; eingefrorene Pakete, Prüfsummen, Programmcode, Lockdateien und Buildzähler erhalten. Technischer Paketnachweis weiterhin **1347/1347 Tests**, Release **0 Warnungen/0 Fehler**; kein erneuter Build oder Testlauf für diesen Dokumentationsnachtrag. [Paket-/Abnahmebericht](RELEASE-1.0.0-BUILD32-RESULT.md), [Hinweise zu MP4Box](NUTZERANLEITUNG.md#mp4box-erfolgreichen-schnitt-auf-werbeblitzer-prüfen).

## 16.10.2026 – CAN 1.0.0 Build 32: Setup auf dem Produktivrechner persönlich bestätigt

Der Nutzer meldet ausdrücklich **„setup produktiv rechner check“**. Damit ist das Setup von **CAN 1.0.0 · Build 32** auf dem Produktivrechner persönlich erfolgreich geprüft. Die vorherigen Screenshots zeigen die stabile Versionsanzeige sowie Standard- und Power-User-Ansicht mit geladenem Film und gleicher Position/Schnittliste.

Die persönliche Windows-11-VM-Abnahme des neuen Setup-Pakets, der Deinstallation und der Portable-Ausgabe steht weiterhin aus. Bekannte AVI-/MP4Box-Grenzen gelten weiter. Nur Abnahmedokumentation ergänzt; eingefrorene Pakete, Prüfsummen, gebauter Quellcommit, Programmcode, lokale Lockdateien und Buildzähler bleiben erhalten. Technischer Paketnachweis weiterhin **1347/1347 Tests**, Build **0 Warnungen/0 Fehler**; kein neuer Build oder Testlauf für diesen reinen Dokumentationsnachtrag. [Paketbericht](RELEASE-1.0.0-BUILD32-RESULT.md).

## 16.10.2026 – CAN 1.0.0 Build 32: stabile Pakete lokal fertig und eingefroren

**Setup, Portable-ZIP, CAN-/Motor-/libmpv-Quellen, Relink und SHA-256** aus lokalem Quellcommit **3e2ac03dfe4a701ecbc95c80cc06ff2527309b9f** erstellt. Anzeige **1.0.0 · Build 32** ohne RC; otr-can 0.1.5 unverändert. Endgültiger isolierter Locked Restore, Release **0 Warnungen/0 Fehler**, **1347/1347 Pakettests**, keine übersprungen. **250 Portable-Dateien**, **558 Quellen-ZIP-Dateien**, **13 native Fallgruppen**, keine Bindungsfehler; endgültige Helfer-DLLs bytegleich mit den Paketen. Persönliche Einstellungen erhalten.

Sieben Auslieferungsdateien unter `artifacts/release-1.0.0-build32` schreibgeschützt eingefroren. Buildzähler 32; alle acht lokalen Lockdateien einschließlich der vier vorbestehenden Änderungen erhalten; 70 ältere Release-Dateien unverändert. Ergebnisdokumentation folgt dem gebauten Quellpin, ohne Archive nachträglich zu ändern. **Neue persönliche Windows-11-VM-/Setup-/Portable-/Deinstallationsabnahme steht aus. Kein Push, Tag oder GitHub-Release.** Bekannte AVI-/MP4Box-Grenzen bleiben dokumentiert. [Paketprüfung und SHA-256](RELEASE-1.0.0-BUILD32-RESULT.md), [VM-Übergabe](UEBERGABE-CAN-1.0.0-BUILD32-20261016.txt).

## 16.10.2026 – Funktions-Freeze und lokale Pakete für CAN 1.0.0 beauftragt

Nach der persönlichen Funktionsabnahme erklärt der Nutzer den Stand für eingefroren und „1.0 Release ready“; anschließend Auftrag **Setup, ZIP und zugehörige Artefakte**. Ziel **1.0.0 · Build 32** ohne RC-Kennung, unverändertes otr-can 0.1.5. Keine weiteren größeren Funktionen ohne ausdrückliche Entscheidung. Versionsdatei, Paketbau und Setup für stabile Kennungen angepasst; README, Anleitung, Freeze-Umfang und Release Notes aktualisiert.

Der bekannte Radical-Werbeblitzer bei MP4Box bleibt dokumentiert. Neue Pakete werden aus isolierten Quellen erstellt und mit vollständiger Testsuite, Inhalts-/Herkunftsprüfung und SHA-256 verifiziert. Persönliche Windows-11-VM-Abnahme der neuen Pakete steht anschließend aus. Der lokale Quellcommit wurde anschließend ausdrücklich freigegeben. Push, Tag und GitHub-Veröffentlichung bleiben gesondert freizugeben; bestehende RC-Archive und lokale Lockänderungen bleiben erhalten. [Freeze](FREEZE-1.0.0-20261016.md), [Release Notes](RELEASE-NOTES-1.0.0.md), [Paketprüfung](RELEASE-1.0.0-BUILD32-RESULT.md).

## 16.10.2026 – Persönliche Prüfung von Layout, Frame-Werkzeugen und beiden Schnittmotoren bestätigt

Der Nutzer meldet für die aktuelle lokale Prüffassung:

- **Frame-Lupe geprüft.**
- **Frame-Liste geprüft.**
- **MP4Box-Schnitt erfolgreich.**
- **otr-can-Schnitt erfolgreich.**
- **Power-User-Layout persönlich geprüft.**

Kommandozeilenübergabe mit realer HD-Aufnahme und Drag & Drop waren bereits zuvor persönlich bestätigt. Damit sind die drei neuen Arbeitspakete im persönlichen Praxislauf positiv gemeldet. Die Formulierung „Frame-Liste“ wird entsprechend der Nutzerrückmeldung übernommen.

Der erfolgreiche MP4Box-Schnitt bestätigt den Ablauf; er hebt den bereits nachgewiesenen **Radical-Werbeblitzer bei 57:27.314** nicht auf. Eine Behebung wurde nicht gemeldet. Die persönliche Radical-Prüfung mit otr-can 0.1.5 bleibt positiv. Echte DPI-/Mehrmonitorwechsel, weitere Release-Regressionen und die Paket-/Windows-11-VM-Prüfung dieses Arbeitsstands bleiben gesonderte Prüfpunkte; die frühere Build-31-Paketabnahme wird nicht übertragen.

README, Benutzeranleitung und Layout-Prüfbericht auf diesen persönlichen Prüfstand gebracht; ausschließlich Dokumentation geändert. Kein endgültiger Freeze, Versions-/Buildnummerwechsel oder Veröffentlichungsauftrag daraus abgeleitet. [Aktueller Layout-Prüfbericht](POWER-USER-FEINSCHLIFF-20261016.md), [offener MP4Box-Befund](RADICAL-MP4BOX-WERBEBLITZER-20261016.md).

Nach dem Dokumentationsnachtrag erneut geprüft: Release-Build **0 Warnungen/0 Fehler**, **1347/1347 Tests** erfolgreich, keine übersprungen. Alle übrigen Projektdateien einschließlich Quellcode und Lockdateien sowie der Buildzähler unverändert; Nachweise unter `.build/personal-acceptance-20261016`.

## 16.10.2026 – Radical HD mit otr-can persönlich abgenommen; MP4Box-Blitzer eingegrenzt

Nutzerprotokoll bestätigt erfolgreichen otr-can-0.1.5-Schnitt mit genau einer Indexierung, **464866** geprüften Quellframes, **350453** Ausgabebildern und **7009,060 s** Ergebnis. AAC-Stereo und AC-3 mit sechs Kanälen, je **336434880** geprüfte Samples bei 48 kHz; Muxprüfung erfolgreich. Nutzer meldet keine Werbeblitzer und bestätigt im Cutlist-Server-Screenshot **Bild, Ton und alle Schnittübergänge geprüft**. Cutlist online sichtbar; kein Upload durch diese Untersuchung und keine pauschale Format-/Tonspurfreigabe daraus abgeleitet.

MP4Box läuft durch, aber Nutzerblitzer bei **57:27.314** bestätigt: Videopaket-/Bildvergleich ordnet das dort dekodierte Bild eindeutig Original **4814,400 s** zu, vor dem vorgesehenen zweiten Behaltebeginn **4814,560 s**. Der kopierte zweite Abschnitt beginnt bereits am Random Access Point **4813,940 s**, **0,620 s früher**; passt zum bestehenden `-splitx`-Verhalten. Aktuelle MP4Box-Videodauer 7009,697333 s. Die ältere gespeicherte Cutlist unterscheidet sich am ersten Beginn um ein Bild vom neuen OTR-Protokoll, weshalb kein vollständig identischer A/B-Plan behauptet wird; zweite Sollgrenze stimmt überein.

Nur lesende Diagnose und Dokumentation; Originale/Ausgaben erhalten. Bekannte MP4Box-Präzisionsgrenze offen, keine Motor-/Layoutkorrektur oder allgemeine Release-Abnahme behauptet. Benutzeranleitung um konkreten Hinweis ergänzt. Anwendung, acht Lockdateien, Version/Buildzähler und eingefrorene Pakete unverändert. [Bildnachweis, technische Details und Grenzen](RADICAL-MP4BOX-WERBEBLITZER-20261016.md).

## 16.10.2026 – Power-User-Werkzeuge gemäß Konzeptskizze geordnet

Der Nutzer bestätigt **Video in Player ziehen erfolgreich** und bewertet die grundsätzliche Zweispaltenanordnung positiv. Auf ausdrücklichen Feinschliff-Auftrag rechts umgesetzt: kurzer Hinweis, vier gleich breite Schnittpunktbuttons, feste vollständige Zeit-/Lupenzeile, Tabelle mit eigenem Bildlauf und Löschen rechts darunter, danach **Film schneiden**, **Cutlists** und breite **Namensmaske**. Originale Ereignisse/Bindings weiterverwendet; Standardreihenfolge und -darstellung beim Rückwechsel wiederhergestellt. Nur rechte Werkzeuge werden umgeordnet, Player und Tabelle behalten ihre Elternstruktur. Anfangsbreite rechts 460 DIP, Minimum 430; Splitter und Rückfall für schmale Fenster erhalten.

Release-Rebuild **0 Warnungen/0 Fehler**, **1347/1347 Tests**, keine übersprungen, einschließlich vier neuer tatsächlicher WPF-Tests. **Zwölf native Fallgruppen** mit echtem libmpv: bisherige Ansicht-/Drop-/AVI-/Navigationsregression sowie leere/40-zeilige Tabelle, feste Lupe bei neunstelligen Stunden, tatsächliche Schnitt-/Löschklicks und Dialogaufrufe. Motor-/Erzeugungs-/Namensmaskendialoge und Dateiauswahl abgebrochen; Upload-/Server-Schutz geprüft, kein Schnitt/Upload/Speichern ausgeführt. Keine Bindungsfehler; rechte Werkzeuge separat gerendert und visuell geprüft. Echte DPI-/Mehrmonitor- und persönliche Feinschliff-Abnahme offen.

README, Anleitung, Status und Tagebuch aktualisiert. Acht Lockdateien, vier bestehende Produktions-Lockänderungen, Version.props und Buildzähler erhalten; **0.3.0/31/RC3**. Keine Änderungen an eingefrorenen Paketen, kein Commit/Push/Tag/Release. [Änderungen, Prüfgrenzen und neue lokale Prüffassung](POWER-USER-FEINSCHLIFF-20261016.md).

## 15.10.2026 – Drei Arbeitspakete für Zielversion 1.0 technisch umgesetzt

Optionaler einzelner Startpfad nach Fenster-/Playerbereitschaft; derselbe Medienladeweg wie Dateidialog und Drop. Absolute/relative/Unicode-/UNC-Pfade berücksichtigt, Existenzprüfung im Hintergrund. WPF- und natives OLE-Dropziel am bestehenden Video-HWND, ohne Overlay; einzelne unterstützte Dateiendung, keine Ordner/Mehrfachablage. Vor dem Verwerfen von Schnittbereichen, vorgemerktem Anfang oder geladener Cutlist gemeinsame Bestätigung; Abbruch erhält Film, Position und Schnittzustand.

**Einstellungen → Darstellung** speichert Standard-/Power-User-Präferenz separat. Sofortiger Wechsel verändert ausschließlich Grid-Positionen/-Größen; kein Reparenting, neuer Player oder HWND. Großer Player links, gesamter Schnittbereich rechts mit Splitter und Bildlauf. Unter 1100 DIP Inhaltsbreite vorübergehend Standardanordnung mit Hinweis, Präferenz erhalten. Bei geringer Höhe größere scrollbare Arbeitsfläche, kein Abschneiden von Funktionen. In 1920×1080 Testfenster Videofläche von 348 auf ca. 615 DIP Höhe vergrößert.

Vollständiger isolierter Release-Rebuild **0 Warnungen/0 Fehler**; **1343/1343 Tests**, keine übersprungen (Core 196, Cutlists 72, Media 194, App 881; 35 neue Fälle). Native Prüfungen bestätigen stabile HWND-/Playeridentität, Pausenposition/Schnittdaten, laufende Wiedergabe, Drop-Laden, Abbruch eines Dateiwechsels, AVI-/MP4-Wechsel, Keyframes, Halbierung und Lupenvorschau in beiden Ansichten. Zusätzlich **36 Kontrollplayer-Prüfungen** und drei synthetische AAC/AC3-Schnittläufe mit MP4Box/otr-can sowie Cutlist-Rundlauf, Namensbildung und vollständiger Stream-Dekodierung bestanden; keine Bindungsfehler.

Alle acht Lockdateien bytegleich, insbesondere vier vorbestehende Produktionsänderungen erhalten. **0.3.0/31/RC3**, Version.props und Buildzähler unverändert. Keine Commits, Pushes, Tags, Paketierung oder Veröffentlichung. Reale Explorer-Gesten, HD-Film-/Tonabnahme, echte DPI-/Mehrmonitorwechsel und neue Windows-11-VM-/Installations-/Portable-Abnahme bleiben persönlich offen. Größere Funktionen für 1.0 damit technisch umgesetzt; vor endgültigem Freeze/Versionswechsel weiterhin persönliche Prüfung und gesonderte Nutzerfreigabe. [Konzept, Nachweise, Grenzen und Startpfad](ZWEI-ANSICHTEN-START-DROP-20261015.md).

## 15.10.2026 – Build 31 RC3 öffentlich veröffentlicht

Nach persönlicher VM-/Setup-/Portable-/Deinstallations- und Schnittabnahme beauftragt der Nutzer ausdrücklich die Veröffentlichung. **0.3.0 · Build 31 · RC3** unverändert als [öffentliche Vorabversion](https://github.com/jmagull/cut-assistant-next/releases/tag/v0.3.0-build31-rc3) freigegeben, kein Entwurf und keine stabile Latest-Ausgabe. Quelltag **v0.3.0-build31-rc3** auf **de8ec0d598b095d85e4559e7fd83012534959637**. Alle sieben Uploads vor/nach Freigabe mit eindeutigen Namen, Status, Größe und SHA-256-Digest geprüft, Release-Text identisch.

Build 30/29/16 samt Assets unverändert, lokale eingefrorene Dateien und alle acht Lockdateien erhalten, Buildzähler weiter 31. Kein neuer Build, Testlauf oder Motorwechsel; technischer Nachweis weiterhin **1308/1308 Tests**. [Veröffentlichung und Download-Prüfsummen](RELEASE-PUBLICATION-BUILD31-RC3.md), [Paketbericht und Grenzen](RELEASE-BUILD31-RC3-RESULT.md).

## 15.10.2026 – Build 31 persönlich in der VM und mit beiden Motoren abgenommen

Nach Paketierung bestätigt der Nutzer **Setup in der VM, Deinstallation und Portable-ZIP in der VM erfolgreich**, außerdem **Videoschnitt mit MP4Box und otr-can**. Die zuvor offenen persönlichen Paketprüfungen sind damit gemeldet. Keine zusätzliche vollständige Film-/Tonspurprüfung aller Ausgaben oder getrennte Setup-/Portable-Zuordnung jedes Motorlaufs daraus abgeleitet. [Abnahme und Grenzen](RELEASE-BUILD31-RC3-RESULT.md).

Nur Dokumentation ergänzt. Eingefrorene Pakete und Prüfsummen, Quellcommit **de8ec0d598b095d85e4559e7fd83012534959637**, Tag **v0.3.0-build31-rc3**, Buildzähler 31 und lokale Lockänderungen erhalten. Technischer Paketnachweis weiterhin **1308/1308 Tests**, kein neuer Build für diese Dokumentation; keine neue GitHub-Release-Veröffentlichung.

## 15.10.2026 – Build 31 RC3 eingefroren, Pakete fertig und Quellstand gepusht

**0.3.0 · Build 31 · RC3**, Quellcommit **de8ec0d598b095d85e4559e7fd83012534959637**, annotierter Remote-Tag **v0.3.0-build31-rc3**. Setup, Portable, CAN-/Motor-/libmpv-Quellen, Relink und Prüfsummen lokal unter `artifacts/release-build31-RC3`, sechs Archive plus SHA256SUMS schreibgeschützt. Herkunft aus festem Commit, Locked Restore, Release **0 Warnungen/0 Fehler**, **1308/1308 Pakettests**, keine übersprungen. **249 Portable-Dateien**, **539 Quellen-ZIP-Dateien**, vier native UI-Wechselfälle, sechs Indexvergleiche und drei Produktionsdienst-Fälle mit echtem FFMS2 geprüft; keine Bindungsfehler. Motor 0.1.5 unverändert.

Alle acht lokalen Lockdateien bytegleich, vier vorbestehende Produktionsänderungen erhalten und nicht committet. Lokaler Buildzähler nach bestandenem Paketlauf auf **31**. Build-30-/Altartefakte erhalten. Keine frische Setup-/VM-/Deinstallations- oder vollständige Film-/Tonabnahme. Keine neue GitHub-Release-Veröffentlichung; diese bleibt gesondert. [Abschlussbericht und Prüfsummen](RELEASE-BUILD31-RC3-RESULT.md), [Übergabe](UEBERGABE-BUILD31-RC3-20261015.txt).

## 15.10.2026 – Build 31 RC3 zum Einfrieren und Paketieren freigegeben

Der Nutzer beauftragt nach den erfolgreichen Praxistests das Einfrieren, Setup, ZIP und zugehörige Artefakte sowie Commit und Push. Neuer Paketsatz **0.3.0 · Build 31 · RC3**, unveränderter Motor **otr-can 0.1.5**. Enthalten: Hauptplayer-Halbierungssuche, AVI-Ausblendung/Lupensperre und zweistufige Zeitstrukturvorprüfung vor otr-can. AVI/MP4-Umschaltung und tatsächliche Schutzmeldungen für No Turning Back/Navy CIS zuletzt persönlich bestätigt. Öffentliche Build-30-/Altartefakte bleiben erhalten. [Freeze-Auftrag](FREEZE-BUILD31-RC3-20261015.md), [Paketprüfung](RELEASE-BUILD31-RC3-RESULT.md).

Vier vorbestehende Produktions-Lockänderungen bleiben erhalten und außerhalb des Quellcommits; Quellen aus festem Commit, isolierter Locked Restore und vollständige Paketprüfung geplant. Kein frischer VM-/Installationsnachweis behauptet. Die GitHub-Release-Veröffentlichung bleibt ein gesonderter Schritt.

## 15.10.2026 – OTR-CAN-Vorprüfung um Nullstart und CFR-Raster erweitert

Neuer Nutzerfall **Navy CIS**, AVI unter `.avi.mp4`: 112423 eindeutige aufsteigende FFMS2-Zeiten, aber Motorabbruch wegen nicht unterstützter Zeitstruktur. Reale separate Diagnosekopie beginnt bei **0, 840, 880, 920 ms**. Vorprüfung übernimmt die exakten Nullstart-/25-/50-fps-Rasterbedingungen samt Mikrosekundentoleranzen aus dem unveränderten Motor 0.1.5. Navy wird nun vor dem Schnittaufruf mit eigener verständlicher Meldung gestoppt. No Turning Back bleibt gesperrt, Teufelsbrigade freigegeben. Keine Bildratenumrechnung, keine Änderung an Vorbereitung, MP4Box oder Motor.

Release-Rebuild **0 Warnungen/0 Fehler**, **1308/1308 Tests**, 0 übersprungen; sechs reale Indexvergleiche und Produktionsschnittdienst mit echtem FFMS2-Indexer an drei Quellen bestanden, positive Motorfreigabe im Helfer abgefangen. Navy-Original-SHA-256, alle acht Lockdateien und Version/Buildzähler unverändert. Vorhandene Testziele erhalten, Arbeitsordner aufgeräumt. **0.3.0/30/RC3**, kein Restore, Commit, Push, Paket oder Release. Keine neue vollständige Film-/Tonabnahme; Navy-MP4Box-Erfolg noch nicht behauptet. [Befund, Grenzen und neue Prüffassung](OTR-CAN-ZEITSTEMPEL-VORPRUEFUNG-20261015.md).

## 15.10.2026 – Halbierungssuche für AVI ausgeblendet

Auf Nutzerwunsch ist die gesamte Hauptplayer-Halbierungssuche bei **erkanntem AVI-Container** ausgeblendet, ohne leere Zusatzzeile. Auch AVI unter `.mp4`/`.avi.mp4` fällt darunter. Die Navigation wird beim Laden nicht eingerichtet und der gemeinsame Suchaufruf ist zusätzlich gesperrt; kein später Warnungsdialog wegen fehlender Original-Zeitstempel. Der gelbe Hinweis erklärt die vorläufige Nichtverfügbarkeit. Nach Wechsel zu echtem MP4 erscheint die Suche wieder und bleibt bedienbar. Die Lupe bleibt bei AVI deaktiviert; Schnittmotoren einschließlich der gezielten otr-can-Vorprüfung erhalten.

Geändert: Hauptfenster-XAML/Code, Hauptfenster-ViewModel, AVI-Warnung, zugehörige bestehende Tests und Dokumentation. Release-Rebuild **0 Warnungen/0 Fehler**, **1288/1288 Tests**, 0 übersprungen. Vier echte WPF/mpv-Fälle mit AVI/MP4 und vertauschten Endungen: AVI-Zeile verborgen ohne Platzverbrauch, direkte Aufrufe wirkungslos und Wiedergabe ununterbrochen; MP4-Zeile wieder sichtbar, tatsächlicher Suchsprung und Reset erfolgreich. Drei Fensterbreiten, keine Bindungsfehler. Alle acht Lockdateien und Version/Buildzähler unverändert, **0.3.0/30/RC3**, kein Restore, Commit, Push, Paket oder Release. [Aktueller Startpfad und Nachweis](HALBIERUNGSSUCHE-HAUPTFENSTER-20261015.md).

## 15.10.2026 – OTR-CAN-Schnittaufruf bei ungeeigneten Bildzeiten verhindern

Nach FFMS2-Indexierung werden die Bildzeiten der tatsächlichen Schnittquelle geprüft, bevor `cut-can` startet. Doppelte, rückläufige oder ungültige Werte sperren den Motor mit verständlichem Hinweis auf MP4Box und gesonderte Ergebnisprüfung. Gültige AVI bleiben zugelassen; dieselbe Schutzprüfung gilt für MP4. Kein automatischer Motorwechsel, keine neue Indexierung oder Neukodierung, keine Änderung am Motor oder MP4Box.

Release-Rebuild **0 Warnungen/0 Fehler**, **1288/1288 Tests**, 0 übersprungen. Fünf reale Zeitcodevergleiche sowie zwei Fälle im Produktionsdienst mit echtem FFMS2-Indexer: No Turning Back blockiert ohne Motoraufruf, Teufelsbrigade freigegeben (Motor im positiven Prüfhelferfall bewusst abgefangen, kein neuer Filmschnitt). Arbeitsordner aufgeräumt, vorhandene Testziele unverändert. Alle acht Lockdateien und Version/Buildzähler erhalten, **0.3.0/30/RC3**; kein Restore, Commit, Push, Paket oder Release. [Umsetzung, Grenzen und separate Prüffassung](OTR-CAN-ZEITSTEMPEL-VORPRUEFUNG-20261015.md).

## 15.10.2026 – AVI-Lupe vorläufig gesperrt; otr-can-AVI persönlich abgenommen

Auf Nutzerauftrag wird die Frame-Lupe bei erkanntem AVI-Container für Button und Shift+F gesperrt, vor Pause oder Dialoginitialisierung. Gelber Hinweis und deaktivierter Button-Tooltip: **„Die Frame-Lupe steht für AVI-Container derzeit nicht zur Verfügung.“** Container statt Dateiendung; MP4 nach Medienwechsel wieder verfügbar. Widersprüchliche Verweise auf die AVI-Lupe entfernt. MP4Box, otr-can und Framezuordnung unverändert.

Separater Release-Rebuild **0 Warnungen/0 Fehler**, **1253/1253 Tests**, 0 übersprungen. Vier native Medien-/Containerwechsel-Fälle einschließlich irreführender Endungen; AVI-Öffnungsweg und Button starten keinen Dialog und pausieren nicht, Tooltips verfügbar, Hinweis in drei Fensterbreiten umgebrochen, keine WPF-Bindungsfehler. Alle acht Lockdateien, Version und Buildzähler erhalten. **0.3.0/30/RC3**, kein Restore, Commit, Push, Paket oder Release. [Änderungen, Nachweise und separater Startpfad](AVI-FRAME-LUPE-SPERRE-20261015.md).

Neues Nutzerprotokoll bestätigt erfolgreichen otr-can-0.1.5-Schnitt der **ursprünglichen Teufelsbrigade-AVI**, einschließlich verlustfreier Vorbereitung: 263694 Quellvideopakete, 182574 Ausgabevideopakete, 350542080 Audiosamples geprüft. Anschließende persönliche Rückmeldung: **Ton, Bild und Übergänge geprüft und einwandfrei**. Der zuvor gemeldete MP4Box-Lauf war technisch erfolgreich. Dieser positive AVI-Fall bleibt vom problematischen **No Turning Back** getrennt; keine allgemeine AVI-Reparatur nachgewiesen.
## 15.10.2026 – AVI-Ursachenanalyse und persönliche Halbierungssuche-Abnahme

Der Nutzer bestätigt die Hauptfenster-Halbierungssuche als prächtig funktionierend, einschließlich aller Richtungen; größere Bilder werden als langsam beschrieben. Persönliche Funktionsabnahme positiv festgehalten, keine eigene Laufzeitmessung oder Bestätigung jedes vorgeschlagenen Einzeltests daraus abgeleitet. [Abnahmebericht](HALBIERUNGSSUCHE-HAUPTFENSTER-20261015.md).

Separater reiner Untersuchungsauftrag **No Turning Back**: beide Fehler an derselben gehashten Aufnahme reproduziert. **1149 PTS-Rücksprünge/FFMS2-Doppelzeiten**, auch nach regulärem Umpacken unverändert; vorhandene technisch erfolgreiche MP4Box-Ausgabe weiterhin mit **978 Doppelzeiten**. Kein Reparatur- oder Bild-/Ton-/Übergangsnachweis. H.264-Picture-Timing-SEI als Auslöser eingegrenzt: kurze kontrollierte SEI-Entfernung auf einer Diagnosekopie ergibt eindeutige Zeiten bei **598 identischen Bildhashes**, aber keine freigegebene Reparatur. Teufelsbrigade-AVI und MP4-Referenz bleiben im realen Lupenvergleich nutzbar. [Diagnose, Identitätsgrenzen und sichere Folgeoptionen](AVI-ZEITSTEMPEL-NO-TURNING-BACK-20261015.md).

Unveränderter Produktstand separat Release gebaut: **0 Warnungen/0 Fehler**, **1244/1244 Tests**, 0 übersprungen; drei reale Lupenmodell-Fälle. Original-SHA-256, acht Lockdateien, bestehender Produktdiff und Halbierungssuche erhalten. Nur Dokumentation/ignorierte Diagnosehilfen ergänzt, keine Motor-/Framezuordnungsänderung und keine Prüfung abgeschaltet. Version/Buildzähler weiter **0.3.0/30/RC3**, kein Restore, Commit, Push, Paket oder Release.

## 15.10.2026 – Halbierungssuche im Hauptfenster zur persönlichen Prüfung

Kompakte zweite Playerzeile **Halbierungssuche · ← Frames / Frames → / Zurücksetzen** ergänzt. Bestehende Core-Halbierungslogik und Lupen-Frameanalyse/Vorschau wiederverwendet; Start an der erreichten Playerposition, unabhängiger Suchzustand, neue Suche nach bewusster manueller Navigation. Obere Bedienzeile, Keyframe-Weg, Schnittmotoren und Frame-Lupe erhalten. Kein Schnittpunkt wird durch die Suche verändert.

Vollständiger separater Release-Rebuild **0 Warnungen/0 Fehler**, **1244/1244 Tests**, 0 übersprungen (29 neue Fälle), **30 native Integrationsfälle** einschließlich echter MP4-/VFR-Zielbilder, drei AVI-Schutzfälle und zwölf Layout-/Vergrößerungsfälle; keine Bindungsfehler. Native Prüfung deckte verspätete Positionshinweise und eine falsche AVI-50-Bildzuordnung mit rekonstruierten Zeiten auf. Korrektur und Regressionstests: bewusste Navigation explizit melden; für die neue Hauptplayersuche ausschließlich Original-Zeitstempel akzeptieren. AVI ohne diese Informationen verweist vor einer Positionsänderung auf die bisherige unveränderte Lupe.

[Bedienung, Prüfungen, Grenzen und Startpfad](HALBIERUNGSSUCHE-HAUPTFENSTER-20261015.md). Persönliche HD-/Workflow-Abnahme offen. **0.3.0/30/RC3** und Buildzähler unverändert; alle acht Lockdateien bytegleich, vier vorbestehende Produktionsänderungen erhalten. Kein Restore, Commit, Push, Paketbau oder Release; veröffentlichter Build 30 bleibt eingefroren.

## 14.10.2026 – Build 30 RC3 öffentlich eingefroren

**0.3.0 · Build 30 · RC3** mit unverändertem **otr-can 0.1.5** auf Nutzerauftrag gebaut und [veröffentlicht](https://github.com/jmagull/cut-assistant-next/releases/tag/v0.3.0-build30-rc3). Quellcommit **57878bd90b3e044218f8f157b6922552a170f1d4**, annotierter Tag **v0.3.0-build30-rc3** auf genau diesem Stand. Setup, Portable, CAN-/Motor-/libmpv-Quellen/Relink und Prüfsummen: sieben Dateien vor/nach Freigabe mit GitHub-Digests geprüft, lokal eingefroren/schreibgeschützt.

Isolierter Locked Restore, Release-Build **0 Warnungen/0 Fehler**, **1215/1215 Tests**, 0 übersprungen. **249 Portable-Dateien**, **527 Quellen-ZIP-Dateien**, 18 native Integrationsprüfungen gegen das entpackte Paket sowie K-Anzeige/Legende erfolgreich. Neue Setup-/VM-Abnahme nicht behauptet. Versionszähler nach erfolgreicher Paketprüfung von 29 auf **30** gesetzt; öffentliche Build-29-/Build-16-Ausgaben und lokale Build-29-Pakete unverändert. Alle acht Lockdateien bytegleich, vier vorbestehende Produktionsänderungen nicht committet. Keine Motor-/Abhängigkeitsänderung. [Paketprüfbericht](RELEASE-BUILD30-RC3-RESULT.md), [Veröffentlichungsnachweis](RELEASE-PUBLICATION-BUILD30-RC3.md), [Übergabetext](UEBERGABE-BUILD30-RC3-20261014.txt). Keine weitere Funktionsänderung für diesen eingefrorenen Stand.
## 14.10.2026 – Build 30 RC3 zum Einfrieren und Veröffentlichen freigegeben

Der Nutzer gibt den aktuellen Stand ausdrücklich für Setup, Portable-ZIP, Quellen, Prüfsummen, Dokumentation, Commit, Push und Veröffentlichung frei. Neuer Paketsatz **0.3.0 · Build 30 · RC3**, Tag **v0.3.0-build30-rc3**; bisherige Releases einschließlich Build 29 bleiben unverändert. **otr-can 0.1.5** und der geprüfte Vier-DLL-libmpv-Satz werden unverändert wiederverwendet.

Enthalten sind Prioritäten 1–4 mit Filmregel, Untersuchungsmodus und ausdrücklich ausgenommener AVI-Keyframe-Navigation, außerdem K vor dem Schrägstrich und **„Blaue Bereiche: Keyframes“**. Die persönliche Abschlussrückmeldung bestätigt den Gesamtstand; keine frische Setup-/VM-Abnahme oder erneuten realen Schnittauftrag daraus abgeleitet. Letzter Entwicklungsnachweis: **1215/1215 Tests**, 0 Warnungen/Fehler. Paketprüfung folgt aus festem Quellcommit in isoliertem Export. Vier vorbestehende Produktions-Lockänderungen bleiben bytegleich und aus dem Commit ausgeschlossen. [Paketprüfbericht](RELEASE-BUILD30-RC3-RESULT.md).
## 14.10.2026 – Keyframe-Farbhinweis als „Blaue Bereiche“ formuliert

Nutzer schlägt **„Blaue Bereiche: Keyframes“** vor. Genau diese Formulierung ersetzt in `KeyframeNavigationViewModel.cs` den bisherigen Hinweis „Blaue Striche: Keyframes“. Anleitung, aktueller Prüfbericht und Startpfad aktualisiert. Keine Zeichen-/Analyse-/Navigationsänderung; K weiterhin bei aktueller Framenummer vor dem Schrägstrich, AVI weiterhin ausgenommen. Für den statischen Text keine zusätzlichen Unit-Tests angelegt.

Formatierung und Diffprüfung erfolgreich; vollständiger separater Release-Rebuild **0 Warnungen/0 Fehler**, **1215/1215 Tests**, keine übersprungen (Core 196, Cutlists 72, App 794, Media 153). Vorhandene Abhängigkeitsdateien genutzt, kein Restore. Neue Fassung/Belege unter `.build/keyframe-label-20261014`. Version/Zähler und vier lokale Lockänderungen erhalten, keine Commits, Pushes oder Veröffentlichung. Persönliche Prüfung offen.

## 14.10.2026 – K-Anzeige zur aktuellen Framenummer verschoben

- Nutzer zeigt **Frame 36.206 / ca. 210.000 (K)** und wünscht das K direkt hinter der aktuellen Nummer. In `MainWindow.xaml` Reihenfolge aktuelle Zahl → blaues K → Gesamtzahl; `PlaybackViewModel` bietet dafür getrennte formatierte Texte an und benachrichtigt beide bei Frameänderung. Bisheriger zusammenhängender Text bleibt für bestehende Verbraucher erhalten. Keine Änderung an Erkennung, Sprüngen oder AVI-Ausschluss.
- Bestehende Format-/Benachrichtigungsprüfungen erweitert, keine neuen Spiegeltests. Vorprüfbuild deckte einen falsch erweiterten Assert-Aufruf auf; in drei einzelne Prüfungen korrigiert. Ein zu früh gestarteter Testlauf gegen kopierte alte Ausgaben zählt nicht als Nachweis. Nach erfolgreichem vollständigem Release-Rebuild **0 Warnungen/0 Fehler** maßgeblicher neuer Testlauf in `final-test-results`: **1215/1215 bestanden**, keine übersprungen. Kein Restore, Buildnummer fest 29.
- Isolierter kompilierter WPF-Test bestätigt **Frame 36.206 (K) / ca. 210.000**, Zustand ohne K und unbekannte Zahlen. Tatsächliche Text-/Geometriereihenfolge und Aktualisierung geprüft, AVI bleibt ohne K; keine Bindungsfehler, Prüfbild gesichtet. Prüfhelfer beendet nach Assertions und Freigabe seiner Ressourcen explizit den eigenen Prozess; keine Produktionsänderung hierfür.
- Status und Prüfbericht aktualisiert. Neue separate Fassung/Belege unter `.build/keyframe-indicator-position-20261014`; frühere laufende Prüffassungen erhalten. Version/Zähler 0.3.0/29/RC3 und vier lokale Produktions-Lockänderungen erhalten, keine Commits, Pushes oder Veröffentlichung. Persönliche Prüfung offen. Die zuvor besprochene dichte Darstellung blauer Keyframe-Striche wurde in diesem Auftrag nicht verändert.

## 14.10.2026 – Priorität 4 mit ausdrücklichem AVI-Ausschluss

- Nutzer gibt Layoutvorschlag frei: blaue Keyframe-Striche am oberen Rand des vorhandenen Schnittstreifens, kompakte **◀ K / K ▶** neben Bildschritten und **(K)** neben der Framenummer. Vorab Projektvorgaben, README, Status/Tagebuch, Git-Status, Analyse-/Player-/Timeline-Code und technische Primärquellen geprüft.
- Gemeinsamen ffprobe-Frameparser und Prozessweg wiederverwendet; neuer Core-Index verwendet ausschließlich ausdrückliche Keyframe-Kennzeichen und Original-PTS, binäre Nachbarsuche, Containerstart-Normalisierung und geringe Rundungstoleranz. App-Modell analysiert im Hintergrund, sperrt parallele Sprünge, pausiert/prüft erreichte Playerzeit, verwirft alte Ergebnisse und bricht bei Medienwechsel/Schließen ab. Rote Bereiche und Klickverhalten erhalten.
- Native AVI-Vorprüfung fand unsichere rekonstruierte Zeiten und einen 50-fps-Bildversatz. Zusätzliche AVI-Ursprungsabbildung untersucht. Nutzer entscheidet daraufhin ausdrücklich, **AVI-Keyframes wegzulassen**, und verlangt den Hinweis im bestehenden AVI-Infoblock. Alle experimentellen AVI-Player-/Ursprungs-/Toleranzerweiterungen entfernt; AVI löst keine Keyframe-Analyse aus und blendet Buttons/Marker/K aus. Vorherige AVI-Lupe und Player bleiben unverändert.
- Zwischenzeitlicher Vorschlag, zwei AVI-Prüfbedingungen zu überspringen, von automatischer Freigabeprüfung abgelehnt und nicht ausgeführt. Unverändert strenge Bilddiagnose wies den Versatz nach. Die spätere ausdrückliche Änderung des Aufgabenumfangs mit neuen AVI-Ausschlussprüfungen umgesetzt; kein vor Aufgabenbeginn vorhandener Test entfernt oder abgeschwächt.
- Betroffene C#-Dateien formatiert, Diffprüfung erfolgreich. Vorhandene Abhängigkeitsdateien in separate ignorierte Ausgabe übernommen, **kein Restore**. Abschließender vollständiger Release-Rebuild mit fester Buildnummer 29 **0 Warnungen/0 Fehler**, **1215/1215 Tests**, keine übersprungen (Core 196, Cutlists 72, App 794, Media 153); 47 zusätzliche Fälle gegenüber Priorität 3.
- **18 Integrationsprüfungen:** acht echte MP4-Keyframe-Sprünge per kompiliertem Button mit unabhängig ausgelesener tatsächlicher mpv-Bildnummer; Wegschritt entfernt K, Schnittplan unverändert. Drei AVI-Varianten vollständig ausgeblendet, gelber Hinweis sichtbar, bestehende Lupe je im Untersuchungs-/Kantenmodus erfolgreich. MP4→AVI→MP4, Normal-/Kleinfenster mit vorhandenem Scrollbereich, rote/blaue Pixel und kontrollierter Analyseabbruch geprüft. Keine Bindungsfehler. Vollständige lange HD-MP4-Analyse zusätzlich **3448 Keyframes in 26,6 s**; der erste 25-s-Lauf wurde bewusst abgebrochen.
- Isolierter Prüfhelfer brauchte native Bibliothek, korrigierte Namensräume und encoderfreien Rohbildweg, da mpv keine PNG-Kodierung enthält. Layouttest um tatsächliches Scrollen ergänzt; keine Produktions-Playeränderung hierfür. Korrekte Prüfbilder gesichtet, nur isolierte Einstellungen geschrieben. Vorbefunde lokal erhalten.
- Anleitung, Status und [Prüfbericht](KEYFRAME-NAVIGATION-20261014.md) aktualisiert. Separate Prüffassung und Belege unter `.build/keyframe-navigation-20261014`. Version/Buildzähler 0.3.0/29/RC3, vier Produktions-Lockänderungen und eingefrorene öffentliche Pakete/Tags/Prüfsummen erhalten; Motoren und Namensmasken unverändert. Keine Commits, Pushes oder Veröffentlichung. Nächster Schritt: persönliche MP4-/AVI-Darstellungsprüfung.

## 14.10.2026 – Priorität 3 persönlich bestätigt

Nutzer meldet zur bereitgestellten Untersuchungsmodus-Prüffassung **„check funktioniert einwandfrei :-)“**. Persönliche Funktionsabnahme von Priorität 3 positiv dokumentiert; keine zusätzliche getrennte AVI-, Tastatur- oder Randfallprüfung aus der pauschalen Rückmeldung behauptet.

Status und [Prüfbericht](FRAME-LUPE-UNTERSUCHUNGSMODUS-20261014.md) aktualisiert. Nur Dokumentation, Diffprüfung erfolgreich; kein erneuter Build/Testlauf. Letzter technischer Stand **1168/1168 Tests**, **46 Integrationsprüfungen**, Release-Rebuild ohne Warnungen/Fehler. Code, vier vorbestehende Lockänderungen, Version/Zähler und öffentliche Pakete unverändert. Keine Commits, Pushes oder Veröffentlichung. Priorität 4 weiterhin erst nach gesonderter Freigabe.

## 14.10.2026 – Priorität 3: Frame-Lupe als Untersuchungswerkzeug

- Nutzer beauftragt Priorität 3 mit separatem Arbeitsauftrag und Beispiel ohne Schnittliste bei ungefähr 00:32:30. Projektvorgaben, README, Status/Tagebuch, Architektur, AVI-Nachweise, Player-/Lupenimplementierung und Git-Status gelesen. Vier Lockdateihashes und vorhandene Änderungen aus Priorität 1–2 erhalten.
- Architektur: Playerposition kommt über mpvs `time-pos`-Ereignisse zum Playback-Modell; Sliderziel ist separat. Vorhandene Lupe benötigt nur die Kantenseite für Übernahme/Anzeigetexte, Analyse und Vorschau sind gemeinsam nutzbar. Kleiner `FrameLoupeTarget` erfasst nach dem Pausieren entweder die ausgewählte echte Kante oder die bekannte erreichte Playerposition.
- `MainWindow.xaml.cs`, `FrameLoupeViewModel.cs`, `FrameLoupeDialog.xaml.cs` und neuer Zieldatensatz unterscheiden Untersuchungs-/Kantenmodus. Ohne Kantenseite kein Übernahme-Callback, `CanApply` dauerhaft falsch, direkte Auswahl verweigert und Dialog-Klick zusätzlich abgesichert. Klare Modustexte. Bestehende Framezuordnung, Navigation, AVI-Herkunft und Kantenübernahme wiederverwendet; keine zweite Lupe oder künstliche Schnittkante.
- **34 neue CAN-Testfälle**: leer/abgewählt/reine Zeile/vorgemerkter Anfang, abweichendes Sliderziel, beide Kanten mit Übernahme, wiederholte Untersuchung ohne Planänderung, Anfang/Ende/kurzer Film/Zwischenposition, ungültige Zustände/Zeiten, Fehler/Abbruch, AVI-Herkunft und weitere Vorschau. Kein bestehender Test entfernt oder abgeschwächt.
- Vorhandene Abhängigkeitsdateien in separate ignorierte Ausgabe kopiert, **kein Restore**. Betroffene C#-Dateien formatiert, vollständiger Release-Rebuild mit festem Zähler 29 **0 Warnungen/0 Fehler**, **1168/1168 Tests**, keine übersprungen (Core 169, Cutlists 72, App 776, Media 151).
- **46 Integrationsfälle**: echte nummerierte MP4-/AVI-Bilder und Navigation; Anfang, Zwischenframeposition, Dauerende; kompilierte Untersuchungs-/Kantendialoge in zwei Größen. Zwei künstliche Untersuchungs-Übernahmeklicks bleiben wirkungslos, ein echter Kantenklick korrigiert nur den Start. Fünf Hauptfenster-Öffnungen mit simuliertem mpv-Stand 6 s gegenüber Sliderziel 10 s und echter Analyse/Vorschau, einschließlich Lupenbutton und gemeinsamer Shift+F-Zielroutine. Ladesperre geprüft, Plan unverändert, keine Bindungsfehler. Prüfbilder gesichtet; keine persönlichen Einstellungen geschrieben.
- Anleitung, Status und [Prüfbericht](FRAME-LUPE-UNTERSUCHUNGSMODUS-20261014.md) aktualisiert; Belege und separate App unter `.build/frame-loupe-inspection-20261014`. Version/Zähler 0.3.0/29/RC3, vier Produktions-Lockänderungen bytegleich, öffentliche Pakete/Tags/Prüfsummen und Motoren erhalten. Keine neue Abhängigkeit, Commits, Pushes oder Veröffentlichung.
- Persönliche Prüfung mit eigener HD-Aufnahme ohne Kante, danach mit ausgewählter Kante, noch offen. Unabhängiger Vergleich von echtem mpv-Bild und Lupenbild weiterhin nicht behauptet. Priorität 4 bleibt zurückgestellt.

## 14.10.2026 – Cutlist-Namensvorschau persönlich bestätigt

Nutzer meldet **„cutlist erzeugen check“**. Screenshot: Dialog **Cutlist erzeugen**, Name **Die Hart 2**, leere Staffel/Folge/Folgentitel und Vorschau ausschließlich **Die Hart 2**. Damit ist die reine Filmnamenanzeige nach den beiden Schneidedialogen auch im Cutlist-Dialog persönlich bestätigt. Kein bereits erfolgtes Speichern aus dem geöffneten Dialog abgeleitet; weitere persönliche Prüfungen bleiben offen.

Status und Namensmasken-Prüfbericht ergänzt. Nur Dokumentation, Diffprüfung erfolgreich; kein neuer Build/Testlauf. Letzter technischer Stand **1134/1134 Tests**, Release-Rebuild ohne Warnungen/Fehler. Keine Code-, Lockdatei-, Versions- oder Releaseänderung, keine Commits oder Pushes.

## 14.10.2026 – Persönliche Filmnamenprüfung auch für otr-can

Nutzer meldet **„otr-can check, teste weiter“**. Das Bild zeigt **Schneiden – otr-can**, leere Staffel/Folge/Folgentitel und den reinen Ausgabedateinamen **Die Hart 2**. Nach dem MP4Box-Dialog ist damit auch der otr-can-Namensdialog persönlich bestätigt. Weitere Tests laufen; keine vollständige Abnahme oder bereits erzeugte Ausgabedatei daraus abgeleitet.

Status, Tagebuch und Namensmasken-Prüfbericht ergänzt. Nur Dokumentation, Diffprüfung erfolgreich; kein neuer Build/Testlauf. Letzter technischer Stand **1134/1134 Tests**, Release-Rebuild ohne Warnungen/Fehler. Code, Lockdateien, Version und öffentliche Veröffentlichung bleiben unverändert; keine Commits oder Pushes.

## 14.10.2026 – Persönliche Teilprüfung des Filmnamens im MP4Box-Dialog

Nutzer meldet **„nach neu erzeugen check, ich test weiter“** und zeigt den Dialog **Schneiden – MP4Box**: Name **Die Hart 2**, Staffel/Folge/Folgentitel leer, Ausgabedateiname nach Neuerzeugen ebenfalls ausschließlich **Die Hart 2**. Diese Teilprüfung positiv dokumentiert; weitere persönliche Prüfungen und Gesamtabschluss bleiben offen. Keine Bestätigung eines bereits ausgeführten Filmschnitts oder der Ausgabe auf dem Datenträger daraus abgeleitet.

Status und Namensmasken-Prüfbericht aktualisiert. Ausschließlich Dokumentation, kein erneuter Build/Testlauf; letzter technischer Stand **1134/1134 Tests**, Release-Rebuild ohne Warnungen/Fehler. Keine Code-, Versions-, Lockdatei- oder Releaseänderung, keine Commits oder Pushes.

## 14.10.2026 – Filmname endet vor sämtlichen Maskenzusätzen

- Nutzer meldet per zwei Bildern die erste Prüffassung als nicht passend: leere Staffel/Folge/Folgentitel, Vorschau **Die Hart 2- [12.10.2026]**. Präzisierung: **„nein alles hinter dem filmnamen muss weg, wenn serie und folge etc. leer“**. Neue ausdrückliche Vorgabe hat Vorrang vor der früheren Zusatzfeld-Erhaltung bei Filmen.
- Exakte Bildmaske `%Name% %S%%Staffel%%E%%Folge%-%Folgentitel: %- [%Tag%.%Monat%.%YYYY%]` mit Null/Leer/Whitespace zunächst getestet: alle drei Filmfälle reproduzieren den falschen Zusatz, Serienfall unverändert richtig. Erstnachweis unter `.build/movie-title-only-20261014/first-regression` erhalten.
- Komplexere Trennzeichen-Bereinigung durch einfache Core-Regel ersetzt: alle drei Serienfelder leer → vollständige Maske validieren und nach dem Name-Baustein beenden. Datum, Sender, Originalname und freie Texte dahinter erscheinen bei automatisch erzeugten Filmnamen nicht mehr. Serien, Maskentext, Titelzeichen, Literalpräfixe vor dem Namen und manuelle/geschützte Vorschläge bleiben erhalten; bestehende Vorschläge erst nach bewusster Neuerzeugung ersetzen.
- Vollständige Validierung deckte einen früher verdeckten Doppelpunkt-Fall auf: Präfixtoken-Suche konnte an der schließenden Prozentmarke eines normalen Tokens beginnen. Tokenweise Verarbeitung verhindert diese Fehlzuordnung, unbekannte Variablen melden weiterhin Fehler. Eigener Regressionstest für Film und Serie mit literalem Doppelpunkt ergänzt.
- **Fünf zusätzliche Core-Regressionen** (Bildmaske mit Null/Leer/Whitespace, vollständige Serie, Doppelpunkt) und **zwei App-Regressionen** (gespeicherte Bildmaske, alter Namenszustand, echter Neuerzeugen-Ablauf der ViewModels, frische Factory, gespeicherte Cutlist und beide Schnittdienste mit simulierten Werkzeugen). Bestehende Film-Datumserwartungen gezielt an die neue Vorgabe angepasst; Datum-/Editor-Tests verwenden Serienkontext, damit ihre ursprüngliche Variablen-/Bearbeitungsprüfung bestehen bleibt. Metadaten-Datum zusätzlich geprüft. Kein Test entfernt.
- Vorprüfbuild enthielt eine doppelte Staffel-Eingabe in angepassten Testdaten; korrigiert. Erster vollständiger Lauf zeigte neun frühere Datum-/Zusatz-Erwartungen und den Doppelpunkt-Fall; diese Befunde anhand der neuen Spezifikation korrigiert, Erstprotokolle erhalten. Abschließender formatierter Release-Rebuild mit fester Buildnummer 29 **0 Warnungen/0 Fehler**, **1134/1134 Tests**, keine übersprungen (Core 169, Cutlists 72, App 742, Media 151). Insgesamt 58 zusätzliche CAN-Testfälle gegenüber dem öffentlichen Stand.
- Zusätzliche echte WPF-Prüfung mit Bildmaske und tatsächlichem Neuerzeugen-Button: alter Vorschlag → **Die Hart 2**, gefüllte Serienfelder → **Kimi S01E03- Der Besuch- [12.10.2026]**, alle Serienfelder wieder leer → **Die Hart 2**. Normal-/Kleinansicht 720×720/600×400, keine Bindungsfehler; Prüfbilder gesichtet. Nur isolierte Fenstereinstellungen geschrieben. Belege `.build/movie-title-only-20261014/ui-proof/results`.
- Anleitung, Status, Tagebuch und [aktueller Prüfbericht](NAMENSMASKEN-LEERE-SERIENFELDER-20261014.md) aktualisiert. Vier vorbestehende Produktions-Lockdateien bytegleich, Version/Zähler weiter 0.3.0/29/RC3; öffentliche Release-Artefakte, Tags, Prüfsummen und Motoren unverändert. Keine neue Abhängigkeit, Commits, Pushes oder Veröffentlichung. Neue separate Prüffassung bereit; persönliche Wiederholung und Freigabe für Prioritäten 3–4 abwarten.

## 14.10.2026 – Priorität 2: leere Serienabschnitte bei Filmnamen bereinigt

- Nutzer gibt **„ok dann zu Nummer 2)“** frei. Projektvorgaben, README, Status/Tagebuch, Namensmaskenberichte und Git-Status gelesen. Vorherige Lupen-/Tooltip-Änderungen und vier Produktions-Lockänderungen erhalten.
- Alle drei Ausgabewege verwenden bereits den Core-`NameTemplateRenderer`. Ausschließlich dort neue Regel: alle drei Serienwerte leer → leere Serienbausteine nach `%Name%` samt zugehörigen Trennzeichen entfernen. Auch reine Serienklammern und alte bedingte Präfixtokens berücksichtigt. Zusätzliche Felder vor/nach dem Serienabschnitt und freier sinnvoller Text bleiben erhalten; kein pauschales Abschneiden des gerenderten Titels. Whitespace gilt in diesem Filmfall als leer.
- Bestehende Masken und Namenszustände werden nicht gespeichert/geändert. Manuelle Ausgabenamen und geschützte Vorschläge bleiben bis zum bewussten Neuerzeugen erhalten; Datum, Endung, Originalzuordnung, Cutlist-Dateiname, Schnittgrenzen und Motoren unverändert. Bei Teilangaben bleibt das bisherige Trennzeichenverhalten erhalten.
- **37 neue Core-Fälle** in `MovieSeriesSeparatorTests`: Film/Null/Leer/Whitespace, moderne und alte Masken, x/umgeordnete Bausteine, Trennzeichen/Serienklammern, alle sieben Kombinationen gefüllter Serienfelder, zusätzliche Felder/freier Text, fehlender Sender, Titelzeichen und ungültige Variablen. Bestehender Literal-Test gezielt an die neue Ausnahme für Trennzeichen leerer Serienfelder angepasst und um unveränderte reine Literale ergänzt; kein Test entfernt.
- **14 neue App-Abläufe** in `MovieSeriesNamingWorkflowTests`: Film/Serie jeweils mit/ohne Datum, tatsächlich gespeicherte/wieder geladene Cutlist, exakte Ausgabe beider Schnittdienste mit simulierten Werkzeugen, geschützte Vorschläge/manuelle Namen mit moderner und Legacy-Maske, Serienfelder leeren und ausdrücklich neu erzeugen. Isolierte gespeicherte Maske bleibt bytegleich, Original-/Schnitt-/Dateinamensregeln geprüft.
- Betroffene C#-Dateien formatiert. Erster Vorprüfbuild fehlte der Namensraum des Cutlist-Zielresolvers im neuen Test; Import korrigiert. Abschließender vollständiger Release-Rebuild mit fester Buildnummer 29 **0 Warnungen/0 Fehler**, **1127/1127 Tests**, keine übersprungen (Core 164, Cutlists 72, App 740, Media 151). Restore ohne Schreiben bestehender Lockdateien, Diff-/Hashkontrolle erfolgreich.
- Anleitung, Status, Tagebuch und [Prüfbericht](NAMENSMASKEN-LEERE-SERIENFELDER-20261014.md) aktualisiert. Lokale Prüffassung und Testbelege unter `.build/movie-series-naming-20261014`. Vier Produktions-Lockdateien bytegleich; Version/Zähler weiter 0.3.0/29/RC3, öffentliche Pakete und Motoren nicht geändert. Keine neue Abhängigkeit, Commits, Pushes oder Veröffentlichung.
- Nächster Schritt: eigene Bindestrichmaske mit Film, vollständiger Serie, Zusatzfeldern und manuellem Namen persönlich prüfen. Prioritäten 3–4 weiterhin erst nach gesonderter Freigabe.

## 14.10.2026 – Strg-Klick-Tooltips persönlich bestätigt

Nutzer bestätigt die neue Prüffassung mit **„funktioniert tip top :-)“**. Persönliche Abnahme der Hinweise **−20 Bilder (Strg+Klick)** und **+20 Bilder (Strg+Klick)** positiv dokumentiert; vorherige Lupenbutton-Abnahme bleibt erhalten. Status und Prüfbericht aktualisiert. Nur Dokumentation, Diffprüfung erfolgreich; kein neuer Build/Testlauf. Letzter technischer Stand **1076/1076 Tests**, Release ohne Warnungen/Fehler. Code, Lockdateien, Version/Zähler, öffentliche Pakete und Motoren nicht geändert; keine Commits, Pushes oder Veröffentlichungen. Prioritäten 2–4 weiterhin erst nach gesonderter Freigabe.

## 14.10.2026 – Lupenbutton abgenommen, Hilfe für 20-Bilder-Schritte ergänzt

- Nutzer bestätigt: Lupenbutton sieht sehr gut aus und funktioniert; ohne angeklickten Schnitt erscheint der Hinweis, beim Überfahren mit der Maus die Hilfe für Shift+F und Lupe öffnen. Persönliche Abnahme dokumentiert, keine weitergehenden Einzelprüfungen behauptet.
- Folgeauftrag für **−10/+10 Bilder** umgesetzt: ausschließlich zwei `ToolTip`-Attribute in `MainWindow.xaml` ergänzt, **−20 Bilder (Strg+Klick)** und **+20 Bilder (Strg+Klick)**. Die entsprechende Strg-Klick-Funktion und Beschriftungsumschaltung waren bereits vorhanden; keine Logik-, Layout- oder Kürzeländerung.
- Vorab Projektvorgaben, README, Status/Tagebuch, Git-Status und Lockdateihashes gelesen/geprüft. XAML-Formatierung beibehalten, XML-Parser und beide Click-Zuordnungen geprüft, Diffprüfung erfolgreich. Restore ohne Schreiben bestehender Lockdateien; separater Release-Rebuild mit fester Buildnummer 29: **0 Warnungen/0 Fehler**, **1076/1076 Tests**, keine übersprungen (Core 127, Cutlists 72, App 726, Media 151). Keine zusätzlichen Unit-Tests für statische Hinweistexte angelegt.
- Neue Prüffassung unter `.build/frame-step-tooltips-20261014/compiled/bin/CutAssistantNext.App/release`; vorherige Prüffassung wegen möglicher laufender persönlicher Prüfung erhalten. [Prüfbericht und Abnahmenachtrag](FRAME-LUPENBUTTON-20261014.md) aktualisiert. Vier vorbestehende Produktions-Lockänderungen bytegleich, Version/Zähler/öffentliche Pakete/Motoren erhalten. Kein Commit, Push, Paket oder Release.
- Nächster Schritt: Tooltips mit der Maus in der neuen Prüffassung persönlich ansehen. Prioritäten 2–4 erst nach gesonderter Freigabe.

## 14.10.2026 – Frame-Lupe in der Schnittliste sichtbar gemacht

- Übergabe vollständig gelesen, AGENTS/README/Status/Tagebuch und Git-Status geprüft. Nur die vier angekündigten Produktions-Lockdateien waren vorab geändert; ihre SHA-256-Werte gesichert.
- Ausschließlich `MainWindow.xaml` und `MainWindow.xaml.cs` funktional geändert: Lupenbutton hinter fest reserviertem Zeitbereich, 10 WPF-Einheiten Abstand, Tooltip mit Shift+F. Anzeige und Button gemeinsam im vorhandenen WrapPanel; vier Schnittbuttons unverändert, keine weitere feste Zeile. Click ruft `OpenFrameLoupeAsync()` auf; Tastenkürzel und Sicherheitsprüfungen unverändert.
- C#-Formatierung erfolgreich. Eingeschränkte Umgebung verhinderte zunächst Restore/Build; mit erweiterten Ausführungsrechten Restore ohne Schreiben der bestehenden Lockdateien erfolgreich. Separater vollständiger Release-Rebuild mit fester Buildnummer 29: **0 Warnungen/0 Fehler**, **1076/1076 Tests**, keine übersprungen (Core 127, Cutlists 72, App 726, Media 151). Reguläres Zählerskript bewusst wegen Nutzerauftrag zur unveränderten Buildnummer nicht ausgeführt.
- **72 unterschiedliche Layoutfälle** am kompilierten WPF-Bedienbereich: leere Anzeige, normale Zeit, 99/1000 Stunden, `TimeSpan.MaxValue` und Rückkehr zur leeren Anzeige; Breiten 1200/900/700 und Skalierungen 100/125/150/200 Prozent. Vollständige Zeiten, stabiler Button, unveränderte Schnittbuttonpositionen und gemeinsamer Umbruch bestätigt. Prüfbilder visuell gesichtet, keine Bindungsfehler.
- Vier modale Fälle einzeln geprüft: Button und Zielroutine von Shift+F ohne Kante mit gleichem Hinweis sowie mit simulierter gültiger Kante und echtem Lupendialog. Ladesperre und unveränderte Schnittwerte bestätigt. Lokaler Testhelfer benötigte Korrekturen an Typdeklaration, Fensterbesitzer, WPF-Kontext, Bibliotheksauflösung und automatischem OK-Klick; diese Fehler lagen ausschließlich im ignorierten Hilfsprogramm. Abschließende Prüfungen vollständig erfolgreich.
- Vier Produktions-Lockdateien bytegleich erhalten, Zähler weiter 29; öffentliche Release-Dateien, Prüfsummen, Tags, MP4Box und otr-can 0.1.5 nicht geändert. Keine neue Abhängigkeit, keine Veröffentlichung oder Git-Sicherung. [Prüfbericht](FRAME-LUPENBUTTON-20261014.md), lokale Belege `.build/frame-loupe-button-20261014`.
- Lokale Prüffassung bereit; persönliche Prüfung mit echter Aufnahme, gültiger/fehlender Kante sowie Fenstergröße/Skalierung folgt. Prioritäten 2–4 erst nach gesonderter Freigabe.

## 13.10.2026 – 0.3.0 Build 29 RC3 öffentlich veröffentlicht

Nach positiver Produktiv-/VM-/Portable-Abnahme auf Nutzerauftrag als [öffentliche Vorabversion](https://github.com/jmagull/cut-assistant-next/releases/tag/v0.3.0-build29-rc3) freigegeben. Annotierter Tag am gebauten Quellcommit **ce4bc15b118d8080a78d7db5396db3ccf830ca89**, unveränderter **otr-can 0.1.5**. Setup, Portable, CAN-/Motorquellen, libmpv-Prüf-/Relink-Pakete und SHA256SUMS: **sieben unveränderte Uploads** im Entwurf und nach Freigabe anhand von GitHub-Größen/SHA-256-Digests geprüft. Release-Text und Remote-Quelltag stimmen. [Veröffentlichungsnachweis](RELEASE-PUBLICATION-BUILD29-RC3.md).

Alte Build-16-Veröffentlichung, alle acht lokalen Lockdateien und sieben eingefrorenen Dateien per Vergleich/Hash erhalten. Vier Produktions-Lockänderungen bleiben uncommittet. Buildzähler 29, RC3 und bekannte AVI-/MP4Box-Grenzen unverändert. Veröffentlichung und Dokumentation ohne neuen Build/Testlauf oder Funktionsänderung; letzter Paketprüfstand **1076/1076 CAN-Tests**, Release ohne Warnungen/Fehler. Abschlussdokumentation separat auf origin/main gesichert; Quelltag bleibt fest.

## 13.10.2026 – Acht VM-Setup-/Portable-Prüfschritte positiv abgenommen

- Nutzer bestätigt **Setup in der VM:** Installation, Schnitt mit MP4Box und otr-can für `Greys_Anatomy_-_Die_jungen_Aerzte__Durchs_Feuer_26.09.30_20-15_sixx_55_TVOON_DE.HQ.mp4`, anschließend Deinstallation – alle „check“.
- Nutzer bestätigt **Portable-ZIP in der VM:** Appstart, Werkzeugpfade einstellen, Schnitt mit MP4Box und otr-can für `Die_Teufelsbrigade_21.01.21_20-15_tele5_160_TVOON_DE.mpg.HQ.avi` – alle „check“. Positive persönliche Paketabnahme des eingefrorenen **0.3.0 · Build 29 · RC3**-Satzes abgeschlossen; Produktivinstallation zusätzlich schon bestätigt.
- Keine neuen Protokolle, Hash-/Sample-/Laufzeitwerte oder ausdrücklich getrennte Ton-/Bild-/Synchronitätsbeobachtungen in dieser Rückmeldung. Installationstyp und frisches Portable-Profil nicht gesondert unterschieden. [Abnahme und Prüfgrenzen](RELEASE-BUILD29-RC3-RESULT.md) ergänzt, README/Status/Tagebuch/Merkliste/Freezebericht und lokale Release-Hinweise aktualisiert. Pakete und Quellpin unverändert, Diff-/Prüfsummenkontrolle bestanden, kein neuer Build/Testlauf oder Motorumbau. Letzter technischer Stand **1076/1076 Tests**.

## 13.10.2026 – Produktiv-Setup und reale Torchwood-Schnitte abgenommen

- Nutzer bestätigt **„1) Installation Produktiv klappt check / 2) Schnitt check siehe Bild :-)“** für den eingefrorenen **0.3.0 · Build 29 · RC3**-Paketsatz. Persönliche erfolgreiche Produktivinstallation und Schnittprüfung festgehalten; keine eigenständige Datei-/Versions-/Installationsartprüfung daraus abgeleitet.
- Cutlist-Bild zeigt **Torchwood / Sünden der Vergangenheit / S4E7**, mit MP4Box/GPAC 26.07 geschnitten und Werbung vollständig entfernt. **Torchwood / Befreiungsaktion / S4E6:** MP4Box-Doppelszene bei **15:05**, Übergang mit Lupe genau bestimmt, otr-can **0.1.5**-Schnitt gelingt. Bekannter Chicago-Fire-Befund im selben Bild bleibt seinem bisherigen Lauf zugeordnet. Kein neues natives Protokoll oder gesonderte Torchwood-Ton-/Synchronitätsabnahme übermittelt.
- README, Status, Tagebuch, Merkliste und Paketprüfbericht aktualisiert; Bild lokal unter `.build/freeze-build29-20261013/user-acceptance` gesichert. Separate Portable-/VM-/Deinstallationsprüfungen noch offen. Nur Dokumentation und Hashkontrolle, Diffprüfung bestanden; eingefrorene Pakete und Quellen unverändert, kein neuer Build/Testlauf, kein Serverzugriff oder neuer Motorcode. Letzter Prüfstand **1076/1076 Tests**.

## 13.10.2026 – Commit/Push und eingefrorener Build-29-Paketsatz abgeschlossen

- Autorisierten Quellcommit **ce4bc15b118d8080a78d7db5396db3ccf830ca89** erstellt und auf `origin/main` gepusht; Remote-Hash geprüft. 35 Dateien, vier vorbestehende Produktions-Lockänderungen ausgeschlossen und unverändert erhalten. Quellarchiv direkt aus diesem Commit, keine Arbeitsbaumüberlagerung; Buildnummer 29 und RC3 für den gesamten Paketsatz festgehalten.
- Im exportierten Baum gesperrter win-x64-Restore, Release, Tests, framework-dependent Publish und Inno-Setup erfolgreich. **0 Warnungen/0 Fehler**, **1076/1076 CAN-Tests**, keine übersprungen. Unverändertes Motorpaket 0.1.5 samt Quellen/Lizenzbestand und geprüfter libmpv-Stack mit Quellen-/Relink-Archiven wiederverwendet; kein Rust-/Motorumbau.
- **Sechs Binär-/Quellenartefakte** plus SHA256SUMS erstellt. **249 Portable-Dateien** nach Entpacken bytegenau mit Publishmanifest geprüft; **509 Quellen-ZIP-Dateien** gegen festen Snapshot geprüft. Apphost/alle vier Produktionsassemblies und RC3-Metadaten, tatsächlicher WPF-Titel/Hauptüberschrift sowie sechs echte Masken-/Cutlist-Prüfungen mit bytegleichen Kopien der entpackten Assemblies bestanden. Keine persönlichen Einstellungen geschrieben. Motor `--version`/MP3-Fähigkeit, Quellenhashes und native DLLs geprüft. Kleine TRX-Auswertung wegen Wildcardklammern im Dateinamen auf LiteralPath korrigiert; alle Testresultate erhalten und vollständig erfolgreich ausgewertet.
- Alle acht Lockdateien, persönliche Einstellungen, alte Build-16-Artefakte und lokaler Zähler 29 unverändert. Neue sechs Archive und SHA256SUMS schreibgeschützt; Ergebnisbericht und Release-Hinweise nach Paketbau geschrieben und außerhalb des festen Quellarchivs separat dokumentiert. [Nachweis](RELEASE-BUILD29-RC3-RESULT.md), lokale Belege `.build/freeze-build29-20261013`.
- Quell-/Binärstand eingefroren. Neue persönliche Setup-/Portable-Installationsabnahme folgt, keine neue öffentliche GitHub-Ausgabe erstellt. Bisherige persönliche AVI-/Masken-/Bedienabnahmen sowie dokumentierte MP4Box- und Zeitstempelgrenzen erhalten. Abschließende Ergebnisdokumentation wird mit eigenem Commit/Push gesichert; Pakete und Quellpin bleiben unverändert.

## 13.10.2026 – Sicherung und Einfrieren von 0.3.0 Build 29 RC3 beauftragt

- Nutzer beauftragt **„commit, push und setup und zip usw. dann frieren wir den jetzigen Stand ein“**. Aktuellen Stand, Projektvorgaben, Paketbau-/Quellberichte, Installer und Motor-Provenienz gelesen; Branch `main`, `origin/main` vorab identisch. Alle Lock-/Einstellungsdateien und bisherigen Build-16-Artefakte gesichert.
- Gesperrten Windows-x64-Restore aus versionierten Projekt-/Lockdateien mit aktueller Version 0.3.0 geprüft: erfolgreich, kein Lockumbau erforderlich. Unverändertes 0.1.5-Motorpaket anhand vollständigem Manifest geprüft. Buildnummer **29** und RC3 für Paketsatz festhalten, lokale Produktions-Lockänderungen vom Commit/Quellarchiv ausschließen.
- `installer/HINWEIS-DOTNET-UND-WERKZEUGE.txt` um bestehende Regel >5.1 / Empfehlung ≥9.0.2 ergänzt; Freeze-Prüfplan dokumentiert. Keine neue Funktion oder Abhängigkeit. Quellen-/Paketprüfung und separate persönliche Installationsabnahme folgen; bestehender öffentlicher Build 16 erhalten.

## 13.10.2026 – Maskenwechsel ohne Neustart persönlich bestätigt

- Nutzer wiederholt die Folge in fünf Bildern und bestätigt **„tatatatat :-) check“**. Ausgang S13E07, bewusst neu erzeugt 13x07; anschließend ungewöhnliche Maske **S01xxE01** gespeichert. Beim erneuten Cutlist-Öffnen bleibt 13x07 zunächst erhalten; erst **Aus obigen Eingaben neu erzeugen** ergibt **Chicago Fire S13xxE07 Unantastbar [12.10.2026]**. Name, Staffel/Folge, Folgentitel und Datum erhalten, kein App-Neustart erforderlich.
- Persönliche Abnahme der Build-29-Korrektur erfolgreich ergänzt. Keine neue Dateispeicher-/Motorprüfung daraus abgeleitet. Bericht, Status, Testplan und Tagebuch aktualisiert; fünf Bilder unter `.build/naming-mask-live-20261013/user-proof` gesichert. Nur Dokumentation, Diffprüfung bestanden, kein neuer Build/Testlauf. **0.3.0 · Build 29 · RC3**, letzter technischer Stand **1076/1076 Tests** und sechs WPF-/Speicherprüfungen erhalten. Keine Code-/Lockdateiänderung, kein Commit, Push, Paket oder Release.

## 13.10.2026 – Veraltete Maske im Cutlist-Namenszustand korrigiert

- Nutzer meldet per vier Bildern: gespeichertes 01x01 im Maskeneditor, weiterhin S13E07 im Cutlist-Dialog trotz Neuerzeugen, erst Neustart erfolgreich. Vorgaben und relevante Namensmasken-/Statusdateien gelesen, Git-Status und Lock-/Einstellungsdateihashes geprüft.
- Ursache: aktuelles NamingSettings im `CutNamingState`-Factory-Zweig ignoriert. `MainWindow.xaml.cs` und `CutlistGenerationViewModelFactory.cs` reichen es jetzt durch; `CutlistGenerationViewModel.cs` hält aktuellen Default getrennt vom alten Namen und übernimmt ihn erst nach bewusstem Neuerzeugen. `CutOutputViewModel.cs` reicht nach Neuerzeugen die verwendete Maske im Zustand weiter. Geschützte Vorschläge und manuelle Filmnamen bleiben vor dem ausdrücklichen Wechsel erhalten; keine Parser-/Motoränderung.
- Sieben neue Workflow-Tests für denselben gespeicherten Maskenwechsel ohne Neustart, Kontext-/Namensschutz, Legacy, mehrfachen Wechsel, Schnitt-/Cutlist-Verbund und Renderfehler ohne Zustandsverlust. Formatiert, Restore ohne Lockschreiben, regulärer **Release-Build 29: 0 Warnungen/0 Fehler**, **1076/1076 Tests**, keine übersprungen. Erster Testbuild mit fehlendem Import und erste Helferprüfung mit falschem Vorschau-Steuerelement korrigiert; Erstprotokolle erhalten, keine Tests entfernt.
- **Sechs WPF-/Speicherprüfungen** gegen Build 29: echte Speichern- und Neuerzeugen-Schaltflächen, S13E07↔13x07, 720×720/600×400, Vorschau und Eingaben erhalten, isolierte Cutlists gespeichert/wieder gelesen und Schnittbereiche unverändert. Keine Bindungsfehler; Prüfbilder gesichtet. Alle acht Lockdateien und persönlichen Einstellungen bytegleich erhalten. [Prüfbericht](NAMENSMASKE-OHNE-NEUSTART-20261013.md), Belege `.build/naming-mask-live-20261013`.
- README, Anleitung, Status, Tagebuch und Testplan aktualisiert. Persönliche Nutzerfolge erneut prüfen. **0.3.0 · Build 29 · RC3** im üblichen Ordner bereit; keine neue Abhängigkeit, Veröffentlichung, Paket, Commit oder Push.

## 13.10.2026 – Cutlist-Bild bestätigt vollständige Chicago-Fire-Kontrolle

Der Nutzer zeigt die eigene hochgeladene Cutlist zu **Chicago Fire / Unantastbar / S13E7** mit Hinweis: Werbeblitzer am Anfang bei MP4Box **auch nach Frame-Lupenkorrektur**, mit **otr-can 0.1.5 blitzerfrei**; **Bild, Ton und alle Schnittübergänge geprüft**. Diese spätere persönliche Bestätigung ergänzt den bisherigen Bildvergleich ausdrücklich um Ton und alle Übergänge. Kein gesonderter Einzeltonspur-/Decoder-/Hashnachweis behauptet. Status, Bericht und Tagebuch aktualisiert; Nutzerbild lokal gesichert, Diffprüfung bestanden. Nur Dokumentation, keine Serveraktion oder Codeänderung, kein neuer Build/Testlauf. **0.3.0 · Build 28 · RC3**, letzter automatisierter Stand **1069/1069 Tests** erhalten. Kein Commit, Push oder Veröffentlichung.

## 13.10.2026 – Persönliche Bedienabnahme und Herkunft der Vorschauwerte

- Nutzer bestätigt **„FFmpeg Version check / Halb frame sprung check :-) / andere Folgennomenklatur check“**. Essentials-Git vom 12.10.2026 und Beispiel „Chicago Fire 13x07 Unantastbar [12.10.2026]“ festgehalten. Vorherige technische Full-Git-Prüfung bleibt ihrem eigenen Stand zugeordnet.
- Auf Wunsch Herkunft von S01E01 sichtbar erklärt: nur `NamingSettingsDialog.xaml` geändert, **„Vorschau (Beispiel: Staffel 1, Episode 1 – von Hand eingetragen)“**. Beispiel-/Parser-/Maskenlogik unverändert. Vorschriften und relevanten Namensmaskenbericht gelesen, Git-Status und Lockdateihashes geprüft.
- Zunächst vollständiger nummerierter **Release-Build 28** in separatem SDK-Artefaktordner, um laufendes CAN/otr-can zu erhalten. Nach ausdrücklichem **„can geschlossen“** Rebuild mit fester Buildnummer 28 im üblichen Ordner, kein erneutes Zählerhochsetzen. Beide Builds **0 Warnungen/0 Fehler**, beide Testläufe **1069/1069 bestanden**, keine übersprungen. Echter kompilierter Namensdialog bei 1100×760/980×700: Hint vollständig, Vorschau erhalten, Footer erreichbar, keine Bindungsfehler; Prüfbild gesichtet und keine Einstellungen gespeichert. Acht Lockdateien bytegleich erhalten, bestehende Änderungen nicht überschrieben.
- MP4Box-Blitzer bei Chicago Fire / Unantastbar dokumentiert: ein Abschnitt 724.84:3100.06, erfolgreicher Prozessabschluss, Startbild mit SRF-zwei-Blende. Neues otr-can-Ausgabebild zeigt NBC-Intro; Nutzer **„Alles prima :-)“**. Erneut geposteter Text bleibt MP4Box-Protokoll; keine neue otr-can-Zähl-/Tonspurprüfung daraus abgeleitet. Kein Motorcode geändert. [Nachweis und Grenzen](BEDIENABNAHME-VORSCHAUHINWEIS-20261013.md).
- README, aktuelle Statusangaben, Tagebuch, Merkliste und Testplan aktualisiert; letzte offene persönliche Build-27-Such-/Versionsbedienung positiv bestätigt. Build 28 im üblichen Ordner bereit. Kein Commit, Push, Setup/Portable oder Veröffentlichung.

## 13.10.2026 – Lupen-Richtungswechsel und FFmpeg-Versionsprüfung umgesetzt

- Nutzer beauftragt den vorgemerkten Suchrichtungswechsel und FFmpeg-Kontrolle. Nachfrage beantwortet: **Version größer als 5.1 erforderlich, ab 9.0.2 empfohlen**, keine verpflichtende Mindestversion 9.0.2. Projektvorgaben/Status/Tagebuch gelesen, Git-Status und vorhandene Änderungen geprüft; Lock-/Einstellungsdateihashes vorab gesichert.
- `HalvingFrameSearch` berechnet die Weite pro Richtung und merkt sie erst nach erfolgreichem tatsächlich bewegtem Suchsprung. Gleiche Richtung behält die Weite; Richtungswechsel halbiert bereits den Gegenrichtungssprung, Minimum 1. VM, beide Buttonwerte und Lupen-/Einstellungshilfetexte angepasst. Normale Schritte unabhängig, Fehler/Abbruch ohne Verbrauch, Neustart löscht Richtung.
- Neue `FfmpegVersionPolicy` in Media und gemeinsamer `FfmpegToolChecker` in App: numerische Releases >5.1, Empfehlung ≥9.0.2, unbekannte Angaben/falsche Programme abweisen. Git-Builds nur mit nachweisbar neuerem libavcodec-Build-/Laufzeitstand zulassen und als Entwicklungsbuild kennzeichnen. Aktueller 2026-10-04-Git mit ABI 63/63 erfolgreich geprüft; keine konkrete Releaseversion daraus abgeleitet. OTR-CAN-Werkzeugkontrolle wiederverwendet die Prüfung. FFmpeg-Dialog mit Prüfen, Status, Hintergrundarbeit, gesperrtem Editieren während Prüfung, Abbruch beim Schließen und Scrollbereich ergänzt. Keine neue Abhängigkeit und keine Motor-/Playeränderung.
- Formatiert, Restore ohne Lockdateischreibung, regulärer **Release-Build 27: 0 Warnungen/0 Fehler**. **1069/1069 CAN-Tests**, keine übersprungen (Core 127, Cutlists 72, App 719, Media 151); 51 zusätzliche Fälle einschließlich Richtungsfolge, Rücksetzen, Fehler/Abbruch, Versionsgrenzen/Git/Timeout und ViewModel-Zustand. Vorprüfung ebenfalls erfolgreich.
- **57 Integrationsfälle** gegen **0.3.0 · Build 27 · RC3** bestanden: vier nummerierte AVI-/MP4-Varianten, echte Bilder und Suchfolge −64/−64/+32/+32/−16; Original-Teufelsbrigade-Vorschau und WPF-Übernahmeklick weiterhin erfolgreich. Echte Prüfen-Schaltfläche, aktueller FFmpeg/ffprobe und OTR-CAN-Vorprüfung, alte/empfohlene Versionen simuliert, normale/kleine Dialoge, Schließen während Prüfung und Lupeneinstellungstext geprüft; keine Bindungsfehler. Prüfbilder gesichtet, acht Lockdateien und persönliche Einstellungen bytegleich erhalten. [Prüfnachweis](LUPEN-SUCHRICHTUNG-FFMPEG-20261013.md), lokale Belege `.build/loupe-direction-ffmpeg-20261013`.
- README, Nutzeranleitung, Merkliste, Status, Tagebuch und Testplan aktualisiert. Neue persönliche Bedienabnahme folgt; positive AVI-/Schnittbestätigung für Build 26 erhalten. Kein neuer realer Motorschnitt, Setup/Portable, Release, Commit oder Push; öffentliche Ausgabe unverändert.

## 13.10.2026 – AVI-Lupe und beide Schnitte persönlich bestätigt

- Nutzer bestätigt **„Lupe funktioniert bei avi jetzt bestens :-), und schnitt geht auch, bei beiden schnittverfahren keine blitzer :-)“**. Persönliche positive Lupen-/Schnittbildabnahme der Teufelsbrigade für den aktuellen **0.3.0 · Build 26 · RC3** dokumentiert.
- Beide Anhänge gelesen: AVI/H.264/25 fps, MP3-Stereo/48 kHz, erfolgreiche Vorbereitung und sechs Behaltebereiche. MP4Box-Segmente zusammengefügt, „Fertig.“; otr-can **0.1.5** mit einer Indexierung, sechs Bereichen, einmaligem MP3→AAC-LC und **350.549.760 decodierten Tonsamples** laut Motorprotokoll, finaler Motor-/CAN-Abschluss erfolgreich. Rohprotokolle samt Hashes lokal unter `.build/avi-loupe-20261013/personal-acceptance` gesichert. Keine zusätzliche unabhängige Film-/Hashprüfung oder ausdrücklich getrennte Ton-/Synchronitätsabnahme behauptet.
- README, Projektstatus, Tagebuch, AVI-Prüfbericht, Testplan und Merkliste aktualisiert. Gewünschte Halbierung ausschließlich bei Richtungswechsel bleibt separat offen. Nur Dokumentation und lokale Belegsicherung, Diffprüfung bestanden; kein neuer Build/Testlauf, Code, Buildnummer und Lockdateien erhalten. Letzter technischer Stand **1018/1018 CAN-Tests**, **32 Integrationsfälle**, Release ohne Warnungen/Fehler. Kein Commit, Push, Paket oder Release.

## 13.10.2026 – Lupen-Suchsprung für die nächste Änderung vorgemerkt

Während der persönlichen AVI-Lupenprüfung wünscht der Nutzer auf dem Merkzettel: Suchsprung nur bei Richtungswechsel halbieren; bei gleicher Richtung den Wert beibehalten. Regel und Beispiel **+2000 → +2000 → −1000 → −1000 → +500** in der [Merkliste](SETUP-MERKLISTE.md#offener-bedienwunsch--frame-lupe-13102026) als offen festgehalten. Persönliche Prüfung läuft weiter. Nur Dokumentation geändert, Diffprüfung bestanden; kein neuer Build/Testlauf, Anwendung weiterhin **0.3.0 · Build 26 · RC3**. Bestehende Code-, Versions- und Lockdateiänderungen erhalten.

## 13.10.2026 – AVI-Frame-Lupe mit gekennzeichnetem rekonstruiertem Zeitstempel

- Nutzer beauftragt die bisher eigenständige AVI-Lupenfolgeaufgabe. Projektvorgaben und aktueller Stand erneut geprüft; 0.3.0-Versionsänderung und vier lokale Produktions-Lockänderungen erhalten. Original-Teufelsbrigade und synthetische AVI bestätigen fehlende Original-PTS bei vorhandenen `best_effort_timestamp`-Werten.
- `FrameLoupeViewModel.cs` akzeptiert den rekonstruierten Zeitstempel ausschließlich bei erkanntem AVI, verwendet Original-PTS weiterhin vorrangig und behält die Bild-/Zeitbasis-/Dateigrenzenprüfungen. Herkunft in Status, Details und `FrameLoupeSelection` festgehalten; `MainWindow.xaml.cs` übergibt das Analyseformat und protokolliert die richtige Herkunft. Schnittmotoren, Parser und Player unverändert. Keine neue Abhängigkeit.
- 19 zusätzliche Tests in `FrameLoupeViewModelTests.cs`: Container statt Endung, Herkunft, PTS-Vorrang, Startversatz, variable Zeiten/Intervallerweiterung, fehlende/mehrdeutige Zeiten, DTS-Ausschluss, Fehler/falsches Bild/Zeitbasis, leeres Bild, Anzeigeproblem und Abbruch. **40/40 Lupentests**, nach Formatierung und Restore ohne Lockdateischreibung regulärer **Release-Build 26 mit 0 Warnungen/0 Fehlern**, **1018/1018 Gesamtfälle bestanden**, keine übersprungen. Version weiterhin **0.3.0 / RC3**.
- **32 echte Integrationsfälle** gegen den abschließenden Build 26: nummerierte 25-fps-AVI mit/ohne B-Frames, 50-fps-AVI mit B-Frames, MP4-Regression; reale Teufelsbrigade bei 582,240 s mit ±1/±10. Kompilierter Dialog mit echtem PNG bei Normal-/Mindestgröße geprüft, Kante per tatsächlichem Übernahmebutton gesetzt und andere Kante erhalten. Keine Bindungsfehler, keine persönlichen Einstellungen gespeichert. Prüfbilder gesichtet, alle acht Lockdateihashes unverändert. Vorprüf-/Helferfehler korrigiert und dokumentiert, keine Tests entfernt; [vollständiger Nachweis](AVI-FRAME-LUPE-20261013.md).
- README, Nutzeranleitung, Testplan, Status, Tagebuch und AVI-Prüfbericht aktualisiert. Persönliche Lupenabnahme sowie allgemeiner mpv-/Motorbildabgleich offen; Frames ohne bestätigbaren Zeitstempel bleiben gesperrt. Untaugliche alte Aufnahme nicht untersucht. Öffentliche Build-16-RC3-Pakete mit otr-can 0.1.5 unverändert; kein Paket, Release, Commit oder Push. Lokale Belege: `.build/avi-loupe-20261013`.

## 13.10.2026 – Versionswechsel auf 0.3.0 bei unverändertem Build 25 RC3

- Nutzerauftrag: aktuellen Entwicklungsstand von **0.2.1 · Build 25 · RC3** auf **0.3.0 · Build 25 · RC3** anheben, ohne Funktionsänderungen oder Veröffentlichung. AGENTS.md, README, Projektstatus, aktuelle Tagebucheinträge, Testplan und Versions-/Buildweg gelesen; Git-Status zeigt ausschließlich die vier ausdrücklich zu erhaltenden Produktions-Lockänderungen.
- `Version.props` auf 0.3.0 gesetzt. Gemeinsamer Import versorgt alle Projekte; `ApplicationVersion` und die vorhandenen WPF-Verknüpfungen übernehmen die Version für Titel und Hauptüberschrift, Cutlist-Erzeugung und HTTP-Uploads. README und aktuelle Statusangaben angepasst; historische Build-/Release-Nachweise erhalten.
- Restore erfolgreich mit `dotnet restore .\CutAssistantNext.sln -p:RestorePackagesWithLockFile=false -p:NuGetLockFilePath=.build/version-030-validation-unused.lock.json`; alle vorhandenen Lockdateien damit unverändert. Release-Rebuild über `dotnet build .\CutAssistantNext.sln --configuration Release --no-restore -t:Rebuild -p:CanBuildNumber=25`: **0 Warnungen/0 Fehler**. Bewusste Ausnahme vom nummerierenden Buildskript, damit Build 25 erhalten bleibt. Vollständiger Testlauf über `dotnet test .\CutAssistantNext.sln --configuration Release --no-build`: **999/999 bestanden** (Core 122, Cutlists 72, App 680, Media 125), keine übersprungen.
- Gebaute Versionsmetadaten aller vier Produktionsassemblies geprüft: **0.3.0.0 / 0.3.0.25 / 0.3.0+build.25 / RC3**; App-EXE ebenfalls **0.3.0.25**. Numerische Cutlist-/Upload-Version **0.3.0**, tatsächlicher kompilierter WPF-Titel und Hauptüberschrift **Cut Assistant Next · 0.3.0 · Build 25 · RC3** bestätigt. Hauptfenster nicht angezeigt, keine persönlichen Einstellungen gespeichert. Lokaler Prüfhelfer zunächst wegen fehlendem `System.IO`-Import nicht gebaut; Import ergänzt, Wiederholung erfolgreich, Erstprotokoll erhalten. Keine Produktionscode- oder Teständerung dafür. SHA-256 aller acht Lockdateien und des Buildzählers unverändert; Diff-/Formatprüfung bestanden. Belege im ignorierten `.build/version-030-20261013`. Kein erneuter Film-/Motor- oder AVI-Lupen-Praxistest. AVI-Frame-Lupe separat offen. Öffentliche **0.2.1 · Build 16 · RC3 / otr-can 0.1.5**, lokale Produktions-Lockänderungen und bestehende Funktionen erhalten; kein Setup, Portable-Paket, GitHub-Release, Commit oder Push.

## 12.10.2026 – Quellstand zur Sicherung freigegeben

Nutzerauftrag: heute ausschließlich Commit und Push zur Sicherung der fertig geprüften Bedienrunde einschließlich Anfang-/Ende-Kontrolle. Keine weitere Implementierung und kein Paket-/Releasebau. AVI-Frame-Lupe auf **13.10.2026** zurückgestellt.

Gesicherter Arbeitsstand: lokaler Build 25 RC3, 999/999 CAN-Tests, 36 WPF-/Native-Kontrollen sowie persönliche positive Bedien- und Anfang-/Ende-Abnahme. Die vier vorbestehenden Produktions-Lockänderungen bleiben ausdrücklich außerhalb des Commits erhalten. Der künstliche MP4Box-Sonderfall bleibt separat dokumentiert.

## 12.10.2026 – Kontrollplayer: Anfang und Ende ergänzt

Auf Nutzerwunsch Prüfen auch für Anfang und Ende ergänzt, bei einem oder mehreren Behalteabschnitten: Anfang direkt bei 0:00, Ende drei Sekunden vor der tatsächlich geladenen Dauer, kurze Dateien auf 0:00 begrenzt. Automatisches Play nach Seek; Navigation als Vorherige/Nächste Prüfstelle über Anfang → Übergänge → Ende. Vorhandene unabhängige Instanz, Fehler/Abbruch/Dispose und Original-/Schnittzustand erhalten.

Lokaler **Build 25 RC3**, **0 Warnungen/Fehler**, **999/999 CAN-Tests**, **36 WPF-/Native-Kontrollen** bestanden, ohne Bindungsfehler. [Prüfbericht](KONTROLLPLAYER-ANFANG-ENDE-20261012.md). Der Nutzer bestätigt anschließend „prüfen: Anfang und Ende super :-)“. Neue Erweiterung persönlich positiv geprüft. Zwei Kimi-Bilder zeigen den gut erkennbaren Unterschied zwischen Senderblende bei MP4Box und Filmszene bei otr-can; illustrativer Vergleich bei unterschiedlichen Playerpositionen, kein identischer Frameabgleich.

Die Bedienrunde aus Build 24 wurde inzwischen vom Nutzer positiv geprüft: direktes Cutlist-/Filmspeichern, freie Namen, x-Maske auch im Cutlist-Dialog, beide Motoren einschließlich Bild/Ton, Übergangsplayer und Original-AVI mit beiden Motoren. Erster Maskenverdacht vom Nutzer korrigiert. **AVI-Frame-Lupe weiterhin ohne Bildvorschau bei fehlenden Original-PTS; separat offen, hier unverändert.** Künstlichen MP4Box-Testbefund separat behandeln; keine nachgewiesene Regression des bewährten Radical-/AVI-Ablaufs.

Acht Lockdateien, zwölf persönliche Einstellungen und sieben Build-16-Artefakte unverändert. Kein Commit, Push, Paket oder Release.

## 12.10.2026 – Schritt 8: Gesamtabnahme durchgeführt, MP4Box-Befund offen

Auf Auftrag „8) go“ Bedienrunde zusammen geprüft und zwei Verbundtests für alte/neue Masken, manuellen Filmnamen, unabhängige Cutlist-Namen, Speichern/Wiederladen, Behaltebereiche und Ausgabeübergänge ergänzt. Keine Produktionsfunktion verändert; vorhandene Kurztexte bleiben ausdrücklich anwählbar und persönliche Vorlagen erhalten.

Lokaler **Build 24 RC3**, **0 Warnungen/Fehler**, **987/987 CAN-Tests** bestanden. Kompilierte WPF-Prüfungen gegen Build 24 wiederholt, einschließlich 25 Kontrollplayer-Prüfungen. Acht reale synthetische CAN-Schnittaufträge erfolgreich: AAC/AC3 und geeignete AVI/MP3 mit beiden Motoren, zwei AAC-Spuren mit otr-can, jeweils auch wieder geladene Cutlists. Alle acht Ausgaben streng dekodiert und im unabhängigen Player geprüft; Hauptposition, Auswahl, Lupenziel und Schnittdaten erhalten.

**Offener Befund:** MP4Box 26.07 bricht bei der synthetischen Datei mit zwei gleichartigen AAC-Spuren beim Zusammenfügen mit Bitstream-/I/O-Fehler ab, auch direkt ohne CAN reproduziert. Quelle erhalten, keine fertige Ausgabe veröffentlicht, Arbeitsdateien entfernt. Keine pauschale Aussage über alle Mehrspurdateien; AAC/AC3-Prüfung erfolgreich. Negativer AVI-ohne-B-Frames/CFR-Vorlauf dokumentiert. [Vollständige Ergebnisse und Grenzen](GESAMTABNAHME-BEDIENUNG-20261012.md). Technische Prüfrunde durchgeführt, uneingeschränkte Gesamt-/Releasefreigabe und persönliche Filmabnahme noch offen.

Acht Lockdateien, zwölf persönliche Einstellungen, sieben öffentliche Build-16-Artefakte erhalten. Kein Motorumbau, Commit, Push, Paket oder Release.

## 12.10.2026 – Schritt 7: Unabhängiger Kontrollplayer für fertige Übergänge

Auf Auftrag „ok dann 7) los :-)“ Prüfen-Aktionen für innere Übergänge ergänzt. Ein unabhängiges, wiederverwendbares libmpv-Fenster lädt die tatsächliche Ausgabe, startet nach erfolgreichem Laden/Seek drei Sekunden vor dem Übergang und bietet vorherigen/nächsten Schnitt, Play/Pause, Position und Lautstärke. Eigene Ausgabezeiten pro Abschluss, Originalplayer und Schnittliste erhalten; fehlende/defekte Dateien verständlich behandeln. Abbruch/Dispose vor HWND-Zerstörung, Wiederöffnung, Hauptfensterende und Navigation nach natürlichem Filmende abgesichert.

Lokaler **Build 23 RC3**, **0 Warnungen/Fehler**, **985/985 CAN-Tests** (22 zusätzliche Fälle) bestanden. Zwei echte libmpv-Kontexte unabhängig geprüft, anschließend **25 WPF-/Native-Kontrollen** mit synthetischem H.264/AAC-Video bestanden, ohne Bindungsfehler. [Prüfbericht und Grenzen](SCHNITTUEBERGAENGE-KONTROLLPLAYER-20261012.md). Persönliche Film-/Tonabnahme noch offen; keine neuen realen Motor-Schnittaufträge für diesen Schritt. Acht Lockdateien, zwölf persönliche Einstellungen und sieben öffentliche Build-16-Artefakte unverändert. Kein Commit, Push, Paket oder Release. Schritt 8 offen.

## 12.10.2026 – Schritt 6: Rechtsklick-Kontrolle und SVG

Auf Auftrag „6) gogogo“ Rechtsklick auf Anfang/Ende ergänzt: Originalposition −3/+3 Sekunden, auf Datei und unmittelbar angrenzende Filmstücke begrenzt; bei innen direkt berührenden roten Bereichen Hinweis statt ungültigem Sprung. Auswahl, Lupenkante und Schnittzeiten erhalten; keine automatische Wiedergabe. Linksklick und Text-/Editierfokus unverändert. SVG unter docs/images/schnittkontrolle-3sek.svg erstellt, vor heller/dunkler Umgebung geprüft und mit dem vorgegebenen Erklärungstext in README eingebunden.

Lokaler **Build 22 RC3**, **0 Warnungen/Fehler**, **963/963 CAN-Tests** (25 zusätzliche Fälle) bestanden; kompilierte Tabelle mit Rechts-/Linksklick-Ereignissen und simuliertem Player geprüft, einschließlich kurzer Filmstücke, Dateigrenzen, erhaltenem Zustand und vorhandener Tastaturnavigation. [Prüfbericht und Grenzen](SCHNITTKONTROLLE-3SEK-20261012.md). Kein realer Film-/Lupe-Praxistest oder automatisierte Bestätigung des Hinweisdialogs behauptet. Acht Lockdateihashes erhalten; keine persönlichen Einstellungen geändert. Kein Restore, Commit, Push, Setup oder Release. Schritt 7 noch nicht begonnen.

## 12.10.2026 – Schritt 5: Tabellen-/Timeline-Auswahl vereinheitlicht

Auf Auftrag „also los mit 5)“ erneuten Zeilenklick auch auf Anfang/Ende zur Abwahl gemacht. Grenzsprung bleibt unabhängig von Auswahl/Abwahl erhalten; gemeinsame Auswahlquelle und Kantenfreigabe beibehalten. Bisherige Nicht-Kanten-Fokusbehandlung erhalten, Text-/Editierquellen ausgenommen; Timeline-Bindung bei interaktiven Wertwechseln erhalten. Zeitkorrektur, Löschen und Frame-Lupe unverändert.

Lokaler **Build 21 RC3**, **0 Warnungen/Fehler**, **938/938 CAN-Tests** (14 zusätzliche Fälle) bestanden. Kompilierte Tabelle/Timeline mit simuliertem Player und echten WPF-Ereignissen geprüft: Start/Ende/Dauer, Wiederklick, Zeilenwechsel, exakte Sprünge, Bindung, Textfokus und native Tastaturnavigation; keine Schnittzeitänderung oder Bindungsfehler. [Prüfbericht und Grenzen](SCHNITTBEREICH-AUSWAHL-20261012.md). Acht lokale Lockdateihashes erhalten, keine persönlichen Einstellungen gespeichert. Kein Restore, Commit, Push, Setup oder Release. Persönliche Abnahme noch offen; Schritt 6 noch nicht begonnen.

## 12.10.2026 – Schritt 4: Getrennte Namensmasken-Bausteine

Auf Auftrag „4) gogogo“ S, Staffel, E, Folge und x einzeln in der Palette angeboten; führende Nullen erhalten. S/E nur mit zugehörigem Wert, x nur mit beiden Werten. Neue Standardmaske erzeugt **Ghostbusters S01E01 Hexenprobleme [19.09.2026]**; Datum aus OTR 26.09.19, Serienangaben ausdrücklich ergänzte Beispieldaten. Filmfall ohne Serienwerte bleibt ohne SE. Alte Masken und individuelle Präfixe unterstützt; bekannte Legacy-Paare im Editor geteilt, unveränderte Paare wieder in originaler Syntax gespeichert. Keine ungefragte Änderung gespeicherter Masken.

Lokaler **Build 20 RC3**, **0 Warnungen/Fehler**, **924/924 CAN-Tests** (43 zusätzliche Fälle) bestanden. Echter WPF-Editor mit Palette, Vorschau, synthetischen Drop-/Move-Ereignissen, Entf, Standard/Verwerfen und modalem Speichern/Abbrechen geprüft; Normal-/Mindestgröße, keine Bindungsfehler, ausschließlich isolierte Einstellungen. [Prüfbericht](NAMENSMASKEN-EINZELBAUSTEINE-20261012.md). Alle acht lokalen Lockdateihashes erhalten, keine persönlichen Einstellungen geändert. Kein Restore, Commit, Push, Setup oder Release. Persönliche Bedienabnahme noch offen; Schritt 5 noch nicht begonnen.

## 12.10.2026 – Schritt 3: Cutlist automatisch speichern

Auf Nutzerauftrag „ok dann 3)“ den zusätzlichen Cutlist-Dateispeicherdialog entfernt. Ausschließlich eingerichteten Ordner **Eigene Cutlists** verwenden; Originaldateiname plus .cutlist unverändert, kein Fallback und keine Ordneranlage. Überschreibfrage mit Nein als Vorgabe; geschützter temporärer Schreibweg erhält bestehende Dateien bei Fehlern. Schreibarbeiten im Hintergrund; Uploadpfad und Erfolgsmeldung erst nach erfolgreicher Speicherung. Ordnerprüfung aus Schritt 2 gemeinsam verwendet; Einstellungen-Hilfetexte angepasst, Lade-Dialoge und Motoren unverändert.

Lokaler Entwicklungsbuild **0.2.1 · Build 19 · RC3**, **0 Warnungen/Fehler**, **881/881 CAN-Tests** (21 zusätzliche Fälle) bestanden. Bytegleichheit, Original-/Schnittzuordnung, Rechte/Dateisperren, Konflikte und Aufräumen geprüft; kompilierten Cutlist- und Ordnerdialog mit isolierten Einstellungen geprüft. [Prüfbericht und Grenzen](CUTLIST-AUTOSPEICHERN-20261012.md). Erster Dateisperrtest erwartete eine andere Windows-Fehlerklasse; Erwartung korrigiert, Schutzprüfungen erhalten. Acht lokale Lockdateihashes erhalten. Kein Restore, Commit, Push, Setup oder Release. Persönliche Speicherabnahme noch offen; Schritt 4 noch nicht begonnen.

## 12.10.2026 – Schritt 2: Filmname editierbar, direktes Ausgabeziel

Auf Nutzerauftrag „2) go“ vollständigen Filmnamen im gemeinsamen Dialog frei editierbar gemacht; exakter Hilfetext und bewusste Neuerzeugung erhalten. Film-Dateispeicherdialog entfernt: ausschließlich konfiguriertes Verzeichnis „Geschnittene Videos“, einmal .mp4, strenge Namens-/Pfad-/Schreibprüfung, Originalschutz und ausdrückliche Überschreibfrage mit Nein als Vorgabe. Manueller Filmname bleibt getrennt von Cutlist-Namenszustand und gespeicherter Maske. Cutlist-Speicherdialog und beide Motorimplementierungen unverändert.

Lokaler Entwicklungsbuild **0.2.1 · Build 18 · RC3**, ohne Warnungen/Fehler, **860/860 CAN-Tests** (67 zusätzliche Fälle) bestanden; beide CAN-Motorservices mit simulierten Werkzeugen einschließlich Konflikten geprüft. Kompilierter WPF-Dialog mit echten Bindungen/Buttons bei Normal-/Mindestgröße geprüft, keine Bindungsfehler, isolierte Fenstereinstellungen. [Umsetzung und Prüfgrenzen](AUSGABENAME-DIREKTSPEICHERN-20261012.md). Initiale Testdaten-/ACL-Prüffehler korrigiert, keine Tests entfernt oder übersprungen. Acht lokale Lockdateihashes erhalten; kein Restore, Commit, Push, Setup oder Release. Persönliche neue Filmprobe noch offen; Schritt 3 noch nicht begonnen.

## 12.10.2026 – Schritt 1: Schaltflächen neu angeordnet

Auf Nutzerauftrag **„1) go“** die acht Schaltflächen exakt umgeordnet: Bereich löschen → Lokale Cutlist laden → Cutlist vom Server laden → MP4Box → otr-can → Cutlist erzeugen → Upload → Namensmaske. Nur MainWindow.xaml funktional geändert; vorhandene Beschriftungen, Click-Handler, Bindings und Aktivierungsregeln erhalten. WrapPanel beibehalten, zwei Abstände angepasst. Cutlist-Speichern bleibt eine eigenständige Aktion, keine neue zeitliche Voraussetzung.

Lokaler Entwicklungsbuild **0.2.1 · Build 17 · RC3**, **0 Warnungen/Fehler**, **793/793 CAN-Tests** bestanden, keine übersprungen. Gebautes MainWindow bei 960×780 und Mindestgröße 760×600 vermessen; alle acht Buttons vollständig angeordnet, visuelle Reihenfolge und Bindings geprüft. Kompilierte Buttons im unsichtbaren Vorschaufenster gerendert; keine Hauptplayerinitialisierung oder Speicherung von Benutzereinstellungen. Keine neue persönliche Klick-/Filmabnahme behauptet. [Plan und Nachweise](ENTWICKLUNGSPLAN-BEDIENUNG-20261012.md#umsetzungsstand--schritt-1-abgeschlossen). Alle acht Lockdateihashes erhalten. Kein Restore, Commit, Push, Setup oder Release; veröffentlichter Build 16 bleibt unverändert. Schritt 2 noch nicht begonnen.

## 12.10.2026 – Nächste Bedienungsrunde geordnet und analysiert

Gesammelte Nutzerwünsche in acht Schritten geordnet: Schaltflächen; freier Filmname und direktes Ausgabeziel; automatisches Cutlist-Speichern; Namensmasken; gemeinsame Auswahl; Rechtsklickkontrolle samt SVG; unabhängiger Kontrollplayer; Gesamtabnahme und gesonderter Kurztextabgleich. Gemeinsamer Motor-/Namensablauf, bisherige Dateinamen-Sanierung und Verzeichnis-Fallbacks, Cutlist-Schreibschutzbedarf, Anfang-/Ende-Auswahlpfad sowie libmpv-Instanzlebenszyklus untersucht. [Entwicklungsplan mit Bestandsaufnahme und konkreten Vorschlägen](ENTWICKLUNGSPLAN-BEDIENUNG-20261012.md). Noch keine funktionalen Änderungen; keine Builds, Pakete, Commits oder Veröffentlichung für diesen Planungsschritt. Vier lokale Produktions-Lockänderungen erhalten.

## 12.10.2026 – Build 16 RC3 veröffentlicht

Auf ausdrücklichen Nutzerauftrag **5) go :-)** um **12.10.2026 15:26:56 Uhr MESZ** als öffentliche Vorabversion veröffentlicht. CAN-Tag **v0.2.1-build16-rc3** verweist auf den gebauten Quellcommit **603d64d**; Motor **0.1.5 / 2a47462**. Alle **sieben Uploads**, Größen, GitHub-SHA-256-Digests, Release-Text und Quellziel vor und nach Freigabe geprüft. **793/793 CAN-Tests**, **44/44 Rust-Tests**, 249 Portable-Dateien geprüft; gemeldete persönliche Setup-/VM-/Portable-Prüfungen positiv. Bekannter PTS-Befund und weitere Prüfgrenzen bleiben erhalten. [Öffentliches Release](https://github.com/jmagull/cut-assistant-next/releases/tag/v0.2.1-build16-rc3), [Veröffentlichungsnachweis](RELEASE-PUBLICATION-BUILD16-RC3.md). Pakete und Prüfsummen unverändert, vier vorbestehende Produktions-Lockdateiänderungen nicht übertragen.

Nach Veröffentlichung nur aktuelle Dokumentation ergänzt, ohne Neubuild oder Änderung der freigegebenen Archive. Frühere Releases bleiben unverändert. Lokale Belege: .build/release-build16-RC3/GITHUB-DRAFT-PROOF.json, GITHUB-PUBLISHED-PROOF.json, UPLOAD-EXPECTED.json und UPLOAD.log.

## 12.10.2026 – Portable-ZIP mit beiden Motoren in der VM bestätigt

- Nutzer bestätigt **„VM und zip: / MP4Box check / otr-can check“**. Positive Portable-Funktionsprüfung mit beiden Motoren übernommen. Zusammen mit frischer Setup-VM-Installation und Deinstallation sind die gemeldeten praktischen Paketprüfungen erfolgreich abgeschlossen.
- Beide beigefügten Texte sind identische MP4Box-Protokolle. Sie zeigen einen neuen Lauf mit anderer temporärer Arbeitsdatei und anderen Segmentdateien: Stream-Copy-Vorbereitung, exakte Videopaketprüfung, sechs erfolgreiche Bereiche und vollständiges Zusammenfügen bis „Fertig.“. Kein zusätzliches otr-can-Protokoll; Erfolg aus ausdrücklicher Nutzerbestätigung, keine neuen Samplezahlen/Laufzeiten oder VM-Dateihashes behauptet.
- [Paketprüfbericht](RELEASE-BUILD16-RC3-RESULT.md), README, Status und lokale Paketnotizen aktualisiert. Keine zusätzliche detaillierte Portable-Bild-/Tonmessung, kein frisches Profil oder gesonderter Überinstallationstest daraus abgeleitet. Frühere ausführliche Setup-Filmabnahme und bekannter PTS-Befund erhalten.
- Nur Dokumentation geändert; kein Neubuild, Commit, Push oder Release. Pakete, Quellarchive, Build 16, Prüfsummen und acht lokale Lockdateien erhalten. Belege unter .build/release-build16-RC3. Nächster separater Schritt: Veröffentlichung nach Nutzerauftrag.

## 12.10.2026 – Frische VM-Installation, beide Motoren und Deinstallation bestätigt

- Nutzer meldet **„setup frisch bei VM / MP4Box check / ot-can check / Deinstallation check :-)“**. Frische VM-Installation des aktuellen Setup-Pakets, beide Motoren und Deinstallation positiv zurückgemeldet.
- Zugehöriges Protokoll betrifft MP4Box mit Teufelsbrigade-AVI (H.264/720×576/25 fps, MP3-Stereo/48 kHz): verlustfreie Vorbereitung mit exakter Videopaketprüfung, sechs erfolgreiche Bereichsschnitte und vollständiges Zusammenfügen bis „Fertig.“. PTS-Warnungen weiterhin vorhanden; Motorgrenzen nicht geändert.
- otr-can und Deinstallation aus ausdrücklicher Nutzerbestätigung übernommen. Kein zusätzliches natives Protokoll, keine neuen Samplezahlen/Laufzeiten oder unabhängigen VM-Dateihashes sowie keine neue detaillierte Bild-/Tonbewertung behauptet. Frühere Setup-Abnahme mit „alles top“ separat erhalten.
- [Paketprüfbericht](RELEASE-BUILD16-RC3-RESULT.md), Status, README und lokale Paketnotizen aktualisiert. Portable bleibt nächster Pakettest; Überinstallation nicht gesondert als eigener Test bestätigt. Code, Einstellungen, Pakete, Buildnummer 16 und Prüfsummen erhalten; kein Neubuild, Commit oder Release. Belege unter .build/release-build16-RC3.

## 12.10.2026 – Setup-AVI-Lauf persönlich bestätigt und Motorpfad angepasst

- Neues vollständiges Teufelsbrigade-Protokoll: AVI mit H.264/MP3 wird ohne Neukodierung nach MP4 umgepackt, tatsächliche Arbeitsquelle einmal indexiert und mit otr-can 0.1.5 geschnitten. Sechs Bereiche, 182.574 Videopakete und 350.542.080 decodierte Samples/48 kHz, einmalige MP3→AAC-LC-Kodierung und finaler CAN-Abschluss erfolgreich.
- Nutzer ordnet den Lauf ausdrücklich **„setup Build 16“** zu und bestätigt **„Anfang, Ende, Schnitte, Bild, Ton alles top :-)“**. Persönliche positive Setup-Anwendungs-/Filmprüfung dokumentiert; keine neue quantitative Synchronitäts-, Ausgabehash- oder Voll-Videoprüfung daraus abgeleitet. Übergangspositionen unverändert zum vorherigen Test.
- Installierte Version 0.2.1.16 und alle 249 erklärten Paketdateien bytegenau zum Paketsatz geprüft. Motor-Einstellung zeigte noch auf unseren Entwicklungspfad; installierte EXE ist bytegleich. Über CANs Einstellungsverwaltung auf installierte EXE umgestellt, vorherige Einstellung gesichert, Indexer und alte EXE erhalten. Übermittelter Schnitt lief vor Umstellung; keine erneute Filmverarbeitung ausgeführt.
- [Paketprüfbericht](RELEASE-BUILD16-RC3-RESULT.md), Status, README und lokale Paketnotizen aktualisiert. PTS-Warnungen beim Remux und vorbestehender technischer Befund bleiben offen. Überinstallation/frische VM nicht aus „Setup“ abgeleitet; Portable, MP4Box-Paketlauf und Deinstallation bleiben offene Prüfungen.
- Nur Dokumentation und reversible Motorpfadeinstellung aktualisiert; kein Code-/Paketneubau, keine Commits oder Veröffentlichung. Build 16, Prüfstand 793 CAN-/44 Rust-Tests sowie Quellen-/Artefakthashes erhalten. Protokoll und Prüfwerte im ignorierten .build/release-build16-RC3.

## 12.10.2026 – Setup und Portable Build 16 RC3 gebaut, Schritt 3

- Nutzer gibt ausdrücklich Schritt 3 frei. Paketbau aus eingefrorenen CAN-Quellen **603d64d** mit BuildNumber 16/RC3 und vorbereitetem 0.1.5-Motorpaket. Ausschließlich im exportierten Quellbaum gesperrt wiederhergestellt, gebaut, getestet und veröffentlicht (lokales dotnet Publish, keine öffentliche Veröffentlichung).
- Build **0 Warnungen/0 Fehler**, **793/793 CAN-Tests**; Inno Setup 7 kompiliert Setup erfolgreich. Portable-ZIP entpackt und alle **249 Dateien** vollständig per Manifest geprüft. Dateiversion 0.2.1.16 und RC3-Metadatum ohne GUI-Start bestätigt; tatsächliche Motor-EXE meldet 0.1.5 und MP3-Fähigkeit.
- Sechs Binär-/Quellenartefakte plus SHA256SUMS.txt bereit: Setup, Portable, CAN-/Motorquellen und unveränderte libmpv-Quellen-/Relink-Archive. Sämtliche Artefakthashes geprüft; getestete EXE und Motorquellen erhalten. Keine externen FFmpeg-/ffprobe-/MP4Box-/FFMS2-Werkzeuge zusätzlich beigefügt.
- Alle acht lokalen und acht exportierten CAN-Locks gegen Ausgangshashes unverändert; alle manifestierten Quellen unverändert, Zähler bleibt 16. Frühere Pakete erhalten. [Prüfbericht](RELEASE-BUILD16-RC3-RESULT.md) und lokale Paketnotizen nach Paketbau ergänzt; diese Berichte gehören nicht zum eingefrorenen Quellenarchiv.
- Keine Appinstallation, neue persönliche Paket-/Filmabnahme, Push, Tags oder öffentliche Veröffentlichung. Nächster Schritt: Paketprüfung in installierter/entpackter Umgebung, danach persönliche Abnahme. Vorbestehender Video-PTS-Befund und Motor-Reproduzierbarkeitsgrenze bleiben dokumentiert.

## 12.10.2026 – Quellen für Build 16 RC3 lokal gesichert, Schritt 2

- Nutzer gibt ausdrücklich Schritt 2 frei. Sieben Motoränderungen als **2a47462**, 18 CAN-Änderungen als **603d64d** lokal gesichert; vier vorbestehende Produktions-Lockdateiänderungen außerhalb der Commits erhalten. Keine Übertragung oder Tags.
- Quellen direkt aus diesen Commits exportiert, ohne Überlagerung: CAN 464 manifestierte Dateien, Motor 25; ZIPs mit allen Snapshot-Dateien bytegenau verglichen. Alle acht exportierten CAN-Locks entsprechen nach reiner Zeilenendennormalisierung dem Quellcommit; alle acht lokalen Ausgangshashes unverändert.
- 0.1.5-Motorpaket mit unveränderter getesteter EXE, Quellen, MPL-/Autorenhinweisen, Lizenztexten für 40 unveränderte Windows-Crates und Herkunftsnachweis vorbereitet. Exportierte Motorquellen offline gebaut und **44/44 Tests** bestanden. Kontrollbuild nicht bytegleich; beide Hashes dokumentiert, getestete EXE beibehalten.
- Echter Motorblock aus dem eingefrorenen CAN-Paketskript akzeptiert das echte vorbereitete Motorpaket, einschließlich Versions-/MP3- und Kopierprüfungen. Kein Produktions-Restore, CAN-Neubuild, Publish, Setup oder Portable erstellt. Buildnummer 16 und CAN-Prüfstand 793/793 erhalten; Film-/Zeitstempelbefund unverändert.
- [Quellen-/Prüfbericht](QUELLSTAND-BUILD16-RC3-20261012.md) und Abschlussstatus in separatem Dokumentationscommit gesichert. Dieser Nachweis liegt nach dem Quellenexport und gehört nicht zum eingefrorenen Archiv. Für Schritt 3 bleibt Quellcommit **603d64d** maßgeblich. Lokale Eingaben unter .build/quellstand-build16-20261012/PACKAGE-INPUTS.json.

## 12.10.2026 – Paketbau für otr-can 0.1.5 vorbereitet, Schritt 1

- Nutzer gibt ausdrücklich Schritt 1 frei. Paketskript auf zentrale Sollversion 0.1.5 mit passendem Quellenarchiv und Snapshot-/Provenienzvergleich umgestellt. Zusätzlich die tatsächliche kopierte Motor-EXE auf die MP3-Fähigkeit geprüft; bestehende Prüfsummen- und Pfadschutzprüfungen erhalten, Motor weiterhin optional.
- Installationshinweise nennen 0.1.5, Pfadprüfung nach Überinstallation, experimentelle AVI-Verarbeitung und einmalige verlustbehaftete Tonkodierung. Neue gezielte PowerShell-Prüfung verwendet den tatsächlichen Motorblock ohne Restore/Publish/Inno-Setup-Aufruf.
- Je 10 Fälle unter PowerShell 7 und Windows PowerShell 5.1 bestanden. Erster Syntaxfehler im Prüfhelfer vor den Testläufen korrigiert. CAN-Release-Rebuild **Build 16**, 0 Warnungen/Fehler, **793/793 Tests**; Anwendungscode und Rust-Motor unverändert, keine Medienprüfung wiederholt. Alle acht CAN-Lockdateien per SHA-256 unverändert; vier vorbestehende Produktionsänderungen erhalten.
- [Detailbericht](PAKETBAU-OTR-CAN-015-20261012.md). Kein Commit, Quellen-Snapshot, Setup-/Portable-Paket oder Release erstellt. Nächster Schritt: Quellstand gezielt sichern und passende Motor-/CAN-Quellen vorbereiten.

## 12.10.2026 – AVI/MP3-Testfilm persönlich abgenommen

- Nutzer bestätigt die neue Teufelsbrigade-Ausgabe mit otr-can 0.1.5: **„anfang ende, alle schnitte, ton und bild prima :-)“**. Anfang, Ende, alle fünf Bereichsübergänge und Bild/Ton persönlich positiv geprüft.
- Ergebnispositionen zur Kontrolle zuvor aus dem tatsächlichen Schnittprotokoll berechnet: 00:24:48,200; 00:45:38,840; 01:05:41,600; 01:25:17,720; 01:50:13,080. Nominales Ende 02:01:42,960. Keine neuen Messwerte oder zusätzliche GUI-/Paketabnahme aus der Rückmeldung abgeleitet.
- Persönliche Filmabnahme im [Prüfbericht](AVI-OTR-CAN-MP3-20261012.md), README, Status, Nutzeranleitung und Motor-Dokumentation abgeschlossen. Die separat bestätigte vorbestehende Video-PTS-Auffälligkeit bleibt offen; kein grüner strenger Videodekodiernachweis daraus abgeleitet.
- Nur Dokumentation aktualisiert und Diff/Lockdateihashes geprüft. Code, EXEs, Einstellungen, Originale/Cutlist und Buildnummer 15 unverändert; keine erneuten Builds/Tests, kein Commit oder Release. Letzter automatisierter Stand 793 CAN-/44 Rust-Tests.

## 12.10.2026 – AVI/MP3 mit einmaliger Audiokodierung umgesetzt

- Nutzer beauftragt alle fünf Schritte der Bestandsaufnahme. Separater Motor 0.1.5: MP3-Eingang, AAC-LC-Ziel, feste Mono-/Stereobitraten und gezielte Fähigkeitserkennung. Bestehende AAC-/AC3-Verarbeitung erhalten; keine neuen Produktionsabhängigkeiten oder Änderungen am Video-Schnittalgorithmus.
- CAN verwendet die vorhandene Stream-Copy-Vorbereitung für geeignete H.264-AVI-Aufträge und übergibt die Arbeitsquelle für Analyse, einmalige Indexierung und Schnitt. Originalidentität, Keep-Snapshot, Namensmaske und Ausgabe erhalten. Benutzerhinweise erklären Experiment, einmalige Tonkodierung und Übergangs-/Synchronitätskontrolle.
- Release-Build 15 ohne Warnungen/Fehler; 793/793 CAN- und 44/44 Rust-Tests. Vier synthetische CAN-Aufträge mit sechs bytegenau geprüften PCM-Auswahlen und exakten nummerierten Videobildern. AAC-/AC3-Ausgabe bytegleich zur 0.1.4-Referenz; echte MP4Box-MP4-/AVI-Aufträge erfolgreich. Verzögerter MP3-Ton korrekt abgelehnt und bereinigt.
- Teufelsbrigade mit sechs unveränderten Cutlist-Bereichen über CAN-Dienste in 235,18 s geschnitten; eine Indexierung, 182.574 Videopakete und 350.542.080 Samples/48 kHz. PCM vor AAC-Kodierung unabhängig bytegenau zur Originalauswahl. Original und Cutlist unverändert, Arbeitsdaten bereinigt; persönliche Abnahme noch offen.
- Vertiefte Videodekodierung meldet ungeordnete PTS/DTS, erste Abweichung Frame 192. Dieselbe Folge bereits in der zuvor positiv geprüften AAC-Testausgabe; vollständiger komprimierter Videostream bytegleich. Befund offen dokumentiert, kein grüner Voll-Videonachweis behauptet und keine Schutzprüfung abgeschwächt. Synthetische AVI-/UDTA-Warnfälle und Korrekturen am Prüfhelfer ebenfalls eingeordnet.
- Lokalen Motorpfad über CANs eigene Einstellungsverwaltung auf 0.1.5 gestellt. Vorherige Einstellung unter .build/avi-mp3-20261012 gesichert; Indexer erhalten und alte installierte Motor-EXE per SHA-256 unverändert. Installierte öffentliche CAN-Ausgabe bleibt Build 13; neue AVI-Anbindung benötigt den lokalen Build 15.
- [Prüfbericht](AVI-OTR-CAN-MP3-20261012.md), README und Anleitung ergänzt. Alle acht CAN-Lockdateien per Ausgangshash unverändert; vier vorbestehende Produktionsänderungen erhalten. Kein Commit, Release oder Setup-Paket. Belege ausschließlich im ignorierten .build/avi-mp3-20261012.

## 11.10.2026 – Build 13 RC3 öffentlich als Vorabversion veröffentlicht

- Nutzer klärt „ok lets go“ ausdrücklich als **„Build 13 RC3 jetzt veröffentlichen“**. Veröffentlichung freigegeben; keine neue persönliche Build-13-Installations-/Portable-Abnahme daraus abgeleitet.
- GitHub-main vor der Übertragung geprüft; zwei lokale Commits ohne Force-Push übertragen. Annotierter Tag **v0.2.1-build13-rc3** zeigt auf den tatsächlich gebauten Quellcommit **c98041a066685414481ac46a3a6af8d105b085bd**, nicht auf den späteren Dokumentationscommit. Vier vorbestehende lokale Lockdateiänderungen außerhalb der Übertragung erhalten.
- Release-Text und sieben Dateien als Entwurf hochgeladen: Setup, Portable, CAN-/Motorquellen, libmpv-Quellen-/Relink-Pakete und SHA256SUMS.txt. Sämtliche Größen und GitHub-SHA-256-Digests sowie Release-Text und Quellziel geprüft; danach am **11.10.2026 um 18:07:42 Uhr MESZ** öffentlich als Vorabversion freigegeben. Erneute vollständige Digestprüfung bestätigt **isDraft: false**, **isPrerelease: true**, Release-ID 409771075 und Tag/Quellziel.
- Der öffentliche Tag-Endpunkt lieferte während des Entwurfs erwartungsgemäß kein Ergebnis; Entwurf stattdessen über die authentifizierte Release-Liste gelesen. Zeitstempel anhand des unveränderten ISO-UTC-Werts in Europe/Berlin umgerechnet. Keine Änderung an Paketen, Motor, Prüfsummen oder Version.
- [Veröffentlichungsnachweis](RELEASE-PUBLICATION-BUILD13-RC3.md) ergänzt, aktuelle README/Anleitung/Status/Merkliste/Testplan und Paketbericht auf RC3 umgestellt. Nur Dokumentation nach der Veröffentlichung verändert; kein erneuter Build/Testlauf notwendig, unveränderter Prüfstand 785 CAN-/40 zuletzt bestätigte Rust-Tests. Alte Releases, Build-12-Abnahme und lokale Einstellungen erhalten.

## 11.10.2026 – Build 13 RC3 lokal gesichert und neuer Paketsatz technisch geprüft

- Geprüften Quellstand mit AVI-Hinweis, Credits-Ergänzung, Motorpaketierung und bereinigter Dokumentation lokal als **c98041a066685414481ac46a3a6af8d105b085bd** gesichert. Vier vorbestehende src-Lockdateiänderungen außerhalb des Commits erhalten. Fester CAN-Quell-Snapshot mit 459 manifestierten Dateien, ohne Arbeitsbaumüberlagerung; daraus neue Pakete gebaut.
- Gesperrter Windows-x64-Restore, Release-Build und Publish erfolgreich; **0 Warnungen/0 Fehler im Build**, **785/785 CAN-Tests**, kein übersprungener Test. Setup mit Inno Setup 7 erstellt. Version 0.2.1, Build 13 und RC3 erhalten; kein weiterer Zähleranstieg durch Paketbau. Motor 0.1.4 unverändert, kein Rust-Neubau, letzter nativer Prüfstand 40 Tests.
- Vollständiges Portable-ZIP entpackt, alle **249 Dateien** und Quellenprovenienz geprüft. Sechs Release-Artefakte mit Quellen-/Relink- und Motorarchiven samt SHA256SUMS.txt vorbereitet. Motor-EXE/-Quellen sowie libmpv-Quellen-/Relink-Archive bytegleich erhalten; alle acht ursprünglichen Lockdateien und Build-12-Releasebestände per SHA-256 unverändert.
- Mit entpackten Paket-Assemblies Credits bei normaler/Mindestgröße und Hauptfenster mit echten libmpv-DLLs geprüft und Prüfbilder gesichtet: vollständiger KI-Text, korrekter Build-13-RC3-Titel, AVI-Hinweis, erfolgreiche Playerinitialisierung und reguläres asynchrones Schließen. Nur isolierte Fensterdaten geschrieben. Kein unveränderter CAN-Apphost-/VM-Installationsnachweis daraus abgeleitet.
- Künstlicher Zwei-Bereich-Schnitt über entpackte CAN-Services mit beiliegendem Motor: einmal indexiert, 90 tatsächlich decodierte Videobilder, AAC-Stereo und AC-3/5.1, vollständiger Decoderlauf und Aufräumen erfolgreich, Original-/Indexdaten unverändert. Ausgabe bytegleich zum Build-12-Pakettest; rund 2,9 s, kein Realfilm-Benchmark oder persönliche Bild-/Tonabnahme.
- [Build-13-Prüfbericht](RELEASE-BUILD13-RC3-RESULT.md), Status, Merkliste, Testplan und README nach dem Paketbau aktualisiert. Der Bericht gehört nicht zum eingefrorenen Quell-ZIP. Persönliche Build-12-Abnahme unverändert separat; kurzer persönlicher Build-13-Paketcheck und Veröffentlichung bleiben nächste Schritte. Kein Push, Tag oder Veröffentlichung.

## 11.10.2026 – Build 13 RC3: Quellstand sichern und neue Pakete vorbereiten

- Nutzer beauftragt nach Credits-Ergänzung und erfolgreichem Build-/Testlauf ausdrücklich den nächsten Schritt mit „ok lets go“: lokalen Quellstand sichern und aktualisierten RC3-Paketsatz erstellen.
- Der geprüfte Arbeitsstand einschließlich AVI-Hinweis, Motorpaketierung, Credits-Ergänzung und Dokumentationsabgleich wird lokal eingecheckt. Vier vorbestehende src-Lockdateiänderungen bleiben unverändert und außerhalb des Commits; für den gesperrten Paketbau gelten die eingecheckten Lockdateien. Der libmpv-Überblick beschreibt jetzt ebenfalls den bereits veröffentlichten September-Stack.
- Paketvorbereitung aus einem festen Git-Commit mit SOURCE-SNAPSHOT.json und SOURCE-FILES.sha256, Buildnummer 13 und RC3. Motor 0.1.4 und libmpv-Quellen-/Relink-Pakete bleiben unverändert. Ergebnisse werden nach dem Paketbau gesondert dokumentiert; persönliche Build-12-Abnahme wird nicht auf Build 13 übertragen. Kein Push, Tag oder öffentliche Veröffentlichung beauftragt.

## 11.10.2026 – September-Aufgaben abgeglichen und KI-Hinweis im Credits-Dialog ergänzt

- Den vom Nutzer mitgeteilten letzten Chatstand mit dem Arbeitsverzeichnis abgeglichen: Die September-Bereinigung war hier noch nicht enthalten. Merkliste und Testplan aktualisiert, Aufgabenpunkt 4 im Status abgeschlossen. Timeline-Klick, Dialoggrößen, GPL-3.0-or-later-Lizenzwahl, KI-Dokumentation und Build-12-Paketprüfung mit bestehenden Nachweisen eingeordnet. Juli-libmpv-Kandidat durch den geprüften, bereits mit RC2 veröffentlichten September-Stack abgelöst.
- Historische Build-6-Releasevorbereitung und libmpv-Lizenzprüfung mit Hinweisen auf spätere Veröffentlichungsnachweise versehen. Frühere technische Befunde, Prüfsummen und komponentenbezogene Lizenzbedingungen erhalten. Ein frisches Portable-Benutzerprofil nicht aus der allgemeinen ZIP-Abnahme abgeleitet.
- Die verbleibende echte Lücke geschlossen: CreditsDialog.xaml enthält jetzt den KI-Abschnitt mit dem unveränderten Wortlaut aus DANKSAGUNG.md. Zwei statische XAML-Absätze, bestehender Stil und Einrückung; keine neue Fachlogik, Abhängigkeit oder Änderung am Schnittmotor.
- Vorgeschriebener Release-Rebuild über tools/build.ps1 erfolgreich: **0.2.1 · Build 13 · RC3**, **0 Warnungen/0 Fehler**, **785/785 CAN-Tests** (Core 74, Cutlists 65, Media 125, App 521). Kein Rust-Neubau; letzter nativer Prüfstand unverändert 40 Tests. Erster Restore in eingeschränkter Umgebung endete ohne Diagnose/Output; Wiederholung mit Cachezugriff und deaktivierter Lockdateischreibung erfolgreich. Alle acht ursprünglichen Lockdateien per SHA-256 unverändert.
- Echter WPF-Dialog aus neu gebauter Assembly bei 780 × 720 und 540 × 400 gerendert und visuell geprüft: vollständiger umbrochener KI-Text, scrollbar, erreichbarer Schließen-Button, keine Bindungsfehler. Absatzinhalt exakt mit DANKSAGUNG.md verglichen; vorhandene OTR-Projektlinks und Navigationshandler geprüft. Keine persönlichen Einstellungen geschrieben. Belege im ignorierten .build/credits-ai-20261011.
- README, Anleitung und Status unterscheiden den neuen lokalen Build 13 vom unveränderten, persönlich abgenommenen Build-12-Paketsatz. Build 13 noch nicht paketiert oder persönlich als Installationspaket abgenommen; kein Commit, Push, Tag oder Veröffentlichung. Nächster Schritt: Quellstand sichern und neue Quellen-/Binärpakete für eine RC3-Ausgabe mit Credits-Ergänzung vorbereiten.

## 11.10.2026 – Separater ZIP-Test bestätigt, Paketvorbereitung abgeschlossen

- Nach der Setup-Deinstallation kündigt der Nutzer den separaten ZIP-Test an und bestätigt anschließend **„bei zip auch alles check“**, ergänzt um otr-can und „Durchs Feuer“. Positive persönliche Portable-Prüfung des zuvor beschriebenen Ablaufs mit beiden Motoren und Bild-/Tonkontrolle festgehalten.
- Kein separates ZIP-Schnittprotokoll oder neue Messwerte in dieser Nachricht übermittelt. Setup-Protokollwerte bleiben ihrem eigenen VM-Lauf zugeordnet; keine neuen Paket-/Samplezahlen, Hashes oder Laufzeiten für ZIP behauptet.
- Persönliche Paketabnahme des lokalen 0.2.1 · Build 12 · RC3-Satzes abgeschlossen. Aufgabenpunkt 3 im Status abgehakt; Punkt 4 (ältere Aufgabenlisten abgleichen) bleibt offen. Prüfbericht, README und aktuelle Anleitung sowie lokale Release-Hinweise aktualisiert.
- Nur Dokumentation und Diff-/Paketprüfsummenkontrolle; unveränderte Quell-/Binärarchive nicht neu gebaut. Code, Motor, Lockdateien, aktive EXEs und Buildnummer erhalten; kein Commit, Push, Tag, Version-1.0-Wechsel oder Veröffentlichung. Letzter automatisierter Stand 785 CAN-/40 Rust-Tests.

## 11.10.2026 – Build 12 RC3: VM-Deinstallation persönlich bestätigt

- Nach erfolgreicher Windows-11-VM-Installation, Schnitt mit beiden Motoren und persönlicher Bild-/Tonprüfung bestätigt der Nutzer **„deinstallation check“**. Deinstallation der Setup-Ausgabe damit erfolgreich zurückgemeldet.
- Status und Release-Prüfbericht einschließlich lokaler Kopie aktualisiert; für die persönliche Paketabnahme bleibt der separate Portable-Test offen.
- Nur Dokumentation geändert und Diff geprüft. Kein neuer Build/Testlauf, Commit, Push oder Veröffentlichung; Binär-/Quellpakete, Prüfsummen und Lockdateien erhalten. Letzter automatisierter Prüfstand 785 CAN-/40 Rust-Tests.

## 11.10.2026 – VM-Schnittergebnisse: Bild und Ton persönlich bestätigt

- Im Anschluss an den erfolgreichen Windows-11-VM-Test mit MP4Box und otr-can bestätigt der Nutzer **„ton und bild check“**. Positive persönliche Bild-/Tonbewertung der geprüften VM-Schnittergebnisse festgehalten.
- Status und Release-Prüfbericht einschließlich lokaler Berichtskopie aktualisiert. Für diesen Paketsatz bleiben die Deinstallation und der separate Portable-Test offen.
- Nur Dokumentation geändert und Diff geprüft; kein neuer Build/Testlauf, Commit, Push oder Veröffentlichung. Binär-/Quellpakete, Prüfsummen und Lockdateien erhalten. Letzter automatisierter Prüfstand 785 CAN-/40 Rust-Tests.

## 11.10.2026 – Build 12 RC3 in Windows-11-VM: Installation und beide Schnittmotoren bestätigt

- Nutzer bestätigt Installation, CAN-Werkzeugeinrichtung, Video laden, Cutlist laden sowie MP4Box und otr-can jeweils als „check“. Persönlicher VM-Nachweis für den aktuellen lokalen Paketsatz; Überinstallation/Versionsanzeige zuvor bereits bestätigt.
- Neues otr-can-0.1.4-Protokoll für Grey’s Anatomy / Durchs Feuer (HQ), Aufnahme 30.09.2026: eine FFMS2-Indexierung, drei abgeschlossene Behaltebereiche, Video-/Audio-/Mux- und abschließende CAN-Ausgabeprüfung erfolgreich. 60651 Video-Pakete mit rohen PTS/DTS, AAC-Stereo/48 kHz mit 116449920 decodierten Samples und kontinuierlichen PTS, Zielbitrate 165457 bit/s.
- Keep-Summe und Video-/Audiowerte ergeben nominal 40:26.040; Kontrollübergänge 19:26.600 und 30:57.880. Berechnung anhand des übermittelten Protokolls, keine unabhängige VM-Datei-/Hashprüfung oder Voll-Videodekodierung. Keine Laufzeit oder gesonderte persönliche Bild-/Tonbewertung mitgeteilt; Deinstallation und separater Portable-Test bleiben offen.
- Status und Release-Prüfbericht einschließlich lokaler Kopie sowie Tagebuch aktualisiert, Dokumentationsdiff geprüft. Binär-/Quellpakete, Prüfsummen, Motor und Lockdateien unverändert. Kein neuer Build/Testlauf, Commit, Push oder Veröffentlichung; letzter automatisierter Stand 785 CAN-/40 Rust-Tests.

## 11.10.2026 – Build 12 RC3: Überinstallation persönlich bestätigt

- Nutzer bestätigt **„Drüber installieren : check 0.2,1, 12, RC3“**. Erfolgreiche Überinstallation über die vorhandene Ausgabe und angezeigte Version 0.2.1 · Build 12 · RC3 dokumentiert.
- Nutzer kündigt anschließend den VM-Test an. Noch keine neue Rückmeldung zu VM-Installation, Filmschnitt, Ton, Deinstallation oder separater Portable-Ausgabe aus dieser Nachricht abgeleitet.
- Nur Status, Tagebuch und Release-Prüfbericht einschließlich lokaler Berichtskopie aktualisiert; Diffprüfung bestanden. Binär-/Quellpakete und Prüfsummen unverändert. Kein neuer Build/Testlauf, Commit, Push oder Veröffentlichung; letzter Prüfstand 785 CAN-/40 Rust-Tests.

## 11.10.2026 – Build-12-RC3-Paketsatz für die nächste Veröffentlichung vorbereitet

- Nach Klärung von „3) check“ beauftragt der Nutzer ausdrücklich **„Jetzt vorbereiten“**. Lokal Setup, Portable-ZIP, passende CAN-/Motorquellen, libmpv-Quellen-/Relink-Pakete und vollständigen Prüfsummensatz erstellt. Noch kein Tag, Commit/Push, GitHub-Release oder Version-1.0-Festlegung.
- tools/package-release.ps1 um optionales, manifestgeprüftes Motorpaket und Provenienz erweitert. otr-can 0.1.4 unter tools/otr-can, Original-EXE bytegleich erhalten. Motorquellen aus dem sauberen Rust-Commit, MPL-/Autorenhinweise und 40 Windows-Crate-Lizenzbestände direkt beigelegt; private Alt-/Decoder-/Vendorquellen nicht übernommen. Motor importiert VCRUNTIME140.dll: separate Microsoft-Visual-C++-x64-Laufzeit als Voraussetzung in Einrichtung und Anleitung ergänzt.
- Aus eingefrorenem CAN-Quellarchiv mit 458 Dateien gebaut; Basis 885538f plus benannte Arbeitsbaumänderungen, vier vorbestehende src-Lockänderungen ausgeschlossen und alle acht Original-Lockdateien unverändert. Gesperrter Windows-Restore erfolgreich, Release/Publish ohne Warnungen/Fehler, **785/785 CAN-Tests**. Motorquellen offline gebaut, **40/40 Rust-Tests**; Kontrollbuild nicht bytegleich zur beigelegten ursprünglichen EXE, keine bytegenaue Reproduzierbarkeit behauptet.
- Alle **249 Portable-Dateien** geprüft. Entpackte Paketdateien bestehen künstlichen Zwei-Bereich-Schnitt mit AAC-Stereo und AC-3/5.1, 90 tatsächlichen Videobildern, einer Indexierung, Original-/Indexerhaltung und vollständiger Bereinigung. Hauptfenster aus entpackten Assemblies und echten libmpv-DLLs initialisiert, Titel/AVI-Hinweis und reguläres Schließen mit isolierten Einstellungen geprüft; kein unveränderter CAN-Apphost-Start oder VM-Installationsnachweis daraus abgeleitet.
- Ersten Paketsatz wegen alter Buildnummer im Anleitungstext erhalten, korrigierten Quellstand neu gebaut. Wiederholung mit bereits vorhandenem Quellarchiv abgebrochen und korrigiert. Ersten WPF-Helferaufruf über dotnet wegen nativer Suchpfade auf eigenen EXE-Start umgestellt; erneute Prüfung bestanden und ausschließlich den ersten eigenen Restprozess beendet. Prüfverlauf und Paketgrenzen im [Release-Prüfbericht](RELEASE-BUILD12-RC3-RESULT.md).
- Persönlicher VM-Test von Setup/Deinstallation und separate Portable-/Filmabnahme dieses Kandidaten als nächster Schritt vorbereitet. Alter öffentlicher RC2-Satz, aktive Motor-/Referenz-EXEs und persönliche Einstellungen erhalten. Lokaler Entwicklungsstand weiterhin 0.2.1 · Build 12 · RC3; Rust-Repository sauber und privat.

## 11.10.2026 – Aufgabenpunkte 1 und 2 vom Nutzer abgeschlossen

- Nutzer bestätigt **„1) check / 2) check“**: weitere Praxistests für den aktuellen Motorstand sowie AVI-Sonderfälle/Originalwarnhinweis sind in der gemeinsam besprochenen Liste abgeschlossen. Der AVI-Hinweis wurde zuvor mit „prima :-)“ positiv bestätigt; die untaugliche alte Aufnahme bleibt ausdrücklich von Untersuchungen ausgeschlossen.
- Statusliste aktualisiert. Nächste Punkte sind die Vorbereitung der nächsten Veröffentlichung und der Abgleich älterer Aufgabenlisten. Die Rückmeldung enthält keine zusätzlichen Messdaten oder einzelnen Tonspurbeobachtungen; bestehende Prüfberichte bleiben erhalten.
- Nur Status und Tagebuch geändert, Diffprüfung bestanden. Kein neuer Build/Testlauf, Commit, Push oder Paket; letzter Prüfstand CAN 0.2.1 · Build 12 · RC3 mit 785/785 CAN-Tests, Rust-Motor 0.1.4 mit 40 Tests.

## 11.10.2026 – AVI-Originalhinweis umgesetzt und geprüft

- Tatsächlich erkanntes AVI zeigt nach erfolgreicher Analyse einen gelben **Hinweis zum AVI-Original** direkt unter dem geladenen Dateinamen. Der Text nennt mögliche Bildfehler, ungenaue Bildsprünge und Tonversatz bereits im Original; abweichende Endungen wie `.avi.mp4` werden erklärt. Sichtbarer Hinweis ohne zusätzliche Bestätigung; Bearbeitung bleibt möglich.
- Eigene reine Warnlogik in Core, Anzeigezustand im MainWindowViewModel und umbrochener Kasten in MainWindow.xaml. Keine Änderung an Schnittmotoren oder Cutlist-Fehlermetadaten und keine neue Abhängigkeit. Tatsächlicher Container entscheidet; echte MP4-Dateien erhalten auch mit `.avi` im Namen keine AVI-Warnung. Dateiwechsel, Folgefehler und Abbruch entfernen den alten Hinweis.
- **18 neue Tests, 785/785 CAN-Tests bestanden**. Formatierung der betroffenen C#-Dateien und Release-Build **0 Warnungen/0 Fehler**. Echter WPF-Test mit Testplayer und erfundenen Medieninformationen: normale/kleine Fenstergröße, vollständiger Textumbruch, scrollbar erreichbare Bearbeitung, AVI-/MP4-Wechsel und keine Bindungsfehler. Prüfbilder gesichtet; keine persönlichen Einstellungen geschrieben und keine realen Videos untersucht.
- Erster gesperrter Restore scheiterte an vorbestehenden Runtime-Identifier-Abweichungen in Test-Lockdateien. Restore mit deaktivierter Lockdateischreibung und separatem unbenutztem Lockpfad erfolgreich; alle acht Lockdateien per SHA-256 unverändert. Erster Build durch noch laufendes CAN gesperrt; nach vom Nutzer bestätigtem regulärem Schließen erfolgreicher Neubau. Erstprotokolle erhalten, kein Test entfernt oder verändert. Der erste einzelne Bannerausschnitt war durch seine Position im Fenster abgeschnitten; nur den lokalen Renderhelfer korrigiert, anschließend die WPF-Prüfung erneut erfolgreich ausgeführt und den vollständigen Ausschnitt gesichtet.
- Neuer lokaler Stand **0.2.1 · Build 12 · RC3**, regulärer Rust-Motor 0.1.4 unverändert. README, Nutzeranleitung, Status und Testplan aktualisiert; AVI-Warnhinweis aus den offenen Aufgaben entfernt. Alte untaugliche Aufnahme weiterhin ausgeschlossen. Vorbestehende Dokumentations- und Lockdateiänderungen erhalten; kein Commit, Push oder Veröffentlichung.
- Lokale Belege im ignorierten .build/avi-source-warning-20261011: BUILD.log, BUILD-FINAL.log, TESTS-FINAL.log, UI.log, UI-RESULT.json, AVI-normal.png, AVI-small.png, AVI-warning.png und LOCKS-BEFORE.json.

## 11.10.2026 – Untaugliches Original von „Wo die Liebe hinfällt“ nicht weiter untersuchen

- Nutzer stellt klar: **„Da war das Original schon untauglich, keine Mühe drauf verwenden :-) ich warte auf einen neuen Sendetermin“**. Die bisher dokumentierten Auffälligkeiten dieser Aufnahme bleiben als historische Beobachtung erhalten; die vorgeschlagene Untersuchung entfällt ausdrücklich.
- Status, Testplan und Nutzeranleitung um die persönliche Einordnung und den Verzicht auf weitere Arbeit an dieser Aufnahme ergänzt. Weitere AVI-Prüfungen beziehen sich auf neue geeignete Aufnahmen; der allgemeine AVI-Warnhinweis bleibt offen. Keine Suche oder Überwachung eines Sendetermins beauftragt.
- Nur Dokumentation geändert und Diff geprüft; keine Medienanalyse, Codeänderung, neuer Build oder Testlauf. Build 11/RC3, Motor 0.1.4 und vier vorbestehende Lockdateiänderungen erhalten. Kein Commit oder Push.

## 11.10.2026 – Brilliant Minds mit MP4Box: persönlich ohne Blitzer bestätigt

- Nutzer bestätigt zum übermittelten Schnittprotokoll: **„Einwand frei ohne Blitzer :-)“**. Positive persönliche Schnitt-/Bildbewertung für Brilliant Minds (HQ), Aufnahme vom 09.10.2026 um 21:05 auf 5plus.
- Protokoll zeigt MP4Box mit drei Behaltebereichen **733,200–1193,400 s**, **1844,080–3338,200 s** und **3987,000–4434,920 s**. Alle drei Teilstücke geschnitten, zusammengefügt und Dateischreiben mit **„Fertig.“** abgeschlossen. Keine otr-can-Ausführung in diesem Protokoll.
- Nominale Summe der Keep-Dauern **2402,240 s / 40:02.240**, rechnerische Übergänge bei **07:40.200** und **32:34.320**. Planwerte aus den protokollierten Grenzen; tatsächliche Ausgabedauer nicht unabhängig gemessen. Keine gesonderte Tonspur-/Synchronitätsprüfung oder Laufzeit mitgeteilt.
- Nur Tagebuch und Status ergänzt, Dokumentationsdiff geprüft. Code, Motoren, Einstellungen, Buildnummer und vier bestehende Lockdateiänderungen erhalten. Kein neuer Build oder Testschnitt; letzter gebauter Stand 767 CAN-/40 Rust-Tests. Kein Commit oder Push im Rahmen dieser Rückmeldung.

## 11.10.2026 – Chicago Fire mit 0.1.4: Bild und Ton persönlich bestätigt

- Nach dem Bildvergleich bestätigt der Nutzer abschließend: **„ton und bild beide ok :-)“**. Chicago Fire / Ein komischer Vogel ist damit persönlich in Bild und Ton positiv bewertet; zuvor bereits kein Blitzer am nativen Anfang gemeldet.
- Die Fenstergrößenübernahme ist im selben Schnittablauf ebenfalls als „check“ bestätigt. Status und Motor-Prüfbericht aktualisiert. Die sichtbare 40-ms-Differenz zwischen nominaler Dauer und Playeranzeige bleibt als dokumentierter Metadaten-/Anzeigebefund erhalten.
- Nur Dokumentation und Diffprüfung; keine Code-/Einstellungsänderung, neuer Build, Testschnitt, Commit oder Push. Letzter gebauter Stand 767 CAN-/40 Rust-Tests.

## 11.10.2026 – Chicago Fire: MP4Box-/otr-can-Bildanfang verglichen

- Nutzer ordnet die Bilder ausdrücklich zu: Bild 1 MP4Box, Bild 2 otr-can; bestätigt das otr-can-Ergebnis als **„ohne Blitzer“**. Am gezeigten MP4Box-Anfang ist TV-SPONSORING sichtbar, beim nativen Schnitt das NBC-Logo.
- Als persönliche positive Bildprüfung des Chicago-Fire-Schnitts mit Motor 0.1.4 festgehalten. Die Screenshots zeigen leicht unterschiedliche Abspielpositionen nahe dem Anfang; kein neuer automatischer Einzelbild- oder Originalvergleich daraus abgeleitet.
- MPC-HC zeigt für MP4Box 39:38.178 und für otr-can 39:37.200 an. Der Schnittplan/Protokollbefund ergibt nominal 39:37.160. Die 40-ms-Abweichung der nativen Player-Dauer ist als Anzeige-/Metadatenbefund festgehalten, ohne daraus ein zusätzliches decodiertes Bild abzuleiten. Keine neue persönliche Tonabnahme mitgeteilt.
- Nur Tagebuch, Status und Motor-Prüfbericht aktualisiert und geprüft; kein Code-/Einstellungswechsel, neuer Build, Testschnitt, Commit oder Push.

## 11.10.2026 – Fenstergrößen persönlich bestätigt, Chicago Fire mit 0.1.4 abgeschlossen

- Nutzer bestätigt im neuen Praxistest: **„Fenstergröße Übernahme : check“**. Die Größenwiederherstellung ist damit zusätzlich zur automatisierten Vier-Dialog-/Neustartprüfung persönlich positiv zurückgemeldet.
- Übermitteltes Chicago-Fire-Protokoll (Ein komischer Vogel, HD) zeigt Motor 0.1.4, eine FFMS2-Indexierung und einen Behaltebereich von 651,340 bis 3028,500 s. 118858 Video-Pakete und rohe PTS/DTS geprüft; AAC-Stereo und AC-3/6 Kanäle mit je 114103680 decodierten Samples bei 48 kHz und durchgehenden PTS. Finale Mux- und CAN-Ausgabeprüfung erfolgreich.
- Video-/Audiowerte passen zur Ergebnisdauer 2377,160 s / **39:37.160**. Nur ein Behaltebereich, keine inneren Keep-Übergänge. Noch keine persönliche Bild-/Tonabnahme und keine Laufzeit für diesen Film mitgeteilt.
- Nur Tagebuch, Status und beide Prüfberichte aktualisiert; Dokumentationsdiff geprüft. Code und Einstellungen erhalten, kein neuer Build/Testschnitt, kein Commit/Push. Letzter gebauter Stand: 767 CAN-/40 Rust-Tests.

## 11.10.2026 – Fenstergrößen der Schnittdialoge umgesetzt

- Auf Nutzerauftrag speichern Schneiden, Video vorbereiten und schneiden, Schneiden abgeschlossen sowie Cutlist erzeugen jetzt getrennt Breite/Höhe und Maximierung. Wiederherstellung beim nächsten Aufruf und nach Programmneustart; der größere Protokollbereich bleibt erhalten.
- Gemeinsame Größen-/Lebenszykluslogik, vorhandene Cutlist-Datei kompatibel erhalten, zusätzliche Dialogdateien im lokalen Einstellungsordner. Normale Rückkehrmaße bei Maximierung/Minimierung verwenden, keine minimierte Wiederöffnung, Bildschirmgrenzen beachten und erst nach tatsächlichem Schließen speichern.
- **767/767 CAN-Tests**, davon 14 neue Größen-/Speicherfälle; Release-Build **0 Warnungen/0 Fehler** im bisherigen Ausgabeordner. Alle vier echten WPF-Dialoge in zwei getrennten Prozessen geprüft, Maximierung/Minimierung, abgebrochener Schließversuch und altes Cutlist-JSON bestanden. Vergrößertes Protokollfenster gerendert und geprüft; persönliche Einstellungen isoliert.
- Eigene zu breite Textersetzung im Erstbuild korrigiert. Bestehender Prozessabbruchtest traf einmal auf gesperrte PID-Datei; gezielter und vollständiger Folgelauf bestanden, Test nicht geändert. WPF-Helfer für maximierte Fenster korrigiert; Erstprotokolle erhalten.
- Merkliste abgehakt, README, Status und Anleitung aktualisiert; [Prüfbericht](DIALOG-FENSTERGROESSEN-PRUEFBERICHT-20261011.md). Acht Lockdateien und Rust-Motor erhalten. CAN weiterhin 0.2.1 · Build 11 · RC3, Motor 0.1.4. Keine neue Abhängigkeit, kein Commit/Push.

## 11.10.2026 – Sicherung des geprüften CAN- und Rust-Stands freigegeben

- Nutzer gibt ausdrücklich Commit und Push für beide Repositories frei. CAN: native Frame-/Audio-Prüfberichte, zusätzliche Fortschrittsphasen, gegen Warnungsfluten robuste Protokollanzeige, Tests, persönliche Rückmeldungen und Fenstergrößen-Merkliste. Rust: regulärer Schnittmotor 0.1.4 und dokumentierte getrennte Versuchsquellen.
- Geprüfter Stand: CAN Release ohne Warnungen/Fehler, 753 CAN-/40 Rust-Tests, 24 gemeinsame Bild-/Audio-Grenzfälle; Radical über CAN technisch und persönlich positiv geprüft. Nur Dokumentationspräzisierungen vor der Sicherung, keine erneuten unveränderten Builds/Tests.
- Die vier vorbestehenden CAN-Lockdateiänderungen bleiben uncommittet und unverändert. Keine EXEs, Filme, PCM-/Indexdateien, Buildausgaben, lokalen Einstellungen oder Diagnosewerkzeuge eingecheckt.
- Ziel sind die jeweiligen main-Zweige bei GitHub: jmagull/cut-assistant-next und das weiterhin private jmagull/otr-native-poc. Der ursprüngliche Codeberg-upstream bleibt unangetastet. CAN bleibt 0.2.1 · Build 11 · RC3; kein Tag, Paket oder Release erstellt.

## 11.10.2026 – Radical: Stereo auch im Original lauter als 5.1

- Nutzer bestätigt zum vorgeschlagenen Originalvergleich: „ist im Orginal auch so :-)“. Der wahrgenommene Lautstärkeunterschied bestand bereits vor dem Schnitt.
- Positive persönliche Schnittabnahme bleibt: Übergang sauber, Ton synchron. Status und Radical-Prüfbericht um den Originalvergleich ergänzt. Keine Pegelanpassung erforderlich aus dieser Beobachtung abgeleitet.
- Nur Dokumentation, Diffprüfung bestanden. Kein Code-/Einstellungswechsel, neuer Build, Testschnitt, Commit oder Push.

## 11.10.2026 – Radical mit 0.1.4: Übergang sauber, Ton synchron

- Persönliche Rückmeldung des Nutzers zum neuen direkten CAN-Schnitt: „übergang ist sauber, ton ist synchron“. Die angekündigte Bild-/Tonprüfung ist damit positiv zurückgemeldet.
- Zusätzliche Beobachtung: Stereo klingt lauter als 5.1. Als wahrgenommener Pegelunterschied festgehalten; keine dB-/Loudnessmessung und kein Nachweis, dass dieser Unterschied erst durch otr-can entstanden ist. Unterschiedliche Abmischungen, AC-3-Lautstärkemetadaten und der Player-Downmix sind mögliche Erklärungen; Vergleich mit den Originalspuren im selben Player bleibt offen.
- Status und [Radical-Prüfbericht](OTR-CAN-RADICAL-KORREKTUR-20261011.md) aktualisiert. Nur Dokumentation; keine automatische Pegelanpassung, keine Code-/Einstellungsänderung, kein neuer Build oder Testschnitt. Letzter gebauter Stand 753 CAN-/40 Rust-Tests; kein Commit/Push.

## 11.10.2026 – Fenstergrößen vorgemerkt, Radical direkt über CAN abgeschlossen

- Nutzer wünscht für den nächsten Lauf gespeicherte Fenstergrößen der Schnittdialoge, insbesondere des Fortschritts-/Protokollfensters **Video vorbereiten und schneiden**. In Setup-Merkliste und Status ergänzt, zusätzlich zur bereits vorgemerkten Größe von Cutlist erzeugen. Noch keine Fensterpersistenz implementiert.
- Neues vom Nutzer übermitteltes Protokoll bestätigt den direkten CAN-Schnitt mit Motor **0.1.4** am Radical-Original: eine FFMS2-Indexierung, 350454 Video-Pakete, AAC-Stereo und AC-3/6 Kanäle mit je 336435840 decodierten Samples / 48 kHz und durchgehenden PTS, erfolgreiche Mux-/CAN-Prüfung. Ausgabe im persönlichen Zielordner erfolgreich abgeschlossen.
- Übergang 57:26.860, Ende 1:56:49.080. Nutzer prüft das Video jetzt; persönliche Bild-/Tonabnahme noch offen. Keine Laufzeit aus dem neuen Nutzerlauf abgeleitet.
- Nur Merkliste, Status, Tagebuch und [Radical-Prüfbericht](OTR-CAN-RADICAL-KORREKTUR-20261011.md) aktualisiert; Dokumentationsdiff geprüft. Kein Code-/Motor-/Einstellungswechsel, kein neuer Build oder Testschnitt und kein Commit/Push. Letzter gebauter Prüfstand: 753 CAN-/40 Rust-Tests.

## 11.10.2026 – Radical: Protokollflut blockiert UI, Audiofilterzustand korrigiert

- Nutzer meldet Stillstand nach 42 s während Originalton-Vorbereitung. Motor bereits beendet, CAN-UI-Thread im synchronen TextBox-Scroll-/Layoutpfad; gesichertes Warnprotokoll mit mehreren hunderttausend DTS-Korrekturen. 0.1.3-Lauf separat reproduziert und korrekt abgelehnt.
- CAN puffert Prozessmeldungen, übernimmt sie gebündelt und zeigt nur einen begrenzten Protokollausschnitt; vollständiger Inhalt kopierbar. Scrollen auf späteren Dispatcher-Schritt verlegt, lange Statusfehler begrenzt, vollständige Gründe erhalten. **753 CAN-Tests**, Release ohne Warnungen/Fehler. Echter WPF-Replay mit 807910 Zeilen / 50447542 erhaltenen Zeichen bleibt bedienbar; Fehler und Schließen sichtbar.
- AC-3-Downmixdaten wechseln an Film-/Werbegrenzen und veranlassen FFmpeg zur Filter-Reinitialisierung. Begrenzung bis letzte Behaltegrenze allein reicht nicht. Separater Versuch erhält zusätzlich Audiofilterzustand mit -reinit_filter:a 0; kein Drop von Samples, keine unterdrückten Zeitstempelwarnungen.
- **40 Rust-Tests**, Format-/Releaseprüfung, erneut **24 exakte Bildfälle mit beiden Tonspuren**. Radical im Versuch: 350454 Video-Pakete / 50 fps, AAC-Stereo und AC-3/6 Kanäle mit je 336435840 Samples / 48 kHz, kontinuierliche PTS, finaler Mux identisch zu Einzelstufen. Unabhängige Original-Sampleauswahl vor Kodierung für beide Spuren bytegenau; Original-AC-3-Warnung des unabhängigen Decoders erhalten.
- Als regulären Motor **0.1.4** separat gebaut; 0.1.3 und Referenzen erhalten. Regulärer Radical-Auftrag über CAN bestanden: 247,08 s / rund 4:07 min, genau eine Indexierung, Original-/Indexerhaltung und vollständige Bereinigung; MP4 bytegleich zum Korrekturversuch. Danach Motorpfad über CANs Einstellungsverwaltung auf 0.1.4 gestellt, bisherigen Pfad gesichert und FFMS2-Pfad erhalten. CAN bleibt **0.2.1 · Build 11 · RC3**; Details und Abschluss im [Radical-Korrekturbericht](OTR-CAN-RADICAL-KORREKTUR-20261011.md). Persönliche Kontrolle der neuen Datei folgt, kein Commit/Push oder Release.

## 11.10.2026 – Torchwood / Vergiftet: regulären 0.1.3-Schnitt persönlich bestätigt

- Nutzer schneidet die HQ-Aufnahme Torchwood__Vergiftet_26.09.28_23-05_tele5_75_TVOON_DE.HQ.mp4 direkt über CAN mit regulärem Motor 0.1.3 und drei Behaltebereichen. Übermitteltes Abschlussprotokoll zeigt eine FFMS2-Indexierung, Video-/Audio-/Mux-Prüfung und erfolgreichen CAN-Abschluss.
- Protokoll: 77956 Video-Pakete bei 25 fps und eine AAC-Stereospur mit 48 kHz / 149675520 decodierten Samples. Beide entsprechen 3118,240 s / 51:58.240; AAC-Zielbitrate 164300 bit/s. Berechnete Übergänge im Ergebnis 15:03.640 und 36:12.280.
- Persönliche Rückmeldung nach der Videoprüfung: „kein Blitzer, ton ist top :-)“. Positiver zusätzlicher Realfilm-/HQ-Nachweis mit einer Tonspur für den regulären 0.1.3-Stand. Keine Laufzeit mitgeteilt; keine getrennte Mehrtonspur-Abnahme daraus abgeleitet.
- Nur Tagebuch, Status und [0.1.3-Prüfbericht](OTR-CAN-0.1.3-PRUEFBERICHT.md) ergänzt, Dokumentationsdiff geprüft. Kein neuer automatisierter Testschnitt/Build, keine Code-/Versions-/Einstellungsänderung, kein Commit/Push. Letzter gebauter Prüfstand 40 Rust-/750 CAN-Tests.

## 11.10.2026 – Korrigierten Bild-/Tonmotor 0.1.3 regulär in CAN übernommen

- Nach positivem gemeinsamen Pines-Test wählt der Nutzer ausdrücklich die vollständige Audio-Neukodierung. Video- und Audio-Korrekturen zunächst in experiments/combined-engine zusammengeführt, anschließend als regulärer can-engine 0.1.3 übernommen; normale CAN-CLI, kein Versuchsschalter. Alle Tonspuren einmal durchgehend kodieren, Codec/Layout/Rate/Zielbitrate erhalten; zusätzliche verlustbehaftete Kodierung und Laufzeit bewusst dokumentiert.
- **40/40 Rust- und 750/750 CAN-Tests bestanden**; formatiert und separate Release-Builds, CAN ohne Warnungen/Fehler. Sechs neue Audio-/Mux-Phasen in der Fortschrittsanzeige übersetzt und getestet; Originalprotokoll erhalten, keine geratenen Gesamtprozente.
- Gemeinsamer Versuch besteht 24 exakte nummerierte Bildfolgen mit zwei Audio-Spuren; 25/50 fps, 44,1/48 kHz, Stereo und sechs Kanäle. Regulärer Normal-/Vollvideo-Prüfmodus liefert bytegleiche Dateien.
- Regulärer Motor über CANs tatsächliche Motorfabrik/Schnittdienst geprüft: genau eine Indexierung/ein Motoraufruf, unveränderte Indizes und Originale, Unicode-/Leerzeichenpfad ohne Werkzeuge im PATH, vollständige Bereinigung. Pines-Auftrag **213,24 s / rund 3:33 min** inklusive Indexierung und CAN-Prüfung; vollständige Ausgabe bytegleich zur persönlich bestätigten Pines-Testdatei v3. 137625 Bilder, beide Tonspuren je 264240000 Samples / 5505,000 s.
- CAN-Motorpfad über die eigene Einstellungsverwaltung auf den separaten regulären 0.1.3-Build gestellt; bisherigen Pfad gesichert, FFMS2-Pfad erhalten. MP4Box bleibt Standard. CAN weiterhin **0.2.1 · Build 11 · RC3**, acht Lockdateien und frühere EXEs erhalten. Keine neuen Abhängigkeiten, kein Commit/Push oder Paket.
- README, Anleitung, ADR-017, Status, Rust-Dokumentation und [Prüfbericht](OTR-CAN-0.1.3-PRUEFBERICHT.md) aktualisiert. Nach Neustart Aktivierung und Abschlussprüfung beendet. Weitere reale Formate/getrennte Tonspurkontrollen und Paket-/Installationsabnahme bleiben vor einer 1.0-Veröffentlichung nötig.



## 11.10.2026 – Gemeinsamer Pines-Testfilm: Bild und Ton persönlich bestätigt

- Nutzer bestätigt: „ok bild und ton passen einwandfrei zusammen :-)“. Positive persönliche Bild-/Ton-Synchronitätsbewertung der gemeinsamen Testdatei Pines-frame-audio-test-v3.mp4 festgehalten. Keine ausdrückliche getrennte Abnahme jeder Tonspur oder allgemeine Releasefreigabe daraus abgeleitet.
- Audio-Prüfbericht und Status aktualisiert. Die geprüfte vollständige Audio-Neukodierung bleibt eine bewusste Qualitäts-/Laufzeitentscheidung vor einem einheitlichen nativen Auftrag und einer CAN-Übernahme.
- Nur Dokumentation und lokaler Rückmeldungsbeleg ergänzt; Code, Filme, Motorpfad, Version, Build und Lockdateien erhalten. Keine erneuten unveränderten Builds oder Tests; kein Commit/Push.


## 11.10.2026 – Audio-Spuren samplegenau geprüft, gemeinsame Pines-Testdatei erstellt

- Neuer getrennter Rust-Versuch experiments/audio-continuity / otr_can_audio_test.exe, expliziter --audio-experiment-Schalter. Originalton einmal mit vollständiger Dekodiervorgeschichte lesen, Keep-Samples je Spur als PCM zusammenfügen und jede komplette Spur einmal kodieren. **Vollständige verlustbehaftete Audio-Neukodierung**, keine bitgleiche ursprüngliche Tonübernahme oder CAN-Umstellung.
- 31/31 Rust-Tests, Formatprüfung und Release-Build bestanden. 35 synthetische Aufträge / 70 Tonspuren mit Mono, Stereo, 5.1(side), 25/50 fps und 44,1/48 kHz: PCM vor Kodierung bytegleich zur unabhängig ausgewählten Original-Samplefolge; Ergebnis-Samplezahl und rohe PTS lückenlos. Geeignete unregelmäßige Signale: keine Kanalvertauschung, 155/160 Korrelationsmaxima bei null, fünf LFE-Abweichungen bis zwei Samples / 0,0417 ms. Kodierverluste und Grenzen der ersten periodischen Prüftöne ausdrücklich dokumentiert.
- Pines-Audio: beide 48-kHz-Stereospuren je 264.240.000 Samples / 5505,000 s, vollständige PCM-Referenzen unabhängig bytegenau bestätigt. Audio-Prüflauf 168,6 s inklusive kompletter Dekodierung/Kodierung/Prüfung; kein Produktionsbenchmark. AAC-Ziel 163535, gemessen 163499 bit/s; AC-3 384000 bit/s.
- Gemeinsame Pines-Testdatei v3 mit zuvor geprüftem Video: 137.625 Bilder und beide Tonspuren exakt 5505,000 s. Erster Copy-Mux verlängerte AC-3 um 896 Samples; Präsentationsende ausdrücklich erhalten und AC-3-Rahmengröße gesetzt. Finale Muxausgabe ohne Warnung. Sämtliche Pakete, rohe Zeiten, Flags/Padding und Decoder-Konfigurationen identisch zu den geprüften Einzelreferenzen.
- [Audio-Prüfbericht](OTR-CAN-AUDIO-PRUEFBERICHT-20261011.md) mit Belegen, Prüfsummen, persönlicher Abnahme und Qualitäts-/Laufzeitentscheidung vor Übernahme. Noch kein einheitlicher produktiver CAN-Motor; vorbereitete Video-/Audio-Referenzen im diagnostischen Skript zusammengeführt. Eigene Prüfhelferfehler behoben und Erstprotokolle erhalten.
- Aktiver Motor 0.1.2, CAN 0.2.1 · Build 11 · RC3, Produktionsquellen, Lockdateien, Referenzen und Einstellungen erhalten. Private Zwischenordner bereinigt, ausdrücklich benannte PCM-Belege im ignorierten .build/audio-fix-20261011 behalten. Kein Commit, Push oder Branchwechsel. Regulärer Teststand 743 CAN-/25 Rust-Tests.


## 11.10.2026 – Getrennte Video-Testvariante korrigiert die Framefolge

- Freigegebener begrenzter Versuch im Rust-Repository experiments/frame-boundaries, eigene otr_can_frame_test.exe und ausdrücklicher --video-only-Schalter. Regulärer Motor 0.1.2 und CAN-Pfad erhalten. Neue halboffene Planung, tatsächliche IDR-Prüfung, exakte Video-Paketanzahl, geprüfter IDR-Vorlauf und getrennte Video-Zusammenfügung mit erhaltenen PTS; FFmpeg-Warnungen werden nicht als sauberer Erfolg übergangen.
- **31/31 Rust-Experimenttests**, Formatprüfung und Release-Build ohne Compilerwarnungen/Fehler. Finale EXE besteht **16/16 ursprüngliche Bildfälle** und **7/7 Zusatzfälle** mit 50 fps, offenen GOPs und Dateiende; versetzter Quellstart wird abgelehnt. Erster späte Open-GOP-Vorlauf verworfen und korrigiert. Frühere fehlerhafte eigene Zeitstempel-/Prüfhelfer-Versuche bleiben als Belege erhalten.
- Pines-Video tatsächlich mit **137.625 Bildern** und korrekten rohen PTS / steigenden Paket-DTS geprüft. Vollständiger Prüflauf einschließlich Dekodierung 352,9 s, kein normaler Schnittbenchmark. 84 Graubildvergleiche an Filmkanten und neun internen Teilübergängen passen zur beabsichtigten Originalposition; 39 davon wegen ähnlicher Nachbarbilder nicht eindeutig. Keine pauschale Realfilm-Identitäts- oder persönliche Sichtabnahme behauptet.
- Nach Ergänzung der Stream-Eingangswächter finale EXE erneut synthetisch geprüft und an drei späten Pines-Bildern bestätigt; kompletter Pines-Lauf mit erhaltenem vorherigem Testbuild und unverändertem Videoalgorithmus. Prüfsummen und genaue Grenzen im [Korrekturbericht](OTR-CAN-FRAME-KORREKTUR-20261011.md).
- **Nur Video, kein Ton in den Versuchsausgaben.** Audio-Timeline bleibt eigener nächster Schritt vor gemeinsamer Bild-/Tonabnahme und Übernahme in CAN. Keine 1.0-Freigabe.
- Neue isolierte Rust-Quellen und CAN-Dokumentation; Produktionsquellen, reguläre EXEs, Referenzen, Einstellungen, Lockdateien und Build 11/RC3 erhalten. Belege im ignorierten .build/frame-fix-20261011. Kein Commit, Push oder Branchwechsel; regulärer Teststand weiterhin 743 CAN-/25 Rust-Tests.


## 11.10.2026 – Schritt 1 vor Version 1.0: Framefehler reproduziert, Lupe bestätigt

- Unveränderte Motor-EXE 0.1.2 mit zwei künstlichen 25-fps-Dateien und binären Bildkennungen geprüft, mit/ohne B-Frames. 12 von 16 Keep-Grenzfällen liefern falsche Bildfolgen. Ein Beispiel hat korrekt 45 Bilder, enthält aber Bild 24 nicht und Bild 53 doppelt; dabei roher Video-PTS-Rücksprung um 40 ms. Einzelbild direkt vor Keyframe ergibt ohne B-Frames nur Audio, mit B-Frames zwei unerwünschte Folgebilder.
- Ursachen: inkonsistente Ende-exklusive Segmentgrenzen mit minus/plus eins, Keyframe am ausgeschlossenen Keep-Ende und Copy-Überhang durch PTS/DTS-Bildreihenfolge. Nachgestellte drei Teile ergeben bytegleiche Motor-Ausgabe, zeigen aber acht bisher im Motorprotokoll unterdrückte Audio-DTS-Korrekturen. Decodierte AAC-/AC-3-Übergänge haben unter anderem 53,333/64 ms Lücken. Kein neuer vollständiger Realfilm-/Lippen-Synchronitätsnachweis behauptet.
- Vorhandene Lupen-Vorschaukette über echte PNGs und ffprobe/FFmpeg: 30 Prüfungen mit passenden Original-PTS und Schnittzeiten, einschließlich Keyframes, Fenstererweiterung, spätem Seek und Halbierungssuche. Nutzer meldet aktuell keine Bildnavigation-Auffälligkeit. Historischer AVI-Problemfall daraus nicht als behoben gewertet.
- [Diagnose und konkreter Korrekturvorschlag](OTR-CAN-FRAME-DIAGNOSE-20261011.md) erstellt: getrennte Versuchsvariante mit halboffener Planung, decoder-sicherem Video-Copy, getrennt betrachteter Audio-Timeline und echten Bildidentitäts-/Rohzeitstempeltests. Keine Kernkorrektur oder 1.0-Freigabe vorgenommen. Zwei Fehler eigener Prüfhilfen korrigiert und Erstprotokolle erhalten.
- Nur Dokumentation ergänzt; Produktionscode, Motor 0.1.2, Referenzen, Einstellungen, acht Lockdateien, Build 11 und RC3 erhalten. Kein Commit oder Push. Belege im ignorierten .build/quality-20261011. Letzter regulärer Teststand weiterhin 743 CAN-/25 Rust-Tests; keine unveränderten Builds allein wegen der Dokumentation wiederholt.


## 10.10.2026 – Dank an die ursprünglichen otr-/otr-utils-Autoren

- Auf Nutzerwunsch einen ausdrücklichen Dank an **Michael Picht (mipi)** und alle Mitwirkenden von otr und otr-utils formuliert. Ihre offen bereitgestellten Quellen, Keyframe-Schnittlogik, gezielte Kanten-Neukodierung und Zeit-/Framezuordnung werden als Grundlage des nativen Motors gewürdigt. Autoren- und Lizenzhinweise erhalten; kein Decoderbeitrag als Teil des CAN-Schnittmotors ausgegeben.
- Rust: neue can-engine/DANKSAGUNG.md sowie Verweis und Kurzfassung in Root- und Motor-README. CAN: docs/DANKSAGUNG.md und sichtbares Fenster „Credits und Dank“ mit denselben Autoren-/Projektangaben und Links zu beiden ursprünglichen Codeberg-Projekten ergänzt. FFmpeg-Dank beschreibt jetzt auch seinen Beitrag beim nativen Schnitt.
- Release-Build im gewohnten CAN-Ausgabeordner: **0 Warnungen/0 Fehler**, **743/743 Tests bestanden**. Credits bei 780 × 720 und 540 × 400 gerendert und visuell geprüft, scrollbar und erreichbarer Schließen-Button, keine Bindungsfehler. Neue Projektlinks über den vorhandenen Navigationshandler geprüft, ohne Websites zu öffnen. Beim ersten lokalen Renderbild fehlte der Außenrand im Prüfbild; nur den Prüfrenderer korrigiert, die App-Ansicht blieb erhalten.
- Ausschließlich Danksagungs-/README-Texte und statische Credits-Ansicht geändert; Schnittmotor, Parameter, Konfiguration, Referenz-EXEs, Lockdateien und Buildzähler erhalten. Weiterhin **0.2.1 · Build 11 · RC3**, Motor **0.1.2**. Belege im ignorierten .build/otr-credits. Anschließend vom Nutzer zum Commit und Push der Danksagung in beiden Repositories freigegeben.


## 10.10.2026 – Commit und Push des CAN-Integrationsstands freigegeben

- Nutzer beauftragt Commit und Push; nach Klärung ausdrücklich **nur CAN** auf GitHub. Umfang: optionaler nativer Schnittablauf, Werkzeugeinstellungen, explizite Motorbuttons, gemeinsame Buttonzeile, sechster Schnellbaustein, Fortschrittsanzeige, Tests und geprüfte Dokumentation. Installerhinweis vor dem Commit an die inzwischen ausdrücklich pro Auftrag erfolgende Motorwahl angepasst.
- Die vier vorbestehenden Lockdateiänderungen unter src bleiben uncommittet erhalten. Rust-Projekt unverändert lokal; sein origin zeigt auf das ursprüngliche Codeberg-Projekt, dorthin kein Push. Native Quellen/EXEs, Filme, lokale Einstellungen und Prüf-/Buildausgaben gehören nicht in den CAN-Commit.
- Prüfstand: letzter Release-Build ohne Warnungen/Fehler, **743/743 CAN-Tests**. Regulärer Motor 0.1.2 mit **25/25 Rust-Tests**, erfolgreicher CAN-Schnittdienstprüfung und vier bytegleichen realen Ausgaben. Kein neuer Build oder Testschnitt wegen dieser reinen Git-/Dokumentationssicherung.

## 10.10.2026 – Geprüfte Seek-Optimierung regulär für CAN übernommen

- Auf ausdrücklichen Nutzerwunsch den persönlich geprüften Versuch als **otr-can 0.1.2** übernommen: optimierter Video-Seek ist Standard, kein Cargo-Feature mehr, Experimental-Warnhinweis entfernt. Ton-Dekodierweg, Streamreihenfolge, Encoder-/Bitratenparameter, Frame-/Keep-Grenzen und kopierte Mittelstücke erhalten. Neuer Buildordner, bisherige Referenz-/Test-EXEs erhalten. Cargo.lock ändert ausschließlich die eigene Paketversion, keine Abhängigkeiten.
- Rust formatiert und gebaut, **25/25 Tests bestanden**. CAN im bisherigen Ausgabeordner gebaut, **0 Warnungen/0 Fehler**, **743/743 Tests bestanden**. Bestehende Schnittstelle, Motorfabrik und Schnittdienst akzeptieren 0.1.2 ohne C#-Änderung. Synthetischer 60-Sekunden-Auftrag über CAN mit tatsächlich aktivem spätem Seek, zwei Tonspuren, einmaliger Indexierung, byte-/framegleicher CAN-04-Ausgabe, AVI-zu-MP4 und Bereinigung erfolgreich.
- Vier neue reguläre Ausgaben bytegleich: Pines **57,2 s**, Navy CIS **23,1 s**, Kimi **31,0 s**, HQ **24,8 s**, jeweils Indexierung und Motorlauf. Originale, Cutlists und Indizes erhalten. Nach diesen Prüfungen CANs EXE-Pfad auf den regulären Build unter target/can-engine-0.1.2-build/release/otr_can.exe im Rust-Projekt gestellt; Indexerpfad und übrige Einstellungen erhalten, vorige Motoreinstellung lokal gesichert. MP4Box bleibt Standardschnittmotor.
- ADR-016, README, Status, Anleitung, Seek-Prüfbericht und Rust-Dokumentation aktualisiert. Belege und Quellsicherung in .build/otr-can-stable. Abschlussnachweis: 33 unveränderte Rust-/Referenzdateien und 437 unveränderte übrige CAN-Dateien; alle acht CAN-Lockdateien und Buildzähler erhalten. **0.2.1 · Build 11 · RC3**. Bekannte Zeitstempel-/Framevorbehalte bestehen weiter. Kein Commit, Push, Setup, Release oder neues Repository.


## 10.10.2026 – Schneller Seek-Motor direkt in CAN: Pines persönlich bestätigt und bytegleich

- Nutzer testet die korrigierte Versuchs-EXE über CANs normale Oberfläche und meldet für `The Place Beyond the Pines otr-can_2 [08.10.2026].mp4` **„alles prima“**. Übermitteltes Protokoll bestätigt den experimentellen Video-Seek bei unverändertem Tonweg, genau eine Indexierung, fünf abgeschlossene Behaltebereiche und erfolgreiche CAN-Ausgabeprüfung. Keine konkrete Laufzeit dieser persönlichen Ausführung mitgeteilt.
- Nur lesender SHA-256-Vergleich der neuen `_2`-Datei und der bisherigen `otr-can`-Datei: beide **1.566.358.736 Bytes** und derselbe Hash `1a320cdca80a6932c4b192544a66a2ed2dbb51abb6b505fd7d6856ee51e50855`. Damit sind die direkt aus CAN erstellten Dateien vollständig bytegleich, zusätzlich zur persönlichen positiven Schnittbewertung.
- Status und Seek-Prüfbericht aktualisiert, lokaler Nachweis `.build/otr-can-seek/PINES-CAN-USER-COMPARISON.json`. Nur Dokumentation geändert; keine separate Hörprüfung einzelner Tonspuren oder Releasefreigabe abgeleitet. Kein neuer Build, Commit oder Push.

## 10.10.2026 – Separater schneller otr-can-Versuch: vier reale Ausgaben bytegleich

- Nach dem positiven HQ-Test freigegebene Seek-Optimierung im Rust-Unterprojekt hinter opt-in Feature `experimental-local-seek` entwickelt, eigene Build-/Test-EXE. Die erste Variante beschleunigte Pines auf rund 23 Sekunden, änderte aber einige neu kodierte AAC-/AC-3-Pakete bei identischen Video-/Audiozeitstempeln. Verworfen und als Prüfbefund erhalten.
- Korrigierte Fassung verwendet schnellen Video-Eingangsseek mit mindestens 30 Sekunden Vorlauf und wiederhergestellter absoluter Videozeit; der Ton behält den ursprünglichen Dekodierweg. Codec-/Bitratenparameter, Streamreihenfolge, Schnittgrenzen und kopierte Mittelstücke erhalten. Ohne Feature bleibt die bisherige Extraktion aktiv.
- Standard- und Experimentalmodus je **25/25 Rust-Tests** bestanden, Formatierung und separater Release-Build erfolgreich. Synthetische Drei-Bereiche-Datei mit AAC/AC-3 bytegleich einschließlich decodierter Daten. Vier reale neue Ausgaben vollständig bytegleich zu den bestehenden Referenzen: Pines **60,9 s**, Navy CIS **15,8 s**, Kimi **38,3 s**, HQ **30,7 s**, jeweils Indexierung plus Motorlauf. Die vorher gemeldeten knapp 15 Minuten bei Pines sind kein kontrollierter Messvergleich.
- [Seek-Prüfbericht](OTR-CAN-SEEK-PRUEFBERICHT.md) und Rust-Anleitung ergänzt; Quellen vorab gesichert, Belege im ignorierten `.build/otr-can-seek`. Originale, Cutlists, Indizes, vorherige Ergebnisse und Referenz-EXEs erhalten. CAN-Code und aktive Werkzeugpfade bleiben erhalten; weiterhin **0.2.1 · Build 11 · RC3**, letzter CAN-Build **743/743 Tests**. Keine erneute persönliche Abnahme der Versuchs-EXE, kein Commit, Push oder Setup. Bekannte Referenz-Zeitstempel-/Framebefunde bleiben bestehen.

## 10.10.2026 – Wo dein Herz schlägt: HQ-Praxistest persönlich bestätigt

- Nutzer bestätigt für die HQ-Aufnahme **„MP4Box und otr-can beide sauber :-)“**. Die otr-can-Geschwindigkeit wird hier als in Ordnung bewertet; der Nutzer hebt den Unterschied zum langsamen HD-Fall hervor. Das übermittelte Protokoll zeigt fünf Behaltebereiche, genau eine Indexierung, CPU-Endkanten, Zusammenfügen, Bereinigung und erfolgreichen Abschluss.
- Diese persönliche Rückmeldung betrifft die bisherige 0.1.1-Referenz. Anschließend beginnt die zuvor freigegebene separate Seek-Optimierung mit eigenen Builds und Vergleichen. Die positive HQ-Rückmeldung wird nicht als Abnahme dieser neuen Versuchsvariante ausgegeben.

## 10.10.2026 – otr-can-Laufzeit: wiederholtes Dekodieren bis zu späten Schnittkanten

- Nutzer betont die knapp 15 Minuten Laufzeit bei The Place Beyond the Pines trotz positiver Schnittqualität. Rein lesende Prüfung des Rust-Motors 0.1.1: Kopieraufrufe nutzen Eingangsseek, CPU-Kantenaufrufe dagegen `-i Original -ss absoluteZeit -t Kantendauer`. Jeder Kantenaufruf startet einen neuen FFmpeg-Prozess. Mit diesem Ausgangsseek dekodiert FFmpeg bis zur gewünschten Position und verwirft die vorherigen Bilder; siehe [offizielle FFmpeg-Dokumentation zu -ss](https://ffmpeg.org/ffmpeg.html#Main-options).
- Übermitteltes Pines-Protokoll enthält neun CPU-Kantenaufrufe für zusammen rund 22,48 Sekunden Randmaterial. Die neun absoluten Startpositionen summieren sich auf 52.390,640 Sekunden, rund 14 Stunden 33 Minuten übersprungenes Quellmaterial über alle Aufrufe. Das ist eine aus Code und Protokoll abgeleitete Erklärung für hohen Dekodieraufwand, keine gemessene Aufteilung der 15 Minuten auf Seek, Kodieren und Dateiarbeit.
- Nächster möglicher Optimierungsschritt ist eine getrennte Versuchsvariante mit begrenztem Vorlauf beziehungsweise geeignetem Eingangsseek. Framegrenzen, beide Tonspuren und Zeitstempel müssen dabei gegen den bestehenden Stand geprüft werden; kein bloßes Umstellen der geprüften Parameter im Referenzmotor. Hier keine Rust-/CAN-Codeänderung, kein neuer Filmschnitt, Benchmark, Build, Commit oder Push.

## 10.10.2026 – The Place Beyond the Pines: beide Schnittmotoren persönlich bestätigt

- Nach der Schnittkontrolle bestätigt der Nutzer: **„die schniite MP4Box und otr-can beide super, in beiden fällen keine Blitzer, lupe wurde nicht benutzt“**. Damit sind beide direkt aus CAN erstellten Ergebnisse dieses HD-Films an den persönlich geprüften Schnittstellen positiv bewertet, ohne Lupenkorrektur.
- Prüfbericht und Status ergänzt. Die zuvor gemeldete rechte Anzeige wurde als Zeit seit letzter Protokollmeldung erklärt; der Nutzer bestätigt das Verständnis. Keine offene Fensterabschlussstörung aus dieser Rückmeldung.
- Ausschließlich Dokumentation geändert. Der separat festgestellte native Metadatenunterschied von einem Bild/40 ms bleibt dokumentiert; aus der persönlichen Schnittbewertung wird keine zusätzliche Decoder-, einzelne Tonspur- oder Releaseprüfung abgeleitet. Code, Filme, Einstellungen und Build bleiben erhalten: **0.2.1 · Build 11 · RC3**, letzter Build **743/743 Tests bestanden**. Kein neuer Build, Commit oder Push.

## 10.10.2026 – The Place Beyond the Pines: Praxistest und Erläuterung des Aktivitätszählers

- Nutzer schneidet die HD-Aufnahme ohne Lupenkorrektur mit derselben Fünf-Bereiche-Cutlist über beide Motoren. otr-can benötigt laut Nutzer knapp 15 Minuten; die persönliche Schnittkontrolle läuft noch. Übermitteltes Protokoll bestätigt genau eine Indexierung, CPU-Kantenbearbeitung, Zusammenfügen, Bereinigung und erfolgreiche Ausgabe-/Tonspurprüfung. Berechnete Übergänge: 18:16,880, 30:49,080, 49:25,520 und 1:21:47,200; Sollende 1:31:45,000.
- Die erste Meldung zum MP4Box-Bild wurde zunächst als stehenbleibendes Fenster verstanden. Nutzer stellt anschließend ausdrücklich klar: „es geht nur um den rechten Anzeigewert, alles andere ist prima“. Der rechte Zeitwert „letzte Meldung vor“ beginnt bei jeder Protokollmeldung wieder bei null; kontinuierliche MP4Box-Schreibmeldungen halten ihn deshalb häufig bei 00:00:00. Bei stillen CPU-Phasen zählt er hoch. Gesamt-/Schrittzeit laufen unabhängig davon; aus der Rückmeldung wird kein Fensterabschlussfehler abgeleitet.
- Bereits durchgeführte Diagnose: lokales CAN-Log bestätigt erfolgreichen MP4Box-Prozessabschluss am 10.10.2026 um 18:50:13; fertige Datei vorhanden und keine MP4Box-Schnittdateien im Ausgabeordner mehr vorhanden. Isolierte WPF-Prüfung mit vorhandenem synthetischem Zwei-Tonspur-Video und echtem MP4Box-Split/Concat schließt Fortschrittsfenster und deaktivierten Eigentümerdialog korrekt. Erste Prüfhilfe musste die Owner-Zuweisung bis zum angezeigten Elternfenster verschieben; dies war ausschließlich ein Fehler der Prüfhilfe. Kein Produktionsfix erforderlich oder behauptet.
- Nur lesende Medienprüfung: beide Ausgaben H.264/1920 × 1080, AAC-Stereo und AC-3-Stereo mit 48 kHz; AC-3 bei 384 kbit/s. MP4Box meldet 137.613 Videoframes/5504,520 s, otr-can 137.626/5505,040 s. Gegenüber der nominalen Cutlist-Summe von rund 5505,000 s enthält die native Metadatenangabe ein Bild/40 ms mehr; kein vollständiger Decodervergleich oder Synchronitätsnachweis behauptet. Native Containerdauer wegen Audioende 5505,154667 s. Befund und persönliche Schnittprüfung bleiben offen.
- Belege im ignorierten `.build/mp4box-completion`. Keine Produktionscode-, Schnittparameter-, Film-, Einstellungs-, Versions- oder Lockdateiänderung; keine neue reguläre App gebaut und kein Commit/Push. Die zuvor gebaute App bleibt bei 0.2.1 · Build 11 · RC3 und 743 bestandenen Tests.

## 10.10.2026 – Aussagekräftigere otr-can-Fortschrittsanzeige für HD-Schnitte

- Bestehende Motor-/Indexer-Ausgaben werden jetzt zusätzlich als verständliche Schrittanzeige ausgewertet: tatsächliche Indexprozente, Behaltebereich X von Y, Kopieren oder Schnittkante auf CPU kodieren, Originalzeitbereich, Zusammenfügen und Ergebnisprüfung. Rohprotokoll bleibt vollständig kopierbar; unbekannte/ungültige Meldungen bleiben erhalten. Keine erfundenen Gesamtprozente oder Restzeiten.
- Gemeinsamer Fortschrittsdialog mit Balken, Gesamt-/Schrittzeit und Zeit seit letzter Meldung. Ein unabhängiger Sekunden-Timer zeigt auch bei stillen HD-Phasen Aktivität, ohne das Protokoll zu fluten. Zeitquelle monoton; Abschluss, Fehler und Abbruch frieren Zeiten/Status ein. Nachgereichte Meldungen überschreiben keine Abbruch-/Fehleranzeige; Timer werden beendet und freigegeben. MP4Box erhält ebenfalls die Zeit-/Aktivitätsanzeige, seine Prozessargumente bleiben erhalten.
- Die bestehende Rust-EXE 0.1.1 sammelt FFmpegs Ausgabe bis zum Ende des jeweiligen Aufrufs. Deshalb bleiben laufende CPU-Phasen unbestimmt: kein tatsächlicher FFmpeg-Fortschritt in Prozent. Stattdessen Anzeige des aktiven Stücks und verstrichener Zeit. Rust-Code, EXEs, CPU-/Seek-/Tonspurparameter und Schnittgrenzen wurden nicht verändert. ADR-015 und Nutzeranleitung erläutern die Grenze.
- Prüfung: getrennte Release-Ausgabe gebaut, um den vom Nutzer angekündigten laufenden CAN-Test nicht zu unterbrechen. **0 Warnungen/0 Fehler**, **743/743 Tests bestanden**. Zwölf zusätzliche Fälle sichern Indexwerte, Bereich-/Zeitübersetzung, Rohprotokollerhaltung, ungültige Werte, Zeitablauf, eingefrorene Abschlusszustände und spät eintreffende Meldungen. Bei der ersten WPF-Renderprüfung zeigte sich eine unzulässige TwoWay-Bindung der schreibgeschützten Balkenposition; ausdrücklich auf OneWay korrigiert, anschließend normale/kleine Ansichten und Abbruch ohne Bindungsfehler geprüft.
- Reale Werkzeugprüfung mit synthetischem Zwei-Tonspur-Auftrag: Index-Prozent-/CPU-Schrittmeldungen kommen an, genau eine Indexierung, Ausgabe erneut bytegleich zu CAN 04; Einzelteil-AVI ergibt weiterhin echtes MP4. Keine realen Referenzfilme neu geschnitten. Belege im ignorierten `.build/otr-progress`, neue App-Ausgabe zunächst unter dessen `artifacts/bin/CutAssistantNext.App/release/`. **0.2.1 · Build 11 · RC3**, Nutzer-Lockdateien und native Referenzen erhalten; keine produktiven Einstellungen gespeichert, kein Commit/Push/Setup.
- Der getrennte Restore entfernte vier leere RID-Abschnitte aus den Test-Lockdateien. Diese ausschließlich vom Restore erzeugten Änderungen wurden aus passenden, vorab gehashten Sicherungen zurückgenommen. Abschlussvergleich bestätigt alle acht Lockdateien einschließlich der vier schon vorher bestehenden Nutzeränderungen bytegenau im vorherigen Stand; Abhängigkeiten wurden nicht erweitert.
- Nach der Rückmeldung „CAN ist geschlossen“ dieselbe geprüfte Version auch im bisherigen Ausgabeordner `src/CutAssistantNext.App/bin/Release/net10.0-windows/` gebaut. Regulärer Build ohne erneuten Restore: **0 Warnungen/0 Fehler**, erneut **743/743 Tests bestanden**. Der gewohnte Startpfad enthält damit die neue Fortschrittsanzeige; Version und Buildzähler bleiben erhalten.

## 10.10.2026 – Sechster Schnellbaustein für otr-can

- Cutlist-Einstellungen um ein sechstes frei bearbeitbares Feld ergänzt, vorbelegt mit **„Mit otr-can framegenau geschnitten.“**. Die bisherigen fünf Texte einschließlich eigener MP4Box-Versionsangaben und der Standardautor bleiben erhalten. Alte Einstellungsdateien erhalten den neuen Vorschlag beim Laden, ohne automatisches Umschreiben. Ein ausdrücklich geleertes sechstes Feld bleibt nach Speichern und Neustart leer.
- In beiden Erzeugungswegen des Cutlist-Dialogs werden die bisherigen Texte und der zusätzliche Baustein angeboten; leere Felder erscheinen nicht als Buttons. Erst der Klick hängt den Text an den Kommentar an. Keine automatische Kommentar-/Motorwahl und keine Änderung am Schnittablauf. Der neue Wert wird separat als `QuickText6` gespeichert, damit die bisherige Fünferliste kompatibel bleibt.
- Prüfung: betroffene C#-Dateien formatiert, Release-Rebuild **0 Warnungen/0 Fehler**, **731/731 Tests bestanden**. Fünf neue Fälle für ältere individuelle Texte, eigenen/separat geleerten sechsten Text und beide Cutlist-Erzeugungskonstruktoren; bestehende Prüfungen erhalten. Settings-Dialog bei 860 × 940 und 760 × 680 sowie Kommentarbuttons bei breiter/schmaler Ansicht gerendert und visuell geprüft: sechstes Feld, Umbruch und erreichbare Abschlussbuttons, keine Bindungsfehler. Speichern ausschließlich in isolierter Prüfeinstellung; produktive Einstellungen und persönliche Server-URL nicht gelesen oder verändert.
- README, Status und Nutzeranleitung aktualisiert. Belege/Sicherungen im ignorierten `.build/otr-quicktext`. Version weiterhin **0.2.1 · Build 11 · RC3**; Nutzer-Lockdateien, native Referenzen und Filme erhalten. Kein Commit, Push oder Setup-Paket.

## 10.10.2026 – Radical: direkter CAN-Bedientest ohne Blitzer

- Der Nutzer schneidet **Radical – Eine Klasse für sich** über beide neuen Schnittbuttons mit derselben unveränderten HD-Cutlist (50 fps, zwei Behaltebereiche). Beim MP4Box-Ergebnis erscheint am Übergang um **57:26,873** kurz der SRF-zwei-Einblender. Beim otr-can-Ergebnis bestätigt der Nutzer: **„Blitzer bei 57:26 ist weg :-)“**, ohne vorherige Arbeit in der Frame-Lupe und ohne Änderung der Cutlist.
- Damit ist erstmals der vollständige native Schnitt aus der normalen CAN-Oberfläche praktisch bestätigt: Werkzeugprüfung, genau eine FFMS2-Indexierung, CPU-Schnitt, Ausgabe-/Tonspurprüfung und Abschlussdialog mit Übergang **57:26,860** und berechnetem Ende **1:56:49,080**. Das vom Nutzer übermittelte Protokoll zeigt die abgeschlossenen Behaltebereiche, entfernte Schnittunterordner und freigegebenen Lock. Kein neuer externer Testschnitt durch den Assistenten gestartet.
- Read-only ffprobe-Prüfung der fertigen Nutzerdatei: H.264, 1280 × 720, gemeldete **350.454 Videoframes** und Videodauer **7009,080 s**, passend zur Cutlist bei 50 fps. AAC-Stereo mit 48 kHz, AC-3 mit **6 Kanälen**, 48 kHz und **384 kbit/s** vorhanden. Containerdauer **7009,165334 s** wegen Streamstart-/Audioende, nicht identisch mit der berechneten Videodauer. Keine vollständige neue Decoder- oder getrennte Tonspurabnahme für Radical behauptet.
- Status und Prüfbericht um diesen direkten Bedienvergleich ergänzt. Ausschließlich Dokumentation geändert; keine Schnittparameter, Cutlist-Grenzen, Filmdateien, Buildnummer, Commits oder Pushes verändert. Der letzte Code-Build bleibt **0.2.1 · Build 11 · RC3**, **726/726 Tests bestanden**.

## 10.10.2026 – Abschlussbuttons in einer gemeinsamen Zeile

- Auf Benutzerwunsch alle acht Buttons unter der Schnittliste in eine gemeinsame WrapPanel-Leiste gesetzt: Cutlist-Aktionen, Namensmaske und beide Schnittmotoren. Bei ausreichender Breite eine einzige Zeile; nur bei Platzmangel automatischer Umbruch. Ausschließlich Layout und Dokumentation geändert, Motoraufrufe erhalten.
- Bei 1420 Pixeln gerendert und gleiche vertikale Position aller acht Buttons geprüft; zusätzlich 600/472 Pixel ohne abgeschnittene Buttons. Erster Build wegen laufender CAN-EXE gescheitert; nach ausdrücklicher Rückmeldung des Nutzers, dass CAN geschlossen ist, erfolgreich im bisherigen Ausgabeordner gebaut. **0 Warnungen/0 Fehler**, **726/726 Tests bestanden**, keine Bindungsfehler. Belege in `.build/motor-one-line`. Weiterhin **0.2.1 · Build 11 · RC3**, kein Commit oder Push.

## 10.10.2026 – Schnittmotor direkt über die Schnittbuttons wählen

- Auf Benutzerwunsch ersetzt die rechte Abschlussleiste unter der Schnittliste den einzelnen Schneiden-Button durch **Schneiden MP4Box (schnell)** und **Schneiden otr-can (framegenau, langsam)** neben **Namensmaske**. Schnitt-/Cutlist-Aktionen und Abschlussbuttons liegen in getrennten umbrechenden Zeilen; bei geringer Breite bleibt jede Beschriftung erreichbar. Der Namensdialog zeigt den gewählten Motor im Fenstertitel.
- Die Buttonwahl wird als `CutEngineKind` für diesen Auftrag an Vorbereitung und Motorfabrik übergeben. MP4Box liest keine native Konfiguration und behält die vorhandene MP4-Vorbereitung. otr-can verwendet das Original und prüft seine Werkzeuge vor dem Schnitt. Ein Fehler führt nicht zu einem stillen Wechsel des Motors. Schnittparameter, Zeit-/Framegrenzen und Rust-Motor bleiben unverändert.
- Im Werkzeugdialog Auswahlhaken und automatische Aktivierungsprüfung beim Speichern entfernt. Nur Pfade, Datei-Auswahl und manuelle Werkzeugprüfung bleiben. Alte `UseOtrCan`-JSON-Werte werden ignoriert, vorhandene Pfade erhalten; Laden schreibt keine Einstellungen um. Speichern schreibt künftig ausschließlich Werkzeugpfade. ADR-014, README, Status und Anleitung aktualisiert.
- Prüfung mit PowerShell 5.1: Formatierung, Release-Rebuild **0 Warnungen/0 Fehler**, **726/726 Tests bestanden**. Zwei zusätzliche Fälle sichern explizite MP4Box-Nutzung bei leeren nativen Einstellungen und fehlenden automatischen Fallback ab. Die bisherigen Auswahltests wurden an Pfadkonfiguration und Legacy-Kompatibilität angepasst; kein Testfall entfernt. Normale, kleine und schmale Buttonleiste gerendert, Beschriftungen/Zuordnung und Grenzen geprüft; Werkzeugdialog bei normaler/kleiner Größe ohne Bindungsfehler. Hilfeprüfung mit allen vier installierten Werkzeugen und Speichern nur in isolierter Prüfeinstellung.
- Synthetischer Auftrag über die ausdrücklich ausgewählte otr-can-Motorfabrik: genau eine Indexierung, zwei Tonspuren und erneut bytegleiche Ausgabe zu CAN 04; Einzelteil-AVI ergibt weiterhin echtes MP4. Reale Navy-CIS-/Kimi-Ausgaben wurden nicht neu geschnitten oder verändert. Belege und Sicherungen im ignorierten `.build/motor-buttons`. Referenz-EXEs, Nutzer-Lockdateien und Zähler erhalten; weiterhin **0.2.1 · Build 11 · RC3**, kein Commit, Push oder Setup-Paket.

## 10.10.2026 – Beide realen OTR-CAN-Ausgaben persönlich bestätigt

- Nach der Navy-CIS-Bestätigung meldet der Nutzer nun auch **„kimi perfekt“**. Damit sind beide neuen Schritt-6-Ausgaben persönlich positiv bewertet. Prüfbericht und aktueller Status sind ergänzt.
- Die Rückmeldungen werden als positive Bewertung der fertigen Filme festgehalten; eine einzeln bestätigte Hörprüfung beider Tonspuren oder eine Releasefreigabe wird nicht zusätzlich unterstellt. Technische Zeitstempelvorbehalte bleiben dokumentiert. Ausschließlich Dokumentation geändert; kein Code, neuer Schnitt, Commit oder Push.

## 10.10.2026 – Navy-CIS-Ausgabe persönlich bestätigt

- Nach Bereitstellung der neuen Schritt-6-Ausgaben und der Prüfpositionen (Navy-Übergang etwa 24:04, Ende 40:02) meldet der Nutzer **„navy perfekt :-)“**. Die positive persönliche Navy-CIS-Rückmeldung ist im Prüfbericht ergänzt.
- Die getrennte Hörprüfung beider Tonspuren wurde in dieser Rückmeldung nicht ausdrücklich benannt. Kimi bleibt persönlich noch unbestätigt; technische Zeitstempelvorbehalte bleiben dokumentiert. Ausschließlich Dokumentation geändert, kein Code, neuer Schnitt, Commit oder Push.

## 10.10.2026 – OTR-CAN, Schritt 6: reale Referenzprüfung mit Vorbehalt

- Navy CIS vom 27.09.2026 und Kimi vom 04.10.2026 mit den vorhandenen HD-Originalen und CAN-Cutlists über Import, Schnittplan, gemeinsamen Auftrag, Motorfabrik, Werkzeugprüfung und Schnittdienst verarbeitet. Pro Film genau einmal indexiert; neue Variante und CAN 04 lesen denselben Index unverändert. Beide Ausgaben bytegleich mit dem jeweils frischen CAN-04-Schnitt. Originale, Cutlists, frühere Ausgaben und Einstellungen erhalten; kontrollierte Arbeitsbereiche bereinigt.
- Navy CIS: H.264/1080p/25 fps, exakt **60.057 Bilder**, AAC-Stereo und AC-3-Stereo. Kimi: H.264/720p/50 fps, exakt **248.060 Bilder**, AAC-Stereo und AC-3 mit **6 Kanälen**. AC-3 bleibt bei 384 kbit/s; die bestehenden Audiobitratenparameter und vollständige Spurzuordnung bleiben erhalten. Navy ist zusätzlich bytegleich mit der früher abgenommenen FFmpeg-9-CPU-Ausgabe. Die ältere Kimi-Ausgabe enthält ein Bild/20 ms mehr und ist nicht bytegleich; die Ursache wird mangels gesichertem altem Aufruf nicht behauptet.
- Vollständige Softwaredecoderprüfung beider Ausgaben mit Fehlerabbruch für Decoderfehler erfolgreich; keine Bilder dupliziert oder entfernt. Prüfbilder von Schnittgrenzen und weiteren Filmszenen gesichtet; kurze Start-/Übergangs-/Endvorschauen für persönliche Prüfung erstellt. Lokale PCM-Inhaltskorrelationen beider Tonspuren an aussagekräftigen Stellen etwa +18,5 bis +26 ms (Navy) beziehungsweise −21,5 bis −1,5 ms (Kimi) gegenüber der nominalen Keep-Timeline; keine persönliche Hör-/Lippen-Synchronitätsabnahme behauptet. Mehrdeutige Logo-/Musikfenster und Probleme der anfänglichen Prüfprobe werden nicht als echte Tonverschiebung ausgegeben.
- **Vorbehalt:** unnormalisierter Navy-Framehash-Export bricht mit nicht monotonem DTS ab. Paket-DTS sind in beiden MP4-Dateien durchgehend steigend; rohe decodierte Video-PTS zeigen bei Navy einen Rücksprung und eine Doppelung, bei Kimi eine Doppelung. Audio-PTS haben einzelne Abstands-/Überlappungsabweichungen. Vollständiger Folgeprüflauf protokolliert Roh-PTS vor einer ausschließlich für den Framehash-Export verwendeten Video-PTS-Normalisierung. Fertige Filme bleiben unverändert; Erfolg dieses Prüflaufs bedeutet keine fehlerfreie Originaltimeline. Wegen Bytegleichheit sind die Auffälligkeiten auch in CAN 04 enthalten. Gesonderte Übergangs-/Zeitstempelprüfung und persönliche Wiedergabeprüfung vor Veröffentlichung erforderlich.
- Neuer [Schritt-6-Prüfbericht](OTR-CAN-SCHRITT6-PRUEFBERICHT.md), README, Status und Anleitung aktualisiert; Produktions-/Rust-Code unverändert. Prüfhilfen, Hashes, Protokolle, Metadaten, Framehashes und Videos ausschließlich im ignorierten `.build/otr-can-step6`. Abschlussprüfung: Release-Rebuild **0 Warnungen/0 Fehler**, **724/724 Tests bestanden**. CAN bleibt **0.2.1 · Build 11 · RC3**. Referenz-EXEs, Nutzer-Lockdateien und Buildzähler erhalten. Kein Commit, Push, neues Repository, Paket oder Release.

## 10.10.2026 – OTR-CAN-Integration, Schritt 5: Schnitt unter CAN-Kontrolle

- Ausdrückliche Motorwahl im OTR-CAN-Dialog; MP4Box bleibt Vorgabe. Auswahl und Pfade werden getrennt gespeichert. Aktivierung prüft alle vier Werkzeuge, vor jedem nativen Schnitt wird erneut geprüft. Die alte CAN-04-/0.1.0-Schnittstelle ohne explizite Werkzeugflags wird verständlich abgelehnt. Produktive Einstellungen wurden nicht gespeichert.
- Neuer CAN-Schnittdienst und Media-Prozessstarter: einmalige jobbezogene FFMS2-Indexierung, Originalpfad und unveränderte Keep-Grenzen, eigene Arbeits-/Ergebnisdateien im Ausgabeordner, UTF-8-Protokoll, paralleles Lesen, Abbruch einschließlich Kindprozessen und Bereinigung. MP4Box verwendet weiterhin die vorhandene Vorbereitung. CAN prüft die MP4-/Video-/Audiostruktur vor der Ergebnisübernahme; Original und bestehendes Ziel bleiben bei Fehler/Abbruch erhalten, späte Zielkonflikte werden abgefangen. Bekannte Grenzen sind dokumentiert, ADR-013 ergänzt.
- Im getrennten Rust-Projekt ausschließlich `can-engine/` zu **0.1.1** erweitert und zuvor lokal gesichert. Explizite FFmpeg-/ffprobe-Pfade, CAN-Tick-Syntax und Containerumwandlung auch bei Einzelteilen. CPU-Encoding, Seek-Korrektur, `-map 0` und gemeldete Audiobitratenparameter erhalten. Neue Ausgabe unter `target/can-engine-integration-build/release/otr_can.exe`; alte Referenz-EXEs, ursprüngliche Rust-Quellen und 0.1.0-Build bleiben erhalten.
- Prüfung mit PowerShell 5.1: Formatierung, Release-Rebuild **0 Warnungen/0 Fehler**, **724/724 CAN-Tests** und **22/22 Rust-Tests** bestanden. Neue Tests sichern Motorwahl, Aktivierungsprüfung, Tick-Übergabe, Originalverwendung, einmalige Indexierung, fehlende/unvollständige Werkzeuge/Indizes, Ausgabeprüfung, Ersetzungsfreigabe, späte Konflikte, Fehler/Abbruch/Bereinigung und echte Prozessbaum-Beendigung ab. Der erste Prozessausgabetest deckte eine OEM-/UTF-8-Verwechslung auf; durch explizites UTF-8 behoben. Der erste synthetische Lauf zeigte die native Begrenzung auf sechs Dezimalstellen: CAN-Ticks werden jetzt vollständig serialisiert, die native Mikrosekundenberechnung bleibt unverändert. Kein Test entfernt.
- Vollständiger synthetischer Schnitt mit installiertem FFmpeg-Git-Build, FFMS2 und zwei AAC-Tonspuren bei absichtlich fehlendem FFmpeg/Indexer im Prozess-PATH. Einmal erzeugter Index von neuem Motor und CAN 04 unverändert gelesen. **70 Videoframes, beide Tonspuren, 348 identische decodierte Bild-/Ton-Datensätze einschließlich Zeitstempeln**; Ausgabe bytegleich zu CAN 04, SHA-256 `aafc28475ab3122d565d17c75022b727959a8a80aecc8f9ccaea9d83268e788b`. Ein weiterer Schnitt indexiert einmal und wandelt einen einzelnen AVI-Teil in echtes MP4 um. Originalhash erhalten, Arbeitsdateien bereinigt. Dies sind andere künstliche Intervalle als der frühere 72-Frame-Vergleich.
- Motorwahl bei 760 × 660 und 520 × 380 gerendert und visuell geprüft; Scrollen und Abschlussbuttons erreichbar, keine Bindungsfehler, Speichern nur mit isolierter Prüfeinstellung. Belege im ignorierten `.build/otr-can-step5`. **0.2.1 · Build 11 · RC3** und die vier lokalen Lockdateiänderungen bleiben erhalten. Kein Commit, Push, neues Repository, Installationspaket oder Release.
- Nächster Schritt: reale Bild-/Tonabnahme mit Navy CIS und Kimi. Diese wurde hier nicht vorweggenommen.

## 10.10.2026 – OTR-CAN-Vorbereitung, Schritt 4: optionale Werkzeuge

- Neuer Menüpunkt **Einstellungen → OTR-CAN-Werkzeuge …** mit eigener optionaler Konfiguration für Schnittmotor-EXE und `ffmsindex.exe`, Dateiauswahl, Hintergrundprüfung, Speichern und Abbrechen. FFmpeg und ffprobe bleiben in ihren vorhandenen Einstellungen; die Prüfung liest deren aktuelle Pfade. Speichern aktiviert den Motor noch nicht: MP4Box bleibt Standard. Leere/teilweise Einstellungen sind zulässig; ein Speicherfehler wird angezeigt, die bestehende Einstellung bleibt bei gescheiterter Übernahme erhalten.
- Der Media-Prober führt ausschließlich Hilfe-/Versionsabfragen aus, ohne Shell oder Videodatei. Zehn Sekunden pro Werkzeug, Abbruch mit Prozessbaum-Beendigung, parallele Ausgabeströme und kontrollierte Ressourcenfreigabe. Prüfung und Pfadzugriffe laufen außerhalb des WPF-Threads. Doppelte Dialog-/Prüfaufrufe werden verhindert; Bearbeitungsfelder bleiben während der Prüfung gesperrt. Schließen beendet die Prüfung ohne Speichern; eine bereits beauftragte Speicherung wird vor dem Schließen abgeschlossen.
- FFMS2-Link im Dialog, in Nutzeranleitung und `installer/HINWEIS-DOTNET-UND-WERKZEUGE.txt` ergänzt. Diese Hinweise werden vom vorhandenen Paketablauf in die Setup-Hinweisseite übernommen. `tools/package-release.ps1` schützt zusätzlich vor mitgelieferter `ffmsindex.exe`/`ffms2.dll`. Kein neuer Installer, keine Toolinstallation oder globale PATH-Änderung. Architekturentscheidung ADR-012 dokumentiert.
- Prüfung mit PowerShell 5.1: regulärer Restore, Formatierung und endgültiger Release-Rebuild **0 Warnungen, 0 Fehler**; **700/700 Tests bestanden**, keine fehlgeschlagen oder übersprungen (Core 60, Cutlists 65, Media 121, App 454). 29 neue Fälle decken optionale/ältere/null-Konfiguration, getrennte Pfade, Speichern/Fehler, sichere Prüfargumente, fehlende/falsche Werkzeuge, Timeout, Abbruch, große Ausgabeströme und Dialogzustände ab. Der erste Speichertest erwartete IOException; Windows meldet beim Datei-zu-Verzeichnis-Konflikt UnauthorizedAccessException. Die Erwartung wurde korrigiert und beide Fehlerarten in der ViewModel-Prüfung abgesichert; kein Test entfernt.
- Die tatsächlich installierten OTR-CAN-, ffmsindex-, FFmpeg- und ffprobe-Dateien bestanden die Hilfe-/Versionsprüfung. WPF-Inhalt bei normaler Größe 760 × 660 und kleiner Größe 520 × 380 gerendert und visuell geprüft: Scrollen und erreichbare Abschlussbuttons, keine Bindungsfehler. Speichern/erneutes Laden ausschließlich mit isolierter Prüfeinstellung bestätigt; produktive Einstellungen nicht gespeichert. Prüfungen, Ansichten und Sicherungen liegen im ignorierten `.build/otr-can-step4`-Ordner.
- **0.2.1 · Build 11 · RC3**, vorhandene Lockdateiänderungen und Rust-Referenzen bleiben erhalten. Keine zusätzlichen Produktionsabhängigkeiten, Commits, Pushes oder Pakete. OTR-CAN schneidet noch nicht aus CAN; nächste Freigabe betrifft Schritt 5 mit Index-/Prozessablauf und tatsächlicher Werkzeugpfadübergabe. Die reale Bild-/Tonabnahme mit Navy CIS und Kimi folgt danach.

## 10.10.2026 – Tagesstand vor der weiteren OTR-CAN-Integration

- Die lokale CAN-Entwicklung steht bei **0.2.1 · Build 11 · RC3**. Der gemeinsame Schnittauftrag und die MP4Box-Anbindung aus Schritt 3 sind abgeschlossen. MP4Box bleibt der aktive Standardschnittmotor; OTR-CAN wird noch nicht aus CAN gestartet. Release-Rebuild **0 Warnungen, 0 Fehler**, **672/672 Tests bestanden**, Versionsanzeige RC3 bestätigt.
- Im getrennten Rust-PoC wurden Schritt 1 und 2 abgeschlossen: CAN-04-Referenz, Quellen, Herkunft, lokale Anpassungen und Werkzeugprüfsummen dokumentiert und privat gesichert; anschließend den eigenständigen Motor **OTR-CAN 0.1.0** unter `can-engine/` vorbereitet. Er enthält keine Decoder, Server-Cutlists, globale OTR-Konfiguration oder OTR-Datei-/Archivverwaltung. Die eigene kleine Protokollierung ersetzt `print_logger`; der neue Lockbestand enthält 45 externe Pakete, davon 40 im Windows-Bestand.
- Rust-Prüfung: separater Release-Build ohne akzeptierte Compilerwarnungen und **20/20 Tests bestanden**. Ein künstliches Video mit zwei Tonspuren wurde mit genau einmal erzeugtem FFMS2-Index geschnitten. CAN 04 und der neue Motor lieferten **72 decodierte Videoframes**, beide Tonspuren und bytegleiche Ausgaben; der endgültige Framehash-Vergleich verwendet ausdrücklich unveränderte Bildraten. Die bisherigen Referenz-EXEs und Indexdateien blieben erhalten. Navy CIS und Kimi wurden mit der neuen Variante noch nicht erneut abgenommen.
- Die weiteren Schritte bleiben getrennt: zunächst optionale Werkzeugkonfiguration für OTR-CAN/ffmsindex, danach kontrollierter Index-/Prozessablauf und reale Bild-/Tonabnahme. Ausgabeformat, explizite Werkzeugpfade und bekannte Grenzen des Referenzmotors werden dabei weiter geprüft. Die reine Cutlist-Erstellung erhält keine zusätzlichen Pflichtwerkzeuge; die vorhandene ffprobe-Voraussetzung des Videoladens besteht weiterhin.
- Der Benutzer hat Commit und Push für den abgeschlossenen CAN-Stand einschließlich Dokumentation und RC3-Kennung ausdrücklich freigegeben. Die vier bereits vorhandenen Lockdateiänderungen bleiben lokale Nutzeränderungen. Buildausgaben, Videos, private Prüf-/Referenzpakete und das getrennte Rust-Projekt gehören nicht in diesen CAN-Commit. Gesichert wird auf dem vorhandenen CAN-Branch `main` nach GitHub zu `origin/main`; ein Paket oder Release wird dabei nicht veröffentlicht. Der Codeberg-Upstream des Rust-PoC wird nicht als Push-Ziel für CAN-Änderungen verwendet.

## 10.10.2026 – Lokale Entwicklungskennung auf RC3 erhöht

- Auf Benutzerwunsch steht `CanCandidate` in `Version.props` jetzt standardmäßig auf **RC3**. Numerische Version **0.2.1** und lokaler Buildzähler **11** bleiben erhalten. Der aktuelle Entwicklungsstand heißt damit **0.2.1 · Build 11 · RC3**. README, Projektstatus und die aktuelle Architekturentscheidung wurden angepasst; veröffentlichte RC2-Ausgaben und historische Einträge bleiben unverändert.
- Prüfung mit PowerShell 5.1: regulärer Restore und Release-Rebuild unter `CanBuildNumber=11` erfolgreich, **0 Warnungen, 0 Fehler**; **672/672 Tests bestanden**, keine fehlgeschlagen oder übersprungen. Eine isolierte Prüfhilfe liest die tatsächliche `ApplicationVersion.DisplayName` der gebauten Anwendung: **Cut Assistant Next · 0.2.1 · Build 11 · RC3**. `NumericVersion` bleibt **0.2.1**, Dateiversion **0.2.1.11**. Die Kandidatenkennung wird im Rebuild nicht übersteuert.
- Keine neuen Produktionstests für die reine Kennungsänderung. Sicherungen und Prüfprotokolle liegen im ignorierten `.build/rc3`-Ordner. Bestehender Code aus der Schnittmotorvorbereitung, Lockdateiänderungen und Rust-Referenzen werden nicht verändert. Kein Commit, Push, Paket oder Release. Nächster Schritt bleibt die gesondert freizugebende Werkzeugkonfiguration für OTR-CAN und ffmsindex.

## 10.10.2026 – OTR-CAN-Vorbereitung, Schritt 3: gemeinsamer Schnittauftrag

- `CutAssistantNext.Core.Cutting` enthält jetzt `CutRequest`, `KeepSegment`, `ICutEngine` und `CutProgressUpdate`. Der Auftrag hält vollständige Original-/Zielpfade und eine unveränderliche Kopie der Keep-Segmente fest. Eine optionale Arbeitsdatei bleibt vom Original getrennt; Bildrate und Überschreiberlaubnis werden ausdrücklich übergeben. Ungültige Pfade, leere/überlappende Bereiche und Zeitüberläufe werden abgelehnt. Die fachlichen Zeiten behalten ihre 100-ns-Auflösung und erhalten keinen allgemeinen Frameversatz.
- `CutRequestFactory` verwendet die bestehende Remove-zu-Keep-Umrechnung. Der Hauptablauf ruft den Motor über `ICutEngine` auf; `ConfiguredCutEngineFactory` liefert derzeit ausschließlich MP4Box. Der MP4Box-Adapter führt die bisherige Endgrenzenanpassung weiter selbst aus. Namensmaske, Dateidialoge, experimentelle FFmpeg-Vorbereitung, Abbruch, Aufräumen und Abschlussfenster bleiben in CAN. Original und Arbeitsdatei dürfen nicht durch das Ziel ersetzt werden.
- Der Fortschrittsvertrag wurde aus der Media-Schicht in Core verschoben und neutral benannt. MP4Box, FFmpeg-Vorbereitung und die vorhandene Fortschrittsanzeige verwenden dieselben Status-/Protokollmeldungen. Bestehende Tests bleiben erhalten; bei betroffenen Fortschrittstests wurden nur die Vertragsnamen angepasst. Keine OTR-CAN-Ausführung, ffmsindex-Aufrufe, Motorwahl in der Oberfläche, Einstellungsänderungen oder neuen Produktionsabhängigkeiten in diesem Schritt.
- Geändert: vier neue Core-Vertragsdateien, zwei neue App-Factories, MP4Box-Adapter/Range-Builder und Aufruf in `MainWindow.xaml.cs`; die notwendigen Fortschrittsreferenzen in Media/App und ihren Tests; drei neue Testdateien. Der frühere `Mp4BoxProgressUpdate` liegt nun als `CutProgressUpdate` in Core. Architekturentscheidung ADR-011 ergänzt.
- Prüfung mit PowerShell 5.1: regulärer Restore erfolgreich; betroffene C#-Dateien formatiert; endgültiger Release-Rebuild **0 Warnungen, 0 Fehler**; **672/672 Tests bestanden**, keine fehlgeschlagen oder übersprungen (Core 60, Cutlists 65, Media 115, App 432). 25 neue Testfälle prüfen Auftragsmomentaufnahmen, Original-/Arbeitsdateitrennung, unveränderte Keep-Zeiten, Pfad- und Bereichsprüfung, bestehende MP4Box-Endgrenzen, gemeinsamen Fortschritt, Abbruch vor Werkzeugstart und ausdrückliche Überschreiberlaubnis. Im Review wurde die Prüfung eines ausdrücklich übergebenen null-/leeren Arbeitsdateipfads ergänzt und durch drei Fälle abgesichert.
- Version **0.2.1 · Build 11 · RC2** bleibt erhalten. Dafür direkt mit `CanBuildNumber=11` neu gebaut; das nummernerhöhende `tools/build.ps1` wurde nicht verändert oder ausgeführt. Alle vorhandenen Lockdateien einschließlich der vier lokalen Nutzeränderungen sind bytegleich erhalten. Sicherungen und Build-/TRX-Protokolle liegen im ignorierten `.build/otr-can-step3`-Ordner.
- Grenzen: kein neuer WPF-Praxisschnitt und kein erneuter Navy-CIS-/Kimi-Test in diesem Schritt; die bestehende ffprobe-Voraussetzung des Videoladens bleibt unverändert. Der Rust-Motor, CAN-04-Referenz und frühere EXEs wurden nicht verändert. Keine Commits, Pushes, Branchwechsel oder Pakete. Nächster freizugebender Schritt: optionale OTR-CAN-/ffmsindex-Werkzeugkonfiguration; MP4Box bleibt Standard.

## 07.10.2026 – Bedienhinweis direkt hinter Schnittliste

- Hinter **Schnittliste** steht der vollständige Klammertext: **(Rot markierte Bereiche werden entfernt. Mit ‚Schnittanfang setzen‘ und ‚Schnittende setzen‘ legst Du diese Bereiche fest.)**. Der Hinweis ist mit 13 statt 18 Pixeln, normaler Schriftstärke und dezenter grauer Farbe von der Überschrift abgesetzt. Gemeinsamer Textumbruch hält ihn auch in schmalen Fenstern vollständig lesbar.
- Geändert: `MainWindow.xaml`, Nutzeranleitung und dieser Tagebucheintrag. Schnittlogik und Buttons unverändert. Betroffene Dateien vorab im ignorierten `.build`-Ordner gesichert.
- Prüfung: XAML-Einrückung und `git diff --check` geprüft; Release-Rebuild **0 Warnungen, 0 Fehler**; **647/647 Tests bestanden**, keine übersprungen. WPF-Vorschau des tatsächlichen Überschriften-XAML bei 1436 und 690 Pixeln Breite gerendert und visuell geprüft: einzeilig bei breiter Ansicht, vollständiger Umbruch bei schmaler Ansicht.
- Version **0.2.1 · Build 11 · RC2** unverändert. Vier vorhandene Lockdatei-Änderungen erhalten; kein Commit, Push oder Paket für diese Ergänzung.

## 07.10.2026 – Standardordner für eigene Cutlists

- **Einstellungen → Standardordner …** enthält zusätzlich **Eigene Cutlists**. Das dritte Feld bietet dieselbe Ordnerauswahl, direkte Pfadeingabe und unabhängige ×-Löschfunktion wie die Videoordner. Der Dialog ist auf 710 Pixel Höhe erweitert und bleibt bei kleinerem Arbeitsbereich scrollbar.
- **Lokale Cutlist laden** und **Cutlist speichern** verwenden den konfigurierten Cutlist-Ordner bei jedem erneuten Aufruf. Eine abweichende Auswahl im Dateidialog ersetzt die Vorgabe nicht. Ohne verfügbare Vorgabe bleibt beim Öffnen die Windows-Ordnerwahl und beim Speichern der Ordner des Originalvideos erhalten. Namensvorschlag, Cutlist-Inhalt, Server-Download und Upload-Zuordnung bleiben unverändert.
- Die vorhandene Einstellungsdatei wurde um den optionalen Wert `OwnCutlistsDirectory` erweitert. Ältere Dateien ohne dieses Feld behalten ihre Videoordner; fehlende/null-Werte werden leer behandelt. Pfadprüfungen laufen außerhalb des UI-Threads; Schließen während der Vorbereitung und doppelte Dialogaufrufe sind berücksichtigt.
- Geändert: `VideoFolderSettingsStore`, `VideoFolderPathResolver`, `VideoFolderSettingsViewModel`, `VideoFolderSettingsDialog` (XAML/Fensteraktionen), die Cutlist-Dateidialoge in `MainWindow.xaml.cs`, vorhandene Ordner-Tests, Nutzeranleitung und Testplan.
- Prüfung: regulärer Restore und Formatierung erfolgreich, Release-Rebuild **0 Warnungen, 0 Fehler**; **647/647 Tests bestanden**, keine übersprungen (Core 44, Cutlists 65, Media 115, App 423). Zehn neue Fälle prüfen Bestandskonfiguration, unabhängiges Speichern/Leeren, Vorrang des Cutlist-Ordners, bisherige Rückfallordner sowie ungültige, fehlende und null-Pfade.
- WPF-Prüfung: drei Felder bei 720 × 710 sowie kleines Fenster 520 × 360, Scrollen und erreichbare Abschlussbuttons; Cutlist-Feld anzeigen, unabhängig leeren, alle drei Werte speichern/erneut laden, Änderungen verwerfen und eigene Cutlist-Validierung geprüft. Speicherfehler bleiben sichtbar; keine Bindungsfehler. Gerenderte Ansichten visuell geprüft; produktive Einstellungen nicht verändert.
- Nächster Praxistest: eigenen Cutlist-Ordner einstellen und die Vorbelegung beim Laden sowie Erzeugen/Speichern einer Cutlist prüfen.
- Sicherungen und Prüfhilfen liegen im ignorierten `.build`-Ordner. Vorhandene lokale Änderungen einschließlich der vier Lockdateien erhalten; **0.2.1 · Build 11 · RC2** unverändert. Kein Commit, Push oder Paket.

## 07.10.2026 – Getrennte Standardordner für Original und Ausgabe

- Neuer Menüpunkt **Einstellungen → Standardordner …** mit zwei unabhängigen, optionalen Vorgaben: **Originalvideos** für den Videoladedialog und **Geschnittene Videos** für den MP4-Ausgabedialog. Vorhandene Ordner lassen sich auswählen oder als vollständiger Pfad eintragen; **×** entfernt nur die jeweilige Vorgabe. Dateiname und Ordner bleiben im Dateidialog frei änderbar.
- Die Vorgaben liegen getrennt von Werkzeug-, Cutlist- und Namenseinstellungen in `Settings/video-folder-settings.json` im Benutzerprofil. Änderungen gelten beim nächsten Dateidialog und bleiben nach Neustart erhalten. Leere oder später nicht verfügbare Ordner führen zur bisherigen Windows-Ordnerwahl; gespeicherte Vorgaben werden dabei nicht verworfen. Originalvideos werden nicht verschoben, Videoordner nicht angelegt.
- Ordnerprüfungen laufen außerhalb des UI-Threads. Mehrfachaufrufe sowie das Schließen eines Fensters während der Prüfung sind abgesichert. Ungültige/relative Pfade und Speicherfehler erscheinen verständlich im Dialog; Abbrechen und Schließen speichern keine Bearbeitung.
- Geändert: Menü und Ablauf in `MainWindow.xaml`/`.xaml.cs`, neuer `VideoFolderSettingsDialog` mit ViewModel, `VideoFolderSettingsStore`, `VideoFolderPathResolver`, Tests, Nutzeranleitung und Testplan. Die Änderungen aus Punkt 4 bleiben erhalten.
- Prüfung: regulärer Restore erfolgreich; geänderte C#-Dateien formatiert; Release-Rebuild und anschließende Builds des endgültigen Stands erfolgreich, **0 Warnungen, 0 Fehler**. Vollständiger Testlauf **637/637 bestanden**, keine übersprungen (Core 44, Cutlists 65, Media 115, App 413); 19 neue Fälle zu Persistenz, getrennten Vorgaben, Neustart, JSON-Fehlern, ungültigen/fehlenden Pfaden und Speicherfehlern.
- WPF-Prüfung mit isolierten Testeinstellungen: normale Größe 720 × 560 und kleine Größe 520 × 360, Scrollen, erreichbare Buttons, unabhängiges Leeren, Schließen ohne Speichern, gültiges Speichern und erneutes Laden, Validierungs- und Speicherfehlermeldungen. Keine Bindungsfehler; gerenderte Ansichten visuell geprüft. Die Prüfhilfe benötigte zunächst den regulären WPF-Dispatcher-Kontext; nach dessen Ergänzung bestanden alle Prüfungen. Produktive Nutzereinstellungen wurden nicht verändert.
- Nächster Praxistest: zwei Ordner in CAN einstellen, Neustart, Vorbelegung bei **Videodatei laden** und **Geschnittene Datei speichern** einschließlich nativer Ordnerauswahl bestätigen.
- Sicherungen und Prüfhilfen ausschließlich im ignorierten `.build`-Ordner. Die vier vorhandenen Lockdatei-Änderungen sind bytegenau erhalten; Version **0.2.1 · Build 11 · RC2** unverändert. Kein Commit, Push, Paket und keine Veröffentlichung.

## 07.10.2026 – Abschlussfenster mit Kontrollzeiten im geschnittenen Film

- Nach erfolgreichem Schnitt und Aufräumen ersetzt ein schlichtes, nichtmodales Abschlussfenster den bisherigen Erfolgs-Countdown. Es zeigt die fertige Datei sowie Anfang, Übergänge und Ende. **Hinweise kopieren** kopiert Dateipfad, Kontrollzeiten und Hinweise; **Schließen** beendet das Fenster. Das Protokoll bleibt optional aufklappbar und markierbar.
- Die Kontrollzeiten summieren die Laufzeiten der behaltenen Abschnitte. Sie beziehen sich auf den geschnittenen Film und sind als Orientierung aus dem Schnittplan gekennzeichnet; tatsächliche Schnittgrenzen können geringfügig abweichen. Benachbarte Entfernbereiche erzeugen keine zusätzlichen Übergänge.
- Der abschließende Hinweis lautet auf Nutzerwunsch **„Bitte im eigenen Player Deiner Wahl öffnen.“**; Fenster und Zwischenablage verwenden denselben zentralen Text. Auch nach dieser Textänderung: formatiert, regulärer Restore und Release-Rebuild erfolgreich (**0 Warnungen, 0 Fehler**), **618/618 Tests bestanden**, keine übersprungen.
- Praxistest am 07.10.2026 mit einer echten MP4: Abschlussfenster erschienen und Kopiertext vom Nutzer gezeigt; Übergang **00:45:25.640**, Ende **01:22:41.200**. Darstellung und Kopieren bestätigt; die Wiedergabeprüfung im externen Player ist davon unabhängig.
- Der Nutzer entscheidet über Zeitpunkt und externen Player. CAN öffnet keinen Player und behält Original und Schnittliste für Korrekturen. Die Ergebnismomentaufnahme bleibt auch nach späteren Änderungen am Schnittplan unverändert. Fehler und Abbruch öffnen kein Erfolgsfenster.
- Neue Dateien: `CutCompletionViewModel`, `CutCompletionDialog` (XAML und Fensteraktionen) und acht ViewModel-Tests. Der bestehende Erfolgsablauf in `MainWindow.xaml.cs` wurde angepasst; Nutzeranleitung und Testplan ergänzt.
- Prüfung: geänderte C#-Dateien formatiert; regulärer Restore und Release-Rebuild erfolgreich, **0 Warnungen, 0 Fehler**; **618/618 Tests bestanden**, keine fehlgeschlagen oder übersprungen (Core 44, Cutlists 65, Media 115, App 394).
- WPF-Prüfung mit künstlichem Schnittplan: normales Fenster 660 × 620, kleines Fenster 480 × 360, langer Dateiname und 30 Übergänge geprüft. Inhalt scrollbar, beide Buttons erreichbar, Kopiertext und Rückmeldung korrekt, vorheriger Zwischenablageinhalt wiederhergestellt, Eigentümerfenster bedienbar, Protokoll erhalten, Schließen erfolgreich und keine Bindungsfehler. Die gerenderten Ansichten wurden visuell geprüft. Ein erster Clipboard-Vergleich schlug fehl; zwei gezielte Wiederholungsläufe bestanden vollständig. Der anschließende Nutzertest mit einem echten Filmschnitt bestätigte das Abschlussfenster und den Kopiertext.
- Die eingeschränkte Umgebung ließ Windows-Pfadvariablen fehlen und verweigerte den Zugriff auf die lokale NuGet-Konfiguration. Erste Restore-Versuche scheiterten daran; der reguläre Restore mit freigegebenem Zugriff war erfolgreich. Prüfprogramme, Ansichten, Sicherungen und vorübergehende Umgebungsdateien liegen ausschließlich im ignorierten `.build`-Ordner.
- Die vier vorhandenen Lockdatei-Änderungen sind bytegenau erhalten; keine zusätzlichen Lockdatei-Änderungen. Version **0.2.1 · Build 11 · RC2** unverändert. Kein Commit, Push, Paket und keine Veröffentlichung.

## 05.10.2026 – Timeline per Mausklick positionieren

- Ein Klick auf die Slider-Spur oder die farbige Schnitt-Timeline setzt die Wiedergabeposition direkt auf die angeklickte Stelle. Reglerziehen und die bisherige Auswahl roter Schnittbereiche bleiben erhalten.
- Die horizontale Klickposition wird auf die Laufzeit abgebildet und auf Anfang/Ende begrenzt; ungültige Koordinaten oder fehlende Laufzeit lösen keinen Seek aus. Der bestehende asynchrone Wiedergabeablauf übernimmt Position, Slider-Aktualisierung und Fehlerbehandlung.
- Neue Tests prüfen Zeitumrechnung, Dateigrenzen, Seek-Verfügbarkeit, laufende Positionierung, Abbruch und Fehler.
- Prüfung am 05.10.2026: Release-Rebuild und anschließender Build des endgültigen Stands erfolgreich, **0 Warnungen, 0 Fehler**; vollständiger Testlauf: **610/610 bestanden**, darunter 33 neue Testfälle, 0 fehlgeschlagen, 0 übersprungen. Die geänderten C#-Dateien wurden formatiert.
- WPF-Prüfung im geladenen Hauptfenster mit Testplayer: Klicks auf graue/rote Schnitt-Timeline und Slider-Spur bei 25/50/75 % setzen Wiedergabe und Slider gemeinsam. Rote Auswahl bleibt umschaltbar und mit dem Schnittplan synchron; Reglerziehen, Schutz vor doppeltem Seek und fehlende Laufzeit geprüft. Keine Bindungsfehler und keine Nutzereinstellungen gespeichert. Die Prüfdateien liegen im ignorierten `.build`-Ordner.
- Der gesperrte Restore scheiterte an den bekannten leeren `win-x64`-Abschnitten der Test-Lockdateien; der reguläre Restore war erfolgreich. Vier zunächst falsch typisierte Testdaten wurden korrigiert. Die ausschließlich vom Restore erzeugten Test-Lockdateiänderungen wurden nach Prüfung aus der Sicherung zurückgenommen.
- Nutzerabnahme am 05.10.2026 bestätigt: Beide Timelines bleiben anklickbar und setzen die Wiedergabeposition; die Auswahl roter Schnittbereiche bleibt erhalten. Die kurz erwogene Beschränkung der unteren Timeline auf die Auswahl wurde vom Nutzer verworfen. Damit sind die drei Punkte Namensmaske, elf Framezeilen und Timeline-Klick abgeschlossen. Version 0.2.1, Build 11 und RC2 bleiben unverändert. Keine Veröffentlichung.

## 05.10.2026 – Elf sichtbare Zeilen in der Frametabelle

- Die Detailtabelle der Frame-Lupe wurde auf elf Framezeilen mit fester Zeilen- und Kopfzeilenhöhe erweitert. Der Detailbereich und die normale Fensterhöhe wurden entsprechend vergrößert; die Vorschau berücksichtigt die tatsächliche Höhe der Details. Kleine Fenster bleiben scrollbar.
- Die bestehende Auswahl-Nachführung bei ±10-Schritten bleibt erhalten. Navigation, Halbierungssuche und Schnittkantenübernahme wurden nicht verändert.
- Prüfung: Release-Rebuild am 05.10.2026 erfolgreich, **0 Warnungen, 0 Fehler**; vollständiger Testlauf: **577/577 bestanden**, 0 fehlgeschlagen, 0 übersprungen. Die Formatprüfung der geänderten C#-Datei war erfolgreich.
- WPF-Darstellungsprüfung mit künstlichen Framedaten: elf vollständige Tabellenzeilen und gemeinsam sichtbarer Ausgangs-/Zielframe nach +10 und −10 bestätigt. Normales Fenster (1050 × 1000), kleines Fenster (780 × 620) und eingeklappte Details geprüft; kleine Fenster bieten Scrollen und erreichbare Abschlussbuttons. Keine WPF-Bindungsfehler. Die Prüfdateien liegen ausschließlich im ignorierten `.build`-Ordner.
- Nutzerabnahme am 05.10.2026 mit realer Videodatei bestätigt: Die Screenshots zeigen elf vollständige Tabellenzeilen (157–167, ausgewählter Frame 162) sowie die angepasste Bildvorschau bei ein- und ausgeklappten Details. Der Nutzer bestätigte die Darstellung mit „super genauso :-)“.
- Version 0.2.1, Build 11 und RC2 bleiben unverändert. Keine Veröffentlichung.

## 05.10.2026 – Standard-Namensmaske ohne Bindestrich vor dem Folgentitel

- Die CAN-Standardmaske setzt vor den optionalen Folgentitel nur noch ein Leerzeichen. Der zugehörige Editorbaustein heißt jetzt **Folgentitel (Leerzeichen)**. Bestehende gespeicherte Masken einschließlich des bisherigen Bindestrich-Präfixes bleiben gültig.
- **CAN-Standardmaske** lädt die neue Vorgabe; die Nutzeranleitung wurde ergänzt und die bestehende Standardmaskenprüfung angepasst.
- Prüfung: Release-Rebuild am 05.10.2026 vom Nutzer erfolgreich ausgeführt, ohne Warnungen oder Fehler; vollständiger Testlauf: **577/577 bestanden**, 0 fehlgeschlagen, 0 übersprungen. Diese Ergebnisse wurden aus der Übergabe übernommen.
- Nutzerabnahme am 05.10.2026: Nach **CAN-Standardmaske** zeigt der Editor **Folgentitel (Leerzeichen)** und die Vorschau `Hunting Party - Die Moerderjagd S02E13 Xander Wax [25.08.2026]`. Der Nutzer bestätigte die Darstellung mit „Passt :-)“.
- Version 0.2.1, RC2 und lokale Buildnummer 11 bleiben unverändert. Keine Veröffentlichung.

## 03.10.2026 – Navy-CIS-Praxistest und Tagesabschluss

- Der Nutzer bestätigte die Lupe, Einzelframeschritte und die Auswahl von Keyframes in der Detailtabelle. Die Übernahme wurde mit dem ersten Filmstart bei 582,240 s praktisch verwendet; anschließend wurde eine korrigierte Cutlist gespeichert und mit CAN geschnitten.
- Die korrigierte Liste enthält die Behaltebereiche 582,240–1902,960 s und 2551,320–3645,400 s. Die geprüften ersten zehn Bilder der CAN-Ausgabe stimmen mit der Quelle ab 582,240 s überein. Im geprüften Übergang wurden keine Werbebilder gefunden; dort traten jedoch doppelte Video-PTS auf. Tonstichproben lagen vor dem Übergang bei 0 ms und danach bei etwa +8 ms gegenüber den angeforderten Quellzeiten. Das ersetzt keine vollständige Bild-/Tonabnahme.
- Externer Test mit CutlistDude 1.1.2 Build 96 unter WSL: zwei Behaltebereiche, Smart Rendering und finaler Mux in 17 Sekunden abgeschlossen. Die Ausgabe beginnt jedoch mit dem Quellbild bei 582,200 s; am zweiten Filmstart wird das Werbebild bei 2551,280 s übernommen. Renderplan und Bildvergleich bestätigen damit einen Ein-Frame-Versatz gegenüber den CAN-Schnittzeiten. Tonstichproben zeigten etwa −51 bis −56 ms gegenüber den angeforderten Quellzeiten; daraus allein folgt wegen der ebenfalls verschobenen Videobilder kein abschließendes Urteil zur Bild-/Ton-Synchronität.
- CutlistDude/CL_OFFSET, MP4Box-Modus und allgemeine Cutlist-Grenzen wurden nicht angepasst. Die externe Frame-Zuordnung bleibt der nächste Untersuchungspunkt. Frame-Lupe, ausdrückliche Kantenübernahme und zusätzliche Halbierungssuche bilden den heutigen abgeschlossenen Funktionsumfang.

## 03.10.2026 – Frame-Lupe, Schritt 3: Gewählten Frame als Schnittkante übernehmen

- Die Lupe zeigt die neue Schnittzeit und bietet **Schnittkante übernehmen**. Nur eine bestätigte, anzeigbare Vorschau mit Original-PTS innerhalb der Datei kann übernommen werden. Laden, fehlende/falsche/leere Vorschau und Bildanzeigefehler sperren die Übernahme.
- Die Zeit entsteht aus Original-PTS × Zeitbasis minus bekanntem Containerstart, mit der bestehenden 100-ns-Zeitauflösung. Eine Startkante des Entfernbereichs liegt vor dem ersten zu entfernenden Bild; eine Endkante vor dem ersten anschließend behaltenen Bild. Es gibt keinen versteckten ±1-Frameversatz und keinen automatischen Keyframe-Sprung.
- `ApplyFrameEdge` prüft das ursprüngliche Segment und die Kantenseite, ändert nur die angefragte Grenze und erhält deren Auswahl. Ungültige Positionen, umgekehrte/leere Bereiche, Überschneidungen und veraltete Ergebnisse lassen den Schnittplan unverändert. Die Lupe meldet Übernahmefehler und bleibt geöffnet. Erfolgreiche Übernahme schließt sie; Abbrechen/Escape/Fensterschließen ändern nichts.
- Original-PTS, Zeitbasis, Videostream und alte/neue Kantenzeit werden im vorhandenen App-Protokoll festgehalten. Die Cutlist-Datei wird weiterhin bewusst über **Cutlist erzeugen** gespeichert; sie erhält die korrigierten Keep-Abschnitte aus dem aktuellen Schnittplan.
- Release-Build **11**: **0 Warnungen, 0 Fehler**; **577/577 Tests bestanden**. Neue Tests prüfen bestätigte Vorschauen, Ladezustand, Containerstart bei 0/+2/−2 s, variable Zeitabstände, Kantengeometrie, atomare Fehlerbehandlung, veraltete Auswahl und den Export korrigierter Keep-Grenzen.
- WPF-Button mit echter ffprobe-/FFmpeg-Vorschau ausgeführt: Ausgangskante 2,200 s → ein Frame vor → Übernahme bei 2,240 s, korrekte Endkante und Abbrechen unverändert. Reale Auswahl mit Containerstart +2 s und variablen Bildabständen bestätigt. Fenster bei normaler/kleiner Größe gerendert und geprüft; keine Bindungswarnungen.
- Die vorangegangenen Navy-CIS-Praxistests des Nutzers bestätigen ±1, Tabellenwahl von Keyframes und Bildwechsel an mehreren Schnittkanten. Der separate MP4Box-Versuch mit der Originaldatei bestätigt `-splitx`-Startverschiebungen und einen genauen Einzelstart mit `-splitf`; beim Zusammenfügen entstehen jedoch 107 statt 104 angeforderter Bilder, auch mit libmpv bestätigt. Der MP4Box-Schnittmotor wird deshalb in diesem Schritt nicht geändert.
- Der anschließende Praxistest mit korrigierter Cutlist und externem CutlistDude-/Tonvergleich ist im Tagesabschluss oben dokumentiert. Eine vollständige Schnittabnahme, dauerhafte rohe Frame-Metadaten im Schnittplan, absoluter Dateiindex und der unabhängige Abgleich zum sichtbaren Hauptplayerbild bleiben spätere Arbeit. CutlistDude und CL_OFFSET wurden nicht verändert.

## 03.10.2026 – Frame-Lupe, Schritt 2: Shift+F, Bildvorschau und Suchnavigation

- Shift+F öffnet ein eigenes Lupenfenster für die zuletzt angeklickte Start- oder Endkante. Laufende Wiedergabe wird pausiert. Eine reine Bereichsauswahl reicht nicht; bei mehreren Videostreams wird die noch fehlende Zuordnung zur aktiven mpv-Spur ausdrücklich gemeldet.
- Die Ausgangsnähe wird aus Schnittzeit plus bekanntem Containerstart gesucht. Die Bildvorschau läuft unabhängig vom Hauptplayer: FFmpeg behält die Quellzeitstempel, wählt den PTS des analysierten Frames und liefert ein PNG. Der vom Filter gemeldete PTS und dessen Zeitbasis müssen zum gewählten Frame passen. Fehlende Original-PTS, doppelte/nicht aufsteigende Zeiten und mehrdeutige Bildausgabe erhalten keine bestätigte Vorschau.
- Normale Navigation bleibt zusätzlich verfügbar: ±1/±10, Strg für ±20. Die Halbierungssuche verwendet eigene Buttons oder Umschalt+Links/Rechts. Sie beginnt standardmäßig mit 2000 Frames und halbiert nach einem erfolgreich angezeigten Suchsprung. Normale Schritte verbrauchen die Folge nicht; Reset stellt den Startwert wieder her. An Dateigrenzen wird begrenzt; ohne Bewegung bleibt die Suchweite erhalten.
- Reicht der Analyseabschnitt nicht, wird er erweitert, bis genügend tatsächlich decodierte Frames verfügbar sind oder die Dateigrenze erreicht ist. Die Schrittzahl wird nicht aus einer Bildrate berechnet. Fehler und Abbruch räumen die Vorschau auf; Schließen beendet laufende Analyse-/Vorschauprozesse.
- Einstellungen → Frame-Lupe speichert einen Startwert zwischen 1 und 100000 in der bestehenden Benutzereinstellungsstruktur. Ungültige/fehlende Einstellungen fallen auf 2000 zurück; Speicherfehler werden gemeldet.
- Optionale Framedetails zeigen rohe PTS, Best-Effort-Timestamp, Paket-DTS, Zeitbasis, Keyframe, Bildtyp und Abstand zur Ausgangskante. Die sichtbare Nummer gilt ausdrücklich nur für den geladenen Abschnitt. Kleine Fenster behalten scrollbare Details und erreichbare Navigationsbuttons.
- Rohe negative Quellzeiten sind für die ffprobe-Analyse jetzt erlaubt; die frühere Einschränkung auf nichtnegative Intervallstarts wurde entsprechend angepasst und durch einen passenden Test ersetzt.

### Nachweise

- Finaler Release-Build 10: **0 Warnungen, 0 Fehler**. Vollständige Testsuite: **556/556 bestanden**.
- Echte ffprobe-/FFmpeg-Vorschauen bei 25 und 50 fps, benachbarte I-/B-Bilder, variable Bildrate und Containerstart bei 2 Sekunden bestätigt.
- Gesamter ViewModel-/Werkzeugablauf mit einem erzeugten 160-Sekunden-Video bei 25 fps: Ausgang 100 Sekunden → 2000 Frames zurück auf 20 Sekunden → 1000 Frames vor auf 60 Sekunden; nächster Schritt 500. Beide Vorschaubilder wurden über PTS und Zeitbasis bestätigt.
- WPF-Fenster ohne Anzeige auf dem Desktop gerendert und visuell geprüft: normale Größe, offene Framedetails, kleine Fenstergröße und Einstellungsdialog. Keine WPF-Bindungsfehler. Initialisierung, normaler Schritt und begrenzter Suchsprung wurden im selben Ablauf ausgeführt.
- Noch kein Nutzer-Praxistest von Shift+F im Hauptfenster oder mit Navy CIS/Dumb Money.

### Verbleibender Umfang

Dieser Schritt verändert keine Schnittkante. Die exakte Rückübernahme, Frame-Metadaten an den Schnittkanten, ein absoluter Dateiindex und der Abgleich zur tatsächlichen mpv-Bild-/Zeitkoordinate bleiben nächste Arbeitsschritte. Die geprüfte Bild-/PTS-Zuordnung gilt für die unabhängige FFmpeg-Vorschau. Große Analyseerweiterungen können je nach Quelldatei dauern. CutlistDude/CL_OFFSET und die bestehenden Schnittmotoren bleiben unverändert.

## 03.10.2026 – Frame-Lupe, Schritt 1: Kantenauswahl und Frameanalyse

- Tabellenklicks auf Anfang/Ende speichern jetzt zusätzlich die Kantenseite im `CutPlanViewModel`. Wechsel der Bereichsauswahl, Ersetzen, Entfernen, Reset und Neuladen verwerfen das alte Kantenziel.
- `FfprobeFrameRunner` liest einen begrenzten Abschnitt eines ausdrücklich ausgewählten Videostreams mit `-show_frames`. Original-PTS, Best-Effort-Timestamp, optionaler Paket-DTS, Dauer, Keyframe-Kennzeichen und Bildtyp bleiben getrennt erhalten; Zeitbasis und verfügbare Stream-/Container-Startzeiten werden mitgeführt.
- `LocalIndex` zählt nur innerhalb des Probe-Ergebnisses. Es gibt noch keinen absoluten Datei-Frameindex und keine bestätigte Zuordnung zum sichtbaren mpv-Bild. Seek-Preroll wird nicht abgeschnitten; fehlende Daten werden nicht erfunden.
- `HalvingFrameSearch` stellt unabhängig von der normalen Navigation die Folge 2000, 1000, 500, 250, 125, 62, 31, 15, 7, 3, 1 bereit. Ein eigener Startwert und Reset sind im Modell möglich; die Einstellungen und Bedienung sind noch nicht angeschlossen. Nur ein erfolgreich abgeschlossener Suchsprung soll die Folge weiterführen.
- Die vorhandene Navigation ±1/±10 sowie die Strg-Schritte, Cutlist-Zeitwerte und Schnittmotoren wurden nicht geändert. Shift+F ist weiterhin für den nächsten Oberflächenschritt vorgesehen.

### Nachweise

- Release-Build 8: **0 Warnungen, 0 Fehler**. Vollständige Testsuite: **523/523 bestanden**, davon 27 neue Fälle für Kantenauswahl, Halbierungsfolge und Frameanalyse.
- Separater Smoke-Test mit erzeugten H.264-MP4s bei 25 und 50 fps: echter Aufruf des neuen Dienstes, absolute Streamauswahl (Video hinter Audio), PTS-Abstände 0,04/0,02 Sekunden sowie Keyframe-/B-Bild-Daten bestätigt.
- Anfrage 2,2–3,2 Sekunden: tatsächlich gelieferte Frames 2,0–3,12 Sekunden (25 fps) bzw. 2,0–3,16 Sekunden (50 fps). Der tatsächliche Analyseanfang wird nicht mit dem angefragten Anfang gleichgesetzt.
- Probe am Videoende: 25 Frames, bei zwei abschließend ausgegebenen Frames kein DTS; die Werte bleiben leer. Audioauswahl wird als ungültiger Videostream abgewiesen. Abbruch eines gestarteten ffprobe-Prozesses beendet und wartet den Prozess ab.
- Noch kein praktischer Lupentest mit Navy CIS oder Dumb Money; die Lupenoberfläche ist noch nicht implementiert.

### Nächster Schritt nach Rückmeldung

Shift+F an die gespeicherte Kante anbinden, Analysefenster in der Oberfläche zeigen und die Zuordnung zwischen Quell-PTS und mpv-Zeit/Bild verifizieren. Danach zusätzliche halbierte Suche mit einstellbarem Startwert, normale Fein-Navigation und ausdrückliche Übernahme der Kantengrenze ergänzen. Klassische Cutlists speichern weiterhin Zeitwerte; Frame-Metadaten im Schnittmodell und ein vollständiger Frameindex folgen gesondert.

## 01.10.2026 – Upload-Korrektur und Cutlist-Einstellungen

Veröffentlichter Stand: **CAN 0.2.1 · Build 7 · RC2**. Die vorherige Ausgabe **0.2.0 Build 6 – RC2** bleibt unverändert verfügbar.

### Änderungen

- Beim Upload bleiben Autor, Programmname und Version der gespeicherten Cutlist erhalten. Die vorher fest eingetragenen Werte überschreiben diese Angaben nicht mehr.
- Die getrennten HTTP-Formularfelder verwenden `app=CutAssistantNext` und die numerische Version der laufenden CAN-Anwendung, unabhängig von einer geladenen Fremd-Cutlist.
- RC2 ist auch für normale lokale Builds hinterlegt. Die Patch-Version wurde auf 0.2.1 erhöht und Build 7 regulär erstellt.
- Ausführliche URL-Hilfe erscheint erst nach einem fehlgeschlagenen Verbindungstest. Ein erfolgreicher erneuter Test lässt sie ausgeblendet.
- Der Einstellungsdialog ist höher und wird am oberen Rand des aktuellen Monitor-Arbeitsbereichs platziert. Kleine Bildschirme behalten die Scrollmöglichkeit.
- Die zusätzliche HTTPS-Adresse von Sniplist wird mit gültigem FRED akzeptiert, ohne sie im Dialog hervorzuheben. Details stehen in ADR-009.
- Nutzeranleitung und Architekturentscheidungen wurden ergänzt. Die Windows-x64-Lockdateien berücksichtigen Version 0.2.1; externe Paketversionen bleiben unverändert.

### Nachweise

- Letzter Release-Build: **0 Warnungen, 0 Fehler**; vollständige Testsuite: **496/496 bestanden**.
- Die Windows-x64-Paketwiederherstellung mit `--locked-mode` ist erfolgreich.
- Echte Testuploads bestätigten den Erhalt der Cutlist-Metadaten sowie die Annahme von `app=CutAssistantNext` (ID 2079437) und HTTP-`version=0.2.0` (ID 2079440). Die HTTP-Felder sind nicht separat in der heruntergeladenen Cutlist sichtbar; die Zuordnung beruht auf der jeweils getesteten Anwendung. Weitere Details in ADR-010.
- Der Benutzer hat die Löschung sämtlicher Test-Cutlists bestätigt.
- Der spätere Upload aus CAN 0.2.1 wurde mit Server-ID 2079448 bestätigt (`GeneratedOn=2026-10-01 20:40:32`). Die Serverfassung erhält Programmname, Version, Autor, Schnittbereiche, Namensvorschlag und Kommentar der lokalen Cutlist. Damit ist auch der Upload-Ablauf mit HTTP-Version 0.2.1 praktisch bestätigt; die HTTP-Felder selbst werden nicht separat in der Cutlist angezeigt.
- Der Benutzer hat die vergrößerte und nach oben verschobene Fensterdarstellung bestätigt.
- Nach Veröffentlichung: Installation in einer VM mit GPAC, .NET 10 und FFmpeg bestätigt. „Grey’s Anatomy – Durchs Feuer“ (HQ-MP4) wurde in drei Behaltebereichen geschnitten und vollständig zusammengefügt; das Protokoll endet mit „Fertig.“. Die Cutlist stimmt mit den Schnittaufrufen überein und enthält CAN 0.2.1 sowie Autor Joerg. Bild und Ton der fertigen Datei wurden vom Benutzer als einwandfrei bestätigt.

- Die anschließende Deinstallation der Setup-Version in der VM wurde vom Benutzer als erfolgreich bestätigt.

- Der separate Portable-ZIP-Schnitt mit drei Behaltebereichen wurde ebenfalls erfolgreich abgeschlossen; Bild und Ton der fertigen Datei wurden vom Benutzer als einwandfrei bestätigt. Das neue Protokoll verwendet andere temporäre Dateien als der Setup-Test und zeigt drei abgeschlossene Segment-Schnitte, vollständiges Zusammenfügen und einen erfolgreichen Abschluss.

### Zusätzlicher Server-Praxistest

- Mit konfigurierter Sniplist-HTTPS-URL wurden Verbindungstest, Suche (zwei Treffer) und Download mit geladenen Schnittbereichen bestätigt.
- Der anschließende Upload war erfolgreich; der Dialog zeigt Server-ID 2079449. Ein separater Inhaltsabgleich dieser Serverfassung ist nicht dokumentiert.
- Die vorgesehenen Funktionsprüfungen für Setup, Portable-ZIP und den zusätzlichen Serverablauf sind damit abgeschlossen. Dies ist keine allgemeine Garantie für alle Dateien oder Serverzustände.

### Veröffentlichung um 20:03 Uhr MESZ

- Änderungen mit Commit `dcf4123` gesichert und nach GitHub gepusht.
- Setup und Portable-ZIP aus dem frisch entpackten Quellarchiv dieses Commits gebaut: 496/496 Tests, keine Buildwarnungen oder Fehler.
- 148 Portable-Dateien geprüft; Start mit korrekter Versionsanzeige und reguläres Beenden erfolgreich.
- Alle sechs Uploads anhand von Größe und GitHub-SHA-256-Digest mit den lokalen Dateien abgeglichen.
- Nach Nutzerauftrag als Vorabversion [v0.2.1-build7-rc2](https://github.com/jmagull/cut-assistant-next/releases/tag/v0.2.1-build7-rc2) veröffentlicht. Tag-Zuordnung und öffentlicher Status bestätigt. Prüfbericht und Veröffentlichungsnachweis wurden nach dem Paketbau ergänzt.
