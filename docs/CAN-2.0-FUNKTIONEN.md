# Cut Assistant Next 2.0 – Integrierte Funktionen

## Build 79 – Bedienkomfort und Cutlist-Workflow

Flackerfreies Batch-Tableau, Sammelupload, nicht blockierende Rückmeldungen, gemeinsames Entfernen erledigter Einträge, Hintergrundbetrieb und statische Warnzeile. Zwei unabhängige Ladeoptionen; Server-/lokale Suche über alle zulässigen Qualitäten und User-IDs derselben Ausstrahlung. Favorisierte Autoren, frei sortierbare Schnellbausteine, geschützte Bearbeitung eigener Cutlists. Auto-Batch nutzt die bestehende Queue: bewusst ausgewählte Cutlist startet den Auftrag automatisch im Hintergrund; AVI/R-Group-Originale bleiben manuell. Keine automatische persönliche Freigabe oder Serveraktion. [Bedienung](NUTZERANLEITUNG.md) · [Release Notes](RELEASE-NOTES-2.0.0-build79.md).

## Build 77 – Entscheidungsdialoge und Arbeitskomfort

Einzel- und Batch-Schnitt verwenden einheitliche Tonfehlerdialoge mit ausdrücklich angebotener Spur-Abwahl und, wenn geeignet, MP4Box-Alternative. Qualifizierte nicht eindeutige Bildzeiten können nach sicherem Abbruch ebenfalls eine ausdrücklich bestätigte MP4Box-Alternative erhalten. MP4Box repariert vorhandene Fehler nicht. Schnittgrenzen, Quell- und Zielschutz sowie strenge Prüfungen bleiben erhalten. [Neuerungen und Hinweise](RELEASE-NOTES-2.0.0.md)

Cutlists lassen sich ohne zusätzliche Erfolgsbestätigung laden und speichern. Der Dateiname im Statuskasten ist kopierbar, Spaltenbreiten der Tastenkürzel-Einstellungen bleiben unabhängig von Belegungsänderungen dauerhaft erhalten. Der Kontrollplayer bietet ausdrückliches **Schließen und freigeben** neben neutralem **Schließen**; der zugehörige Einzelabschluss schließt mit. Die vorhandenen Freigabe- und Korrekturschutzmechanismen bleiben aktiv.

## Eigene Cutlists in Build 76 speichern

Bei einer eigenen lokalen Cutlist für dieselbe Aufnahme kann ein geänderter Schnittstand nach Bestätigung am bisherigen Pfad gespeichert werden. Bei Bestandsdateien ohne Herkunftsmarker prüft CAN den eingestellten Ordner und Autor. Eine geschützte Vorlage wird als neue Datei gespeichert. [Nutzeranleitung](NUTZERANLEITUNG.md) · [Funktions-, Test- und Dokumentationsmatrix](CAN-BUILD76-FUNKTIONS-TEST-DOKUMENTATIONSMATRIX.md)

## Cutlist-Übernahme in Build 75

Eindeutig zugeordnete alternative Aufnahmen derselben Ausstrahlung können Cutlists zwischen 25 und 50 fps nach ausdrücklicher Bestätigung übernehmen. Die Zeitwerte bestimmen die Schnittpositionen. CAN bildet sie auf reale Zielbildgrenzen ab. Beim Speichern gelten die Metadaten der geladenen Aufnahme. [Bildratenübernahme](CUTLIST-BILDRATE-BUILD75.md)

## MP4Box und otr-can

**MP4Box** eignet sich für schnelle MP4-Schnitte nahe geeigneter Keyframes. Mehrere Audio-Spuren und Schnittsegmente werden im vorhandenen Arbeitsablauf verarbeitet. Übergänge persönlich prüfen. Bei ungeeigneten Keyframe-Grenzen sind kurze Bildblitzer möglich.

**otr-can Light** schneidet das Video framegenau und kopiert die komprimierten Tonpakete aller Spuren. An Schnittstellen sind kurze hörbare Übergänge möglich. Beide otr-can-Verfahren verwenden denselben Videopfad.

**otr-can** schneidet framegenau und verwendet die vollständige Audioverarbeitung. CAN prüft FFmpeg, ffprobe, FFMS2 und die mitgelieferte EXE unter `tools\otr-can\otr_can.exe`. Die Audioverarbeitung berücksichtigt AAC, AC-3 und E-AC-3 sowie mehrere Spuren. Ist die E-AC-3-Paketübernahme bei passenden Grenzen möglich, bleiben die entsprechenden Pakete erhalten. Bei einem bildgenauen Schnitt innerhalb eines Pakets kann CAN eine verlustbehaftete E-AC-3-Neukodierung anbieten. Das Angebot, der ausgewählte Modus und die Prüfungen stehen im Schnittprotokoll. Eine Reparatur oder ein Wechsel zu MP4Box beziehungsweise otr-can Light setzt die im Dialog angebotene Entscheidung voraus. Light wird bei Audioabbrüchen für geeignete Schnittquellen und verfügbare Werkzeuge angeboten. Der Paketkopierpfad repariert vorhandene Tonfehler nicht. [Technische E-AC-3-Prüfung](BUILD64-EAC3-KORREKTUR-PRUEFBERICHT.md)

