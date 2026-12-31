# Cut Assistant Next 2.0

**Build 79 – C4-Server-Nachkorrektur (31.12.2026):** Die eigene passende Server-Cutlist bleibt auch dann bearbeitbar, wenn cutlist.at technische Werkzeugangaben beim Veröffentlichen normalisiert. Erforderlich ist ein konkreter Eigentums- und Veröffentlichungsnachweis; eine bloße Namensgleichheit genügt nicht. Die lokale Schnittkorrektur ist persönlich abgenommen, die erneute Server-Nachprüfung wurde am 31.12.2026 mit 4/4 bestätigten Prüfpunkten bestanden. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD79-C4-SERVER.md).

**Build 79 – D1 (Prüffassung, 31.12.2026):** Auto-Batch-CAN nutzt die bestehende Batch-Warteschlange: Beim Öffnen erscheint unmittelbar die Filmübersicht des unter Einstellungen → Standardordner festgelegten Quellordners. Neue Videodateien werden automatisch ergänzt; kein zusätzlicher Dateiauswahldialog, kein Ordnerwechsel- oder Aktualisieren-Button. Film markieren und „Cutlist auswählen …“ anklicken (oder Film doppelklicken); der bekannte Cutlist-Auswahldialog mit lokalen und Server-Cutlists sowie Autorenfavoriten öffnet sich nur bei Bedarf. Erst „In Batch-CAN“ erteilt den Auftrag; der Schnitt startet bei freiem Motor automatisch. Die Filmtabelle zeigt ausschließlich MP4/AVI mit tatsächlichem Änderungsdatum (neueste zuerst, individuell sortierbar). Während des Schnitts erscheint nur die statische rote Warnzeile neben der kompakten Übersicht der wartenden Aufträge; jedes Detail bleibt in Batch-CAN. Bereits eingereihte Filme sind gekennzeichnet und vor doppeltem Einreihen geschützt. „Auto-Batch-CAN verlassen“ schließt nur die Arbeitsoberfläche. Unter Einstellungen → Cutlists → Batch-CAN ist der Standardmotor dauerhaft wählbar. Nicht eingereihte Aufnahmen (R-Group, AVI, keine passende Cutlist, abgebrochene Auswahl oder nicht abgeschlossene Vorbereitung) bleiben mit Begründung ausschließlich in der Filmübersicht. AVI-Vorlagen für geeignete MP4-Quellen bleiben erlaubt. Tatsächlich erteilte Aufträge mit Fehlern oder notwendigen Entscheidungen bleiben in Batch-CAN. Keine automatische Freigabe, Bewertung, Veröffentlichung oder Motorumschaltung. Manuelles Schneiden bleibt möglich; bei individualisierten Originalen erscheint der bekannte Hinweis auf möglicherweise abweichende Schnittpunkte. [Prüfhinweise D1 – Filmübersicht](docs/PRUEFHINWEISE-BUILD79-D1-FILMUEBERSICHT.md). Noch nicht veröffentlicht.

**Gemeinsamer D1/C4-Feinschliff (31.12.2026):** Eigene passende lokale und nachweislich eigene Server-Cutlists bleiben auch bei korrigierten Schnittgrenzen bearbeitbar. Die bisherigen Angaben bleiben erhalten. Redaktionelle Änderungen erhalten die Filmfreigabe; neue Schnittgrenzen erfordern einen neuen Schnitt und eine neue Freigabe. Gezielte Regression: 856/856 bestanden; persönliche Nachprüfung offen. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD79-D1-C4-FEINSCHLIFF.md).

Cut Assistant Next ist eine Windows-Anwendung für Videoschnitt, Cutlists, visuelle Werbesuche, Stapelverarbeitung und flexible Dateinamen. Die Wiedergabe verwendet libmpv, die Schnittgrenzen werden im Hauptfenster und im Kontrollplayer geprüft.

**Entwicklungsstand Build 79 (2.0.0.79, Cluster A, noch nicht veröffentlicht):** Batch-CAN mit inkrementellen Statusaktualisierungen, Sammelupload, nicht blockierenden Upload-Erfolgsmeldungen, gemeinsamem Entfernen erledigter Aufträge und ausdrücklichem Hintergrundbetrieb. Persönliche Abnahme am 29.12.2026: 5/5 bestanden. Basis ist Build 77; Build 78 wird nicht übernommen. [Prüf- und Abnahmenachweis](docs/PRUEFHINWEISE-BUILD79-CLUSTER-A.md).

