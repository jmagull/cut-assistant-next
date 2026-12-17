# Cut Assistant Next 2.0 – Build 74, Cluster D

Stand 05.12.2026. Grundlage ist der persönlich abgenommene Entwicklungsstand mit Cluster A bis C. Cluster D betrifft Bedienung und Anzeige im Hauptfenster sowie die Danksagung.

| Arbeitspaket | Umsetzung | Maßgebliche Dateien |
| --- | --- | --- |
| D1 | **Batch-CAN** neben **Namensmaske** in Standard, Power-User 1 und Power-User 2. Das Schaltflächenpaar nutzt denselben Aufruf wie das Menü und dieselbe Batch-Sitzung. | `MainWindow.xaml`, `MainWindow.CutToolsLayout.cs` |
| D2 | **Umschalt+B** als änderbares Kürzel. Bestehende Bindungen haben beim Laden der Einstellungen Vorrang. Der Tooltip zeigt die aktive Belegung. Das Fenster lässt sich auch ohne Aufnahme öffnen. | `PlaybackShortcuts.cs`, `MainWindow.xaml.cs`, `MainWindow.SecondsJump.cs` |
| D3 | **Geschnitten** zeigt geschätzte Position und Gesamtdauer. Berechnungsbasis sind Originalposition und abgeschlossene Bereiche des aktuellen Plans. | `CutPlanViewModel.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs` |
| D4 | Eigenständige Abschnitte zu otr/otr-can und Spotlight-CAN im umbruchfähigen, scrollbar dargestellten Credits-Fenster. README und schriftliche Danksagung nennen beide Beiträge. | `CreditsDialog.xaml`, `README.md`, `docs/DANKSAGUNG.md` |
| D5 | Kleine, graue Build-Anzeige neben dem Produktnamen. Der Wert stammt aus der .NET-Dateiversion der ausgeführten App-Assembly und ist für Setup, Portable und Prüffassung derselbe Mechanismus. | `ApplicationVersion.cs`, `MainWindow.xaml` |

Die Berechnung verwendet die exakten Intervalle des Editors. Beispielsweise liegt Originalposition 00:00:20.000 nach einer roten Markierung von Sekunde 10 bis 15 bei 00:00:15.000 im geplanten Ergebnis. Im grünen Modus zählt nur die Länge bereits erreichter Behaltebereiche. Innerhalb eines weggeschnittenen Bereichs bleibt die projizierte Position konstant. Technisch bedingte Abweichungen des erzeugten Films bleiben Gegenstand der Schnittprüfung.

## Herkunft und Lizenzen

