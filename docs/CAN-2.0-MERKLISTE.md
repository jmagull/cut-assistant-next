# Entwicklungsmerkliste – Cut Assistant Next 2.0

## Build 79 – Abschlussstand 01.01.2027

A1–A7, B, C3, C4 und D1 funktional abgeschlossen und im dokumentierten Umfang persönlich abgenommen. Abschlussnachprüfung 6/6, letzte Server-C4-Prüfung separat 4/4. C1 versionierte Paketnamen umgesetzt und persönlich abgenommen, C2 [öffentliche TODO.md](../TODO.md) erstellt. Vollständiger Release-Build und Regression 2.907/2.907 bestanden; persönlicher NuGet-Abgleich 11/11 ohne Sicherheitsmeldungen. Persönliche Paketabnahme und endgültige Release-Freigabe am 01.01.2027 abgeschlossen. Weitere Entwicklungsideen bleiben Build 80 vorbehalten. [Finaler Abnahmenachweis](ABNAHMESTAND-BUILD79-RELEASE-20270101.md). Die folgenden datierten Zwischenstände sind historische Nachweise; C5, LosslessCut und weitere zukünftige Wünsche bleiben offen. [Konsolidierung](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md).

## Build 79 · Cluster A (29.12.2026)

Verbindliche Basis: veröffentlichter Build 77. Build 78 bleibt ein separater, nicht übernommener Entwicklungsstand. Die Arbeiten A1–A5 sind umgesetzt und in der Portable-Prüffassung 2.0.0.79 am 29.12.2026 persönlich mit 5/5 bestandenen Prüfpunkten abgenommen: flackerarme inkrementelle Aktualisierung, Sammelupload mit gemeinsamer Bestätigung, nicht blockierende Upload-Erfolgsmeldungen, gemeinsames Entfernen erledigter Einträge und Hintergrundbetrieb bei erhaltener Batch-Sitzung. Gezielte automatisierte Regression 232/232 bestanden. [Prüf- und Abnahmenachweis](PRUEFHINWEISE-BUILD79-CLUSTER-A.md). Cluster B und die übrigen Vormerkungen waren zunächst bis zum ausdrücklichen Folgeauftrag zurückgestellt.

Ergänzung A6 freigegeben, umgesetzt und persönlich abgenommen: unabhängig konfigurierbare Größen-/Format- und Bildraten-Rückfragen, beide standardmäßig aktiv. Kein globaler Expertenmodus; technische und fachliche Schutzprüfungen unverändert. Erster A6-Stand: gezielte automatisierte Regression 603/603 bestanden (598 App, 5 Cutlists). Einstellungen, automatische Umrechnung 25 → 50 fps und Statusdarstellung persönlich akzeptiert. Nachkorrektur der zusätzlichen Format-Rückfragen in allen Ladepfaden: gezielte automatisierte Regression 637/637 bestanden; persönliche Nachprüfung 6/6 bestanden (vier Kombinationen, direktes lokales Laden und Persistenz nach Neustart). [Prüf- und Abnahmenachweis A6](PRUEFHINWEISE-BUILD79-A6.md). Cluster A (A1–A6) persönlich abgenommen; Cluster B war zu diesem Zeitpunkt noch zurückgestellt.

Ergänzung A7: statische rote Warnung im Hauptfenster bei laufendem Batch-CAN, Detailfortschritt ausschließlich im Batch-Fenster. Umsetzung separat auf persönlich abgenommenem A1–A6-Stand; gezielte automatisierte Regression 638/638 bestanden, persönliche Nachprüfung am 29.12.2026 mit 3/3 bestandenen Prüfpunkten abgeschlossen. [Prüf- und Abnahmenachweis A7](PRUEFHINWEISE-BUILD79-A7.md). Cluster A (A1–A7) persönlich abgenommen; der separate Arbeitsauftrag für Cluster B bleibt unverändert.

## Build 79 · Cluster B (29.12.2026)

