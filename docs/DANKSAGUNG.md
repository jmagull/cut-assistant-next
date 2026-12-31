# Danksagung

Für Build 79 sind libmpv 0.41.0, otr-can 0.1.7 einschließlich Light und die unveränderte gepinnte Spotlight-CAN-Bibliothek im Komponenten- und Quellnachweis des Pakets ausgewiesen. Besonderer Dank gilt auch Ralf für die konstruktiven Vorschläge zum Cutlist- und Batch-Workflow sowie die Praxiserfahrungen mit individualisierten Aufnahmen.

Cut Assistant Next wäre ohne die Arbeit und das Wissen vieler anderer Menschen nicht möglich. Allen, die Programme entwickeln, Anleitungen pflegen, Schnittlisten teilen und ihre Erfahrungen weitergeben, wird gedankt.

## Cut Assistant und Cut Assistant 2018

Den ursprünglichen Entwicklern von Cut Assistant und **abc874** für [Cut Assistant 2018](https://github.com/abc874/ca2018) wird gedankt. Ihre Arbeit und die bewährten Bedienideen waren eine wichtige Inspiration für Cut Assistant Next.

## Andrei Scheibner

Andrei Scheibner gebührt besonderer Dank für die ausführliche [Cut-Assistant-Anleitung](https://cutassistantinfo.buffalo-as.de/) sowie die gepflegten Download- und Informationsseiten zu [ColdCut](https://coldcutmirror.buffalo-as.de/) und [Cutana](https://cutanamirror.buffalo-as.de/). Solche Angebote bewahren wertvolles Wissen und helfen dabei, bewährte Programme weiterhin nutzen zu können.

## CutlistDude

**xwitty** wird für [CutlistDude](https://github.com/xwitty/CutlistDude) und die damit verbundenen Anregungen gedankt. Eine Berücksichtigung seiner Ansätze ist für eine spätere Version von CAN vorgesehen.

## cutlist.at und die Community

Den Betreibern von [cutlist.at](http://cutlist.at/) wird für den Cutlist-Server und das Angebot mit FAQ, Links und Shoutbox gedankt. Dank gilt ebenso allen, die Schnittlisten erstellen, prüfen, verbessern und anderen zur Verfügung stellen. Diese Arbeit erspart vielen Menschen Zeit und macht den gemeinsamen Cutlist-Gedanken erst lebendig.

## otr und otr-utils – Grundlage des nativen Schnittmotors

Ein besonderer Dank gilt **Michael Picht (mipi)** und allen Mitwirkenden an [otr](https://codeberg.org/mipi/otr) und [otr-utils](https://codeberg.org/mipi/otr-utils). **otr 0.12.0** ist die ursprüngliche Basis. **otr-can** und **otr-can Light** sind die darauf aufbauenden Schnittverfahren für CAN. Die mitgelieferten Herkunfts- und Lizenzunterlagen unter `tools/otr-can` dokumentieren die Übernahmen und die MPL-2.0-Lizenz des Motors.

Insbesondere das Schneiden an Keyframes, das gezielte Neukodieren der Schnittkanten sowie die Zuordnung von Zeiten und Frames haben diese Weiterentwicklung ermöglicht. Diese Vorarbeit bildet die Grundlage für die Anpassung des Motors an Cut Assistant Next. Die ursprünglichen Autoren, ihre Beiträge sowie die Herkunfts- und Lizenzhinweise bleiben sichtbar.

## FFmpeg und ffprobe

Dem [FFmpeg-Team](https://ffmpeg.org/) und allen Mitwirkenden wird gedankt. CAN verwendet ffprobe zur Medienanalyse und FFmpeg zum verlustfreien Umpacken geeigneter Videos in eine MP4-Arbeitsdatei. Beim nativen otr-can-Schnitt übernimmt FFmpeg das Kopieren der Segmente und das Neukodieren der Schnittkanten.

## GPAC und MP4Box

Dem [GPAC-Team](https://gpac.io/mp4box/) wird für MP4Box gedankt. Es übernimmt in CAN das Schneiden und Zusammenfügen der MP4-Segmente.

## mpv und libmpv – der integrierte Videoplayer

Den Entwicklern von [mpv und libmpv](https://mpv.io/) wird gedankt. Ihre Arbeit ermöglicht die direkte Video- und Audiowiedergabe in CAN, ohne dass zusätzliche Windows-Codec-Pakete installiert werden müssen.

## Hinweise, Tests und Unterstützung

Allen, die mit Ideen, Fehlermeldungen, Testdateien und Rückmeldungen zur Verbesserung beitragen, wird gedankt. Dazu gehören auch **chrisdudes Hinweise zur Feinabstimmung der Schnittbereiche**, die in die weitere Entwicklung eingeflossen sind.

## KI-unterstützte Entwicklung

Cut Assistant Next entstand mit Unterstützung von ChatGPT/Codex unter Einsatz von GPT-5.6 Sol (Denkaufwand: hoch) und GPT-6 Astra (Denkaufwand: mittel). Die abschließende Entscheidung über Vorschläge, Änderungen und deren Übernahme lag stets beim Nutzer und Projektverantwortlichen Jörg.

Ergänzungen zu dieser Danksagung sind willkommen.

Jörg

Die rechtlichen Hinweise zu mitgelieferten Komponenten stehen in den [Third-Party-Notices](libmpv/v0.41.0/THIRD-PARTY-NOTICES.md) und der [.NET-/NuGet-Bestandsaufnahme](DOTNET-LICENSING.md).

## Spotlight-CAN

Die ursprüngliche Idee der visuellen Werbesuche und der AutoIt-Cutfinder stammen von Martin. Spotlight-CAN ist eine eigenständige C#-Umsetzung; Martins Originalquellen und Bildressourcen wurden nicht übernommen. Integration nach ausdrücklicher persönlicher Freigabe am 04.11.2026; Veröffentlichung als Bestandteil von Cut Assistant Next 1.0.3 Build 54 am 08.11.2026 ausdrücklich beauftragt. Martin wird für die ursprüngliche Idee, seine AutoIt-Implementierung und die persönlichen Integrations- und Mehrmonitorprüfungen gedankt. Der angeheftete vollständige Komponentenquellstand gehört zum CAN-Quellarchiv; das ursprüngliche Komponenten-README bleibt als historischer Herkunftsnachweis erhalten.
