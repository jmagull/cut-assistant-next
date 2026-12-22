# Cut Assistant Next 2.0.0.77 – Cluster A zur persönlichen Abnahme

Stand 19. Dezember 2026. Die Ausgangsbasis ist der veröffentlichte Tag `v2.0.0-build76` mit Commit `697830b7279310419196e94ee9d62309ea6199cc`. Der separate Checkout wurde aus dem lokalen Veröffentlichungsbundle aufgebaut. Die Prüffassung verwendet weiterhin den mit Build 76 ausgelieferten otr-can-Motor 0.1.7.

## Verhalten

- **A1 – MP4Box nach Light-Audiofehler.** Wenn der Motor eine kopierte Tonspur bei der Paket-, Zeitstempel- oder Metadatenprüfung verwirft, zeigt CAN den erkannten Befund. Ein Wechsel zu MP4Box erfordert die ausdrückliche Auswahl und die vorhandene Werkzeugprüfung. CAN verwendet dieselben Behaltebereiche. MP4Box arbeitet keyframe-orientiert. Bild, Ton, Synchronität und Übergänge anschließend im Kontrollplayer prüfen.
- **Batch-CAN.** Der Auftrag wartet auf die Entscheidung. Andere Aufträge können weiterlaufen. Die gewählte Alternative wird erneut eingereiht. Quellidentität und Ausgabeziel werden vor dem Start erneut geprüft.
- **A2 – Spur-Abwahl für Light.** CAN bietet die Abwahl an, wenn genau eine nicht verwendbare Spur identifiziert ist und alle verbleibenden Spuren die bestehenden Prüfungen bestehen. Der Dialog nennt die ausgeschlossene und sämtliche verbleibenden Spuren. Erst die Zustimmung startet den neuen Light-Schnitt. CAN erstellt die Arbeitskopie per Streamcopy und vergleicht Pakete und Zeitstempel. Der Light-Motor prüft danach seine Ausgabe erneut.
- **Tonfehlerdialog.** Einzelschnitt und Batch-CAN nutzen dieselbe Dialogkomponente mit identischem Titel, Übersicht, Texten, Abständen und Schaltflächen. „Wie möchtest Du den Film schneiden?“ bietet die bestätigten Möglichkeiten gleichartig an: **Fehlerhafte Tonspur abwählen** (framegenauer Schnitt mit otr-can Light) und **Alle Tonspuren behalten** (keyframebasierter Schnitt mit MP4Box). Nur tatsächlich verfügbare Alternativen erscheinen. Der Befund nennt **Fehlerhafte Tonspur:** und **Verbleibende Tonspur(en):**. MP4Box repariert vorhandene Tonfehler nicht. Unter den Schnittoptionen steht **Technische Details** links und **Abbrechen** rechts. Die Auswahl im Batch-Fenster reiht den Auftrag für den nächsten Start ein; der entsprechende zusätzliche Hinweis erscheint in Batch-CAN.
- **Zeitraster.** Für 25 fps gilt das geprüfte 40-ms-Raster. Grenzen auf dem 20-ms-Raster sind bei Light möglich, wenn FFMS2 einen nullbasierten, konstanten 50-fps-Zeitindex nachgewiesen hat und Medienanalyse und Auftrag 50 fps melden. Die Grenzen werden unverändert übernommen. Jeder Neustart prüft die Arbeitsquelle erneut.
- **AC-3-Kanalwechsel.** ffprobe kann nach der Dekodierung die zuletzt gelesene Konfiguration in den Spurdaten melden. Für die Abwahl akzeptiert CAN eine solche Abweichung nur bei passender, tatsächlich dekodierter Konfiguration und nachgewiesener Spuridentität. Eine so erkannte Spur qualifiziert sich nicht als verbleibende Spur.

## Persönliche Abnahme (historischer Prüfstand)

**Nachtrag 22.12.2026:** Die [zusammengeführte KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md)
bewertet die noch nicht einzeln persönlich bestätigten MP4Box-/Abbruch-/
Batch-Varianten und die letzte Warnhinweisposition anhand der aktuellen
erfolgreichen Dienst-, WPF- und Batch-Tests als technisch ausreichend
nachgewiesen. Die bereits persönlichen Praxisergebnisse bleiben erhalten.
Keine erneute gezielte Provokation eines Tonfehlers oder Wiederholung
einer bereits ausreichend nachgewiesenen Sonderprüfung erforderlich.
Die historische Liste dokumentiert den damaligen Stand, nicht aktuelle
offene persönliche Pflichtprüfungen. Nicht persönlich geprüfte
Untervarianten gelten weiterhin nicht als persönlich bestanden.

