# Cut Assistant Next 2.0 – Persönliche Windows-11-Abnahme

**Build 79:** Die bisherige Windows-11-Abnahme bleibt historisch erhalten. Für die aktuelle persönliche Paket-/Upgrade-Prüfung verwende [Paketabnahme Build 79](PRUEFANLEITUNG-BUILD79-PAKET.md).

Verwende für Installation, Upgrade und Deinstallation eine Windows-11-x64-VM mit Snapshot oder eine eigens dafür vorgesehene Testumgebung. Für Schnitt- und Berechtigungstests genügt künstliches Material aus der [Windows-11-Gegenprüfung](WINDOWS-11-GEGENPRUEFUNG-2.0.md). Vorher die Paketdateien mit `Get-FileHash -Algorithm SHA256 -LiteralPath <Datei>` gegen `SHA256SUMS.txt` abgleichen.

## Status der persönlichen Abnahme

**Build 77 (endgültige Release-Freigabe 27.12.2026):** Persönliche Funktionsabnahme abgeschlossen, vollständige Regression 2.708/2.708 bestanden. Keine umfassende erneute persönliche Funktionsprüfung verlangt. Die finale Build-77-Paketierung ist ausdrücklich freigegeben. Die nachfolgenden historischen Paketprüfungen beziehen sich auf Build 76 und frühere Stände, nicht auf den neuen Build-77-Paketsatz. Die gezielte persönliche Paketabnahme von Build 77 wurde laut Anwender-Rückmeldung erfolgreich abgeschlossen. [Build-77-Abnahme](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md) · [Konsolidierungsbericht](CAN-BUILD77-KONSOLIDIERUNG-20261227.md)

Die persönliche Abnahme von **Cut Assistant Next 2.0.0.76** ist abgeschlossen. Die VM bestätigte **87/87** Paketdateien, **319/319** Programmdateien und Dateiversion **2.0.0.76**. Für den Schutz fremder Vorlagen, anderer Aufnahmequalitäten und Bildratenumrechnungen wurden die automatisierten Nachweise akzeptiert. Die neun VM-Systemprüfungen von Build 75 und die sechs persönlichen Schritte zum Überschreiben aus der damaligen Korrektur bleiben historische Nachweise. [Praxisnachweise](CAN-BUILD76-PRAXISNACHWEISE-20261217.md)

Die Paketabnahme umfasst Setup-Upgrade auf dem Arbeitsrechner, Portable-Start und die VM-Prüfung mit Setup, Upgrade und Deinstallation. `Test-Can76Package.ps1` prüft die Paketdateien und mit `-ProductDir` die entpackte oder installierte Programmablage. [Windows-11-Gegenprüfung](WINDOWS-11-GEGENPRUEFUNG-2.0.md)


## Build 77 – persönliche Paketabnahme (abgeschlossen)

**Persönlicher Nachweis (Anwender-Rückmeldung vom 27.12.2026):** Setup- und Portable-Abnahme erfolgreich; Installation, Programmstart, Einstellungen und Deinstallation erfolgreich geprüft. 8/8 SHA-256-Paketprüfsummen, Portable-ZIP 637/637, tatsächlich installierte Programmablage in der Windows-11-VM 637/637 Manifestdateien, Programm- und Setup-Dateiversion 2.0.0.77. Die folgende ursprünglich geplante Detailcheckliste bleibt als historische Anleitung erhalten; nicht einzeln berichtete Schritte werden nicht nachträglich als gesondert bestätigt markiert.

