# CAN 2.0 – Build 77 – FFmpeg-Vergleich „Das Reich der Sonne“

Stand: 21.12.2026 · technischer Zusatznachweis; Build 77 unveröffentlicht.

## 1. Persönlich durchgeführter Praxislauf (Anwenderbericht)

- Bisher: FFmpeg und ffprobe Git-Build 12.10.2026, `615b07170e`.
- Neu: FFmpeg und ffprobe Git-Build 21.12.2026, `2d91dece3c`.
- Identische HD-Aufnahme mit 50 fps, 510.007 Frames, zwei Behaltebereichen
  (615,24 + 4.412,30 s und 5.259,38 + 4.002,74 s), AAC Deutsch Stereo
  48 kHz und fehlerhafte AC3 Deutsch 5.1 48 kHz.
- AC3-Fehler weiterhin erkannt; verbleibende AAC-Spur dekodierbar und über
  beide Behaltebereiche vollständig. Nach ausdrücklich bestätigter Abwahl
  gelingt der framegenaue Schnitt mit otr-can Light.
- Strenge Paket- und Zeitstempelprüfung der Arbeitskopie bestanden.
  Finaler Schnitt: 420.752 Videopakete und 394.454 byteidentische AAC-Pakete
  erfolgreich geprüft; Ausgabe technisch übernommen.
- Batch-Auftrag `cf71138e-a269-4e2d-af03-056f22b5d33e`, Ausgabe
  „Das Reich der Sonne test ffmpeg latest.mp4“. Protokollstatus:
  „Schnitt fertig – persönliche Prüfung ausstehend“. Keine automatische
  persönliche Freigabe und kein Nachweis einer vollständigen B4/B5/B6-Abnahme.

Die hier genannten Paketanzahlen des geschnittenen Films sind nicht die
Paketanzahlen der Arbeitskopie der gesamten Aufnahme.

## 2. Automatisierter lokaler Komponentenvergleich

Entwicklungsbasis: `d99e398f015589892edb64f1b5716c3a95fc9627`,
vor Beginn sauber, Branch `can/cluster-a-otr-can-light`. Die frühere
Ursachenanalyse bleibt unverändert im lokalen Nachweisordner
`artifacts/analysis-build77-reich-der-sonne-20261221`. Die drei betroffenen
Quellcode-Module waren dort bereits als identisch mit Cluster A
(`7e438d2d55c210cc2a8ed3ce3dbb9a61e64c4621`) und B3/B9
(`145f37ccb9092477b07a996c399232dee46c9e59`) nachgewiesen.

Beide lokal vorhandenen, zusammengehörigen Werkzeugpaare sind
`essentials_build-www.gyan.dev` (Versionsabfrage beider EXE-Dateien).
Nur temporäre, neue Arbeitskopien. Schnitt, Cutlist und Original werden
nicht geändert. Kein erneuter kompletter GUI-Schnitt durch den Agenten.
Für die Diagnose wurden die unveränderten Streamcopy-Parameter aus
`SelectedAudioSource` benutzt, ergänzt um `-nostdin` gegen Terminaleingaben:

```powershell
ffmpeg -nostdin -hide_banner -nostats -v warning -n -copyts -i ORIGINAL -map 0:0 -map 0:1 -c copy -map_metadata 0 -avoid_negative_ts disabled TEMP-KOPIE.mp4
ffprobe -v error -show_streams -show_data_hash sha256 -of json DATEI
ffprobe -v error -select_streams 1 -show_packets -show_data_hash sha256 -show_entries "packet=stream_index,pts,dts,duration,size,flags,data_hash:packet_side_data=side_data_type,skip_samples,discard_padding" -of "compact=p=0:nk=0" DATEI
```

Beide Remux-Aufrufe Exit 0, ohne Warnung; alte Kopie 2.457.358.371 Bytes,
neue 2.457.358.372 Bytes. Jeweils die vollständige AAC-Paketfolge von
478.086 Paketen (Original und Kopien) mit beiden ffprobe-Versionen
verglichen. Zusätzlich wurde der unveränderte
`FfprobeStreamCopyVerifier.VerifyAsync` aus der B4/B5/B6-Portable-DLL
mit der Zuordnung (0→0, 1→1) direkt aufgerufen; er umfasst auch die
510.007 Videopakete, Codec-/Decoderkonfiguration, Start und Spurlaufzeit.

### Kreuzvergleich

| FFmpeg-Muxer | ffprobe | AAC-Enddauer Original / Kopie (Ticks) | CAN-Verifier |
|---|---|---|---|
| 615b07170e | 615b07170e | 512 / 1024 | Sicher abgelehnt |
| 2d91dece3c | 615b07170e | 512 / 1024 | Sicher abgelehnt |
| 615b07170e | 2d91dece3c | 1024 / 1024 | Bestanden |
| 2d91dece3c | 2d91dece3c | 1024 / 1024 | Bestanden |

