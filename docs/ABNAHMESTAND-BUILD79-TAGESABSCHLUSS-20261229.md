# CAN 2.0 – Build 79 – Tagesabschluss 29.12.2026

## Gesicherter Funktionsstand

- Version 2.0.0.79, Branch `can/build79-cluster-a-batch`.
- Funktionscommit `df00ff3cd5c00649c0d8426a307eec60c376073d` (lokale Ergänzung Cluster B). Cluster-A-Abnahmecommit `036d7e18a65bc4eb13b0519db4951e1c64ae163d`.
- Verbindlicher Entwicklungsordner: `C:\Users\joerg\Documents\GitHub\cut-assistant-next\artifacts\development\can-build79-cluster-a`.
- Veröffentlichter Build 77 bleibt unverändert. Kein Übergang zu Build 78, keine neuen Funktionen zum Tagesabschluss, kein erneuter Build, keine Paketierung, Installation, Veröffentlichung oder Zusammenführung mit main.

## Persönliche Abnahmen (Anwenderbericht 29.12.2026)

| Bereich | Persönlich bestätigter Umfang | Befund |
| --- | --- | --- |
| Cluster A1–A5 | Inkrementelle/flackerfreie Batch-Darstellung, Sammelupload, nicht blockierende Upload-Bestätigung, Entfernen erledigter Einträge, Hintergrundbetrieb | 5/5 bestanden |
| A6 | Vier Kombinationen der Ladepräferenzen, direktes lokales Laden sowie Persistenz | 6/6 bestanden |
| A7 | Statische Warnzeile im Hauptfenster, Hintergrund/erneutes Öffnen, Abschlusszustand | 3/3 bestanden |
| B – The Christmas Chalet | Beide individualisierten Originalaufnahmen wechselseitig gefunden; Suche auf dem Server und lokal funktionsfähig | Bestanden |
| B – Eine Weihnachtsgala für Olivia | HQ und HQk gefunden und korrekt unterschieden | Bestanden |
| B – Trefferkennzeichnung | Eigene passende Cutlists und alternative Schnittvorlagen klar unterschieden | Bestanden |
| B – Konklave | Klassische OTR-Dateinamen ohne User-ID; Cutlist von witty erfolgreich eingelesen | Bestanden |
| B – Übernahme einer individualisierten Vorlage | Konkrete persönliche Übernahme einer Cutlist mit abweichender User-ID einschließlich Kontrolle der Schnittgrenzen | Offen; noch nicht persönlich bestätigt |

Die erfolgreiche Suche und die klassische Cutlist-Übernahme belegen nicht automatisch die Übernahme einer Vorlage mit anderer User-ID. Keine vollständige B-Abnahme behaupten. Keine persönliche Prüfung technischer Sonderfälle ergänzen, die nicht ausdrücklich bestätigt wurden.

## Technische Nachweise – bereits durchgeführt

Letzter Release-Build: 0 Fehler, 0 Warnungen. Gezielter Testlauf zum Funktionscommit `df00ff3cd5c00649c0d8426a307eec60c376073d`: **694/694 bestanden** (683 App, 5 Cutlists, 6 Core), 0 Fehler, 0 übersprungen; 19 zusätzliche App-Testfälle der lokalen Ergänzung. Enthält regressiv die bisherige Suche, A6-Ladepfade und Schutzprüfungen. Kein vollständiger Regressionstest. Keine Wiederholung zum reinen Dokumentationsabschluss. Die Tests verwenden kontrollierte Testdateien/Serverantworten und Bildraster; sie ersetzen nicht den offenen persönlichen Vorlagenimport.

Bestehende Portable-Prüffassung: `artifacts/prueffassung-2.0.0-build79-cluster-b-lokal/Portable/CutAssistantNext.App.exe`, mit 678/678 Portable-Dateiprüfsummen und 689/689 Gesamtpaket-Prüfsummen sowie eigenem Git-Bundle und TRX-Berichten. Paket bleibt unverändert; dieser Tagesabschluss dokumentiert die nachfolgende persönliche Prüfung separat.

