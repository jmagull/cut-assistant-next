# Build 77 – B8: Persönliche Sammelfreigabe

26.12.2026 · Unveröffentlichte Prüffassung · Ausgangsstand `02856592dc29ea2b9f3351180ddd558a8209ccec` (B7 persönlich erfolgreich getestet und abgenommen).

**Nachtrag 27.12.2026:** B7 und B8 ausdrücklich persönlich erfolgreich getestet und abgenommen. Nicht separat gemeldete Details werden nicht als einzeln persönlich bestanden behauptet. Die unten beschriebene damalige B7-Abschlussanzeige wird durch das Tableau ersetzt: Freigegebene Filme wechseln nach „Erledigt“ und bleiben dort erreichbar. [Aktuelle Tableau-Prüfhinweise](PRUEFHINWEISE-BUILD77-TABLEAU.md).

## Persönliche Kurzabnahme (abgenommen, damalige Prüfanleitung)

1. Im normalen Batch mindestens zwei erfolgreich geschnittene Filme persönlich prüfen. Den Kontrollplayer mit **Schließen** neutral verlassen. In „Prüfen“ sind die Filme weiterhin ungeprüft; neu fertig geschnittene Filme werden nicht automatisch ausgewählt. Falls vorhanden, einen weiteren ungeprüften Film nicht auswählen.
2. Die persönlich geprüften Filme bewusst mit **Strg+Klick** (einzelne weitere Zeilen) oder **Umschalt+Klick** (zusammenhängender Bereich) auswählen. **Ausgewählte Filme als persönlich geprüft freigeben (n)** zeigt die Anzahl der grundsätzlich freigabefähigen ausgewählten Aufträge. Bei Mehrfachauswahl stehen Einzelaktionen wie Protokoll, Kontrollplayer, Bewertung, Upload und Entfernen nicht für eine beliebige einzelne Zeile zur Verfügung.
3. Einmal auf die Freigabeschaltfläche klicken. Kein weiterer Bestätigungsdialog. CAN prüft die gesicherte Ausgabeidentität je Film erneut. Gültige ausgewählte Filme werden freigegeben; ein nicht ausgewählter Film bleibt ungeprüft. Nach B7 verschwinden vollständig erledigte Aufträge automatisch. Ist eine freiwillige Aktion verfügbar, bleibt die freigegebene Zeile erreichbar. Bei Verzicht genügt bewusstes **Entfernen** der einzeln ausgewählten freigegebenen Zeile. Keine automatische Bewertung, kein automatischer Upload. Die direkte Einzelfreigabe über **Schließen und freigeben** im Kontrollplayer bleibt möglich.

Keine künstlichen Dateidefekte oder zusätzlichen Bewertungen am echten Server für die persönliche Abnahme erzeugen. Ungültige Ausgabeidentität, fehlende oder veränderte Dateien, Teilfehler, Status-/Auswahlwechsel und Mehrfachklick sind Fälle für gezielte automatisierte Tests. Persönliche Prüfung und technischer Nachweis werden getrennt dokumentiert.

## Ablauf bei Teilfehlern

Der Freigabeklick bezieht sich ausschließlich auf die zum Zeitpunkt des Klicks ausgewählten freigabefähigen Auftrags-, Ergebnis- und Identitätsreferenzen. Der Zähler zeigt Kandidaten anhand des Auftragsstands; die endgültige sichere Dateiprüfung erfolgt erst beim Klick, nicht bei jeder Auswahl. Die Schaltfläche ist während der Prüfung gesperrt. Auswahl- oder Statuswechsel wirken sich nicht als Erweiterung des Auftragsumfangs aus. Fehlende, veränderte, gesperrte bzw. nicht mehr gültige Ausgaben bleiben ungeprüft; die Zusammenfassung nennt Anzahl und betroffene Dateipfade. Erfolgreich freigegebene Ausgaben bleiben freigegeben. Keine zusätzliche Freigabe durch Wiedergabe, Auswahl, Öffnen oder neutrales Schließen.

## Abgrenzung

B7-Abschlusslogik, Schnittmotoren, Schnittgrenzen, Originalschutz und Identitätsprüfung bleiben unverändert. Build 76, main und GitHub-Veröffentlichung bleiben unangetastet. Die Tableau-Erweiterung und alle anderen Merkliste-Punkte sind weiterhin zurückgestellt.

## Technischer Prüfnachweis

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build 2.0.0.77 | Bestanden, 0 Fehler, 7 Warnungen NU1900 (NuGet-Sicherheitsdatenquelle nicht erreichbar) |
| Gezielte B8-/B7-Funktionstests einschließlich Ausgabeidentität | 30/30 bestanden |
| Kontrollplayer: ausdrückliche Einzelfreigabe, Schließen, Enter/Escape/Fensterkreuz, Playerfehler und Kontextwechsel | 12/12 bestanden |
| Summe | 42/42 bestanden, 0 fehlgeschlagen, 0 übersprungen |
| Vollständige Regression | Auf ausdrücklichen Wunsch nicht wiederholt; der bisher nicht vollständig grüne Gesamtregressionsnachweis bleibt offen. |

Die drei neuen B8-Tests prüfen die echte WPF-Mehrfachauswahl mit Zähler 0/1/n, gemischte Auswahl inklusive bereits freigegebener Filme, fehlender Identität und Überarbeitung, keine automatische Auswahl/Freigabe, Einzelaktionsschutz sowie B7-Folgeaktionen. Weitere Fälle: feste Auswahl beim Klick trotz Auswahl- und Statuswechsel, Wiederholungsversuch während der Freigabe, fehlende, gleich große und zeitstempelgleiche aber inhaltlich veränderte sowie gesperrte Ausgaben, Teilerfolg mit konkreten Dateipfaden, laufende, abgebrochene und wartende Aufträge. Die vorhandenen B7- und Ausgabeidentitätsprüfungen bestätigen den unveränderten Schutz sowie freiwillige Bewertungen und Uploads; keine Übertragung an einen echten Server. Der ergänzende Kontrollplayerlauf enthält die zwölf vorhandenen Varianten der Einzelfreigabe einschließlich neutralem Schließen und Fehlerfällen.

Die portable Prüffassung und die beiden TRX-Dateien, die Protokolle, das Git-Bundle und die SHA-256-Nachweise wurden im separaten lokalen Paketordner `artifacts/prueffassung-2.0.0-build77-b8` gesichert. Persönliche Gesamtabnahme am 27.12.2026 bestätigt (siehe Nachtrag).