Die gekreuzten Werkzeugpaare sind ausschließlich diagnostische
Vergleichsmessungen, **keine Empfehlung, gemischte Builds zu konfigurieren**.
Beide Ablehnungen melden exakt „Paketdaten oder Zeitstempel von Spur 1
wurden verändert.“; mit neuer Probe null Feldabweichungen. Mit alter
Probe ist ausschließlich die Dauer des letzten Pakets unterschiedlich.

Erste und einzige Abweichung (Paket 478.086, 1-basiert): PTS/DTS
489558016, Größe 428 Bytes, Flags K__, discard_padding=512, Zeitbasis
1/48000; SHA-256 der Nutzdaten
`7ea22642da17d578311279e7e27bc3b940ee47d1a990bc79a759492d5186cd73`
überall gleich. Paketanzahl, Hash, PTS, DTS, Größe, Flags, Skip-Samples,
Discard-Padding und weitere geprüfte Side-Data sind in allen vier
Vergleichen identisch. Erstes Paket PTS/DTS −1024 und skip_samples=1024.

### Direkter MP4-Tabellenvergleich (ohne ffprobe)

| AAC-Medientabelle | Original | Alte Kopie | Neue Kopie |
|---|---:|---:|---:|
| stts | 478085 × 1024 + 1 × 512 | 478086 × 1024 | 478086 × 1024 |
| mdhd-Dauer (48 kHz) | 489559552 | 489560064 | 489560064 |
| elst Media time | 1024 | 1024 | 1024 |
| elst Segmentdauer (in Movie-Ticks) | 10199136 | 1958234112 | 1958234112 |
| Movie-Zeitbasis | 1/1000 | 1/192000 | 1/192000 |
| Effektive AAC-Wiedergabedauer (48-kHz-Ticks) | 489558528 | 489558528 | 489558528 |

Der nominale AAC-Endsample-Eintrag verlängert sich in **beiden** Kopien
um 512 Ticks (10,6667 ms). Die Edit-List erhält die effektive Dauer;
AAC-Priming und Endpadding sind sichtbar. Die ursprüngliche MP4-Tabellen-
abweichung wird durch den neuen FFmpeg-Muxer also nicht beseitigt.
Der neue ffprobe meldet das Original-Endpaket anders; die CAN-Prüfung
besteht deswegen für beide Kopien. Die neue Werkzeugkombination
funktioniert in diesem Fall nachweislich, doch eine konkrete ursächliche
FFmpeg-Quellcodeänderung oder ein allgemein korrigierter MP4-Muxer ist
damit nicht nachgewiesen.

Der frühere, unabhängige vollständige PCM-F32LE-Framehash-Vergleich
mit dem alten FFmpeg ergab identische dekodierte Daten einschließlich
Zeitinformationen (489558528 Stereo-Sampleframes). Die erneute vollständige
Dekodierung des Originals und der neuen Arbeitskopie mit `2d91dece3c`
bestätigt dies ebenfalls: Exit 0, keine Warnung, beide Framehash-Dateien
identisch (SHA-256 `F31CF94F52C1B13979E2F3F17A05B18B0A68BE6A503518EF2C656AAF81AE4F31`),
letzter dekodierter Frame bei PTS/DTS 489558016, Dauer 512, Größe
4096 Bytes. Der Hashvergleich gilt jeweils innerhalb desselben Decoder-Builds,
nicht als Vergleich der PCM-Dateien zwischen verschiedenen Decoder-Versionen.

```powershell
ffmpeg -nostdin -hide_banner -nostats -v warning -xerror -threads 1 -n -copyts -i DATEI -map 0:1 -vn -sn -dn -c:a pcm_f32le -f framehash -hash sha256 DIAGNOSE.framehash
```

„Bon Appetit“ hatte
im früheren Vergleich 351.511 identische AAC-Pakete, ein reguläres
Endpaket (1024 Ticks, discard_padding=0) und keine stts-Abweichung.
Der Verifier bestand dort bereits mit der alten Version.

## 3. Machbarkeit einer erweiterten Werkzeug-Funktionsprüfung

Der bestehende `FfmpegToolChecker` prüft Version/Pfade und passende
Buildidentitäten. `ToolFunctionChecks.CheckFfmpegAsync` ruft
`CheckStreamcopyAsync` auf: ein eingebettetes, SHA-256-gesichertes
`streamcopy-v1.mp4`, ein Seek-Streamcopy mit 200 H.264-Paketen,
Referenzhash für PTS/DTS/Flags/Nutzdaten. Es gibt keinen AAC-Endpakettest.
Ergebnisse werden anhand von Testrevision `can-61-v1` und SHA-256 beider
Werkzeug-EXE-Dateien gespeichert. Ein bekannter negativer allgemeiner
Selbsttest kann den Schnitt über `EnsureNoKnownFailureAsync` verhindern.

