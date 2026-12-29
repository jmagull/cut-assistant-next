# Build 79 – Cluster B: Benutzer- und qualitätsübergreifende Cutlist-Serversuche

Stand: 29.12.2026. Gesicherte Basis ist der persönlich vollständig abgenommene Cluster A (A1–A5 5/5, A6 6/6, A7 3/3), Abnahmecommit `036d7e18a65bc4eb13b0519db4951e1c64ae163d`. Build 77 bleibt veröffentlicht; keine Übernahme von Build 78.

## Such- und Übernahmeregel

Beispiel aus der persönlichen Voruntersuchung des Anwenders:

- Original: `Unwrapping_Christmas_-_Eine_Weihnachtsgala_fuer_Olivia_26.12.27_23-40_srtl_95_TVOON_DE_user1230331.HQk.mp4`
- Einzige Serveranfrage: `Unwrapping_Christmas_-_Eine_Weihnachtsgala_fuer_Olivia_26.12.27_23-40_srtl_95_TVOON_DE`

Der allgemeine Serverparser erkennt einen vollständigen OTR-Ausstrahlungsblock mit gültigem Datum, Startzeit und positiver Dauer, einer variablen Länderkennung sowie einem terminalen `_user`-Bestandteil mit mindestens einer Ziffer, gefolgt von einem Dateiformat. Ein `_user` im Filmtitel wird nicht abgeschnitten. Bei klassischer oder nicht eindeutig individualisierter Benennung bleibt die vorhandene Serversuche unverändert. Für individualisierte Aufnahmen werden keine separaten Qualitäts-/Container- oder User-ID-Anfragen erzeugt.

Die Treffer werden auf die vollständige Ausstrahlung (Titel/Folge, Datum, Startzeit, Sender, nominelle Dauer, Länderkennung) gefiltert, nicht nur auf den Titel. Die vorhandene Einstellung für andere Aufnahmequalitäten filtert die breite Trefferliste; gleiche Qualität anderer Benutzer bleibt unabhängig davon sichtbar. Deduplizierung anhand numerischer Server-ID mit Vorrang des exakten Treffers. Ein nicht exakt gleicher Aufnahme-Dateiname wird ausdrücklich nur als **Vorlage** derselben Ausstrahlung gekennzeichnet, auch bei gleicher Qualität. Formatspalte zeigt auch neue Kennungen wie HQk.

Die breite Suchzuordnung ist von der bisherigen Aufnahmeidentität getrennt. Beim Download muss `ApplyToFile` bei dieser Suchart mit dem vollständigen konkret ausgewählten Dateinamen übereinstimmen, einschließlich User-ID und Qualität; die erneute Zuordnung zur geladenen Ausstrahlung muss ebenfalls stimmen. Unbekannte oder nicht passende Ergebnisse werden nicht übernommen. Die A6-Einstellungen bestimmen nur die informativen Bestätigungen; der Hinweis auf die möglicherweise abweichende Zeitachse bleibt sichtbar. Die vorhandene 25/50-fps-Umrechnung prüft weiterhin tatsächliche Zielbildgrenzen; keine automatische zeitliche Verschiebung, Streckung oder Anpassung individualisierter Vorlagen. Dateinamen, lokale Cutlist-Herkunft, Aufnahme-/Schnittfingerabdrücke, ursprüngliche Server-ID und Upload-/Bewertungsschutz bleiben erhalten. Lokale Dateien erhalten durch die Serversuche keine erweiterte Zuordnungsberechtigung.

## Kompakte persönliche Abnahme

| Prüfpunkt | Erwartung |
| --- | --- |
| B1 | Eine individualisierte HQk-Aufnahme öffnen und die Serversuche auslösen. Treffer derselben Ausstrahlung, ggf. einer anderen User-ID, werden mit vollständigem Originalnamen und Qualität angezeigt. |
| B2 | „Auch Cutlists anderer Aufnahmequalitäten anzeigen“ ausschalten/einschalten. Gleichqualitative Vorlagen anderer Benutzer bleiben erreichbar; abweichende Qualitäten erscheinen nur bei aktivierter Option, sofern passende Server-Treffer existieren. |
| B3 | Eine passende fremde Vorlage bewusst auswählen. A6-Einstellungen werden berücksichtigt, der Hinweis auf die möglicherweise andere Zeitachse erscheint. Schnittgrenzen persönlich kontrollieren und bei Bedarf korrigieren. |
| B4 | Klassische OTR-Aufnahme ohne User-ID öffnen; bekannte Suche und Übernahme wie bisher. |

Sind einzelne passende Server-Treffer nicht verfügbar, den entsprechenden Prüfschritt als nicht durchgeführt kennzeichnen. Keine verpflichtende Bewertung oder Veröffentlichung; keine künstlich provozierten Schutzfälle im regulären Praxisbetrieb. Persönliche Abnahme noch offen. Keine Veröffentlichung, Installation oder Merge nach main.

## Technischer Prüfnachweis (29.12.2026)

- Release-Build der Solution: Version 2.0.0.79, 0 Fehler, 0 Warnungen. Ohne Restore oder erneuten NuGet-Sicherheitsdatenabruf (`NuGetAudit=false`), Werkzeugtelemetrie deaktiviert. Keine Paketupdates.
- Gezielte App-Regression: **664/664 bestanden**, 0 Fehler, 0 übersprungen (Cutlist, CutToolLayoutTests, SerialBatchCutQueueTests, BatchCut, WindowGeometryPersistenceTests). Dateigrößen-Kompatibilität **5/5**, bestehender OTR-Namensparser der Core-Bibliothek **4/4**. Insgesamt **673/673**. TRX: `build79-cluster-b.trx`, `build79-cluster-b-size.trx`, `build79-cluster-b-otr-name.trx`.
- 31 zusätzliche Tests: exakte einzelne Suchanfragen für variierende User-ID-Längen, Länder, Aufnahmequalitäten, Container und einen Titel mit eingebettetem `_user`; keine Verkürzung bei nicht eindeutigem Muster. Prüfung der Ergebnisfilterung für jede Ausstrahlungskomponente, gleicher/abweichender Qualität, klassischer Vorlage, numerisch deduplizierter ID und Vorrang des exakten Treffers. Downloadprüfung akzeptiert den ausgewählten konkreten Originalnamen und verweigert widersprüchliche User-IDs, Qualitäten oder fehlenden Originalnamen. Lokale Zuordnung und Überschreibschutz bleiben strikt.
- Hauptfenster-Importtests mit anderen User-Aufnahmen: alle vier A6-Kombinationen, beide 25/50-fps-Richtungen und gleiche Bildrate, persistente Vorlagen-/Zeitachsenhinweise, Originalname und Rating-Serverherkunft erhalten; unveränderte fremde Bereiche nicht als eigene beanspruchbar. Kein tatsächlicher Server-Upload und keine automatische Bewertung. Eine direkt geöffnete fremde lokale Vorlage verlangt weiterhin die bisherige ausdrückliche Zuordnungsentscheidung.
- Die HTTP-Testantworten und Bildraster sind simuliert. Keine Live-Serverabfrage oder Realfilmschnitt im technischen Test; keine Zusicherung kompatibler Zeitachsen. Persönliche Prüfung mit verfügbaren Server-Cutlists ausstehend; kein vollständiger Regressionstest aller Testprojekte.
- Portable-Prüffassung: `artifacts/prueffassung-2.0.0-build79-cluster-b/Portable/CutAssistantNext.App.exe`; Prüfnachweise und SHA-256 im Paketordner. Die abgenommenen A1–A7-Prüffassungen bleiben unverändert.