- [ ] Arbeitsrechner: veröffentlichte Vorgängerversion regulär aktualisieren; vor dem Upgrade ausdrückliche Zustimmungsabfrage prüfen. CAN schließen, zuvor vorhandene Einstellungen, Fensterpositionen, Werkzeuge, Tastenkürzelspalten und Namensskripte kontrollieren. Start, Anzeige 2.0 / Build 77 und Dateiversion 2.0.0.77 bestätigen.
- [ ] Portable: das vollständige ZIP frisch in einen eigenen Ordner entpacken; Manifest prüfen, CAN starten, Version und kurzen normalen Bedienablauf prüfen. Portable verwendet dasselbe Benutzerprofil; für Isolation eigenes Windows-Konto/VM nutzen.
- [ ] Windows-11-VM: frische Installation und gegebenenfalls Upgrade im vorgesehenen VM-Snapshot, Start, Verknüpfungen, Versionsanzeige, Werkzeugkonfiguration und Programmdateimanifest prüfen. Deinstallation in der VM kontrollieren; keine Originalaufnahmen oder Cutlists löschen.
- [ ] In beiden Umgebungen die Paketprüfsummen vor Installation vergleichen und die tatsächlich installierten/entpackten Dateien anhand des Paketprüfskripts bestätigen. Im Paketsatz: `pwsh -NoProfile -File .\Test-Can77Package.ps1` und zusätzlich mit `-ProductDir 'C:\Pfad\zum\Programmordner'` für Portable bzw. Installation.

Die bereits bestandenen 2.708 automatisierten Tests und persönlichen Funktionsabnahmen werden nicht erneut verlangt. Die nachfolgende Build-76-Checkliste ist historisch.

## Kompakte Checkliste (historisch: Build 76)

- [x] Paketsatz und SHA-256-Manifest in der Windows-11-VM vollständig geprüft.
- [ ] Setup-Upgrade auf dem Arbeitsrechner durchführen und Version 2.0.0.76, Benutzereinstellungen, Fensterpositionen, Werkzeuge und Skripte prüfen. Installierten Programmordner mit `-ProductDir` abgleichen.
- [ ] Portable frisch entpacken, Verzeichnis prüfen und Anwendung starten.
- [ ] Windows-11-VM mit dem neuen Setup und Upgrade prüfen. Deinstallation im dafür vorgesehenen Snapshot kontrollieren.
- [ ] Eigene lokale Cutlist zur identischen Aufnahme laden, Grenzen ändern, Überschreiben ablehnen und danach bestätigen. Geänderte Datei neu laden.
- [x] Vorlagenschutz für fremde Cutlists, andere Aufnahmequalität und Bildratenumrechnung anhand der automatisierten Ergebnisse akzeptiert.
- [x] Persönlichen Gegenlauf aus den Build-76-Paketbibliotheken abgeschlossen. NTFS 4/4, Medienprozesse 3/3, alle sieben Bibliotheksprüfsummen bestätigt.
- [x] Persönlicher Schnittversuch „Bon Appetit“ und erfolgreicher MP4Box-Fallback dokumentiert. [Praxisnachweise](CAN-BUILD76-PRAXISNACHWEISE-20261217.md)

## Integritätsprüfung in der Test-VM

Im Ordner des Paketsatzes die archivierten Dateien vor der Installation prüfen. Nach dem Entpacken von Portable und nach der Installation beziehungsweise dem Upgrade denselben Befehl für den entsprechenden Programmordner ausführen.

```powershell
pwsh -NoProfile -File .\Test-Can76Package.ps1
pwsh -NoProfile -File .\Test-Can76Package.ps1 -ProductDir 'C:\Pfad\zum\entpackten\Portable'
pwsh -NoProfile -File .\Test-Can76Package.ps1 -ProductDir 'C:\Program Files\Cut Assistant Next'
```

Der letzte Aufruf prüft die tatsächlichen installierten Dateien gegen dasselbe Manifest wie Portable. Der Prüfbefehl liest nur Dateien und startet keine Installation.

## Installation, Upgrade und Portable