Nach vollständig persönlicher Abnahme von A1–A7 ausdrücklich freigegeben: benutzer- und qualitätsübergreifende Serversuche bei individualisierten OTR-Aufnahmen. Umsetzung auf dem gesicherten Cluster-A-Abnahmecommit `036d7e18a65bc4eb13b0519db4951e1c64ae163d`. Eine breite Suchanfrage, strikte Filterung derselben Ausstrahlung, individuelle Vorlagen, Qualitätsfilter und bestehende Schutzmechanismen; keine automatische Zeitachsenanpassung. Gezielte automatisierte Regression der ursprünglichen Serversuche 673/673 bestanden; benutzerübergreifende Suche mit „The Christmas Chalet“ persönlich erfolgreich erprobt. Ergänzung der lokalen Suche freigegeben und umgesetzt: gemeinsamer Suchvergleich, Qualitätsfilter und Vorlagen-Hinweise in den bisherigen Suchordnern, strikte Herkunftsprüfung und unveränderter Identitäts-/Überschreibschutz. Gezielte Regression der Ergänzung 694/694 bestanden. Tagesabschluss 29.12.2026: wechselseitige User-Suche mit „The Christmas Chalet“ serverseitig und lokal, HQ/HQk bei „Eine Weihnachtsgala für Olivia“, Vorlagen-Kennzeichnung sowie klassische Suche und Einlesen der Witty-Cutlist bei „Konklave“ persönlich bestanden. Zum Tagesabschluss war die persönliche Übernahme einer Vorlage mit anderer User-ID noch offen. [Prüfhinweise Cluster B](PRUEFHINWEISE-BUILD79-CLUSTER-B.md).

**Abschluss Cluster B (30.12.2026):** Ralfs HQ-Cutlist anderer User-ID als Vorlage für die eigene HQk-Aufnahme „The Christmas Chalet“ persönlich erfolgreich übernommen, mit allen drei Schnittmotoren geschnitten und persönlich freigegeben (Bild, Ton, Schnittübergänge und Werbeblitzerfreiheit einwandfrei). Der alte Qualitätsfilter `IncludeOtherQualities` einschließlich Checkbox wurde entfernt. Alle zulässigen Qualitäten sind stets in beiden Suchquellen sichtbar, auch bei älteren Profilen. A6 und Schutz-/Identitätslogik unverändert. 698/698 gezielte Tests bestanden, Cluster B technisch abgeschlossen. [Abschlussnachweis](ABNAHMESTAND-BUILD79-CLUSTER-B-ABSCHLUSS-20261230.md). Vollständige Regression und Release-Vorbereitung bleiben späteren Aufträgen vorbehalten.

## Build 79 – Cluster C (30.12.2026)

C1 versionierte Paketdateinamen und C3 dynamische Schnellbausteine/Autorenfavoriten umgesetzt; [Prüfhinweise C1/C3](PRUEFHINWEISE-BUILD79-C1-C3.md). C3-Nachkorrektur mit Drag & Drop in beiden Listen, editierbaren Beispielen und hellgrünen Favoritenzeilen umgesetzt. [Prüfhinweise Nachkorrektur](PRUEFHINWEISE-BUILD79-C3-REIHENFOLGE.md). C3 am 30.12.2026 persönlich mit 6/6 Prüfpunkten abgenommen, gezielte automatisierte Regression 708/708 bestanden, keine weiteren C3-Änderungswünsche. [Abschlussnachweis](ABNAHMESTAND-BUILD79-C3-ABSCHLUSS-20261230.md). C3 abgeschlossen; C1 finale Setup-/Paketprüfung und Veröffentlichung bleiben offen. Die Favoriten stehen in den Cutlist-Einstellungen als wiederverwendbare Liste zur Verfügung, keine automatische Auswahl. D1 verwendet dieselbe Trefferliste. C4 (redaktionelle Bearbeitung eigener Cutlists) abgeschlossen; gezielte Regression 789/789 bestanden, Hauptfenster und Batch-CAN am 30.12.2026 im dokumentierten Umfang persönlich abgenommen. [Abschlussnachweis](ABNAHMESTAND-BUILD79-C4-ABSCHLUSS-20261231.md). [Prüfhinweise C4](PRUEFHINWEISE-BUILD79-C4.md). C5 (globaler Cutlist-Offset) bis zu weiteren Praxisfällen zurückgestellt.

## Build 77 · Weitere Entwicklungsplanung (22.12.2026)

