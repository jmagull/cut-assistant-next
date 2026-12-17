# Cut Assistant Next 2.0.0.75 – Ergänzende persönliche Praxisabnahme

**13.12.2026 · Beautiful Creatures – Eine unsterbliche Liebe · Persönlich bestanden**

Die historische OTR-HD-AVI-Aufnahme mit H.264-Video (1920 × 1080, 25 fps) und MP3-Stereoton (48 kHz) wurde mit ihrer historischen Cutlist und **otr-can Light** verarbeitet. Das Schnittprotokoll weist Motorversion **0.1.7** aus. Dieser Nachtrag ergänzt die persönliche Abnahme des eingefrorenen Build-75-Paketsatzes. [Technischer Paketbericht](artifacts/review-2.0.0-build75-20261213/PAKETBERICHT.md)

## Technischer Nachweis aus dem Schnittprotokoll

| Prüfpunkt | Ergebnis |
| --- | --- |
| AVI-zu-MP4-Vorbereitung | FFmpeg kopierte Video und Ton in die MP4-Arbeitsdatei. CAN bestätigte die identische Anzahl der Videopakete sowie Streamdaten, Bildrate und Laufzeit. |
| Framegenauer Videoschnitt | Sechs Behaltebereiche ergaben 169.353 Videoframes. otr-can Light kopierte 168.877 Frames und kodierte 476 Frames an den Schnittgrenzen neu. |
| MP3-Tonspur | 282.256 Audiopakete wurden byteidentisch verifiziert. Die MP3-Tonspur wurde ohne Audio-Neukodierung übernommen. |
| Ausgabe und Bereinigung | CAN prüfte die MP4-Ausgabe und die Tonspur, übernahm die Ausgabedatei ins Zielverzeichnis und bereinigte beide temporären Arbeitsordner. |

FFmpeg meldete bei der AVI-Vorbereitung fehlende Paketzeitstempel im Videostrom. Die anschließende Validierung der MP4-Arbeitsdatei und die Zeitstempelprüfung des Schnittmotors waren erfolgreich.

## Persönliche Wiedergabeprüfung

Bild, Ton und Schnittübergänge wurden an der erzeugten MP4-Datei persönlich kontrolliert. Alle drei Prüfpunkte wurden bestanden. Damit ist die Verarbeitung einer historischen OTR-HD-AVI-Aufnahme samt historischer Cutlist und unverändert übernommener MP3-Tonspur mit otr-can Light für diesen Praxisfall belegt.
