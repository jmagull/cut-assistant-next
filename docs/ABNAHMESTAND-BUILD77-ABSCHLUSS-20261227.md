# CAN 2.0 – Build 77 – Persönlicher Entwicklungsabschluss

Stand: 27.12.2026 · Build 2.0.0.77 · unveröffentlicht.

**Konsolidierungsnachtrag (27.12.2026):** Der nachfolgende persönliche Abnahmestand ist unverändert. Der Anwender hat anschließend die Konsolidierung ohne Funktionsänderungen freigegeben. Der vollständige Release-Regressionslauf auf dem abgenommenen Quellstand ist mit 2.708/2.708 Tests, 0 Fehlern und 0 übersprungenen Tests erfolgreich; auch die zuvor offenen ACL- und Prozessfälle und die native MP4Box-Matrix sind enthalten. [Aktueller technischer Konsolidierungsnachweis](CAN-BUILD77-KONSOLIDIERUNG-20261227.md). Historische Resultate und nicht gesondert berichtete persönliche Einzelprüfungen bleiben unverändert dokumentiert. Keine erneute umfassende persönliche Testserie erforderlich; Paketierung und Veröffentlichung noch nicht freigegeben.

**Funktional abgeschlossen.** Der Anwender hat die letzte Nachkorrektur der Spaltenbreiten nach vollständigem CAN-Neustart erfolgreich geprüft und bestätigt damit die persönliche Abnahme beider abschließenden Usability-Korrekturen. Der persönliche Abnahmeabschnitt von Build 77 ist abgeschlossen. Ausdrücklich noch keine Konsolidierung, neue Paketierung, Veröffentlichung oder Zusammenführung mit main; auf den nächsten Auftrag warten.

Unveränderter persönlich abgenommener Funktionscommit: `882d5d160c5610eff851f8d90f01f01834296c20` (Branch `can/cluster-a-otr-can-light`).

## Persönliche Abnahmen und technische Ersatznachweise

Die folgenden Angaben verweisen auf die vorhandenen Einzelnachweise, ohne deren historischen Prüfstand umzudeuten. Die ausdrückliche Gesamtabnahme ist keine nachträgliche Bestätigung einzeln nicht berichteter Details.