CAN empfiehlt bei geeigneten Keyframe-Grenzen MP4Box. Andernfalls nennt CAN die technisch verfügbaren framegenauen Alternativen gleichberechtigt. Die Wahl bleibt beim Anwender. [Cluster-G-Umsetzungsbericht](../CAN-BUILD74-CLUSTER-G-UMSETZUNGSBERICHT-20261205.md)

## Spotlight-CAN

Eine geladene Aufnahme über den Spotlight-Einstieg im Hauptfenster öffnen. Die Bildübersicht hilft beim Finden von Werbung. Werbeanfang und Werbeende vergleichen, Entfernen-Bereich markieren und im Detail nachsehen. **Schnitt bis Videoende abschließen** beendet einen offenen Entfernen-Bereich an der tatsächlichen Dateidauer. Bereiche an CAN zurückgeben und dort mit Frame-Lupe oder Einzelbildnavigation feinprüfen. CAN und Spotlight teilen die Schnittbereiche, behalten aber ihre jeweiligen Ansichten. [Bedienungsdetails](SPOTLIGHT-README.md)

## Batch-CAN

Der Abschlusshinweis im Hauptfenster zeigt fertige Ergebnisse, Fehler und offene Entscheidungen auch bei ausgeblendetem Batch-Fenster. Nach persönlicher Freigabe kannst du eine zugehörige eigene Cutlist separat für den Server-Upload bestätigen.

Den gewünschten Schnittmotor auswählen, Namen und Ziel bestätigen und über **In Batch** einreihen. Eine passende lokale Cutlist hat Vorrang; bereits veröffentlichte unveränderte Cutlists ohne lokale Kopie folgen dem wählbaren Speicherstandard. CAN arbeitet Aufträge seriell ab und zeigt sie in fünf Spalten: Schneiden, Prüfen, Entscheidung erforderlich, Fehlgeschlagen und Erledigt. Nur der betroffene Auftrag wartet auf eine Entscheidung; andere können weiterlaufen. Persönlich geprüfte Filme ausdrücklich einzeln oder per Mehrfachauswahl freigeben. Freigegebene Filme bleiben während der Sitzung mit Protokoll und freiwilligen Aktionen in „Erledigt“ erreichbar. Bewertungs- und Uploadzähler erfassen bestätigte Erfolge, nicht Versuche. Eine bewusst gespeicherte geänderte eigene Cutlist kann unter Einhaltung des Herkunfts-, Ausgabe- und Duplikatschutzes erneut ausdrücklich hochgeladen werden. [Bedienungsdetails](BATCH-CAN-BUILD77.md)

## Cutlists

CAN sucht lokal und filtert Server-Treffer anhand der Ausstrahlung. Beim Herunterladen prüft es nochmals die Originaldatei der Cutlist. Bevor du eine alternative Aufnahmequalität übernimmst, kontrolliere die Zeitlage der Schnitte. **Cutlist erzeugen** speichert eigene Grenzen und Angaben. Die technische Dateizuordnung bleibt am Originalaufnahmenamen. Über eine ausdrückliche Anwenderaktion können eigene Cutlists hochgeladen und tatsächlich verwendete fremde Cutlists bewertet werden. [Nutzeranleitung](NUTZERANLEITUNG.md#3-eine-cutlist-wählen-oder-selbst-beginnen)

## Klebecenter

Zwei fertige Filmteile auswählen und ihre Reihenfolge bestätigen. CAN zeigt technische Unterschiede an. Beim Audioverfahren den für die Quellen sinnvollen Modus auswählen und auf die Hinweise zu Tonformaten achten. Den zusammengefügten Film am Übergang mit Bild und Ton kontrollieren. Das Klebecenter prüft und protokolliert seine Arbeitsschritte. Ausgangsdateien und vorhandene Ziele über die angezeigten Dialoge schützen. [Bedienungsdetails](KLEBECENTER-20261027.md)

## Script-CAN

**Einstellungen → Namensmaske …** öffnet die klassische Namensmaske. Im Bereich **Script-CAN – Skriptverwaltung** führt **Script-CAN öffnen …** zum gemeinsamen Katalog. MP4Box, otr-can und **Cutlist erzeugen** bieten **Script-CAN – Skript auswählen …**. Das Bearbeitungsfenster heißt **Script-CAN – Namensskript bearbeiten**. Größe, Position und der Trenner zwischen Skriptausdruck und Sprachhilfe lassen sich wiederherstellen.

Im Katalog eine Vorlage wählen, Vorschau prüfen und übernehmen. Benutzerdefinierte Namensskripte können zentral gepflegt werden, sind nach einem Neustart verfügbar und gelten für die danach gewählten Namensvorschläge. Ein eingereihter Batch-Auftrag behält seinen bestätigten Namen. [Bedienung, Vorlagen und Sprachreferenz](NAMENSMASKE-II.md)