Die Portable-Dateien in einem eigenen Ordner öffnen. Die Prüffassung verwendet die vorhandenen CAN-Einstellungen und benötigt die üblichen externen Pfade für FFmpeg, ffprobe, FFMS2 und GPAC.

| Fall | Persönlicher Nachweis bzw. offener Prüfpunkt |
|---|---|
| „Bon Appetit“ mit Spur-Abwahl | **Erfolgreich:** Spur-Abwahl bei 50 fps und anschließender framegenauer Schnitt mit otr-can Light. |
| „Furiosa Teil 1“ | **Erfolgreich:** Mehrspur-Gegenlauf; sämtliche verglichenen Frame- und Audiopaketzahlen entsprechen Build 76. |
| Vereinheitlichter Tonfehlerdialog | **Erfolgreich:** persönliche Sichtprüfung im Einzelschnitt und in Batch-CAN, Stand `71a9f1363dd7b4017bcdd2157d78f3e7e6c53f09`. |
| „Bon Appetit“ einzeln mit Light – Abbrechen und MP4Box | Nicht einzeln persönlich für Build 77 bestätigt: Abbrechen ohne übernommene Ausgabe; ausdrücklich bestätigter MP4Box-Fallback mit allen Tonspuren, Bild, Ton und Übergängen. Der Build-76-MP4Box-Schnitt ist bereits dokumentiert. Technische Abbruch-/Fallback-Nachweise nach KISS-Abgleich ausreichend. |
| „Bon Appetit“ in Batch-CAN – Verarbeitung | Nicht einzeln persönlich bestätigt: unabhängige gesunde Aufträge, erneutes Einreihen ausschließlich des betroffenen Auftrags, erneute Quell- und Zielprüfung sowie Kontrolle des gewählten Ergebnisses. Technische Nachweise nach KISS-Abgleich ausreichend; die persönliche Sichtprüfung allein hätte diesen Nachweis nicht ersetzt. |
| Letzte Position des MP4Box-Warnhinweises | Persönlicher Hinweis aufgenommen. Der Warnhinweis bleibt beim Scrollen der Diagnose und der technischen Details sichtbar. Automatisierter Layoutnachweis erfolgreich; letzte Positionierung nicht gesondert persönlich bestätigt, keine erneute Pflichtprüfung. |

Die persönlich bestätigten technischen Schnitte und der Mehrspurvergleich sowie die übernommene Sichtabnahme beziehen sich auf Build 77. Die nicht persönlich bestätigten Detailvarianten bleiben nachvollziehbar und die automatisierten Nachweise gesondert dokumentiert. Cluster B ist ein eigenständiger Arbeitsabschnitt.

## Technische Nachweise

| Prüfung | Ergebnis |
|---|---|
| Release-Build mit .NET SDK 10.0.303 | 0 Fehler, 0 Warnungen |
| Gezielte Tests zu Fehlerdialog, Einwilligung, Batch-Entscheidung, Spur-Abwahl und Produktoberfläche | 74 bestanden |
| Gesamtlauf | 2.572 bestanden, 7 fehlgeschlagen, 2 übersprungen |
| Gegenlauf mit den archivierten Build-76-Testbinärdateien | Dieselben vier NTFS-Berechtigungstests und drei Tests für Windows-Kindprozesse schlagen in dieser Umgebung fehl. |
| Synthetisches 50-fps-MP4 mit AAC und AC-3 in Stereo und 5.1 | Der native Aufruf bricht am Kanalcheck ab. Im CAN-Schnittservice führt Abbrechen zu keiner Ausgabe. Nach bestätigter Abwahl von Spur 2 hat die Ausgabe 94 Bilder und ausschließlich die ursprüngliche AAC-Spur mit 88 byteidentischen Paketen. |
| Nativer Gegenlauf mit zwei Behaltebereichen auf dem 20-ms-Raster | 192 Bilder, 180 byteidentische AAC-Pakete und vollständige Dekodierung. |

## Nachprüfung der Dialoggestaltung (19. Dezember 2026)

Die Eingriffe betreffen die Anzeige der vorhandenen Entscheidungen, den Zugriff auf technische Details, die Bezeichnung des Schnittverfahrens und die Bedienhinweise. Die Schnittmotoren, Prüfungen und Einreihungslogik verwenden weiterhin den persönlich getesteten Funktionsstand. Die Version der Prüffassung bleibt 2.0.0.77.

