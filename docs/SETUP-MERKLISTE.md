# Setup-Merkliste

## Build 61 – Abschlussstand vom 18.11.2026

Build 61 enthält die EAC3-Dialogkorrektur und die abgeschlossene Tastaturkorrektur für A bis Z, Ä/Ö/Ü und Buchstabe + Pfeiltaste. Die persönliche Funktions- und Installationsabnahme unter Windows 11 ist abgeschlossen. Version 1.0.3, Build 61 und Dateiversion 1.0.3.61 bleiben konsistent. [Abnahmenachweis](ABNAHME-BUILD61-20261118.md). Die technische Abschlussprüfung und neue Paketnachweise stehen im finalen Paketbericht. Veröffentlichung bedarf einer gesonderten Freigabe. Die folgenden datierten Einträge bewahren ihre historischen Ergebnisse.


## Lokal umgesetzt – Schnittshuffle über alle Schnittgrenzen

Die vorhandenen Pfeile laufen chronologisch über alle markierten Anfangs- und Endgrenzen. Tabelle und Timeline folgen der Auswahl. Einzelbildkontrolle zwischen zwei Klicks lässt die zuletzt angesprungene Grenze als Anker stehen. Angrenzende Bereiche haben zwei Stationen am gleichen Zeitpunkt. Die äußeren Grenzen beenden den Lauf.

[Prüfnachweis und Anleitung zur persönlichen Abnahme](SCHNITTSHUFFLE-PRUEFFASSUNG.md).

## Cut Assistant Next 1.0.3 Build 54 – stabile Version

Aktueller gemeinsamer Stand im ursprünglichen Repository **cut-assistant-next**; nach ausdrücklicher persönlicher Freigabe vom **08.11.2026** in `main` übernommen und als stabile [GitHub-Latest-Version](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54) veröffentlicht. Dateiversion **1.0.3.54**, libmpv **0.41.0**, mitgelieferter otr-can **0.1.6-audio-diag.1**. Alte Funktionszweige sind historische Quellen; es gibt eine gemeinsame CAN-Version.

Spotlight-CAN ist unter **Werkzeuge → Spotlight-CAN – Visuelle Werbesuche** integriert: Werbeblöcke anhand von Vorschaubildern grob markieren, bestätigte Schnittbereiche direkt an CAN übergeben und dort mit Player/Frame-Lupe präzisieren. Größe, Position und Maximierungszustand werden über CAN-Neustarts erhalten. Mehrmonitor-/DPI-Korrektur hält das Fenster bei geänderter Bildschirmkonfiguration sichtbar. Die Detailsuche hat standardmäßig zwei Sekunden Bildabstand; den letzten Bereich bei Bedarf in CAN mit **Videoende** bis zum tatsächlichen Dateiende abschließen.

Der normale otr-can-Audiomodus prüft streng und verändert bei einem Fehler keine Samples. Bei geeigneten Befunden stehen Abbrechen, ein ausdrücklich bestätigter vollständiger MP4Box-Neustart, Tonspur-Abwahl bei Mehrspurdateien oder **AAC-Zeitlücken reparieren (experimentell)** zur Wahl. Die Reparatur benötigt ausdrückliche Zustimmung, ergänzt nur nachgewiesene unterstützte Lücken positionsgenau mit Stille und prüft den gesamten Schnitt unabhängig. Keine allgemeine Sampletoleranz, keine automatische Reparatur und keine Wiederherstellung verlorener Originaltöne.

Der passende Motor liegt ausschließlich unter **`tools/otr-can/otr_can.exe`** relativ zur Anwendung; gespeicherte Werkzeugpfade werden nicht überschrieben. Für eine ZIP den vollständigen Inhalt in einen frischen Ordner entpacken. Die Portable-Fassung verwendet wie das Setup CANs Benutzereinstellungen unter dem lokalen Windows-Benutzerprofil. Beim Setup-Upgrade können alte `runtime`-Dateien verbleiben; sie werden nicht verwendet.

Voraussetzungen: **Windows 11 x64**, **.NET 10 Desktop Runtime x64**, für otr-can **Microsoft Visual C++ v14 Redistributable x64**. FFmpeg/ffprobe, GPAC/MP4Box und FFMS2/ffmsindex separat einrichten; keine Windows-Codec-Pakete erforderlich. Windows 10 ist nicht persönlich validiert. Bild, jede Tonspur und Schnittübergänge weiterhin selbst kontrollieren. QUICK AND COPY führt keine samplegenaue Tonprüfung aus; AVI bleibt experimentell.

