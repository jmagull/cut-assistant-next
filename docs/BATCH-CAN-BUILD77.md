# Batch-CAN in Cut Assistant Next 2.0 – Build 77

**Historischer Build-77-Ablauf:** Für Build 79 gelten die zusätzlichen Funktionen Hintergrundbetrieb, Sammelupload und Auto-Batch-CAN. Siehe [aktuelle Nutzeranleitung](NUTZERANLEITUNG.md#7-stapeln-mit-batch-can) und [Build-79-Release-Notes](RELEASE-NOTES-2.0.0-build79.md).

Die Arbeitsliste gilt für die laufende CAN-Sitzung. Sie ist kein dauerhaftes Archiv. Schnittaufträge, persönliche Prüfung, freiwillige Bewertung und freiwilliger Upload bleiben getrennte Entscheidungen.

## 1. Filme vorbereiten und einreihen

1. Originalaufnahme laden und eine passende Cutlist verwenden oder eigene Schnittbereiche festlegen. Prüfe die Schnittgrenzen.
2. MP4Box, otr-can Light oder otr-can auswählen, Ausgabeziel und Filmnamen bestätigen und **In Batch** wählen. CAN übernimmt den Schnittstand und das Ziel des Auftrags. **Batch-CAN** neben der Namensmaske, unter **Werkzeuge → Batch-CAN** oder über **Umschalt+B** öffnen.
3. CAN verwendet eine passende lokale Cutlist direkt. Für bereits veröffentlichte unveränderte Cutlists ohne lokale Kopie kannst du unter **Einstellungen → Cutlist-Einstellungen … → Batch-CAN** wählen:

   | Speicherstandard | Verhalten |
   | --- | --- |
   | Nachfragen (Voreinstellung) | Du entscheidest beim Einreihen, ob lokal gespeichert wird. |
   | Lokal speichern | Der geschützte Speicherdialog öffnet direkt. |
   | Direkt einreihen | Keine zusätzliche lokale Kopie oder Rückfrage. |

   Die Einstellung gilt nur für nachweislich veröffentlichte unveränderte Schnittstände. Eine passende lokale Cutlist hat immer Vorrang. Ungesicherte Änderungen verlangen weiterhin eine ausdrückliche Entscheidung mit Verlustwarnung; eine neue eigene Cutlist muss gespeichert werden. Abgebrochene erforderliche Speicherung erzeugt keinen Auftrag. Über **Cutlist erzeugen** kannst du unabhängig von der Einstellung bewusst lokal speichern. Überschreib- und Fremd-Cutlist-Schutz bleiben erhalten.

4. Weitere Filme vorbereiten. **Batch starten** arbeitet die wartenden Filme seriell ab. Während des Laufs kann das Batch-Fenster ausgeblendet und wieder geöffnet werden; CAN läuft weiter. Bei offenen Arbeiten und laufenden Übertragungen die Beendigungshinweise beachten.

## 2. Das Tableau

| Spalte | Bedeutung |
| --- | --- |
| Schneiden | Wartend oder in Verarbeitung. |
| Prüfen | Erfolgreich geschnitten, persönliche Prüfung ausstehend; eine Überarbeitung ist ebenfalls sichtbar. |
| Entscheidung erforderlich | Nur der betroffene Auftrag wartet z. B. auf ein neues Ziel, eine Vorbereitung oder eine ausdrückliche alternative Schnittentscheidung. |
| Fehlgeschlagen | Technisch fehlgeschlagene oder abgebrochene Aufträge mit Diagnose. |
| Erledigt | Persönlich geprüfte und ausdrücklich freigegebene Filme der laufenden Sitzung. |

Wähle einen Auftrag, um seinen Status und das Schnittprotokoll zu sehen. Grüne Markierung steht für Freigabe, Orange für Entscheidungen, Dunkelrot für Fehler/Abbrüche. Neutrale Zustände und Nullwerte bleiben neutral. Die blaue Auswahl zeigt die aktuell gewählten Zeilen.

Die fett dargestellte Statuszeile zählt Wartend, Prüfen, Überarbeitung, Freigegeben, Cutlists bewertet, Cutlists hochgeladen, Entscheidungen, Fehler und Abgebrochen. Bestätigte Bewertungen und Uploads werden nur bei tatsächlichem Erfolg in der laufenden Sitzung gezählt, nicht bei Auswahl, Versuch oder erneuter Anzeige. Bereits in früheren Sitzungen nachweislich erledigte Serveraktionen sind gekennzeichnet, zählen aber nicht erneut. Ein erfolgreich hochgeladener korrigierter Stand zählt einmal zusätzlich.

## 3. Persönlich prüfen und freigeben

1. Unter **Prüfen** einen Film wählen und **Schnittprüfung öffnen**. Bild, Ton, Synchronität und alle Schnittübergänge selbst prüfen.
2. **Schließen** (auch Esc/X) beendet nur die Prüfung. **Schließen und freigeben** bestätigt ausdrücklich die konkrete unveränderte Ausgabe. CAN prüft ihre Identität erneut und wechselt für den freigegebenen Film nach „Erledigt“. Ein Playerfehler oder eine fehlende/geänderte Ausgabe verhindert die Freigabe.
3. Alternativ mehrere Filme persönlich prüfen, z. B. im Kontrollplayer oder extern. In „Prüfen“ ausschließlich diese Filme mit Strg/Umschalt auswählen und **Ausgewählte Filme als persönlich geprüft freigeben (n)** klicken. Es gibt keine zusätzliche Ja-/Nein-Frage. Der Zähler zeigt grundsätzlich freigabefähige ausgewählte Aufträge; die endgültige Prüfung erfolgt pro Film beim Klick. Nicht gültige Ausgaben bleiben ungeprüft. Auswahl, Wiedergabe oder technischer Erfolg allein sind niemals eine Freigabe.

Benötigt ein Film eine Schnittkorrektur, wähle **Cutlist überarbeiten** und schneide mit einem neuen freien Ausgabenamen. Der bisherige Film bleibt geschützt. Prüfe die neue Ausgabe und übernimm sie ausdrücklich über **Schließen und freigeben** oder **Geprüfte Korrektur übernehmen**. Bei Abbruch oder Fehler kannst du zum bisherigen Film zurückkehren. Die vollständige Zuordnungs- und Schutzprüfung bleibt aktiv.

## 4. Freiwillige Cutlist-Aktionen

- Bei einer bewertbaren fremden Server-Cutlist öffnet **Cutlist bewerten …** direkt den bekannten Editor, unabhängig von der persönlichen Filmfreigabe. Erst eine selbst gewählte Bewertung und **Absenden** übertragen Daten. Nach bestätigtem Erfolg schließt der Editor, eine kurze Statusmeldung erscheint. Abbrechen sendet nichts.
- Nach Freigabe kannst du eine zugehörige eigene gespeicherte Cutlist ausdrücklich über **Cutlist auf Server hochladen** veröffentlichen. Keine automatische Übertragung; der vorhandene Herkunfts- und Duplikatschutz gilt weiterhin.
- Bei bewusst gespeicherten Metadatenkorrekturen einer eigenen Cutlist mit unveränderten Schnittgrenzen kann in „Erledigt“ **Cutlist geändert – Upload möglich** erscheinen. Prüfe die Änderung vor dem Versand. Geänderte Schnittgrenzen erfordern einen neu geschnittenen und persönlich freigegebenen Film. Ältere reine Schnittbereichsnachweise behandelt CAN vorsichtig und weist auf sie hin. Bestehende Servereinträge werden nicht verändert oder gelöscht. Bei unklarer Serverantwort vor einem erneuten Versuch auf dem Server prüfen, ob der Stand bereits angekommen ist.
- Bewertung und Upload sind freiwillig. Freigegebene Filme bleiben in „Erledigt“ mit Protokoll, erneuter Schnittprüfung und verfügbaren Aktionen erreichbar. **Entfernen** blendet einen freigegebenen Auftrag bewusst aus; weder Film noch Cutlist werden gelöscht. Die Sitzungszähler bleiben erhalten. Nicht ausgeführte freiwillige Aktionen sind keine offenen Pflichtaufgaben. Laufende Server-Vorgänge und echte offene Schnittaufträge bleiben geschützt.

## 5. Entscheidungen und Fehler

Bei geeignetem Tonfehler nennt der gemeinsame Dialog das tatsächliche Verfahren und die Spuren, bietet ausschließlich verfügbare Alternativen an und warnt vor den Grenzen von MP4Box. Bei eindeutigem Bildzeitfehler kann **Mit MP4Box schneiden** angeboten werden. MP4Box repariert weder vorhandene Ton- noch Bildzeitfehler; Schnittgrenzen können abweichen. **Technische Details** links zeigt den Befund, **Abbrechen** rechts lässt den Auftrag zur Entscheidung stehen. Nur ein ausdrücklicher Alternativentscheid reiht den betroffenen Auftrag für den nächsten Batch-Start ein. Quelle, Ziel, Werkzeugverfügbarkeit und weitere Schutzprüfungen werden erneut geprüft.

Bei fehlender/geänderter Ausgabe oder fehlgeschlagenem Auftrag zeigt CAN einen verständlichen Fehlerhinweis und den Pfad; keine Freigabe. Das Protokoll bleibt abrufbar. Die anderen Aufträge werden dadurch nicht automatisch abgebrochen. Bei veränderten Schnittbereichen oder einem neuen Ziel den regulären geschützten Schnittablauf verwenden.

Nach Abschluss eines Laufs öffnet der Abschlusshinweis im Hauptfenster die Batch-Übersicht. **Hinweis ausblenden** blendet nur den Hinweis aus. Beim regulären Beenden gehen die Auftragsliste und Sitzungszähler verloren, gespeicherte Cutlists und fertig übernommene Filme bleiben erhalten.

[Nutzeranleitung](NUTZERANLEITUNG.md) · [Technische und persönliche Nachweise](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md).
