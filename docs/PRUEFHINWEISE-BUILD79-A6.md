# Build 79 – A6: Cutlist-Laderückfragen

Stand: 29.12.2026. Portable-Prüffassung 2.0.0.79, aufgebaut auf dem persönlich abgenommenen A1–A5-Funktionsstand `e9da2232b9a02371a8bd4961b89b8e14d684632a` und dessen Dokumentationscommit `fa2b5a065332a71502557c601962d65fd441a12d`. Die ursprüngliche Portable und ihre 5/5-Abnahme bleiben unverändert erhalten. A6 ist eigenständig abzunehmen.

## Persönliche Prüfanleitung

Nur eigene Prüffälle bzw. vorhandene passende lokale/Server-Cutlists verwenden. Vorübergehend abweichende Metadaten gegebenenfalls an einer **Kopie** der Cutlist erzeugen, niemals an der Originaldatei. Prüfen, ob die Abweichung die bisherige 5-%-Toleranz überschreitet; die Prüfung selbst wurde nicht verändert.

| Punkt | Test | Erwartung |
| --- | --- | --- |
| A6.1 | Einstellungen → Cutlists → Cutlist laden öffnen. | Zwei unabhängige Auswahlfelder, beide zunächst „Nachfragen“, sofern noch keine A6-Auswahl gespeichert wurde. |
| A6.2 | Eine passende Cutlist mit deutlicher Größenabweichung bei „Nachfragen“ laden und zunächst Nein wählen; anschließend „Direkt laden“ speichern und erneut laden. | Nein belässt die bisherige Arbeit. Bei Direkt laden keine Größenrückfrage, aber sichtbarer Hinweis „Cutlist geladen – abweichende Dateigröße. Bitte Schnittgrenzen prüfen.“. |
| A6.3 | Für eine passende alternative Aufnahme zuerst „Nachfragen“ belassen, anschließend „Automatisch umrechnen und laden“ speichern. Cutlists zwischen 25/50 fps ausprobieren, soweit das Material verfügbar ist. | Umrechnung und tatsächliche Zielbildgrenzen wie bisher. Keine separate Umrechnungsbestätigung bei Automatik; „Cutlist umgerechnet und geladen.“ sowie der fachliche Hinweis. Andere Zuordnungsfragen bleiben bestehen. |
| A6.4 | Eine Cutlist mit beiden Abweichungen laden: erst nur Größenautomatik, dann nur Bildratenautomatik, anschließend beide aktiv. | Nur die jeweils abgewählte Bestätigung entfällt. Bei erfolgreichem Laden sind beide Statusinformationen sichtbar, ohne zusätzlichen OK-Dialog. |
| A6.5 | CAN vollständig schließen, erneut starten; Einstellungen und Laden kontrollieren. Danach gegebenenfalls auf „Nachfragen“ zurückstellen. | Beide Einstellungen bleiben unabhängig erhalten. Auch beim Laden eines passenden Server-Treffers gilt die Wahl. |
| A6.6 | Mit ungesicherter Schnittarbeit eine andere Cutlist laden und die Ersatzfrage mit Nein beantworten; anschließend normale Bedienung fortsetzen. | Keine automatische Übernahme, keine Änderung der Original-Cutlist; Meldungen ruhig und keine zusätzlichen Erfolgsdialoge. |

Persönlicher Status: **A6 offen**. Die automatisierten Tests nutzen synthetische, nachweisbare Bildraster und simulierte Serverantworten; echte Filmübergänge und visuelle Ruhe werden persönlich geprüft. Keine Pflicht, bereits persönlich abgenommene A1–A5 erneut umfassend zu testen.

## Technischer Umfang