| Arbeitspaket | Bestätigter Umfang | Einzelnachweis |
| --- | --- | --- |
| Cluster A – Tonfehlerdialog / otr-can Light | „Bon Appetit“: 50-fps-Spur-Abwahl und anschließender framegenauer Schnitt. „Furiosa Teil 1“: erfolgreicher Mehrspur-Gegenlauf mit identischen Paket-/Framezahlen zu Build 76. Vereinheitlichter Tonfehlerdialog einzeln und in Batch-CAN persönlich gesichtet und akzeptiert. Nicht einzeln persönlich bestätigte Dialog- und Abbruchvarianten technisch abgedeckt. | [Cluster A](PRUEFHINWEISE-BUILD77-CLUSTER-A.md) |
| B1/B2 – Cutlists laden und speichern | 20.12.: Lokale und Server-Cutlists ohne OK-Dialog laden, dezente Lade-/Speicheranzeige, 25→50-fps-Umrechnung samt Warnhinweis, Überschreibschutz Nein/Ja, Schutz ungesicherter Arbeit. Fremd-Cutlist-Überschreibschutz im späteren B3/B9-Fall 8 persönlich nachgewiesen. | [B1/B2](PRUEFHINWEISE-BUILD77-B1-B2.md) |
| B3/B9 – Batch-CAN-Speicherstandard | 20.12.: alle 11 persönlich abgearbeiteten Prüfpunkte erfolgreich: Nachfragen, lokal speichern, direkt einreihen, Vorrang lokaler Cutlist, ungesicherte Änderungen, Speicherpflicht, Original einer fremden Cutlist, manuelles Speichern, Einstellungsabbruch und Regression. Nicht separat geprüfte Details bleiben als solche gekennzeichnet. | [B3/B9](PRUEFHINWEISE-BUILD77-B3-B9.md) |
| B4/B5/B6 – Kontrollplayer, Fenster, Freigabe | 9/14 (Nr. 1–9) persönlich erfolgreich. Nr. 10 ausschließlich technisch akzeptiert, keine Diagnosefassung oder künstlicher persönlicher Fehlerfall. Optische Nachprüfung Nr. 9, Nr. 13/14 technisch bzw. durch vorhandene Praxis ausreichend belegt. Nr. 11/12: Schutzlogik technisch nachgewiesen; vollständiger natürlicher Batch-Korrekturablauf nicht gesondert persönlich gemeldet. Diese Detailnachweislücke bleibt transparent; der Anwender erklärt den funktionalen Entwicklungs- und persönlichen Abnahmeabschnitt insgesamt abgeschlossen. | [B4/B5/B6](PRUEFHINWEISE-BUILD77-B4-B5-B6.md), [KISS-Abnahme 22.12.](ABNAHMESTAND-BUILD77-KISS-20261222.md) |
| FFmpeg – „Das Reich der Sonne“ | Vergleich mit FFmpeg-Git-Build `2d91dece3c` vom 21.12.: nach ausdrücklicher AC3-Abwahl erfolgreicher Light-Schnitt und bestandene Paket-/Zeitstempelverifikation; mit älterem Build `615b07170e` kontrollierter Abbruch bei der Arbeitskopie, MP4Box-Fallback persönlich kontrolliert. Werkzeugkompatibilitätsnachweis, keine gesonderte B4/B5/B6-Freigabe. | [AAC-Vergleich](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md) |
| P1 – Bildzeit-Fallback | Zusammengefasste sechs Praxisfälle (Gletschergrab, Star Wars, Ein Kronprinz zu Weihnachten, Bon Appetit, ausdrückliche Alternative und betroffener Batch-Auftrag) per „alles check :-)“ bestätigt. Nicht einzeln gemeldete Untervarianten nicht persönlich gezählt. | [Bildzeit-Fallback](PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md), [Analyse](PRUEFBERICHT-BUILD77-GLETSCHERGRAB-20261222.md) |
| B7 – Freiwillige Bewertung und Abschlusslogik | Zwei Filme geschnitten, geprüft, freigegeben und bewertet; Bewertungen auf cutlist.at angekommen. Anschließend Abschlusskorrektur persönlich erfolgreich geprüft und abgenommen. Freiwillige Bewertung und Upload bleiben getrennt; Tableau ersetzt spätere Anzeige. | [B7](PRUEFHINWEISE-BUILD77-B7.md), [Abschlusskorrektur](PRUEFBERICHT-BUILD77-B7-ABSCHLUSSLOGIK-20261226.md) |
| B8 – Sammelfreigabe | 27.12.: ausdrücklich persönlich erfolgreich getestet und abgenommen; keine gesondert nicht gemeldeten Detailfälle als bestanden behauptet. | [B8](PRUEFHINWEISE-BUILD77-B8.md) |
| Batch-CAN-Tableau | 27.12.: persönlich abgenommen, Spalte „Erledigt“, farbliche Kennzeichnungen, blaue Auswahlfarbe, erweiterte Statuszeile, bewusst neutrale Zustände. | [Tableau](PRUEFHINWEISE-BUILD77-TABLEAU.md) |
| Erneuter Upload korrigierter eigener Cutlists | 27.12.: persönlich erfolgreich getestet und abgenommen. Keine darüber hinausgehenden einzelnen Servervarianten unterstellt. | [Upload-Korrektur](PRUEFHINWEISE-BUILD77-UPLOAD-KORREKTUR.md) |
| Dateiname im Statuskasten | Persönlich markiert und kopiert; erfolgreich abgenommen. Kopierfunktion beim späteren Spaltenbreiten-Fix unverändert. | [Usability](PRUEFHINWEISE-BUILD77-USABILITY.md) |
| Spaltenbreiten im Tastenkürzel-Dialog | Erste persönliche Prüfung nach Neustart nicht erfolgreich. Nachkorrektur auf Basis gemessener WPF-Breiten im Funktionscommit `882d5d1`; Speicherung nach CAN-Neustart ausdrücklich persönlich erfolgreich bestätigt, abgenommen. Kein separater Bericht eines wiederholten Abbrechen-Sonderfalls. | [Nachkorrektur](PRUEFHINWEISE-BUILD77-SPALTENBREITEN.md) |

## Technischer Stand – getrennt von persönlicher Abnahme

Kein neuer Build oder Testlauf im Rahmen dieses Abschlusses. Die vorhandenen Nachweise gehören zu ihren jeweils angegebenen Funktionsständen und werden nicht zusammengerechnet.