Die gezielte Cutlist-Abnahme zu **2.0.0.70** bleibt als Vorgeschichte dokumentiert. Die Prüfschritte unten gelten für Build 76. Für **2.0.0.69** wurden Bedienung und Fensterreihenfolge auf zwei Bildschirmen persönlich bestätigt. Für **2.0.0.68** sind Setup, Upgrade, Script-CAN und sechs Batch-Schnitte persönlich bestätigt. Beim Schließen von Batch-CAN auf Bildschirm 2 trat die beanstandete Fensterreihenfolge mehrfach auf. Auf 2.0.0.67 waren Mehrfilm-Batch, Schnittprüfung und Freigabe, Upload mehrerer eigener Cutlists, ausdrücklich bestätigte E-AC-3-Neukodierung, kontrollierter AAC-Fallback zu MP4Box, der Script-CAN-Editor, bidirektionale Namensübernahme und der Batch-Abschlusshinweis bereits persönlich bestätigt.

| Fall | Vorgehen | Erwartetes Ergebnis | Befund |
| --- | --- | --- | --- |
| Frische Installation | VM-Snapshot ohne CAN starten. Setup manuell öffnen und Standardpfad prüfen. | `C:\Program Files\Cut Assistant Next`, Startmenü **Cut Assistant Next → Cut Assistant Next**, passendes CAN-Symbol. Eine gewählte Desktop-Verknüpfung heißt **Cut Assistant Next**. | Offen |
| Start und Version | Programm über das Startmenü öffnen. Info-Dialog und Dateieigenschaften ansehen. | Fenstertitel **Cut Assistant Next · 2.0**, Build-Anzeige **Build 76**, technische Dateiversion **2.0.0.76**. Unter `tools\otr-can` liegt der mitgelieferte Motor. | Offen |
| Reguläres Upgrade | In einem zweiten VM-Snapshot die reguläre Vorgängerversion installieren. Einen Testordner, Test-Werkzeugpfade und eine individuelle Namensmaske anlegen. Falls eine frühere 65-Prüffassung im Testprofil vorhanden ist, ein eigenes Testskript speichern. Die 2.0-Installationsstrecke bewusst bestätigen. | Reguläre Installation wird als Upgrade geführt. Einstellungen, Testskript, Test-Cutlists und Werkzeugpfade bleiben erhalten. Frühere Prüffassungen bleiben ihren eigenen Installereinträgen zugeordnet. | Offen |
| Deinstallation | CAN schließen und den regulären Eintrag über **Einstellungen → Apps → Installierte Apps** deinstallieren. | Der zugehörige reguläre Programmordner und die zugehörigen Links werden entfernt. Test-Cutlists und CAN-Benutzereinstellungen bleiben erhalten. | Offen |
| Portable | ZIP vollständig in einen neuen Testordner entpacken. `CutAssistantNext.App.exe` öffnen. Version, Skriptkatalog und Werkzeugpfade im gleichen Testprofil prüfen. | Derselbe Funktionsstand und dieselben Profileinstellungen. Der ZIP-Start legt keine Setup-Einträge oder Verknüpfungen an. | Offen |

Die reguläre Setup-Kennung wurde von der bestätigten Vorgängerlinie übernommen. Die Build-64- und Build-65-Prüffassungen besitzen andere Kennungen. Soll eine davon entfernt werden, zuerst den zugehörigen Eintrag und den Pfad eindeutig identifizieren und ihre eigene Deinstallation bewusst auslösen. Einen verbliebenen Link vor manueller Entfernung auf sein Ziel prüfen.

## Power-User-Anordnung in Build 76