- Michael Picht (mipi) ist als ursprünglicher Autor der übernommenen Schnittquellen in den mitgelieferten otr-can-Herkunftsunterlagen ausgewiesen. Der veröffentlichte Original-Changelog nennt otr 0.12.0 und den Wechsel auf MPL-2.0. Das Ziel des Codeberg-Links stimmt mit der mitgelieferten Herkunftsdokumentation und dem Original-Changelog überein. Die direkte Erreichbarkeit von Codeberg ließ sich in dieser Umgebung nicht bestätigen. Die mitgelieferten Lizenztexte und komponentenspezifischen Hinweise gelten weiterhin. [Originalprojekt](https://codeberg.org/mipi/otr) · [Original-Changelog](https://docs.rs/crate/otr/latest/source/CHANGELOG.md) · [otr-utils](https://codeberg.org/mipi/otr-utils)
- Die ursprüngliche Idee und den AutoIt-Cutfinder von Martin belegen das historische Komponenten-README in `external/spotlight-can` und die CAN-Integrationsdokumentation. Letztere dokumentiert die eigenständige C#-Implementierung und die Herkunft ihrer Bedienidee. Martins Originalquellen und Bildressourcen wurden laut diesen Unterlagen nicht übernommen. Ein öffentlicher Primärverweis und eine belastbare öffentliche Lizenzangabe für den ursprünglichen AutoIt-Code liegen für diesen Bericht nicht vor. [Integrationsdokumentation](docs/SPOTLIGHT-INTEGRATION-20261104.md)

## Persönliche Abnahme

1. CAN aus dem Ordner der Prüffassung starten. In der Kopfzeile **Cut Assistant Next · 2.0** und **Build 74** prüfen.
2. Ohne Aufnahme nacheinander den Button neben **Namensmaske**, das Menü **Werkzeuge → Batch-CAN** und **Umschalt+B** aufrufen. Nach dem Ausblenden soll sich dieselbe Sitzung wieder öffnen. In den Einstellungen ein anderes Kürzel wählen und den Tooltip am Button kontrollieren.
3. Standard, Power-User 1 und Power-User 2 bei ausreichender Fensterbreite prüfen. Das Paar soll lesbar und erreichbar sein. Anschließend die Fensterbreite und auf einem zweiten Bildschirm gegebenenfalls die Skalierung wechseln.
4. Eine Aufnahme öffnen. Rote Schnitte setzen, davor, innerhalb und danach navigieren und die Schätzung neben der separaten Originalposition kontrollieren. Zum grünen Modus wechseln und einen Behaltebereich sowie ein unmarkiertes Stück kontrollieren. Einen Bereich korrigieren oder löschen und die sofortige Aktualisierung prüfen.
5. Über **Credits** das Fenster **Credits und Dank** öffnen. Bei kleiner Fenstergröße bis zu den beiden neuen Abschnitten und bis zum Ende scrollen. Den Link zum Originalprojekt und beide Danksagungen prüfen.

## Technischer Nachweis

Der Prüfbau verwendet den expliziten MSBuild-Wert `CanBuildNumber=74`. Der reguläre Standardwert in `Version.props` bleibt 73. Entwicklerdetails stehen in [Architektur](docs/ARCHITECTURE.md), die Bedienung in der [Nutzeranleitung](docs/NUTZERANLEITUNG.md).

Die ausführbare Prüffassung liegt in [artifacts/review-build74-cluster-d](artifacts/review-build74-cluster-d). Sie verwendet die bereits vorhandene .NET 10 Desktop Runtime und das Visual C++ Redistributable für x64. libmpv, die übrigen App-Laufzeitdateien und der unveränderte otr-can-Motor liegen im Prüfordner. Für FFmpeg, ffprobe, FFMS2 und MP4Box gelten die bisherigen Werkzeugpfade.

Der Start der finalen `CutAssistantNext.App.exe` aus diesem Ordner wurde bestätigt. Das Hauptfenster startete, lud `libmpv-2.dll` aus dem Prüfordner und ließ sich regulär mit Exitcode 0 schließen. Die EXE meldet die Dateiversion `2.0.0.74`. Der SHA-256-Abgleich bestätigte 151 App- und Laufzeitdateien gegen den Build sowie 106 Motor- und Herkunftsdateien gegen die Prüffassung von Cluster C. Anschließend wurde das temporäre Cluster-D-Arbeitsverzeichnis nach Prüfung des exakten Pfades und der übernommenen Nachweise entfernt.

Die Änderungen beschränken sich auf D1 bis D5 und die zugehörigen Tests und Unterlagen. Cluster E, Schnittmotoren, Audiosicherheitsgrenzen und die in A bis C abgenommenen Verarbeitungsabläufe waren von den Änderungen ausgenommen. Der Prüfstand wurde lokal gebaut. Installations- und Veröffentlichungsarbeiten gehören zur späteren Freigabe.

Die hinzugefügten Prüfungen liegen in `CutToolLayoutTests.cs`, `KeyframeShortcutTests.cs`, `PlaybackShortcutsTests.cs`, `CutPlanViewModelTests.cs` und `PowerUser2LayoutTests.cs`. Die Versionsprüfung vergleicht den laufenden Wert mit den Dateiversionsmetadaten und prüft abweichende Versionswerte einschließlich Build 75. Die drei Ansichten und Credits werden mit WPF aus dem Anwendungsinhalt gerendert. Das dokumentiert das Layout ohne Aufnahmen vom Windows-Desktop. Die am realen Bildschirm gewählte Skalierung und der persönliche Ablauf bleiben Teil der Abnahme.

NuGet-Audit war beim isolierten Prüfbau deaktiviert. Der reguläre Audit und die vier bekannten NTFS-Berechtigungsprüfungen bleiben für die technische Build-74-Abnahme offen.

| Prüfbereich | Bestanden | Gesamt | Befund |
| --- | ---: | ---: | --- |
| App | 1.764 | 1.768 | Alle neuen Cluster-D-Tests bestanden. Vier bekannte NTFS-Abweichungen. |
| Core | 221 | 221 | Bestanden. |
| Cutlists | 80 | 80 | Bestanden. |
| Media | 418 | 421 | Beide MP4Box-Integrationstests liefen. Drei Prozessprüfungen erreichten ihre Frist. |
| **Gesamt** | **2.483** | **2.490** | **Sieben Fehler, keine übersprungenen Tests.** |

Die drei Media-Fehler betreffen `ConcurrentReadersAvoidDeadlockOnLargeHelpOutput`, `ReadsBothOutputStreamsAndPreservesFailureExitCode` und `CancellationTerminatesChildProcessBeforeReturning`. Der zusätzliche, auf die übrige Media-Suite begrenzte Kontrolllauf war mit 417 von 417 Tests erfolgreich. Die Berechtigungsfehler betreffen Arbeitsordner, Zielordner, automatische Cutlist-Speicherung und das Auslesen eines nicht zugänglichen Arbeitsordners. Der App-Wiederholungslauf ersetzt für die App die ältere Zeile aus dem Gesamtlauf. Der Release-Build meldete **0 Fehler und 0 Warnungen**. Die automatisierten Nachweise liegen im [QA-Ordner](artifacts/review-build74-cluster-d/qa).

## WPF-Ansichten

| Prüfpunkt | Fensteransicht | Detail |
| --- | --- | --- |
| Standard | [Hauptfenster](artifacts/review-build74-cluster-d/qa/screenshots/standard.png) | [Schaltflächen](artifacts/review-build74-cluster-d/qa/screenshots/standard-schaltflaechen.png) |
| Power-User 1 | [Hauptfenster](artifacts/review-build74-cluster-d/qa/screenshots/power-user-1.png) | [Schaltflächen](artifacts/review-build74-cluster-d/qa/screenshots/power-user-1-schaltflaechen.png) |
| Power-User 2 | [Hauptfenster](artifacts/review-build74-cluster-d/qa/screenshots/power-user-2.png) | [Schaltflächen](artifacts/review-build74-cluster-d/qa/screenshots/power-user-2-schaltflaechen.png) |
| Credits und Dank | [Fenster](artifacts/review-build74-cluster-d/qa/screenshots/credits.png) | [otr-can](artifacts/review-build74-cluster-d/qa/screenshots/credits-komponenten.png) · [Spotlight-CAN](artifacts/review-build74-cluster-d/qa/screenshots/credits-spotlight.png) |
| Kopfzeile | [Build-Nummer](artifacts/review-build74-cluster-d/qa/screenshots/buildnummer.png) | Aus der laufenden Version 2.0.0.74. |

## Persönliche Abnahme und redaktioneller Nachtrag

Jörg hat alle 14 persönlichen Prüfpunkte von Cluster D bestätigt. Dazu gehört die korrigierte Standardansicht mit gleich breiten, einzeilig beschrifteten Schaltflächen für Namensmaske und Batch-CAN. Die beiden Power-User-Ansichten sind ebenfalls abgenommen.

Die aktualisierte Prüffassung übernimmt nach Rückfrage beide Korrekturen. In der Standardansicht wächst die gemeinsame Breite des Schaltflächenpaars von 110 auf 210 WPF-Einheiten. Beide Schaltflächen sind 101 Einheiten breit und weiterhin 36 Einheiten hoch. Innen- und Außenabstände bleiben erhalten. Die Power-User-Ansichten beziehen ihre Breite weiterhin aus ihrem jeweiligen Layout.

Beim erneuten Aufruf von **Cutlist überarbeiten** aus Batch-CAN kann derselbe Film mit dem ursprünglichen Schnittstand des Batch-Auftrags geladen werden. Unter der Überschrift **Ungesicherte Schnittänderungen** steht folgende Frage.

> Die aktuellen Schnittänderungen wurden noch nicht gespeichert.
>
> Möchtest du diese Änderungen verwerfen und den ursprünglichen Schnittstand des Batch-Auftrags wiederherstellen?

Der Text gehört ausschließlich zur Wiederherstellung aus Batch-CAN. Die Abfrage beim gewöhnlichen Medienwechsel behält ihre eigene Formulierung. Für beide Vorgänge gilt weiterhin dieselbe Entscheidung über ungesicherte Änderungen.

Der Release-Build für den Nachtrag meldete 0 Fehler und 0 Warnungen. Im bestehenden Prüfordner wurden App-Assembly und Debugsymbole aktualisiert. Die EXE meldet weiterhin `2.0.0.74`. Der Programmstart und das reguläre Beenden wurden mit den vorhandenen Laufzeitdateien geprüft. Alle 143 gezielten Regressionstests bestanden auch mit den tatsächlich bereitgestellten Bibliotheken. Die Dialogtexte wurden in der bereitgestellten App-Assembly geprüft. Die Ausgabe des gezielten Testlaufs und die neue Darstellung der Standardansicht liegen im Prüfordner. Der temporäre Arbeitsbestand wurde nach der Übernahme bereinigt. [Testnachweis](artifacts/review-build74-cluster-d/qa/Build74ClusterD-Nachtrag.trx) · [Schaltflächen in der Standardansicht](artifacts/review-build74-cluster-d/qa/screenshots/standard-schaltflaechen.png)