| Vorhandener Nachweis | Ergebnis |
| --- | --- |
| P1 (22.12.), vollständige Regression | 2.693 gesamt: 2.687 bestanden, 4 ACL-Fehler, 2 übersprungen |
| B7 (22.12.), vollständige Regression/Wiederholung | jeweils 2.688 gesamt: 2.680 bestanden, 6 Fehler, 2 übersprungen; zwei Werkzeug-Timeouts, separate Klasse 6/6 bestanden |
| B7-Gegenlauf (23.12.) | Vollständiger Lauf mit projektlokalem TEMP: 2.688 gesamt, 2.679 bestanden, 7 Fehler (4 ACL, 3 Prozess-Timeouts), 2 übersprungen; native MP4Box-Matrix separat 6/6 bestanden. Der davor abgebrochene Sandbox-TEMP-Lauf bleibt mit 2.077 bestanden, 154 fehlgeschlagen und 2 übersprungen als Umgebungsvergleich erhalten. |
| B7-Abschlusskorrektur | 164/164 gezielte Tests bestanden |
| B8 | 42/42 gezielte Tests bestanden |
| Tableau | 100/100 gezielte Tests bestanden |
| Upload-Korrektur | 156/156 gezielte Tests bestanden |
| Zwei Usability-Korrekturen | 184/184 gezielte Tests bestanden; Erstabnahme Spaltenbreiten trotzdem negativ |
| Abschließende Spaltenbreiten-Nachkorrektur | 130/130 gezielte Tests bestanden, 0 fehlgeschlagen/übersprungen. Release-Build 0 Fehler, 7 NU1900-Warnungen. Erwartet negativer Gegenlauf vor dem Fix separat erhalten. |

[B7-Regressionsbericht](PRUEFBERICHT-BUILD77-B7-20261222.md) und vorhandener Gegenlauf `artifacts/gegenlauf-build77-b7-20261223/PRUEFBERICHT.md` dokumentieren die genauen Testnamen und die Umgebungsbefunde. Ein vollständig grüner Gesamtregressionstest des aktuellen Funktionsstands ist weiterhin nicht nachgewiesen. Historische ACL-/Prozessfehler und übersprungene Tests bleiben ausgewiesen; der separate native Lauf wird nicht in eine Gesamtzahl eingerechnet. Keine zusätzlichen Tests ohne Auftrag veranlassen.

## Sicherungsstand und Abgrenzung

Die bestehende Prüffassung `artifacts/prueffassung-2.0.0-build77-spaltenbreiten/Portable/CutAssistantNext.App.exe` bleibt unverändert. Vor dieser Dokumentation wurden die vorhandenen Manifeste erneut geprüft: 266/266 Portable-Dateien und 12/12 Sicherungsdateien stimmen per SHA-256 überein; das Git-Bundle verweist auf den genannten Funktionscommit und ist verifiziert. Die ursprüngliche maschinenlesbare Prüfnachweisdatei dokumentiert den damaligen Stand vor der persönlichen Nachabnahme und bleibt aus Integritätsgründen unverändert. Ein separater, rein dokumentarischer Abschlussnachweis und ein Git-Quellstands-Bundle unter `artifacts/sicherung-build77-persoenliche-abnahme-20261227` sichern den Abnahmestand, ohne eine neue Software-Prüffassung zu erzeugen.

Die [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md) bleibt erhalten; weitere Arbeitspakete (unter anderem FFmpeg-Grenzfall, LosslessCut, Auto-Batch-CAN und Navigation) sind zukünftigen Builds vorbehalten. Keine Änderung an Programmcode, Build 76, main oder GitHub. Kein weiterer Checkout, keine Veröffentlichung. Auf ausdrücklichen Folgeauftrag warten.

**Nachtrag 27.12.2026:** Der Anwender meldete den persönlichen NuGet-Sicherheitsabgleich erfolgreich (11/11 Projekte, einschließlich transitiver Abhängigkeiten, keine anfälligen Pakete, keine Warnungen oder Abruffehler, Exitcode 0) und erteilte die finale Paketierungsfreigabe. Die persönliche Paketabnahme ist ein eigenständiger noch offener Schritt; die persönliche Funktionsabnahme bleibt abgeschlossen. Keine Veröffentlichungsfreigabe.

## Endgültige Release-Freigabe – 27.12.2026

Der Anwender hat die persönliche Funktions- und Paketabnahme ausdrücklich bestätigt: Setup und Portable erfolgreich, Installation, Start, Einstellungen und Deinstallation geprüft. 8/8 Paketsatz-Prüfsummen, 637/637 Portable-ZIP-Dateien und 637/637 installierte Manifestdateien in der Windows-11-VM; Programm und Setup 2.0.0.77. Regression 2.708/2.708 und persönlicher NuGet-Audit 11/11 bleiben gültig. Endgültige Freigabe zur Übernahme nach GitHub main, Veröffentlichung und Latest-Status erteilt. Keine erneute Kompilierung, Paketierung oder Regression. Der frühere Paketsatz und sein eingebetteter Dokumentationsstand bleiben byteidentisch; dieser Nachtrag dokumentiert die nach der Paketierung erfolgte Abnahme. Eine tatsächlich erfolgte Veröffentlichung wird erst durch Remote-Prüfnachweise bestätigt.