**Cut Assistant Next 1.0.3 Build 54 wurde persönlich erfolgreich geprüft.** Insbesondere Setup in der Windows-VM: Grey’s Anatomy regulär sowie NCIS Sydney – Breathless, S02E07 nach ausdrücklich bestätigter AAC-Reparatur; Bild, Ton und Drei-Sekunden-Vorschau positiv. Die weitergehende persönliche Setup-/ZIP-/Spotlight-/Mehrspur-/Klebecenter-Abnahme von Build 53 bleibt separat zugeordnet.

[Downloads](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.3-build54) · [Release Notes](RELEASE-NOTES-1.0.3.md) · [Spotlight-Anleitung](SPOTLIGHT-README.md) · [Abnahme und Veröffentlichung](RELEASE-1.0.3-BUILD54-PUBLISHED-20261108.md). Die folgenden datierten Entwicklungsstände und alten Prüffassungen sind historische Nachweise, keine aktuelle Installationsanleitung.


## Cut Assistant Next 1.0.3 Build 52 – eingefrorener Paketsatz

Das x64-Setup verwendet den gewohnten Namen, Programmordner und die bisherige Installationskennung. Für die Portable-Variante die ZIP vollständig in einen eigenen Ordner entpacken. Der lokale Paketsatz enthält die geprüften Build-52-Programmdateien und die aktuelle Dokumentation. [Pakete und Voraussetzungen](FREEZE-1.0.3-BUILD52.md)

## CAN 1.0.3 Build 51 – lokale Audio-Prüffassung

Das x64-Setup heißt Cut Assistant Next und verwendet den bisherigen Programmordner und die bestehende Installationskennung. Portable-Nutzer entpacken die ZIP in einen eigenen Ordner. Beide Varianten greifen auf die bestehenden CAN-Einstellungen zurück. Die .NET 10 Desktop Runtime x64 und die Werkzeuge des gewählten Motors werden separat eingerichtet. [Dateien, Voraussetzungen und Prüfung](PAKETE-BUILD51-20261105.md)

## Power-User 2 – 03.11.2026

- [x] Dritte dauerhafte Layoutoption, kompatible Werte 0/1/2 und sichtbare Namen Standard / Power-User 1 / Power-User 2.
- [x] Vorhandene Schnittbuttons und Suche beim Player anordnen; rote/grüne Vormerkung und kompakte rechte Gruppen.
- [x] Rückwechsel, Bindungen, Tabellen-/Kantenauswahl und ursprüngliche Darstellungswerte erhalten.
- [x] Build ohne Warnungen/Fehler, 1728 Tests nach Buttonkorrektur; zwölf ursprüngliche native Gruppen und gezielte Ausrichtungsprüfung, tatsächliche WPF-Aufnahmen gesichert.
- [x] Version 1.0.3 / Zähler 48 und vorhandene Release-Artefakte erhalten.
- [x] Persönliche Sichtprüfung beider Modi und der korrigierten Buttonausrichtung; Christmas Cookbook in Power-User 2 für Ton, Bild, Schnitt und Drei-Sekunden-Vorschau bestätigt.
- [ ] Echte Windows-/Mehrmonitor-/Hochkontrastwechsel nach Bedarf zusätzlich prüfen; WPF-Root-DPI bis 200 % und Farbzweigtests bereits bestanden.

[Abschlussbericht](POWER-USER-2-IMPLEMENTIERUNG-20261103.md). Kein Paket- oder Veröffentlichungsauftrag.

## Entwicklungsstand 03.11.2026 – CAN 1.0.3

**03.11.2026 – eingefrorener Entwicklungsstand CAN 1.0.3, Buildzähler 48.** Gemeinsame Server-/Lokal-Cutlist-Tabelle, Rot/Entfernen und Grün/Behalten mit dynamischer Vorschau sowie Standard / Power-User 1 / Power-User 2 einschließlich Buttonausrichtung sind umgesetzt. Letzter technischer Stand: **1.728/1.728 Tests**, Release-Build ohne Warnungen/Fehler. Quellstand und Dokumentation werden auf Nutzerauftrag committet und gepusht; keine neuen Pakete und keine Veröffentlichung ohne gesonderte Freigabe. Öffentlich bleibt der dokumentierte stabile Stand **CAN 1.0.2 Build 48**. [Freeze und Prüfgrenzen](FREEZE-1.0.3-20261103.md).

[Entwicklungsnotizen 1.0.3](RELEASE-NOTES-1.0.3.md) · [Cutlist-Tabelle](CUTLIST-TABELLE-IMPLEMENTIERUNG-20261103.md) · [Schnittmodi und Vorschau](SCHNITTMODI-TIMELINE-20261103.md).

