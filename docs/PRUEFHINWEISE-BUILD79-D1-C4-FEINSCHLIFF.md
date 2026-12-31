# CAN 2.0 – Build 79 – Gemeinsamer Feinschliff D1 und C4

Stand: 31.12.2026. Branch: `can/build79-cluster-a-batch`. Ausgangscommit: `7521c866d7d5eefb54bf5ea5a8bbd8f45456c5f8`.

## Persönliche Ausgangslage

Die dauerhaft geöffnete Filmübersicht entspricht laut Praxismeldung des Anwenders dem gewünschten Arbeitsablauf; die übrigen Funktionen arbeiten wie gewünscht. Die frühere D1-Praxis (drei automatische Schnitte, korrekte Bewertung-/Uploadhistorie, persönliche Freigabe und R-Group-Ausschluss) bleibt dokumentiert. Die letzte C4-Praxis bestätigte die redaktionelle Bearbeitung im Hauptfenster und in Batch-CAN. Neu aufgefallen: Bei Änderung der Schnittgrenzen sprang die Aktion auf „Cutlist erzeugen“. Die kombinierten Nachkorrekturen sind noch persönlich zu prüfen; keine pauschale Abnahme nicht einzeln bestätigter Sonderfälle.

## D1 – Filmübersicht

- Ausschließlich direkte MP4- und AVI-Dateien aus dem eingestellten Quellordner, unabhängig von der Groß-/Kleinschreibung der Endung. Keine MKV-/WebM-Dateien. Die AVI-/R-Group-Hinweise und die manuelle Verarbeitung bleiben erhalten.
- Spalten: Film | Zuletzt geändert | Zugeordnete Cutlist | Status / Hinweis. Datum aus dem tatsächlichen Dateiänderungszeitpunkt, lokal formatiert als TT.MM.JJJJ. Die Sortierung verwendet den vollständigen chronologischen UTC-Zeitwert, standardmäßig absteigend. Spaltenköpfe erlauben eine individuelle Sortierung.
- Die automatische Aktualisierung ergänzt, entfernt und aktualisiert ausschließlich die betroffenen Zeilen. Die aktuelle Sortierung, bestehende Zeilenobjekte und Auswahl bleiben erhalten; beim Scrollen abseits des Tabellenanfangs wird nach Möglichkeit der bisher sichtbare erste Film beibehalten. Oben bleiben neue Filme unmittelbar sichtbar.
- Während eines Schnitts erscheint dasselbe statische rote Warnbanner wie im Hauptfenster: **BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!**. Die wartenden Aufträge bleiben sichtbar; Detailfortschritt ausschließlich in Batch-CAN. Fortschrittsänderungen lösen keine Banneranimation und keine fortlaufenden Prozentänderungen in der Filmtabelle aus.

## C4 – Eigene Cutlists mit korrigierten Schnittgrenzen

