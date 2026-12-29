# Build 79 – A6: Cutlist-Laderückfragen

Stand: 29.12.2026. Portable-Prüffassung 2.0.0.79, aufgebaut auf dem persönlich abgenommenen A1–A5-Funktionsstand `e9da2232b9a02371a8bd4961b89b8e14d684632a` und dessen Dokumentationscommit `fa2b5a065332a71502557c601962d65fd441a12d`. Die ursprüngliche Portable und ihre 5/5-Abnahme bleiben unverändert erhalten. A6 wurde nach der Nachkorrektur eigenständig mit insgesamt 6/6 Prüfpunkten persönlich abgenommen; siehe Abschlussnachweis unten.

## Persönliche Prüfanleitung

Nur eigene Prüffälle bzw. vorhandene passende lokale/Server-Cutlists verwenden. Vorübergehend abweichende Metadaten gegebenenfalls an einer **Kopie** der Cutlist erzeugen, niemals an der Originaldatei. Prüfen, ob die Abweichung die bisherige 5-%-Toleranz überschreitet; die Prüfung selbst wurde nicht verändert.

| Punkt | Test | Erwartung |
| --- | --- | --- |
| A6.1 | Einstellungen → Cutlists → Cutlist laden öffnen. | Zwei unabhängige Auswahlfelder, beide zunächst „Nachfragen“, sofern noch keine A6-Auswahl gespeichert wurde. |
| A6.2 | Eine passende Cutlist mit deutlicher Größenabweichung bei „Nachfragen“ laden und zunächst Nein wählen; anschließend „Direkt laden“ speichern und erneut laden. | Nein belässt die bisherige Arbeit. Bei Direkt laden keine Größenrückfrage, aber sichtbarer Hinweis „Cutlist geladen – abweichende Dateigröße. Bitte Schnittgrenzen prüfen.“. |
| A6.3 | Für eine passende alternative Aufnahme zuerst „Nachfragen“ belassen, anschließend „Automatisch umrechnen und laden“ speichern. Cutlists zwischen 25/50 fps ausprobieren, soweit das Material verfügbar ist. | Umrechnung und tatsächliche Zielbildgrenzen wie bisher. Keine separate Umrechnungsbestätigung bei Automatik; „Cutlist umgerechnet und geladen.“ sowie der fachliche Hinweis. Notwendige Schutzabfragen bleiben bestehen. |
| A6.4 | Eine zulässige Cutlist anderer Qualität mit beiden Abweichungen laden: beide Nachfragen, nur Größenautomatik, nur Bildratenautomatik, beide Automatiken. Über die Suche und beim direkten lokalen Laden testen. | Entsprechend der Einstellung nur die Format-/Größen- bzw. FPS-Rückfragen; bei beiden Automatiken keine dieser Rückfragen. Bei erfolgreichem Laden bleiben alle relevanten Statusinformationen sichtbar. |
| A6.5 | CAN vollständig schließen, erneut starten; Einstellungen und Laden kontrollieren. Danach gegebenenfalls auf „Nachfragen“ zurückstellen. | Beide Einstellungen bleiben unabhängig erhalten. Auch beim Laden eines passenden Server-Treffers gilt die Wahl. |
| A6.6 | Mit ungesicherter Schnittarbeit eine andere Cutlist laden und die Ersatzfrage mit Nein beantworten; anschließend normale Bedienung fortsetzen. | Keine automatische Übernahme, keine Änderung der Original-Cutlist; Meldungen ruhig und keine zusätzlichen Erfolgsdialoge. |

Persönlicher Zwischenstand vor der Nachkorrektur (29.12.2026): Darstellung der beiden Einstellungen, automatische 25 → 50-fps-Umrechnung ohne Bestätigungsabfrage und dezente Statushinweise erfolgreich persönlich geprüft. Der erste A6-Stand zeigte noch die Dialoge „Alternative Cutlist“ und „Cutlist laden“ in bestimmten Ladeabläufen; die vollständige Abnahme wurde deshalb zunächst zurückgestellt. Die abschließende Nachprüfung ist unten dokumentiert. Die automatisierten Tests nutzen synthetische, nachweisbare Bildraster und simulierte Serverantworten; echte Filmübergänge und visuelle Ruhe werden persönlich geprüft. Keine Pflicht, bereits persönlich abgenommene A1–A5 erneut umfassend zu testen.

## Technischer Umfang