- [x] Lokale Suche nach Originaldateiname + `.cutlist` in genau zwei Verzeichnissen; Server und Lokal gemeinsam ohne Vorauswahl anzeigen.
- [x] Gleichnamige Dateien nach Inhalt vergleichen, Unterschiede erhalten; Dauer vereinheitlichen, registrierte Downloads eindeutig benennen.
- [x] Gültige begonnene Cutlists zulassen; keine unbelegte Anzeige „Unfertig“. Lokale Datei bei Serverwahl und Ablehnung schützen.
- [x] Offene Schnittanfänge beim Speichern schützen.
- [x] Rot/Entfernen und Grün/Behalten dauerhaft einstellen, erst beim nächsten Film anwenden.
- [x] Vorgemerkten Anfang mit fester Linie und beweglicher halbtransparenter Vorschau sichtbar machen; Esc-Abbruch. Damit ist der Wunsch nach deutlicheren offenen Schnittmarkierungen technisch umgesetzt.
- [x] Build/1709 Tests und WPF-Prüfungen; persönliche Tabellen-/Dauer-/Downloadbeschriftungs- und Rot-/Grün-Anzeigeprüfung dokumentieren.
- [x] Chicago-Fire-otr-can-Prüfung mit Bild, Schnitt, beiden Tonspuren und Drei-Sekunden-Vorschau getrennt vom späteren grünen Modus festhalten.
- [x] Vollständiger grüner Filmschnitt mit Santa Tell Me persönlich für Ton/Bild/Schnitt/Drei-Sekunden-Vorschau positiv gemeldet; vier Keep-Bereiche, beide Motorprotokolle, gespeicherte Cutlist und Servereintrag belegt. [Praxisnachweis](SANTA-TELL-ME-GRUENER-PRAXISTEST-20261103.md).
- [ ] Gespeicherte begonnene Arbeit persönlich erneut laden und fortsetzen; technische Roundtrip-Tests bestehen bereits.
- [ ] Neue Setup-/Portable-/VM-Prüfungen nur für einen gesondert beauftragten neuen Paketsatz planen.

Kein Auftrag für Commit, Push, neue Version/Buildnummer, Paketbau oder Veröffentlichung. Die folgenden datierten Listen bleiben als Historie erhalten.

## Veröffentlichungsauftrag 31.10.2026 – Build 47

- [x] Produktstand Build 47 eingefroren, Setup/Portable/Quellen und Prüfsummen technisch geprüft (1593 + 1321 Tests).
- [x] Persönliche Setup-/Portable-Funktionsläufe und separate aktuelle Build-46-Arbeits-PC-Schnitte dokumentiert.
- [x] Freeze, Commit, Push und Veröffentlichung ausdrücklich freigegeben; ältere Releases erhalten.
- [x] Release-Commit ae6cc93 und Tag gepusht, acht Assets als Entwurf hochgeladen und SHA-256 verglichen, anschließend als stabile Latest-Version veröffentlicht.
- [x] Tatsächlichen Commit-/Tag-/Release-/Digestnachweis ergänzt; alter Build-41-Release samt Assets erhalten.

[Veröffentlichungsnachweis](RELEASE-1.0.2-BUILD47-PUBLISHED-20261031.md). Die folgenden datierten Aufgaben bewahren ihren damaligen Stand.

## Entwicklungsauftrag 29.10.2026 – Build 46

- [x] QUICK als pragmatischen Streamcopy-Weg mit bestätigter Mehrspurzuordnung umsetzen.
- [x] Meckerecke ergänzen; Hinweise allein verhindern keinen Erfolg, keine zusätzlichen Vollprüfungen.
- [x] Build/1576 Tests, 27 native QUICK- und 21 bisherige Fälle, drei reale Referenzen technisch positiv.
- [x] Eigener Build-46-QUICK-Praxislauf mit AAC+AC-3 in 23,74 s: Bild/Ton/Klebestelle/Drei-Sekunden-Vorschau persönlich bestätigt.
- [x] Neuer John-Wick-MP4Box-Mehrspurlauf mit AAC+AC-3 in 16,44 s: Ton/Bild/Übergang/Klebestelle/Drei-Sekunden-Vorschau persönlich positiv.
- [ ] Weitere persönliche Referenz-/Setup-/Portable-/VM-Prüfungen getrennt dokumentieren.
- [x] Bestätigten Stand am 29.10.2026 auf Nutzerauftrag als Build 46 einfrieren.
- [x] Setup, Portable, CAN-/Motor-/libmpv-Quellen und Prüfsummen erstellt, technisch geprüft und schreibgeschützt eingefroren (1576 + 1304 Tests, 27 QUICK-/21 Enthusiast-Fälle, UI/Player positiv).
- [x] Danach Commit **f60e480** und Push nach origin/main erfolgreich; vorbestehende lokale Produktions-Locks ausgeschlossen.
- [ ] Veröffentlichung ausschließlich nach erneuter ausdrücklicher Ansage.

[Nachweis](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md). Build-45-Freeze unverändert.

