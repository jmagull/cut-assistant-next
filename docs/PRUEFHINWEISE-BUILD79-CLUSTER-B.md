# Build 79 – Cluster B: Benutzer- und qualitätsübergreifende Cutlist-Serversuche

Stand: 29.12.2026. Gesicherte Basis ist der persönlich vollständig abgenommene Cluster A (A1–A5 5/5, A6 6/6, A7 3/3), Abnahmecommit `036d7e18a65bc4eb13b0519db4951e1c64ae163d`. Build 77 bleibt veröffentlicht; keine Übernahme von Build 78.

## Such- und Übernahmeregel

Beispiel aus der persönlichen Voruntersuchung des Anwenders:

- Original: `Unwrapping_Christmas_-_Eine_Weihnachtsgala_fuer_Olivia_26.12.27_23-40_srtl_95_TVOON_DE_user1230331.HQk.mp4`
- Einzige Serveranfrage: `Unwrapping_Christmas_-_Eine_Weihnachtsgala_fuer_Olivia_26.12.27_23-40_srtl_95_TVOON_DE`

Der allgemeine Serverparser erkennt einen vollständigen OTR-Ausstrahlungsblock mit gültigem Datum, Startzeit und positiver Dauer, einer variablen Länderkennung sowie einem terminalen `_user`-Bestandteil mit mindestens einer Ziffer, gefolgt von einem Dateiformat. Ein `_user` im Filmtitel wird nicht abgeschnitten. Bei klassischer oder nicht eindeutig individualisierter Benennung bleibt die vorhandene Serversuche unverändert. Für individualisierte Aufnahmen werden keine separaten Qualitäts-/Container- oder User-ID-Anfragen erzeugt.

Die Treffer werden auf die vollständige Ausstrahlung (Titel/Folge, Datum, Startzeit, Sender, nominelle Dauer, Länderkennung) gefiltert, nicht nur auf den Titel. Die vorhandene Einstellung für andere Aufnahmequalitäten filtert die breite Trefferliste; gleiche Qualität anderer Benutzer bleibt unabhängig davon sichtbar. Deduplizierung anhand numerischer Server-ID mit Vorrang des exakten Treffers. Ein nicht exakt gleicher Aufnahme-Dateiname wird ausdrücklich nur als **Vorlage** derselben Ausstrahlung gekennzeichnet, auch bei gleicher Qualität. Formatspalte zeigt auch neue Kennungen wie HQk.

Die breite Suchzuordnung ist von der bisherigen Aufnahmeidentität getrennt. Beim Download muss `ApplyToFile` bei dieser Suchart mit dem vollständigen konkret ausgewählten Dateinamen übereinstimmen, einschließlich User-ID und Qualität; die erneute Zuordnung zur geladenen Ausstrahlung muss ebenfalls stimmen. Unbekannte oder nicht passende Ergebnisse werden nicht übernommen. Die A6-Einstellungen bestimmen nur die informativen Bestätigungen; der Hinweis auf die möglicherweise abweichende Zeitachse bleibt sichtbar. Die vorhandene 25/50-fps-Umrechnung prüft weiterhin tatsächliche Zielbildgrenzen; keine automatische zeitliche Verschiebung, Streckung oder Anpassung individualisierter Vorlagen. Dateinamen, lokale Cutlist-Herkunft, Aufnahme-/Schnittfingerabdrücke, ursprüngliche Server-ID und Upload-/Bewertungsschutz bleiben erhalten. Im ursprünglichen Serversuchstand (vor der unten dokumentierten Ergänzung) blieb die lokale Suche unverändert.

## Kompakte persönliche Abnahme

