# Cut Assistant Next 1.0.3 Build 64 – E-AC-3-Entwicklungsprüfung

**Stand 21.11.2026.** Lokale Windows-11-x64-Prüffassung auf `codex/build64-next`, ausgehend vom eingefrorenen Build-63-Commit `4d5d774e468c14dc7e25ebc3f176ad9e9753232e`. Motor **otr-can 0.1.7**, Quellcommit `ffdddc4198d1660521ec5b0f5da3ef745657666e`. CAN 2.0 bleibt das spätere Versionsziel.

## Untersuchung der Swiss1-HD-Aufnahmen

| Merkmal | Geister der Weihnacht – Königin des Winters | Wetterfee sucht Weihnachtswunder |
| --- | --- | --- |
| MP4, Stream 0 | H.264 High, 25 fps, 1/12800, Start 0 s | H.264 High, 25 fps, 1/12800, Start 0 s |
| Videodauer | 7.798,200 s | 7.798,440 s |
| Stream 1 | AAC-LC, `mp4a`, Deutsch, Stereo, 48 kHz, 163.133 bit/s | AAC-LC, `mp4a`, Deutsch, Stereo, 48 kHz, 163.077 bit/s |
| Stream 2 | E-AC-3, `ec-3`, Deutsch, Stereo, 48 kHz, 144.000 bit/s | E-AC-3, `ec-3`, Deutsch, Stereo, 48 kHz, 144.000 bit/s |
| Audio-Präsentationsdauer je Spur | 7.797,664 s | 7.797,696 s |
| E-AC-3-Pakete | 243.677 | 243.678 |

ffprobe meldete für beide Audiospuren die Zeitbasis 1/48000 und Präsentationsstart null. Der rohe AAC-PTS/DTS beginnt mit −1.024 Samples Vorlauf. Bei beiden E-AC-3-Spuren beginnt PTS/DTS bei null und jedes Paket umfasst 1.536 Samples oder 32 ms. Der vollständige Audiopaketlauf fand auf allen vier Spuren keine Zeitlücke oder Überlappung zwischen Paketend- und Folgezeitstempel. Ein AAC-Paket von *Geister der Weihnacht* ist im Container mit 512 statt 1.024 Samples Dauer ausgewiesen. Die Audio-Präsentation endet 536 beziehungsweise 744 ms vor dem Video. Schnittbereiche in diesem überstehenden Videoende können die strenge Audioabdeckung verletzen. Der erste Videopaket-PTS liegt bei 0 ms und der DTS bei −80 ms. Der AAC-LC-Profilname wurde ausgegeben. Für E-AC-3 waren Codec, MP4-Kennung, Layout, Rate und Paketstruktur nachweisbar.

Die unveränderte Build-63-EXE `0.1.6-audio-diag.1` wurde mit beiden Dateien ausgeführt. Nach der Videoverarbeitung meldete die Audio-Zulassungsprüfung in beiden Fällen `Unsupported audio codec eac3`. Das ist die frühere Codec-Sperre in `audio.rs`. Sie greift vor der PCM-Dekodierung und vor dem MP4-Mux. Der Versuch erzeugte jeweils keine Ausgabedatei.

## Implementierung und Grenzen

Der Motor meldet `eac3-packet-copy-v1`. Er akzeptiert MP4-E-AC-3 mit durchgehender Zeitbasis in Audiosamples und vollständigen 1.536-Sample-Paketen in jedem Behaltebereich. PTS und DTS müssen die angeforderten Samples exakt abdecken. FFmpeg übernimmt die geprüften komprimierten Pakete und setzt ihre Zeitstempel für die zusammenhängende Ausgabe neu. Jede E-AC-3-Spur wird separat verarbeitet, ihre Reihenfolge bleibt erhalten. Der Motor vergleicht Paket-SHA-256, PTS/DTS, Dauer, Codec, Kanallayout und Zahl dekodierter Samples. Die Schlussprüfung des MP4-Muxes prüft wie bisher die Pakete aller Spuren und ihre Decoder-Konfiguration.

