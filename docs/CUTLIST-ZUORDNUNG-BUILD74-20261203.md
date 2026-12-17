# Cutlist-Suche in Build 74

## Ausstrahlung und Aufnahmefassung

Der Vergleich des vollständigen OTR-Aufnahmestamms aus [Build 70](CUTLIST-ZUORDNUNG-BUILD70-20261127.md) bleibt die Voraussetzung für eine Alternative. CAN vergleicht Titel- und Folgenblock, Kalenderdatum, Startzeit, Sender und nominelle Minutenzahl ohne Beachtung der Groß- und Kleinschreibung. Für gewöhnliche Dateinamen bleibt der vollständige Basisdateiname einschließlich Dateiendung maßgeblich. Eine unvollständig oder ungültig bezeichnete OTR-Ausstrahlung kann keine automatische Alternative begründen.

| Fassung derselben Ausstrahlung | Suchregel |
| --- | --- |
| Gleiche Qualität und gleicher Container | Exakter Treffer. Dazu zählen die unterstützten historischen AVI-Schreibweisen `.mpg.HQ.avi` und `.mpg.HD.avi` gegenüber ihren jeweiligen AVI-Varianten. |
| Gleiche Qualität, anderer Container | Alternative bei ein- und ausgeschalteter Qualitätsoption. |
| Andere Qualität, gleicher oder anderer Container | Alternative bei eingeschalteter Qualitätsoption. |

Der gemeinsame Formatkatalog umfasst `.avi`, `.HQ.avi`, `.HQ.mp4`, `.HD.avi`, `.HD.mp4`, `.mpg.HQ.avi` und `.mpg.HD.avi`. Die normale Namensabfrage und die aus dem Katalog erzeugten Zusatzabfragen verwenden jeweils den vollständigen Dateinamen. Lokal prüft CAN gezielt die entsprechenden Dateipfade im Aufnahmeordner und im eingestellten Cutlist-Ordner.

Die Trefferliste zeigt Quelle, Format und alternative Fassung. Bei einem reinen Qualitätswechsel bleibt der Befund beispielsweise **Alternative: HQ**. Bei einem Containerwechsel erscheint beispielsweise **Alternative: AVI HQ**. Die Detailansicht beschreibt, ob Container oder zusätzlich die Qualität abweichen. Bytegleiche lokale Treffer werden innerhalb der lokalen Quelle zusammengefasst. Ein lokaler Treffer und ein Server-Treffer erscheinen jeweils mit eigener Quelle.

Das Feld `ApplyToFile` muss bei einer Alternative exakt zu der angebotenen Aufnahmefassung oder ihrem anerkannten AVI-Alias passen. Beim Übernehmen prüft CAN erneut die Zuordnung zur geöffneten Aufnahme. Lokal liest CAN eine unveränderte Kopie des zuvor geprüften Inhalts. Die Qualitätsrückfrage und die separate Rückfrage zur Dateigröße aus A1 bleiben erhalten. Für einen reinen Containerwechsel erscheint eine eigene Rückfrage. Die bestehenden Kontrollen der Bildrate, Schnittgrenzen und kurzen Endfragmente gelten weiterhin.

## Teilergebnisse der Server-Suche

Die Hauptabfrage läuft zuerst. Die geplanten Zusatzabfragen werden danach parallel ausgeführt, auch wenn die Hauptabfrage mit einem isolierten HTTP-, Zeitlimit- oder XML-Fehler endet. Jede erfolgreiche Antwort wird ausgewertet. Fehlgeschlagene Abfragen erscheinen im Status mit Hinweis auf die betroffene Hauptabfrage oder die Anzahl fehlgeschlagener Zusatzabfragen. Schlagen alle Abfragen fehl, meldet CAN den Ausfall der Server-Suche.

Ein Abbruch beendet die Suche über den bestehenden Abbruchtoken. Das Zeitlimit bleibt je HTTP-Abfrage erhalten. Alle Treffer durchlaufen vor der Deduplizierung dieselbe Prüfung der Ausstrahlung und positiven numerischen ID. Ein exakter Treffer hat bei derselben ID Vorrang vor einer Alternative.

## Qualitätsoption und Upgrade

Der ab Build 74 wirksame Standard für **Auch Cutlists anderer Aufnahmequalitäten anzeigen** ist aktiviert. Das gilt bei einer neuen Konfiguration und bei älteren Konfigurationsdateien ohne `IncludeOtherQualities`. Gespeicherte Werte `false` und `true` werden weiterhin aus derselben Datei gelesen. Beim Speichern wird die vollständige JSON-Datei innerhalb desselben Verzeichnisses ersetzt, sobald die neue Fassung geschrieben ist. Lokale Suche und Server-Suche verwenden pro Suchvorgang denselben Optionsstand.