| Prüfpunkt | Erwartung |
| --- | --- |
| B1 | Eine individualisierte HQk-Aufnahme öffnen und die Serversuche auslösen. Treffer derselben Ausstrahlung, ggf. einer anderen User-ID, werden mit vollständigem Originalnamen und Qualität angezeigt. |
| B2 | „Auch Cutlists anderer Aufnahmequalitäten anzeigen“ ausschalten/einschalten. Gleichqualitative Vorlagen anderer Benutzer bleiben erreichbar; abweichende Qualitäten erscheinen nur bei aktivierter Option, sofern passende Server-Treffer existieren. |
| B3 | Eine passende fremde Vorlage bewusst auswählen. A6-Einstellungen werden berücksichtigt, der Hinweis auf die möglicherweise andere Zeitachse erscheint. Schnittgrenzen persönlich kontrollieren und bei Bedarf korrigieren. |
| B4 | Klassische OTR-Aufnahme ohne User-ID öffnen; bekannte Suche und Übernahme wie bisher. |

Sind einzelne passende Server-Treffer nicht verfügbar, den entsprechenden Prüfschritt als nicht durchgeführt kennzeichnen. Keine verpflichtende Bewertung oder Veröffentlichung; keine künstlich provozierten Schutzfälle im regulären Praxisbetrieb. Persönliche Nachprüfung am 29.12.2026: benutzerübergreifende Serversuche mit „The Christmas Chalet“ erfolgreich; beim Wechsel zwischen den User-Originalen fehlte die Cutlist des jeweils anderen Benutzers in der lokalen Liste. Weitere Einzelprüfungen nicht ausdrücklich bestätigt. Keine Veröffentlichung, Installation oder Merge nach main.

## Technischer Prüfnachweis (29.12.2026)

- Release-Build der Solution: Version 2.0.0.79, 0 Fehler, 0 Warnungen. Ohne Restore oder erneuten NuGet-Sicherheitsdatenabruf (`NuGetAudit=false`), Werkzeugtelemetrie deaktiviert. Keine Paketupdates.
- Gezielte App-Regression: **664/664 bestanden**, 0 Fehler, 0 übersprungen (Cutlist, CutToolLayoutTests, SerialBatchCutQueueTests, BatchCut, WindowGeometryPersistenceTests). Dateigrößen-Kompatibilität **5/5**, bestehender OTR-Namensparser der Core-Bibliothek **4/4**. Insgesamt **673/673**. TRX: `build79-cluster-b.trx`, `build79-cluster-b-size.trx`, `build79-cluster-b-otr-name.trx`.
- 31 zusätzliche Tests: exakte einzelne Suchanfragen für variierende User-ID-Längen, Länder, Aufnahmequalitäten, Container und einen Titel mit eingebettetem `_user`; keine Verkürzung bei nicht eindeutigem Muster. Prüfung der Ergebnisfilterung für jede Ausstrahlungskomponente, gleicher/abweichender Qualität, klassischer Vorlage, numerisch deduplizierter ID und Vorrang des exakten Treffers. Downloadprüfung akzeptiert den ausgewählten konkreten Originalnamen und verweigert widersprüchliche User-IDs, Qualitäten oder fehlenden Originalnamen. Lokale Zuordnung und Überschreibschutz bleiben strikt.
- Hauptfenster-Importtests mit anderen User-Aufnahmen: alle vier A6-Kombinationen, beide 25/50-fps-Richtungen und gleiche Bildrate, persistente Vorlagen-/Zeitachsenhinweise, Originalname und Rating-Serverherkunft erhalten; unveränderte fremde Bereiche nicht als eigene beanspruchbar. Kein tatsächlicher Server-Upload und keine automatische Bewertung. Eine direkt geöffnete fremde lokale Vorlage verlangt weiterhin die bisherige ausdrückliche Zuordnungsentscheidung.
- Die HTTP-Testantworten und Bildraster sind simuliert. Keine Live-Serverabfrage oder Realfilmschnitt im technischen Test; keine Zusicherung kompatibler Zeitachsen. Zum Zeitpunkt dieses technischen Prüflaufs war die persönliche Prüfung mit verfügbaren Server-Cutlists ausstehend; kein vollständiger Regressionstest aller Testprojekte.
- Portable-Prüffassung: `artifacts/prueffassung-2.0.0-build79-cluster-b/Portable/CutAssistantNext.App.exe`; Prüfnachweise und SHA-256 im Paketordner. Die abgenommenen A1–A7-Prüffassungen bleiben unverändert.
## Ergänzung B – gemeinsame Server- und lokale Suche (29.12.2026)