Bei fehlender Abdeckung, Teilpaketen, ungeprüfter Paketstruktur oder Abweichungen bricht der Motor ab. Der neue Fehlercode `eac3-packet-copy-rejected-v1` führt in Batch-CAN zu **Entscheidung erforderlich**. Dort kann der Anwender den Auftrag mit paketgenauen Grenzen neu vorbereiten oder, sofern verfügbar, im Einzelschnitt ausdrücklich MP4Box wählen. CAN ändert die Schnittmarken dabei nicht automatisch. Bei der hier beobachteten Phase von null passen E-AC-3-Paketgrenzen und 25-fps-Bildgrenzen alle 160 ms zusammen. Bei anderen Quellen zählt die tatsächliche Paketstruktur.

AAC, AC-3 und MP3 verwenden weiterhin den bestehenden PCM-Pfad. Die AAC-Lückenreparatur bleibt eine eigenständige, bestätigungspflichtige Funktion. Ein separater FFmpeg-Versuch mit künstlicher Stereoquelle und einer nicht paketgenauen Grenze ergab nach Kodierung als AAC und erneut als E-AC-3 jeweils 151.680 ausgerichtete dekodierte Samples bei 48 kHz. Eine solche Neukodierung wäre verlustbehaftet und würde eine eigene bestätigte Option mit weiterer Qualitäts- und Synchronitätsprüfung benötigen. Die vorliegende Prüffassung übernimmt E-AC-3 komprimiert oder legt die Entscheidung vor.

## Technische Prüfungen

| Prüfung | Ergebnis |
| --- | --- |
| Beide Realfilme, Behaltebereiche 00:00:00.960–00:00:02.560 und 00:01:00.800–00:01:02.400 | Je 80 dekodierte Videoframes, 3,200 s, AAC und E-AC-3 in Quellreihenfolge. Je Spur 153.600 dekodierte Samples mit durchgehendem PTS. Je 100 bytegleiche E-AC-3-Pakete. |
| Wetterfee mit erstem Ende bei 00:00:02.520 | Kontrollierter Abbruch innerhalb eines E-AC-3-Pakets. Keine Ausgabedatei. |
| Nativer CAN-Batch mit beiden Realfilmen | **Fertig → Entscheidung erforderlich → Fertig**. Die bestätigungspflichtige Alternative wurde nicht gestartet. Zwei Ausgaben, keine Ausgabe für den abgelehnten Auftrag. Originale per SHA-256 geprüft, TEMP bereinigt. |
| Neun synthetische Motorfälle | Einzel-E-AC-3, AAC/E-AC-3, E-AC-3/AC-3, zwei E-AC-3-Spuren mit 5.1 und Stereo, AAC, zwei AAC, AC-3, Ablehnung eines Teilpakets und fehlender Abdeckung. Die Prüfung schützt vorhandene Zielausgaben. |
| AAC-/AC-3-Binärvergleich | AAC, zwei AAC und AC-3 ergaben bei denselben erzeugten Quellen bytegleiche MP4-Ausgaben gegenüber Motor 0.1.6-audio-diag.1. |
| Rust | **80/80** Unit- und CLI-Tests, einschließlich der bestehenden AAC-Lücken- und Überlappungsfälle. |
| CAN | Release-Build mit **0 Fehlern und 0 Warnungen**. **2.306/2.310** Tests bestanden. Vier bekannte ACL-Sandbox-Fehlschläge aus der Build-62-Referenz, keine übersprungen. Ein erneuter externer ACL-Lauf steht aus. |
| Spotlight | **78/78** Tests bestanden. |

Der native Batch-Reproduzierer steht unter `tools/prototypes/Eac3Batch`. Die synthetische Medienmatrix steht im Motorquellarchiv unter `tests/eac3-media.ps1`. Die vollständigen Realfilme bleiben auf dem Arbeitsrechner.

## Persönliche Windows-11-Prüfung

Portable-ZIP vollständig entpacken und `CutAssistantNext.App.exe` starten. Unter **Einstellungen → OTR-CAN-Werkzeuge** die Funktion **OTR-CAN E-AC-3** prüfen. Ein Test mit den oben genannten Behaltebereichen sollte AAC und E-AC-3 liefern. Beide Tonspuren sowie Bild, Ton und Synchronität rund um die Schnittstelle bei 1,600 s im Ergebnis prüfen. Ein Ende bei 2,520 s im ersten Quellbereich soll in Batch-CAN eine Entscheidung anzeigen und die folgenden Aufträge weiterlaufen lassen. Die persönliche Abnahme der neuen Audioausgaben steht aus.