## Freeze-Auftrag 29.10.2026 – Build 45

- [x] Tonspurhinweis persönlich anhand des Build-45-Screenshots bestätigt.
- [x] Bestätigten Produktstand für Paketierung unverändert festhalten.
- [x] Setup, Portable, CAN-/Motor-/libmpv-Quellen und Prüfsummen als separaten Build-45-Paketsatz erstellt/geprüft; acht Auslieferungsdateien und manifestierten Quellsnapshot schreibgeschützt eingefroren.
- [ ] Neue persönliche Setup-/Portable-/VM-Abnahme getrennt halten; zehn positive Build-44-Setup-Fälle sind keine pauschale Build-45-Paketabnahme.

[Paketbericht](RELEASE-1.0.2-BUILD45-RESULT.md). Keine neue Veröffentlichungsfreigabe.

## Vormerkung 29.10.2026 – mögliche spätere Werkzeugrubrik

- [x] Im Entwicklungsbuild 44 den separaten Tonspurkopie-Eintrag aus dem Klebecenter-Menü entfernen. Tonspuren direkt beim Zusammenfügen wählen; keine Vorbereitungskopie erforderlich. Bisherigen Kopierdienst erhalten. Menü am 29.10.2026 persönlich bestätigt; Setup/ZIP/Quellen für Build 44 erstellt und technisch geprüft; persönliche neue Paketabnahme offen. Build-43-Pakete unverändert.
- [ ] Falls weitere Werkzeuge hinzukommen, eine gemeinsame Rubrik prüfen und die eigenständige Tonspurkopie dort wieder berücksichtigen.
- [ ] Martins Ansatz einer Werbebildervorschau berücksichtigen; Konzept und Umsetzung noch offen.
- [ ] Ein-/Ausblenden von Untertiteln als weiteres mögliches Werkzeug berücksichtigen; noch kein Umsetzungsauftrag.

Die folgenden Einträge bewahren ihren jeweiligen historischen Stand.

**Stand 27.10.2026: CAN 1.0.2 Build 41, otr-can 0.1.6, libmpv 0.41.0.** [Versionen](VERSIONEN.md), [Paketbericht](RELEASE-1.0.2-BUILD41-RESULT.md).

## Erledigt

- [x] Filmteile/Reihenfolge im Klebecenter wählen, danach Tonspur je Teil. Keine Vorbereitungskopie.
- [x] Technische Prüfung, Abschlussdialog und Kontrollplayer mit drei Sekunden Vorlauf.
- [x] Eigener John-Wick-Lauf AC-3/AAC persönlich positiv bestätigt.
- [x] Zweiter eigener Lauf AAC/AAC persönlich positiv bestätigt.
- [x] Build-40-Setup, Portable, Quellen, Motor-/libmpv-Quellen, Relink und Prüfsummen erstellt/geprüft.
- [x] Voraussetzungstext auf 0.1.6 korrigiert, Version beim Paketbau abgeglichen. Motor war bereits 0.1.6.
- [x] Setup-Screenshot zeigt den korrigierten Build-40-Hinweis.

## Weitere Paketvarianten