**Ergänzung A6:** Zwei getrennte, dauerhaft gespeicherte Einstellungen für Größenabweichung/eindeutig zugeordnete alternative Aufnahmeformate und Bildratenumrechnung beim Cutlist-Laden; standardmäßig jeweils Nachfragen. Beide Automatiken zusammen vermeiden die rein informativen Rückfragen im regulären Ladeablauf. Die technischen Schutzprüfungen bleiben unverändert. Persönliche Nachprüfung der Korrektur am 29.12.2026: 6/6 bestanden; gezielte automatisierte Regression 637/637 bestanden. Cluster A (A1–A6) persönlich abgenommen. [Prüf- und Abnahmenachweis A6](docs/PRUEFHINWEISE-BUILD79-A6.md).

**Ergänzung A7:** Das Hauptfenster zeigt bei laufendem Batch-CAN ausschließlich den statischen roten Warnhinweis „BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!“. Auftragsdetails und laufender Fortschritt bleiben im Batch-Fenster; nach Ende des Laufs erscheint wie gewohnt der Abschlusshinweis. Persönliche Abnahme am 29.12.2026: 3/3 bestanden; gezielte automatisierte Regression 638/638 bestanden. Cluster A (A1–A7) persönlich abgenommen. [Prüf- und Abnahmenachweis A7](docs/PRUEFHINWEISE-BUILD79-A7.md).

**Cluster B (Prüffassung):** Bei individualisierten OTR-Aufnahmen sucht CAN auf dem Cutlist-Server und in den bisherigen lokalen Suchordnern nach dem vollständigen Ausstrahlungsnamen vor der eindeutig erkannten User-ID. Alle zulässigen Qualitäten derselben Ausstrahlung werden immer als konkrete Aufnahme oder als Schnittvorlage angeboten; eine alte Einstellung kann die Suche nicht mehr einschränken. Originalnamen, Aufnahmeidentität und klassische OTR-Suche bleiben unverändert; abweichende Zeitachsen erfordern persönliche Kontrolle. Persönliche Suchprüfung serverseitig und lokal am 29.12.2026 erfolgreich; am 30.12.2026 Übernahme der HQ-Vorlage einer anderen User-ID in die HQk-Aufnahme „The Christmas Chalet“ mit MP4Box, otr-can und otr-can Light persönlich freigegeben. Der alte Qualitätsfilter wurde entfernt. [Abschluss Cluster B](docs/ABNAHMESTAND-BUILD79-CLUSTER-B-ABSCHLUSS-20261230.md). [Prüfhinweise Cluster B](docs/PRUEFHINWEISE-BUILD79-CLUSTER-B.md).

**Build 79 – C1/C3 (Prüffassung, 30.12.2026):** Unter Einstellungen → Cutlists lassen sich Autorenfavoriten und beliebig viele Schnellbausteine verwalten. Beide Listen lassen sich per Ziehgriff ⠿ neu anordnen; Beispielautoren sind direkt editierbar, bereits hinterlegte Namen bleiben erhalten. Favorisierte Trefferzeilen werden hellgrün hinterlegt, Autorennamen grün und fett dargestellt; die aktive Auswahl bleibt eindeutig. Suche und Ergebnissortierung ändern sich nicht. Kommentarbausteine erscheinen in gespeicherter Reihenfolge und brechen bei schmaleren Fenstern automatisch um. C3 am 30.12.2026 persönlich mit 6/6 Prüfpunkten abgenommen; gezielte Regression 708/708 bestanden. [C3-Abschlussnachweis](docs/ABNAHMESTAND-BUILD79-C3-ABSCHLUSS-20261230.md). Ab Build 79 tragen künftige Setup- und Portable-Dateien die vollständige Versions-/Buildkennung, z. B. CutAssistantNext-2.0.0-build79-Setup.exe und CutAssistantNext-2.0.0-build79-Portable.zip; die Programmdatei bleibt CutAssistantNext.App.exe. Noch keine Veröffentlichung; der bisherige Download unten bleibt gültig. [Prüfhinweise C1/C3](docs/PRUEFHINWEISE-BUILD79-C1-C3.md).