**Persönlicher Befund:** Der Anwender bestätigte die erfolgreiche benutzerübergreifende Serversuche mit „The Christmas Chalet“. Beim Wechsel zwischen den beiden Originalaufnahmen verschiedener User fehlte die jeweils andere lokale Cutlist. Keine pauschale Abnahme der übrigen B-Prüfpunkte ableiten.

**Umsetzung:** Ausgangscommit `460c39400305f0cb559c7c6fbd97771b98e80aab`. Die Suche verwendet nun für Server- und lokale Treffer dieselbe Ausstrahlungszuordnung samt Qualitätsfilter. Nur für eindeutig individualisierte Originalnamen werden zusätzlich die passenden Cutlist-Dateinamen im konfigurierten Cutlist-Verzeichnis und im Originalaufnahmeordner geprüft (nicht rekursiv, mit Zeitlimit je Verzeichnis, begrenzten parallelen Lesevorgängen und 4-MiB-Dateigrenze). Klassische Namenssuche und die strikte Batch-Speichernachweis-Suche bleiben getrennt und unverändert. Identische lokale Inhalte bleiben dedupliziert, lokale und Server-Treffer getrennt. Bei individualisierten Suchtreffern muss ApplyToFile mit dem vollständigen konkret angebotenen Originalnamen übereinstimmen, einschließlich User-ID und Qualität. Bei einer nach der Suche geänderten Datei wird die Übernahme verweigert. Andere Aufnahmen derselben Ausstrahlung werden als Vorlagen bezeichnet; Statushinweis, A6-Präferenzen und bestehende 25/50-fps-Umrechnung gelten auch beim manuellen Öffnen lokaler individualisierter Vorlagen. Der lokale Vorlagenpfad ist geschützt und wird nicht als bereits passend gespeicherte Cutlist übernommen. Selbst eine in der Upload-Historie als eigen markierte andere User-Aufnahme bleibt hier eine Vorlage; unveränderte Grenzen können nicht als eigene Schnittarbeit beansprucht werden. Keine automatische Zeitachsenangleichung, keine Änderungen an den Schnittmotoren.

**Automatisierte Prüfung:** Release-Build 2.0.0.79 ohne Restore, 0 Fehler, 0 Warnungen. App-Regression **683/683**, Dateigrößen-Kompatibilität **5/5**, OTR-Dateinamensparser **6/6**; zusammen **694/694**, keine Fehler oder übersprungenen Tests. Gegenüber dem ursprünglichen B-App-Lauf 19 zusätzliche Prüffälle: unterschiedliche User-ID-Längen, Länder-/Qualitätsfilter, beide Suchordner, gleiche Inhalte, abweichende Ausstrahlung, klassische Dateinamen mit `_user` im Titel, falsche/fehlende konkrete Herkunft, veränderte Dateien, A6-Kombinationen und 25/50-fps-Umrechnung in beiden Richtungen auch für lokale Listen, direktes Öffnen, unveränderter Vorlageninhalt und Schutz der fremden Quelle. Die vorhandenen Serverfälle laufen weiterhin. Testdateien und Bildraster sind simuliert; keine persönlichen Ergebnisse für die neue lokale Ergänzung vorweggenommen.

**Kompakte persönliche Nachabnahme (damaliger Prüfvorschlag, vor der Klarstellung des Anwenders):**

