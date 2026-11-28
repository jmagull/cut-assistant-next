# Cut Assistant Next 1.0.3 Build 63 – Abschluss und Paketprüfung

Stand vom 21.11.2026. Lokale Windows-11-Prüffassung im Zweig `codex/build63-next` mit Dateiversion **1.0.3.63**. Die stabile Veröffentlichung ist Build 62. Die Veröffentlichung von Build 63 erfordert eine separate Freigabe. Dieser Bericht enthält die Ergebnisse der ersten Portable-Prüffassung. Der abschließende Paketbericht liegt bei den drei endgültigen Paketen.

## Persönliche Praxistests unter Windows 11

Der Anwender prüfte den Funktionsstand `4c37499` mit echten Filmen und beiden Schnittmotoren. Die darauf basierende Portable-Prüffassung `37d3492` startete unter Windows 11 und absolvierte zwei weitere MP4Box-Schnitte. Die Größe des Batch-Fensters wurde nach vollständigem Neustart wiederhergestellt.

| Prüfbereich | Persönliches Ergebnis |
| --- | --- |
| Dynamische Tooltips und Batch-Fenster | Vier Schnitt-Tooltips mit Standard- und individuellen Belegungen korrekt. Batch-CAN über **Werkzeuge** erreichbar. Alle vier Spalten, Auftragsdaten und Protokolle gut lesbar. |
| Cutlists | Bei fehlender passender Datei öffnet sich der vorhandene Speicherdialog. Eine passende, bereits gespeicherte Cutlist wird wiederverwendet. Das lokale Speichern einer fremden Cutlist, ihr späterer Bewertungsdialog und der vollständige Cutlist-Pfad im Batch-Protokoll wurden bestätigt. |
| Neun-Aufträge-Batch | Acht erfolgreiche Schnitte und acht persönliche Freigaben. Ein otr-can-Auftrag mit E-AC-3-Befund unter **Entscheidung erforderlich**. Die übrigen Aufträge liefen weiter. Der Status vor Freigabe zeigte 0 wartend, 8 zu prüfen, 1 Entscheidung, 0 Fehler, 0 Abbrüche. |
| Zielkonflikt | Bei **Doc S02E22 – Leben, Tod und Liebe** blieb die vorhandene MP4Box-Ausgabe erhalten. Mit **Anderes Ziel …** ließ sich der otr-can-Auftrag neu einreihen. Motor, Cutlist, drei Behaltebereiche und das Protokoll des vorherigen Versuchs blieben erhalten. Der neue Schnitt wurde gestartet. |
| Schnittprüfung und Laufanzeige | Die hervorgehobene Schaltfläche öffnete die vorhandene Schnittprüfung. Nach ausdrücklicher Freigabe verschwand der Eintrag aus der Prüfliste, und die Datei blieb erhalten. Roter Warnhinweis, Auftragsnummer, Film, Motor, Arbeitsphase, Fortschrittsanzeige und Hinweise zur Sitzung waren sichtbar. |
| Beenden-Dialog | Die Anzeige des Dialogs und seine beiden eindeutig benannten Aktionen wurden bestätigt. |

Das vom Anwender übermittelte Praxisprotokoll zum MP4Box-Schnitt von **Doc S02E22** zeigt drei Segmente, Zusammenfügen, die sichere Dateiübernahme, `Fertig.` und das Bereinigen des TEMP-Arbeitsordners. Die häufig wiederholte Kopiermeldung betraf die Protokollanzeige.

## Protokollanzeige und Datensicherheit

Die Batch-Protokollansicht fasst direkt aufeinanderfolgende identische Fortschrittsmeldungen in einer Zeile zusammen. Bei Messwerten zeigt die Zeile den letzten gemeldeten Prozentwert dieses Durchlaufs. Eine Diagnose- oder Fehlerzeile unterbricht die Folge und bleibt vollständig sichtbar. Ohne Messwert zeigt die laufende Fortschrittsleiste Aktivität. Messung, temporäre Zielkopie, Prüfung und abschließende Dateiübernahme verwenden denselben Code wie zuvor.

Beim Einreihen vergleicht CAN den aktuellen Schnittplan mit einer dauerhaft gespeicherten Cutlist. Der vorhandene sichere Schreibvorgang schützt bestehende Dateien durch ausdrückliche Überschreibbestätigung. Nach erfolgreichem Einreihen enthält der Auftrag bereits die aufgelösten Schnittdaten und nutzt den Cutlist-Pfad für die Protokollanzeige. Die Auftragsliste existiert für die Dauer der CAN-Sitzung. Beim Schließen oder bei einem ungeplanten Ausfall geht die Liste verloren. Gespeicherte Cutlists können wieder geladen werden. Der erneute Lesevorgang und der bytegleiche Erhalt einer gespeicherten Cutlist nach kontrolliertem Abbruch sind automatisiert geprüft.

