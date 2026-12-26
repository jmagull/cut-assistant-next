# Build 77 – B7: Abschlusslogik in Batch-CAN

26.12.2026 · Unveröffentlichte Prüffassung · Ausgangscommit `74e4887ceb90cacc706d0c94b6dee6675ff5e7c8`

## Anlass und Korrektur

Der Anwender hat im vorherigen B7-Stand zwei Filme erfolgreich geschnitten, persönlich geprüft, freigegeben und bewertet. Beide Bewertungen kamen auf cutlist.at an; trotzdem blieben beide Aufträge in „Prüfen“. Dieser persönliche Praxisnachweis bestätigt den Versand, nicht die Abschlusslogik.

Batch-CAN ist eine Arbeitsliste. Ein Auftrag bleibt in „Prüfen“, solange die persönliche Freigabe aussteht oder nach der Freigabe noch eine freiwillige Aktion verfügbar ist. Nach der letzten verfügbaren Aktion (oder bereits bei Freigabe, falls keine verfügbar ist) verschwindet er automatisch. Mit **Entfernen** kann der Anwender einen freigegebenen Auftrag ohne erneute Bestätigung aus der Liste nehmen und auf freiwillige Folgeaktionen verzichten. Dabei bleiben Original, Ausgabe, Cutlist und Freigabe unverändert. Der Freigabezähler der aktuellen Sitzung bleibt erhalten; es wird kein Archiv angezeigt.

Die gemeinsame Abschlussprüfung berücksichtigt die vorhandenen, herkunfts- und duplikatgeschützten Verfügbarkeitsprüfungen. Nicht freigegebene Ergebnisse bleiben sichtbar; eine Bewertung ersetzt keine persönliche Freigabe. Laufende Uploads und Bewertungen schützen vor Entfernung. Ein abgebrochener oder wiederholbarer fehlgeschlagener Vorgang lässt die freiwillige Aktion erreichbar. Auch bereits entfernte Zeilen können keine verspätete Serveraktion mehr auslösen. Keine automatische Übertragung, keine Änderungen an Schnittmotoren, Ausgabeidentität oder Originalschutz. B8, Build 76 und main bleiben unverändert. Die zusätzliche Tableau-Spalte „Erledigt“ und farbige Statuszähler bleiben auf der Entwicklungsmerkliste.

## Technischer Nachweis

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build mit `CanBuildNumber=77` | Bestanden, 0 Fehler, 7 Warnungen NU1900 (NuGet-Sicherheitsdatenquelle nicht erreichbar) |
| Gezielte Tests: `CutToolLayoutTests`, `CutlistRating`, `CutlistFeedbackUiTests` | 164/164 bestanden, 0 fehlgeschlagen, 0 übersprungen |
| Vollständige Regression | Auf ausdrücklichen Wunsch nicht wiederholt; der frühere vollständige B7-Nachweis bleibt unverändert, ein vollständig grüner Gesamtregressionstest weiterhin offen. |

Ergänzt bzw. angepasst wurden insbesondere die Tests für zwei persönlich freigegebene Filme mit getrennten/identischen Bewertungsquellen, Freigabe ohne verfügbare Folgeaktion, Bewertung vor Freigabe, abgebrochene Bewertung, wiederholbaren fehlgeschlagenen Upload, gemeinsame Upload-Fingerabdrücke, freiwilliges Entfernen bei noch möglicher Bewertung/Upload, Schutz real offener Prüfungen und laufender Serveraktionen sowie die Übernahme einer geprüften Einzelkorrektur. Die Tests verwenden kontrollierte Testdaten und Server-Testdoubles; sie senden keine Bewertung an einen echten Server.

## Persönliche Nachprüfung (abgenommen)

Der Anwender hat nach der Bereitstellung ausdrücklich bestätigt: B7 wurde persönlich erfolgreich getestet und ist abgenommen. Einzelne nicht separat gemeldete Detailprüfungen werden nicht als gesondert bestanden ausgewiesen.

Normale Praxis genügt: persönlich freigegebener Film ohne weitere Aktion verschwindet; bei einem Film mit freiwilliger Aktion bleibt die Zeile bis zum Abschluss beziehungsweise **Entfernen** sichtbar. Nicht persönlich geprüfte Filme bleiben erreichbar. Für die Abnahme sind keine künstlichen Serverfehler oder zusätzlichen Bewertungen erforderlich. Der bereits bestätigte reale Bewertungsversand muss nicht wiederholt werden.

Portable, TRX, Build-/Testprotokolle, Git-Bundle und SHA-256-Nachweis werden separat in `artifacts/prueffassung-2.0.0-build77-b7-abschlusslogik` abgelegt. Keine Veröffentlichung.
