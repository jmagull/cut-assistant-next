# Build 79 – Cluster A: persönliche Abnahme

Stand: 29.12.2026. Portable-Prüffassung 2.0.0.79, auf Grundlage des veröffentlichten Build 77 (`cbafb85896fa70d3c00ff94f4f5ede56ec5d1d77`), ohne Übernahme von Build 78. Keine Änderung der MP4Box-, otr-can- oder otr-can-Light-Schnittlogik. Keine Installation oder Veröffentlichung.

## Kompakte Checkliste

| Punkt | Persönlicher Test | Erwartung |
| --- | --- | --- |
| A1 | Mehrere Filme einreihen und einen Batch starten. Während des Schnitts Auftragskarten in verschiedenen Spalten auswählen, die Liste und das Protokoll scrollen und das Fenster beobachten. | Status, Fortschritt und Farben bleiben aktuell und ruhig. Unbeteiligte Karten, Auswahl, Fokus und Scrollposition werden nicht unnötig zurückgesetzt; ein beendeter Auftrag wechselt korrekt die Spalte. Keine automatische Auswahl zur Freigabe. |
| A2 | Mindestens zwei unterschiedliche, eigene, noch nicht hochgeladene Cutlists zu persönlich freigegebenen Filmen in „Erledigt“ per Strg/Umschalt auswählen und Upload anklicken. Zuerst mit Nein abbrechen, anschließend erneut bewusst bestätigen. | Kein Versand bei Nein. Bei Ja genau eine gemeinsame Bestätigung; Ergebnisse und Protokolle den Aufträgen zugeordnet. Bereits hochgeladene Fassungen werden nicht erneut gesendet. |
| A3 | Den bewusst bestätigten Upload aus A2 beobachten. | Erfolgreiche Übermittlung wird im vorhandenen Statusbereich ohne zusätzliches OK-Fenster bestätigt. Sitzungszähler steigt ausschließlich nach bestätigtem Erfolg. Fehler bleiben verständlich hervorgehoben und der betreffende Auftrag kann erneut bearbeitet werden. Kein künstlicher Serverfehler für die persönliche Abnahme erforderlich. |
| A4 | Freigegebene Filme in „Erledigt“ und mindestens einen noch ungeprüften Film in „Prüfen“ belassen. „Erledigte entfernen“ anklicken. | Nur die erledigten Auftragseinträge verschwinden. Kein Löschen von Film- oder Cutlist-Dateien, kein automatischer Upload, keine Bewertung. Offene Aufträge bleiben; Sitzungszähler bleiben erhalten. |
| A5 | Während eines Schnitts „In den Hintergrund“ anklicken. Aus dem Hauptfenster Batch-CAN erneut öffnen; nach Schnittende nochmals aus- und einblenden. | Schnitt läuft durch, Batch-Sitzung mit Aufträgen, Status und Protokollen bleibt erhalten. Die Anwendung selbst wird nicht beendet. |

## Persönliche Abnahme (29.12.2026)

Der Anwender hat die folgende persönliche Abnahme der Portable-Prüffassung 2.0.0.79 zum Funktionscommit `e9da2232b9a02371a8bd4961b89b8e14d684632a` ausdrücklich gemeldet:

- **OK: A1** – Mehrere Filme schneiden und Statusbereiche auf Flackern prüfen.
- **OK: A2** – Mehrere Cutlists auswählen und gemeinsam bestätigt hochladen.
- **OK: A3** – Erfolgsmeldungen ohne zusätzlichen OK-Klick prüfen.
- **OK: A4** – Erledigte Aufträge gemeinsam entfernen; Dateien und offene Aufträge kontrollieren.
- **OK: A5** – Während des Schnitts in den Hintergrund wechseln und Batch-CAN erneut öffnen.

**Ergebnis: 5/5 persönliche Prüfpunkte bestanden; Cluster A persönlich abgenommen.** Insbesondere ist die Flackerprüfung im persönlichen Mehrfilm-Praxisbetrieb damit positiv bestätigt. Nicht einzeln gemeldete technische Sonderfälle werden weiterhin nur im Umfang der automatisierten Nachweise ausgewiesen. Die bereits geprüften Binärdateien und die ursprüngliche Paketdokumentation bleiben unverändert; die nachträgliche Abnahme wird separat dokumentiert. Keine Release-Freigabe, kein Merge nach main und keine Freigabe zur Implementierung von Cluster B aus dieser Rückmeldung ableiten.

## Technische Umsetzung und Abgrenzung

- Die fünf bestehenden `ObservableCollection`-Instanzen bleiben gebunden; Karten werden nur beim notwendigen Zustandswechsel in eine andere Spalte versetzt. Der Aktualisierungstakt bleibt bei 160 ms. Unveränderte Zähler-`Run`-Objekte und Farben bleiben erhalten, Status-/Protokolländerungen werden gezielt ausgewertet. Für ein gleichbleibendes Protokoll werden Textauswahl und Scrollposition bei Textänderung wiederhergestellt.
- Die Mehrfachauswahl in „Erledigt“ ist von der persönlichen Sammelfreigabe in „Prüfen“ getrennt. Es werden nur freigegebene Aufträge mit hochladbarer Fassung erfasst; identische Fingerprints werden nicht doppelt angeboten. Die bestätigten Fassungsobjekte werden vor jedem Versand erneut geprüft. Die bestehende Serverkonto-, Herkunfts- und Uploadhistorienprüfung bleibt im unveränderten Versandpfad. Teilfehler beeinflussen andere Aufträge nicht. Zusammenfassung und Auftragsprotokoll enthalten die Ergebnisse; kein echter Serverupload im automatisierten Test.
- „Erledigte entfernen“ arbeitet ausschließlich auf den sichtbaren freigegebenen Einträgen, entsprechend dem bisherigen individuellen Entfernen. Sicherheitshalber bleibt die Aktion während Schnitt, Überarbeitung, Freigabe oder aktiver Serverübertragung gesperrt. Die Sitzungshistorie wird nicht gelöscht.
- Schon Build 77 blendete das Batch-Fenster beim Schließen aus. Die Schaltfläche macht diesen Ablauf nun ausdrücklich sichtbar. Fensterschließkreuz, Wiederöffnung und das geschützte Beenden der gesamten Anwendung behalten ihre bisherige Semantik.
- Keine Änderung am separaten Upload-Dialog im Hauptfenster; dieses Arbeitspaket beschränkt sich auf Batch-CAN. Keine Übernahme von Cluster B oder anderen Merkliste-Punkten.