**Machbarkeitsnachweis (nur Diagnose, keine Integration):** Aus einem
1 s langen synthetischen Schwarzbild (128×72, 50 fps) und zwei
992-ms-Sinustönen (48 kHz) wurde eine kleine H.264/AAC/AAC-MP4 erzeugt.
Die zunächst erzeugte Datei hatte 48 × 1024 AAC-Ticks und bestand mit
beiden Werkzeugpaaren. Anschließend wurde ausschließlich in einer neuen
synthetischen Kopie die stts-Tabelle der ersten AAC-Spur auf
47 × 1024 + 1 × 512 umgestellt, die mdhd-Dauer entsprechend korrigiert;
die Edit-List (media_time 1024, 992 ms) blieb erhalten. Die Größen der
umschließenden MP4-Boxen wurden angepasst; moov liegt hinter mdat, keine
Paketdaten oder Chunkoffsets wurden geändert. Bei Abwahl der zweiten
Tonspur wurde mit genau dem vorhandenen CAN-Verifier reproduziert:
altes Werkzeugpaar sicher abgelehnt, neues Werkzeugpaar bestanden.
Die kleine synthetische Referenzdatei ist im lokalen Diagnose-Nachweis
gesichert, nicht in den produktiven Ressourcen und nicht als reale
Aufnahme in Git.

Vorschlag für eine gesondert freizugebende spätere Erweiterung:

1. Kurzen, synthetischen und fest per SHA-256 identifizierten AAC-
   Grenzfall als zusätzliche Referenz zu den vorhandenen Fixtures
   aufnehmen. Reproduzierbaren Erstellungsnachweis und Formatbeschreibung
   beilegen. Keine echte OTR-Aufnahme verwenden.
2. Dekodierung, exakten Remux mit der ausgewählten Spur und unveränderten
   `FfprobeStreamCopyVerifier` auf Bild und gewählte AAC-Spur anwenden.
   Positive und negative Referenzen für Paketverlust, geänderte Nutzdaten,
   PTS/DTS, Padding und echte Wiedergabedauer vorsehen; auch unabhängige
   Roh-MP4-Tabellen- bzw. PCM-Prüfung zur Referenzvalidierung einsetzen.
3. Die Fähigkeit, diesen speziellen Spur-Abwahlfall zu verarbeiten,
   getrennt vom allgemeinen H.264-Streamcopy-Ergebnis ausweisen.
   Ohne abgestimmtes Konzept keine globale Sperre funktionsfähiger
   Schnittwege und keine automatische Umgehung oder Lockerung der
   bestehenden auftragsbezogenen Prüfungen.
4. Bei einer späteren Implementierung Cache-Revision bzw. separate
   Capability-Kennung anpassen; alte Cache-Ergebnisse dürfen nicht
   als Nachweis des neuen AAC-Tests gelten. Versions-/Pfadabgleich,
   Abbruch, Timeout, Temp-Bereinigung und Werkzeugtausch testen.
5. Keine allgemeine Mindestversion aus den zwei Builds ableiten. Kein
   Schnittmotorwechsel, keine automatische Tonspurabwahl.

## 4. Sicherung und Veröffentlichung

Detailmessungen (4 Paketvergleiche, 6 Stream-Metadatensätze, 3 direkte
MP4-Tabellenauszüge, Vergleich des unveränderten CAN-Verifiers,
synthetischer Nachweis und SHA-256-Integrität) ausschließlich im lokalen,
Git-ignorierten Verzeichnis
`artifacts/analysis-build77-ffmpeg-vergleich-20261221`. Keine
Originalvideos in Git. Die vorherige Ursachenanalyse und die gesicherten
Prüfstände bleiben unangetastet.

Der Anwenderhinweis ist für README, [CHANGELOG](../CHANGELOG.md),
[Release-Notes-Entwurf](RELEASE-NOTES-BUILD77-ENTWURF.md) und
[Werkzeugkonfiguration](BUILD63-WERKZEUGE.md) aufgenommen. Der
offene AAC-Funktionstest ist in der Entwicklungsmerkliste notiert.
Keine Veröffentlichung, kein neuer Checkout, keine Änderung an
Build 76, main, den ausführbaren CAN-Dateien oder der Schnittlogik.
Die vollständige persönliche B4/B5/B6-Abnahme und ein vollständig grüner
Regressionstest bleiben offen.
