# Cut Assistant Next 2.0.0.74 – QA- und Dokumentationsabgleich Cluster G

**Stand 06.12.2026**

## Persönliche Abnahme

| Prüfung | Bestanden |
| --- | ---: |
| Machbarkeitsuntersuchung | 14/14 |
| Layout und Schnittmotor-Empfehlung | 8/8 |
| Workflow | 4/4 |
| Persönliche Nachprüfung der Abschlusskorrekturen | 6/6 |
| Gesamt | **32/32** |

Der [Umsetzungsbericht](CAN-BUILD74-CLUSTER-G-UMSETZUNGSBERICHT-20261205.md#persönliche-praxistests) führt die Filmschnitte vom 05. und 06.12.2026 und die abschließenden Prüfungen auf. Dazu gehören der Batch mit drei Motoren, der Korrekturschnitt von *Weihnachten in Wien*, die erneut geöffnete Schnittprüfung, der AAC-/E-AC-3-Spurwechsel bei *Geister der Weihnacht* und der Panem-Test mit neun Schnittbereichen und interner Scrollleiste. Die persönlich bestandenen Filmschnitte wurden für diesen Abschlusslauf nicht wiederholt.

## Release-Build und Regression

Der Release-Build verwendet `CanBuildNumber=74` und schließt mit **0 Warnungen und 0 Fehlern** ab. Die vollständige Solution-Regression lief mit installierten MP4Box-, FFmpeg- und ffprobe-Werkzeugen und damit einschließlich der nativen MP4Box-Tests.

| Testsuite | Bestanden | Fehlgeschlagen | Übersprungen |
| --- | ---: | ---: | ---: |
| Core | 221 | 0 | 0 |
| Media | 422 | 0 | 0 |
| App | 1.807 | 4 | 0 |
| Cutlists | 80 | 0 | 0 |
| Gesamt | **2.530** | **4** | **0** |

Die Abschlussregression prüft Light unter anderem als ausdrücklich gewählten Einzel-Fallback, die unveränderte Schnittanforderung, die Ablehnung einer nicht verfügbaren Option und die Einreihung für den nächsten Batch-Start. WPF-Tests prüfen die Dialogoptionen, den Abstand der Motorschaltflächen und den mehrzeiligen Empfehlungstext. Ein Speichertest vergleicht Arbeits- und Zielbedarf der neuen Light-Beschreibung mit der vorherigen Null-PCM-Berechnung. [Buildprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Release-Build.log) · [Regressionsprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Gesamtregression.log)

### Nachprüfung der E-AC-3-Empfehlung

Nach dem persönlichen Befund mit *Geister der Weihnacht* wurde die Empfehlungslogik korrigiert. Alle 25 gezielten Empfehlungs- und Werkzeugtests bestanden. Die Fälle umfassen AAC mit E-AC-3, reines E-AC-3, passende und abweichende Keyframes sowie getrennt verfügbare Motoren. Die vollständige Regression oben dokumentiert den vorangegangenen Abschlusslauf. [Gezielter Testlauf](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-EAC3-Empfehlung.trx)

## Gegenlauf der sieben bekannten Umgebungsfälle

Der vorhandene Gegenlauf bestätigte den SHA-256-Abgleich von sieben Produkt- und Testbibliotheken. Alle drei Medienprozesstests bestanden, sowohl in der Gesamtregression als auch separat. Vier Tests für die tatsächliche Wirkung gesetzter NTFS-Zugriffsbeschränkungen schlagen in dieser Entwicklungsumgebung reproduzierbar fehl.

| Umgebungsfall | Ergebnis im separaten Gegenlauf |
| --- | --- |
| Automatisches Cutlist-Speichern bei gesperrtem Ordner | Fehlgeschlagen. Die erwartete Ausnahme blieb aus. |
| Ausgabeziel bei gesperrtem Ordner | Fehlgeschlagen. Die erwartete Ausnahme blieb aus. |
| Arbeitsordner ohne Schreibzugriff | Fehlgeschlagen. Die erwartete Ausnahme blieb aus. |
| Arbeitsordner ohne Lesezugriff | Fehlgeschlagen. Die Größenabfrage lieferte 0 statt eines nicht verfügbaren Werts. |
| Abbruch beendet den gestarteten Medienprozess | Bestanden |
| Werkzeugprobe liest beide Ausgabeströme und meldet den Exitcode | Bestanden |
| Gleichzeitiges Lesen umfangreicher Werkzeugausgaben | Bestanden |

Der Launcher protokollierte außerdem eine verweigerte Service-Control-Manager-Abfrage von `dotnet --info`. Die sieben Testfälle wurden dennoch ausgeführt. Der persönliche Gegenlauf in einer regulären lokalen Windows-11-Sitzung wurde am 06.12.2026 mit **4/4** und Exitcode **0** abgeschlossen. [Persönlicher ACL-Nachweis](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Persoenlicher-NTFS-Gegenlauf-20261206/ACL.trx) [Gegenlaufprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Gegenlauf.log) · [Hashabgleich](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Gegenlauf-Umgebung/Bibliotheken.csv)

## NuGet-Audit

Wiederherstellung mit aktiviertem NuGet-Audit und Prüfung aller Abhängigkeitsebenen erfolgreich. Die anschließende Abfrage der direkten und transitiven Pakete meldete für alle elf erfassten Projekte gemäß NuGet.org keine bekannten anfälligen Pakete. [Wiederherstellungsprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-NuGet-Audit.log) · [Paketprüfung](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-NuGet-Pakete.log)

## Dokumentation und Prüffassung

| Dokumentation | Abgleich |
| --- | --- |
| [Projekt-README](README.md) und [Dokumentations-README](docs/README.md) | Build-74-Status, persönliche Abnahme und Light als ausdrücklich wählbare Alternative |
| [Nutzeranleitung](docs/NUTZERANLEITUNG.md) | Verhalten bei Audioabbruch im Einzel- und Batchbetrieb sowie Kontrolle von Bild, Ton und Synchronität |
| [Funktionsdokumentation](docs/CAN-2.0-FUNKTIONEN.md) und [Batch-Dokumentation](docs/BUILD63-BATCH-CAN-WPF.md) | Abgrenzung von Paketkopie und Audioreparatur sowie erneute Einreihung |
| [Windows-11-Abnahme](docs/WINDOWS-11-ABNAHME-2.0.md) und [Gegenprüfung](docs/WINDOWS-11-GEGENPRUEFUNG-2.0.md) | Build 74, bestätigte persönliche Cluster-G-Prüfungen, gezielter Kontrolltest und separat ausstehende Paketabnahme |
| [Danksagung](docs/DANKSAGUNG.md) | Credits, README-Dateien und Nutzeranleitung auf neutrale Formulierungen geprüft |

Die aktualisierte Prüffassung liegt unter `artifacts\review-build74-cluster-g\CutAssistantNext.App.exe`. Alle 25 Publish-Dateien wurden mit dem Ziel abgeglichen. Der native otr-can-Motor stimmt mit seinem vorhandenen Herkunftsnachweis überein. Der persönliche Kontrolltest ist abgeschlossen. Die [persönliche Windows-11-Gegenprüfung](docs/WINDOWS-11-GEGENPRUEFUNG-2.0.md#vier-offene-ntfs-fälle-mit-der-endgültigen-prüffassung) der vier ACL-Fälle ist bestanden. [Abschlussbericht](CAN-BUILD74-CLUSTER-G-ABSCHLUSSBERICHT-20261206.md) · [Clusterübergreifende Matrix](docs/CAN-BUILD74-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md) [SHA-256-Dateiliste der Prüffassung](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Prueffassung-SHA256.txt)