## Erneute technische Prüfung

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build von CAN und nativem Batch-Harness | 0 Fehler, 0 Warnungen |
| CAN Core | 200/200 |
| CAN Cutlists | 80/80 |
| CAN Media einschließlich nativer MP4Box-Integration | 421/421 |
| CAN App | 1.601/1.605 |
| **CAN gesamt** | **2.302/2.306**, 0 übersprungen |
| Spotlight-CAN separat | 78/78 |
| Nativer Batch | Drei geprüfte Ausgaben mit beiden Motoren. Nach dem erwarteten Fehler bei fehlender Quelle wurde der nächste otr-can-Auftrag erfolgreich ausgeführt. Quelle unverändert, TEMP bereinigt. |

Die vier ACL-Fehlschläge entsprechen dem Build-62-Referenzlauf in derselben Sandbox. Für Build 62 wurden diese Fälle unter regulärem Windows 11 erfolgreich wiederholt. Die vier Tests sind in der aktuellen CAN-Suite enthalten. Ein neuer externer Build-63-ACL-Lauf steht aus.

Die WPF-Prüfungen bestätigen die kompakte Fortschrittsausgabe einschließlich 100 Prozent und den Erhalt gleicher technischer Diagnosezeilen. Sie prüfen das Ablehnen des Beendens bei laufendem Batch, den kontrollierten Abbruch über den Aufräumpfad des Hauptfensters, den ausbleibenden Start wartender Aufträge und eine leere Liste in einer neu erzeugten Batch-Fensterinstanz. Fertige Ausgaben und gespeicherte Cutlists bleiben erhalten. Die Prüfung zur Fenstergeometrie bestätigt Speichern beim Ausblenden und Wiederherstellen in einer neuen WPF-Fensterinstanz. Das manuelle Neustartverhalten auf dem persönlichen Monitoraufbau bleibt ein eigener Prüfschritt.

Die TRX-Nachweise liegen im Build-63-Arbeitsbaum unter `.build/batch-closeout-verified` und `.build/batch-closeout-spotlight-results`, die vier nativen Auftragsprotokolle unter `.build/batch-closeout-native`. Der Vergleichslauf für die ACL-Tests liegt unter `.build/test-results/Build62-Baseline-ACL.trx`.

## Portable-Paketprüfung

Die **lokale Portable-Prüffassung für Windows x64** liegt unter `artifacts/review-1.0.3-build63-20261121` im Projekthauptordner. Das Archiv enthält die Release-Binärdateien aus dem Teststand, libmpv, den vorhandenen otr-can-Motor, Lizenzhinweise und Startanweisungen. Ein Setup gehört zu dieser lokalen Paketprüfung nicht.

| Merkmal | Nachweis |
| --- | --- |
| Archiv | `CutAssistantNext-1.0.3-Build63-win-x64-Prueffassung.zip` |
| Größe | 25.671.468 Bytes |
| SHA-256 | `6F8560296A53307708F38AD2296EBFF5063240FDA7FE18576CD357646C955B5F` |
| Dateimanifest | Alle 250 Dateien nach dem Entpacken per SHA-256 bestätigt. |
| Getestete Produktbibliotheken | Sieben App-, Core-, Cutlists-, Media- und Spotlight-DLLs bytegleich mit den Bibliotheken im CAN-Testausgabeverzeichnis. |
| Native Bestandteile | Vier native libmpv-DLLs und `otr_can.exe` bytegleich mit Build 62. |
| Dateiversion und Laufzeit | **1.0.3.63**, gemeinsames .NET 10 und Windows Desktop Framework. Medienwerkzeuge FFmpeg, ffprobe, FFMS2 und MP4Box werden extern konfiguriert. |
| Archivierter Build 62 | SHA-256-Vergleich für Setup, Portable-ZIP und Quellarchiv bestanden. |

Nachweise im Paketordner sind `SHA256SUMS.txt`, `PORTABLE-FILES.sha256` und `PAKETPRUEFUNG.json`.

## Offene persönliche Prüfungen

1. Die endgültigen Pakete prüfen. Zur Setup-Abnahme gehören Neuinstallation, Upgrade mit vorhandenen Belegungen und Deinstallation in einer separaten Windows-11-Umgebung.
2. Bei laufendem Testauftrag **Nein, CAN geöffnet lassen** wählen. Danach separat **Ja, Batch beenden und CAN schließen** wählen. Nach dem Neustart die leere Liste, die weiterhin ladbare Cutlist und eine bereits fertige Ausgabe prüfen.
3. Den Speicherdialog abbrechen und den Ablauf nach einer geänderten Schnittgrenze prüfen, falls diese beiden automatisiert getesteten Fälle auch persönlich bestätigt werden sollen. Das Ergebnis des zusätzlich eingereihten otr-can-Schnitts für **Doc S02E22** steht aus.

Allgemeine E-AC-3-Unterstützung für otr-can und Namensmaske II mit Experten-Skriptsprache sind getrennte zukünftige Arbeitspakete. [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md)