- „Cutlist bearbeiten“ bleibt bei einer geladenen eigenen, genau passenden Cutlist auch nach Verschieben, Hinzufügen oder Löschen von Schnittbereichen erhalten. Unvollständige Schnittmarkierungen bleiben vom Speichern ausgeschlossen. Fremde/alternative Vorlagen und Filme ohne Cutlist bleiben bei „Cutlist erzeugen“.
- Bei lokalen Dateien bleiben der vorhandene Herkunfts-/Eigentumsnachweis bzw. die bestehende Altdateiregel (passender Autor im eigenen Cutlist-Verzeichnis), der Größen-/Aufnahmeabgleich und der Schutzpfad maßgeblich. Eine Server-Cutlist ohne lokale Kopie ist nur bei konkretem CAN-Eigentumsnachweis und exakter Aufnahmezuordnung bearbeitbar; eine bloße Namensgleichheit eines Server-Autors genügt nicht. Der bestätigte Server-Eintrag wird als vorhandene Veröffentlichung dieser Fassung erfasst, nicht als neuer Upload.
- Der bekannte Dialog mit allen vorhandenen Angaben und Schnellbausteinen bleibt erhalten. Die ursprüngliche INI-Datei wird gezielt geändert: Allgemeine, redaktionelle und sonstige Abschnitte einschließlich unbekannter Angaben bleiben erhalten. Bei korrigierten Bereichen werden die Abschnittszahl und Sekundenwerte neu geschrieben; unveränderte Bereiche bleiben erhalten, eindeutig zugeordnete bereichsspezifische Zusatzangaben werden übernommen. Veraltete Framefelder geänderter Bereiche werden nicht mitgeschleppt. Daten, die ausschließlich zu einem tatsächlich gelöschten Schnittbereich gehören, entfallen mit diesem Bereich.
- Redaktionelle Änderungen lassen die persönliche Freigabe des zugehörigen Films bestehen. Korrigierte Schnittgrenzen sind ein neuer Schnittstand. Eine frühere Filmfreigabe gilt weiterhin nur für das frühere Ergebnis; das neue Ergebnis benötigt eine eigene persönliche Prüfung. Der ersetzte lokale Cutlist-Pfad kann nicht mehr als Bearbeitungs-/Uploadgrundlage für das alte Ergebnis dienen. Bereits erfolgte Uploads bleiben historisch nachgewiesen; die neue Fassung ist nicht automatisch hochgeladen.
- Die bewusst ausgelöste Speicherung ändert keine Filmdatei und sendet nichts zum Server. Bei geänderten Grenzen einer vorhandenen lokalen Cutlist bleibt die ausdrückliche Überschreibentscheidung erhalten. Server-Fassungen werden lokal gespeichert: eine byteidentische eigene lokale Kopie darf bearbeitet werden, ein abweichender belegter Zielpfad nicht; dafür steht der vorhandene Speichern-unter-Ablauf zur Verfügung. Unveränderte Vorlagen und zwischenzeitlich geänderte Dateien werden nicht unbemerkt ersetzt. Abbrechen schreibt keine Cutlist.
- Die serverseitige Aktualisierung derselben Cutlist-ID bleibt nicht nachgewiesen. Keine neuen Update-/Löschaufrufe und keine automatische Veröffentlichung.

## Technische Prüfung

Gezielte Release-Regression: 856/856 bestanden (770 App, 80 Cutlists, 6 Core), 0 Fehler, 0 übersprungene Tests. Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen. Der App-Lauf enthält neue Prüfungen zu Dateifilter, echten Änderungsdaten und Sortierwechsel, Auswahl/Scrollanker, statischem Banner, eigener/fremder lokaler und Server-Cutlist, Metadatenerhalt, Uploadversionsschutz, Abbruch/Dateikollision und der Bindung der Freigabe an den tatsächlichen Batch-Schnitt.

Vorlauf D1: Ein neuer UI-Test konnte das Sortieren zunächst nicht über das Automation-Pattern auslösen; anschließend wird der echte WPF-Spaltenkopf-Klick aufgerufen und die Prüfung bestand. Vorlauf C4: Ein Nullable-Kompilierfehler wurde korrigiert; vier neue Labeltests verwendeten fälschlich eine Dauer statt des Endpunkts beim Erzeugen ihrer Test-Schnittbereiche (168/172 bestanden). Nach Korrektur der Testdaten und ergänztem Server-Veröffentlichungsnachweis sind die abschließenden gezielten Läufe maßgeblich. Alle Vorläufe mit TRX bleiben im Nachweisordner der Prüffassung erhalten.

Tests verwenden temporäre Dateien, WPF-Dialoge und simulierte Schnittmotoren/Server. Keine neue Realfilmserie, keine echte Serverübertragung, kein erneuter NuGet-Sicherheitsabgleich (lokal ohne Restore, Audit deaktiviert) und keine vollständige Release-Regression. Diese sind von der persönlichen Nachprüfung bzw. der späteren Release-Vorbereitung zu unterscheiden.

