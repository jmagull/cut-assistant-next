# CAN 2.0 · Build 77 · Bildzeitfehler „Gletschergrab“

**22.12.2026 · Technische Analyse und Regressionstests; kein produktiver Fallback implementiert.**

## Ausgangsstand und Eingabeschutz

- Einziger Arbeitsordner: `artifacts/development/can-build77-cluster-a` im lokalen CAN-Repository. HEAD `6ca26f8409ef79bb11c812cdb6eb7352a2450707`.
- Zu Beginn waren die drei Dokumentationsänderungen zur technisch akzeptierten Prüfung B4/B5/B6 Nr. 10 vorhanden (Merkliste, Konzept Cluster B und Prüfhinweise). Sie wurden erhalten; die persönliche Abnahme bleibt unabhängig.
- Original `Gletschergrab_24.12.16_22-20_zdf_110_TVOON_DE.mpg.HD.avi`, 2.153.584.094 Byte, H.264 1280 × 720, nominal 50 fps, MP3 Stereo 48 kHz. Die AVI-Containerangabe lautet 377.447 Bilder; Paket- und FFMS2-Zählung ergeben tatsächlich 377.445.
- Lokale Cutlist, 877 Byte: exakte Aufnahmezuordnung (Name, Größe); ein Behaltebereich `StartFrame=21188`, `DurationFrames=323764`, 423,76–6899,04 s, geplante Dauer 6475,28 s; 50 fps. Die erste Auffälligkeit bei 5,18 s liegt außerhalb des Behaltebereichs. Die Bildzeitprüfung muss dennoch den gesamten Index prüfen; der Fehler wiederholt sich auch innerhalb des Behaltebereichs.
- Vor und nach der Untersuchung wurden Original, Cutlist und vorhandene Ausgabe `Gletschergrab.mp4` sowie die Vergleichsaufnahmen per SHA-256 verglichen. Alle sind unverändert. Kein Schreibzugriff auf Eingaben, keine Neukodierung, kein Schnittauftrag gestartet.

| Datei | SHA-256 (vor und nach identisch) |
| --- | --- |
| Original-AVI | `5AA213265B86A31B0F69241BD2999BDD198523EED7F988EBDB33CD2A8495996F` |
| Cutlist | `EA468237EA6DA671F25008B309B1B09B91F981C002686083B0E3F352EC769F24` |
| Vorhandene MP4Box-Ausgabe | `7BE1E7A10FFC2F3B5540B9383D0244FA8BAB3C0C346772D8E6CB933A052963EC` |

## Reproduktion mit den konfigurierten Werkzeugen

FFmpeg und ffprobe: Git-Build `2d91dece3c`, 21.12.2026, aus demselben Verzeichnis. FFMS2: `C:\tools\ffms2\x64\ffmsindex.exe`, SHA-256 `5B016D5603B957F379167155B900B4EE04B488202C47E4161D0009C26E00EC0D` (EXE enthält keine FileVersion/ProductVersion). MP4Box konfiguriert als GPAC 26.07; Versionsausgabe `26.07-rev0-ga07cbfff-master`, Zugriff auf GPAC-Konfigurations-Testdatei im Benutzerprofil in dieser Umgebung verweigert; kein erneuter funktionaler MP4Box-Schnitt ausgeführt.

Exakt aus `FfmpegRemuxRunner.BuildArguments` und `OtrCanCutService`:

```text
ffmpeg -hide_banner -nostdin -n -i ORIGINAL.avi -map 0 -c copy -f mp4 prepared.mp4
ffmsindex -c -k ORIGINAL.avi original.ffindex
ffmsindex -c -k prepared.mp4 prepared.ffindex
ffprobe -v error -select_streams v:0 -show_packets -show_entries packet=pts,pts_time,dts,dts_time,duration,duration_time,size,flags,pos -of compact=p=0:nk=0 INPUT
ffprobe -v error -select_streams v:0 -read_intervals %+15 -show_frames -show_entries frame=pts,pts_time,pkt_dts,pkt_dts_time,best_effort_timestamp,best_effort_timestamp_time,duration,duration_time,pkt_pos,key_frame,pict_type -of compact=p=0:nk=0 INPUT
```