## Automatisierte Nachweise (29.12.2026)

- Release-Build der Solution: erfolgreich, 0 Fehler, 0 Warnungen. Version 2.0.0.79; bestehende Paketversionen und Lockfiles unverändert. Offline-Restore aus vorhandenem NuGet-Cache, ohne neuen Sicherheitsdatenabruf (`NuGetAudit=false`).
- Gezielter App-Regressionslauf: **232/232 bestanden**, 0 Fehler, 0 übersprungen (TRX `build79-cluster-a-final.trx`). Filter: CutToolLayoutTests, SerialBatchCutQueueTests, CutlistUpload, CutlistRating, BatchCut, WindowGeometryPersistenceTests.
- Neue Tests: stabile Zähler-Inlines und Auswahl bei zeitlich überlappenden Auftrags-/Fortschrittsereignissen, Erhaltung der Protokoll-Textauswahl, Hintergrund/Wiederöffnung derselben Sitzung; einmalige Sammelbestätigung, Nein ohne Versand, unabhängiger Teilfehler, geänderte Fassung nach Zustimmung, nicht ausgewählte und ungeprüfte Aufträge, Sitzungszähler, gemeinsames Entfernen ohne Dateilöschung. Vorhandener Test zu laufenden Serveraktionen prüft nun auch die Sperre des gemeinsamen Entfernens.
- Zwischenläufe: fehlender expliziter NuGet-Cachepfad beim ersten Offline-Restore korrigiert; zwei Compilerfehler im neuen Test wegen eines falschen Progress-Konstruktors korrigiert; erster gezielter Lauf 231/232, ein neuer WPF-Test startete die asynchrone Operation ohne Dispatcher-Synchronisationskontext. Testaufruf nach bestehendem Testmuster korrigiert, abschließender Gegenlauf 232/232 grün. Keine abgeschwächte Produktionsprüfung.
- Kein vollständiger Regressionstest aller Testprojekte verlangt oder durchgeführt. Schnittmotoren und Originalschutz sind nicht verändert. Der nachfolgende persönliche Realfilm- und Upload-Praxisnachweis ist oben separat dokumentiert; keine erneute Kompilierung oder Testwiederholung zur Dokumentation der Abnahme.

## Ergänzung A6 – Abschluss (29.12.2026)

Die nachträglich freigegebene A6-Ergänzung wurde nach der Korrektur der zusätzlichen Cutlist-Rückfragen ebenfalls mit 5/5 persönlichen Nachprüfpunkten abgenommen (alle vier Einstellungskombinationen und Persistenz nach CAN-Neustart). Gezielte automatisierte Regression des aktuellen Funktionsstands: 637/637 bestanden. Siehe [A6-Abnahmenachweis](PRUEFHINWEISE-BUILD79-A6.md). Damit ist Cluster A (A1–A6) im vereinbarten Umfang persönlich abgeschlossen. Die ursprüngliche A1–A5-Prüffassung und die beiden A6-Prüffassungen bleiben unverändert erhalten. Cluster B ist noch nicht freigegeben.

## Ergänzung A7 – Abschluss (29.12.2026)

Die reduzierte Batch-CAN-Statusanzeige im Hauptfenster wurde mit 3/3 persönlichen Praxisprüfungen abgenommen: statischer roter Warnhinweis ohne Fortschrittsanimation, Hintergrundbetrieb mit vollständigen Batch-Details bei Wiederöffnung sowie Rückkehr zur bisherigen Abschlussmeldung. Gezielte automatisierte Regression des A7-Funktionsstands: 638/638 bestanden. Siehe [A7-Abnahmenachweis](PRUEFHINWEISE-BUILD79-A7.md). Cluster A (A1–A7) ist im vereinbarten Umfang persönlich abgeschlossen; sämtliche bisherigen Prüfstände bleiben erhalten. Der separate Arbeitsauftrag für Cluster B bleibt unverändert.

Bei der ausdrücklichen Gesamtabnahme vor Cluster B wurde A6 auf 6/6 persönliche Prüfpunkte vervollständigt (zusätzlich direktes Laden einer lokalen Cutlist; die vier Einstellungen und Neustart waren bereits bestätigt). Die dezenten Hinweise im Hauptfenster wurden ausdrücklich akzeptiert. A7 bleibt mit 3/3 abgenommen. Der erste Abnahmecommit A7 und seine Originalpakete bleiben unverändert gesichert. Hiermit ist Cluster A vollständig abgeschlossen; Cluster B ist nun ausdrücklich zur Umsetzung freigegeben.