**Abschlussnachtrag 27.12.2026:** Build 77 ist laut Anwender funktional abgeschlossen und persönlich abgenommen; letzte Nachabnahme der Spaltenbreiten erfolgreich. Die ausdrücklich freigegebene Konsolidierung enthält keine Funktionsänderung; vollständige Regression 2.708/2.708 bestanden. [Entwicklungs- und Prüfnachweis](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md) · [Konsolidierungsbericht](CAN-BUILD77-KONSOLIDIERUNG-20261227.md). Alle weiterführenden Arbeitspakete sind zukünftigen Builds vorbehalten. Finale Paketierung und Veröffentlichung ausschließlich nach neuem ausdrücklichem Auftrag.

B1/B2 kurzabgenommen und B3/B9 persönlich mit 11/11 Prüfpunkten abgenommen.
Die [B3/B9-Prüfhinweise](PRUEFHINWEISE-BUILD77-B3-B9.md) dokumentieren
auch den nachgeholten Fremd-Cutlist-Überschreibschutz. Die
[zusammengeführte KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md)
unterscheidet persönliche Bestätigungen, ausreichende technische
Nachweise und verbliebene Risiken. Keine Veröffentlichung.

| Arbeitspaket | Status und Umfang |
| --- | --- |
| B4/B5/B6 – Kontrollplayer und persönliche Freigabe | 9/14 persönlich bestanden. Nr. 10, optische Nachprüfung Nr. 9, Nr. 13 und 14 technisch ausreichend bzw. durch frühere Praxisabnahmen abgedeckt; keine erneute künstliche persönliche Prüfung. Nr. 11/12: Schutzlogik technisch nachgewiesen; vollständige reale Schnittkorrektur im normalen Betrieb nicht gesondert persönlich gemeldet. Der Anwender hat Build 77 insgesamt funktional und persönlich abgeschlossen; keine zusätzliche Prüfung ohne Folgeauftrag. [Prüfhinweise B4/B5/B6](PRUEFHINWEISE-BUILD77-B4-B5-B6.md). |
| B7 – Freiwillige Bewertung | Persönlicher Batch-Praxistest: zwei Filme erfolgreich geschnitten, geprüft, freigegeben und bewertet; Bewertungen auf cutlist.at angekommen. Abschlusskorrektur vom 26.12.2026: vollständig erledigte Aufträge aus „Prüfen“ entfernen; freiwillige Aktionen im freigegebenen Auftrag per „Entfernen“ beenden. Anwender hat B7 persönlich erfolgreich getestet und abgenommen. [Prüfhinweise](PRUEFHINWEISE-BUILD77-B7.md). |
| B8 – Sammelfreigabe | Umgesetzt (26.12.2026); am 27.12.2026 vom Anwender ausdrücklich als persönlich erfolgreich getestet und abgenommen bestätigt. Explizite Mehrfachauswahl mit dynamischem Zähler, sichere Ausgabeprüfung je Film. [Prüfhinweise](PRUEFHINWEISE-BUILD77-B8.md). |
| Batch-CAN – Tableau-Erweiterung | Umgesetzt und persönlich abgenommen (27.12.2026): zusätzliche Spalte „Erledigt“, farbige Statuszähler, blaue Auswahl, neutrale Zustände. Freiwillige Aktionen bleiben zugänglich, keine automatischen Serveraktionen. Keine weiteren optischen Änderungen. [Prüfhinweise](PRUEFHINWEISE-BUILD77-TABLEAU.md). |
| Batch-CAN – Erneuter Upload korrigierter eigener Cutlists | Umgesetzt und persönlich abgenommen (27.12.2026): fassungsbezogener Uploadnachweis für korrigierte Schnittgrenzen und bewusst geänderte veröffentlichte Angaben. Metadatenkorrektur bei passendem freigegebenem Film in „Erledigt“; Schnittkorrektur erst nach neuer persönlicher Freigabe. Alte Uploadhistorie, fremde Herkunft und Duplikatschutz bleiben berücksichtigt. [Prüfhinweise](PRUEFHINWEISE-BUILD77-UPLOAD-KORREKTUR.md). |
| Usability – Dateiname kopieren / Tastenkürzel-Dialog | Beide persönlich abgenommen (27.12.2026). Spaltenbreiten: persönliche Erstabnahme nicht erfolgreich; Nachkorrektur speichert gemessene feste WPF-Breiten unabhängig von der Übernahme der Tastenkürzel. Speicherung nach CAN-Neustart erfolgreich nachabgenommen. [Erstprüfung](PRUEFHINWEISE-BUILD77-USABILITY.md) · [Nachkorrektur](PRUEFHINWEISE-BUILD77-SPALTENBREITEN.md). |
| **P1 – Bildzeitfehler bei otr-can Light / otr-can: ausdrücklich bestätigter MP4Box-Fallback** | Analyse vom 22.12.2026 („Gletschergrab“ und „Star Wars – Die letzten Jedi“): periodische doppelte Bildzeiten bereits beim Lesen der AVI vorhanden, auch nach MP4-Umpacken; MP4Box repariert sie nicht. Allgemeines einheitliches Bedienkonzept für Einzelschnitt und Batch-CAN, unveränderte Zeitprüfung und Behaltebereiche, nur verfügbare und ausdrücklich bestätigte Alternativen, kein automatischer Motorwechsel. **Umgesetzt am 22.12.2026; persönliche Praxisabnahme der sechs zusammengefassten Fälle durch „alles check :-)“ bestätigt.** Nicht individuell gemeldete Sonderfallvarianten technisch abgedeckt, nicht persönlich bestanden. Vollständiger Build-77-Regressionslauf am 27.12. grün. [Prüfhinweise und Umsetzungsnachweis](PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md). [Analyse und Regressionstest](PRUEFBERICHT-BUILD77-GLETSCHERGRAB-20261222.md). |
| FFmpeg-Funktionsprüfung – AAC-Grenzfall | Offen, eigenständige spätere Arbeit nach Abstimmung: kurze synthetische MP4-Referenz mit AAC-Priming und verkürztem Endpaket prüfen. Die bestehende Sicherheitsprüfung unverändert lassen; keine pauschale Mindestversion und keine globale Sperre aus dem Einzelfall ableiten. [Technischer Befund vom 21.12.2026](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md). |
| **LosslessCut (LLC) Import/Export** | **Offen – eigenständiges Arbeitspaket eines zukünftigen Builds.** Zunächst den Import von LosslessCut-Schnittlisten untersuchen (Format, Zeit-/Schnittgrenzen und sichere Aufnahmezuordnung). Export und Formatkompatibilität anschließend auf Grundlage der Untersuchung gemeinsam abstimmen. Noch keine Umsetzung. |