- `CutlistSettingsStore` speichert beide Optionen getrennt mit stabilen Namenswerten. Fehlende/ungültige optionale Werte fallen einzeln auf `Ask` zurück, ohne andere gültige Einstellungen zu verwerfen. Dialogabbruch speichert nichts.
- `LoadCutlistDocument` ist der gemeinsame Ladepfad für lokale und heruntergeladene Cutlists. Die bestehende Erkennung der Größenabweichung und der vollständige Bildraten-Konvertierungspfad bleiben erhalten. Nur die beiden jeweiligen Bestätigungen werden von der Auswahl abhängig gemacht.
- Nachkorrektur: „Alternative Cutlist“ wurde aus dem Suchdialog in den gemeinsamen Ladepfad verschoben, nachdem der konkrete Treffer erneut gelesen bzw. heruntergeladen und auf seine Herkunft geprüft wurde. Direkt laden unterdrückt die rein informativen Rückfragen bei eindeutig zugeordneten alternativen Qualitäten oder Containern und bei Größenabweichungen. Die Entscheidung für Bildratenumrechnung bleibt getrennt. Unklare oder andere Aufnahmezuordnung, der Schutz ungesicherter Arbeit, technische Fehler und Endfragment-Entscheidungen bleiben unabhängig. Die ursprüngliche lokale Cutlist wird nicht geändert; bestehende Herkunfts-, Ausgabe- und Überschreibprüfungen bleiben erhalten. Nicht unterstützte Bildraten, nicht eindeutige Aufnahmen und nicht nachweisbare Zielbildgrenzen verhindern weiterhin eine unzulässige Umrechnung.
- Der vorhandene nicht fokussierbare Statusbereich zeigt die genaue Größenwarnung als dauerhaften Hinweis und bei Umrechnung weiterhin die bisherige zeitlich begrenzte Erfolgsmeldung mit fachlicher Schnittübergangswarnung. Tritt nur die Größenabweichung auf, bestätigt der Hinweis selbst das Laden, ohne doppelte Erfolgsmeldung. Keine neue Animation, kein zusätzliches Fenster.
- Keine Änderung an MP4Box, otr-can oder otr-can Light; keine Installation, Veröffentlichung, Übernahme nach main oder Vorziehen von Cluster B.

## Automatisierte Nachweise des ursprünglichen A6-Stands

- Release-Build Solution: 0 Fehler, 0 Warnungen, unveränderte Paketabhängigkeiten und Lockfiles. Offline ohne neuen NuGet-Sicherheitsdatenabruf (`NuGetAudit=false`). Dateiversion 2.0.0.79.
- Gezielter App-Regressionslauf: **598/598 bestanden**, 0 Fehler, 0 übersprungen; `build79-a6.trx`. Filter: Cutlist, CutToolLayoutTests, SerialBatchCutQueueTests, BatchCut, WindowGeometryPersistenceTests (einschließlich der zuvor geprüften A1–A5-Regressionsgruppen).
- Unveränderte Dateigrößen-Kompatibilitätsprüfung in Cutlists.Tests: **5/5 bestanden**, 0 Fehler, 0 übersprungen; `build79-a6-size-compatibility.trx`. Zusammen **603/603** gezielte Tests.
- Neue Tests: 26 Ladefall-Kombinationen im Hauptfenster mit lokalen Dateien und simulierten Serverantworten; beide Umrechnungsrichtungen, getrennte und kombinierte Einstellungen, nur eine bzw. keine Abweichung, Schutz des lokalen Originals, Statushinweise; sieben Verweigerungs- und Validierungsfälle einschließlich nicht nachweisbarer Zielbildgrenzen und Erhalt ungesicherter Arbeit.
- Einstellungen: alle vier Kombinationen, Wiederherstellung aus neuer Store-/Dialoginstanz, Abbrechen ohne Speicherung, Altprofile und sichere unabhängige Rückfallwerte bei ungültigen JSON-Einträgen. Der vollständige CAN-Neustart im regulären Benutzerprofil bleibt Teil der persönlichen Abnahme.
- Statusbereich: persistente Größenwarnung, kombinierte Umrechnungs-Erfolgsmeldung, Ablauf der Erfolgsmeldung ohne Verlust des fachlichen Hinweises, Rücksetzung beim nächsten normalen Import. Kein künstlich provozierter realer Servervorgang oder Realfilmschnitt. Kein vollständiger Regressionstest aller Testprojekte.
- Paketvergleich: Core-, Cutlists- und Media-DLLs sowie alle nativen Schnittwerkzeuge bleiben byteidentisch zur geprüften A1–A5-Fassung. Die drei Spotlight-DLLs enthalten nach dem neuen Build einen anderen Git-Commit in ihrer generierten `AssemblyInformationalVersion`; ihre Hashes sind deshalb nicht identisch. Gitlink, Quellstand und Vergleich aller 464 Methoden-IL-Körper (150 Core, 107 Media, 207 Wpf) bestätigen unveränderten Programmcode. Die neue Portable verwendet die tatsächlich getesteten Bibliotheken und nicht nachträglich ausgetauschte DLLs.

## Nachkorrektur nach persönlichem Praxistest (29.12.2026)

Ausgangscommit: `fbf7f839a28b3b7ab1751a7f3784a53998320334`. Die frühere Portable bleibt unverändert (674/674 Dateien erneut SHA-256-geprüft). Die Ursache lag in der vorgelagerten modalen Bestätigung der Suchergebnisse und in der separaten Zuordnungsabfrage beim direkten Laden lokaler alternativer Cutlists. Beide verwenden nun dieselbe Entscheidung anhand der tatsächlich eingelesenen Cutlist. Die Suchtreffer-Identitätsprüfung bleibt erhalten.

