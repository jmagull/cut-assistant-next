# CAN 2.0 – Build 79 – C4-Abschluss

Persönlicher Praxistest: 30.12.2026. Übernahme in die Entwicklungsdokumentation: 31.12.2026.

- Funktionscommit: e20003b8ff9c00bb43eda0c1e9de9e38f9886442.
- Entwicklungsbranch: can/build79-cluster-a-batch.
- Prüffassung: artifacts/prueffassung-2.0.0-build79-c4/Portable/CutAssistantNext.App.exe (2.0.0.79).

## Persönliche Abnahme

Der Anwender hat die Bearbeitung einer vorhandenen eigenen Cutlist im Hauptfenster und in Batch-CAN persönlich erfolgreich erprobt und den Abschluss im Übergabetext bestätigt.

| Tatsächlich bestätigter Ablauf | Ergebnis |
| --- | --- |
| Kommentar „Test“ eingefügt und gespeichert; nach Video-Wechsel die ursprüngliche Cutlist erneut geöffnet | Bestanden |
| Kommentar gelöscht, Bearbeitungsdialog abgebrochen; vorher gespeicherter Kommentar weiterhin vorhanden | Bestanden |
| Redaktionelle Bearbeitung in Batch-CAN im persönlichen Praxisablauf | Bestanden, vom Anwender insgesamt als reibungslos bestätigt |

Keine pauschale Abnahme aller fünf empfohlenen Prüfpunkte behauptet. Nicht einzeln protokolliert sind die Prüfung sämtlicher Metadatenfelder, die bytegenaue Prüfung aller unveränderten Angaben im Realfall sowie ein echter erneuter Server-Upload und dessen Sitzungszähler. Die technischen Nachweise für Fremd-, Identitäts- und Änderungsschutz, unveränderte Schnittgrenzen, Batch-Freigabe und Revisionsupload bleiben gültig.

Die serverseitige Aktualisierung derselben Cutlist-ID ist weiterhin nicht nachgewiesen. Keine nicht verifizierten Update- oder Löschaufrufe und keine automatische Veröffentlichung.

## Technische Nachweise (unverändert aus dem Funktionsstand)

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen.
- Gezielte C4-Prüfung: 7/7 bestanden.
- Gezielte Regression: 789/789 bestanden (703 App, 80 Cutlists, 6 Core); keine Fehler oder übersprungenen Tests.
- Portable-ZIP: 693/693 Dateien verifiziert. Paketsatz: 701/701 SHA-256 bestätigt. Git-Bundle verifiziert.
- ZIP SHA-256: F765CD3721F4D159EDCF83A18E664C2935D9E56E1A6BDC9C933E2A7237BB8946.
- App-DLL SHA-256: 71512B0B9802F8C547EFBE00A5D30A4FEAC29FF3DB358B7DDD36FFC25D24235A.
- 106 Werkzeugdateien der Schnittmotoren, drei CAN-Kernbibliotheken und vier libmpv-Bibliotheken gegenüber der Vorgängerprüffassung byteidentisch.

C4 ist im persönlich bestätigten Umfang abgeschlossen. Die vollständige Release-Regression und finale Paket-/Setup-Abnahme bleiben offen. D1 (Auto-Batch-CAN) wird zunächst gemeinsam konzipiert; noch keine Implementierung. C2, C5 und LosslessCut-Import/Export bleiben offen.

[Detail-Prüfbericht](PRUEFHINWEISE-BUILD79-C4.md) · [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md) · [Prüfnachweisübersicht](PRUEFHINWEISE-BUILD79.md).

Nur Dokumentation; kein neuer Build, keine Paketierung, keine Installation, Veröffentlichung, kein Merge nach main. Build 77 und die abgenommene C4-Prüffassung bleiben unverändert.
Nachtrag 31.12.2026: Bei der weiteren persönlichen Prüfung stellte der Anwender den Wechsel zu „Cutlist erzeugen“ nach Änderung eines Schnittpunkts fest. Die [gemeinsame D1/C4-Nachkorrektur](PRUEFHINWEISE-BUILD79-D1-C4-FEINSCHLIFF.md) behandelt die eigene Cutlist weiterhin als bearbeitbar. Die vorherige redaktionelle Abnahme bleibt im dokumentierten Umfang gültig; persönliche Nachprüfung der Erweiterung offen.

Nachtrag 31.12.2026: Lokale Schnittkorrektur, Metadatenerhalt und erneuter Realfilmschnitt („Liftoff – Mit dir zum Mars“) persönlich erfolgreich. Eigene Server-Cutlist bei gleicher Aufnahme fälschlich als Vorlage erkannt; [gezielte Server-Nachkorrektur](PRUEFHINWEISE-BUILD79-C4-SERVER.md) 153/153 technisch bestanden. Persönliche Prüfung der eigenen Server-Cutlist am 31.12.2026 mit 4/4 bestätigten Prüfpunkten bestanden. C4 abgeschlossen.