## Zukünftige Builds – neue Vormerkungen vom 27.12.2026

| Arbeitspaket | Untersuchungs- und Abstimmungsumfang (noch nicht umgesetzt) |
| --- | --- |
| MPEG-2-Unterstützung | Neue OTR-R-Gruppen-Aufnahmen mit MPEG-2 untersuchen; Eignung von Medienanalyse, Navigation, Zeitbasis, Cutlist-Grenzen, vorhandenen Schnittmotoren und Ausgabeformaten prüfen. Keine pauschale Zusage der Kompatibilität. |
| Optionale optimierte H.264-Arbeitskopie | Machbarkeit eines freiwillig gewählten, nachvollziehbaren Arbeitsformats untersuchen, insbesondere frame-/zeitgerechte Cutlist-Zuordnung, Qualität, Zeit- und Speicherbedarf sowie unveränderter Originalschutz. Keine automatische Neukodierung oder Aktivierung. |
| Benutzerübergreifende Cutlist-Suche / Zeitachsenkompatibilität | Server- und lokale Suche sowie ausdrücklich gewählte Vorlagen derselben Ausstrahlung in Build 79 Cluster B umgesetzt; Server- und lokale Suche einschließlich beider User-IDs („The Christmas Chalet“), HQ/HQk und klassische OTR-Suche persönlich bestanden. Persönlicher Import einer HQ-Vorlage anderer User-ID in HQk am 30.12.2026 mit drei Schnittmotoren persönlich freigegeben; alter Qualitätsfilter entfernt. Systematische Untersuchung und etwaige automatische Zuordnung unterschiedlicher Zeitachsen bleiben ein separates offenes Arbeitspaket. Sichere Aufnahmezuordnung und Schutz fremder Vorlagen bleiben verbindlich. |
| Favorisierte Cutlist-Autoren | C3.1 umgesetzt: freiwillige hellgrüne Trefferzeilen mit grün/fetten Autorennamen ohne Filter, Ergebnissortierung oder Vorauswahl; editierbare und frei sortierbare Favoritenliste. C3 persönlich abgenommen (30.12.2026, 6/6); D1 verwendet die gleiche Favoriten-Hervorhebung im Auswahldialog. |
| Auto-Batch-CAN | D1 umgesetzt und persönlich abgenommen; ausdrücklich zugeordnete Cutlist startet automatisch über die bestehende Queue. AVI/R-Group-Autoverarbeitung bleibt zurückgestellt. Keine stillschweigende Freigabe, Bewertung, Upload oder Veränderung von Originalen; Entscheidungen und Schutzmechanismen bleiben erhalten. |
| Schnittvorschau aller Übergänge | Zusammenhängende persönliche Kontrollvorschau aller Schnittübergänge mit einstellbarer Wiedergabedauer konzipieren. Keine automatische Freigabe durch Wiedergabe. |