- [x] Arbeits-PC-Funktionslauf nach Umstieg auf Setup Build 40: beide Furiosa-Schnitte mit otr-can und Klebecenter samt allen Prüfstellen positiv gemeldet.
- [ ] Weitere Installationsvarianten gesondert prüfen, soweit gewünscht.
- [x] Erster VM-Setup-Fall: Die Teufelsbrigade AVI mit MP4Box, Ton/Schnitt/Bild/Drei-Sekunden-Vorschau positiv.
- [x] Zweiter VM-Setup-Fall: Die Teufelsbrigade AVI mit otr-can 0.1.6, MP3→AAC; Ton/Bild/Schnitt/Drei-Sekunden-Vorschau positiv.
- [x] Dritter VM-Setup-Fall: Grey’s Anatomy MP4 mit MP4Box, drei Abschnitte; Ton/Bild/Schnitt/Drei-Sekunden-Vorschau positiv.
- [x] Vierter VM-Setup-Fall: Grey’s Anatomy MP4 mit otr-can 0.1.6; Ton/Bild/Schnitt/Drei-Sekunden-Vorschau positiv. AVI und MP4 damit jeweils mit beiden Motoren bestätigt.
- [x] Fünfter VM-Setup-Fall: Furiosa HD mit MP4Box, fünf Abschnitte und Zuordnung der kleinen Überlappung an Übergang 1; Bild/Ton/Schnitt/Drei-Sekunden-Vorschau positiv.
- [x] Sechster VM-Setup-Fall: Furiosa HD mit otr-can 0.1.6, AAC/AC-3 technisch geprüft; Bild/Schnitt/Ton/Drei-Sekunden-Vorschau positiv. AVI, HQ und HD damit jeweils mit beiden Motoren bestätigt.
- [x] Siebter VM-Setup-Fall: Furiosa Teil 2 HD mit MP4Box, zwei Abschnitte; Bild/Schnitt/Ton/Drei-Sekunden-Vorschau positiv.
- [x] Achter VM-Setup-Fall: Furiosa Teil 2 HD mit otr-can 0.1.6; Bild/Schnitt/Ton/Drei-Sekunden-Vorschau positiv, beide Tonspuren technisch geprüft.
- [x] Neunter VM-Setup-Fall: Furiosa-Klebecenter mit AAC/AAC, Bild/Ton/Klebestelle/Drei-Sekunden-Vorschau positiv.
- [x] VM-Deinstallation persönlich bestätigt; Diagnoseordner mit protocol.txt im Filmordner als Rest beobachtet.
- [x] Build 41: nach Erfolg Protokoll und leeren Arbeitsordner bereinigen, bei Fehler/Abbruch Diagnose erhalten; vier Regressionstests und 21 native Fälle positiv.
- [x] Build-41-Setup auf dem Arbeitsrechner mit John Wick: temporäre Datei weg; Bild/Ton/Schnitt/Drei-Sekunden-Vorschau und Klebecenter positiv.
- [ ] Neue Build-41-ZIP-/VM-Bereinigung getrennt prüfen, soweit vorgesehen.
- [x] Erster VM-Portable-Fall nach Setup-Deinstallation: Grey’s Anatomy mit MP4Box, Bild/Ton/Schnitt/Drei-Sekunden-Vorschau positiv.
- [x] Zweiter VM-Portable-Fall: Teufelsbrigade AVI mit otr-can 0.1.6, sechs Abschnitte, Bild/Ton/Schnitt/Drei-Sekunden-Vorschau positiv.
- [x] Dritter VM-Portable-Fall: Furiosa-Klebecenter AAC/AAC; Bild/Ton/Klebestelle/Drei-Sekunden-Vorschau positiv.
- [x] Persönliche ZIP-Prüfrunde Build 40 mit „damit zip check“ ausdrücklich abgeschlossen.
- [ ] Persönliche neue Fehler-/Abbruchfälle nach Bedarf.

Keine Veröffentlichung ohne Freigabe. Dokumentationsabgleich ändert weder Pakete noch Zähler 40. Die folgenden historischen Planungen sind keine aktuelle Aufgabenliste.

## Historische Planung und Ausgangspunkt vom 26.10.2026

## Klebecenter – vorgemerkt am 26.10.2026

**Fortsetzung geplant für morgen, 27.10.2026.** Als erster Praxisfall dienen **John Wick: Kapitel 4, Teil 1 und Teil 2**. Die Einbindung des Zusammenfügens in CAN ist noch offen; ein separat mit FFmpeg erzeugter Referenzfilm ist bereits erfolgreich geprüft.

- [x] **Erster Baustein: Tonspurkopie für weitere Filmteile.** In Build 38 umgesetzt: bereits geschnittenen Filmteil laden, unter **Tonspuren → Tonspur für Filmteile auswählen …** eine Spur bewusst wählen und eine zusätzliche MP4-Kopie ohne Neukodierung speichern. Der Nutzer hat den Ablauf mit John Wick Teil 1 samt Erfolgsprotokoll und Abschlussmeldung persönlich bestätigt. Die neue Kopie enthält AAC/Deutsch/Stereo; der automatische Notfallweg für Teil 2 ist ebenfalls persönlich bestätigt. [Umsetzung und Grenzen](TONSPURAUSWAHL-FILMTEILE-20261026.md).
- [ ] **Teile auswählen:** bereits geschnittene Filmteile für einen gemeinsamen Film auswählen und ihre Reihenfolge festlegen.
- [ ] **Tonspuren auswählen:** pro Teil die passenden Spuren wählen und deren Eignung für das Zusammenfügen prüfen; insbesondere Sprache, Codec, Kanalzahl und Samplerate. Die vorhandene bewusste Tonspurauswahl bildet die Grundlage.
- [ ] **Kleben:** die vorbereiteten Teile zu einer neuen Datei zusammenfügen und anschließend den Übergang sowie Bild und Ton kontrollieren. Vorhandene Teile erhalten.