| Prüfung | Vorgehen und Erwartung | Status |
| --- | --- | --- |
| Reguläres Setup-Upgrade von Build 73 und Portable-Start | Profil und Fenstergeometrie übernehmen. Power-User 1 und 2 jeweils separat wählen. CAN bei großzügiger Normalgröße vollständig beenden und erneut starten. Die Ansicht erscheint unmittelbar nach dem ersten Layout. Video und Cutlist ohne vorherige Größenänderung laden. Die Schnitttabelle ist im vorgesehenen Bereich sichtbar. | Offen |
| Rückfall und Rückkehr | Hauptfenster knapp unter die erforderliche Breite bringen. Standard mit Hinweis erscheint. Wieder verbreitern und die automatische Rückkehr prüfen. Power-User 2 soll die vier Marker geschlossen anzeigen. Erneut starten und die erhaltene Präferenz prüfen. | Offen |
| Maximieren, Wiederherstellen und echte DPI-Änderung | Mit einer breiten und einer schmalen Normalgeometrie prüfen. CAN auf Monitoren mit beispielsweise 100 % und 150 % in beide Richtungen verschieben und jeweils maximieren und wiederherstellen. Die Ansicht folgt dem nutzbaren Inhalt. | Offen |
| Sichtbarkeit, Bedienung und Fokus | Bei verschiedenen Fensterhöhen sichtbare und verdeckte Scrollbars erproben. Schnittliste scrollen, sortieren, eine Zeile auswählen und die Schnittmarke ändern. Beim Wechsel bleiben Tabelleninhalt und Videowiedergabe verfügbar. Mit einer Fremdanwendung auf dem ersten Monitor die Fensterreihenfolge prüfen. | Offen |

## Fenstergeometrie in Build 76

| Prüfung | Vorgehen und Erwartung | Status |
| --- | --- | --- |
| Profilübernahme durch Setup | In der Test-VM die reguläre 2.0.0.73 verwenden. Mit Hauptfenster, Batch, Spotlight, klassischer Namensmaske und Skripteditor zuvor unterschiedliche Einstellungen speichern. Lautstärke, Sekundensprungweite und Editor-Trenner festhalten. Nach manuell bestätigtem Upgrade prüfen, ob die vorher verfügbaren Maße, Positionen und Zustände sowie die Zusatzwerte übernommen wurden. | Offen |
| Fensterrollen und separater Neustart | Die 28 Rollen anhand des [Fensterkatalogs](FENSTERKATALOG-2.0.md) durchgehen. Bei Schnittanwendung, FFmpeg, Cutlist-Suche, Kontrollplayer, Skriptauswahl und Skriptverwaltung unterschiedliche Größen und Positionen setzen. Nach vollständigem CAN-Neustart und im entpackten Portable im selben Profil prüfen. | Offen |
| Schließwege und Zustand | Schnittanwendung über **Speichern**, **Abbrechen** und Fensterkreuz schließen. Geometrie und Werkzeugeinstellungen jeweils getrennt prüfen. Ein Fenster maximieren, anschließend minimieren und schließen. Es öffnet maximiert. Nach dem Wiederherstellen stimmen seine normalen Maße. Bei einem zuvor normal minimierten Fenster öffnet der Normalzustand. | Offen |
| Zwei Monitore und Skalierung | Bildschirm 1 und 2 real unterschiedlich skalieren, zum Beispiel 100 % und 150 %. Hauptfenster, Schnittanwendung, Batch und Kontrollplayer auf verschiedenen Anzeigen öffnen. Verschieben, neu öffnen und wiederherstellen. Größen, Positionen, Beschriftung, Bild und Bedienbarkeit prüfen. | Offen |
| Monitorverlust und Rückkehr | Ein Nebenfenster auf Bildschirm 2 verschieben. Batch bewusst ausblenden und Bildschirm 2 in der Testumgebung trennen oder deaktivieren. Beim Öffnen und Wiederanzeigen muss das Fenster vollständig bedienbar sein. Zweitmonitor erneut verbinden und die zuvor gewählte Geometrie prüfen. Den Fall nach manueller Änderung der Ersatzposition wiederholen. | Offen |
| Kleine Arbeitsfläche und feste Dialoge | Die Einstellungen bei 100 %, 125 % und 150 % sowie bei kleinerer Arbeitsfläche prüfen. Die vier festen Dialoge durchgehen. Schaltflächen, Scrollen und Tastaturbedienung kontrollieren. | Offen |
| Fensterreihenfolge | Hauptfenster auf Bildschirm 1, Batch und Kontrollplayer auf Bildschirm 2. Jeweils mit sichtbarem und ausgeblendetem Batch prüfen, ob die aktive Fremdanwendung beim Abschluss oder Schließen den Fokus behält. Die Rückkehr zum CAN-Hauptfenster aus dem aktiven Batch beziehungsweise Kontrollplayer ebenfalls prüfen. | Offen |
| NTFS-Berechtigungen | Gegenlauf mit den Build-76-Paketbibliotheken. [Anleitung und Skriptaufruf](WINDOWS-11-GEGENPRUEFUNG-2.0.md) | Persönlich bestanden, NTFS 4/4 und Medienprozesse 3/3. |

