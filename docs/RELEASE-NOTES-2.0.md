# Cut Assistant Next 2.0

Cut Assistant Next vereint Videoschnitt, Cutlists, visuelle Werbesuche, Stapelverarbeitung und Dateinamenerzeugung in einer Windows-Anwendung.

## Power-User-Anordnung in 2.0.0.73

- Beide Power-User-Ansichten werden nach Wiederherstellen der gespeicherten Fenstergeometrie automatisch aktiviert, sobald der sichtbare Inhaltsbereich breit genug ist. Video und Cutlist können direkt geladen werden.
- CAN bewertet die tatsächlich sichtbare Inhaltsbreite einschließlich Scrollbar. Die bestehende Mindestbreite und die zusätzliche Prüfung der Schnittmarker in Power-User 2 gelten weiter.
- Bei zu wenig Platz zeigt CAN die Standardanordnung mit dem bisherigen Hinweis. Bei wieder ausreichender Breite folgt CAN der gespeicherten Auswahl. [Technische Umsetzung](POWER-USER-LAYOUT-UMSETZUNG-BUILD73-20261128.md)

## Fenstergeometrie in 2.0.0.72

- Die 27 veränderbaren Fenster speichern Größe, Position und Zustand. Die getrennten Geometrien für Skriptauswahl und Skriptverwaltung ergeben insgesamt 28 Fensterrollen.
- Beim Wechsel der Anzeige oder Skalierung wird die Fenstergeometrie für die verfügbare Arbeitsfläche geprüft. Ein minimiert geschlossenes Fenster verwendet beim nächsten Öffnen den letzten normalen oder maximierten Zustand.
- Bestehende Fenstereinstellungen, Wiedergabepräferenzen und der Skripteditor-Trenner werden übernommen. [Fensterkatalog](FENSTERKATALOG-2.0.md) · [Technische Umsetzung](FENSTERGEOMETRIE-UMSETZUNG-20261128.md)

## Batch-CAN in 2.0.0.71

- Experimentelle AAC-Zeitlückenreparatur nach einem nachgewiesenen Angebot bestätigen und mit denselben Schnittbereichen erneut einreihen.
- **Prüfen** behält offene Freigaben und Cutlist-Schritte sichtbar. Abschluss oder ausdrücklicher Verzicht schließt die Folgeaktion ab. Die Sitzung zählt auch die ausgeblendeten Freigaben.
- Beim Start eines Batch-Laufs gelten die zuletzt gespeicherten Werkzeugpfade für den gesamten Lauf. Die MP4Box-Prüfung meldet Identität, Version, effektiven Pfad und Funktionsstatus. [Technik und Bedienung](BATCH-CAN-BUILD71-20261128.md)

## Cutlist-Zuordnung in 2.0.0.70

CAN zeigt Server-Cutlists nach Prüfung des Originalnamens an. Bei OTR-Aufnahmen müssen Titel- und Folgenblock, Datum, Startzeit, Sender und nominelle Dauer übereinstimmen. Andere Aufnahmequalitäten derselben Ausstrahlung erscheinen bei aktivierter Option weiterhin mit Kennzeichnung und Rückfrage. CAN prüft das heruntergeladene `ApplyToFile` vor der Übernahme. Bei einer manuell geöffneten lokalen Cutlist mit unklarer oder abweichender Herkunft fragt CAN ausdrücklich nach der Verwendung als Vorlage. [Technische Dokumentation](CUTLIST-ZUORDNUNG-BUILD70-20261127.md)

## Seit der stabilen Ausgabe 1.0.3 Build 62

- **Batch-CAN** verarbeitet gespeicherte Schnittaufträge nacheinander mit MP4Box und otr-can. Das Fenster zeigt Fortschritt, Entscheidungen, Fehler und fertige Filme. Ein fertiges Ergebnis lässt sich persönlich prüfen und manuell freigeben. Die Warteschlange gilt für die laufende Sitzung.
- **otr-can 0.1.7** kann geeignete E-AC-3-Pakete übernehmen. Für framegenaue Grenzen innerhalb eines Pakets bietet CAN nach technischer Prüfung eine ausdrücklich zu bestätigende E-AC-3-Neukodierung an. Die bestätigte Behandlung wird protokolliert.
- **Script-CAN** bietet sechs Vorlagen, Vorschau und Experteneditor für MP4Box, otr-can und Cutlist-Erstellung. **Script-CAN – Skript auswählen …** öffnet den gemeinsamen Katalog direkt aus den drei Dialogen. Unter **Einstellungen → Namensmaske …** findest du sowohl die klassische Namensmaske als auch **Script-CAN öffnen …**. Eigene Skripte bleiben im Benutzerprofil gespeichert. Der Editor merkt sich seine Fenstergeometrie und die verstellbare Aufteilung der Sprachhilfe.
- **Namensübernahme** übernimmt bestätigte Metadaten und den Vorschlag in alle drei Benennungsdialoge der Aufnahme. Die technische Cutlist-Zuordnung und eingereihte Batch-Ziele behalten ihre eigene Funktion.
- **Batch-Abschluss** bleibt im Hauptfenster sichtbar und öffnet per Klick die Übersicht. Nach persönlicher Freigabe kann die zugeordnete eigene Cutlist bestätigt hochgeladen werden. Dieser Upload lässt sich später aus der Übersicht nachholen.
- **Schnittmarken** zeigen in den Tooltips die aktuell belegten Tastenkürzel. **Spotlight-CAN** bleibt als integrierte visuelle Werbesuche verfügbar.

Der technische Stand stammt aus dem unter Windows 11 erprobten Build 64 mit E-AC-3-Korrektur und der Namensmaske II einschließlich WPF-Nachbesserung aus Build 65.

## Auslieferung und Abnahme

Das Hauptfenster zeigt **Cut Assistant Next · 2.0**. Paketreihe und Assemblyversion lauten **2.0.0**, die Dateiversion lautet **2.0.0.73**. Setup und Portable enthalten libmpv 0.41.0 und otr-can 0.1.7. FFmpeg, ffprobe, FFMS2 und GPAC richtest du separat ein.

Diese Fassung dient der persönlichen Windows-11-Abnahme. Maßgeblich für den Stand der Prüfungen sind der Paketbericht und die getrennten automatisierten und persönlichen Befunde.

[Nutzeranleitung](NUTZERANLEITUNG.md) · [Script-CAN](NAMENSMASKE-II.md) · [Technik](ARCHITECTURE.md) · [Merkliste](CAN-2.0-MERKLISTE.md)
