# Cut Assistant Next 1.0.3 Build 64 – E‑AC‑3-Korrektur

Stand 21.11.2026. Windows‑11-x64-Prüffassung, Dateiversion **1.0.3.64**, Entwicklungszweig `codex/build64-next`. Der ursprüngliche [Build-64-Prüfbericht](BUILD64-EAC3-PRUEFBERICHT.md) dokumentiert die erste Prüffassung mit Paketkopie.

## Verarbeitung und Bedienung

- Liegen die gesetzten Behaltebereiche auf nachgewiesen durchgehenden Paketgrenzen, übernimmt otr-can die komprimierte E‑AC‑3-Spur unverändert. Die Paketprüfsummen und die Zeitstempel werden geprüft.
- Liegt eine Grenze innerhalb eines E‑AC‑3-Pakets, hält der Motor vor dem Videoschnitt für die Entscheidung an. Nach ausdrücklicher Bestätigung dekodiert der bestehende PCM-Pfad die betroffene Tonspur, schneidet nach den gesetzten Bildgrenzen und kodiert sie verlustbehaftet erneut als E‑AC‑3. Die Bildgrenzen und die Tonspurfolge werden beibehalten. AAC, AC‑3 und MP3 folgen ihrem bisherigen Verarbeitungspfad.
- Die Paketprüfung ermittelt die Abdeckung jedes Behaltebereichs. Beim PCM-Neuaufbau werden zusätzlich die dekodierten Quelldaten, ihre Zeitstempel und ihr Kanalformat geprüft. Fehlende Abdeckung, ungeprüfte Strukturen oder Abweichungen in der fertigen MP4 führen zum kontrollierten Abbruch.
- Im Einzelschnitt steht **E-AC-3 mit otr-can neu kodieren** zur Auswahl. Batch-CAN legt den Auftrag unter **Entscheidung erforderlich** ab und verarbeitet die nächsten unabhängigen Aufträge. **E-AC-3 neu kodieren und einreihen** bindet die Bestätigung an den erneut eingereihten Auftrag. MP4Box bleibt eine ausdrücklich zu wählende Alternative.
- Der Motor trägt die technische Version **0.1.7** und meldet zusätzlich die Fähigkeit `eac3-reencode-v1`. Die eingebetteten Motorquellen und die SHA‑256-Nachweise weisen den genauen Paketstand aus.

## Realfilm-Regression

| Aufnahme | Behaltebereiche in Quellframes, Ende exklusiv | Soll-Frames | Soll-Samples je Tonspur |
| --- | --- | ---: | ---: |
| Geister der Weihnacht – Königin des Winters | `[14649,46429)`, `[56522,86261)`, `[95808,126640)`, `[136708,160723)`, `[170298,175989)` | 122.057 | 234.349.440 |
| Wetterfee sucht Weihnachtswunder | `[15044,43859)`, `[53296,80924)`, `[90497,123899)`, `[132061,162099)`, `[171643,178449)` | 126.689 | 243.242.880 |

Bei *Geister der Weihnacht* stammen die Bereiche aus der lokalen Cutlist. Bei *Wetterfee* wurden sie aus den protokollierten Schnittzeiten und der Bildgrenzen-Diagnose des früheren Testlaufs rekonstruiert. Das erste Behalteende entspricht Sample **84.209.280** bei 48 kHz. Die Summe der fünf Bereiche entspricht den damals protokollierten **126.689 Videopaketen**.

Beide vollständigen Schnitte bestanden. Ohne Zustimmung hielten beide Versuche mit `eac3-reencode-required-v1` vor dem Videoschnitt an. Nach Zustimmung war die Ausgabe in beiden Fällen H.264 mit AAC-LC und E‑AC‑3 in Quellreihenfolge, jeweils Stereo mit 48 kHz. Der Motor dekodierte das vollständige geschnittene Video und prüfte beide Tonspuren auf die exakte Samplezahl und kontinuierliche Zeitstempel. Die Ausgabe startete in allen Spuren bei PTS null. Die Dauer betrug **4.882,28 s** bei *Geister der Weihnacht* und **5.067,56 s** bei *Wetterfee*. Die Schlussprüfung bestätigte Paketdaten, PTS/DTS, Encoder-Padding und Decoder-Konfiguration nach dem MP4-Mux. Quell-SHA‑256 und Bereinigung der Motor-Arbeitsverzeichnisse wurden in beiden Läufen geprüft. Die persönliche Prüfung von Bild, Ton und Übergängen sowie ein Installationslauf stehen noch aus.

