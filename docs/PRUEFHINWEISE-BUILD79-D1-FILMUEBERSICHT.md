# CAN 2.0 – Build 79 – D1: Verfeinerte Filmübersicht

Stand: 31.12.2026. Branch: can/build79-cluster-a-batch. Grundlage: 7a99454f589bdb559120a46e84760318388383fe.

## Ausgangslage

Die bisherige automatische Schnittverarbeitung wurde persönlich als sehr gut bestätigt. Der erste D1-Praxistest (drei automatische Filmschnitte, Bewertungs-/Uploadhistorie erkannt, persönliche Freigabe weiterhin notwendig, R-Group ausgeschlossen) bleibt im bisherigen Umfang dokumentiert. Die neue Filmübersicht ist noch nicht persönlich abgenommen.

## Verfeinerter Bedienablauf

- „Auto-Batch-CAN“ öffnet direkt die Filmübersicht des eingestellten Quellordners (Einstellungen → Standardordner). Keine separate Dateiauswahl, kein Ordnerwechsel- oder manuelles Aktualisieren-Bedienelement.
- Der Quellordner wird außerhalb des UI-Threads alle zwei Sekunden gelesen (direkte Videodateien, bekannte Dateiendungen, nicht rekursiv). Bei fehlendem oder nicht erreichbarem Quellordner erscheint ein Hinweis, vorhandene Einträge bleiben bei vorübergehendem Fehler erhalten und die Cutlist-Zuordnung ist bis zur Wiederverfügbarkeit gesperrt. Neu entdeckte Filme lösen keine Suche und keinen Auftrag aus. Bestehende Zeilen werden nicht neu aufgebaut; aktuelle Auswahl bleibt erhalten, solange die Datei vorhanden ist.
- Film markieren und „Cutlist auswählen …“ anklicken oder Film doppelklicken. Der bekannte Cutlist-Auswahldialog zeigt lokale und Server-Treffer mit Favoritenkennzeichnung. „In Batch-CAN“ ist die ausdrückliche Auftragserteilung; „Abbrechen“ bzw. Schließen sendet keinen Auftrag. Keine permanent eingebettete Cutlist-Treffertabelle.
- Oben vorhandener roter BatchRunBanner (gemessener Fortschritt des aktuellen Schritts oder unbestimmter Fortschritt, Motor und laufender Auftrag) und kompakte Liste wartender Aufträge. Daten stammen aus der vorhandenen BatchCutWindow-Warteschlange und ihren Statusänderungen. Die Hauptfenster-Warnanzeige bleibt SummaryOnly und unverändert. Kein zweiter Schnittmotor, keine zweite Warteschlange.
- R-Group/AVI sofort als nicht unterstützt kennzeichnen; fehlende Cutlists nach bewusster Suche und abgebrochene Auswahl nur in der Filmübersicht melden, erneute Auswahl möglich. Nicht vorbereitete Schnittpläne bleiben außerhalb der Warteschlange. Tatsächliche Batch-Aufträge mit offenen Entscheidungen/Fehlern/Freigaben werden aus dessen Status mit denselben Farben abgebildet. Eingereihte Filme sind gegen Doppeleinreihen geschützt.
- Das Verlassen der Filmübersicht beendet nur die Auftragsvorbereitung; laufende und bereits wartende Schnittaufträge bleiben in der Batch-Infrastruktur. Kein automatisches Öffnen von Batch-CAN. Persönliche Prüfung, Freigabe, Upload, Bewertung und Schutzmechanismen bleiben unverändert.

## Technische Nachweise

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen.
- Gezielter D1-/Fenster-Testlauf: 30/30 bestanden. Enthält automatisches Ergänzen einer neuen Datei bei laufendem Schnitt, Erhalt von Zeilenidentität und Auswahl, keine Suche/Einreihung allein durch Auflisten oder Auswahl, bekannten Auswahldialog mit In-Batch-CAN-Bestätigung, Anzeige gemessenen Fortschritts und wartender Aufträge, Duplikatschutz, Abbruch, nicht erreichbaren Quellordner, R-Group/AVI, fehlende Cutlist und erneute Auswahl, tatsächliche Zustands-/Farbübernahme, Weiterlaufen nach Schließen sowie Motorwahl und Fenstergeometrie.
- Gezielte Regression: 848/848 bestanden (762 App, 80 Cutlists, 6 Core), 0 Fehler, 0 übersprungen; die 30 gezielten Tests sind darin bereits enthalten. Vorlauf: 29/29 bestanden, danach ergänzter Zustands-/Freigabetest. Beim ersten Kompilieren fehlten zwei Namespaces; korrigiert, abschließender Build sauber.
- Tests verwenden temporäre Testdateien, simulierte Schnittmotoren und WPF-Dialoge. Keine erneute Realfilmserie, keine Realserver-Uploads, keine vollständige Release-Regression und kein erneuter NuGet-Sicherheitsabgleich.

## Persönliche Nachprüfung – offen

1. Auto-Batch-CAN öffnen: Quellordner unmittelbar sichtbar, kein Dateiauswahldialog. Neue geeignete Videodatei in den eingestellten Quellordner hinzufügen; erscheint automatisch, vorhandene Auswahl bleibt. Ohne Cutlist-Zuordnung kein Schnitt.
2. Film auswählen / doppelklicken: bekannter Dialog mit Favoriten; „In Batch-CAN“ startet den Auftrag bei freiem Motor. Dialog schließen und zweiten Film vorbereiten; Filmtabelle bleibt sichtbar, Doppeleinreihen nicht möglich.
3. Oberer Bereich zeigt laufenden Auftrag, Motor, roten Fortschrittsbalken und wartende Aufträge. Hauptfenster bleibt mit statischem Warnhinweis ruhig. „Auto-Batch-CAN verlassen“: Schnitt und Warteschlange laufen weiter; beim erneuten Öffnen werden tatsächliche Zustände angezeigt.
4. AVI und R-Group sofort gekennzeichnet; Film ohne Cutlist und Abbrechen des Auswahldialogs ergeben keinen Batch-Auftrag. Abbrechen erlaubt erneute Auswahl. Persönliche Freigabe und bekannte Farben, Historie, Bewertung/Upload weiterhin wie bisher, soweit diese normalen Praxisfälle auftreten.

Portable: artifacts/prueffassung-2.0.0-build79-d1-filmuebersicht/Portable/CutAssistantNext.App.exe.

Alle drei Schnittmotoren unverändert. Keine Installation, kein Merge nach main, kein Push, keine Veröffentlichung; Build 77 bleibt unverändert.

Nachtrag 31.12.2026: Die dauerhaft geöffnete Filmübersicht und der bisherige Arbeitsablauf wurden vom Anwender positiv bestätigt. Der anschließende [D1/C4-Feinschliff](PRUEFHINWEISE-BUILD79-D1-C4-FEINSCHLIFF.md) ersetzt die ausführliche Fortschrittsanzeige durch die statische Warnzeile und ergänzt den Dateifilter, die Datumsspalte und die erweiterte Cutlist-Bearbeitung. Persönliche Nachprüfung dieser Änderungen offen.

Abschlussnachtrag: D1/C4-Feinschliff im Rahmen der abschließenden persönlichen Funktionsprüfung 31.12.2026 mit 6/6 bestätigt. Historische Zwischenstände bleiben unverändert dokumentiert. [Release-Prüfbericht](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md).