**Aufhänger für die nächste Sitzung:** Teil 1 wurde mit Build 38 als **John Wick Kapitel 4 Teil 1 otr-can - AAC.mp4** gespeichert. Teil 2 ist die erfolgreiche AAC-Notfallausgabe **John Wick Kapitel 4 Teil 2 mit Audio Korrektur.mp4**. Beide haben eine passende AAC-Stereospur mit 48000 Hz. Beide Dateien wurden anschließend separat mit FFmpeg zu **John Wick Kapitel 4 mit Audio Korrektur.mp4** zusammengefügt; der Nutzer bestätigt den sauberen Übergang. Laufzeit **02:38:49.160**, Klebestelle **01:57:37.120**, Drei-Sekunden-Vorlauf **01:57:34.120**. Bild vollständig unverändert, Ton unter Beachtung des AAC-Paddings einmal durchgehend kodiert. [Geprüftes Muster und Zeitstempelfallstrick](JOHN-WICK-4-KLEBECENTER-REFERENZ-20261026.md).

## Historische Setup- und Abnahmeplanung

Die folgenden Abschnitte beschreiben ihre jeweils datierten früheren Stände. Den aktuellen Stand und die nächsten Schritte nennen der Überblick und der Klebecenter-Eintrag oben.

## Eingefrorener Paketsatz – 13.10.2026

- [x] **Öffentliche Veröffentlichung Build 29 RC3:** auf Nutzerauftrag freigegeben, sieben unveränderte Downloads über GitHub-Größen und SHA-256-Digests geprüft. [Nachweis](RELEASE-PUBLICATION-BUILD29-RC3.md). Ältere Build-16-Ausgabe erhalten.

- [x] **0.3.0 · Build 29 · RC3** aus festem, gepushtem Quellcommit gebaut; Setup, Portable-ZIP, CAN-/Motorquellen und libmpv-Quellen-/Relink-Pakete samt Prüfsummen erstellt. **1076/1076 Tests**, 249 Portable-Dateien und vollständiger Quellsnapshot geprüft. [Paketnachweis](RELEASE-BUILD29-RC3-RESULT.md).
- [x] Vier lokale Produktions-Lockänderungen und Altartefakte erhalten; Quell-/Binärsatz und Prüfsummen eingefroren.
- [x] **Produktivinstallation und Schnittprüfung Build 29:** vom Nutzer am 13.10.2026 positiv bestätigt; Torchwood S4E7 mit MP4Box und S4E6 mit otr-can nach Lupenkontrolle. MP4Box-Doppelszene bei 15:05 für S4E6 separat dokumentiert.
- [x] **Separate Portable-/VM-Paketabnahme Build 29:** Setup-Installation, Greys Anatomy / Durchs Feuer mit MP4Box und otr-can sowie Deinstallation in der VM bestätigt. Portable-Appstart, Pfade einrichten und Teufelsbrigade-AVI mit beiden Motoren ebenfalls bestätigt. [Persönliche Paketprüfung](RELEASE-BUILD29-RC3-RESULT.md). Installationstyp/frisches Profil nicht gesondert unterschieden.

## Offener Bedienwunsch – Frame-Lupe, 13.10.2026