Reihenfolge, Prioritäten und konkrete Abnahmekriterien werden erst für die jeweiligen zukünftigen Builds abgestimmt. Keine dieser Vormerkungen wird in Build 77 begonnen.

## Vorgemerkte Arbeiten nach Build 76

| Thema | Vorgemerkter Wunsch |
| --- | --- |
| Batch-CAN | Hintergrundverarbeitung: bestehender Sitzungserhalt in Build 79 Cluster A durch „In den Hintergrund“ ausdrücklich zugänglich; persönlich abgenommen (29.12.2026, A5). Auto-Batch-CAN ist in D1 umgesetzt; abschließende persönliche Funktionsprüfung 6/6 bestanden. |
| Halbierungssuche | Wahlweise sekundenbasiert suchen und die schnelle zeitbasierte Navigation nutzen. |
| Mausbedienung | Die Reihenfolge Sekundensprung, Keyframe, Einzelbild prüfen. |
| Sekundensprungweite | Das Auswahlfeld kompakter gestalten. |
| Einzelbildsprung | Eine schnellere Wiederholung untersuchen. |
| Fremde Cutlists | Die Originalkommentare übernommener Cutlists abrufbar machen. |
| Schnittprotokolle | Abruf nach persönlicher Freigabe im Build-77-Tableau verwirklicht und persönlich abgenommen; weitere Wünsche bleiben gesonderte Folgeaufgaben. |
| MP4Box | Den Installationshinweis bei gültiger erfolgreicher Funktionsprüfung ausblenden. |
| otr-can Light · Fehlerdialog | In Build 77 umgesetzt (Cluster A und P1); historische Vormerkung erfüllt. Keine darüber hinausgehende Änderung ohne Folgeauftrag. |
| Audio-Paketkopie | Die sichere, unveränderte Übernahme komprimierter Audiopakete bei wechselnden Kanalkonfigurationen allgemein untersuchen. Bestehende Sicherheitsprüfungen sind dabei maßgeblich. |
| Community | Rückmeldungen nach Veröffentlichung sammeln und gemeinsam bewerten. |

Build 76 ist persönlich freigegeben. Die automatisierten Nachweise für den Schutz fremder, qualitätsübergreifender und bildratenumgerechneter Cutlists wurden akzeptiert. Der Praxistest „Bon Appetit“ vom 17.12.2026 dokumentiert kontrollierte Abbrüche bei wechselnder AC-3-Kanalkonfiguration und einen erfolgreichen MP4Box-Fallback. Die genaue Ursache des Kanalprüfungsfehlers ist offen. [Build-76-Matrix](CAN-BUILD76-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md) · [Praxisnachweis](CAN-BUILD76-PRAXISNACHWEISE-20261217.md)

## Build 75

Bildratenübergreifende Cutlist-Übernahme zwischen 25 und 50 fps umgesetzt. HQ/HD mit unterschiedlichen und gleichen Bildraten persönlich geprüft. 50 → 25 fps automatisiert geprüft. Die persönliche Windows-11-Paketabnahme und gegebenenfalls der Gegenlauf mit den Build-75-Bibliotheken bleiben eigenständige Schritte. Cluster E ist weiterhin zurückgestellt. [Build-75-Matrix](CAN-BUILD75-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md)