## Batch-Regression in Build 76

| Fall | Persönliche Prüfung |
| --- | --- |
| Experimentelle AAC-Reparatur | Eine geeignete Aufnahme einreihen. Die angebotene Reparatur zuerst ablehnen, danach bewusst bestätigen und Batch erneut starten. Bild, Ton, Synchronität und Schnittübergänge im Kontrollplayer prüfen. |
| Arbeitsliste | Einen größeren gemischten Batch mit offenen Prüfungen, eigener Cutlist, fremder bewertbarer Cutlist und einem Eintrag ohne Folgeaktion prüfen. Uploadfehler, erneuten Upload sowie **Ohne Upload fortfahren** prüfen. Offene Zeilen und Anzeige im Hauptfenster abgleichen. |
| Werkzeugpfade | In Setup und Portable bewusst die GPAC-Filter-EXE oder einen fehlenden Pfad prüfen. Auf die richtige MP4Box wechseln und denselben Auftrag erneut einreihen. Ausgabeziel, Schnittbereiche und im Protokoll verwendete Pfade vergleichen. |
| Laufgrenze | Eine Pfadänderung während eines gestarteten Laufs speichern. Pfadsatz im laufenden Batch sowie die neue Konfiguration beim nächsten Start nachvollziehen. Statusmeldung der Werkzeugprüfung bei 100 %, 125 % und 150 % prüfen. |

## Gezielte Cutlist-Abnahme

| Fall | Persönliche Prüfung |
| --- | --- |
| Automatische und manuelle Suche | Eine entschlüsselte OTR-Aufnahme mit bekannter passender Cutlist öffnen und die Suche anschließend über die Schaltfläche erneut starten. In beiden Fällen die Zuordnung, das Format und die Auswahl prüfen. |
| Alternative Qualität | Dieselbe Aufnahme mit aus- und eingeschalteter Option **Auch Cutlists anderer Aufnahmequalitäten anzeigen** prüfen. Vorhandene Qualitätsalternativen derselben Ausstrahlung erhalten mit eingeschalteter Option die bisherige Kennzeichnung und Rückfrage. |
| Lokale Cutlist | Eine exakt passende eigene Datei öffnen. Danach eine lokale Test-Cutlist mit anderem oder leerem `ApplyToFile` manuell öffnen. Die Nachfrage zur Vorlage erscheint. Zuerst ablehnen, anschließend mit geeigneten Testgrenzen bewusst bestätigen. |
| Weiterverarbeitung | Einen passend importierten Schnittstand speichern und in Batch mit persönlicher Ausgabeprüfung verarbeiten. Einen Zweimonitorversuch mit **Schließen** und Fensterkreuz wiederholen. |

Der Fall von Ralf ist als [Offline-Regression](CUTLIST-ZUORDNUNG-BUILD70-20261127.md) abgedeckt. Für eine getrennte Prüfung seiner tatsächlichen Sitzung vollständigen Aufnahmenamen, Schalterstand, XML-Antworten und gegebenenfalls den Download dokumentieren. Persönliche URL-Pfade vor Weitergabe schwärzen.

## Funktionen