- [x] **Suchsprung nur bei Richtungswechsel halbieren.** In Build 27 umgesetzt und technisch geprüft; am 13.10.2026 vom Nutzer als „Halb frame sprung check“ persönlich bestätigt. Erster Suchsprung mit dem eingestellten Startwert. Weitere Suchsprünge in derselben Richtung behalten diesen Wert. Erst beim Wechsel nach links/rechts halbiert sich der Wert; der Sprung in die neue Richtung verwendet bereits den halbierten Wert. Beispiel bei Startwert 2000: **+2000 → +2000 → −1000 → −1000 → +500**. Mindestwert 1 Frame beibehalten; **Suche neu starten** setzt Startwert und gemerkte Suchrichtung zurück. Normale ±1/±10-/±20-Schritte bleiben erhalten.
- [x] **AVI-Lupe und Schnitt mit beiden Verfahren:** Nutzer bestätigt am 13.10.2026 die funktionierende AVI-Lupe und Teufelsbrigade-Schnitte mit MP4Box sowie otr-can, jeweils ohne Blitzer. [Abnahmenachweis](AVI-FRAME-LUPE-20261013.md#persönliche-abnahme--13102026). AVI-Abnahme für **0.3.0 · Build 26 · RC3**; Richtungswechsel-Regel und FFmpeg-Versionsprüfung anschließend in **Build 27** umgesetzt. [Prüfnachweis](LUPEN-SUCHRICHTUNG-FFMPEG-20261013.md).

## Bedienung – Ergänzung vom 11.10.2026

- [x] Timeline-Klick und Reglerziehen: am 05.10.2026 umgesetzt, technisch geprüft und persönlich bestätigt; Nachweis im [Tagebuch](TAGEBUCH.md#05102026--timeline-per-mausklick-positionieren).
- [x] Fenstergrößen von Schneiden, Fortschritt/Protokoll, Schneiden abgeschlossen und Cutlist erzeugen getrennt speichern und beim nächsten Aufruf sowie nach einem Programmneustart wiederherstellen.
- [x] Besonders **Video vorbereiten und schneiden**: gewählte Breite/Höhe und Maximierung beibehalten, damit auch der Protokollbereich beim nächsten Schnitt wieder ausreichend Platz hat.
- [x] **Cutlist erzeugen**: vorhandene Größen-Datei weiterverwenden und Speicherung um Maximierung ergänzen.

Fenstergrößen am 11.10.2026 unter Build 11 umgesetzt, gebaut und geprüft: damals 767 CAN-Tests und echter WPF-Neustarttest, anschließend persönlich bestätigt. Details im [Prüfbericht](DIALOG-FENSTERGROESSEN-PRUEFBERICHT-20261011.md).

## Installer und portable Ausgabe – historischer Stand vom 11.10.2026

- [x] Frameworkabhängige Ausgabe mit separat installierter .NET 10 Desktop Runtime; geprüfter CAN-libmpv-0.41.0-Stack enthalten. FFmpeg/ffprobe und GPAC/MP4Box separat einrichten.
- [x] Build-12-RC3-Setup und Portable-ZIP mit optionalem otr-can 0.1.4, passenden Quellen, Lizenztexten und Prüfsummen gebaut und automatisch geprüft: **785 CAN-/40 Rust-Tests**.
- [x] Persönliche Überinstallation, Windows-11-VM-Installation, beide Schnittmotoren, Bild/Ton, Setup-Deinstallation und separater Portable-ZIP-Test bestätigt; [Prüfbericht](RELEASE-BUILD12-RC3-RESULT.md).
- [x] Werkzeug-/Quellzuordnung, SHA-256-Werte und Verfahren für erneuten Paketbau dokumentiert; [Paketbau](RELEASE-BUILD12-RC3-RESULT.md#reproduzierbarer-lokaler-paketbau).
- [x] Juli-libmpv-Kandidat abgelöst: der geprüfte September-Stack 0.41.0 mit vier DLLs, Quellen-/Relink-Paketen und Lizenzhinweisen wurde bereits mit RC2 veröffentlicht; [Veröffentlichungsnachweis](RELEASE-PUBLICATION-BUILD7-RC2.md). Keine Wiederbeschaffung des alten Juli-Archivs erforderlich.

Der KI-Absatz im Credits-Dialog wurde nach dieser Paketabnahme ergänzt. Der dafür neu erstellte **Build-13-RC3-Satz aus Commit c98041a** enthält zusammengehörige Quellen-/Binärpakete und ist automatisch geprüft: 785/785 Tests, 249 Portable-Dateien, entpackte WPF-/Credits-Komponenten und künstlicher Zwei-Tonspur-Schnitt. [Prüfbericht](RELEASE-BUILD13-RC3-RESULT.md). Persönliche Paketbestätigung für Build 13 noch offen.

## Historische TEST2-Prüfungen vom 20.09.2026

Die folgenden Punkte beschreiben ausschließlich die damaligen internen, selbstenthaltenen Testpakete. Ihr Paketkonzept mit gebündelter .NET-Laufzeit und Werkzeugen gilt nicht für die aktuelle frameworkabhängige Ausgabe.

- [x] Windows-Installer TEST2: CAN 0.2.0 Build 6, selbstenthaltene .NET-Laufzeit, libmpv sowie FFmpeg und ffprobe 8.1.2 enthalten.
- [x] GPAC 26.07: Originalinstaller separat eingebunden. Fehlende Installation wird nach ausdrücklicher Zustimmung durchgeführt; eine vorhandene Installation wird übersprungen. Beide Fälle auf VM 108 erfolgreich getestet.
- [x] Portable ZIP TEST2: CAN, selbstenthaltene .NET-Laufzeit und libmpv enthalten; FFmpeg und GPAC werden nicht mitgeliefert. Entpacken und Programmstart auf dem Entwicklungsrechner erfolgreich getestet.

### Technische Prüfung und Freigabe

- [x] Werkzeugerkennung: gebündelte FFmpeg-Pfade und separat installiertes GPAC werden automatisch gefunden; eigene Werkzeugpfade bleiben konfigurierbar.
- [x] Selbstenthaltene .NET-Laufzeit und libmpv sind in beiden Ausgaben enthalten.
- [x] Programmsymbol, deutscher Installationsassistent und Desktop-Verknüpfung umgesetzt und getestet.
- [x] Installer auf VM 108 getestet: Installation, Wiedergabe, Analyse, MP4Box-Schnitt und Deinstallation.
- [x] Beide GPAC-Szenarien getestet: Nachinstallation mit Zustimmung sowie Überspringen einer vorhandenen Installation.
- [x] Portable ZIP: Inhalt, Entpacken und Programmstart auf dem Entwicklungsrechner getestet.

Die damaligen offenen Aufgaben zu Quellen, Lizenzen und Paketbau wurden durch die oben verlinkten späteren Prüfungen und Veröffentlichungsnachweise abgelöst. Die damalige Forderung nach einem Portable-Test ohne vorhandene CAN-Konfiguration ist kein offener TEST2-Releaseblocker mehr; ein ausdrücklich neuer Benutzerprofiltest kann als zusätzliche Prüfung erfolgen. Aus der persönlichen ZIP-Abnahme wird kein gesonderter Nachweis eines frischen Profils abgeleitet.

Zusätzliche Werkzeug-Downloadlinks unter Hilfe sind für dieses Konzept nicht vorgesehen. Die Projektlinks in den Credits bleiben erhalten. Der Menüpunkt Update/GitHub öffnet derzeit nur die Projektseite; ein automatischer Updater ist damit nicht umgesetzt.

## Projektlizenz und Entstehung

- [x] Projektlizenz **GPL-3.0-or-later** gewählt und in [LICENSE](../LICENSE), README und Veröffentlichung aufgenommen. Die Bedingungen fremder Komponenten bleiben gesondert zugeordnet.
- [x] Lizenztexte und Komponentenhinweise beigelegt; [.NET-/NuGet-Bestandsaufnahme](DOTNET-LICENSING.md), [libmpv-Hinweise](libmpv/v0.41.0/THIRD-PARTY-NOTICES.md) und [Paketprüfbericht](RELEASE-BUILD12-RC3-RESULT.md) dokumentieren den jeweiligen Umfang.
- [x] KI-Hinweis in [Danksagung](DANKSAGUNG.md) vorhanden und im aktuellen Credits-Dialog ergänzt. In den unveränderten Build-12-Paketen fehlt der Dialogabsatz noch. Wortlaut nach Angabe des Projektverantwortlichen:

  „Cut Assistant Next entstand mit Unterstützung von ChatGPT/Codex unter Einsatz von GPT-5.6 Sol (Denkaufwand: hoch) und GPT-6 Astra (Denkaufwand: mittel). Die abschließende Entscheidung über Vorschläge, Änderungen und deren Übernahme lag stets beim Nutzer und Projektverantwortlichen Jörg.“

## Historischer nächster Schritt vom 27.10.2026

Am 27.10.2026 die CAN-Integration des Klebecenters auf Basis des persönlich bestätigten John-Wick-Referenzfalls beginnen. Vorhandene Dateien schützen, passende Tonspuren bewusst wählen und die fertige Bild-/Tonzeitachse prüfen. Separate neue Portable-/VM-/Deinstallationsprüfungen für den aktuellen Paketsatz bleiben offen. Veröffentlichung nur nach ausdrücklicher Freigabe.

## Historische weitere Planung vom 27.10.2026

- **Klebecenter (experimentell):** Teile auswählen, Tonspuren auswählen und zusammenfügen. Nächster Praxisfall am 27.10.2026: John Wick Kapitel 4, Teil 1 und Teil 2; siehe den Eintrag vom 26.10.2026 oben.
- Schnittbereiche beim Schneiden gemäß den Hinweisen von chrisdude feinabstimmen; konkrete Regeln vor der Umsetzung festlegen.
- Auswahl der Tonspur in CANs Player anbieten, wenn eine Aufnahme mehrere Tonspuren enthält; Sprachen und Kennzeichnungen verständlich anzeigen.

Stapelverarbeitung und Smart Rendering bleiben weitere spätere Wünsche ohne feste Versionszuordnung.

## Korrigierter Voraussetzungstext – Build 40

Hinweis nennt jetzt korrekt Motor 0.1.6; tatsächlicher Motor war auch in Build 39 bereits 0.1.6. Neue Pakete und Quellen geprüft; Klebecenter unverändert. Setup-Test auf dem Arbeits-PC vom Nutzer begonnen, Abschluss noch nicht bestätigt. Neue Build-40-/Portable-/VM-Abnahme offen.

## Freie Filmnamen und spätere Batchverwendung – 17.11.2026

- [x] Fertigen vorgeschlagenen Filmnamen in „Cutlist erzeugen“ frei editierbar machen, manuelle Eingaben schützen und Ausgabe-Dateinamen bei Motorwechsel erhalten. Technisch geprüft, persönliche Abnahme offen. [Bericht](EDITIERBARE-FILMNAMEN-BUILD61.md).
- [ ] Späteres Batchcenter: individueller editierbarer Titel je Auftrag; beim Einreihen Namen einfrieren. Eindeutige Batch-ID bis zur erfolgreichen Kontrolle und Freigabe automatisch außerhalb des Filmtitels ergänzen; danach nur kollisionssicher entfernen und intern erhalten. Ausschließlich Architekturvorgabe, hier keine Batchimplementierung.