**Build 77 (2.0.0.77) – endgültige Release-Freigabe vom 27.12.2026.** Persönliche Funktions-, Setup- und Portable-Abnahme abgeschlossen. [GitHub-Release Build 77](https://github.com/jmagull/cut-assistant-next/releases/tag/v2.0.0-build77). Der frühere Build 76 bleibt unverändert erhalten. [Neuerungen seit Build 76](docs/RELEASE-NOTES-2.0.0.md) · [Konsolidierungs- und Prüfbericht](docs/CAN-BUILD77-KONSOLIDIERUNG-20261227.md) · [Batch-CAN-Anleitung](docs/BATCH-CAN-BUILD77.md).

| Integrierter Bereich | Aufgabe |
| --- | --- |
| MP4Box | Schneller, keyframe-orientierter MP4-Schnitt |
| otr-can Light | Framegenauer Schnitt mit unverändert kopierten Tonpaketen aller Tonspuren |
| otr-can | Framegenauer Schnitt mit Mehrspurton und kontrollierter Audioverarbeitung |
| Spotlight-CAN | Visuelle Werbesuche und Übergabe der Bereiche ans Hauptfenster |
| Batch-CAN | Serielle Schnittaufträge, Abschlusshinweis, persönliche Freigabe und optionaler Upload eigener Cutlists |
| Script-CAN | Gemeinsame Namensskripte für Ausgaben und Cutlists |

**Build 76 (2.0.0.76, veröffentlicht).** Eigene lokale Cutlists derselben Aufnahme lassen sich nach der üblichen Bestätigung wieder überschreiben. Fremde Vorlagen und Vorlagen anderer Aufnahmefassungen bleiben geschützt. CAN kann Cutlists zwischen 25 und 50 fps nach Bestätigung auf tatsächliche Bildgrenzen der Zielaufnahme abbilden. **otr-can Light** schneidet das Bild framegenau und kopiert die komprimierten Audio-Paketnutzdaten. Bei AC-3-Spuren mit Wechseln zwischen Stereo und Dolby Digital 5.1 kann der Schnitt kontrolliert abbrechen. Die persönliche Windows-11-Abnahme ist abgeschlossen. [Release Notes Build 76](docs/RELEASE-NOTES-2.0.md) · [Funktions-, Test- und Dokumentationsmatrix](docs/CAN-BUILD76-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md)

**Prüffassung 2.0.0.70, 27.11.2026.** CAN ordnet Server-Cutlists anhand der Ausstrahlung zu und prüft die Herkunft nochmals beim Laden. Die [technische Dokumentation](docs/CUTLIST-ZUORDNUNG-BUILD70-20261127.md) beschreibt den Fall zu CSI: Miami, die Formatregeln und die Offline-Prüfung.

**Prüffassung 2.0.0.71, 28.11.2026.** Batch-CAN kann nach bestätigter Vorprüfung experimentelle AAC-Zeitlückenreparatur erneut einreihen. Die Spalte **Prüfen** zeigt offene Aufgaben. Jeder neue Batch-Lauf erfasst die gespeicherten Werkzeugpfade und protokolliert die tatsächlich verwendeten Programme. [Batch-CAN in Build 71](docs/BATCH-CAN-BUILD71-20261128.md)

**Prüffassung 2.0.0.72, 28.11.2026.** Die veränderbaren Fenster speichern Größe, Position und Zustand über Neustarts hinweg. Der Katalog dokumentiert alle 28 Fensterrollen und die vier Dialoge mit fester Größe. [Fensterkatalog](docs/FENSTERKATALOG-2.0.md) · [Windows-11-Abnahme](docs/WINDOWS-11-ABNAHME-2.0.md)

**Prüffassung 2.0.0.73, 28.11.2026.** Beide Power-User-Ansichten berücksichtigen die nutzbare Inhaltsbreite nach dem Start und bei späteren Layoutänderungen. CAN stellt bei ausreichendem Platz die gewählte Ansicht wieder her. [Technische Umsetzung](docs/POWER-USER-LAYOUT-UMSETZUNG-BUILD73-20261128.md) · [Windows-11-Abnahme](docs/WINDOWS-11-ABNAHME-2.0.md)

## Installation und Portable

Windows 11 x64, **.NET 10 Desktop Runtime x64** und **Microsoft Visual C++ v14 Redistributable x64** bereitstellen. libmpv 0.41.0 und otr-can 0.1.7 sind im Paket enthalten. FFmpeg und ffprobe, FFMS2 und GPAC/MP4Box werden separat eingerichtet.

**Hinweis zu FFmpeg und otr-can Light:**

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Der Vergleich betrifft den Build 77; daraus ergibt sich keine allgemeine neue FFmpeg-Mindestversion. [Werkzeugkonfiguration](docs/BUILD63-WERKZEUGE.md) · [Technischer Prüfnachweis](docs/PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md) · [Release-Notes-Entwurf](docs/RELEASE-NOTES-BUILD77-ENTWURF.md)

- **Setup** öffnet nach Bestätigung den Installationsassistenten. Der Standardordner ist `C:\Program Files\Cut Assistant Next`. Im Startmenü steht **Cut Assistant Next → Cut Assistant Next**. Bei einem vorhandenen regulären CAN fragt das Setup vor dem Upgrade nach. Alte getrennte Prüfinstallationen sind über ihren eigenen Deinstallationseintrag verwaltbar.
- **Portable** vollständig in einen eigenen Ordner entpacken und dort `CutAssistantNext.App.exe` öffnen. Beide Fassungen verwenden die gespeicherten CAN-Einstellungen des aktuellen Windows-Benutzers.

## Erste Schritte

1. In **Einstellungen → Standardordner** Quell-, Ausgabe-, lokale Cutlist- und Arbeitsordner festlegen. Unter **FFmpeg-Werkzeuge** und **OTR-CAN-Werkzeuge** die benötigten EXE-Dateien auswählen und prüfen.
2. Aufnahme laden. Passende Cutlist suchen oder Schnittgrenzen im Hauptfenster markieren. Spotlight-CAN hilft beim visuellen Vergleich von Werbegrenzen.
3. **MP4Box**, **otr-can Light** oder **otr-can** wählen. Der gemeinsame Namensstand steht auch unter **Cutlist erzeugen** zur Verfügung. **Einstellungen → Namensmaske …** öffnet die klassische Namensmaske. Dort öffnet **Script-CAN öffnen …** den gemeinsamen Skriptkatalog. In den drei Benennungsdialogen führt **Script-CAN – Skript auswählen …** direkt zum Katalog. Bei mehreren Filmen **In Batch** verwenden.
4. Fertigen Film im Kontrollplayer ansehen. Bei MP4Box sind kurze Bildblitzer an ungünstigen Keyframe-Übergängen möglich. Bei otr-can hängt die E-AC-3-Paketübernahme von den Schnittgrenzen ab. Die alternative Neukodierung erfordert eine Entscheidung.

## Dokumentation

**Build 77:** Bei eindeutig klassifizierten Bildzeitfehlern kann CAN nach sicherem Abbruch von otr-can bzw. otr-can Light eine ausdrücklich bestätigte keyframebasierte MP4Box-Alternative anbieten. Sie repariert die Bildzeiten nicht. [Technischer Prüfbericht und persönliche Prüfanleitung](docs/PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md). Build 76 bleibt als vorherige Version unverändert erhalten.

**Build 77 – Weniger Klicks:** Einheitliche Tonfehlerdialoge für Einzel- und Batch-Schnitt, ausdrücklich gewählte Spur-Abwahl bzw. MP4Box-Alternative, kurze nicht blockierende Lade- und Speichermeldungen, wählbarer Speicherstandard für bereits veröffentlichte Cutlists ohne lokale Kopie und ausdrückliche persönliche Freigabe über **Schließen und freigeben** im Kontrollplayer. Die vorhandenen Dateischutz- und Sicherheitsprüfungen bleiben wirksam. [Nutzeranleitung](docs/NUTZERANLEITUNG.md).

**Build 77 – B7:** Fremde Server-Cutlists können freiwillig direkt über **Cutlist bewerten …** bewertet werden. Keine Bewertungsabfrage beim Wechsel oder Beenden. Freiwillige Bewertungen und Uploads blockieren weder Freigabe noch Beenden. [Persönliche Kurzabnahme](docs/PRUEFHINWEISE-BUILD77-B7.md).

**Build 77 – B8:** Persönlich geprüfte Filme in Batch-CAN unter „Prüfen“ bewusst mit Strg/Umschalt auswählen und über **Ausgewählte Filme als persönlich geprüft freigeben (n)** gesammelt freigeben. CAN prüft jede konkrete Ausgabe erneut; ungültige Ausgaben bleiben ungeprüft. Kein automatischer Versand, keine zusätzliche Bestätigung. [B8-Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-B8.md).

**Build 77 – Batch-CAN-Tableau:** Freigegebene Filme wechseln unmittelbar nach „Erledigt“ und bleiben in der laufenden Sitzung mit Protokoll, erneuter Schnittprüfung sowie freiwilligen Einzelaktionen erreichbar. Farbliche Statuskennzeichnung und neun gut lesbare Sitzungszähler helfen beim Überblick. Bewusstes Entfernen löscht keine Dateien. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-TABLEAU.md).

