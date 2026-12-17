# Cut Assistant Next 2.0.0.74 – Persönlicher Abschluss Cluster G

**Datum 06.12.2026**

## Persönliche Abnahme

| Prüfblock | Ergebnis |
| --- | ---: |
| Machbarkeitsuntersuchung | 14/14 |
| Layout und Schnittmotor-Empfehlung | 8/8 |
| Workflow | 4/4 |
| Nachprüfung der Abschlusskorrekturen | 6/6 |
| **Gesamt** | **32/32** |

Die bestätigten Filmschnitte und die regulären Workflows sind im [Umsetzungsbericht](CAN-BUILD74-CLUSTER-G-UMSETZUNGSBERICHT-20261205.md#persönliche-praxistests) aufgeführt. Die letzte persönliche Rückmeldung bestätigt zusätzlich die korrigierte E-AC-3-Empfehlung bei *Geister der Weihnacht*, den bewussten Wechsel von otr-can auf Light nach Audioabbruch im Einzelbetrieb und in Batch-CAN sowie den korrigierten Speicherplatzhinweis. Bild, Ton, Schnittübergänge und Synchronität wurden in beiden Abläufen bestätigt.

| Protokoll | Inhalt |
| --- | --- |
| [Persönlicher Praxistest](artifacts/review-build74-cluster-g/qa/Integration-Build74/Persoenlicher-Praxistest-20261206.log) | Kontrollplayer und MP4Box-Teilbereiche aus der ersten persönlichen Prüfung |
| [Persönlicher Abschluss](artifacts/review-build74-cluster-g/qa/Integration-Build74/Persoenlicher-Abschluss-20261206.log) | 28 gesicherte Einträge zu Cutlists und Wiedergabe. Darunter der Wiener Korrekturschnitt, das erneute Öffnen der Light-Ausgabe und die späteren Katie-Fforde-Ausgaben |
| [Protokolle zu Einzel- und Batchbetrieb](artifacts/review-build74-cluster-g/qa/Integration-Build74/Einzel-und-Batch/Workflow-Ergebnis.log) | Technische Ausführung der drei Motoren und weiterer Aufträge nach einem Fehler |
| [Geister der Weihnacht – Motorprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/Swiss1-EAC3-motor.log) und [Frame-Nachweis](artifacts/review-build74-cluster-g/qa/Integration-Build74/Swiss1-EAC3-frames.json) | Technischer Schnitt und Kontrolle der Bildgrenzen zum AAC-/E-AC-3-Fall |
| [Katie Fforde – Motorprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/Katie-C1-motor.log) | Technischer Light-Lauf zum Referenzmaterial mit Audiolücke |

Die Anwendungsprotokolle weisen das Laden der Dateien und Cutlists nach. Die Entscheidungen im Audiopopup, Wechsel der Tonspur, Wiedergabequalität und Speicherhinweise sind persönliche Befunde. Interne Auftragsprotokolle der persönlichen Sitzung sind nur insoweit enthalten, wie sie in den gesicherten Dateien vorlagen.

## Letzte Layoutanpassung und E-AC-3-Nachweis

**Schnittprüfung erneut öffnen** hat in Standard zusätzlichen horizontalen Abstand zur Motorgruppe. Power-User 1 und 2 verwenden 16 logische Pixel oberhalb der Schaltfläche gegenüber 6 zwischen den Motoren. Die Änderung betrifft die Ränder der Schaltfläche und deren Behandlung im kompakten Layout. Der automatische Aufruf des Kontrollplayers wurde im Quellcode nicht geändert.

Bei E-AC-3 erreicht CAN jetzt die vorhandene Keyframe-Auswertung. MP4Box bleibt bei geeigneten Grenzen erste Empfehlung. Für abweichende Grenzen wird Light unabhängig von der E-AC-3-Fähigkeit des regulären otr-can angeboten. Bei nachgewiesener E-AC-3-Unterstützung erscheint reguläres otr-can gleichberechtigt mit dem Hinweis auf die mögliche Entscheidung zur Tonverarbeitung. Der technische Nachweis umfasst **25/25** Empfehlungs- und Werkzeugtests. [E-AC-3-Testprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-EAC3-Empfehlung.trx)

## Qualitätssicherung und Übergabe

- **173/173** Tests in der gezielten Schlussregression. Geprüft sind unter anderem die drei Ansichten, der Abstand und der Erhalt der Sichtbarkeit beim Layoutwechsel, Empfehlung, Audioentscheidung und Schnittprüfung. [Testprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Schlussregression.trx)
- Vorangegangene vollständige Regression mit **2.530/2.534** bestanden und 0 übersprungen. Vier bekannte NTFS-Fälle schlugen in der Entwicklungsumgebung fehl. Der persönliche Windows-11-Gegenlauf bestand anschließend mit 4/4. Alle drei Medienprozesstests bestanden den Gegenlauf. Der reguläre NuGet-Audit meldete keine bekannten Schwachstellen. [QA- und Dokumentationsabgleich](CAN-BUILD74-CLUSTER-G-QA-DOKUMENTATIONSABGLEICH-20261206.md)
- Die vier NTFS-Fälle wurden mit `-AclOnly` und SHA-256-Abgleich zum Build in der persönlichen Windows-11-Sitzung erfolgreich geprüft. Ergebnis **4/4**, Exitcode **0**. [Aufruf zur Gegenprüfung](docs/WINDOWS-11-GEGENPRUEFUNG-2.0.md#vier-offene-ntfs-fälle-mit-der-endgültigen-prüffassung)
- Der clusterübergreifende Abgleich führt A bis G mit Funktionen, Tests und Dokumentation. Cluster E ist als zurückgestellt gekennzeichnet. [Funktions-, Test- und Dokumentationsmatrix](docs/CAN-BUILD74-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md)

Die endgültige Cluster-G-Prüffassung trägt die Dateiversion **2.0.0.74**. Die übernommenen 25 Release-Dateien sind per SHA-256 abgeglichen. Der vorbereitete NTFS-Lauf verwendet sieben bytegleiche App- und Komponentenbibliotheken. In der Entwicklungsumgebung reproduzierte er die vier bekannten Fehler. [Dateiprüfsummen](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Prueffassung-SHA256.txt) · [ACL-TRX aus der Entwicklungsumgebung](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Gegenlauf-Finale-ACL/ACL.trx) Installation, Veröffentlichung und die Abnahme der späteren Release-Pakete stehen separat an. [Prüffassung](artifacts/review-build74-cluster-g/CutAssistantNext.App.exe)