| Prüfung | Ergebnis |
|---|---|
| Gezielte automatisierte Tests zu Dialogen, Audio-Entscheidungen und Batch-Verarbeitung | 164 bestanden, 0 fehlgeschlagen |
| Gesamtlauf | 2.580 bestanden, 7 fehlgeschlagen, 2 übersprungen |
| Fehler im Gesamtlauf | Vier NTFS-Berechtigungstests und drei Tests für Windows-Kindprozesse, entsprechend den bereits dokumentierten Einschränkungen der Prüfumgebung |
| Release-Build | Erfolgreich, 0 Fehler; sechs NU1900-Warnungen wegen nicht verfügbarer NuGet-Sicherheitsrisikodaten |

Zur persönlichen Sichtprüfung den neuen Portable-Ordner öffnen und den Tonfehlerdialog von „Bon Appetit“ einzeln und in Batch-CAN kontrollieren. Beide angebotenen Alternativen, die Spurangaben, die technischen Details und das Abbrechen prüfen. Die Prüffassung ist nicht zur Veröffentlichung freigegeben.

## Gemeinsamer Tonfehlerdialog – abschließende Layoutkorrektur

Einzelschnitt und Batch-CAN verwenden die gemeinsame WPF-Komponente AudioDecisionView. Beide zeigen denselben Filmnamen, dieselbe Überschrift, dieselben Informationen und dieselben Entscheidungsschaltflächen. Der zusätzliche Hinweis zur erneuten Einreihung erscheint in Batch-CAN. Die technische Auftragsentscheidung und die Modalität des jeweiligen Fensters bleiben wie zuvor.

| Prüfung | Ergebnis |
|---|---|
| Release-Build 2.0.0.77 | 0 Fehler; 7 NU1900-Warnungen zur nicht erreichbaren NuGet-Sicherheitsrisikoabfrage |
| Gezielte Tests einschließlich Vergleich der gemeinsamen Dialoggestaltung und Fensterkatalog | 166 bestanden, 0 fehlgeschlagen |
| Gesamtlauf | 2.580 bestanden, 7 fehlgeschlagen, 2 übersprungen |
| Vergleich der fehlgeschlagenen Tests | Exakt dieselben sieben Prüfumgebungsfehler wie im vorherigen Build-77-Dialogstand |

Die gemeinsame Darstellung wurde bei allen vier Kombinationen der beiden verfügbaren Schnittalternativen geprüft. Zur persönlichen Sichtprüfung die beiden Spurüberschriften, die unteren Schaltflächen sowie die identische Darstellung im Einzelschnitt und in Batch-CAN kontrollieren.

## Abschluss und Sicherung von Cluster A

Die persönliche Sichtprüfung des vereinheitlichten Dialogs (Einzelfilm und Batch-CAN) ist erfolgreich bestätigt. Der letzte optische Verbesserungshinweis wurde umgesetzt: Der MP4Box-Warnhinweis liegt im fest sichtbaren unteren Bereich der gemeinsamen Dialogansicht. Der Diagnosebereich und die technischen Details können bei wenig Bildschirmplatz scrollen. Die Entscheidungsschaltflächen bleiben erreichbar.

| Prüfung | Ergebnis |
|---|---|
| Release-Build 2.0.0.77 | 0 Fehler; 7 NU1900-Warnungen zur nicht erreichbaren NuGet-Sicherheitsrisikoabfrage |
| Gezielte Tests einschließlich kompaktem Dialog (620 × 420 DIP) mit langer Diagnose und geöffneten Details | 168 bestanden, 0 fehlgeschlagen |
| Gesamtlauf | 2.582 bestanden, 7 fehlgeschlagen, 2 übersprungen |
| Vergleich der fehlgeschlagenen Tests | Exakt dieselben sieben Prüfumgebungsfehler wie im persönlichen Sichtprüfungsstand |
| Portable-Programmdateien | Abgleich mit den getesteten Release-Binärdateien per SHA-256 |
| Mitgelieferte Werkzeuge, Portable und ZIP | SHA-256-Abgleich, Dateimanifest im Prüfpaket |

Der Entwicklungsstand von Cluster A wurde lokal mit Commit, Git-Bundle, Portable-Prüffassung und Prüfnachweisen gesichert. Die seinerzeit vorgesehenen persönlichen Funktionsrestpunkte und die letzte optische Prüfung gelten nach dem KISS-Abgleich als technisch ausreichend nachgewiesen, nicht als nachträglich persönlich bestanden. Die bisherigen persönlichen und automatisierten Nachweise gelten jeweils für den angegebenen Stand.