**Build 77 – korrigierte Cutlists:** Eigene bereits hochgeladene Cutlists können nach bewusst gespeicherter fachlicher Änderung erneut ausdrücklich veröffentlicht werden. Metadatenkorrekturen behalten bei identischen Schnittgrenzen die persönliche Filmfreigabe; geänderte Schnittgrenzen erfordern einen neu geschnittenen und freigegebenen Film. Unveränderte oder bereits veröffentlichte Fassungen bleiben geschützt. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-UPLOAD-KORREKTUR.md).

**Build 77 – Bedienkomfort:** Dateinamen im Statuskasten mit der Maus markieren und mit Strg+C kopieren. Der Tastenkürzel-Dialog speichert die individuell gewählten Spaltenbreiten als Layout, auch wenn Belegungsänderungen abgebrochen werden. [Prüfhinweise](docs/PRUEFHINWEISE-BUILD77-USABILITY.md).

- [Nutzeranleitung](docs/NUTZERANLEITUNG.md) und [integrierte Funktionen](docs/CAN-2.0-FUNKTIONEN.md)
- [Installation, Upgrade und Portable](docs/INSTALLATION-2.0.md) und [Tastenkürzel](docs/TASTENKUERZEL-2.0.md)
- [Script-CAN mit ausführbaren Film- und Serienbeispielen](docs/NAMENSMASKE-II.md)
- [Architektur und Build](docs/ARCHITECTURE.md), [Versionsübersicht](docs/VERSIONEN.md) und [Release Notes](docs/RELEASE-NOTES-2.0.md)
- [Persönlicher Build-77-Abnahmestand](docs/ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md), [Windows-11-Paketabnahmen (historische Stände)](docs/WINDOWS-11-ABNAHME-2.0.md) und [Gegenprüfung](docs/WINDOWS-11-GEGENPRUEFUNG-2.0.md)
- [Entwicklungsmerkliste](docs/CAN-2.0-MERKLISTE.md) und [Änderungshistorie 1.0.3](docs/RELEASE-NOTES-1.0.3.md)