| Thema | Vorgemerkter Wunsch |
| --- | --- |
| Fenster | Die Namensmaske und der Script-CAN-Editor speichern Größe, Position und Maximierungszustand. Weitere Fenster nach Bedarf an denselben Mechanismus anbinden. |
| Script-CAN · Sprachhilfe | Im Editor umgesetzt. Der verstellbare Trenner und die Sprachhilfe werden in der persönlichen Windows-11-Abnahme geprüft. |
| Script-CAN · Vorlagen | Beim Laden eines Beispielskripts sichtbar machen, welche Vorlage gerade als Grundlage der Bearbeitung dient. |
| Batch-CAN | Abschlussmeldung im Hauptfenster und ausdrücklicher Cutlist-Upload nach Freigabe sind Teil der aktuellen Prüffassung. |
| Batch-CAN · Fensterfokus | Fensterreihenfolge beim Abschluss und beim Schließen des Batch-Fensters auf dem regulären Windows-11-Desktop gemäß Abnahmeanleitung erneut prüfen. |
| Navigation | Individuell einstellbare Sekundensprünge, einschließlich einer wählbaren Dauer von 20 Sekunden. |
| Cluster G | otr-can Light in Build 74 integriert. Persönliche Gesamtabnahme am 06.12.2026 mit 32/32 bestanden. [Abschlussbericht](../CAN-BUILD74-CLUSTER-G-ABSCHLUSSBERICHT-20261206.md) |
| Optionale Folgepakete | LosslessCut-Import/-Export als eigenständiges offenes Arbeitspaket nach Cluster B (siehe oben); die weiteren offenen Punkte aus der Funktionsplanung weiterverfolgen. |
| Cluster D · Punkt 11 | **Credits und Dank** im Fenster und in der README ergänzen. Das Originalprojekt [otr](https://codeberg.org/mipi/otr) von mipi und die Basisversion otr 0.12.0 würdigen. Die Weiterentwicklung als CAN-Schnittmotor otr-can eindeutig benennen. Martin für die ursprüngliche Idee und AutoIt-Implementierung der visuellen Werbesuche danken und die Weiterentwicklung als Spotlight-CAN beschreiben. Autoren, Projektverweise und Lizenzangaben anhand der Originalquellen prüfen und die Lizenzunterlagen bei Bedarf ergänzen. Darstellung bei unterschiedlichen Auflösungen und Skalierungen ohne Textabschneidung prüfen. |
| Cluster D · Punkt 12 | **Build-Nummer** in der Kopfzeile des Hauptfensters dauerhaft anzeigen, optisch zurückhaltender als den Produktnamen. Aus der tatsächlich ausgeführten Programmversion ermitteln und für Installation, Portable und Entwicklungsprüffassung prüfen. |

## Build 74 · Cluster F

| Arbeitspaket | Navigationswunsch von Ralf |
| --- | --- |
| F1 | Tastenkürzel für die vorherige und die nächste Schnittgrenze im Schnittshuffle individuell belegen. |
| F2 | Die aktive Sekundensprungweite über Pfeil hoch und Pfeil runter aus den vorhandenen Stufen wählen. |
| F3 | Über der Videovorschau des Hauptfensters mit dem Mausrad unmittelbar bildweise navigieren. |

Die persönliche Gesamtabnahme von Cluster F am 05.12.2026 war mit 15 von 15 Prüfpunkten erfolgreich. Darunter sind die Abnahme der korrigierten Mausradnavigation sowie die Prüfungen von Schnittshuffle, Sprungweite und Wiederholverzögerung. Nach dem kurzen persönlichen Kontrolltest der technisch bereinigten Prüffassung kann Cluster F endgültig abgeschlossen werden. Die Machbarkeit und die persönlichen Filmschnitte mit otr-can Light sind im [Cluster-G-Bericht](../CAN-BUILD74-CLUSTER-G-UMSETZUNGSBERICHT-20261205.md#persönliche-praxistests) dokumentiert. Cluster E zur experimentellen AAC-Zeitlückenreparatur ist zurückgestellt. Der reguläre NuGet-Audit und die drei Medienprozesstests sind abgeschlossen. Die vier NTFS-Berechtigungstests wurden am 06.12.2026 auf dem regulären Windows-11-Arbeitsrechner mit 4/4 bestanden. Die persönliche Paketabnahme steht an. [Build-74-Matrix](CAN-BUILD74-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md) [Umsetzungsbericht Cluster F](../CAN-BUILD74-CLUSTER-F-UMSETZUNGSBERICHT-20261205.md)

Die E-AC-3-Verarbeitung aus Build 64 und die Namensmaske II aus Paket 2 gehören zum 2.0-Funktionsstand. Die Punkte der ursprünglichen Tabelle sind Folgeaufgaben.

## Build 79 – D1 (31.12.2026)

Auto-Batch-CAN nutzt die bestehende Batch-Warteschlange: Beim Öffnen erscheint unmittelbar die Filmübersicht des unter Einstellungen → Standardordner festgelegten Quellordners. Neue Videodateien werden automatisch ergänzt; kein zusätzlicher Dateiauswahldialog, kein Ordnerwechsel- oder Aktualisieren-Button. Film markieren und „Cutlist auswählen …“ anklicken (oder Film doppelklicken); der bekannte Cutlist-Auswahldialog mit lokalen und Server-Cutlists sowie Autorenfavoriten öffnet sich nur bei Bedarf. Erst „In Batch-CAN“ erteilt den Auftrag; der Schnitt startet bei freiem Motor automatisch. Die Filmtabelle zeigt ausschließlich MP4/AVI mit Dateiänderungsdatum (neueste zuerst, individuell sortierbar). Während des Schnitts erscheint die statische rote Warnzeile; Detailfortschritt bleibt in Batch-CAN. Bereits eingereihte Filme sind gekennzeichnet und vor doppeltem Einreihen geschützt. „Auto-Batch-CAN verlassen“ schließt nur die Arbeitsoberfläche. Unter Einstellungen → Cutlists → Batch-CAN ist der Standardmotor dauerhaft wählbar. Nicht eingereihte Aufnahmen (R-Group, AVI, keine passende Cutlist, abgebrochene Auswahl oder nicht abgeschlossene Vorbereitung) bleiben mit Begründung ausschließlich in der Filmübersicht. AVI-Vorlagen für geeignete MP4-Quellen bleiben erlaubt. Tatsächlich erteilte Aufträge mit Fehlern oder notwendigen Entscheidungen bleiben in Batch-CAN. Keine automatische Freigabe, Bewertung, Veröffentlichung oder Motorumschaltung. Manuelles Schneiden bleibt möglich; bei individualisierten Originalen erscheint der bekannte Hinweis auf möglicherweise abweichende Schnittpunkte.

D1-Filmübersicht im bisherigen Arbeitsablauf persönlich positiv bestätigt; abschließender D1/C4-Feinschliff technisch umgesetzt. Eigene Cutlists bleiben auch bei Schnittkorrekturen bearbeitbar. Gezielte Regression 856/856 bestanden. Persönliche Abschlussprüfung 6/6 bestanden; öffentliche TODO.md (C2) erstellt, vollständige Regression 2.907/2.907 bestanden. C5 (globaler Offset), LosslessCut-Import/Export, persönliche Paketabnahme und Veröffentlichung bleiben offen. [Prüfhinweise](PRUEFHINWEISE-BUILD79-D1-FILMUEBERSICHT.md).

[Gemeinsame Prüfhinweise D1/C4](PRUEFHINWEISE-BUILD79-D1-C4-FEINSCHLIFF.md). Keine weiteren Merkliste-Punkte vorgezogen.

Build 79 – C4 letzter Nachtrag (31.12.2026): lokale Schnittkorrektur einschließlich Metadatenerhalt und erneutem Realfilmschnitt mit „Liftoff“ persönlich abgenommen. Servernormalisierung bei eigener exakt passender Cutlist korrigiert; gezielte Prüfung 153/153 bestanden. Persönliche Server-Nachprüfung am 31.12.2026 mit 4/4 bestätigten Prüfpunkten bestanden; C4 abgeschlossen. [Prüfhinweise](PRUEFHINWEISE-BUILD79-C4-SERVER.md). Keine anderen Merkliste-Punkte vorgezogen.