- `CutlistSettingsStore` speichert beide Optionen getrennt mit stabilen Namenswerten. Fehlende/ungültige optionale Werte fallen einzeln auf `Ask` zurück, ohne andere gültige Einstellungen zu verwerfen. Dialogabbruch speichert nichts.
- `LoadCutlistDocument` ist der gemeinsame Ladepfad für lokale und heruntergeladene Cutlists. Die bestehende Erkennung der Größenabweichung und der vollständige Bildraten-Konvertierungspfad bleiben erhalten. Nur die beiden jeweiligen Bestätigungen werden von der Auswahl abhängig gemacht.
- Die abweichende Aufnahmezuordnung, der Schutz ungesicherter Arbeit, technische Fehler und Endfragment-Entscheidungen bleiben unabhängig. Die ursprüngliche lokale Cutlist wird nicht geändert; bestehende Herkunfts-, Ausgabe- und Überschreibprüfungen bleiben erhalten. Nicht unterstützte Bildraten, nicht eindeutige Aufnahmen und nicht nachweisbare Zielbildgrenzen verhindern weiterhin eine unzulässige Umrechnung.
- Der vorhandene nicht fokussierbare Statusbereich zeigt die genaue Größenwarnung als dauerhaften Hinweis und bei Umrechnung weiterhin die bisherige zeitlich begrenzte Erfolgsmeldung mit fachlicher Schnittübergangswarnung. Tritt nur die Größenabweichung auf, bestätigt der Hinweis selbst das Laden, ohne doppelte Erfolgsmeldung. Keine neue Animation, kein zusätzliches Fenster.
- Keine Änderung an MP4Box, otr-can oder otr-can Light; keine Installation, Veröffentlichung, Übernahme nach main oder Vorziehen von Cluster B.

## Automatisierte Nachweise

- Release-Build Solution: 0 Fehler, 0 Warnungen, unveränderte Paketabhängigkeiten und Lockfiles. Offline ohne neuen NuGet-Sicherheitsdatenabruf (`NuGetAudit=false`). Dateiversion 2.0.0.79.
- Gezielter App-Regressionslauf: **598/598 bestanden**, 0 Fehler, 0 übersprungen; `build79-a6.trx`. Filter: Cutlist, CutToolLayoutTests, SerialBatchCutQueueTests, BatchCut, WindowGeometryPersistenceTests (einschließlich der zuvor geprüften A1–A5-Regressionsgruppen).
- Unveränderte Dateigrößen-Kompatibilitätsprüfung in Cutlists.Tests: **5/5 bestanden**, 0 Fehler, 0 übersprungen; `build79-a6-size-compatibility.trx`. Zusammen **603/603** gezielte Tests.
- Neue Tests: 26 Ladefall-Kombinationen im Hauptfenster mit lokalen Dateien und simulierten Serverantworten; beide Umrechnungsrichtungen, getrennte und kombinierte Einstellungen, nur eine bzw. keine Abweichung, Schutz des lokalen Originals, Statushinweise; sieben Verweigerungs- und Validierungsfälle einschließlich nicht nachweisbarer Zielbildgrenzen und Erhalt ungesicherter Arbeit.
- Einstellungen: alle vier Kombinationen, Wiederherstellung aus neuer Store-/Dialoginstanz, Abbrechen ohne Speicherung, Altprofile und sichere unabhängige Rückfallwerte bei ungültigen JSON-Einträgen. Der vollständige CAN-Neustart im regulären Benutzerprofil bleibt Teil der persönlichen Abnahme.
- Statusbereich: persistente Größenwarnung, kombinierte Umrechnungs-Erfolgsmeldung, Ablauf der Erfolgsmeldung ohne Verlust des fachlichen Hinweises, Rücksetzung beim nächsten normalen Import. Kein künstlich provozierter realer Servervorgang oder Realfilmschnitt. Kein vollständiger Regressionstest aller Testprojekte.
- Paketvergleich: Core-, Cutlists- und Media-DLLs sowie alle nativen Schnittwerkzeuge bleiben byteidentisch zur geprüften A1–A5-Fassung. Die drei Spotlight-DLLs enthalten nach dem neuen Build einen anderen Git-Commit in ihrer generierten `AssemblyInformationalVersion`; ihre Hashes sind deshalb nicht identisch. Gitlink, Quellstand und Vergleich aller 464 Methoden-IL-Körper (150 Core, 107 Media, 207 Wpf) bestätigen unveränderten Programmcode. Die neue Portable verwendet die tatsächlich getesteten Bibliotheken und nicht nachträglich ausgetauschte DLLs.