| Größe/Qualität/Container | Bildratenumrechnung | Erwartete informative Rückfragen |
| --- | --- | --- |
| Nachfragen | Nachfragen | Jeweils bei tatsächlich vorhandener Abweichung |
| Direkt laden | Nachfragen | Nur zur erforderlichen Umrechnung |
| Nachfragen | Automatisch | Nur zu Größe/Qualität/Container |
| Direkt laden | Automatisch | Keine |

Der Schutz ungesicherter Schnittarbeit, die ausdrückliche Entscheidung bei nicht eindeutig zuordenbaren lokalen Vorlagen, die Übernahmeprüfung von Suchtreffern sowie Fehler- und Endfragmententscheidungen sind hiervon ausgenommen. Alternative Formate bleiben gegen Überschreiben geschützt.

Technischer Nachweis der Nachkorrektur:

- Release-Build: **0 Fehler, 0 Warnungen**, mit deaktivierter Werkzeugtelemetrie, offline ohne Paketabruf (`--no-restore`, `NuGetAudit=false`). Erster Versuch wegen eines externen Telemetrieversuchs gestoppt; der lokal ausgeführte Gegenlauf war erfolgreich.
- App-Regression: **632/632**, Cutlists-Größenprüfung: **5/5**, insgesamt **637/637** bestanden, 0 Fehler, 0 übersprungen.
- 57 Ladevarianten: direkt lokal, lokaler Suchtreffer, Server-Suchtreffer; vier Einstellungskombinationen bei 25 → 50 und 50 → 25 fps; alleinige Größen-, Qualitäts- und Containerabweichungen, kombinierte Formatabweichung sowie unveränderte Zuordnung. Exakte Reihenfolge der Rückfragen, Zielbildgrenzen, fachliche Statushinweise und Schutz der lokalen Datei geprüft.
- Acht Verweigerungs-/Validierungsfälle und zwei zusätzliche Identitätsprüfungen: nach der Suche veränderte lokale Datei bzw. Serverantwort mit falscher Aufnahme werden selbst bei beiden Automatiken nicht übernommen. Kein tatsächlicher Server-Upload und kein Realfilmschnitt.
- Persönliche Nachprüfung: mit den bereits verwendeten alternativen Cutlists die vier Varianten aus der Tabelle prüfen. Besonders bei beiden aktiven Automatiken einmal über die Server-/lokale Suche und einmal direkt lokal laden. Die tatsächliche visuelle Darstellung und die Persistenz im regulären Benutzerprofil nach CAN-Neustart bleiben persönlich prüfbar.

Neue Portable: `artifacts/prueffassung-2.0.0-build79-a6-nachkorrektur/Portable/CutAssistantNext.App.exe`; TRX, Buildprotokoll, Dateimanifest und Sicherung befinden sich im zugehörigen Paketordner. Keine Installation oder Veröffentlichung; Cluster B bleibt zurückgestellt.

## Persönliche Abschlussabnahme A6 (29.12.2026)

Der Anwender hat die fünf Prüfpunkte der kompakten Nachprüfcheckliste zur Portable-Prüffassung der Nachkorrektur (Funktionscommit `17a9874ee9ad2df23ede3df609cf248a874f350a`) ausdrücklich als erfolgreich gemeldet:

1. **OK:** Beide Einstellungen auf „Nachfragen“: bisherige Rückfragen erscheinen.
2. **OK:** Nur „Direkt laden“: ausschließlich notwendige Bildratenrückfrage erscheint.
3. **OK:** Nur automatische Bildratenumrechnung: ausschließlich Größen-/Qualitätsrückfragen erscheinen.
4. **OK:** Beide Automatiken aktiv: keine zusätzlichen informativen Rückfragen; Statushinweise bleiben sichtbar.
5. **OK:** CAN-Neustart: Einstellungen bleiben erhalten.

6. **OK (ergänzende ausdrückliche Bestätigung zur Cluster-A-Gesamtabnahme):** Lokale Cutlist direkt laden.

**Ergebnis: 6/6 persönliche Nachprüfpunkte bestanden. A6 und damit Cluster A (A1–A6) sind im vereinbarten Umfang persönlich abgenommen.** Die dezenten Statushinweise wurden ausdrücklich positiv beurteilt. Die bereits persönlich erfolgreichen Prüfungen des ersten A6-Stands bleiben gültig. Nicht ausdrücklich einzeln gemeldete Ladewege, Umrechnungsrichtungen, Schutz- und Fehlerfälle werden nicht zusätzlich als persönlich geprüft gewertet; dafür gelten die gezielten automatisierten Nachweise (637/637). Kein vollständiger Regressionstest. Die geprüfte Portable einschließlich des historischen Paketberichts bleibt unverändert. Die vorangegangene Dokumentation 5/5 bezog sich auf die fünf zuerst gemeldeten Prüfpunkte; mit der Gesamtabnahme ist der sechste Prüffall ausdrücklich bestätigt.