Alle sechs FFMS2-Indexierungen sowie das verlustfreie Umpacken und die ffprobe-Datenausgaben für Original/Arbeitskopie wurden erfolgreich ausgeführt (Exit 0). Ein vollständiger Paketvergleich und ein unabhängiger ffprobe-Bildvergleich der ersten 15 Sekunden ergänzen die vollständigen FFMS2-Bildzeitlisten. Die einzelnen Befehle, stdout, stderr, Werkzeughashes und JSON-Zusammenfassungen liegen lokal im separaten, von Git ausgeschlossenen Ordner `artifacts/analysis-build77-gletschergrab-20261222/`.

## Ergebnis 1: Der Fehler liegt bereits beim Lesen der AVI vor

Die beiden vollständigen FFMS2-Bildzeitdateien sind **byteidentisch**, SHA-256 `433D4EA49B186F73CFEA8CCBA9CA6E4ED3746794EE23ABC5E75C65F70A293EA1`, jeweils 377.445 Zeiten. Auch die Keyframe-Dateien sind byteidentisch, SHA-256 `C4C980B07CE08105A64C8F9F9485DE9A6C35C3BD487FCCC1420E720C7A8AFFB3`.

| Bild (1-basiert) | Zeile (inkl. Kopf) | AVI (ms) | MP4 (ms) | Abstand zum Vorgänger |
| ---: | ---: | ---: | ---: | ---: |
| 1 | 2 | 20 | 20 | — |
| 2 | 3 | 80 | 80 | 60 ms |
| 250 | 251 | 5040 | 5040 | 20 ms |
| 251 | 252 | 5080 | 5080 | 40 ms |
| 252 | 253 | 5100 | 5100 | 20 ms |
| 253 | 254 | 5120 | 5120 | 20 ms |
| 254 | 255 | 5140 | 5140 | 20 ms |
| 255 | 256 | 5160 | 5160 | 20 ms |
| 256 | 257 | 5180 | 5180 | 20 ms |
| **257** | **258** | **5180** | **5180** | **0 ms** |
| 258 | 259 | 5200 | 5200 | 20 ms |

- 1.509 doppelte, keine rückwärts laufenden Bildzeiten in beiden Dateien. Erste Doppelzeit bei Bild 257, danach exakt alle 250 Bilder (1.508 Abstände zu je 250). Keyframe-Liste (0-basiert): 0, 255, 505, 755, …; damit liegt die erste Doppelzeit unmittelbar am Keyframe 255/folgenden Bild. Diese Periodizität und der Startoffset deuten auf die zeitliche Zuordnung im ursprünglichen H.264-/AVI-Demux-/Indexpfad hin, beweisen aber weder einen beschädigten H.264-Bitstream noch die konkret verantwortliche Encoder-/Demuxeränderung. AVI-PTS können durch den Demuxer/Parser abgeleitet sein; nicht behaupten, dass alle PTS als solche physisch im AVI gespeichert waren.
- Der **unveränderte Produktionsvalidator** `FfmsTimecodeValidator.ValidateOtrCanGridAsync` wurde auf beide realen Zeitlisten angewendet: jeweils dieselbe `InvalidDataException` mit „Doppelte oder rückwärts laufende FFMS2-Bildzeit bei Bild 257 (Zeile 258).“ (`production-validator.json`). Startoffset und Zeitrasterabweichungen sind zusätzliche Auffälligkeiten; die exakte Doppelzeit erhält absichtlich Priorität. Das Umpacken erzeugt diese Doppelzeiten nicht.

## Ergebnis 2: Paket- und Bildzeitvergleich

Exakter Vergleich der integer PTS/DTS/Dauern mittels rationaler Zeitbasis (kein Rundungsvergleich von angezeigten Sekunden). AVI 1/50 s, MP4 1/12.800 s, Verhältnis 256.

