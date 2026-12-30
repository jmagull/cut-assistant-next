# Build 79 – C1/C3 – Prüf- und Abnahmenachweis (30.12.2026)

**Historischer Nachweis der ersten C1/C3-Fassung.** Die Beschreibung der früheren Platzhalter und nur autorbezogenen Farbmarkierung ist durch die [C3-Nachkorrektur](PRUEFHINWEISE-BUILD79-C3-REIHENFOLGE.md) ersetzt. Die persönliche C3-Abnahme der neuen Prüffassung wurde am 30.12.2026 mit 6/6 bestandenen Prüfpunkten abgeschlossen; siehe [Abschlussnachweis](ABNAHMESTAND-BUILD79-C3-ABSCHLUSS-20261230.md). Die frühere Prüfliste bleibt als historischer Plan erhalten, nicht als offene C3-Aufgabe.

Ausgangsbasis: d2cbdae21cd136ab28c299ead7675a52d98b38bc, abgeschlossener Cluster B. A1–A7 und Cluster B bleiben im bereits dokumentierten Umfang persönlich abgenommen.

## Technische Prüfung

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen (kein Restore, NuGetAudit=false, keine Paketupdates).
- Erste gezielte C3-Prüfung: 18/18 bestanden; diese Fälle sind Bestandteil der nachfolgenden Regression und werden nicht nochmals addiert.
- Gezielte Regression: **706/706 bestanden** (695 App, 5 Cutlists, 6 Core), 0 Fehler, 0 übersprungen. Einschließlich bisheriger Cutlist-/Batch-/Layout- und Cluster-A/B-Schutztests. TRX im Nachweise-Ordner.
- Ältere JSON-Profile: fünf angepasste Texte und sechster Standard/individueller/leerer Text; bei Speichern kanonische unbeschränkte Liste, expliziter Nullwert verhindert Wiederauftauchen des alten sechsten Texts. 17 Bausteine, vollständige Entfernung, Reihenfolge, Autor-/A6-Werte und Favoriten ohne Platzhalter/Duplikate im Roundtrip. Echte WPF-Plus-/Minus-Aktionen, 11 Bausteine im schmalen Dialog mit Zeilenumbruch, Kommentarübernahme und vertikalem Scrollen. Beide Ergebnisquellen mit gemischter Groß-/Kleinschreibung, grün/fett, unveränderter Gruppierung, Sortierung und ohne Vorauswahl.
- C1: neue Namen aus der Datei 2.0.0.79, Zukunftsbeispiel 3.12.4.105, unvollständige Versionskennung abgewiesen. Inno-Namenskonvention geprüft; synthetischer lokaler Veröffentlichungsplan mit gültigen Prüfsummen akzeptiert, falsche Herkunftsnamen und geänderte Bytes abgewiesen. Kein GitHub-Aufruf. Die reguläre Paketierung setzt die aus der EXE verifizierte Version ein, führt die Dateinamen in Herkunftsmanifest/Prüfsummen und prüft die Setup-Dateiversion. Kein finaler Setup-Build oder Setup-Test in diesem Arbeitspaket; Inno-Compiler nicht an den geprüften Standardpfaden verfügbar. Finale Paketierung und vollständige Regression bleiben offen.

## Historischer Prüfplan der ersten C1/C3-Fassung

1. Einstellungen → Cutlists: bisherige Schnellbausteine und sonstige Werte kontrollieren. Graue Beispiele Yoda/LukeSkywalker/ObiWan dürfen nicht gespeichert sein. Mehrere Favoriten hinzufügen, einen Eintrag löschen, einen Namen doppelt (andere Groß-/Kleinschreibung) sowie ein leeres Feld anlegen und speichern.
2. CAN neu starten. Favoriten und Schnellbausteine müssen erhalten bleiben, keine Duplikate oder Beispiele. Eine weitere Änderung mit Abbrechen verwerfen.
3. Film mit Server- und lokalen Cutlists suchen: Favoriten grün/fett (auch bei abweichender Schreibung), alle übrigen Ergebnisse, Reihenfolge und Vorlagen-/Formatkennzeichnung unverändert; nichts automatisch gewählt.
4. Über + mehr als sechs Bausteine hinzufügen, einen entfernen und speichern. Cutlist erzeugen öffnen, Fensterbreite ändern; prüfen, dass Zeilen umbrechen, keine horizontale Scrollleiste erscheint, übrige Inhalte und Schaltflächen erreichbar bleiben und ein Klick den Baustein in den Kommentar übernimmt.
5. C1: Namenskonvention und Programmdateiversion 2.0.0.79 bestätigen. Die abschließende echte Setup-/ZIP-Paketierung und deren Integritätsabnahme erfolgt erst mit Release-Freigabe.

C4 bleibt separat offen; C5 wartet auf weitere Praxisfälle. Keine Änderung der drei Schnittmotoren, keine Änderung an Build 77, keine Installation, kein Merge nach main und keine Veröffentlichung. Keine persönliche Prüfung als bestanden vorweggenommen.

## Portable- und Paketnachweis

- Portable-Programmdatei: artifacts/prueffassung-2.0.0-build79-c1-c3/Portable/CutAssistantNext.App.exe, Dateiversion 2.0.0.79.
- Vorgänger-Portable: 681/681 SHA-256 bestätigt. 106/106 Motor-Dateien, drei CAN-Bibliotheken und vier libmpv-Bibliotheken byteidentisch. Kein fehlender Vorgängerbestand. Neue Portable: 686 Dateien.
- C1 ergänzt die veraltete reine Paketierungsprüfung für den unverändert vorhandenen Motor 0.1.7: Versions-, Herkunfts- und Quellarchiv-/EXE-Hashprüfung bleiben streng, zusätzlich Snapshot-Herkunft gegen Motorprovenienz. Voraussetzungstext stimmt wieder mit tatsächlichem Paketstand überein. Vier PowerShell-Skripte syntaktisch ohne Fehler; Motorprovenienz, bestehende EXE und Quellarchiv geprüft.
- Versioniertes Portable-ZIP nur als separate Prüffassung vorgesehen; keine finale Release-Paketierung. Setup-Dateiname durch Namensvertrag und lokale Planprüfung nachgewiesen; tatsächlicher Setup-Build bleibt offen. Synthetische C1-Testdateien unter Nachweise/C1-synthetic-plan sind ausschließlich Testattrappen und keine ausführbaren Release-Dateien.