Ein separater Vergleich der dekodierten Audiowellenform zur Quelle prüfte pro Film beide Tonspuren vor und nach den Grenzen der fünf Behaltebereiche. In **40/40 Messfenstern** lag das Korrelationsmaximum bei **0 Samples Versatz**.

## Automatisierte und native Prüfungen

- otr-can mit `experimental-aac-gap` gebaut. **81/81** Rust- und CLI-Tests bestanden. Die synthetische Medienmatrix deckt Kopie, bestätigte Neukodierung, gemischte Spuren und Kanalbelegungen, AAC, zwei AAC-Spuren, AC‑3, MP3 sowie Abbruch bei fehlender Zustimmung oder Abdeckung ab. **15/15** Fälle bestanden.
- Der CAN-Reproduzierer `tools/prototypes/Eac3Batch` meldete **Fertig → Entscheidung erforderlich → Fertig**. Der erneut eingereihte Auftrag mit bestätigter Neukodierung wurde erfolgreich geschnitten. Der Reproduzierer prüfte drei Ausgaben, Quellprüfsummen und TEMP-Bereinigung.
- Die gesonderte native AAC-Matrix bestand **17/17** Fälle. Dazu zählen nachgewiesene Zeitlücken, kontrollierte Reparaturen, unzureichende Abdeckung, Schutz des Ausgabeziels und Abbruch eines laufenden Prozesses.
- Spotlight-CAN **78/78** Tests bestanden, ohne Auslassungen.
- Release-Build der CAN-Solution mit **0 Fehlern und 0 Warnungen**. Abschließender CAN-Komplettlauf einschließlich der nativen MP4Box-Prüfungen **2.306/2.313 bestanden, 7 fehlgeschlagen, 0 übersprungen**. Core bestand 200/200, Cutlists 80/80, Media 418/421 und App 1.608/1.612. Die E‑AC‑3-Regressionsfälle bestanden.
- Vier Fehler entsprechen den bekannten ACL-Befunden. Drei Tests der unveränderten Media-Prozessverwaltung liefen in dieser Ausführungsumgebung in Zeitüberschreitungen. Betroffen waren `ConcurrentReadersAvoidDeadlockOnLargeHelpOutput`, `ReadsBothOutputStreamsAndPreservesFailureExitCode` und `CancellationTerminatesChildProcessBeforeReturning`. Die ersten beiden Zeitüberschreitungen traten erneut im gezielten Wiederholungslauf auf. Ein früherer Media-Lauf derselben Korrektur bestand die drei Prozesstests. Die nativen E‑AC‑3-/AAC-Prüfungen im selben Abschluss liefen erfolgreich.

## Setup und Nachweise

Die installierbare EXE enthält den geprüften Motor und die sieben Produktbibliotheken. Der Startmenü-Eintrag heißt **Cut Assistant Next** und verwendet das bisherige Symbol `assets/can.ico`. Der Eintrag unter **Cut Assistant Next → Prüffassungen** verweist auf den separaten Build-64-Programmordner. Eine vorhandene reguläre Desktop-Verknüpfung bleibt verfügbar.

Die Paketdateien sind in `SETUP-DATEIEN.sha256` und die geprüften Binärdateien in `GETESTETE-BINAERDATEIEN.sha256` erfasst. `ISCC-Build64.log` dokumentiert den Verpackungslauf. Die SHA‑256-Datei neben der Setup-EXE gilt für die vollständige Installationsdatei. Details zur erneuten Kodierung, die Realfilm-Protokolle, die Timing-Messungen und die TRX-Dateien liegen im Build-64-Arbeitsbaum unter `.build/eac3-reencode-qa`.

Setup-Datei `CutAssistantNext-1.0.3-Build64-win-x64-Setup-Prueffassung.exe`, **20.915.627 Bytes**, Dateiversion **1.0.3.64**, **255** geprüfte Paketdateien. Der Inno-Compiler nahm alle im Dateimanifest erfassten Eingabedateien auf. SHA‑256 `8A817289FEF61DF6DB5E95468CF9B57912A71078F0CEDABD6BC1D55BB5BA539A`.