## Kompakte persönliche Nachprüfung – offen

1. Auto-Batch öffnen: nur MP4/AVI sichtbar, R-Group und AVI weiterhin Hinweis auf manuellen Schnitt. Stichprobenartig das Änderungsdatum mit Explorer vergleichen. Neueste Dateien zuerst; Datums- und andere Spaltenköpfe ausprobieren.
2. Einen Film markieren, eine neue MP4-Datei im Quellordner ergänzen: Auswahl, Sortierung und bei gescrollter Liste möglichst der sichtbare Bereich bleiben erhalten. Kein Auftrag allein durch Erscheinen.
3. Einen Film einreihen und einen weiteren vorbereiten: beide Fenster zeigen ausschließlich den ruhigen Warnhinweis; wartende Filme sichtbar, Detailfortschritt in Batch-CAN. Nach Ende erlischt das Banner. Auto-Batch verlassen beendet den Schnitt nicht.
4. Eigene passende lokale Cutlist laden, eine Grenze verschieben, einen Bereich hinzufügen oder löschen: Schaltfläche bleibt „Cutlist bearbeiten“, Originalangaben sind vorausgefüllt. Abbrechen erhält die zuvor gespeicherte Datei; anschließend bewusst speichern und erneut laden.
5. Nachweislich eigene Server-Cutlist öffnen: gleiche Bearbeitungsaktion; bei fehlender lokaler Kopie bewusst lokal speichern. Fremde/alternative Cutlist bleibt „Cutlist erzeugen“. Eine bereits vorhandene abweichende Datei bleibt geschützt.
6. Redaktionelle Änderung eines freigegebenen Films ohne neuen Schnitt; danach eine Schnittkorrektur als neuen Schnitt erzeugen und persönlich prüfen. Alter Film bleibt erhalten, neuer Schnittstand wird nicht automatisch freigegeben oder als hochgeladen behandelt. Kein tatsächlicher Upload nötig, wenn kein freiwilliger Upload beabsichtigt ist.

Portable: `artifacts/prueffassung-2.0.0-build79-d1-feinschliff/Portable/CutAssistantNext.App.exe`.

Keine Änderungen an den drei Schnittmotoren; keine Installation, kein Merge nach main, kein Push, keine Veröffentlichung. Build 77 und frühere Prüffassungen bleiben unverändert. C2, C5, LosslessCut und weitere Merkliste-Punkte bleiben zurückgestellt.

Nachtrag 31.12.2026: Die lokale C4-Bearbeitung einschließlich Schnittkorrektur, Metadatenerhalt und erneutem Realfilmschnitt „Liftoff – Mit dir zum Mars“ ist persönlich bestätigt. Die Filmtabelle entspricht im dokumentierten Umfang dem gewünschten D1-Ablauf. Ein letzter Server-C4-Fehler wurde festgestellt und gezielt korrigiert: [Server-Nachkorrektur](PRUEFHINWEISE-BUILD79-C4-SERVER.md). Die neue Fassung erlaubt auch die belegte äquivalente eigene lokale Kopie, nicht nur byteidentische Kopien; unabhängig geänderte oder fremde Ziel-Dateien bleiben geschützt. Persönliche Server-Nachprüfung am 31.12.2026 mit 4/4 bestätigten Prüfpunkten bestanden. C4 abgeschlossen.

Abschlussnachtrag 31.12.2026: Der Anwender bestätigte die abschließende persönliche Funktionsprüfung mit 6/6 bestandenen Prüfpunkten sowie die letzte C4-Server-Nachkorrektur (separat 4/4). D1/C4 funktional abgeschlossen. Keine zusätzlichen nicht ausdrücklich berichteten Detailvarianten als separat persönlich bestanden gewertet. [Release-Vorbereitung](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md).
