# Cutlist-Übernahme bei unterschiedlicher Bildrate

## Zuordnung und Umrechnung

CAN prüft zuerst die Aufnahmezuordnung. Bei unterstützten OTR-Fassungen ist dafür der vollständige Name bis einschließlich `_TVOON_DE.` maßgeblich. Dadurch bleiben andere Ausstrahlungen derselben Folge ausgeschlossen. Die Rückfragen zur anderen Aufnahmevariante und zur abweichenden Dateigröße gelten weiterhin.

Bei einer eindeutig zugeordneten alternativen Fassung sind 25 → 50 und 50 → 25 fps möglich. Vorhandene Schnittzeiten in Sekunden sind die zeitliche Vorlage. Frameangaben werden mit dem Raster der Quellfassung interpretiert und auf Konsistenz mit gleichzeitig vorhandenen Zeitangaben geprüft. CAN verwendet die tatsächlichen Bildzeiten der geöffneten Zielaufnahme, um Schnittgrenzen auf deren Bildraster abzubilden. Es gibt keine automatische zeitliche Verschiebung oder Streckung. Unauflösbare Grenzen oder widersprüchliche Angaben verhindern die Übernahme. Die Zielaufnahme kann eine abweichende Laufzeit haben. Anschließend kann die Vorlage wie gewohnt in beiden Schnittmodi kontrolliert und korrigiert werden.

## Letzte Prüfung vor der Paketierung

| Prüfpunkt | Ergebnis der Quellcodeprüfung |
| --- | --- |
| Bildratenumrechnung ablehnen | `MainWindow.LoadCutlistDocument` bereitet zunächst ein separates Dokument vor. Bei „Nein“ kehrt die Methode vor `LoadCutPlan`, vor dem Import in die Schnittstandsverwaltung und vor dem Setzen von Bewertung, Dateipfad und Namensvorschlag zurück. Der bis dahin aktive Schnittstand bleibt erhalten. |
| HQ-Zusatz im Filmnamen | Ein vorhandener `SuggestedMovieName` der HQ-Cutlist wird als frei editierbarer Filmnamensvorschlag übernommen. Ein darin enthaltener HQ-Zusatz kann stehen bleiben. Beim Speichern beziehen sich Aufnahmezuordnung, Größe und Bildrate auf die tatsächlich geladene HD-Datei. Der Namensvorschlag hat auf diese Felder keinen Einfluss. |

Die ursprüngliche Cutlist wird durch den Import und die Umrechnung nicht überschrieben. **CAN erspart das Suchen. Der Schnitt-Master entscheidet.**

## Persönliche und automatisierte Nachweise

- **Persönlich bestätigt, Build 75:** High Potential – Elf Minuten von HQ 25 fps nach HD 50 fps einschließlich der Rückfragen, Ablehnung, Feinjustierung und Speicherung mit HD-Metadaten. „Nur noch Weihnachten im Kopf“ bestätigte die vorhandene HQ-/HD-Übernahme gleicher Bildrate.
- **Automatisiert:** Tests zur Rasterumrechnung, zu Zeit- und Frameangaben, zur Übernahme in die Schnittmodelle und zu den Zielmetadaten. 50 → 25 fps wurde mit simuliertem Zielbildraster geprüft. Eine persönliche Prüfung dieser Richtung mit Originalaufnahme steht aus.
- **Persönlicher Alltagstest am 12.12.2026:** 18 Filme mit Batch-CAN erfolgreich geschnitten.

[Nutzeranleitung](NUTZERANLEITUNG.md) · [Funktions-, Test- und Dokumentationsmatrix](CAN-BUILD75-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md)
