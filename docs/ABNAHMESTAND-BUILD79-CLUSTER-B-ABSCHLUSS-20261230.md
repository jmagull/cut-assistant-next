# CAN 2.0 – Build 79 – Cluster B: Abschluss 30.12.2026

## Persönlicher Abnahmenachweis

Verbindliche Entwicklungsbasis: veröffentlichter Build 77, gesicherter Cluster-A-Abnahmecommit `036d7e18a65bc4eb13b0519db4951e1c64ae163d`, Build 79 Cluster B (Server und lokal) Funktionscommit `df00ff3cd5c00649c0d8426a307eec60c376073d`, Tagesabschluss `a60ed2f65781af638f981a5e995693711c0b62aa`. Version 2.0.0.79. Branch `can/build79-cluster-a-batch`.

Die persönlichen Suchprüfungen vom 29.12.2026 (The Christmas Chalet: beide User-IDs auf dem Server und lokal; Eine Weihnachtsgala für Olivia: HQ/HQk; Vorlagenkennzeichnung; Konklave: klassische Suche und Einlesen der Cutlist von witty) bleiben bestätigt. Cluster A1–A5 5/5, A6 6/6, A7 3/3 persönlich bestätigt. [Tagesabschluss](ABNAHMESTAND-BUILD79-TAGESABSCHLUSS-20261229.md).

**Nachgeholter persönlicher Prüffall 30.12.2026 gemäß Anwenderbericht:** Ralfs HQ-Cutlist mit abweichender User-ID in die eigene HQk-Aufnahme „The Christmas Chalet“ übernommen, Schnittplan angepasst und mit allen drei Schnittmotoren verarbeitet.

| Schnittmotor | Persönliche Freigabe | Anwenderbefund |
| --- | --- | --- |
| MP4Box | Bestanden | Bild, Ton, Schnittübergänge und Werbeblitzerfreiheit einwandfrei |
| otr-can | Bestanden | Bild, Ton, Schnittübergänge und Werbeblitzerfreiheit einwandfrei |
| otr-can Light | Bestanden | Bild, Ton, Schnittübergänge und Werbeblitzerfreiheit einwandfrei |

Der zuvor offene persönliche Vorlagenimport ist damit abgenommen. Diese persönliche Freigabe betrifft die bisherige Build-79-Prüffassung vor der untenstehenden kleinen Filterkorrektur. Keine nicht ausdrücklich durchgeführten zusätzlichen persönlichen Sonderfallprüfungen behaupten und keine neuen Realfilmschnitte durch die Automatisierung vorgeben.

## Abschließende technische Korrektur – alle zulässigen Qualitäten fest im Verhalten

- `IncludeOtherQualities` aus Server-Einstellungsmodell, ViewModel und XAML-Checkbox entfernt. Der allgemeine JSON-Leser ignoriert den alten, unbekannten Wert; persönliche Server-URL und alle anderen Einstellungen bleiben erhalten. Bei bewusstem Speichern wird das alte Feld nicht mehr geschrieben. Keine automatische Änderung bestehender persönlicher Einstellungsdateien.
- Beide interaktiven Suchpfade besitzen keinen booleschen Qualitätsfilter mehr. Alle gültigen klassischen Formatvarianten und die bereits spezifizierten benutzerübergreifenden Angebote derselben Ausstrahlung werden berücksichtigt. Abweichende Ausstrahlungen und unklare Herkunft bleiben ausgeschlossen; konkrete Originalnamen und Vorlagen-/Qualitätskennzeichnung bleiben erhalten.
- Die getrennten bisherigen Batch-CAN-Pfadproben bleiben auf exakt dieselben Dateien bzw. gleichqualitative Container-Varianten begrenzt. Aufnahme-/Schnittidentitätsprüfung, Überschreib-, Verlust-, Herkunfts- und Duplikatschutz, A6-Rückfragen und 25/50-fps-Umrechnung unverändert. Keine Änderung an MP4Box, otr-can oder otr-can Light; keine automatische Übernahme einer fremden Vorlage oder Zeitachsenanpassung.

## Gezielter technischer Nachweis 30.12.2026

Release-Build der Solution: **0 Fehler, 0 Warnungen**, Exitcode 0, ohne Restore (`CanBuildNumber=79`, `NuGetAudit=false`). Keine Paketupdates oder erneute NuGet-Sicherheitsprüfung. Gezielte Regression: **698/698 bestanden** (687 App, 5 Cutlists, 6 Core), 0 Fehler, 0 übersprungen; gegenüber 694/694 am 29.12.2026 vier zusätzliche Testfälle netto. Die frühere Testmatrix für einschränkende Qualitätsoptionen wurde auf den ausdrücklich freigegebenen festen Suchstandard umgestellt, nicht gelöscht, um Fehler zu verstecken.

- Sechs Fallkombinationen (klassische/individualisierte Aufnahme jeweils mit altem `true`, `false` oder fehlendem Eintrag) laden echte isolierte JSON-Einstellungen und prüfen Server- und Lokal-Treffer einschließlich alternativer Qualität, korrekter Herkunft, Kennzeichnung und unveränderter Quelldatei.
- Einstellungs-Roundtrip: URL erhalten; obsoleter Eintrag wird ignoriert und beim Speichern nicht neu geschrieben. WPF-Einstellungsdialog: Qualitätscheckbox nicht vorhanden, A6-Auswahl und Persistenz weiterhin getestet.
- Reguläre klassische Format-/Container- und individualisierte User-/Qualitätssuche, Ausstrahlungsfilter, Deduplizierung, Download-Provenienz, lokaler Integritäts- und Überschreibschutz, A6-/Bildratenumrechnung, Batch-Pfadproben/Zustände und bisherige Cluster-A-Regressionen im gezielten Umfang bestanden.
- Kein Live-Serverzugriff oder erneuter Realfilmschnitt im automatisierten Test. Die abschließende Filterkorrektur ist technisch geprüft; die erneut bereitgestellte Portable ist nicht durch eine weitere persönliche Abnahme vorweggenommen. Keine vollständige Regression oder Release-Paketierung.

Portable: `artifacts/prueffassung-2.0.0-build79-cluster-b-abschluss/Portable/CutAssistantNext.App.exe`. TRX, technische Logs, Git-Bundle und SHA-256-Nachweis im Paketordner. Die persönlich geprüfte Vorgänger-Prüffassung und der Tagesabschluss bleiben unverändert erhalten.

**Status: Cluster B technisch abgeschlossen; persönliche Funktionsabnahme der zuvor offenen Vorlagenübernahme vollständig dokumentiert.** Weitere Merkliste-Punkte, vollständiger Regressionstest und finale Release-Vorbereitung nur nach gesonderter Freigabe. Keine Installation, kein Merge nach main, keine Veröffentlichung.
