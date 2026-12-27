# Cut Assistant Next 2.0.0.77 – Release-Notes-Entwurf

**Historischer Entwurf – noch nicht veröffentlicht.** Die vollständigen, konsolidierten Release Notes für Build 77 stehen jetzt in [RELEASE-NOTES-2.0.0.md](RELEASE-NOTES-2.0.0.md), einschließlich Cluster A, B1–B9 und der abschließenden Usability-Korrekturen. Der folgende Entwurf bleibt als Entwicklungsvorgeschichte nachvollziehbar. Finale Paket- und Veröffentlichungsfreigabe stehen aus.

## Wichtiger Anwenderhinweis

**Hinweis zu FFmpeg und otr-can Light:**

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Unter **Einstellungen → FFmpeg-Werkzeuge** beide EXE-Dateien aus demselben vollständigen Werkzeugpaket auswählen und die vorhandene Funktionsprüfung ausführen. Die erneute Schnittprüfung durch den Anwender bleibt erforderlich. Ein einzelner erfolgreich geprüfter Git-Build ist keine allgemeine Mindestversionsanforderung.

[Technischer Hintergrund und Prüfnachweis](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md)

## Bildzeitfehler bei otr-can und otr-can Light

Bei eindeutig erkannten nicht eindeutigen Bildzeiten kann CAN nach sicherem Abbruch eine ausdrücklich wählbare MP4Box-Alternative anbieten. Sie nutzt dieselben Behaltebereiche keyframebasiert. MP4Box repariert vorhandene Bildzeitfehler nicht; Schnittgrenzen können abweichen. Bitte Bild, Ton, Synchronität und alle Schnittübergänge persönlich kontrollieren. In Batch-CAN wird erst nach Auswahl der betroffene Auftrag für den nächsten Start eingereiht. Die zusammengefasste persönliche Praxisabnahme der neuen Funktion war erfolgreich; technisch nachgewiesene Sonderfälle wurden nicht gesondert persönlich provoziert. [Prüfhinweise](PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md) · [KISS-Abnahmestand](ABNAHMESTAND-BUILD77-KISS-20261222.md).

## Freiwillige Cutlist-Bewertung und Upload (B7)

Bewerte eine tatsächlich verwendete fremde Server-Cutlist über **Cutlist bewerten …**, wenn Du möchtest. Nach dem ausdrücklichen Absenden und sicher bestätigtem Erfolg schließt der Editor automatisch. Beim Filmwechsel, Cutlist-Wechsel oder Beenden gibt es keine Bewertungsabfrage. Bewertung und Upload sind freiwillig; ein ausgewählter Film wird dadurch nicht persönlich freigegeben. Keine automatische Serverübertragung. [Prüfhinweise](PRUEFHINWEISE-BUILD77-B7.md); B7 einschließlich Abschlusskorrektur persönlich abgenommen.

## Persönliche Sammelfreigabe (B8)

Persönlich geprüfte Filme in Batch-CAN bewusst mehrfach auswählen und mit **Ausgewählte Filme als persönlich geprüft freigeben (n)** ohne weitere Ja/Nein-Frage freigeben. Die Ausgabeidentität wird pro Film erneut geprüft; fehlende, veränderte oder nicht mehr gültige Ausgaben bleiben ungeprüft. Die persönliche Einzelfreigabe im Kontrollplayer bleibt möglich. Keine automatische Freigabe, Bewertung oder Veröffentlichung. [Prüfhinweise](PRUEFHINWEISE-BUILD77-B8.md); B8 persönlich abgenommen.

## Batch-CAN-Tableau

Freigegebene Filme wechseln direkt nach **Erledigt** und bleiben dort während der laufenden Sitzung sichtbar. Protokoll, erneute Schnittprüfung und freiwillige Bewertung/Upload sind weiterhin individuell verfügbar. Erfolgreich ausgeführte Serveraktionen sind gekennzeichnet. Die fett dargestellten farbigen Statuszähler informieren über alle Aufträge der Sitzung und eindeutige erfolgreiche Bewertungen und Uploads. **Entfernen** bleibt eine bewusst ausgelöste Aktion ohne Dateilöschung. [Prüfhinweise](PRUEFHINWEISE-BUILD77-TABLEAU.md); Tableau persönlich abgenommen.

## Erneuter Upload korrigierter eigener Cutlists

Bewusst gespeicherte Korrekturen der Schnittgrenzen oder veröffentlichter Angaben (z. B. Titel/Kommentar) erhalten ein separates Upload-Angebot. Bei unveränderten Schnittbereichen kann der bereits freigegebene passende Auftrag in „Erledigt“ genutzt werden. Geänderte Schnittgrenzen verlangen einen neuen persönlich freigegebenen Schnitt. Keine automatische Veröffentlichung, keine Löschung oder Überschreibung bestehender Servereinträge; unveränderte Fassungen und fremde Cutlists bleiben geschützt. [Prüfhinweise](PRUEFHINWEISE-BUILD77-UPLOAD-KORREKTUR.md).

## Bedienkomfort im Hauptfenster und Tastenkürzel-Dialog

Der Dateiname im hellblauen Statuskasten lässt sich markieren und mit Strg+C kopieren; er bleibt schreibgeschützt. Die vier Spaltenbreiten im Tastenkürzel-Dialog werden beim Schließen gespeichert und beim Öffnen wiederhergestellt – auch nach einem Neustart. Abbrechen verwirft weiterhin Änderungen an den Tastenbelegungen. [Prüfhinweise](PRUEFHINWEISE-BUILD77-USABILITY.md).
