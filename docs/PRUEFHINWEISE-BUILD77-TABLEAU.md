# Build 77 – Batch-CAN-Tableau

27.12.2026 · Unveröffentlichte Prüffassung 2.0.0.77 · Basis `667f397aa5829935b45a0ebad6632d44a5655b66`.

## Persönliche Abnahmen

B7 und B8 wurden vom Anwender am 27.12.2026 ausdrücklich als persönlich erfolgreich getestet und abgenommen bestätigt. Das ist eine Gesamtabnahme; nicht einzeln berichtete Sonderfälle werden nicht als persönlich bestanden behauptet. **Nachtrag 27.12.2026: Tableau persönlich abgenommen.** Spalte „Erledigt“, farbliche Kennzeichnungen, blaue Auswahlfarbe, erweiterte Statuszeile und bewusst neutrale Zustände wurden ausdrücklich akzeptiert; keine weiteren optischen Änderungen gewünscht.

## Persönliche Kurzabnahme (KISS)

1. Batch-CAN öffnen. Fünf Spalten in der Reihenfolge **Schneiden | Prüfen | Entscheidung erforderlich | Fehlgeschlagen | Erledigt**. Neun fett dargestellte Statuszähler, anfänglich neutral bei null. Kontrollieren, dass die Zeilen auch bei der üblichen Fenstergröße lesbar sind.
2. Zwei Filme wie gewohnt schneiden. Persönlich prüfen, zunächst neutral schließen. Beide bleiben in „Prüfen“. Einen Film bewusst über die Sammelfreigabe bzw. beide gemeinsam freigeben. Nur ausdrücklich freigegebene Filme wechseln sofort grün nach „Erledigt“; eventuell nicht ausgewählte Filme bleiben in „Prüfen“. Der Freigabezähler steigt passend.
3. In „Erledigt“ einen Film auswählen, Protokoll ansehen und Schnittprüfung erneut öffnen. Neutral schließen. Der Film bleibt freigegeben. Falls eine tatsächlich verwendete fremde Cutlist bewertet bzw. eine eigene Cutlist hochgeladen werden soll, dies freiwillig wie gewohnt tun. Nach bestätigtem Erfolg erscheinen die Kennzeichnung am Auftrag und der passende grüne Zähler. Die Zeile bleibt sichtbar. Keine künstliche Bewertung oder Testveröffentlichung erforderlich.
4. Eine freigegebene Zeile bewusst über **Entfernen** ausblenden, falls gewünscht. Keine zusätzliche Nachfrage, keine Dateilöschung, kein Verlust der Erfolgszähler. Batch-CAN ohne optionale Aktionen schließen. Bei tatsächlich offenen Schnittaufträgen oder laufenden Übertragungen gilt weiterhin der vorhandene Schutz.

Bei einem natürlich auftretenden Entscheidungs-, Fehler- oder Abbruchfall die orange beziehungsweise dunkelrote Kennzeichnung ansehen; Sonderfälle müssen nicht künstlich provoziert werden. Die automatische Prüfung der Statusfarben, gemischten Auswahl, Identität, Teilerfolge, fehlenden bzw. geänderten Dateien und Übertragungszustände ist unten dokumentiert.

## Verhalten und Abgrenzung

- Alle persönlich freigegebenen Aufträge wechseln unmittelbar nach „Erledigt“, unabhängig von freiwilligen Folgeaktionen. Keine automatische Entfernung nach deren Abschluss. Bewusstes Entfernen bleibt als B7-Freiheit erhalten (Auftrag ausgeblendet, Film und Cutlist unverändert).
- Die Zustandszähler sind sitzungsweit über alle aktuellen Aufträge; freigegebene Aufträge bleiben auch nach bewusstem Entfernen in der Sitzungszählung. Wartend/Prüfen/Überarbeitung/Entscheidungen/Fehler/Abgebrochen zeigen den aktuellen Auftragsstatus, nicht historische Fehlversuche nach erneutem Einreihen.
- Bewertungen und Uploads zählen ausschließlich nach positiv bestätigtem Erfolg, eindeutig je Bewertungsquellenschlüssel bzw. Upload-Fingerabdruck. Auswahl, erneute Prüfung, Abbruch, Fehlschlag und historisch bestätigte Aktionen erhöhen die Zähler nicht. Bereits bestätigte Aktionen werden auch bei zugeordneten weiteren Aufträgen angezeigt. Ein unbekannter oder nicht sicher lesbarer Bewertungsstatus gilt nicht als Erfolg.
- Die Freigabeidentität und alle vorhandenen B7-/B8-Schutzmechanismen bleiben bestehen. Keine neue automatische Bewertung, Veröffentlichung, Freigabe oder Schnittverarbeitung. Keine Änderung der Schnittmotoren, kein Auto-Batch-CAN, keine weiteren Merkliste-Punkte, kein neuer Checkout, keine Änderung an Build 76 oder main und keine Veröffentlichung.

## Technischer Nachweis

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build 2.0.0.77 | Bestanden, 0 Fehler; 7 bekannte NU1900-Warnungen (NuGet-Sicherheitsdatenquelle nicht erreichbar) |
| Gezielte Tableau-, Batch-, B7-/B8-, Bewertungs-, Ausgabeidentitäts- und Fallback-Tests | **100/100 bestanden**, 0 fehlgeschlagen, 0 übersprungen |
| Erster Testlauf | 89/100 bestanden; 11 fehlgeschlagene Prüfungen erwarteten die Statuszeile fälschlich über `TextBlock.Text` bzw. den früheren Meldungsbereich. Nach Anpassung auf farbige `Run`-Elemente und separaten Statuszähler vollständig grün; beide Läufe bleiben als Nachweis erhalten. |
| Vollständiger Regressionstest | Nicht erneut durchgeführt (gezielte Tests beauftragt); früherer vollständig grüner Gesamtregressionsnachweis bleibt offen. |
| Persönliche Sicht-/Praxisabnahme Tableau | Gesamtabnahme am 27.12.2026 bestätigt; keine nicht gemeldeten Detailfälle als persönlich bestanden behauptet. Keine realen Serveraktionen für automatisierte Tests ausgelöst. |

Die Tests prüfen den sofortigen Wechsel nach „Erledigt“, erneuten Zugriff auf Protokoll und Kontrollplayer, geschützte Einzel- und Sammelfreigabe, fehlende/geänderte Ausgaben, keine automatische Freigabe, freiwillige Serveraktionen und Sitzungsschließen, laufende Serveraktionen, eindeutige Zähler und Statusfarben, bereits bestätigte Historie ohne Zählererhöhung, fehlgeschlagene/abgebrochene/noch wartende Aufträge und Korrekturschutz. Die automatisierten Bewertungen/Uploads verwenden Testfunktionen und keine echten Veröffentlichungen.

Die lokale separate Prüffassung, das ZIP, Git-Bundle sowie SHA-256- und Testnachweise liegen unter `artifacts/prueffassung-2.0.0-build77-tableau`. Die EXE befindet sich dort in `Portable\CutAssistantNext.App.exe`.