## Qualitätsfilter – Quellcodebefund, keine Änderung

Verbindliche Klarstellung des Anwenders: CAN soll alle verfügbaren Qualitäten und User-IDs derselben zulässigen Ausstrahlung suchen, lokal wie auf dem Server. A6 regelt allein die Rückfragen beim Laden; keine zusätzliche Qualitätsfilter-Einstellung.

Der aktuelle Stand enthält noch die ältere Option „Auch Cutlists anderer Aufnahmequalitäten anzeigen“ (`CutlistSettingsDialog.xaml`, Binding `IncludeOtherQualities`). Sie ist standardmäßig `true` (`CutlistServerSettingsStore.cs`) und wird als Teil der Server-Einstellungen dauerhaft gespeichert (`cutlist-server-settings.json`). `CutlistSettingsViewModel.cs` übernimmt und speichert den Wert. Das tatsächliche Profil des Anwenders wurde nicht gelesen oder verändert; der Quellcode belegt das Verhalten unabhängig vom Profil.

`MainWindow.CutlistSearch.cs` liest `settings.IncludeOtherQualities` und reicht den Wert an `CutlistServerSearch.SearchAsync` und `LocalCutlistDiscoveryService.SearchAsync` weiter. `CutlistRecordingIdentity.SearchVariants` beschränkt bei `false` die klassischen Varianten auf gleiche Qualität; `CanOffer` lässt Qualitätsabweichungen nur bei `true` zu. Die breite Anfrage für individualisierte Aufnahmen bleibt gleich, aber andere Qualitäten werden bei `false` aus den Server- und lokalen Treffern gefiltert. Gleiche Qualität anderer User bleibt bei gültiger Ausstrahlungszuordnung erreichbar. Die A6-Präferenzen `FileSizeLoad` und `FrameRateLoad` greifen erst beim Laden (`MainWindow.xaml.cs`).

**Folge:** Die ältere Einstellung kann dem festgelegten Grundsatz entgegenstehen. Der beobachtete erfolgreiche HQ/HQk-Treffer ist kein Beleg dafür, dass ein früher gespeichertes `false` keinen Einfluss hat. Vor der finalen Release-Vorbereitung gezielt korrigieren, erst nach ausdrücklichem Folgeauftrag: die alte Einschränkung für die interaktive Server- und lokale Suche beseitigen, auch bei früher gespeichertem `false`; die überflüssige Checkbox entfernen bzw. keine Einschränkung mehr anbieten. Keine Änderung der strikten Aufnahme-/Batch-Identitätsprüfung, keine Änderung der A6-Ladeoptionen oder Schnittmotoren. Regressionsnachweis mit alten und neuen Einstellungen, beiden Suchquellen, klassischen und individualisierten Namen, anderer Qualität und anderer Ausstrahlung. Heute ausschließlich Befund, keine Umsetzung und keine Änderung persönlicher Einstellungen.

## Offene Schritte

1. Persönliche Übernahme einer Schnittvorlage mit anderer User-ID bestätigen; tatsächliche Schnittgrenzen persönlich kontrollieren.
2. Verbleibenden alten Qualitätsfilter nach gesonderter Freigabe gezielt vereinheitlichen und technisch/gezielt persönlich prüfen; keine weitere Einstellung einführen.
3. Vollständigen Regressionstest und abschließende Release-Vorbereitung später ausdrücklich freigeben. Alle sonstigen Merkliste-Punkte bleiben unverändert zurückgestellt.

Sicherungsziel für den Tagesabschluss: `artifacts/abnahme-2.0.0-build79-tagesabschluss-20261229` mit Git-Bundle, Prüfnachweisen und SHA-256-Manifest. Die vorherigen Paketberichte und persönlichen A-Abnahmen bleiben historisch unverändert.