## Quellen und Lizenzen

Der CAN-Code steht unter [GPL-3.0-or-later](LICENSE). Die Komponentenhinweise sind im Programm unter `third-party` sowie beim otr-can-Motor in `tools/otr-can` enthalten. Der Paketsatz führt die passenden CAN-, Spotlight- und Motorquellen sowie die zugehörigen libmpv-Quell- und Relink-Archive auf. Der [libmpv-Buildnachweis](docs/libmpv/v0.41.0/README.md) ordnet die Binärdateien und Quellen zu.

**Michael Picht (mipi)** und den Mitwirkenden an [otr](https://codeberg.org/mipi/otr) und [otr-utils](https://codeberg.org/mipi/otr-utils) wird für ihre Entwicklungsarbeit gedankt. otr 0.12.0 bildet die technische Grundlage für **otr-can** und **otr-can Light**. **Martin** wird für die Idee der visuellen Werbesuche und die ursprüngliche AutoIt-Implementierung gedankt, auf deren Bedienidee **Spotlight-CAN** aufbaut. Weitere Angaben stehen in der [Danksagung](docs/DANKSAGUNG.md).

**Build 79 – C4 (Prüffassung):** Eigene passende lokale Cutlists können im Hauptfenster und in Batch-CAN redaktionell bearbeitet werden. Vorhandene Angaben werden übernommen; Schnittgrenzen und die persönliche Filmfreigabe bleiben unverändert. Erneute Uploads geänderter Fassungen erfolgen nur ausdrücklich über den vorhandenen Workflow. Technische Prüfung 789/789 bestanden; persönliche C4-Abnahme am 30.12.2026 im dokumentierten Umfang erfolgreich (Hauptfenster und Batch-CAN). [Prüfhinweise C4](docs/PRUEFHINWEISE-BUILD79-C4.md).
