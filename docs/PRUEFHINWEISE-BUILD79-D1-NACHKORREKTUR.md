# CAN 2.0 – Build 79 – D1: Nachkorrektur

Stand: 31.12.2026. Branch: can/build79-cluster-a-batch. Funktionsbasis e9a9f4b0a0a96510599f063371db1e177ff11968.

Historischer Zwischenstand: Die eingebettete Cutlist-Treffertabelle und separate Dateiauswahl wurden durch die [verfeinerte D1-Filmübersicht](PRUEFHINWEISE-BUILD79-D1-FILMUEBERSICHT.md) ersetzt. Die dortige Prüfanleitung gilt für die aktuelle Prüffassung.

## Persönliche Erstprüfung (vor der Nachkorrektur)

Jörg bestätigte: drei Filme erfolgreich automatisch geschnitten; bereits bewertete und hochgeladene Cutlists korrekt erkannt; persönliche Freigabe weiterhin erforderlich; individualisierte R-Group-Aufnahmen korrekt ausgeschlossen. Keine weitergehenden Prüfpunkte als persönlich bestanden gewertet. A–C4 bleiben im zuvor dokumentierten Umfang abgenommen.

## Änderungen

- Standard-Schnittmotor als Dropdown unter Einstellungen → Cutlists → Batch-CAN. Vorhandener Motorspeicher bleibt erhalten; Default otr-can Light; MP4Box und otr-can wählbar. Abbrechen übernimmt keine Änderungen.
- Dauerhaft geöffnetes separates Auto-Batch-Auswahlfenster mit Film- und Statusliste, bekannten lokalen/Server-Cutlist-Ergebnissen, Favoritenkennzeichnung, Zuordnung und explizitem „In Batch-CAN“. Weitere Dateien können hinzugefügt werden; eingereihte Filme sind markiert, doppeltes Einreihen ist gesperrt. Verlassen schließt nur die Vorbereitung und lässt erteilte Schnittaufträge weiterlaufen.
- Keine synthetischen Aufträge, Auftrags-IDs oder künstlichen Fehler für fehlende Cutlists, aufgehobene Auswahl, AVI- und R-Group-Quellen oder unvollständige Vorbereitung. Grund jeweils in der Auto-Batch-Tabelle. Erneute Auswahl/Suche bei nicht ausgeschlossenen Quellen möglich. Erforderliche A6-/B3-Entscheidungen werden nicht automatisch übergangen; bei nicht fertig vorbereitbarem Schnittplan manuelles CAN-Verfahren verwenden.
- Tatsächlich erteilte Aufträge mit technischen Fehlern, Zielkonflikten oder offener Entscheidung bleiben reguläre Batch-Aufträge. Statusfarben (rot bei Fehlern, orange bei Entscheidungen, grün bei persönlicher Freigabe) unverändert. Kein Eingriff in Schnittmotoren, Originalschutz, Cutlist-Historie, persönliche Freigabe, Bewertung oder Upload.
- Batch-Fenster bleibt verborgen, bis ausdrücklich geöffnet. Hauptfenster behält den statischen roten Warnhinweis. Automatisches Starten und Weiterarbeiten über dieselbe Warteschlange.

## Automatisierte Nachweise

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen.
- Gezielt D1/Fenstergeometrie: 28/28 bestanden. Im ersten Lauf 27/28, da der neu hinzugefügte Dropdown-Test den WPF-Dialog nicht geladen hatte; nach Korrektur des Testaufbaus mit tatsächlich geladenem Dialog grün.
- Gezielte Regression: 846/846 bestanden (760 App, 80 Cutlists, 6 Core), 0 Fehler, 0 übersprungen. D1-Tests darin enthalten, nicht doppelt gezählt.
- Warteschlangen-/WPF-Tests mit simulierten Schnittaufträgen, temporären Dateien und Settings; keine Realserver-Übertragungen und keine erneute Realfilmserie. Vollständige Release-Regression und NuGet-Sicherheitsabgleich bleiben der späteren Release-Vorbereitung vorbehalten.

## Persönliche Nachprüfung – noch offen

1. Motor-Dropdown: vorhandene Wahl prüfen, ändern und nach Neustart wieder öffnen. Abbrechen darf keine neue Wahl übernehmen.
2. Zwei zulässige MP4-Filme gleichzeitig auswählen, eine Cutlist auswählen, „In Batch-CAN“ klicken. Tabelle bleibt offen; beim ersten Schnitt zweiten Film wählen. Weiteren Film hinzufügen und eingereihten Film nicht erneut einreihen. Auf „Auto-Batch-CAN verlassen“ klicken: laufende Schnitte gehen weiter. Batch nur bewusst öffnen.
3. R-Group, AVI, eine Aufnahme ohne passende Cutlist und aufgehobene Cutlist-Auswahl: Status mit Begründung; keine künstlichen Batch-Aufträge. Bei aufgehobener Auswahl erneut auswählen.
4. Normale Schnittaufträge: soweit im Praxislauf vorkommend korrekte rote Fehler/ orange Entscheidungen und grüne persönliche Freigabe. Keine automatische Freigabe, Bewertung oder Upload; bereits bekannte Historie weiterhin korrekt. Hauptfenster bleibt ruhig.

Portable: artifacts/prueffassung-2.0.0-build79-d1-nachkorrektur/Portable/CutAssistantNext.App.exe.

Keine Installation, keine Veröffentlichung, kein Merge nach main. Build 77 bleibt unverändert.