| Eigenschaft der Videopakete | Ergebnis (Original / MP4) |
| --- | --- |
| Paketanzahl | 377.445 / 377.445 |
| PTS | alle 377.445 zeitlich exakt gleich; 1.509 ab dem zweiten Vorkommen wiederholte PTS in beiden |
| DTS | alle 377.445 zeitlich exakt gleich, streng aufsteigend |
| Paketdauer | 1.510 Abweichungen: erstes Paket 20 → 60 ms, weitere 1.509 Pakete 20 → 40 ms (alle anderen 20 ms) |
| Paketgröße/Flags | alle gleich; Containerpositionen ändern sich naturgemäß. Kein Nutzdaten-Hashvergleich durchgeführt. |
| Containerlaufzeit | 7548,940 / 7548,960 s; Video-Streamdauer 7548,940 s in beiden; MP3-Streamdauer 7548,216 s in beiden |

Erste konkrete Paketabweichung: Paket 1, AVI PTS 1, DTS 0, Dauer 1 Tick (20 ms); MP4 PTS 256, DTS 0, Dauer 768 Ticks (60 ms). Der DTS-Sprung von 0 auf 60 ms ist schon in der AVI vorhanden; MP4 bildet ihn in der Paketdauer ab. Die PTS-Doppelzeit ist unabhängig davon nachweisbar: Paket 251 (Keyframe, DTS 5,040 s) und Paket 257 (P-Bild, DTS 5,160 s) tragen jeweils PTS 5,180 s, bei beiden Containern (AVI 259, MP4 66.304 Ticks). Nicht-monotone PTS in Dekodierreihenfolge allein wären wegen Bildreihenfolge kein hinreichender Fehler; hier besteht tatsächlich eine wiederholte PTS in der vollständigen Präsentationsliste.

Unabhängige ffprobe-Bildanalyse (erste 15 s, jeweils 748 dekodierte Bilddatensätze): alle Bild-PTS, Keyframe-Kennzeichen und Bildtypen stimmen überein; 748 `pkt_dts`, 497 `best_effort_timestamp` und drei Bilddauern unterscheiden sich nach Umrechnung. Beispiel Bilddatensatz 252: best-effort AVI 5,060 s, MP4 5,080 s. Dies sind decoder-/demuxerabhängige Zusatzwerte, keine sichere neue Zuordnung der Bilder. Gerade deshalb darf CAN nicht ersatzweise aus best-effort-Zeiten eine vermeintliche framegenaue Zeitachse konstruieren. Volle unabhängige ffprobe-Frameanalyse über die gesamte Filmlänge wurde nicht ausgeführt; die vollständigen FFMS2-Zeitlisten und Paketdaten sind vorhanden.

## Ergebnis 3: Vergleich mit anderen Quellen und vorhandener Ausgabe

| FFMS2-Zeitliste | Bilder | Doppelte Zeiten | Erste Doppelzeit | Produktionsvalidator |
| --- | ---: | ---: | --- | --- |
| Gletschergrab AVI | 377.445 | 1.509 | Bild 257, 5180 ms | Abgelehnt |
| Gletschergrab remux MP4 | 377.445 | 1.509 | Bild 257, 5180 ms | Abgelehnt |
| Star Wars – Die letzten Jedi, andere 50-fps-AVI | 482.403 | 1.929 | Bild 257, 5180 ms | Abgelehnt |
| Ein Kronprinz zu Weihnachten, 25-fps-AVI | 181.161 | 0 | – | 40-ms-Raster akzeptiert |
| Bon Appetit, 50-fps-MP4 | 374.995 | 0 | – | 20-ms-Raster akzeptiert |
| Gletschergrab, bereits vorhandene MP4Box-Schnittausgabe | 323.698 | 1.295 | Bild 7, 100 ms | Abgelehnt |

