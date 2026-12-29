# Build 79 – A7: Reduzierte Batch-CAN-Statusanzeige im Hauptfenster

Stand: 29.12.2026. Ausgangsbasis: persönlich abgenommener A1–A6-Funktionsstand `17a9874ee9ad2df23ede3df609cf248a874f350a` einschließlich Abnahmedokumentation `5df6e972aa2adf7f1b53b4126c648d59c7fb0d99`.

## Umsetzung

Das gemeinsame Steuerelement `BatchRunBanner` erhält einen kompakten Darstellungsmodus, den ausschließlich das Hauptfenster aktiviert. Während eines Laufs zeigt es statisch in der vorhandenen roten Gestaltung und in Fettschrift:

**BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!**

Auftragsname, Schnittmotor, Fortschritt, indeterminierter/animierter Fortschrittsbalken und wechselnde technische Statusmeldungen sind dort ausgeblendet und werden nicht aktualisiert. Der kompakte Modus ändert seine Sichtbarkeit nur beim Übergang zwischen laufendem und beendetem Batch. Eine Abbruchanforderung lässt den Warnhinweis bis zum tatsächlichen Ende der Verarbeitung und Bereinigung bestehen. Im Batch-Fenster bleiben Darstellung, Fortschrittsereignisse und Protokoll unverändert. Auch die separate Cutlist-Hinweisanzeige bleibt unverändert. Die bisherige Abschlussmeldung, ihre Schaltflächen, Schutz vor dem Beenden, die Hintergrundverarbeitung und alle Schnittabläufe bleiben erhalten.

## Persönliche Prüfanleitung

| Prüfpunkt | Erwartung |
| --- | --- |
| A7.1 | Batch mit mehreren Filmen starten. Im Hauptfenster erscheint nur der statische rote, fette Batch-CAN-Warnhinweis; keine Auftragsnamen, Motorangaben, Prozentwerte oder Fortschrittsanimation. |
| A7.2 | Während eines Laufs zum nächsten Film wechseln lassen, Batch in den Hintergrund bringen und erneut öffnen. Der Warnhinweis bleibt unverändert sichtbar, Batch-CAN arbeitet weiter und zeigt sämtliche Details. |
| A7.3 | Nach dem regulären Batch-Ende verschwindet der Warnhinweis. Die bekannte Abschlussmeldung erscheint, ohne Fokuswechsel. |

Die drei normalen Praxisprüfungen genügen. Abbruch/Bereinigung, Beendigungsschutz und A1–A6-Regressionsgruppen werden technisch nachgewiesen; keine erneute umfassende persönliche Abnahme verlangt. Die persönliche A7-Abnahme ist im Abschlussnachweis unten dokumentiert. Keine Veröffentlichung, kein Merge nach main, keine Installation. Cluster B bleibt ein eigener unveränderter Arbeitsauftrag.

## Technischer Prüfnachweis (29.12.2026)

- Release-Build der Solution: Version 2.0.0.79, 0 Fehler, 0 Warnungen. Ohne Paket-Restore oder Sicherheitsdatenabruf (`NuGetAudit=false`), Tool-Telemetrie deaktiviert. Keine Änderung der Paketabhängigkeiten.
- Gezielte App-Regression: **633/633 bestanden**, 0 Fehler, 0 übersprungen (Cutlist, CutToolLayoutTests, SerialBatchCutQueueTests, BatchCut, WindowGeometryPersistenceTests). Dateigrößen-Kompatibilität: weitere **5/5 bestanden**. Insgesamt **638/638**, TRX-Dateien `build79-a7.trx` und `build79-a7-size.trx`.
- Die beiden erweiterten WPF-Integrationstests (Batch sichtbar/ausgeblendet) prüfen den exakten Text, Fettschrift, rote Farbe, ausgeblendete Detailanzeige und fehlende Fortschrittsanimation. Bei Motor-/Auftragswechsel und zwei getrennt empfangenen Fortschrittswerten werden keine Änderungen der beobachteten Anzeigeeigenschaften im Hauptfenster festgestellt; Batch-Details und Fortschritt ändern sich weiterhin. Beendigungsschutz, Abschlussmeldung, deren Bedienung und ausbleibende Aktivierungswechsel sind mitgeprüft.
- Neuer Abbruchtest: Der Warnhinweis bleibt während der simulierten Bereinigung sichtbar, auch wenn der Batch bereits abgebrochen wurde; erst nach Ablauf der Bereinigung wechselt die Anzeige zum bisherigen Abschlussstatus.
- Unveränderte A6-Prüffassung: 684/684 Paketprüfsummen erneut bestätigt. CAN-Core, -Cutlists und -Media sowie die vier nativen libmpv-Bibliotheken byteidentisch. Kein echter Filmschnitt oder persönliche Sichtprüfung im Rahmen dieses technischen Nachweises; kein vollständiger Regressionstest aller Testprojekte.
- Portable-Prüffassung: `artifacts/prueffassung-2.0.0-build79-a7/Portable/CutAssistantNext.App.exe`; die Nachweise und Prüfsummen verbleiben im zugehörigen Paketordner. Die abgenommenen A1–A6-Fassungen werden nicht verändert.

## Persönliche Abschlussabnahme A7 (29.12.2026)

Der Anwender hat zur Portable-Prüffassung des Funktionscommits `a13e0a05b18ebd64cc8ea2702f38086bca9ec017` alle drei persönlichen Prüfpunkte ausdrücklich als erfolgreich gemeldet:

1. **OK:** Statischer roter Warnhinweis ohne Fortschrittsanimation im Hauptfenster.
2. **OK:** Batch in den Hintergrund bringen und erneut öffnen – Warnhinweis ruhig, Batch-Details vollständig.
3. **OK:** Nach Batch-Abschluss verschwindet der Warnhinweis; bisherige Abschlussmeldung erscheint.

**Ergebnis: 3/3 persönliche Prüfpunkte bestanden. Cluster A (A1–A7) ist im vereinbarten Umfang persönlich abgenommen.** Nicht ausdrücklich gemeldete Sonderfälle wie Abbruch/Bereinigung und Beendigungsschutz bleiben im Umfang der automatisierten Tests nachgewiesen und werden nicht zusätzlich als persönlich geprüft gewertet. Die geprüfte A7-Portable einschließlich ihres ursprünglichen Paketberichts bleibt unverändert; die nachträgliche Abnahme wird separat dokumentiert. Kein neuer Build, keine Testwiederholung, keine Veröffentlichung und kein Merge. Der separate Arbeitsauftrag für Cluster B bleibt unverändert.
