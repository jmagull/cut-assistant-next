# Danksagung

Cut Assistant Next wäre ohne die Arbeit und das Wissen vieler anderer Menschen nicht möglich. Mein herzlicher Dank gilt allen, die Programme entwickeln, Anleitungen pflegen, Schnittlisten teilen und ihre Erfahrungen weitergeben.

## Cut Assistant und Cut Assistant 2018

Danke an die ursprünglichen Entwickler von Cut Assistant und an **abc874** für [Cut Assistant 2018](https://github.com/abc874/ca2018). Ihre Arbeit und die bewährten Bedienideen waren eine wichtige Inspiration für Cut Assistant Next.

## Andrei Scheibner

Ein besonderer Dank gilt Andrei Scheibner für die ausführliche [Cut-Assistant-Anleitung](https://cutassistantinfo.buffalo-as.de/) sowie die gepflegten Download- und Informationsseiten zu [ColdCut](https://coldcutmirror.buffalo-as.de/) und [Cutana](https://cutanamirror.buffalo-as.de/). Solche Angebote bewahren wertvolles Wissen und helfen dabei, bewährte Programme weiterhin nutzen zu können.

## CutlistDude

Danke an **xwitty** für [CutlistDude](https://github.com/xwitty/CutlistDude) und die damit verbundenen Anregungen. Eine Berücksichtigung seiner Ansätze ist für eine spätere Version von CAN vorgesehen.

## cutlist.at und die Community

Danke an die Betreiber von [cutlist.at](http://cutlist.at/) für den Cutlist-Server und das Angebot mit FAQ, Links und Shoutbox. Ebenso danke ich allen, die Schnittlisten erstellen, prüfen, verbessern und anderen zur Verfügung stellen. Eure Arbeit erspart vielen Menschen Zeit und macht den gemeinsamen Cutlist-Gedanken erst lebendig.

## otr und otr-utils – Grundlage des nativen Schnittmotors

Ein besonderer Dank gilt **Michael Picht (mipi)** und allen Mitwirkenden an [otr](https://codeberg.org/mipi/otr) und [otr-utils](https://codeberg.org/mipi/otr-utils). Ihre Arbeit und die offen bereitgestellten Quellen bilden die Grundlage unseres optionalen nativen Schnittmotors otr-can.

Insbesondere das Schneiden an Keyframes, das gezielte Neukodieren der Schnittkanten sowie die Zuordnung von Zeiten und Frames haben diese Weiterentwicklung ermöglicht. Dass wir darauf aufbauen und den Motor für Cut Assistant Next anpassen können, verdanken wir dieser Vorarbeit. Wir führen diese Arbeit mit großer Wertschätzung weiter; die ursprünglichen Autoren, ihre Beiträge sowie die Herkunfts- und Lizenzhinweise bleiben sichtbar erhalten.

## FFmpeg und ffprobe

Danke an das [FFmpeg-Team](https://ffmpeg.org/) und alle Mitwirkenden. CAN verwendet ffprobe zur Medienanalyse und FFmpeg zum verlustfreien Umpacken geeigneter Videos in eine MP4-Arbeitsdatei. Beim nativen otr-can-Schnitt übernimmt FFmpeg das Kopieren der Segmente und das Neukodieren der Schnittkanten.

## GPAC und MP4Box

Danke an das [GPAC-Team](https://gpac.io/mp4box/) für MP4Box. Es übernimmt in CAN das Schneiden und Zusammenfügen der MP4-Segmente.

## mpv und libmpv – der integrierte Videoplayer

Danke an die Entwickler von [mpv und libmpv](https://mpv.io/). Ihre Arbeit ermöglicht die direkte Video- und Audiowiedergabe in CAN, ohne dass zusätzliche Windows-Codec-Pakete installiert werden müssen.

## Hinweise, Tests und Unterstützung

Danke an alle, die mit Ideen, Fehlermeldungen, Testdateien und geduldigen Rückmeldungen zur Verbesserung beitragen. Dazu gehören auch **chrisdudes Hinweise zur Feinabstimmung der Schnittbereiche**, die wir für die weitere Entwicklung aufgegriffen haben.

## KI-unterstützte Entwicklung

Cut Assistant Next entstand mit Unterstützung von ChatGPT/Codex unter Einsatz von GPT-5.6 Sol (Denkaufwand: hoch) und GPT-6 Astra (Denkaufwand: mittel). Die abschließende Entscheidung über Vorschläge, Änderungen und deren Übernahme lag stets beim Nutzer und Projektverantwortlichen Jörg.

Und falls ich jemanden übersehen habe: Bitte meldet euch – diese Danksagung darf ebenso wachsen wie Cut Assistant Next.

**Vielen Dank!**

Jörg

Die rechtlichen Hinweise zu mitgelieferten Komponenten stehen in den [Third-Party-Notices](libmpv/v0.41.0/THIRD-PARTY-NOTICES.md) und der [.NET-/NuGet-Bestandsaufnahme](DOTNET-LICENSING.md).

## Spotlight-CAN

Die ursprüngliche Idee der visuellen Werbesuche und der AutoIt-Cutfinder stammen von Martin. Spotlight-CAN ist eine eigenständige C#-Umsetzung; Martins Originalquellen und Bildressourcen wurden nicht übernommen. Integration nach ausdrücklicher persönlicher Freigabe am 04.11.2026; Veröffentlichung als Bestandteil von Cut Assistant Next 1.0.3 Build 54 am 08.11.2026 ausdrücklich beauftragt. Danke für die Idee und die persönlichen Integrations- und Mehrmonitorprüfungen. Der angeheftete vollständige Komponentenquellstand gehört zum CAN-Quellarchiv; das ursprüngliche Komponenten-README bleibt als historischer Herkunftsnachweis erhalten.