| Fall | Vorgehen und erwartetes Ergebnis | Befund |
| --- | --- | --- |
| Hauptfenster | Quelle laden. Standard und beide Power-User-Ansichten umschalten. Rot und Grün vergleichen. Mit Frame-Lupe, Schnittshuffle, Keyframe- und Einzelbildtasten eine Grenze prüfen. Die Tooltips zeigen die aktuell belegten Schnittkürzel. | Offen |
| Cutlists | Eine lokal gespeicherte Test-Cutlist laden, eigene Cutlist erzeugen und wieder öffnen. Der Dateiname bleibt der Aufnahme zugeordnet. Server-Upload und Bewertung nur mit einem ausdrücklich dafür geeigneten eigenen Testeintrag prüfen. | Offen |
| MP4Box | Kleine MP4 mit zwei Behaltebereichen schneiden. Ausgabedatei und Übergänge im Kontrollplayer prüfen. Bei vorhandener Test-Zieldatei erscheint die vorgesehene Entscheidung. | Offen |
| otr-can | Framegenauen Schnitt mit künstlichem AAC-Material prüfen. Bei E-AC-3 je einen geeigneten Paketgrenzschnitt und einen Schnitt mit angebotener Neukodierung testen. Die zweite Variante erfordert Bestätigung. Audio und Synchronität prüfen. | Offen |
| Spotlight-CAN | Über den Spotlight-Einstieg einen Entfernen-Bereich visuell finden. Einen offenen Bereich bis Videoende abschließen, nach CAN übernehmen und dort im Detail prüfen. | Offen |
| Batch-CAN | Zwei gespeicherte Schnittaufträge einreihen. Fertiges Ergebnis persönlich prüfen und freigeben. Beim Neustart startet eine neue Warteschlange. | Offen |
| Script-CAN | **Einstellungen → Namensmaske …** öffnen. Unter **Script-CAN – Skriptverwaltung** auf **Script-CAN öffnen …** klicken. In **Script-CAN – Skriptkatalog** Serie 2 öffnen, Skript anzeigen und als eigene Variante im Fenster **Script-CAN – Namensskript bearbeiten** speichern. Nach einem Neustart in MP4Box, otr-can und der Cutlist-Erstellung über **Script-CAN – Skript auswählen …** erneut übernehmen. | Offen |
| Klassische Namensmaske | In **Einstellungen → Namensmaske …** die klassischen Einstellungen kontrollieren und in den drei Benennungsdialogen **Aus obigen Eingaben neu erzeugen** verwenden. | Offen |
| Beschriftungen | Bei 100 %, 125 % und 150 % Einstellungen, die drei Namensdialoge, den Katalog und den Editor öffnen. Die Beschriftungen und Tooltips kontrollieren. | Offen |
| Fensterreihenfolge beim Batch-Abschluss | Mehrere Aufträge mit Erfolg, Fehler und ausstehender Entscheidung verarbeiten. Den Lauf mit sichtbarem und ausgeblendetem Batch-Fenster wiederholen. Währenddessen einmal einen weiteren Film in CAN bearbeiten und einmal in einer anderen Anwendung arbeiten. CAN behält beim Abschluss die bestehende Fensterreihenfolge und zeigt den Abschlusshinweis. | Offen |
| Rückkehr aus Batch und Kontrollplayer | Das Batch-Fenster während und nach dem Lauf mit der Schaltfläche und mit dem Fensterkreuz schließen. Zusätzlich prüfen, ob ein bereits geöffneter Kontrollplayer beim Abschluss bedienbar bleibt. | Offen |
| Klebecenter | Zwei künstliche, zueinander passende MP4-Dateien öffnen, Reihenfolge und Audioverfahren prüfen, zusammenfügen und Übergang kontrollieren. | Offen |
| Abbruch und Berechtigungen | Die Testfälle in der [Gegenprüfung](WINDOWS-11-GEGENPRUEFUNG-2.0.md) durchführen. Protokolle getrennt vom automatisierten Lauf erfassen. | Offen |