Auch Star Wars zeigt dieselbe exakte Wiederholung alle 250 Bilder. Kein Einzelfall und keine pauschale AVI-/50-fps-Sperre: die tatsächliche Zeitstruktur ist entscheidend. Es ist auch als MP4 vorhanden, wie die Arbeitskopie und der bestehende MP4Box-Schnitt zeigen. Die vorhandene Ausgabe hat eine Videodauer 6473,940 s und Containerdauer 6473,980 s, gegenüber 6475,280 s geplant; das ist mit abweichenden Keyframe-Schnittgrenzen vereinbar, aber kein Nachweis der genauen Schnittpositionen oder persönlichen Bild-/Tonqualität. FFMS2 meldet 323.698 Bilder (MP4-Containerangabe 323.699). 1.295 Doppler im fertigen Film beweisen ausdrücklich: **MP4Box repariert diese Zeitstempelfehler nicht.** Der vorhandene Film wird weder geändert noch freigegeben. Keine weitere native MP4-Aufnahme mit unabhängiger Herkunft und demselben Fehler nachgewiesen; keine allgemeine Häufigkeits-/Versionsaussage.

## P1 – allgemeiner Lösungsvorschlag (keine Umsetzung)

### Quellcodebestand und eingrenzbare Fehlerklasse

`VideoPreparation` prüft Streamstruktur, Videopaketanzahl, Bildrate, Laufzeit und zeitliche Zuordnung. `OtrCanCutService` indexiert mit FFMS2, validiert die vollständige Zeitachse und wirft derzeit eine allgemeine `InvalidOperationException` mit `InvalidDataException` bzw. `NotSupportedException` als Ursache; der native Motor wurde dann noch nicht gestartet. Beide Arbeitsbereiche werden im normalen Fehlerpfad bereinigt. Der bestehende `OtrCanMp4BoxFallbackCutService` behandelt ausschließlich `OtrCanAudioFailureException`; `BatchCutDecision.FromAudioOffer` und `IsAudioDecision` sind tonbezogen, nicht für Bildzeitfehler umzudeuten. Der bestehende allgemeine Fehlerhinweis empfiehlt bereits ggf. MP4Box, bietet aber noch keine hierfür geeignete Auswahl.

Vorgeschlagen ist eine eng abgegrenzte typisierte Bildzeit-Fehlerdiagnose mit konkreter Position/Zeile aus dem Validator (kein Abgleich deutscher Meldungstexte). Die bestehende Prüflogik und Ablehnung bleiben inhaltlich unverändert. Zunächst nur die nach sauberer Vorbereitung und vollständigem, lesbarem Index explizit erkannte nicht eindeutige Bildzeit als Kandidat behandeln. Monotone, aber nicht unterstützte CFR-/Startzeitstruktur gesondert beurteilen und nicht pauschal als gleichwertig freigeben. Fehlender/unvollständiger Index, ungültige Zahlen/Kopf, fehlende oder beschädigte Quelle, fehlgeschlagene Stream-/Laufzeitprüfung, I/O-/Speicher-/Programmierfehler und Abbruch bleiben reguläre Fehler ohne automatisches Alternativangebot.

### Wann darf MP4Box angeboten werden?

1. Konkrete Originalaufnahme, unveränderte Behaltebereiche und nachvollziehbare Zeit-/Aufnahmezuordnung liegen vor. Auch bei Doppelzeiten muss ein zeitbasierter, nicht framegenau garantierter Keyframe-Schnitt der Behaltebereiche sinnvoll möglich sein. Ist die Zuordnung unklar (starke Sprünge, fehlende/inkonsistente Zeitachse bzw. ungeeignete Schnittgrenzen), kein Angebot. Das Auftreten der Doppelzeit außerhalb eines Behaltebereichs rechtfertigt keine Ausnahme von der vollständigen Prüfung.
2. MP4Box verfügbar, Version/ausführbarer Pfad und vorhandene Funktionsprüfung erfolgreich bzw. kein bekannter Fehler; für AVI sind FFmpeg/ffprobe und sichere MP4-Vorbereitung zwingend. Streamstruktur, Paketanzahl, Laufzeit, Quellidentität, Speicherbedarf, Keyframe-/Bereichsprüfung und Original-/Zielschutz erneut prüfen. Veraltete temporäre Pfade nicht weiterverwenden; mit Originalaufnahme und unverändertem Schnittplan nach abgeschlossener Bereinigung regulär neu starten.
3. Explizite Wahl des Anwenders, kein Default-Enter, keine automatische Wiederholung des fehlgeschlagenen Motors. Bestehende Namens-/Überschreibschutzentscheidung und Auftragsidentität erhalten; bei Verlust der Voraussetzungen nicht starten.
4. Regulären `Mp4BoxFallbackPreparation`/`ConfiguredMp4BoxCutServiceFactory`-Pfad nutzen, soweit dessen Schutz-/Lebenszyklussemantik passt. Keine neuen FFmpeg-Zeitstempel-Korrekturoptionen, keine Neukodierung, kein Umgehen des FFMS2-Vertrags im otr-can-Pfad; keine unverifizierte Veröffentlichung. Bestehende Ausgabeverifikation, Prüfstellenzuordnung, persönliche Kontrolle und ausdrücklich separate Freigabe bleiben. Technischer Abschluss ist keine persönliche Freigabe, kein Upload, keine Bewertung.

