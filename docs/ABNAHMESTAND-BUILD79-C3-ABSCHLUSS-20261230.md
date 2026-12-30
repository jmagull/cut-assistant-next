# CAN 2.0 – Build 79 – C3-Abschluss am 30.12.2026

**C3 abgeschlossen – persönliche Praxisabnahme 6/6 bestanden; gezielte automatisierte Regression 708/708 bestanden.**

- Verbindlicher persönlich abgenommener Funktionscommit: 456ce202e9dcf05f0ef7348e73d9e456d955011f.
- Entwicklungsbranch: can/build79-cluster-a-batch.
- Prüffassung: artifacts/prueffassung-2.0.0-build79-c3-reihenfolge/Portable/CutAssistantNext.App.exe (2.0.0.79).
- Der Anwender hat am 30.12.2026 erklärt, dass Bedienung und optische Darstellung ausgezeichnet gefallen und keine weiteren Änderungswünsche für C3 bestehen.

## Persönliche Prüfpunkte

| Nr. | Prüfung gemäß Anwenderbestätigung | Ergebnis |
| --- | --- | --- |
| 1 | Schnellbausteine per Drag & Drop verschieben | Bestanden |
| 2 | Reihenfolge nach Neustart und im Erzeugungsdialog erhalten | Bestanden |
| 3 | Autorenfavoriten direkt bearbeiten und verschieben | Bestanden |
| 4 | Editierbare Beispielnamen und Hinweistexte | Bestanden |
| 5 | Escape-Abbruch und Scrollen während des Ziehens | Bestanden |
| 6 | Hellgrüne Favoritenzeilen bei lokalen und Server-Cutlists | Bestanden |

Keine weiteren Sonderfälle als persönlich geprüft gewertet. Technisch nachgewiesene Schutzfälle bleiben unverändert.

## Technische Prüfung und Integrität

- Release-Build: 0 Fehler, 0 Warnungen.
- Gezielt korrigierte C3-Prüfung: 20/20 bestanden; erste Prüfung 19/20, die Ursache wurde korrigiert und erfolgreich erneut geprüft. Alle ursprünglichen TRX bleiben erhalten.
- Gezielte Regression: 708/708 (697 App, 5 Cutlists, 6 Core), keine Fehler oder übersprungenen Tests. Kein erneuter Lauf oder neuer Build für den reinen Dokumentationsabschluss. Vollständige Release-Regression bleibt offen.
- Portable-ZIP: 688/688 Dateien bereits SHA-256-verifiziert; Paket/Beweisbestand 699/699 SHA-256 beim Dokumentationsabschluss erneut bestätigt. Die abgenommene Programmablage, das geprüfte ZIP, ursprüngliche Prüfnachweise und Funktionsbundle bleiben unverändert.
- ZIP SHA-256: 5F9465EBBBB502D6C9D4050824468BF2D4B683A473BECE2ACAACFF4D4F72994B.
- App-DLL SHA-256: CCA180CD44925A9356D91845A7DE162101472AF1B6DF35C1AB34C132D9EA116F.
- Alle 106 Dateien des Schnittmotors sowie drei CAN-Kernbibliotheken und vier libmpv-Bibliotheken gegenüber dem Vorgänger unverändert.

[Detail-Prüfbericht](PRUEFHINWEISE-BUILD79-C3-REIHENFOLGE.md) · [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md) · [Build-79-Nachweisübersicht](PRUEFHINWEISE-BUILD79.md).

## Abgrenzung

Nur Dokumentation und separate Sicherung; keine funktionalen Änderungen, kein erneuter Programmbuild oder erneute Paketierung. C1 versionierte Paketnamen technisch umgesetzt; finale Setup-/Paketabnahme und vollständige Release-Regression bleiben offen. C4 bleibt eigener Auftrag, C5 bis zu weiteren Praxisfällen zurückgestellt. Keine Installation, kein Merge nach main, kein Push oder Release. Build 77 und frühere Releases unverändert.