Datum, Windows-11-Version, Paketname, Paket-SHA-256, Ergebnis und gegebenenfalls Protokoll notieren. Eine frühere Abnahme der zugrunde liegenden Entwicklungsstände ersetzt diese Prüfung der konkreten 2.0-Dateien nicht.

Der [gezielte Zweimonitorversuch mit Fensterprobe](BATCH-CAN-FENSTERREIHENFOLGE-20261126.md) dokumentiert den Schließpfad getrennt vom Batch-Abschluss.

## Gezielte Nachprüfung der Korrekturen

| Fall | Vorgehen | Erwartet | Befund |
| --- | --- | --- | --- |
| Fenster | Namensmaske und Skripteditor unterschiedlich verschieben und skalieren. Nacheinander über **Speichern**, **Abbrechen** und Fensterkreuz schließen. Editor maximieren und erneut öffnen. Zweitmonitor in der Testumgebung trennen beziehungsweise deaktivieren. | Beide Fenster behalten jeweils ihre letzte normale Größe und Position. Maximierung und Wiederherstellung funktionieren. Nach dem Monitorwechsel liegt das normale Fenster vollständig im verfügbaren Arbeitsbereich. | Offen |
| Editorlayout | Bei 100 %, 125 % und 150 % die Einstellungen und den Editor öffnen. Den Trenner verschieben, Skript testen, Fenster verkleinern, vergrößern und erneut öffnen. | Die neuen Bezeichnungen bleiben lesbar. Speichern und Abbrechen bleiben erreichbar. Die Sprachhilfe nutzt die verfügbare Höhe. Bei Platzmangel lässt sich scrollen. Der Trenner wird wiederhergestellt. | Offen |
| Namen in wechselnder Reihenfolge | Für eine Testaufnahme nacheinander **MP4Box → Cutlist → otr-can**, **Cutlist → otr-can → MP4Box** und **otr-can → MP4Box → Cutlist** durchspielen. Metadaten und den Vorschlag bewusst ändern, einmal abbrechen und einmal ein Skript übernehmen. Eine vorhandene Test-Cutlist erneut laden und anschließend eine andere Aufnahme öffnen. | Bestätigte Werte werden zwischen den Dialogen weitergegeben. Abgebrochene Änderungen verfallen. Motorname, Filmtitel und technischer Cutlist-Dateiname behalten ihre Rollen. Vorhandene Dateien bleiben bis zum ausdrücklichen Speichern erhalten. Die zweite Aufnahme beginnt mit eigenen Werten. | Offen |
| Batch-Abschluss | Zwei erfolgreiche Jobs starten, Batch-Fenster schließen und das Hauptfenster beobachten. Einen getrennten Lauf mit einem bewusst blockierten beziehungsweise fehlgeschlagenen Testjob durchführen. | Hinweis bleibt über gewöhnliche Statusmeldungen hinweg sichtbar und öffnet per Klick die Übersicht. Ergebnis-, Fehler- und Entscheidungsanzahl stimmen. Der Hinweis lässt sich ausblenden. | Offen |
| Upload nach Freigabe | Für die Testaufnahme eine eigene Cutlist in CAN erzeugen und vor dem Batch speichern. Ergebnis prüfen und freigeben. **Ohne Upload fortfahren** wählen, Auftrag erneut auswählen und den Aufruf einmal ablehnen. Erfolgs- und Fehlerpfad nur an einem dafür vorgesehenen Testserver prüfen. Mit einer fremden Cutlist gegenprüfen. | Freigabe braucht keinen Server. Der Upload startet erst nach Bestätigung. Auf Fehler bleibt die Freigabe erhalten und es gibt einen erneuten Versuch. Nach Erfolg wird derselbe Upload nicht erneut angeboten. Bei einer fremden Cutlist erscheint kein eigener Upload. | Offen |
## Persönliche Filmschnitte mit otr-can Light in Build 74