1. „The Christmas Chalet“ mit der eigenen User-ID öffnen und suchen: die eigene lokale Cutlist und die lokal gespeicherte Cutlist der anderen User-ID erscheinen getrennt gekennzeichnet (genau passend bzw. Vorlage); Server- und Lokal-Treffer bleiben getrennt. Anschließend die andere Originalaufnahme öffnen und Gegenrichtung prüfen. Voraussetzung: beide Cutlists liegen im konfigurierten Cutlist- oder Aufnahmeordner.
2. Qualitätsoption aus-/einschalten: Vorlagen gleicher Qualität bleiben sichtbar; andere Qualitäten nur bei aktivierter Option, sofern passende Vorlagen vorhanden sind.
3. Andere lokale Vorlage bewusst laden; A6-Einstellungen, Hinweis auf mögliche Zeitachsenabweichung sowie Schnittgrenzen prüfen. Keine Original-Cutlist überschreiben; ohne Änderung keine fremde Vorlage automatisch hochladen.
4. Klassische OTR-Aufnahme ohne User-ID als kurze Gegenprobe suchen.

Portable: `artifacts/prueffassung-2.0.0-build79-cluster-b-lokal/Portable/CutAssistantNext.App.exe`. Die vorherige B-Prüffassung bleibt erhalten. Keine Installation, kein Merge nach main, keine Veröffentlichung.

## Persönlicher Tagesabschluss 29.12.2026

- „The Christmas Chalet“: beide User-IDs wechselseitig auf dem Server und lokal gefunden – persönlich bestanden.
- „Eine Weihnachtsgala für Olivia“: HQ/HQk gefunden und unterschieden – persönlich bestanden.
- Exakt passende Cutlists und alternative Schnittvorlagen korrekt gekennzeichnet – persönlich bestanden.
- „Konklave“: klassische OTR-Suche ohne User-ID und Einlesen der Cutlist von witty – persönlich bestanden.
- **Offen:** persönliche Übernahme einer individualisierten Schnittvorlage mit anderer User-ID. Kein weiterer persönlicher Lade-/Schutzprüfpunkt als bestanden abgeleitet.
- **Klarstellung:** Alle verfügbaren Qualitäten derselben Ausstrahlung sollen in beiden Suchquellen grundsätzlich erscheinen. Die bisherige, standardmäßig aktivierte Checkbox `IncludeOtherQualities` kann bei gespeichertem `false` andere Qualitäten aus beiden Suchquellen ausschließen. A6 regelt nur das Laden. Korrektur dieses alten Filters nach Folgeauftrag offen; keinerlei Funktionsänderung oder Testwiederholung am Tagesabschluss.
- Technischer Nachweis unverändert: 694/694 gezielte Tests bestanden, keine Fehler/übersprungenen Tests. Vollständige Regression und Release-Vorbereitung später.

Siehe [Tagesabschluss mit Quellcodebefund und offenen Punkten](ABNAHMESTAND-BUILD79-TAGESABSCHLUSS-20261229.md).

## Abschluss am 30.12.2026

Der zuvor offene persönliche Vorlagenimport wurde vom Anwender erfolgreich bestätigt: Ralfs HQ-Cutlist mit anderer User-ID in die eigene HQk-Aufnahme „The Christmas Chalet“ übernommen, Schnittplan angepasst, MP4Box, otr-can und otr-can Light jeweils persönlich freigegeben. Bild, Ton, Schnittübergänge und Werbeblitzerfreiheit in allen drei Fällen einwandfrei.

Alten Suchfilter `IncludeOtherQualities` einschließlich Checkbox vollständig entfernt; alte Werte werden beim Einlesen ignoriert, bei bewusstem Speichern nicht mehr geschrieben. Alle zulässigen Qualitäten werden in Server- und lokaler Suche fest berücksichtigt; Identitätsprüfung und A6 unverändert. Release-Build 0 Fehler/0 Warnungen, gezielte Regression 698/698 (687 App, 5 Cutlists, 6 Core), 0 Fehler/0 übersprungen. Neuer technischer Stand; persönlicher Realfilmnachweis bezieht sich auf die vorherige Prüffassung. Vollständige Regression und Release-Vorbereitung später.

[Abschlussnachweis Cluster B](ABNAHMESTAND-BUILD79-CLUSTER-B-ABSCHLUSS-20261230.md). Separate Portable: `artifacts/prueffassung-2.0.0-build79-cluster-b-abschluss/Portable/CutAssistantNext.App.exe`.