### Einheitsdialog (Ablauf, keine Implementierung)

Fenstertitel: **otr-can Light – Bildzeitfehler** (bei regulärem otr-can entsprechend der tatsächlichen Motorwahl).

„Die Bildzeiten dieser Aufnahme sind nicht eindeutig. Ein framegenauer Schnitt mit otr-can Light ist deshalb nicht möglich. Der Schnitt wurde sicher abgebrochen.“

**Wie möchtest Du den Film schneiden?**

**Mit MP4Box schneiden** — keyframebasierter Schnitt.

„MP4Box repariert vorhandene Bildzeitfehler nicht. Schnittgrenzen können abweichen. Bitte Bild, Ton und alle Schnittübergänge persönlich prüfen.“

Unterhalb: **Technische Details** links, **Abbrechen** rechts; gemeinsamer Aufbau mit Cluster A, Warnung möglichst ohne Scrollen. Kein Angebot der Schnittalternative, falls nicht verfügbar; verständlicher Grund in den Details. Einzelschnitt startet erst auf ausdrückliche Wahl. Batch-CAN wechselt für den konkreten betroffenen Auftrag zu `DecisionRequired`; die Wahl reiht ausschließlich diesen Auftrag mit unveränderten Behaltebereichen und einem Nachweis des bestätigten MP4Box-Wechsels neu ein. Zusatztext: „Der Auftrag wird beim nächsten Batch-Start mit MP4Box geschnitten.“ Abbrechen/Schließen lässt keinen neuen Auftrag entstehen. Keine Tonspur-Abwahl, keine Audioreparatur als Lösung für Bildzeitfehler anbieten. Nicht den tonbezogenen `Notice` unverändert für einen Bildzeitfehler übernehmen.

### Regression für die spätere Implementierung

Bereits vorbereitete, reproduzierbare xUnit-Tests (keine Videodatei in Git): synthetische Rekonstruktion des gemessenen Präfixes mit Start 20 ms, 60-/40-ms-Lücken und Doppelzeit 5180 ms an Bild 257, beide Validator-Modi weisen exakt die Diagnose nach. Vier Diensttestvarianten (AVI/MP4 × Light/voll) weisen an der identischen Doppelzeit nach, dass kein Motor, keine Audioentscheidung und kein automatischer MP4Box-Fallback starten, auch wenn der erste Fehler vor dem Behaltebereich liegt; vorhandenes Original, Arbeitsquelle und Ziel bleiben erhalten; Motorarbeitsbereich wird bereinigt. Bestehende Tests prüfen auch andere fehlerhafte Zeitstrukturen, gültige 25-/50-fps-Fälle und Originalschutz.

Bei einer späteren Freigabe der Implementierung zusätzlich testen: eindeutige Typisierung/Fehlerklassifikation ohne Textmatching, fehlender Index/ungültige Werte/Abbruch ohne Angebot; verfügbare/nicht verfügbare Alternative, unveränderte Behaltebereiche, Abbrechen/Escape/X ohne Wechsel, explizite Zustimmung genau einmal, Tool-/Quell-/Zieländerung zwischen Entscheidung und Start, keine automatische Neuaufnahme oder Verwechslung anderer Batch-Aufträge, kein Überschreiben ohne Zustimmung, Bereinigung beider Arbeitsbereiche, erfolgreiche/fehlerhafte MP4Box-Ausgabe ohne automatische persönliche Freigabe; korrekter Motorname/identische Dialoggestaltung, Warnung/Details sowie vollständige Regression Cluster A und B. Reale Stichprobe für die persönliche Abnahme: Gletschergrab und Star Wars; Bon Appetit und eine gültige AVI als Positivkontrollen. Keine Sonderbehandlung für Dateinamen oder 250er-Perioden.

