# Cut Assistant Next 2.0 – Gemeinsame Speicherung der Fenstergeometrie

**Umsetzungs- und Prüfbericht vom 28.11.2026**

## Umsetzung

Alle **27 größenveränderbaren Fenster** aus der Bestandsaufnahme verwenden die gemeinsame Geometriespeicherung. Dazu gehören das Hauptfenster, die Einstellungsdialoge einschließlich **Schnittanwendung**, Batch-CAN, der Kontrollplayer und Spotlight-CAN im CAN-Host. Der Script-CAN-Katalog hat getrennte Kennungen für Auswahl und Verwaltung. Damit gibt es **28 eigenständig gespeicherte Fensterrollen**. Die vier im Untersuchungsbericht begründeten Dialoge mit fester Größe behalten ihre Layoutvorgabe. [Bestandsaufnahme aus Build 71](FENSTERGEOMETRIE-BUILD71-UNTERSUCHUNGSBERICHT-20261128.md)

- Der Fensterkatalog ordnet jeder Rolle eine stabile Kennung zu. CAN-eigene Fenster erhalten die Anbindung über `GeometryWindow`. Die Integration von Spotlight-CAN bindet dessen Fenster im Host an dieselbe Komponente an. Ein Architekturtest gleicht die registrierten Rollen und begründeten Ausnahmen mit den Fensterklassen ab.
- CAN speichert die normalen Rückkehrmaße, die Position und den letzten Normal- oder Maximiertzustand. Die Speicherung greift bei einem bestätigten Schließen, beim bewussten Ausblenden von Batch-CAN und beim regulären Beenden. Ein abgebrochener Schließversuch schreibt keine Datei. Der Prüfpfad für vom Owner mitgeschlossene Fenster sichert die zuletzt erfasste Geometrie.
- CAN validiert gespeicherte und wieder angezeigte Fenster gegen die Arbeitsflächen. Eine fehlende Anzeige führt zu einer erreichbaren Ersatzposition. Solange der Nutzer diese Geometrie nicht verändert, bleibt die ursprüngliche Wahl gespeichert. Monitorbezug und Skalierung dienen zur Wiederherstellung relativer Position und logischer Größe. Die EXE deklariert `PerMonitorV2`.
- Die neun bestehenden Dateipfade im Windows-Benutzerprofil bleiben gültig. Die gemeinsame Speicherung liest sowohl ältere Dateien mit WPF-Größenwerten als auch solche mit Positions- und DPI-Werten. Lautstärke, Sekundenstufe und Skripteditor-Trenner bleiben erhalten. Einstellungsdateien werden erst nach vollständigem Schreiben der temporären Datei ersetzt.
- Die Platzierung verwendet die Win32-Flags für eine Positionsänderung ohne Aktivierung oder Z-Reihenfolgeänderung. Die bereits abgenommenen Aktivierungspfade in Batch-CAN und Kontrollplayer liegen weiterhin im jeweiligen Fensterablauf.

## Prüfergebnisse

| Prüfumfang | Ergebnis |
| --- | --- |
| Release-Build der vollständigen CAN-Lösung | 0 Warnungen, 0 Fehler |
| Gezielte Geometrie-, Layout-, Batch- und Fokustests | 121 von 121 bestanden |
| Vollständige CAN-Suite | 2.417 von 2.421 bestanden. Dieselben vier ACL-Tests wie im archivierten Build-71-Lauf fehlgeschlagen. |
| Archivierter Paketstand 2.0.0.71 | Alle 51 Datei-SHA-256-Prüfsummen bestätigt |

Der gezielte Lauf umfasst **Speichern**, **Abbrechen** und Schließen für den Dialog **Schnittanwendung**, voneinander unabhängige Geometrien für Skriptauswahl und -verwaltung, Maximieren und Minimieren, abgebrochene Schließvorgänge, das Schließen eines Owners, echtes Ausblenden und Wiederanzeigen sowie simulierte Arbeitsflächen und DPI-Wechsel. Die übernommenen Fokusprüfungen decken den Batch-Abschluss und den Kontrollplayer ab.

Eine separate WPF-Probe öffnete die echten CAN-Fenster in zwei unabhängigen Windows-Prozessen mit einem isolierten Geometrieprofil. Beide Prozesse meldeten `PerMonitorV2`. Der erste Prozess übernahm die alte Hauptfenstergröße von **940 × 740**. Anschließend stellte der zweite Prozess das Hauptfenster auf Bildschirm 1 mit **1.100 × 822** bei **85, 59** und **Schnittanwendung** auf Bildschirm 2 mit **849 × 663** bei **2.057, 109** wieder her. Lautstärke **37,5** und Sekundenstufe **5 s** blieben beim Speichern und Wiederöffnen erhalten. Eine weitere Zweiprozessprobe schloss **Schnittanwendung** minimiert nach vorheriger Maximierung. Der zweite Prozess öffnete den Dialog maximiert auf Bildschirm 2 und stellte danach die gemessenen Normalgrenzen wieder her.

Im Gesamtlauf betrifft der identische ACL-Befund die Tests für das automatische Speichern von Cutlists, die Prüfung eines Ausgabeverzeichnisses, tatsächliche Schreibrechte für den Arbeitsordner sowie die Erkennung fehlender Leseberechtigung. Die vier Fälle sind nach Testnamen mit Build 71 abgeglichen.

## Dokumentation und persönliche Abnahme

Die Entwicklungsregel in `AGENTS.md`, die Architekturdokumentation und das Benutzerhandbuch sind im CAN-2.0-Arbeitsstand aktualisiert. Die persönliche Windows-11-Abnahme mit zwei real unterschiedlich skalierten Monitoren und einem regulären Installationsupgrade steht aus. Die native Probe erfasste zwei Anzeigen mit jeweils 100 %. Die unterschiedlichen DPI-Werte und der Displayverlust sind durch automatisierte Tests mit simulierten Arbeitsflächen abgedeckt.

| Nachweis | Datei |
| --- | --- |
| Architektur | [ARCHITECTURE.md](ARCHITECTURE.md) |
| Benutzerhandbuch | [NUTZERANLEITUNG.md](NUTZERANLEITUNG.md) |
| Entwicklungsregel | [AGENTS.md](../AGENTS.md) |
| Gezielter Testlauf | [Fenstergeometrie.trx im QA-Nachweisarchiv](../QA-NACHWEISE.zip) |
| WPF-Probe nach Neustart und Maximierung | [Neustartprotokoll im QA-Nachweisarchiv](../QA-NACHWEISE.zip) |