Die Laborprüfung vom 05.12.2026 ist mit **14 von 14** bestandenen Prüfpunkten abgeschlossen. Die persönlichen Schnitte der regulären CAN-Integration vom 06.12.2026 sind ebenfalls bestanden. Aufnahmen, geprüfte Motoren und Nachweise stehen im [Cluster-G-Umsetzungsbericht](../CAN-BUILD74-CLUSTER-G-UMSETZUNGSBERICHT-20261205.md#persönliche-praxistests). Die erste persönliche Abnahme des Layouts und der Motorempfehlung ist mit **8/8**, die Workflow-Abnahme mit **4/4** abgeschlossen. Mit der bestätigten Nachprüfung der Abschlusskorrekturen beträgt die Gesamtsumme **32/32**.

### Referenz für die abgenommenen Prüfungen

1. Standard, Power-User 1 und Power-User 2 bei der üblichen Fenstergröße prüfen. Erwartet sind drei gleich große, einzeilig beschriftete Schaltflächen in der Reihenfolge MP4Box, otr-can Light, otr-can. In Standard stehen sie nebeneinander, in beiden Power-User-Ansichten untereinander.
2. In beiden Power-User-Ansichten eine Cutlist mit mehr als sieben Einträgen laden und durch die Liste scrollen. Bei normaler Fenstergröße sollen sieben Zeilen vollständig sichtbar und die darunterliegenden Schaltflächen erreichbar sein. Bei unterschiedlichen Auflösungen und Skalierungen die Beschriftungen erneut ansehen.
3. Einen Schnitt mit geeigneten Keyframe-Grenzen prüfen und anschließend eine Grenze um ein Bild zwischen zwei Keyframes verschieben. MP4Box soll im ersten Fall empfohlen werden, im zweiten beide verfügbaren framegenauen Verfahren gleichberechtigt. Eine manuelle Motorwahl muss in beiden Fällen möglich bleiben.
4. Dieselbe Motorreihenfolge und Beschriftung unter **Vorgesehener Schnittmotor** prüfen. Die Workflow-Abnahme umfasst den gemischten Batch, den AAC-/E-AC-3-Spurwechsel, die erneute Schnittprüfung und den Korrekturschnitt.

### Bestätigte persönliche Kontrolle der Abschlusskorrekturen

1. Power-User 1 und 2 vergleichen. Zwischen den drei Motorschaltflächen gelten dieselben vertikalen Abstände.
2. Eine Aufnahme mit mehreren Tonspuren prüfen, zum Beispiel *Geister der Weihnacht* mit AAC und E-AC-3. Der Tonspurhinweis steht in einer eigenen Zeile. Bei geeigneten Keyframe-Grenzen erscheint MP4Box. Bei abweichenden Grenzen erscheint Light, sofern verfügbar, und reguläres otr-can, sofern der Motor E-AC-3 unterstützt. Die mögliche Entscheidung zur Tonverarbeitung wird bei regulärem otr-can angezeigt.
3. Einen bekannten Audioabbruch des regulären otr-can im Einzel- und Batchbetrieb auslösen. Light nur bei geeignetem Material und Werkzeugstand erwarten. Abbrechen beziehungsweise **Nein** startet keinen Ersatzschnitt. Nach ausdrücklicher Auswahl verwendet Light dieselben Schnittbereiche. Im Batch startet der Auftrag erst mit dem nächsten Lauf. Bild, Ton und Synchronität kontrollieren.
4. Im Protokoll eines Light-Schnitts die Speicherplatzschätzung auf den Hinweis zur Tonpaketkopie prüfen.

Die abschließend ergänzten Abstände der Schaltfläche **Schnittprüfung erneut öffnen** sind persönlich abgenommen und automatisiert geprüft. Die vier NTFS-Fälle sind mit persönlichem TRX- und Bibliotheksnachweis im QA-Archiv gesichert.