## Reproduzierbarkeit und Prüfnachweise

Die lokalen Skripte `tools/Analyze-Build77-FrameTimes.ps1` und `tools/Compare-Build77-FrameTimes.ps1` erlauben den Gegenlauf (PowerShell 7, neuer Analyseordner, Werkzeugpfade aus der Konfiguration, Quell-/Cutlist-/Ausgabepfade explizit angeben). Beispiel aus dem Entwicklungsordner, mit den hier vorhandenen Dateien:

```powershell
$base = 'C:\Users\joerg\Desktop\down'
$source = Join-Path $base 'Gletschergrab_24.12.16_22-20_zdf_110_TVOON_DE.mpg.HD.avi'
$ff = 'C:\tools\ffmpeg-latest git master branch build_version 2026-12-21-git-2d91dece3c\bin'
.\tools\Analyze-Build77-FrameTimes.ps1 -Source $source -Cutlist ($source + '.cutlist') `
  -ExistingOutput (Join-Path $base 'Gletschergrab.mp4') `
  -Ffmpeg (Join-Path $ff 'ffmpeg.exe') -Ffprobe (Join-Path $ff 'ffprobe.exe') `
  -FfmsIndex 'C:\tools\ffms2\x64\ffmsindex.exe' -AnalysisName analysis-build77-gletschergrab-gegenlauf `
  -Controls @((Join-Path $base 'Ein_Kronprinz_zu_Weihnachten_24.11.08_20-15_swiss1_105_TVOON_DE.mpg.HD.avi'), `
    (Join-Path $base 'Bon_Appetit_26.12.16_20-10_sf2_100_TVOON_DE.HD.mp4'), `
    (Join-Path $base 'Star_Wars__Die_letzten_Jedi_23.01.22_22-00_sf2_145_TVOON_DE.mpg.HD.avi'), `
    (Join-Path $base 'Gletschergrab.mp4'))
.\tools\Compare-Build77-FrameTimes.ps1 -AnalysisName analysis-build77-gletschergrab-gegenlauf `
  -ValidatorAssembly '.\src\CutAssistantNext.Media\bin\Release\net10.0\CutAssistantNext.Media.dll'
```

Der ursprüngliche Lauf enthielt zwei Kontrollen; die dritte und die vorhandene Ausgabe wurden anschließend mit identischen Indexargumenten read-only ergänzt. `comparison.json`, `production-validator.json`, `input-before.json`, `input-after.json` und die zusätzlichen Identitätsnachweise enthalten die Messdaten. Die Analyse-MP4 (2.142.309.563 Byte) bleibt ausschließlich lokal als reproduzierbare Zwischenablage erhalten; keine Aufnahme oder Paketdaten in Git übernehmen.

Gezielte Release-Testläufe (`-p:CanBuildNumber=77 --no-restore`, Telemetrie lokal deaktiviert): Media-Zeitvalidator **42/42**, App-Schnittdienst **40/40**, insgesamt **82/82**, keine fehlgeschlagenen/übersprungenen Tests. TRX und Logs unter `tests-offline/` im Analyseordner. Der erste Lauf wurde durch die Umgebungsprüfung wegen einer möglichen Telemetrieverbindung unterbrochen; der lokale Gegenlauf ist maßgeblich. Bekannte NU1900-Warnungen der nicht erreichbaren NuGet-Sicherheitsdatenbank bleiben transparent dokumentiert. Kein vollständiger Regressionstest oder neuer Portable-/Release-Paketsatz für diese reine Analyse; die bisherigen Abnahmen und bekannten Regressionsergebnisse bleiben unverändert. Keine Änderung unter `src/`, keine Änderung an Build 76 oder main, kein weiterer Checkout, keine Veröffentlichung. P1-Umsetzung bleibt offen bis zur gesonderten Freigabe.
