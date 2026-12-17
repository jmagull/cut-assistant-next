# Cut Assistant Next 2.0

Cut Assistant Next vereint Videoschnitt, Cutlists, visuelle Werbesuche, Stapelverarbeitung und Dateinamenerzeugung in einer Windows-Anwendung.

## Build 76 – Neuerungen gegenüber dem veröffentlichten Build 73

- **Cutlists:** CAN findet passende lokale und serverseitige Cutlists derselben Ausstrahlung über unterstützte Aufnahmequalitäten und Container hinweg. Die Treffer zeigen ihre Herkunft, und unvollständige Serverabfragen werden kenntlich gemacht. Bei sicher zugeordneten alternativen Fassungen zwischen **25 und 50 fps** kann CAN die übernommenen Zeiten nach ausdrücklicher Bestätigung auf tatsächliche Bildgrenzen der geladenen Aufnahme abbilden. Die bestehenden Sicherheitsrückfragen bleiben erhalten. Beim Speichern gelten Dateiname, Größe und Bildrate der Zielaufnahme.
- **Schnittstand und Batch-CAN:** CAN unterscheidet bearbeitete, lokal gespeicherte und nachweislich veröffentlichte Schnittstände. Fremde Cutlists behalten ihren Herkunftsbezug. Batch-CAN erklärt Audioabbrüche und bietet die zulässigen Alternativen zur ausdrücklichen Auswahl an. Ein Auftrag lässt sich aus Batch-CAN mit seinem Schnittstand erneut im Hauptfenster bearbeiten. Vorhandene Ausgaben bleiben erhalten.
- **Eigene Cutlists speichern:** Eigene lokale Cutlists zur identischen Aufnahme lassen sich nach der üblichen Bestätigung am bisherigen Pfad speichern. Für ältere Bestandsdateien ohne Herkunftsmarker berücksichtigt CAN den eigenen Autor und den eingestellten Ordner für eigene Cutlists. Fremde Vorlagen und Vorlagen anderer Aufnahmefassungen speicherst du unter einem anderen Namen.
- **Schnittmotoren:** MP4Box arbeitet schnell an geeigneten Keyframes. Reguläres **otr-can** schneidet das Bild framegenau und verarbeitet Audio im kontrollierten Audiopfad. **otr-can Light** schneidet das Bild framegenau und kopiert die komprimierten Audio-Paketnutzdaten aller vorgesehenen Tonspuren. Audiogrenzen richten sich nach Paketgrenzen. An Übergängen können kurze hörbare Effekte auftreten. CAN empfiehlt MP4Box bei geeigneten Keyframe-Grenzen und nennt andernfalls die technisch verfügbaren framegenauen Verfahren gleichberechtigt. Bei einem Audioabbruch des regulären otr-can lässt sich Light ausdrücklich als Alternative wählen, sofern Quelle und Werkzeuge geeignet sind.
- **Bedienung:** Batch-CAN steht neben der Namensmaske und ist mit **Umschalt+B** erreichbar. Das Hauptfenster zeigt die geschätzte Position im geschnittenen Film und die Buildnummer. **Umschalt+←/→** wechselt zwischen Schnittgrenzen, **↑/↓** ändert die Sekundensprungweite, und das Mausrad navigiert bildweise über der pausierten Videovorschau. Die Credits würdigen die Originalprojekte.

### Bekannte Einschränkung bei wechselnden AC-3-Kanälen

Bei einer AC-3-Tonspur mit Wechseln zwischen Stereo und Dolby Digital 5.1 kann der Schnitt kontrolliert abbrechen. Im persönlichen Test „Bon Appetit“ vom 17.12.2026 betraf das bei otr-can Light die abschließende Audiokanalprüfung und bei regulärem otr-can die PCM-Verarbeitung. Der anschließende Schnitt mit MP4Box war erfolgreich. Die genaue Ursache des Kanalprüfungsfehlers ist offen.

### Persönliche Abnahme

Build 76 ist persönlich freigegeben. In der Windows-11-VM stimmten 87 von 87 Paketprüfsummen und 319 von 319 Prüfsummen der installierten Programmdateien. Die Anzeige bestätigte die Version 2.0.0.76. Die automatisierten Nachweise für den Schutz fremder Cutlists, anderer Aufnahmequalitäten und bildratenumgerechneter Cutlists wurden für die Abnahme akzeptiert.

[Funktions-, Test- und Dokumentationsmatrix für Build 76](CAN-BUILD76-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md) · [Windows-11-Paketabnahme](WINDOWS-11-ABNAHME-2.0.md)

## Build 74 – Cutlists, Batch-CAN und otr-can Light

- CAN findet passende lokale und serverseitige Cutlists derselben Ausstrahlung über unterstützte Aufnahmequalitäten und Container hinweg. Treffer behalten ihre Herkunft, und unvollständige Serverabfragen werden kenntlich gemacht.
- Vor dem Einreihen und Hochladen unterscheidet CAN zwischen dem effektiven Schnittstand, einer passenden lokalen Kopie und einem nachweislich veröffentlichten Stand. Fremde Cutlists behalten ihren Herkunftsbezug.
- Batch-CAN erklärt Audioabbrüche und lässt die angebotenen Alternativen ausdrücklich auswählen. Ein Batch-Auftrag kann mit seinem ursprünglichen Schnittstand im Hauptfenster überarbeitet werden. Vorhandene Ausgaben bleiben erhalten.
- **otr-can Light** schneidet framegenau und kopiert die vorhandenen Tonpakete. Bei geeigneten Keyframe-Grenzen empfiehlt CAN MP4Box. Andernfalls nennt CAN die verfügbaren framegenauen Verfahren. Bei E-AC-3 berücksichtigt CAN die Werkzeugfähigkeit des regulären otr-can für dessen Empfehlung.
- Batch-CAN ist neben der Namensmaske und mit **Umschalt+B** erreichbar. Das Hauptfenster zeigt die geschätzte Position im geschnittenen Film und die Buildnummer. Die Credits würdigen die Originalprojekte.
- **Umschalt+←/→** wechselt zwischen Schnittgrenzen. **↑/↓** ändert die Sekundensprungweite. Das Mausrad navigiert bildweise über der pausierten Videovorschau.
- Die persönliche Entwicklungsabnahme von Cluster G ist mit 32/32 abgeschlossen. Die Paketabnahme erfolgt separat. [Build-74-Matrix](CAN-BUILD74-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md) · [Windows-11-Paketabnahme](WINDOWS-11-ABNAHME-2.0.md)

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
