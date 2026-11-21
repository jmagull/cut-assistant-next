# Nutzeranleitung – Cut Assistant Next

## Bedienung in Build 63

Bereite den Film im CAN-Hauptfenster vor. Wähle im Schnittdialog Motor und Ausgabename, speichere bei Bedarf die passende Cutlist und wähle **In Batch**. Unter **Werkzeuge → Batch-CAN** startest du die Warteschlange. Fertige Filme prüfst du unter **Prüfen** und gibst sie anschließend ausdrücklich frei. Ein Auftrag mit belegtem Ziel oder erforderlicher Bestätigung bleibt unter **Entscheidung erforderlich**, während der nächste ausführbare Auftrag läuft.

Die Warteschlange gilt für die laufende CAN-Sitzung. Beim Ausblenden des Batch-Fensters läuft die Verarbeitung weiter. Nach dem vollständigen Ende von CAN kannst du die gespeicherten Cutlists erneut laden und die Aufträge neu einreihen. [Batch-Anleitung](BUILD63-BATCH-CAN-WPF.md) · [Werkzeuge](BUILD63-WERKZEUGE.md) · [Tastenkürzel](BUILD63-TASTENKUERZEL.md) · [Installation und Portable-Betrieb](../README.md)

## Seit Build 62

- Power-User 1: oben Videoanfang/Videoende, darunter Schnittanfang/Schnittende. Die beiden anderen Ansichten behalten ihre Anordnung.
- Unter Einstellungen → Tastenkürzel die vier zusätzlichen Schnittaktionen persönlich belegen. Werkseinstellungen: Schnittanfang A, Schnittende E, Videoanfang Umschalt+A, Videoende Umschalt+E. Persönliche Belegungen bleiben erhalten; fehlende neue Aktionen erhalten nur konfliktfreie Standards. Die Schnittaktionen werden nur einmal pro Tastendruck ausgeführt.
- Unter Einstellungen → Standardordner den temporären Arbeitsordner für beide Motoren wählen: Ausgabeordner, Windows-TEMP oder eigener vorhandener Ordner. Gemessener freier Platz und geschätzter zusätzlicher Bedarf stehen vor dem Schnitt im Protokoll. Eine Schätzung garantiert keinen tatsächlich ausreichenden Platz.
- Im Bereich Temporärer Arbeitsordner zeigen Pfad, Datenträgerkapazität, freier Platz und Ordnergröße den aktuellen Stand in GiB. Aktualisieren liest erneut. Die Größe der Dateiinhalte wird im Hintergrund berechnet; unvollständige Werte erhalten einen Hinweis. Ordnergröße und freier Datenträgerplatz sind verschiedene Werte.
- Das gesamte Protokoll bleibt scrollbar und kopierbar. Fehler sind rot hervorgehoben; technische Details und mögliche Speicherprobleme sind nachvollziehbar dokumentiert.

[Hinweise zur stabilen Build-62-Ausgabe](PRUEFHINWEISE-BUILD62.md).

## Bedienung in Build 61 - damaliger Releasekandidat

Die persönliche Windows-11-Abnahme von Build 61 ist abgeschlossen. Die Veröffentlichung bedarf einer gesonderten Freigabe. PRUEFHINWEISE-BUILD61.md und ABNAHME-BUILD61-20261118.md dokumentieren die abgeschlossenen Prüfungen.

### Tastenkürzel und Wiederholung

Unter **Einstellungen → Tastenkürzel …** eine Funktion auswählen, **Tastenkürzel ändern** anklicken und die gewünschte Kombination drücken. **Speichern** übernimmt sie dauerhaft für Standard, Power-User 1 und Power-User 2. Doppelte Kombinationen werden als Konflikt gemeldet. **Standard** stellt die ausgewählte Belegung zurück. Einzeln belegbar sind A bis Z sowie Ä, Ö und Ü auf deutscher Tastatur. Die Namen der OEM-Tasten richten sich nach dem aktiven Windows-Tastaturlayout. Außerhalb von Eingabefeldern führt CAN die zugewiesene Aktion aus. In Eingabefeldern wie der Namensmaske hat die Texteingabe Vorrang.

**Buchstabe + Pfeiltaste für Sekundensprünge:** Wähle „Sekundensprung zurück“ oder „Sekundensprung vor“, starte die Zuweisung, halte den Buchstaben und drücke die Pfeiltaste. So lässt sich beispielsweise **U + ←** für zurück und **U + →** für vor vergeben. **S + ←/→** bleibt die Standardbelegung. Für eine Einzeltaste drücke den Buchstaben und lasse ihn wieder los. Ist derselbe Buchstabe im Player auch Teil einer Pfeilkombination, löst die Einzelaktion erst beim Loslassen aus. Nach der Pfeilkombination entfällt die Einzelaktion. Umschalt- und Strg-Kombinationen wie **Umschalt + F** oder **Strg + Pfeiltaste** sind weiterhin verfügbar. Windows-/Alt-Kombinationen sowie übliche Strg-Befehle für die Textbearbeitung bleiben reserviert.

Kurzer Druck oder Klick springt einmal. Gedrückt halten wiederholt Sekunden-, Keyframe- oder Einzelbildsprünge. Unter **Einstellungen → Darstellung und Schnittbearbeitung → Wiederholung beim Halten** stellst du den Beginn (150–1.500 ms, Standard 350 ms) und den Abstand weiterer Wiederholungen (100–1.000 ms, Standard 200 ms) ein. Die Werte gelten sofort für Maus und Tastatur und bleiben nach Neustart erhalten. Loslassen oder Fokusverlust beendet die Wiederholung; ein bereits gestarteter Sprung kann noch auslaufen.

### Schnittshuffle und Keyframes

Die Shuffle-Pfeile laufen durch sämtliche vollständigen Bereiche: **rechts** vom Anfang zum Ende, dann zum Anfang des nächsten Bereichs; **links** in umgekehrter Reihenfolge. Am ersten und letzten Eintrag endet die Navigation. Schnittliste und Timeline zeigen die zugehörige Auswahl. Einzelbildschritte zur Kontrolle ändern die Reihenfolge nicht. Bei einem offenen Schnittanfang zuerst die Markierung abschließen oder mit Esc verwerfen.

Ein blaues **K** neben einer Zeit zeigt einen im vorhandenen Index erkannten Keyframe. Anfang und exklusives Ende werden getrennt markiert. Das Ende ist die Grenze hinter dem letzten behaltenen Bild. Ohne fertige Keyframe-Analyse erscheint keine Markierung. Rot markiert entfernte, Grün behaltene Bereiche; die Arbeitsweise wird unter Darstellung und Schnittbearbeitung für den nächsten geöffneten Film gewählt.

### Schnittmotor wählen und erneut prüfen

**MP4Box** schneidet schnell ohne Neukodierung, kann an Schnittgrenzen aber Keyframe-bedingte Abweichungen oder Werbeblitzer zeigen. **otr-can** verarbeitet Video-Schnittgrenzen bildgenau mit Neukodierung und kodiert den Ton neu; das dauert länger.

Die Empfehlung berücksichtigt bei unterstütztem H.264 in MP4 die Behalteanfänge, exklusiven Enden, AAC-/AC-3-Tonspuren und verfügbaren Werkzeuge. Liegen die Grenzen auf Keyframes, wird MP4Box bevorzugt; bei Grenzen dazwischen otr-can. Das tatsächliche Dateiende gilt dabei als zulässiger Abschluss. Für andere Konstellationen kann die Empfehlung entfallen. Sie ist eine Entscheidungshilfe und ersetzt die persönliche Bild-/Tonprüfung nicht. Die Schaltflächen lassen beide Motoren weiterhin manuell wählen.

**Schnittprüfung erneut öffnen** öffnet die zuletzt fertiggestellte MP4 mit denselben Prüfstellen, ohne erneut zu schneiden. Dies gilt für die laufende Sitzung; Medienwechsel oder Beginn eines weiteren Schnitts löscht den Eintrag. Beim aktiven Schließen des Kontrollplayers kehrt der Fokus zum Hauptfenster zurück. Die Lautstärke folgt dem Hauptfenster.

### Cutlists und Aufnahmequalitäten

Lokale und Server-Cutlists erscheinen gemeinsam. Unter **Cutlist-Einstellungen** lässt sich die zusätzliche Suche nach Standard-, HQ- und HD-Varianten derselben Aufnahme aktivieren. Alternative Treffer sind gekennzeichnet und werden erst nach einer Warnung bewusst übernommen. Bildraten und Schnittgrenzen werden weiterhin geprüft. Andere Qualität kann andere Grenzen bedeuten; deshalb im eigenen Film nachkontrollieren. Fremde übernommene Cutlists können beim Wechsel oder Beenden mit 0–5 bewertet, übersprungen oder der Vorgang abgebrochen werden.

### Freie Namen und Masken

Die Namensmaske liefert den Vorschlag. **%Name%** steht für den bearbeitbaren Namen aus den Namensangaben, **%OriginalName%** für den ursprünglichen Aufnahmenamen. Auch bei einer Maske mit %OriginalName% kannst du den endgültigen Namen frei ändern.

Im MP4Box- und otr-can-Dialog den **Ausgabedateinamen** direkt überschreiben. Der eingegebene Name wird tatsächlich für die MP4 verwendet; fehlt .mp4, wird die Endung ergänzt. Der Name bleibt während derselben Sitzung beim Wechsel zwischen beiden Motordialogen erhalten. Ein Medienwechsel verwirft diese Auswahl. Der Ausgabename wird unabhängig vom vorgeschlagenen Cutlist-Titel verwaltet.

Unter **Cutlist erzeugen** das Feld **Vorgeschlagener Filmname (frei editierbar)** überschreiben. Beim Speichern wird dieser Titel als SuggestedMovieName in die Cutlist geschrieben und beim Wiederladen übernommen. Metadatenänderungen überschreiben einen manuellen oder geladenen Namen nicht. Nur **Aus obigen Eingaben neu erzeugen** ersetzt ihn bewusst durch die aktuelle Maske. Danach ist erneute Bearbeitung möglich. Leere oder unter Windows ungültige Namen werden beim Speichern abgewiesen.

Das Umbenennen verändert weder die Quelldatei noch OriginalName, ApplyToFile oder Schnittbereiche. Persönliche Namensprüfung einschließlich tatsächlicher Dateinamen, Wiederladen und Neugenerierung steht noch aus.

### Werkzeuge prüfen

**Version prüfen** und **Funktion prüfen** unter FFmpeg-Werkzeuge prüfen unterschiedliche Eigenschaften. Der Funktionslauf verwendet H.264 mit B-Frames und AAC und erkennt das bekannte fehlerhafte Seek-/Audio-Preroll-Verhalten. **MP4Box-Funktion prüfen** unter Schnittanwendung testet Ausschneiden und Zusammenfügen zweier Bereiche mit zwei AAC-Spuren. Ergebnisse sind an den SHA-256-Inhalt der EXE-Dateien und die Testrevision gebunden. FFmpeg, ffprobe, MP4Box und FFMS2 bleiben externe Werkzeuge. Der passende otr-can-Motor liegt im Paket unter tools/otr-can/otr_can.exe.

## Cut Assistant Next 1.0.3 Build 60

**Bedienverbesserungen aus Build 59**

- **Sekundensprünge:** Frei einstellbare Sprungweite. `S` halten und `←` oder `→` drücken. Ein kurzer Druck springt einmal. Beim Halten folgen weitere Sprünge nach etwa 350 ms und danach etwa alle 200 ms. Die vorhandenen Sprungbuttons wiederholen bei gehaltener Maustaste genauso. Texteingaben, Einzelbildnavigation und `Strg + ←/→` für Keyframes behalten ihre Bedienung.
- **Schnittshuffle:** Der aktive rote oder grüne Bereich bleibt nach einer Korrektur ausgewählt. Für einen neuen Bereich zuerst die Auswahl aufheben.
- **Lautstärke:** Das Hauptfenster regelt auch den Kontrollplayer. Beim Öffnen und bei späteren Änderungen übernimmt der Kontrollplayer den zentralen Wert.
- **Tooltips:** Belegte Schaltflächen zeigen das jeweilige Tastenkürzel zusätzlich zur Funktionsbeschreibung.

**Aus Build 58 übernommen:** Spotlight-CAN mit „Schnitt bis Videoende abschließen“, Rot-/Grün-Schnittmodus, gemeinsame Suche nach lokalen und Server-Cutlists, Cutlist-Bewertung, Bild- und Schnittvorschau sowie Kontrollplayer. otr-can behält die Audioprüfung, Tonspur-Abwahl und die ausdrücklich zu bestätigende experimentelle AAC-Zeitlückenreparatur. MP4Box fügt Segmente mit gleichartigen AAC-Tonspuren weiterhin über `-add`, `-cat` und `-new` zusammen. Keyframe-bedingte Werbeblitzer können bei MP4Box weiterhin auftreten.

**Kurzbereiche am Videoende:** CAN kann beim Laden vor einem ungewöhnlich kurzen letzten Behaltebereich warnen. Du entscheidest, ob der Bereich übernommen oder entfernt wird. Einzelheiten stehen unter **Warnungen beim Einlesen**.

## Installation und ZIP

Das x64-Setup installiert unter dem gewohnten Namen **Cut Assistant Next**. Alternativ die Portable-ZIP vollständig in einen frischen Ordner entpacken und `CutAssistantNext.App.exe` starten. Externe Laufzeiten und Werkzeuge werden in beiden Varianten separat benötigt; die Datei `VORAUSSETZUNGEN.txt` im Paket nennt Details und Bezugsquellen. Der mitgelieferte Motor bleibt zusammen mit Quellen und Lizenzhinweisen unter `tools\otr-can`. Keine einzelne Motor- oder CAN-EXE aus einer anderen Ausgabe einsetzen.

Unter **Einstellungen → FFmpeg-Werkzeuge**, **Schnittanwendung** und **OTR-CAN-Werkzeuge** die passenden externen Programme prüfen. Der Schnittauftrag wählt **Schneiden MP4Box (schnell)** oder **Schneiden otr-can (framegenau, langsam)**. Der otr-can-Auftrag verwendet den passenden mitgelieferten Motor; der gespeicherte ffmsindex-Pfad bleibt erhalten.

## Hinweis zu FFmpeg

Für Cut Assistant Next 1.0.3 Build 60 empfehlen wir vorerst den erfolgreich geprüften **FFmpeg-Git-Build vom 12.10.2026 (Gyan.dev, `615b07170e`)**. FFmpeg und ffprobe müssen aus demselben Paket stammen.

Der Gyan.dev-Entwicklungsbuild vom **11.11.2026 (`23c4540053`)** kann beim otr-can-Videokopieren durch ein geändertes Seek-Verhalten unvollständige Segmente erzeugen. otr-can erkennt das und bricht den Schnitt ab. Für diesen Schnittweg bitte den empfohlenen Build verwenden.

Das Seek-Verhalten wurde im FFmpeg-Entwicklungszweig korrigiert. Ein Build eines anderen Anbieters vom **14.11.2026 (`604ef3784d`)** bestand den Praxistest mit dem vorhandenen otr-can-Motor. Ein aktualisierter Gyan.dev-Build kann nach erfolgreicher praktischer Prüfung als neue Referenz dienen.

[Download und Versionsinformationen bei Gyan.dev](https://www.gyan.dev/ffmpeg/builds/)

## EAC3-Tonspur beim otr-can-Schnitt

Der verwendete otr-can-Motor unterstützt EAC3 derzeit nicht. Bricht er ausdrücklich mit dieser Codec-Ablehnung ab, erscheint **otr-can – EAC3-Tonspur erkannt**:

> Eine EAC3-Tonspur wurde erkannt. Der verwendete otr-can-Schnittmotor unterstützt dieses Audioformat derzeit noch nicht.
>
> Möchtest du den Film stattdessen mit MP4Box schneiden?

**Mit MP4Box schneiden** startet nach deiner bewussten Zustimmung den vorhandenen vollständigen MP4Box-Ausweichpfad mit denselben Schnittbereichen und Ausgabeeinstellungen. **Abbrechen** beendet den Vorgang ohne Motorwechsel und bleibt die Voreinstellung. Ist MP4Box nicht verfügbar, ist die Schaltfläche gesperrt und der Grund wird genannt.

Bei dieser bekannten Codec-Ablehnung werden keine AAC-Reparatur oder automatische Tonspur-Abwahl angeboten. Andere Audiofehler behalten ihre bisherigen Entscheidungen. Eine AAC+EAC3-Aufnahme fällt ebenfalls unter diesen Hinweis. EAC3 wird weder entfernt noch automatisch nach AAC umgewandelt.

MP4Box ist eine alternative Schnittmethode und kein allgemeines Reparaturverfahren für beschädigte Tonspuren. Bild, alle Tonspuren und Übergänge anschließend prüfen. Diese Dialogkorrektur erweitert die EAC3-Unterstützung des Motors nicht; die allgemeine Motor-Empfehlung und die 40-ms-Recovery-Prüfung bleiben unverändert.

## Tonspur-Abwahl

Wenn otr-can bei einer Mehrspurdatei abbricht, prüft CAN die Spuren einzeln. Sobald die beschädigte Spur eindeutig feststeht und alle übrigen Spuren die Behaltebereiche vollständig abdecken, zeigt der Dialog, welche Spur entfällt und welche bleiben. **Mit intakter Tonspur erneut schneiden** startet den kompletten Schnitt nach deiner Bestätigung. Die experimentelle AAC-Reparatur und MP4Box bleiben als eigene Optionen im selben Dialog. [Voraussetzungen](AUDIO-SPURABWAHL-BUILD52.md)

## Spotlight und Audiofehler

Mit **Werkzeuge → Spotlight-CAN – Visuelle Werbesuche** kannst du Werbeblöcke grob markieren und zur Feinarbeit an CAN übergeben. Unter **Schnittbereiche** zeigt Spotlight-CAN Originaldauer, Dauer der vollständigen Entfernen-Bereiche und die geschätzte Filmlaufzeit. Die Anzeige berücksichtigt Überschneidungen einmal und wird beim Bearbeiten sofort neu berechnet. Prüfe anschließend die Schnittübergänge im Film.

Wenn otr-can einen Tonfehler meldet, bietet CAN Abbrechen und einen vollständigen Neustart mit dem konfigurierten MP4Box an. Bei einer nachgewiesenen geeigneten AAC-Zeitlücke ist zusätzlich **AAC-Zeitlücken reparieren (experimentell)** verfügbar. Diese Option füllt die Lücke mit Stille, prüft den gesamten Schnitt erneut und kann entsprechend länger dauern. Kontrolliere Bild, alle Tonspuren und die Schnittübergänge. Die beiliegende `VORAUSSETZUNGEN.txt` nennt die benötigten Werkzeuge.

## Drei Ansichten

Unter **Einstellungen → Darstellung und Schnittbearbeitung … → Anordnung der Benutzeroberfläche** stehen **Standard**, **Power-User 1** (bisherige Anordnung) und **Power-User 2** zur Auswahl. **Übernehmen** wirkt sofort und speichert die Wahl. Laufender Film, Tonspur, Schnittpunkte und geladene Cutlist bleiben beim Ansichtswechsel erhalten. Die separate Rot-/Grün-Arbeitsweise gilt weiterhin erst für den nächsten Film.

**Power-User 2:** Die vier Schnittbuttons stehen als kompakte Reihe unter der Playersteuerung. Die Halbierungssuche steht rechts daneben oder bei weniger Platz direkt darunter. Eine offene Markierung erscheint darunter als fett roter **SCHNITTANFANG VORGEMERKT** beziehungsweise grüner **BEHALTEANFANG VORGEMERKT**, mit fester Zeit und Frame-Lupe daneben. Slider/Framebewegungen ändern nur die bestehende Timeline-Vorschau. Gültiges Ende oder Esc beendet die Hervorhebung; ein ungültiges Ende erhält sie. Ohne offenen Anfang bleibt die Anzeige neutral. Rechts haben Schnittliste und vorhandene Aktionsgruppen mehr Platz.

Bei zu schmalem Fenster verwendet CAN vorübergehend Standard und kehrt bei ausreichendem Platz zur gespeicherten Wunschansicht zurück. Alle vier Schnittbuttons bleiben in der neuen Ansicht zusammen. Bei geringer Höhe lässt sich die Arbeitsfläche scrollen. [Tatsächliche Ansichten und Prüfgrenzen](POWER-USER-2-IMPLEMENTIERUNG-20261103.md).

## Geltungsstand

Diese Anleitung beschreibt den lokalen Releasekandidaten **1.0.3 Build 61**. Die veröffentlichte stabile Ausgabe bleibt **Build 60**; frühere Abnahmeangaben beziehen sich auf die jeweilige damalige Fassung. Die datierten Angaben „ab Build …“ kennzeichnen die Einführung einer weiterhin enthaltenen Funktion. Alte Praxis- und Paketberichte bleiben historische Nachweise. Für die aktuelle Installation sind die oben genannten Voraussetzungen, `tools/otr-can` und die mitgelieferte `VORAUSSETZUNGEN.txt` maßgeblich.

Unter **Einstellungen → Darstellung und Schnittbearbeitung …** die Arbeitsweise wählen, übernehmen und den Film neu öffnen. Rot markiert zu entfernende, Grün zu behaltende Teile. Eine begonnene Markierung folgt dem Slider; **Esc** verwirft nur diesen offenen Anfang. Kapitel 3 bis 5 erläutern gemeinsame Cutlist-Auswahl und sicheres Speichern.

## Klebecenter – zwei fertige Filmteile verbinden

**Beide Klebeverfahren und die Tonspurwahl im Kontrollplayer sind seit Build 47 enthalten. QUICK arbeitet pragmatisch; für erkannte MP4Box-Filmteile ist AUDIO-ENTHUSIAST gesperrt.**

1. **Klebecenter → Filmteile zusammenfügen …** öffnen. Eine Datei muss nicht vorher im Hauptplayer geladen sein.
2. Zwei bereits geschnittene MP4-Dateien wählen und ihre Reihenfolge festlegen. „Reihenfolge tauschen“ nimmt die Spurauswahl mit; die QUICK-Zuordnung danach erneut bestätigen.
3. Für **QUICK AND COPY** die vorgeschlagenen Tonspurpaare prüfen. Jede Quelltonspur darf nur einmal zugeordnet werden. Nicht benötigte Paare abwählen und die Zuordnung anschließend erneut bestätigen. Ab Entwicklungsbuild 45 erklärt der Haken zusätzlich: **„nur bei übereinstimmendem Tonformat“**. Eindeutig passende AAC- und AC-3-Spuren werden gemeinsam vorgeschlagen, etwa beide Furiosa-Spuren. Je Paar kann die passende Spur des zweiten Teils bewusst gewählt werden. Bei John Wick bleibt nur die gemeinsame AAC-Spur; die entfallende AC-3-Spur von Teil 1 wird genannt. Fehlende Spuren werden nicht ergänzt. Zuordnung und entfallende Spuren mit dem Bestätigungsfeld ausdrücklich bestätigen.
4. Für **AUDIO-ENTHUSIAST – NEUKODIERUNG** stattdessen genau eine Tonspur je Teil wählen. Bei mehreren Spuren gibt es dafür keine Vorauswahl. Dieser bisherige Ablauf erlaubt auch unterschiedliche Quellcodecs wie AC-3/AAC, sofern Kanalbelegung und Abtastrate passen. **Ab Build 47:** Wird mindestens ein Filmteil anhand seiner GPAC-Kennung als MP4Box-Ausgabe erkannt, sind dieses Verfahren und seine Tonspurauswahl gesperrt. Der Hinweis bei den Startknöpfen erklärt den Grund; dann **QUICK AND COPY** wählen und dessen Tonspurzuordnung prüfen/bestätigen. Die vorhandenen Build-46-Pakete enthalten diese neue Sperre noch nicht. [Erkennung und Grenzen](MP4BOX-AUDIO-ENTHUSIAST-SPERRE-20261031.md).
5. Die gewünschte Schaltfläche bewusst drücken und eine neue MP4-Ausgabedatei festlegen. Keine Verfahrensvoreinstellung, kein Enter-Standard, keine automatische Umschaltung bei Fehlern. Vorhandene Dateien werden nicht ersetzt.
6. Nach Abschluss Anfang, **Übergang 1 → Prüfen** und Ende kontrollieren. Die Vorschau startet drei Sekunden vor der Übergangsposition; bei QUICK ist diese aus den Containerangaben angenähert. Bei mehreren erhaltenen Tonspuren im Kontrollfenster **Tonspur prüfen** umstellen; ab Build 48 bleiben Position und Play/Pause erhalten. Mit Vorherige/Nächste Prüfstelle gezielt die Drei-Sekunden-Vorschau starten. Nach erforderlichem Neuladen am Filmende startet die aktuelle Prüfstelle erneut.

**QUICK AND COPY (ab Build 46):** Zwei Filmteile mit FFmpeg concat und `-c copy` verbinden. Video und alle bestätigten kompatiblen AAC-/AC-3-Spurpaare werden ohne Neukodierung übernommen. Keine vollständige PCM-/Paketidentitätsprüfung oder obligatorische Vollvideodekodierung, keine samplegenaue Zusage. Kleine oder vorhandene Zeitstempelunregelmäßigkeiten, unterschiedliche H.264-Decoderparameter und zusätzliche Audiosamples sind allein keine Ablehnungsgründe. Alle vorhandenen technischen Hinweise und FFmpeg-Warnungen stehen im eigenen Protokollabschnitt **„Meckerecke – technische Hinweise“**; dafür werden keine zusätzlichen Vollprüfungen gestartet. Das Protokoll lässt sich im Abschlussdialog öffnen/kopieren. Echte Prozessfehler, unlesbare Ausgaben, falsche Spurzuordnung und gefährdete Originaldateien brechen weiterhin ab. Bitte Bild und Ton insbesondere an der Klebestelle selbst kontrollieren.

**AUDIO-ENTHUSIAST:** ausgewählte Spuren vollständig streng dekodieren, direkt als geprüftes RF64 samplegenau verbinden und einmal durchgehend als AAC-LC neu kodieren. Alle bisherigen Paket-, Sample-, Zeitachsen- und Decoderprüfungen bleiben bestehen. Ergebnis mit genau einer Tonspur. Die AAC-Kodierung ist verlustbehaftet.

Bei beiden Verfahren bleibt das passende H.264-Bild unverändert. Ganze Filmteile werden übernommen; Cutlists werden nicht erneut angewendet. Originale und Hauptplayer-Zustand bleiben erhalten. Genau zwei H.264-MP4-Dateien mit passenden Bildformaten und vorhandenen, eindeutig zugeordneten Tonspuren verwenden. QUICK verlangt kompatible AAC-/AC-3-Paare. AUDIO-ENTHUSIAST behält zusätzlich seine bisherigen Anforderungen an konstante 25/50 fps, 44100/48000 Hz und unterstützte Kanalbelegung. Keine automatische Videoreparatur oder Abtastratenwandlung. Freier Platz für Ausgabe und gegebenenfalls Vorbereitung erforderlich; im strengen Verfahren zusätzlich für PCM/RF64. Nach Erfolg bekannte Arbeitsdateien aufräumen, bei Fehler/Abbruch Diagnose erhalten. [Aktuelle QUICK-Regeln und Nachweise](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md), [Herkunft des bisherigen Verfahrens](KLEBECENTER-20261027.md).

**Menü ab Entwicklungsbuild 44:** Im Klebecenter gibt es nur **Filmteile zusammenfügen …**. Tonspuren werden direkt in diesem Dialog gewählt; eine Vorbereitungskopie ist nicht erforderlich. Der separate Eintrag **Tonspur für Filmteile auswählen …** wurde entfernt. Seine bisherige Funktion bleibt im Code für eine mögliche spätere Werkzeugrubrik erhalten. Die bereits erstellten Build-43-Pakete enthalten den alten zusätzlichen Eintrag weiterhin.

## Tonspur-Abwahl und AAC-Reparatur beim otr-can-Schnitt

Scheitert der normale Schnitt bei der Tonaufbereitung, prüft CAN die angebotenen Möglichkeiten. Ist bei einer Mehrspurdatei die beschädigte Spur eindeutig bestimmt und sind die verbleibenden Spuren für die Schnittbereiche nachweislich verwendbar, kann der gesamte Schnitt nach ausdrücklicher Bestätigung mit diesen Spuren neu gestartet werden. Die Rückfrage zeigt entfallende Spuren. Gesunde Aufträge behalten alle Tonspuren.

Für passende nachgewiesene AAC-Zeitlücken steht getrennt **AAC-Zeitlücken reparieren (experimentell)** bereit. Erst die ausdrückliche Bestätigung startet einen vollständigen neuen Schnitt mit positionsgenauer Stille und unabhängigen Prüfungen. Ablehnung oder fehlgeschlagene Reparatur führt nicht stillschweigend zum Erfolg. Abbrechen und bestätigter MP4Box-Neustart bleiben verfügbar. [Spur-Abwahl und Prüfgrenzen](AUDIO-SPURABWAHL-BUILD52.md), [Release Notes](RELEASE-NOTES-1.0.3.md).

## Historische Versions- und Installationsnachweise bis Build 40

Build 39 enthielt Motor 0.1.6, nannte im Voraussetzungstext aber 0.1.5. Build 40 korrigiert den Text und ergänzt den Paketabgleich. Der Setup-Screenshot bestätigt den Hinweis **0.1.6**. Nach dem Umstieg auf Setup Build 40 bestätigt der Nutzer beide Furiosa-Schnitte mit otr-can, das Klebecenter und alle Prüfstellen. Damit ist der Arbeits-PC-Funktionslauf positiv; zusätzliche Portable-/VM-/Deinstallationsvarianten bleiben getrennt offen. [Furiosa-Praxisbericht](FURIOSA-KLEBECENTER-PRAXIS-20261027.md). [Pakete und Prüfsummen](RELEASE-1.0.2-BUILD40-RESULT.md).

<details>
<summary>Historische Vorbereitung in Build 38: separate Tonspurkopie</summary>

Build 38 bot **Tonspuren → Tonspur für Filmteile auswählen …**, um eine zusätzliche MP4 mit einer gewählten AAC-/AC-3-Spur ohne Neukodierung für externes Kleben vorzubereiten. In Build 39–42 war dieser gesonderte Menüweg nicht mehr sichtbar; Build 43 machte ihn zusätzlich wieder erreichbar. Ab Entwicklungsbuild 44 ist er auf Nutzerwunsch wieder aus dem Klebecenter-Menü entfernt. Der Kopierdienst bleibt unverändert erhalten. [Historischer Bericht](TONSPURAUSWAHL-FILMTEILE-20261026.md).

</details>

## Herkunft der weiteren Funktionen

Die nachfolgenden datierten Einführungen erläutern ihre früheren Entwicklungs-/Paketstände, nicht die aktuelle Versionsnummer oder die heutigen Menüpunkte oben.

## CAN 1.0.0 · Build 32 – erste stabile Version

Stand **18.10.2026**, [stabil veröffentlicht](https://github.com/jmagull/cut-assistant-next/releases/tag/v1.0.0): Kommandozeilenstart, Drag & Drop und umschaltbare Standard-/Power-User-Ansicht sind persönlich bestätigt. Frame-Lupe, Frame-Liste und beide Schnittmotoren wurden persönlich geprüft. Die stabile Fassung trägt keinen RC-Zusatz. Setup und Portable sind lokal erstellt, technisch geprüft und eingefroren. Am **18.10.2026** sind **VM-Setup und Deinstallation** einschließlich Darstellungswechsel, AVI-Schnitten mit beiden Motoren samt Bild/Ton und AVI-Schutzsperren sowie MP4-Frame-Lupe persönlich bestätigt. **Portable/ZIP ist inzwischen ebenfalls persönlich geprüft:** anderer otr-can-Pfad, MP4-Schnitte mit beiden Motoren samt Bild/Ton und Halbierungssprung sowie AVI-Schnitte mit beiden Motoren. Die persönliche Setup-/Deinstallations-/Portable-Abnahme der neuen Pakete ist damit dokumentiert. [Release Notes](RELEASE-NOTES-1.0.0.md), [Paketnachweis](RELEASE-1.0.0-BUILD32-RESULT.md), [Funktions-Freeze](FREEZE-1.0.0-20261016.md). Die folgenden älteren Einführungen erläutern die Herkunft der weiterhin enthaltenen Funktionen. AVI- und MP4Box-Grenzen gelten weiterhin.

## Build 31 RC3 – Hauptplayersuche und AVI-Schutz

Stand: **15.10.2026 · 0.3.0 · Build 31 · RC3**, Motor **otr-can 0.1.5**. Die Halbierungssuche steht direkt im Hauptplayer zur Verfügung. Bei erkanntem AVI ist sie ausgeblendet, die Frame-Lupe deaktiviert; nach MP4-Wechsel wieder verfügbar. Vor dem otr-can-Schnitt werden eindeutige Bildzeiten sowie Nullstart und das vollständige 25-/50-fps-Zeitraster geprüft. Ungeeignete Aufnahmen werden mit verständlicher Meldung abgelehnt. MP4Box bleibt separat nutzbar. [Pakete und Prüfgrenzen](RELEASE-BUILD31-RC3-RESULT.md).

Die folgenden älteren Einführungen beschreiben die Herkunft der Funktionen; für AVI gelten die Einschränkungen von Build 31.

## Neu in Build 16 RC3: AVI/MP3 mit otr-can

Diese Ergänzung ist in **CAN Build 16 RC3 mit dem beigefügten Motor otr-can 0.1.5** enthalten. Unter **OTR-CAN-Werkzeuge …** wird die neue Motor-EXE ausgewählt. FFmpeg/ffprobe und FFMS2 bleiben separat eingerichtet, MP4Box bleibt Standard.

Bei geeigneten H.264-AVI-Dateien bietet **Schneiden otr-can** eine ausdrücklich experimentelle Vorbereitung an. CAN kopiert Video und Ton ohne Neukodierung in eine temporäre MP4-Datei. Anschließend wird MP3 erst nach dem Schnitt einmal nach AAC-LC kodiert (Stereo 192 kbit/s, Mono 96 kbit/s). Diese Tonkodierung ist verlustbehaftet, eine zusätzliche AAC-Vorkodierung entfällt. Bereits vorhandene AAC-/AC3-Spuren behalten ihren bisherigen Schnittablauf. Original, Schnittpunkte und Namensbildung bleiben erhalten; temporäre Arbeitsdateien werden aufgeräumt.

Ein alter Motor wird für MP3-Aufträge mit einem Upgrade-Hinweis abgelehnt. Ungeeignete Zeitstrukturen und fehlende Samples werden nicht automatisch repariert. Bitte jede Tonspur und alle Übergänge kontrollieren. Die neue Teufelsbrigade-Datei wurde am 12.10.2026 persönlich positiv abgenommen: Anfang, Ende, alle Schnittübergänge sowie Ton und Bild. Eine bereits im vorherigen Ergebnis vorhandene Video-Zeitstempelauffälligkeit bleibt offen. [Prüfstand und Grenzen](AVI-OTR-CAN-MP3-20261012.md).

Die folgenden Bedienkapitel gelten für die heutigen Grundfunktionen; Ergänzungen der lokalen 1.0.3 sind ausdrücklich gekennzeichnet. Datierte Einführungsberichte oben und unten bewahren ihren damaligen Prüfstand. Für erkannte AVI-Container bleiben die Schutzsperren aktiv.

Stand der Anleitung: **03.11.2026**, Windows 11 x64. Öffentliches Paket **1.0.2 Build 48**, lokale Weiterentwicklung **1.0.3, Buildzähler 48**. Die Vorbereitung von AVI und anderen Containern bleibt experimentell.

Im Fenstertitel und oben in der Oberfläche stehen Version und Buildnummer. Der lokale Entwicklungsstand zeigt **Cut Assistant Next · 1.0.3 · Build 48**; das veröffentlichte Setup/Portable bleibt **1.0.2 · Build 48**. Bitte diese Angaben und die verwendete Ausgabe bei Fehlermeldungen mit angeben. Neue Entwicklungsfunktionen bedeuten keine neue Setup-/Portable-Abnahme.

## 1. Einmalig einrichten

Starte CAN aus seinem vollständigen Ausgabeordner; kopiere nicht nur die EXE allein. Die veröffentlichte **1.0.2-Build-48-Ausgabe** bietet Setup und Portable-ZIP mit libmpv 0.41.0 und otr-can 0.1.6. Sie benötigt die separat installierte .NET 10 Desktop Runtime für Windows x64. FFmpeg/ffprobe, GPAC/MP4Box und bei Bedarf FFMS2 werden separat eingerichtet. [Paket- und Installationsnachweise](RELEASE-1.0.2-BUILD48-RESULT.md). Für die lokale 1.0.3 wurden keine neuen Installationspakete erstellt.

Öffne die Einstellungen und hinterlege die benötigten Werkzeuge:

| Menü | Einstellung | Wofür? |
|---|---|---|
| Einstellungen → FFmpeg-Werkzeuge … | `ffprobe.exe` | Analyse der Original- und Arbeitsdatei |
| Einstellungen → FFmpeg-Werkzeuge … | `ffmpeg.exe` | Experimentelles verlustfreies Umpacken vor dem Schnitt |
| Einstellungen → Schnittanwendung … | Programmdatei `mp4box.exe` | Schneiden und Zusammenfügen |
| Einstellungen → OTR-CAN-Werkzeuge … | OTR-CAN-EXE und `ffmsindex.exe` | Pfade für den optionalen Motor einrichten und Werkzeuge prüfen |
| Einstellungen → Cutlist-Einstellungen … | Persönliche Server-URL | Cutlists suchen, herunterladen und hochladen |
| Einstellungen → Cutlist-Einstellungen … | Standardautor und Kommentarbausteine | Neue Cutlists vorbereiten |
| Einstellungen → Namensmaske … | Standard-Namensmaske | Namen der geschnittenen Ausgabe bilden |
| Einstellungen → Darstellung und Schnittbearbeitung … (1.0.3) | Ansicht und Rot/Grün | Layout sofort wählen; Schnittarbeitsweise ab dem nächsten Film festlegen |

Wähle jeweils die ausführbare Datei, nicht nur ihren Ordner. **Schnittanwendung …** richtet MP4Box ein. OTR-CAN hat eine eigene Auswahl; ein beliebiges anderes Programm wird durch Eintragen seines Pfades nicht zu einem unterstützten Schnittmotor.

Ohne Server-Konfiguration kannst du Videos weiterhin bearbeiten und lokale Cutlists verwenden. Ohne eingerichteten Schnittmotor kannst du Schnittmarken vorbereiten und Cutlists speichern.

Unter **Einstellungen → Cutlist-Einstellungen …** kannst du sechs Schnellbausteine bearbeiten. Der sechste ist mit **„Mit otr-can framegenau geschnitten.“** vorbelegt, auch bei älteren Einstellungen mit fünf eigenen Texten. Diese fünf Texte bleiben erhalten. Der Baustein wird in **Cutlist erzeugen** erst nach deinem Klick an den Kommentar angehängt; er wählt keinen Schnittmotor. Ein leeres sechstes Feld wird nach dem Speichern ausgeblendet und beim nächsten Start nicht neu befüllt.

### OTR-CAN-Werkzeuge einrichten

Unter **Einstellungen → OTR-CAN-Werkzeuge …** wählst du die OTR-CAN-Schnittmotor-EXE und `ffmsindex.exe` aus. Der veröffentlichte Build-48-Paketsatz enthält **otr-can 0.1.6** unter `tools/otr-can/otr_can.exe`, mit zugehörigen Quellen und Lizenztexten. FFMS2 / `ffmsindex.exe` einschließlich seiner DLLs bleibt separat einzurichten. Der Windows-Motor benötigt außerdem die Microsoft Visual C++ v14-Laufzeit für x64. Den Motor wählst du für jeden Auftrag unter der Schnittliste: **MP4Box (schnell)** oder **otr-can (framegenau)**. otr-can kopiert geeignete Videoteile und kodiert Schnittgrenzen sowie vollständige Tonspuren neu. AAC/AC-3 behalten Codec, Kanallayout, Samplerate und Zielbitrate; MP3 wird einmal nach AAC-LC kodiert. Zusätzliche Kodierverluste und Laufzeit sind damit verbunden. Die Schnittbearbeitungswahl Rot/Grün ändert den Motor nicht.

FFMS2 kannst du aus dem [offiziellen Downloadbereich](https://github.com/ffms/ffms2/releases) beziehen. Entpacke das vollständige Windows-64-Bit-Paket mit seinen DLLs und wähle die darin enthaltene `ffmsindex.exe`. FFmpeg und ffprobe werden ebenfalls von dir installiert und bleiben unter **FFmpeg-Werkzeuge …** eingerichtet. Die Programme dürfen in unterschiedlichen Ordnern liegen; WSL und eine globale OTR-Konfiguration sind nicht erforderlich.

**Werkzeuge prüfen** verwendet die bearbeiteten OTR-CAN-/ffmsindex-Pfade und die bereits gespeicherten FFmpeg-/ffprobe-Pfade. Es werden ausschließlich Hilfe- oder Versionsabfragen ausgeführt: kein Video wird indexiert oder geschnitten. Fehlende Programme, unpassende Schnittstellen und Zeitüberschreitungen erscheinen im Dialog. Die Prüfung läuft im Hintergrund; **Abbrechen** oder Schließen beendet sie, ohne die Bearbeitung zu speichern.

Die beiden Pfade sind optional und dürfen leer bleiben. Du kannst vollständige EXE-Pfade bereits vor der Installation vorbereiten. **Speichern** schreibt ausschließlich diese Pfade. Vor einem otr-can-Schnitt prüft CAN alle benötigten Werkzeuge erneut; bei fehlenden Werkzeugen zeigt es einen Fehler. Ein früher gespeicherter Auswahlhaken hat keine Wirkung mehr. Bei einem Speicherfehler bleibt der Dialog geöffnet; eine gestartete Speicherung wird vor dem Schließen abgeschlossen.

Fehlende OTR-CAN-Werkzeuge haben keine Auswirkungen auf MP4Box oder die Cutlist-Bearbeitung. Der bisherige ffprobe-Bedarf beim Laden und Analysieren einer Videodatei bleibt bestehen. FFMS2 wird von CAN nicht mitgeliefert und ist für die reine Cutlist-Erstellung keine neue Pflichtabhängigkeit.

### Standardordner für Videos und Cutlists

Unter **Einstellungen → Standardordner …** kannst Du drei Ordner unabhängig voneinander festlegen:

- **Originalvideos:** Startordner bei **Videodatei laden**.
- **Geschnittene Videos:** Verbindlicher Ausgabeordner beim Schneiden mit beiden Motoren; ab Build 18 erscheint kein zusätzlicher Film-Speicherdialog.
- **Eigene Cutlists:** Verbindlicher Speicherordner für eigene Cutlists; beim Laden lokaler Cutlists weiterhin Startordner der Dateiauswahl.

Wähle vorhandene Ordner über **Ordner wählen …** oder trage vollständige Pfade ein. **Speichern** übernimmt die Auswahl; sie bleibt nach einem Neustart erhalten. Beim Laden von Originalen und lokalen Cutlists kannst Du weiterhin einen anderen Ordner im Dateidialog auswählen. Film- und Cutlist-Speicherung verwenden unmittelbar den jeweils eingestellten Zielordner.

Die Felder dürfen leer bleiben und denselben Ordner enthalten. Zum Filmschneiden ist ein vorhandener, beschreibbarer Ordner für **Geschnittene Videos** erforderlich; zum Speichern eigener Cutlists entsprechend ein Ordner für **Eigene Cutlists**. Fehlt der benötigte Ordner oder ist er nicht nutzbar, weist CAN auf die Einstellungen hin und verwendet keinen Ersatzordner. Der Filmname wird direkt im Schneidedialog festgelegt.

Über **×** oder durch Leeren eines Felds entfernst Du eine Vorgabe. Beim Laden bleibt die bisherige Dateiauswahl erhalten. Beim Speichern einer Cutlist wird dagegen niemals auf den Originalordner zurückgefallen. Vorhandene Einstellungen bleiben erhalten; keine Ordner werden automatisch angelegt und keine Dateien verschoben. **Abbrechen** verwirft die Bearbeitung.

### Persönliche Cutlist-Server-URL eintragen

Trage unter **Einstellungen → Cutlist-Einstellungen …** deine persönliche URL in der Form `http://cutlist.at/<dein FRED>/` ein. Ersetze den Platzhalter einschließlich der spitzen Klammern durch deinen persönlichen FRED. Der Einstellungsdialog öffnet sich höher und nahe dem oberen Rand des aktuellen Bildschirms. Seine Höhe wird auf den verfügbaren Arbeitsbereich begrenzt; auf kleinen Bildschirmen bleibt der Inhalt scrollbar. Die ausführlichen Hinweise zur Schreibweise blendet CAN unter dem URL-Eingabefeld ein, wenn „Verbindung testen“ wegen einer leeren oder ungültigen URL oder eines Verbindungsfehlers scheitert. Bei einem erneuten Test werden sie zunächst ausgeblendet; nach erfolgreicher Verbindung bleiben sie verborgen.

- **Ohne `www`:** Verwende `cutlist.at`, nicht `www.cutlist.at`.
- Für `cutlist.at` muss die URL in der aktuellen CAN-Version mit `http://` beginnen; `https://cutlist.at/…` wird nicht akzeptiert.
- Der FRED besteht aus genau 64 Hexadezimalzeichen (0–9 und a–f).
- Der abschließende Schrägstrich `/` ist erforderlich.
- Entferne angehängte Parameter oder Sprungmarken wie `?…` oder `#`.

### Namensmaske bearbeiten und zurücksetzen

Unter **Einstellungen → Namensmaske …** legst du fest, wie CAN vorgeschlagene Dateinamen bildet. Die CAN-Standardmaske trennt Staffel/Folge und Folgentitel mit einem Leerzeichen, zum Beispiel `Hunting Party S02E13 Xander Wax [25.08.2026]`.

Ab Build 20 stehen **S**, **Staffel**, **E**, **Folge** und **x** als einzelne Bausteine zur Verfügung. Damit lassen sich beispielsweise **S01E01**, **4x01**, **04x01** oder mit einem Bindestrich **02-13** zusammensetzen. Eine Eingabe **1** bleibt **1**, **01** bleibt **01**; CAN ergänzt keine führenden Nullen.

**S** und **E** erscheinen nur bei vorhandenem zugehörigem Wert. **x** erscheint nur, wenn Staffel und Folge vorhanden sind. Die neue CAN-Standardmaske erzeugt **Ghostbusters S01E01 Hexenprobleme [19.09.2026]**. Ab Build 30 RC3 ergibt ein Film ohne Serienangaben ausschließlich **Die Teufelsbrigade**. Bei vorhandenen Serienangaben bleibt die vollständige Maske mit Zusatzfeldern aktiv.

**Build 30 RC3** beendet den automatisch erzeugten Namensvorschlag nach dem **Name**-Baustein, wenn **Staffel, Folge und Folgentitel alle leer** sind. Hinter dem Filmnamen entfällt dann alles: Serienbausteine, Trennzeichen, Datum, Sender und weitere Zusätze. So entsteht **Die Hart 2** statt **Die Hart 2- [12.10.2026]**. Der Text im Namen selbst bleibt erhalten.

Sobald mindestens ein Serienfeld ausgefüllt ist, verwendet CAN weiterhin die vollständige Maske. Die gespeicherte Maske und Datums-/Serienmetadaten werden durch die Filmregel nicht verändert. Ein Präfix, das die Maske ausdrücklich vor dem Namen vorsieht, bleibt erhalten.

Die Regel gilt für neu erzeugte Namensvorschläge in Cutlists und beim Schneiden mit beiden Motoren. Ein manuell bearbeiteter Ausgabename oder geschützter übernommener Cutlist-Vorschlag bleibt erhalten. Einen bestehenden Vorschlag ersetzt du bei Bedarf bewusst mit **Aus obigen Eingaben neu erzeugen**.

Das Editorbeispiel verwendet **Ghostbusters__Hexenprobleme_26.09.19_10-50_pro7maxx_25_TVOON_DE.HQ.mp4**. Das OTR-Datum **26.09.19** steht für **19.09.2026**; Name, Folgentitel und die Serienwerte **01/01** sind ergänzte Beispieldaten. Der Ausgabedateiname erhält beim Schneiden zusätzlich **.mp4**.

Deine bereits gespeicherte Maske wird nicht automatisch ersetzt. Die bisherigen S-/E-Präfixbausteine erscheinen im Editor getrennt, unveränderte Paare behalten beim Speichern ihre bisherige Syntax. Andere eigene Präfixe bleiben ebenfalls erhalten. **CAN-Standardmaske** lädt bewusst die neue Standardmaske; erst **Speichern** übernimmt sie dauerhaft. Unabhängig davon kannst du den endgültigen Filmnamen im Schneidedialog frei bearbeiten.

Ziehe verfügbare Elemente und Trennzeichen mit gedrückter linker Maustaste in die Namensmaske. Vorhandene Bausteine kannst du durch Ziehen verschieben. Zum Entfernen wählst du einen Baustein aus und drückst **Entf**. Die Vorschau aktualisiert sich bei jeder Änderung.

| Schaltfläche | Wirkung |
|---|---|
| **Änderungen verwerfen** | Stellt die Maske wieder her, die beim Öffnen des Editors geladen war. Der Editor bleibt geöffnet. |
| **CAN-Standardmaske** | Lädt die aktuelle CAN-Standardmaske mit getrennten Serienbausteinen und Ghostbusters-Beispiel. Dauerhafte Übernahme erst mit Speichern. |
| **Speichern** | Übernimmt die angezeigte Maske dauerhaft und schließt den Editor. Beim nächsten Öffnen ist sie der Ausgangsstand. |
| **Abbrechen** | Schließt den Editor, ohne die Änderungen zu übernehmen. Die bisher gespeicherte Maske bleibt erhalten. |

Auch nach **CAN-Standardmaske** kannst du die Bausteine weiter bearbeiten. Erst **Speichern** übernimmt das Ergebnis dauerhaft. **Änderungen verwerfen** führt weiterhin zum Stand beim Öffnen zurück.

### Portable-Version aus dem ZIP verwenden

Das Portable-Paket vollständig in einen beliebigen Ordner entpacken und
`CutAssistantNext.App.exe` dort starten. Der bisherige selbstenthaltene
Build-6-Teststand bringt die .NET-Desktop-Laufzeit mit; die neue kleinere
laufzeitabhängige Vorschau benötigt eine separate Installation.

Für Wiedergabe und Schnitt werden die benötigten Programme so eingerichtet:

1. **Nur für die laufzeitabhängige Ausgabe:** Die
   [.NET 10 Desktop Runtime für Windows x64](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
   installieren. Die einfache ".NET Runtime" ohne Desktop-Komponenten genügt nicht.
2. FFmpeg einschließlich ffprobe von
   https://www.gyan.dev/ffmpeg/builds/ herunterladen und entpacken.
   Die bisher getestete Version ist 8.1.2 (Essentials Build).
3. GPAC einschließlich MP4Box von
   https://gpac.io/downloads/gpac-nightly-builds/ herunterladen und
   installieren. Getestet wurde GPAC 26.07.
4. Unter **Einstellungen → FFmpeg-Werkzeuge …** die beiden ausführbaren
   Dateien `ffprobe.exe` und `ffmpeg.exe` auswählen. Sie liegen
   normalerweise im Unterordner `bin` des entpackten FFmpeg-Pakets.
5. CAN erkennt eine regulär installierte GPAC-Version automatisch,
   solange kein eigener MP4Box-Pfad eingetragen ist. Falls die Erkennung
   nicht gelingt, unter **Einstellungen → Schnittanwendung …** die
   `MP4Box.exe` selbst auswählen.

Ab **0.3.0 · Build 27 · RC3** führt **Prüfen** im Dialog **FFmpeg-Werkzeuge** eine Versionskontrolle für beide Programme aus: **größer als 5.1** erforderlich (5.1/5.1.0 abgewiesen, 5.1.1 zulässig), **ab 9.0.2** empfohlen. Unterstützte ältere Releases erhalten einen Empfehlungshinweis. Unbekannte Versionen werden nicht als erfolgreich geprüft gemeldet. Git-Entwicklungsbuilds mit nachweislich neuerem Bibliotheksstand werden als solche gekennzeichnet; eine konkrete Releaseversion ab 9.0.2 wird nicht behauptet. Die Prüfung speichert keine Einstellungen, bleibt im Hintergrund und wird beim Schließen abgebrochen. Dieselbe Versionsregel gilt in der OTR-CAN-Werkzeugkontrolle.

Die Einstellungen werden weiterhin im Benutzerprofil gespeichert.
„Portable“ bezeichnet hier die entpackbare Programmausgabe, nicht eine
vom Benutzerprofil unabhängige Speicherung aller Einstellungen.

Der bisherige selbstenthaltene Build-6-Teststand wurde unter Windows 11
praktisch geprüft. Der VM-Test der neuen laufzeitabhängigen Ausgabe steht
noch aus.

## 2. Video laden

### Datei öffnen und Ansicht wählen

Startparameter, Drag & Drop und beide Ansichten sind seit CAN 1.0.0 enthalten. 1.0.3 ergänzt im vorhandenen Einstellungsdialog die Schnittarbeitsweise; vorhandene Start- und Dateischutzregeln bleiben erhalten.

**Startparameter:** CAN öffnet eine als Startparameter übergebene Videodatei automatisch. Die optionale PATH-Einrichtung und die PowerShell-Aufrufe mit und ohne PATH erklärt der folgende Abschnitt.

**Drag & Drop:** Eine Videodatei aus dem Explorer direkt in das Videobild ziehen. Eine gültige Ablage wird durch Kopiercursor und blauen Videorand angezeigt. Beim Loslassen läuft derselbe Lade-/Analyseablauf wie bei der Dateiauswahl, einschließlich AVI-Hinweisen und automatischer Cutlistsuche. Verzeichnisse, mehrere Dateien und unbekannte Endungen werden nicht angenommen; für andere Endungen bleibt „Alle Dateien“ im Dateidialog verfügbar. Solange CAN gerade eine Datei lädt oder ein Dialog offen ist, ist kein neuer Drop möglich.

**Schnittarbeit erhalten:** Bei einem Dateiwechsel mit vorhandenen Schnittbereichen, vorgemerktem Anfang oder geladener Cutlist fragt CAN vor dem Verwerfen nach. **Nein** erhält Video und Schnittliste. Bei Bedarf zuerst die aktuelle Cutlist speichern.

**Ansicht wählen:** Unter **Einstellungen → Darstellung und Schnittbearbeitung … → Anordnung der Benutzeroberfläche** zwischen **Standard** (Player oben), **Power-User 1** (Player links, Schnittfunktionen rechts) und **Power-User 2** (kompakte Schnittbuttons beim Player) wählen und **Übernehmen** klicken. Die Auswahl wirkt sofort und wird für den nächsten Start gespeichert. Wiedergabeposition, Schnittpunkte und Einstellungen bleiben erhalten. Den Trennstreifen zwischen Player und Schnittspalte verschieben, um die Breite anzupassen.

Für Power User das Fenster möglichst maximieren. Unter 1100 DIP verfügbarer Inhaltsbreite verwendet CAN vorübergehend die Standardanordnung und zeigt einen Hinweis am Player. Beim Verbreitern kehrt die gewünschte Power-User-Ansicht zurück. Bei wenig Höhe lassen sich die Arbeitsfläche und der rechte Schnittbereich scrollen; die größere Videofläche bleibt nutzbar. Beide Ansichten bieten dieselben Funktionen und dieselben AVI-Sicherheitsregeln.

### Optional: CAN über die Windows-Kommandozeile starten

Die lokale Prüffassung zur Vorbereitung von CAN 1.0 unterstützt genau eine Videodatei als Startparameter. CAN startet, lädt die Datei automatisch und führt die normale Medienanalyse aus. Das veröffentlichte Build-31-Paket bleibt unverändert; diese Ergänzung gehört zum laufenden Entwicklungsstand.

Ist CAN über den Windows-PATH erreichbar, genügt beispielsweise:

```powershell
CutAssistantNext.App.exe "D:\Filme\MeinFilm.mp4"
```

**Der PATH-Eintrag ist optional** und für die normale Nutzung von CAN nicht erforderlich. Ohne PATH-Eintrag kannst du jederzeit den vollständigen Programmpfad verwenden; in PowerShell steht vor einem in Anführungszeichen gesetzten Programmpfad der Aufrufoperator `&`:

```powershell
& "C:\Pfad\zu\CAN\CutAssistantNext.App.exe" "D:\Filme\MeinFilm.mp4"
```

Befindest du dich bereits im CAN-Ordner, verwende in PowerShell `.\` vor dem Programmnamen:

```powershell
.\CutAssistantNext.App.exe "D:\Filme\MeinFilm.mp4"
```

Dateipfade mit Leerzeichen in Anführungszeichen setzen. Relative Videopfade beziehen sich auf den Arbeitsordner beim Start, nicht auf das CAN-Installationsverzeichnis. Ohne Dateiparameter startet CAN wie bisher. Fehlende oder unzugängliche Dateien sowie mehrere Argumente werden verständlich gemeldet. Dateizuordnungen werden nicht automatisch geändert.

#### Schritt 1 – CAN-Verzeichnis ermitteln

Öffne im Windows-Explorer den Installations- oder entpackten Portable-Ordner, in dem sich `CutAssistantNext.App.exe` befindet, und kopiere den vollständigen Ordnerpfad aus der Adresszeile. Nur das Verzeichnis eintragen, nicht den vollständigen Pfad zur EXE-Datei.

#### Schritt 2 – Benutzer-PATH unter Windows 11 ergänzen

1. Suche im Startmenü nach **Umgebungsvariablen**.
2. Öffne **Umgebungsvariablen für dieses Konto bearbeiten**.
3. Wähle unter **Benutzervariablen** den Eintrag **Path**.
4. Klicke auf **Bearbeiten** und anschließend auf **Neu**.
5. Füge das zuvor ermittelte CAN-Verzeichnis ein.
6. Bestätige alle Dialoge mit **OK**.

Bestehende PATH-Einträge nicht löschen oder überschreiben. Für den eigenen Benutzer-PATH sind normalerweise keine Administratorrechte erforderlich.

#### Schritt 3 – Einrichtung überprüfen

Öffne ein neues PowerShell-Fenster. Bereits geöffnete Terminalfenster gegebenenfalls vollständig schließen und neu starten, damit sie den geänderten PATH übernehmen.

```powershell
Get-Command CutAssistantNext.App.exe
```

Die Ausgabe sollte den vollständigen Pfad zur gewünschten CAN-EXE anzeigen. Alternativ:

```powershell
where.exe CutAssistantNext.App.exe
```

Zeigt `where.exe` mehrere Fundstellen, prüfe deren Reihenfolge und ob die gewünschte CAN-Version zuerst gefunden wird. `Get-Command` zeigt, welchen Aufruf PowerShell tatsächlich verwendet.

#### Schritt 4 – Videodatei übergeben

Ersetze den Beispielpfad durch eine vorhandene Aufnahme:

```powershell
CutAssistantNext.App.exe "D:\Filme\MeinFilm.mp4"
```

Erwartung: CAN startet, lädt die Aufnahme, führt die Medienanalyse aus und zeigt das Video im Player. Anschließend kannst du die Schnittbearbeitung wie gewohnt verwenden.

Setup und Portable-Version verändern den Windows-PATH nicht automatisch. Es gibt keine zusätzliche Installer-Option zur PATH-Verwaltung; die optionale Einrichtung erfolgt durch dich. Wenn du den Portable-Ordner später verschiebst, passe einen selbst angelegten PATH-Eintrag entsprechend an.

### Rechte Werkzeuge in Power-User 1

Ab der lokalen Prüffassung vom **16.10.2026** sind die Werkzeuge gemäß abgestimmter Skizze angeordnet:

- Oben **Videoanfang | Schnittanfang setzen**, darunter **Schnittende setzen | Videoende** in gleich breiten Feldern.
- Danach **Vorgemerkter Anfang** mit vollständiger Zeit und feststehender **Frame-Lupe**. Der kurze Hinweis über den Buttons erläutert per Tooltip die Bereichserfassung.
- Die Tabelle nutzt den verbleibenden Platz; lange Listen haben ihre eigene Bildlaufleiste. **Bereich löschen** steht direkt darunter rechts und ist nur bei ausgewähltem Bereich aktiv.
- **Film schneiden** bietet **MP4Box (schnell)** und **otr-can (framegenau)** nebeneinander. Die ausführlichen bisherigen Motorbeschriftungen stehen in den Tooltips.
- **Cutlists** bietet zuerst **Lokale Cutlist laden | Cutlist vom Server laden**, darunter **Cutlist erzeugen | Cutlist auf Server hochladen**.
- **Namensmaske** steht unten über die gesamte Breite.

Die Schnittspalte startet bei 460 WPF-Einheiten und lässt sich mit dem Trenner bis auf 430 verschmälern. Bei geringer Höhe bleibt sie scrollbar. Standardansicht, Funktionen, Dialoge, Shortcuts und AVI-Schutz bleiben erhalten. Kommandozeilenübergabe mit einer realen HD-Aufnahme, Drag & Drop und das Power-User-Layout sind persönlich bestätigt. Frame-Lupe und Frame-Liste wurden geprüft, Schnitte mit MP4Box und otr-can erfolgreich gemeldet. Der bekannte Radical-Werbeblitzer bei MP4Box bleibt offen (siehe Schnittmotor-Hinweise unten). Weitere Workflow-, echte DPI-/Mehrmonitor- und Paketprüfungen für diesen Arbeitsstand stehen noch aus. [Aktuelle Prüffassung und Nachweise](POWER-USER-FEINSCHLIFF-20261016.md).

### Bisherige Dateiauswahl

Klicke oben auf **Videodatei laden** und wähle das Originalvideo. Der Dateidialog bietet unter anderem MP4, AVI, MKV, MOV, TS, MPEG und WMV an. „Alle Dateien“ erlaubt die Auswahl weiterer Endungen. Die Auswahlmöglichkeit ist keine Zusage, dass jeder enthaltene Codec verarbeitet werden kann.

Nach erfolgreicher Analyse erscheint bei einem tatsächlich erkannten **AVI-Container** direkt unter dem Dateinamen der gelbe **Hinweis zum AVI-Original**. Er erklärt, dass Bildfehler, ungenaue Bildsprünge oder Tonversatz bei älteren Aufnahmen bereits im Original auftreten können. Eine abweichende Endung wie `.avi.mp4` wird ausdrücklich genannt. Prüfe Originalwiedergabe und Schnittergebnis; die Bearbeitung bleibt möglich. Der Hinweis verschwindet beim Laden einer anderen Datei, sofern diese kein AVI enthält. Entscheidend ist der erkannte Container: Eine echte MP4 mit `.avi` im Namen erhält keinen AVI-Hinweis.

CAN analysiert die Datei und lädt sie in den Player. Unter **Video-Informationen …** findest du Container, Video- und Audiowerte. Maßgeblich ist der erkannte Inhalt: Eine Datei mit `.avi` am Ende kann bereits MP4-Inhalt enthalten.

Beim Laden wird noch nichts umgewandelt. Die Originaldatei bleibt Grundlage der Bearbeitung.

## 3. Eine Cutlist wählen oder selbst beginnen

**Lokale 1.0.3:** Nach dem Laden stehen Server- und lokale Cutlists in einer gemeinsamen Übersicht, getrennt nach **Server** und **Lokal**, ohne Vorauswahl. Mit eingerichteter Server-URL sucht CAN weiterhin mit dem Originaldateinamen. Ohne Serverkonfiguration bleibt die lokale Suche möglich.

Lokal prüft CAN nur den exakten Namen **Originaldateiname einschließlich Endung + .cutlist**, etwa **Aufnahme.HQ.mp4.cutlist**, in genau zwei Verzeichnissen: dem eingerichteten Ordner **Eigene Cutlists** und dem Verzeichnis des geöffneten Films. Keine Unterordner oder ähnlich benannten Dateien. Bytegleiche lokale Treffer werden zusammengefasst; unterschiedliche Inhalte unter demselben Namen bleiben getrennte Einträge. Die Details zeigen den jeweiligen Pfad.

- **Cutlist laden** übernimmt die ausdrücklich ausgewählte lokale oder Server-Cutlist.
- **Ohne Cutlist fortfahren** schließt die Übersicht, ohne eine Quelle zu übernehmen.
- **Cutlist vom Server laden** öffnet in 1.0.3 die gemeinsame Übersicht später erneut.
- **Lokale Cutlist laden** bleibt die manuelle Dateiauswahl, etwa für anders benannte oder an anderen Orten gespeicherte Dateien.

Die Spalte **Dauer** verwendet für beide Quellen **HH:MM:SS.mmm**. **Downloads (reg.)** zeigt ausschließlich registrierte Downloads; die Gesamtzahl aller Downloads wird vom vorhandenen Suchabruf nicht geliefert. Lokale Dateien haben dort keinen Zähler. Der **Befund** ist eine technische Zuordnungshilfe, kein Fertigstellungsnachweis.

Eine begonnene, technisch gültige Cutlist darf geladen und weiterbearbeitet werden. Der Bearbeitungsstand ist im klassischen Format nicht zuverlässig erkennbar; CAN zeigt deshalb kein unbelegtes „Unfertig“ an. Beschädigte oder nicht verarbeitbare Daten sind davon zu unterscheiden.

Vor dem Ersetzen vorhandener aktueller Schnittarbeit fragt CAN nach. Eigene Änderungen bei Bedarf zuerst mit **Cutlist erzeugen** speichern. Serverwahl oder Ablehnung einer lokalen Cutlist ändert deren gespeicherte Datei nicht. Keine automatische Zusammenführung oder Quellenbevorzugung. Die spätere Speicherung unter einem vorhandenen Namen hat weiterhin eine eigene Überschreibentscheidung.

Im veröffentlichten 1.0.2 bleibt die bisherige getrennte Serversuche und manuelle lokale Ladefunktion erhalten.

### Warnungen beim Einlesen

Eine andere Dateigröße kann auf eine andere Aufnahme oder Qualitätsstufe hinweisen. CAN zeigt die Abweichung und fragt, ob du trotzdem laden möchtest. Bestätige bewusst und kontrolliere die Schnittstellen; eine passende Laufzeit allein beweist nicht, dass jede Schnittmarke passt.

Cutlists aus anderen Formaten können dieselbe Timeline beschreiben. Deshalb werden sie nicht allein aufgrund des Formats ausgefiltert.

Leere Bereiche mit exakt null Dauer werden beim Import ignoriert. Die übrigen gültigen Bereiche bleiben erhalten; die Cutlist-Datei auf der Festplatte wird dabei nicht verändert. Widersprüchliche oder negative Angaben bleiben Fehler. Schnittpositionen hinter dem tatsächlichen Videoende werden mit Angabe beider Zeiten abgewiesen. Bei zeitbasierten Cutlists ohne brauchbare FPS-Angabe prüft CAN die geladene Aufnahme. Weichen zwei gültige Bildraten voneinander ab, meldet CAN den Konflikt beim Import.

Bei einem ungewöhnlich kurzen letzten Behaltebereich zeigt CAN die Zeiten und, sofern sicher ermittelt, die Zahl der Bildanfänge. **Unverändert laden** behält alle Bereiche. **Letzten Behaltebereich entfernen** entfernt nach Bestätigung nur diesen Bereich aus dem aktuellen Schnittplan. Einziger Behaltebereich: Er kann behalten oder von Hand korrigiert werden. **Abbrechen** lässt den aktuellen Schnittplan bestehen. Die ursprüngliche Cutlist-Datei bleibt erhalten.

Vor einem direkten MP4Box-Schnitt kann CAN einen auffälligen Endbereich separat prüfen. Wenn MP4Box dafür keine Datei erzeugt, kannst du den letzten von mehreren Bereichen entfernen oder abbrechen und die Grenzen von Hand korrigieren. Die vorhandenen Keyframe-Grenzen von MP4Box gelten weiterhin. [Technische Einzelheiten und Prüfergebnisse](CUTLIST-ENDGRENZEN.md).

### Verwendete Server-Cutlist bewerten (lokaler Build 55)

Nach dem tatsächlichen Laden einer Server-Cutlist kannst du sie beim Wechsel zu einer anderen Cutlist, beim Filmwechsel oder beim Beenden freiwillig bewerten. **Bewerten** öffnet die sechs Stufen 0–5 ohne Vorauswahl; erst **Absenden** übermittelt. Autor, Original-ID und Film stehen im Dialog. **Überspringen** setzt ohne Bewertung fort; **Abbrechen** erhält die bisherige Schnittarbeit. Bestehende Rückfragen zum Verwerfen bleiben erhalten.

Eigene Cutlists mit passendem Standardautor, lokale Dateien, reine Suchtreffer und unbenutzte Downloads werden nicht angeboten. Eine nachträgliche Korrektur der Schnitte löscht die ursprüngliche Serverherkunft nicht. Nach Erfolg steht „Bewertung an den Server übermittelt.“ im Dialog. Bei Fehlern kannst du zur Schnittarbeit zurückkehren. Bereits gespeicherte Versandversuche werden auch nach Neustart nicht erneut angeboten; bei unklarem Ergebnis gibt es keinen automatischen oder versehentlichen zweiten Versand. Eine manuelle Wiederholung wird derzeit nicht angeboten. [Prüfbericht und Einschränkungen](CUTLIST-BEWERTUNG-BUILD55.md).

## 4. Schnittmarken bearbeiten

**Rot – „Das kann weg“** ist der Standard: Vorlauf, Werbung, Nachlauf oder andere unerwünschte Teile markieren. **Grün – „Das soll bleiben“** steht in der lokalen 1.0.3 zusätzlich zur Verfügung: die gewünschten Filmteile markieren. Timeline und Tabelle zeigen in beiden Fällen genau die markierten Bereiche.

Die Arbeitsweise unter **Einstellungen → Darstellung und Schnittbearbeitung …** wählen und übernehmen. Sie bleibt nach Neustart erhalten, gilt aber erst für den nächsten neu geöffneten Film. Der laufende Plan wird nicht umgedeutet; der Layoutwechsel wirkt weiterhin sofort.

1. An den Anfang des gewünschten Bereichs gehen.
2. **Schnittanfang setzen** (Rot) beziehungsweise **Behalteanfang setzen** (Grün) klicken.
3. Den Slider bewegen oder mit der vorhandenen Frame-Navigation suchen. Eine halbtransparente Vorschau folgt der Position vorwärts und rückwärts; die Startlinie bleibt fest. Dadurch entstehen noch keine Schnittpunkte.
4. Ein gültiges Ende nach dem Anfang mit **Schnittende setzen** beziehungsweise **Behalteende setzen** übernehmen. Erst jetzt erscheint ein fertiger Bereich in Tabelle und Timeline.
5. Für weitere getrennte Bereiche wiederholen. **Esc** im Hauptfenster außerhalb einer Texteingabe verwirft ausschließlich den offenen Anfang und seine Vorschau.

Rückwärtsziehen ist zur Orientierung möglich; ein Ende vor dem Anfang bleibt ungültig. Fertige Bereiche bleiben bei diesem Fehler und beim Abbruch erhalten. In 1.0.2 steht nur die bisherige rote Bedienung zur Verfügung.

**Videoanfang** setzt die Schnittgrenze auf **00:00:00.000**, **Videoende** auf die tatsächliche Dateidauer. Bestehende Bereiche lassen sich in der Tabelle oder Timeline auswählen und korrigieren. **Bereich löschen** entfernt die ausgewählte Markierung aus dem Schnittplan; es löscht keine Videodatei.

Ein Klick auf einen Schnittbereich wählt ihn aus und hebt ihn hervor. Nach einer Korrektur bleiben der Bereich und Schnittshuffle aktiv. Wenn du einen neuen Bereich anlegen willst, hebe zuerst die Auswahl auf und setze dann den neuen Anfang. Ein erneuter Klick auf denselben Bereich hebt die Auswahl wieder auf – sowohl in der Timeline als auch in jeder Tabellenzelle. Ein Klick auf eine andere Zeile wechselt die Auswahl; Timeline und Tabelle bleiben synchron. In der Schnittliste werden Anfang, Ende und Dauer einheitlich als Stunden:Minuten:Sekunden mit drei Nachkommastellen dargestellt. Die interne Genauigkeit der Schnittmarken wird dadurch nicht verändert.

Ein Klick auf **Anfang** oder **Ende** springt zusätzlich weiterhin an die jeweilige Grenze im Original, auch wenn damit gerade abgewählt wird. Nach einer Abwahl ist keine Kante mehr für die Frame-Lupe ausgewählt. Klicke erneut auf die gewünschte Grenze, um sie wieder auszuwählen. Zeitkorrektur und Löschen verwenden wie bisher den aktuell ausgewählten Bereich.

Ein Klick auf die Zeitleiste oder die farbige Schnitt-Timeline setzt die Wiedergabeposition und den Slider direkt auf die gewählte Stelle. Bei markierten roten oder grünen Bereichen wird zusätzlich die Auswahl umgeschaltet. Das Ziehen des Reglers bleibt möglich.

In der korrigierten lokalen Build-55-Fassung folgen auf **Play/Pause** die Sekundensteuerung **← · Sprungweite · →**, danach **Bild zurück**, **Bild vor** und die Keyframe-Tasten. Die Sekundensteuerung ersetzt die bisherigen **−10/+10 Bilder**-Buttons. Standard 10 Sekunden, Auswahl 1/5/10/30/60; positive eigene Werte mit Punkt oder Komma sind möglich. Die Auswahl wird mit den CAN-Fenstereinstellungen gespeichert. Sprünge sind auf die Datei begrenzt und erhalten den Play/Pause-Zustand. Einzelbildschritte bleiben im pausierten Zustand verfügbar. Tastatur: Leertaste für Play/Pause, Pfeil links/rechts für ein Bild. Die alte 10-/20-Bilder-Mehrbildsteuerung ist entfernt. In der lokalen Ergänzung vom 10.11.2026 springen **Strg+Links/Rechts** im Hauptplayer zum vorherigen/nächsten Keyframe, sofern verfügbar. Eingabefelder behalten ihre Pfeiltasten. Strg verändert die Sekunden-Sprungweite nicht.

Für Sekundensprünge **S** halten und **←** oder **→** drücken. Ein kurzer Druck springt einmal. Beim Halten wiederholt CAN den Sprung nach etwa 350 ms und dann etwa alle 200 ms. Das gilt auch, wenn du einen Sekunden-Sprungbutton mit der Maus hältst. Beim Loslassen, beim Wechsel des aktiven Fensters oder wenn der Player keine Sprünge mehr annimmt, endet die Wiederholung. Die Tooltips zeigen das jeweilige Tastenkürzel.

Die Anzeige **Geschnitten** ist eine Vorschau der geplanten Ausgabelaufzeit. Im grünen Modus zählt sie ausschließlich die markierten Behaltebereiche; noch unmarkierte Filmteile werden bei der Ausgabe weggelassen. Vor Speichern oder Schneiden nennt eine Rückfrage Anzahl und Dauer und verlangt die bewusste Bestätigung dieser Auswahl. Prüfe das tatsächliche Schnittergebnis im Player; Schnittmotor und Videostruktur können die exakten Grenzen beeinflussen.

### Schnittkanten vor dem Schneiden prüfen

**Grüner Modus in 1.0.3:** Die Rechtsklick-Prüfstelle liegt innerhalb des Behaltebereichs, drei Sekunden nach seinem Anfang beziehungsweise vor seinem Ende, bei kurzen Bereichen entsprechend begrenzt. Die folgende Grafik und das Beispiel beschreiben den roten Modus.

Ab Build 22 kannst du die Filmszenen vor und nach einem roten Schnittbereich schnell im Originalplayer kontrollieren:

- **Rechtsklick auf Anfang:** drei Sekunden vor den eingetragenen Anfang springen.
- **Rechtsklick auf Ende:** drei Sekunden nach das eingetragene Ende springen.

Ein Bereich von **10:00 bis 12:00** führt damit zu **09:57** beziehungsweise **12:03**. Playerposition und Slider folgen; die Wiedergabe startet nicht automatisch. Auswahl, aktuell gewählte Lupenkante und Schnittwerte bleiben erhalten. Linksklick verhält sich weiterhin wie oben beschrieben.

An Dateianfang/-ende begrenzt CAN den Sprung auf die Originaldatei. Ist ein benachbarter Filmabschnitt kürzer als drei Sekunden, bleibt die errechnete Position innerhalb dieses Abschnitts. Berühren sich zwei rote Bereiche im Inneren direkt, erscheint ein Hinweis, weil dazwischen kein Filmstück zum Prüfen vorhanden ist.

Dauerzelle und Texteingaben erhalten keine neue Rechtsklick-Navigation. Zur genauen Korrektur verwende anschließend die vorhandene Frame-Lupe.

![Schnittkontrolle drei Sekunden vor dem Anfang und nach dem Ende](images/schnittkontrolle-3sek.svg)

Rechtsklick auf Anfang: 3 Sekunden zurück. Rechtsklick auf Ende: 3 Sekunden vorwärts. So lassen sich die Filmszenen unmittelbar vor und nach einem Schnittbereich kontrollieren.

### Keyframes im Hauptfenster – ab Build 30 RC3

Nach dem Laden einer MP4 analysiert CAN Keyframes im Hintergrund. Bei langen Aufnahmen kann das einige Zeit dauern; die normale Wiedergabe bleibt verfügbar. **◀ K** und **K ▶** neben den Bildschritten sind bis zum Abschluss deaktiviert; ihr Tooltip zeigt den Zustand. Anschließend springen sie zum vorherigen/nächsten analysierten Keyframe und pausieren die Wiedergabe. In der lokalen Build-55-Ergänzung vom 10.11.2026 geht dies auch mit **Strg + ←** beziehungsweise **Strg + →**. Die Tooltips zeigen die Kürzel und weiterhin den aktuellen Status oder Fehler. Texteingaben behalten ihre Tastenkombinationen; in der Frame-Lupe gelten deren eigene Belegungen unverändert. Die blauen Bereiche am oberen Rand der Schnitt-Timeline markieren diese Positionen; die roten Entfernungs- beziehungsweise grünen Behaltebereiche bleiben erhalten. Mehrere Keyframes können bei langen Filmen in derselben Bildspalte liegen.

**(K)** neben der Framenummer erscheint nur auf einem zugeordneten Keyframe im pausierten Zustand. Nach einem Bildschritt oder während eines Sprungs verschwindet es. Die Navigation verändert keine Schnittmarken. Fehlende oder unsichere Zeitinformationen geben keine Keyframe-Navigation frei.

**Bei AVI werden diese Keyframe-Elemente ausgeblendet und es findet keine zusätzliche Keyframe-Analyse statt.** Der vorhandene AVI-Infoblock erklärt dies. Ab Build 31 sind Frame-Lupe und Hauptplayer-Halbierungssuche für erkannte AVI-Container gesperrt; die Suchzeile wird ausgeblendet. [Prüfbericht und separate Fassung](KEYFRAME-NAVIGATION-20261014.md).

### AVI-Frame-Lupe – lokale Einschränkung vom 15.10.2026

In der aktuellen lokalen Prüffassung ist **Frame-Lupe** bei erkanntem AVI-Container deaktiviert. **Shift+F** öffnet sie ebenfalls nicht und unterbricht die Wiedergabe nicht. Der gelbe AVI-Hinweis und der Tooltip des deaktivierten Buttons erklären: **„Die Frame-Lupe steht für AVI-Container derzeit nicht zur Verfügung.“** Dies ersetzt für diese Prüffassung die oben beschriebene AVI-Verfügbarkeit im veröffentlichten Build 30.

Maßgeblich ist der analysierte Container, nicht die Dateiendung: Auch eine AVI mit dem Namen `Film.avi.mp4` bleibt gesperrt. Nach dem Laden einer echten MP4 wird die Lupe wieder freigegeben; das ist keine Zusicherung fehlerfreier Bildzeiten für jede MP4. Normale Bearbeitung und beide Schnittverfahren bleiben unverändert. [Prüfbericht und Startpfad](AVI-FRAME-LUPE-SPERRE-20261015.md).
### Halbierungssuche im Hauptfenster – lokale Prüffassung vom 15.10.2026

Bei erkanntem AVI-Container ist die gesamte Halbierungssuche in der aktuellen lokalen Prüffassung ausgeblendet und gesperrt. Der gelbe AVI-Hinweis erklärt: **„Die Halbierungssuche steht für AVI-Container derzeit nicht zur Verfügung.“** Maßgeblich ist der Container, auch bei `.avi.mp4`. Nach dem Laden einer echten MP4 erscheint die Suchzeile wieder. Unter der bisherigen Playernavigation steht dann eine kompakte zweite Zeile **Halbierungssuche**: **← 2.000 Frames**, **2.000 Frames →**, **Zurücksetzen**. Sie beginnt an der tatsächlich erreichten Playerposition und benötigt keine Schnittliste. Gleiche Richtung behält die Suchweite, ein Richtungswechsel halbiert sie sofort; Minimum 1 Frame. Die Richtungsbuttons zeigen jeweils ihren nächsten Sprung an.

**Zurücksetzen** stellt Startweite und Richtung zurück und lässt die Position stehen. Slider, Bildschritte, Keyframe-Sprünge und Wiedergabestart beginnen automatisch eine neue Suche. Der Startwert stammt aus **Einstellungen → Frame-Lupe** und wird für das Hauptfenster beim Laden des Videos gelesen. Hauptfenster und Frame-Lupe verwalten ihre Suchzustände unabhängig. Schnittpunkte und Schnittauswahl bleiben durch die Suche unverändert.

FFprobe und FFmpeg müssen wie für die Lupe verfügbar sein. Während der Analyse sind konkurrierende Playeraktionen kurzzeitig gesperrt; große Suchweiten können etwas dauern. Die Suche zählt analysierte Bilder und rechnet nicht mit einer pauschalen Framerate. Die Anzeige folgt anschließend weiterhin dem tatsächlichen Playerstand.

Fehlen eindeutige Original-Zeitstempel, wird der Hauptplayersprung vor der Positionsänderung abgewiesen. Das betrifft insbesondere AVI mit rekonstruierten Bildzeiten. In der aktuellen lokalen Prüffassung ist die AVI-Frame-Lupe vorsorglich gesperrt; der frühere Verweis auf diesen Bedienweg entfällt. [Prüfbericht und Startpfad](HALBIERUNGSSUCHE-HAUPTFENSTER-20261015.md). Die Ergänzung ist in Build 31 enthalten; ihre persönliche Funktionsabnahme wurde am 15.10.2026 positiv bestätigt.

Bei **No Turning Back** wurden widersprüchliche AVI-Bildzeiten bestätigt. Auch der technisch erfolgreiche MP4Box-Schnitt beseitigt diese nicht automatisch. Die verweigerte Lupen-/otr-can-Zuordnung schützt hier vor einer unsicheren Frameauswahl. [Diagnose und Grenzen](AVI-ZEITSTEMPEL-NO-TURNING-BACK-20261015.md).

### Frame-Lupe im Entwicklungsbuild ab Build 10

Klicke in der Schnitttabelle auf die **Startzeit oder Endzeit** und drücke **Shift+F**. Die Frame-Lupe öffnet diese Kante in einem eigenen Fenster. FFprobe und FFmpeg müssen unter **Einstellungen → FFmpeg-Werkzeuge** verfügbar sein.

**Ab Build 30 RC3:** Mit **Frame-Lupe** in der Schnittliste oder **Shift+F** kannst du auch ohne ausgewählte Kante untersuchen. Navigiere im Hauptplayer zur gewünschten Stelle. Die Lupe öffnet im **Untersuchungsmodus** an der vom Player gemeldeten erreichten Position; der Sliderwert allein ist nicht maßgeblich. Vorschau, Bildschritte, Suche und Frame-Details bleiben verfügbar. **Schnittkante übernehmen** ist deaktiviert; die Schnittliste und ein vorgemerkter Anfang bleiben unverändert. Das gilt auch bei vorhandenen, aber abgewählten Bereichen oder einer ausgewählten Zeile ohne Start-/Endkante. Mit ausgewählter Kante öffnet weiterhin die bisherige Kantenbearbeitung. [Entwicklungsprüfung](FRAME-LUPE-UNTERSUCHUNGSMODUS-20261014.md), [veröffentlichte Pakete](RELEASE-PUBLICATION-BUILD30-RC3.md).

- **Links/Rechts** und die Buttons **−1/+1**: ein tatsächlich analysierter Frame.
- **−10/+10**: zehn analysierte Frames; mit Strg zwanzig. **Strg+Links/Rechts**: zwanzig Frames. Diese Belegung gilt in der Frame-Lupe. Die neue Keyframe-Belegung gilt ausschließlich im CAN-Hauptplayer.
- **Umschalt+Links/Rechts** oder die beiden Suchbuttons: richtungsabhängige Suche ab **Build 27**. Der erste Sprung verwendet den eingestellten Startwert, standardmäßig 2000 Frames. Gleiche Richtung behält den Wert; erst ein Richtungswechsel halbiert ihn, bereits für den Sprung in die Gegenrichtung. Beispiel: **+2000 → +2000 → −1000 → −1000 → +500**. Minimum 1 Frame; die beiden Buttons zeigen ihre jeweilige nächste Sprungweite an.
- **Suche neu starten** setzt Suchweite und gemerkte Suchrichtung zurück. Normale Bildschritte verändern beides nicht. Fehlgeschlagene, abgebrochene oder an der Dateigrenze bewegungslose Suchsprünge verbrauchen keine Halbierung.
- Unter **Einstellungen → Frame-Lupe** lässt sich der Startwert ändern; er gilt beim nächsten Öffnen.
- **Frame-Details** zeigt Zeitstempel, Keyframe und Bildtyp. Die Detailtabelle bietet elf sichtbare Framezeilen; bei ±10-Schritten wird der gewählte Frame weiterhin automatisch in den sichtbaren Tabellenbereich gescrollt. Ein Klick auf einen Frame in der Detailtabelle lädt dessen Vorschau. Bei kleinen Fenstern bleibt der Detailbereich scrollbar.
- Ab **Build 11** zeigt **Neue Schnittkante** die Zeit des gewählten Frames. **Schnittkante übernehmen** trägt diese Zeit in den Schnittplan ein und schließt die Lupe. Der Button ist erst mit bestätigter Bildvorschau innerhalb der Datei aktiv.
- CAN bearbeitet Entfernbereiche: An einer **Startkante** wählst du das erste zu entfernende Bild. An einer **Endkante** wählst du das erste Bild, das danach erhalten bleiben soll. Die Grenze liegt jeweils unmittelbar vor dem gewählten Bild; es wird kein zusätzlicher Frameversatz angewendet und nicht automatisch zu einem Keyframe gesprungen.
- **Abbrechen**, Escape oder das Fensterschließen lassen die Kante unverändert. Würde die neue Kante einen leeren/umgekehrten Bereich oder eine Überschneidung erzeugen, erscheint eine Meldung; die Lupe bleibt zum Korrigieren geöffnet.

Beim Laden eines größeren Abschnitts kann die Analyse etwas dauern. **Schließen** beendet auch laufende Vorgänge. Fehlen eindeutige Zeitstempel, zeigt die Lupe keine bestätigte Bildzuordnung an; Fehlerdetails stehen im aufklappbaren Detailbereich.

Die Übernahme in den Schnittplan speichert noch keine Datei. Prüfe anschließend die übrigen Kanten und verwende **Cutlist erzeugen**, um die korrigierte Fassung im eingerichteten Cutlist-Ordner zu speichern. Der Dateiname bleibt an die Originalaufnahme gebunden. Bei einer vorhandenen Fassung kannst du das Ersetzen ablehnen; wenn du beide Fassungen behalten möchtest, sichere die alte Datei zuvor als Kopie. Beim Export werden die korrigierten Entfernbereiche wie bisher in zu behaltende Abschnitte umgerechnet.

Die Übernahme verwendet Original-PTS und Zeitbasis und zieht den bekannten Containerstart ab. Ab **0.3.0 · Build 26 · RC3** kann die Lupe bei tatsächlich erkanntem AVI ohne Original-PTS den von FFmpeg rekonstruierten Bildzeitstempel verwenden. Status und Frame-Details kennzeichnen diesen Weg ausdrücklich. Eine Übernahme ist weiterhin nur mit bestätigter Bildvorschau und passender Zeitbasis möglich; fehlen auch rekonstruierte Zeitstempel oder ist die Zuordnung mehrdeutig, bleibt sie gesperrt. Sie verwendet weder die geschätzte Framenummer des Hauptplayers noch eine Rechnung aus Bildrate und lokaler Lupennummer. Die interne Zeitauflösung beträgt 100 Nanosekunden; die Anzeige mit Millisekunden verringert die interne Genauigkeit nicht. Die Framenummer zählt nur im geladenen Abschnitt; ein absoluter Datei-Frameindex und der unabhängige Abgleich zum sichtbaren Hauptplayerbild folgen. Dateien mit mehreren Videostreams benötigen zuvor die noch ausstehende Zuordnung zur aktiven Player-Videospur.

Die Wahl einer genauen Schnittzeit garantiert nicht, dass jeder Schnittmotor sie identisch ausführt. CANs MP4Box-Verfahren bleibt unverändert. Für den vorgesehenen Vergleich mit CutlistDude lade die korrigierte Liste dort und kontrolliere Filmstart, Übergänge, Filmende und Ton-Synchronität im Ergebnis.

## 5. Nur eine Cutlist erstellen

Ein offener Schnittanfang verhindert das Speichern in beiden Modi mit **„Schnitt noch nicht abgeschlossen“**. Zuerst ein gültiges Ende setzen oder die offene Markierung mit Esc verwerfen. Der Film muss nicht vollständig bearbeitet sein. Im grünen Modus vorab bestätigen, dass nur die markierten Bereiche gespeichert werden.

Mit **Cutlist erzeugen** öffnest du den Erstellungsdialog. Prüfe Metadaten, vorgeschlagenen Filmnamen, Bewertung und Kommentar. **Cutlist speichern** schreibt die Datei direkt in den eingestellten Ordner **Eigene Cutlists**. Ein zusätzlicher Dateispeicherdialog erscheint nicht. Im Dialog wählst du auch den vorgesehenen Schnittmotor: mit Haken otr-can, ohne Haken MP4Box. CAN schlägt den zuletzt erfolgreich für diese Aufnahme verwendeten Motor vor, sonst den Motor der geladenen Cutlist; die Wahl bleibt änderbar. Für otr-can liest CAN die Version aus der konfigurierten EXE. Wenn die Versionsabfrage scheitert, bleibt das Versionsfeld leer.

Der Cutlist-Dateiname wird fest aus dem vollständigen Originaldateinamen und der Endung **.cutlist** gebildet, beispielsweise **Aufnahme.HQ.mp4.cutlist**. Ein manuell geänderter Name für den geschnittenen Film verändert diesen Cutlist-Dateinamen nicht.

Fehlt der Cutlist-Ordner oder ist er nicht nutzbar, erscheint **Cutlist konnte nicht gespeichert werden** mit dem Hinweis, den Pfad unter Einstellungen zu überprüfen. CAN verwendet keinen anderen Ordner. Existiert die Cutlist bereits, fragt CAN vor dem Ersetzen nach; **Nein** ist vorausgewählt und erhält die Datei. Nach erfolgreichem Speichern folgt die bisherige Bestätigung.

Dafür muss das Video nicht geschnitten oder nach MP4 vorbereitet werden. CAN kann somit auch ausschließlich zum Erstellen und Korrigieren von Cutlists verwendet werden.

Das klassische Cutlist-Format beschreibt die zu behaltenden Abschnitte. CAN rechnet rote Entfernbereiche beim Erzeugen entsprechend um; im grünen Modus bleibt die markierte Behalteauswahl erhalten. Vollständige Intervalle lassen sich später wieder laden und bearbeiten. Offene Anfänge oder ein zusätzlicher Fertigstellungsstatus werden nicht gespeichert. Der Bezug zur Originaldatei bleibt bestehen.

### Fremde Cutlists als Vorlage verwenden

Cut Assistant Next ermöglicht es, vorhandene Schnittpunkte schnell zu kontrollieren und bei Bedarf framegenau nach den eigenen Vorstellungen nachzuarbeiten.

Wenn du aus einer fremden Cutlist eine eigene Fassung erzeugst, bleibt deren vorgeschlagener Filmname zunächst in der Namensvorschau erhalten. Änderungen an den Namensfeldern überschreiben diesen Vorschlag nicht automatisch. Erst mit **Aus obigen Eingaben neu erzeugen** wechselst du bewusst zur eigenen Namensmaske. Anschließend berücksichtigt die Vorschau die aktuellen Eingaben. Ab **Build 29** wird dabei die beim Öffnen des Dialogs aktuell gespeicherte Standardmaske verwendet, auch wenn die Datei und deren Namenszustand schon vor dem Maskenwechsel geladen waren. Ein Neustart oder erneutes Videoladen ist nicht erforderlich. Bereits übernommene Namen bleiben bis zum bewussten Neuerzeugen erhalten.

Die Namensvorschau lässt sich markieren und mit **Strg+C** kopieren.

Bei einer Vorlage mit einem anderen Autor ergänzt CAN den Kommentar der neu erzeugten Cutlist um einen Herkunftshinweis, beispielsweise „Vorlage von KukiDent“. Dein eigener Autor bleibt erhalten. Bei fehlendem oder identischem Vorlagenautor wird kein Herkunftshinweis ergänzt; doppelte Angaben werden vermieden.

Prüfe Schnittpunkte, Filmnamen, Bewertung und Kommentar vor dem Speichern. Wenn du deine Fassung veröffentlichen möchtest, speichere sie zunächst lokal und lade anschließend diese eigene Version hoch.

## 6. Video schneiden

Wähle unter der Schnittliste bewusst **MP4Box (schnell)** oder **otr-can (framegenau)**. Im grünen Modus werden ausschließlich markierte Behaltebereiche ausgegeben; vor dem Öffnen des Ausgabevorgangs ist diese Auswahl zu bestätigen. Eine leere grüne Auswahl ist kein Auftrag zum Behalten des gesamten Films.

### Wenn bereits MP4-Inhalt vorliegt

Mit **Schneiden MP4Box (schnell)** verwendet CAN den bestehenden Ablauf. Das gilt auch für MP4-Inhalt mit einer anderen Dateiendung.

### Wenn AVI oder ein anderer Container erkannt wurde

Bei **Schneiden MP4Box (schnell)** zeigt CAN zuerst einen Hinweis mit dem erkannten Container und fragt, ob es die experimentelle Vorbereitung durchführen soll:

- **Ja:** Weiter zum Schnittdialog; vor dem eigentlichen Schnitt wird eine temporäre MP4 erzeugt.
- **Nein:** Zurück zur Bearbeitung. Originalvideo und Schnittmarken bleiben geladen.

Die Vorbereitung kopiert die Streams mit FFmpeg ohne Neukodierung. Das Original bleibt unverändert. Falls ein Stream nicht in MP4 übernommen werden kann, erscheint ein Fehler; CAN startet nicht selbstständig eine verlustbehaftete Konvertierung.

### Namen und Ziel wählen

Im Schnittdialog prüfst du Name, gegebenenfalls Staffel, Folge und Folgentitel. Im Feld **Ausgabedateiname** kannst du den gesamten vorgeschlagenen Namen ändern: etwa **Ghosts - 4x01 - Patience**, **Ghostbusters** oder **Die Teufelsbrigade [21.01.2021]**. Auch Datum und Trennzeichen sind frei editierbar.

**Du kannst den gesamten Dateinamen abändern.**

Änderungen an den oberen Namensfeldern überschreiben deinen manuell gewählten Namen nicht. **Aus obigen Eingaben neu erzeugen** ersetzt ihn bewusst durch einen neuen Vorschlag aus den oberen Feldern und der gespeicherten Standardmaske. Ein aus einer Cutlist übernommener Vorschlag kann weiterhin als Ausgangswert dienen. Die manuelle Filmnamensänderung verändert weder Standardmaske noch Cutlist-Namensdaten.

Klicke auf **Schneiden …**. CAN verwendet unmittelbar den eingestellten Ordner **Geschnittene Videos** und ergänzt **.mp4** einmal. Ein weiterer Speicherdialog erscheint für beide Motoren nicht. Gib nur den Dateinamen ein, keinen Ordnerpfad. Ungültige Windows-Namen werden verständlich abgelehnt und nicht automatisch umbenannt.

Ist der Ausgabeordner nicht eingerichtet oder nicht nutzbar, überprüfe ihn unter **Einstellungen → Standardordner …**. CAN verwendet keinen Ausweichordner. Bestehende Ausgaben werden nur nach ausdrücklichem **Ja** in der Überschreibfrage ersetzt; **Nein** ist vorausgewählt und führt zurück zur Namensbearbeitung. Das Original darf auch nach einer Bestätigung nicht ersetzt werden.

### MP4Box: erfolgreichen Schnitt auf Werbeblitzer prüfen

Ein erfolgreich abgeschlossener MP4Box-Lauf garantiert keine framegenauen Schnittgrenzen. Der aktuelle CAN-Aufruf verwendet `-splitx`; MP4Box kann den Beginn eines Behalteabschnitts zum nächstgelegenen Random Access Point verschieben. Liegt dieser vor dem gesetzten Beginn, können noch Bilder aus dem ausgeschlossenen Bereich erscheinen. Prüfe deshalb alle Übergänge im Kontrollplayer.

Am 16.10.2026 wurde dies bei **Radical – Eine Klasse für sich (HD)** an **57:27.314** bestätigt: Das sichtbare Bild stammt aus dem Original vor dem gewünschten Behaltebeginn. Derselbe Film ist mit **otr-can 0.1.5** vom Nutzer nach Bild, Ton und allen Übergängen als blitzfrei bestätigt. Für diesen geprüften framegenauen Schnitt verwende die otr-can-Ausgabe. Das ist keine allgemeine Garantie für alle Medien. [Konkreter Bildnachweis und Vergleichsgrenzen](RADICAL-MP4BOX-WERBEBLITZER-20261016.md).

Weiterer persönlicher Praxisfall vom **17.10.2026**: Bei **Toxic Folge 1 S1E1 (HQ)** beendet MP4Box den Schnitt erfolgreich, zeigt laut Nutzer aber **einen Blitzer am Filmanfang**. Die Ausgabe mit **otr-can 0.1.5** ist vom Nutzer als blitzfrei bestätigt; Bild, Ton und alle Schnittübergänge sind als geprüft vermerkt. Kontrolliere deshalb auch den Filmanfang und das Filmende. Für diesen Toxic-Fall liegt bislang die persönliche Rückmeldung mit Schnittprotokoll vor. [Abnahmestand und Prüfgrenzen](RELEASE-1.0.0-BUILD32-RESULT.md).

Am **18.10.2026** meldet der Nutzer bei **Toxic Folge 4 S1E4 (HQ)** ebenfalls einen **MP4Box-Werbeblitzer am Anfang**. Die Ausgabe mit **otr-can 0.1.5** ist am Anfang persönlich ohne Blitzer bestätigt. Das ist ein weiterer konkreter Praxisbefund; die vollständige Bild-/Tonprüfung jeder Ausgabe bleibt erforderlich. [Abnahme und Protokollwerte](RELEASE-1.0.0-BUILD32-RESULT.md).

**Schnittanfang mit der Lupe kontrollieren:** Bei **Toxic Folge 5** setzt der Nutzer am 18.10.2026 den Vorspannbeginn nach einem anfänglichen MP4Box-Werbeblitzer per Frame-Lupe auf **Keyframe 28.258**. Das anschließend persönlich geprüfte MP4Box-Ergebnis ist werbeblitzerfrei und wird vom Nutzer gewählt; otr-can ist in beiden Varianten persönlich in Ordnung. Eine passende Keyframe-Auswahl kann im konkreten Fall helfen. Prüfe das neue Ergebnis weiterhin selbst; daraus folgt keine allgemeine Garantie für alle MP4Box-Schnittgrenzen. [Konkreter Ablauf und Nachweise](RELEASE-1.0.0-BUILD32-RESULT.md).

### Mit OTR-CAN schneiden

Mit **Schneiden otr-can (framegenau, langsam)** werden geeignete MP4-Dateien direkt verwendet. Für geeignete H.264-AVI-Dateien bietet CAN eine experimentelle MP4-Vorbereitung an: Video und Ton werden ohne Neukodierung kopiert; das Original bleibt unverändert. Die vorbereitete Datei wird an den Motor übergeben, die Schnittpunkte bleiben gleich. CAN erstellt genau einen FFMS2-Index pro Schnittvorgang, übergibt die Behaltebereiche und startet den nativen CPU-Motor. Geeignete Abschnitte zwischen IDR-Bildern werden kopiert, Video-Schnittgrenzen neu kodiert. Alle unterstützten Tonspuren werden einmal vollständig neu kodiert. Bei AAC/AC-3 bleiben Codec, Kanallayout, Samplerate und Zielbitrate erhalten; MP3 wird erst nach dem PCM-Schnitt nach AAC-LC kodiert. Die Tonübernahme ist damit verlustbehaftet. CAN prüft die erzeugte MP4 und ihre Video-/Audiostruktur, bevor es die gewählte Ausgabe anlegt oder eine bestätigte vorhandene Datei ersetzt.

Nach Erfolg, Fehler oder Abbruch entfernt CAN seine Arbeitsdateien im Ausgabeordner. Abbruch beendet auch laufende FFmpeg-Kindprozesse. Falls Aufräumen scheitert, zeigt das Protokoll den verbliebenen Pfad. Das Original wird nicht verschoben. Der aktuelle lokale Motor 0.1.6 unterstützt eine Videospur an Streamposition 0, H.264 mit 25/50 fps und Quellstart null sowie AAC-LC/AC-3 und geeignete MP3-Spuren; Schnittzeiten müssen unter 24 Stunden liegen. Andere Codecs oder Zeitstrukturen werden mit einer Meldung abgelehnt. Der gemeinsame Pines-Film wurde persönlich als synchron bestätigt; der reguläre CAN-Auftrag liefert denselben Dateiinhalt in rund 3:33 Minuten. Weitere reale Formate und getrennte Tonspurkontrollen bleiben vor Version 1.0 offen. Prüfe Anfang, Übergänge, Ende und jede Tonspur persönlich. Die Prüfgrenzen stehen im [0.1.3-Prüfbericht](OTR-CAN-0.1.3-PRUEFBERICHT.md).

**Cutlist einschließlich Schlussbereich fertigstellen:** Alle behaltenen Bereiche müssen vollständig von den Originaltonspuren abgedeckt sein. Andernfalls kann otr-can 0.1.5 mit **„PCM count differs“** abbrechen; fehlender Originalton wird nicht automatisch durch Stille ergänzt. Bei **Doc S02E16** reichte die noch unfertige Cutlist bis über das Tonende der Aufnahme. Nach dem fertigen Schluss-Schnitt sind **beide Motoren persönlich problemlos geprüft**. Prüfe deshalb vor dem Schneiden auch den Schlussbereich. Ein zusätzlicher Schluss-Schnitt ist nicht erforderlich, wenn die vorhandenen Tonspuren den gewünschten Behaltebereich bereits vollständig abdecken. [Praxistest und Auflösung](DOC-S02E16-AUDIOENDE-20261017.md).

**Lokale Prüffassung vom 15.10.2026:** Nach der FFMS2-Indexierung prüft CAN zusätzlich die Bildzeiten, bevor der OTR-CAN-Schnitt startet. Bei doppelten, rückläufigen oder ungültigen Zeiten erscheint ein verständlicher Hinweis; der Schnittmotor wird für diesen Auftrag nicht gestartet. Zusätzlich muss die gesamte Folge bei null beginnen und zum festen 25-/50-fps-Zeitraster des Motors passen. Aufsteigende Zeiten oder eine nominelle 50-fps-Angabe allein genügen nicht. Bei nicht unterstützter Zeitstruktur erklärt eine eigene Meldung diese Einschränkung; es werden keine Bilder oder Bildraten angepasst. Die Prüfung verwendet bei AVI die tatsächlich vorbereitete MP4 und sperrt auch problematische MP4-Dateien. Gültige AVI wie die geprüfte Teufelsbrigade bleiben freigegeben. Du kannst MP4Box separat versuchen und musst anschließend Bild, Ton und Übergänge prüfen. Es erfolgt kein automatischer Wechsel. Die Entscheidung ist erst nach der Indexierung möglich; die fehlende AVI-Keyframe-Leiste genügt dafür nicht. [Prüfbericht und separater Startpfad](OTR-CAN-ZEITSTEMPEL-VORPRUEFUNG-20261015.md).
### Vorbereitung und Fortschritt

Der Dialog **Video vorbereiten und schneiden** zeigt den aktuellen Schritt und darunter das standardmäßig geöffnete **Protokoll**. Dieses lässt sich einklappen und über **In Zwischenablage** kopieren.

Bei sehr großen Protokollen zeigt das Fenster die jüngsten Meldungen und einen Hinweis auf ältere Einträge. **In Zwischenablage** kopiert weiterhin das vollständige Protokoll. Die Anzeige wird gebündelt aktualisiert, damit Laufzeit, Fehleranzeige und Bedienung reagieren.

Bei otr-can zeigt CAN die Indexierung mit den tatsächlichen Prozentwerten. Danach siehst du den aktuellen Behaltebereich, Kopieren oder CPU-Neukodierung der Schnittkante und den betreffenden Zeitbereich im Original. Hinzu kommen Laufzeit, Dauer des aktuellen Schritts und Zeit seit der letzten Programmmeldung. Der bewegte Balken bei CPU-Arbeit zeigt den laufenden Vorgang; er ist kein Gesamtprozentwert und keine Restzeitprognose. otr-can zeigt zusätzlich Originalton vorbereiten, alle Tonspuren neu kodieren sowie Bild/Ton zusammenführen und prüfen. Einzelne Decoder-/Encoderphasen können trotzdem ohne neue Meldung laufen. Die Zeitansicht läuft weiter; Abbrechen bleibt verfügbar. Nach Ende, Fehler oder Abbruch bleibt die gemessene Laufzeit stehen.

Bei experimenteller Vorbereitung geschieht Folgendes:

1. FFmpeg kopiert die Streams in eine temporäre MP4.
2. CAN prüft, ob die Medieninformationen im Wesentlichen zum Original passen.
3. Kleine Unterschiede, beispielsweise zwei Frames, werden im Protokoll vermerkt. Deutliche Abweichungen stoppen den Ablauf.
4. MP4Box schneidet die bereits gewählten Bereiche und erstellt die Ausgabe.
5. Die temporäre Arbeitsdatei wird nach dem Vorgang entfernt. Bei einem weiteren Schnittversuch wird sie erneut erzeugt.

Die Prüfungen sind keine vollständige Kontrolle aller Bildzeitstempel. Kontrolliere Anfang, Ende, Werbegrenzen und Ton-Synchronität der fertigen Datei.

Enthält eine HD-Aufnahme mehrere Tonspuren, bleiben sie beim Schneiden mit MP4Box erhalten. Öffne die geschnittene Datei anschließend in deinem eigenen Player und wähle dort bei Bedarf die gewünschte Tonspur aus. Der Hauptplayer bietet weiterhin keine Tonspurauswahl; im Kontrollplayer lassen sich die tatsächlich vorhandenen Spuren wählen.

**Abbrechen** fordert den Abbruch an. Warte, bis er abgeschlossen ist. Nach einem Fehler bleibt das Fenster offen und zeigt den Grund direkt oberhalb des Protokolls.

Die technische Gesamtabnahme von Build 24 enthält einen offenen Befund: Bei einer erzeugten Testdatei mit zwei gleichartigen AAC-Spuren scheitert MP4Box 26.07 beim Zusammenfügen. CAN zeigt den Fehler im Protokoll und veröffentlicht keine fertige Ausgabe. AAC/AC3 sowie die geeignete AVI/MP3-Testaufnahme wurden mit beiden Motoren erfolgreich geprüft. Dies ersetzt keine persönliche Prüfung realer Aufnahmen. [Prüfergebnisse und Grenzen](GESAMTABNAHME-BEDIENUNG-20261012.md).

### Abschluss und spätere Kontrolle

Nach einem erfolgreichen Schnitt und dem Aufräumen der temporären Arbeitsdatei erscheint **Schneiden abgeschlossen**. Das Fenster zeigt die fertige Datei sowie Anfang, Übergänge und Ende zur Kontrolle. Alle Zeiten beziehen sich auf den **geschnittenen Film**: Sie werden aus den Laufzeiten der behaltenen Abschnitte berechnet und dienen zur Orientierung; die tatsächlichen Schnittgrenzen können geringfügig abweichen.

Mit **Hinweise kopieren** übernimmst du Dateipfad, Kontrollstellen und Hinweise in die Zwischenablage, etwa für eine spätere Prüfung. Das Schnittprotokoll bleibt bei Bedarf aufklappbar und lässt sich markieren und mit **Strg+C** kopieren. **Schließen** beendet das Abschlussfenster; es gibt keinen Countdown.

Ab dem lokalen **Build 25** besitzen **Anfang, alle Übergänge und Ende** eine Schaltfläche **Prüfen**, auch bei nur einem Behalteabschnitt. Sie öffnet die fertige Datei in einem eigenen CAN-Kontrollfenster. Nach dem Laden beginnt die Wiedergabe am Anfang **bei 0:00**, für einen Übergang **drei Sekunden davor** und am Ende **drei Sekunden vor der tatsächlichen Filmdauer**. Ist der Film kürzer als drei Sekunden, beginnt die Endprüfung bei 0:00. **Vorherige Prüfstelle** und **Nächste Prüfstelle** wechseln in der Reihenfolge Anfang → Übergänge → Ende und starten dort erneut. Play/Pause und der Positionsregler stehen zur Verfügung. Die Wiedergabe läuft über den Übergang hinaus weiter. Der Kontrollplayer übernimmt die Lautstärke aus dem CAN-Hauptfenster beim Öffnen und bei jeder Änderung. Am Anfang beziehungsweise Ende ist der unmögliche Wechsel deaktiviert. Nach dem natürlichen Filmende kannst du erneut einen Übergang prüfen oder über den Positionsregler zurückgehen.

CAN verwendet immer ein Kontrollfenster und übernimmt beim Wechsel die Datei und Übergänge des angeklickten Abschlussfensters. Nach dem Schließen kannst du es erneut öffnen. **Schließen** im Abschlussfenster beendet das Kontrollfenster nicht; beim Beenden von CAN wird es mit geschlossen. Originalplayer und Schnittliste bleiben für Korrekturen geöffnet. Die ursprüngliche Wiedergabe läuft gegebenenfalls weiter; zum getrennten Anhören kannst du sie selbst pausieren.

Anfang und Ende lassen sich immer prüfen. Die Zeiten im Abschlussfenster bleiben berechnete Planwerte; für den Start der Endprüfung verwendet und zeigt der Kontrollplayer die tatsächliche geladene Dauer. Bitte Bild, Ton, Tonsynchronität und sämtliche Übergänge persönlich kontrollieren. Im Kontrollplayer lassen sich mehrere vorhandene Tonspuren auswählen; ab Build 48 bleiben reguläre Position und Play/Pause erhalten. Fehlende oder defekte Ausgaben werden im Kontrollfenster verständlich gemeldet. [Prüfbericht für Anfang/Ende und verbleibende Abnahme](KONTROLLPLAYER-ANFANG-ENDE-20261012.md).

## 7. Cutlist auf den Server hochladen

Speichere eine selbst erstellte oder überarbeitete Cutlist zunächst lokal. Danach kannst du **Cutlist auf Server hochladen** verwenden. Auch eine bewusst lokal geladene Cutlist kann als Upload-Kandidat dienen. Prüfe vor der Bestätigung, ob sie zur aktuell geladenen Originaldatei gehört und sinnvoll kommentiert ist.

Eine frisch vom Server heruntergeladene temporäre Cutlist wird nicht unmittelbar als eigener Upload-Kandidat behandelt. Bearbeite und speichere sie zuerst als eigene Fassung. Beim Laden eines anderen Videos wird der bisherige Upload-Kandidat verworfen.

Teile Cutlists für die regulär verfügbaren Originalaufnahmen. Die von CAN intern erzeugte MP4-Arbeitsdatei dient nur dem lokalen Schnitt; ihre temporäre Identität wird nicht zur Grundlage einer neuen Cutlist gemacht. Eine allgemeine Herkunftserkennung für jede extern erstellte und manuell geladene Remux-Datei ist damit nicht zugesichert.

## 8. Fenster, Einstellungen und Protokolle

Das Hauptfenster merkt Größe und Maximierung beim Schließen und stellt sie beim nächsten Start wieder her, auch ohne zuvor ein Video zu laden. Die Lautstärke wird ebenfalls gespeichert.

Auch **Schneiden**, **Video vorbereiten und schneiden**, **Schneiden abgeschlossen** und **Cutlist erzeugen** merken ihre Größe und Maximierung jeweils getrennt. Vergrößere beispielsweise das Fortschrittsfenster für mehr Platz im Protokoll: Nach dem Schließen öffnet es beim nächsten Schnitt und nach einem Programmneustart wieder in dieser Größe. Sehr große gespeicherte Maße werden an die verfügbare Bildschirmfläche angepasst.

Bei geringer Breite umbrechen Bediengruppen. Bei geringer Höhe erreichst du die unteren Bereiche über die rechte Scrollleiste.

Die lokalen Einstellungen liegen unter `%LOCALAPPDATA%\Cut Assistant Next\Settings`. Das allgemeine Anwendungsprotokoll liegt unter `%LOCALAPPDATA%\Cut Assistant Next\Logs\CutAssistantNext.log`. Das technische Schnittprotokoll kannst du im Fortschrittsdialog kopieren, bevor du ihn schließt.

Über **Hilfe → Nutzeranleitung (GitHub)** öffnest du diese Anleitung im Standardbrowser. **Hilfe → GitHub-Projekt** führt zur Projektseite. Auch **Update/GitHub** öffnet die Projektseite im Browser. Diese Links benötigen eine Internetverbindung.

Unter **Credits** findest du die Danksagung mit Links zu den beteiligten Projekten und Informationsseiten. Der Text lässt sich scrollen; die Links öffnen sich im Standardbrowser.

## 9. Häufige Probleme

| Meldung oder Beobachtung | Nächster Schritt |
|---|---|
| Gültigen Pfad zu ffprobe.exe einstellen | Unter FFmpeg-Werkzeuge die vorhandene Programmdatei auswählen; ffprobe wird auch zur Kontrolle der Arbeitsdatei benötigt. |
| ffmpeg.exe nicht gefunden | FFmpeg-Pfad prüfen. Für direkte MP4-Schnitte ist kein Remux nötig. |
| Keine Schnittanwendung konfiguriert | Unter Schnittanwendung den Pfad zu MP4Box eintragen. |
| Persönliche Server-URL lässt sich nicht speichern | `http://cutlist.at/<dein FRED>/` verwenden: ohne `www`, mit 64-stelligem FRED und abschließendem `/`, ohne Parameter oder `#`. |
| Keine Server-Treffer | Originaldateiname und persönliche Server-URL prüfen; lokale Cutlist laden oder selbst markieren. |
| Cutlist enthält überlappende oder falsch sortierte Schnittbereiche | Die Cutlist wurde nicht geladen. Bitte eine andere Cutlist wählen. |
| Dateigröße laut Cutlist weicht ab | Aufnahme/Qualitätsstufe vergleichen; nur bewusst fortfahren und Grenzen kontrollieren. |
| Vorbereitung nicht möglich oder Prüfung gestoppt | Konkreten Fehler lesen und das Protokoll kopieren. Nicht jeder Codec lässt sich verlustfrei nach MP4 übernehmen. |
| Temporäre Datei konnte nicht gelöscht werden | Den im Protokoll genannten Pfad notieren; nach Ende des Vorgangs prüfen, ob die Datei noch von einem Programm verwendet wird. |
| Schnittlauf abgebrochen oder fehlgeschlagen | Die Ausgabe wird erst nach erfolgreichem Zusammenfügen übernommen. Bei Fehler oder Abbruch wird die temporäre Ausgabe aufgeräumt; eine bereits vorhandene Zieldatei bleibt erhalten. |

## 10. Experimenteller Umfang und Testbasis

Aktueller technischer Stand für Build 38: **1446/1446 Pakettests**, zusätzlich **925 App-/249 Medientests gegen finale Produkt-DLLs** und **zehn native Normal-/Fehlerfälle** bestanden. Die persönlichen Bestätigungen beziehen sich auf die genannten tatsächlichen Abläufe; sie sind keine allgemeine Format- oder Paketfreigabe. [Testplan](TESTPLAN.md), [Paketbericht](RELEASE-1.0.2-BUILD38-RESULT.md).

Die folgenden AVI-Beispiele sind historische konkrete Praxisfälle mit ihren jeweiligen Grenzen.

Der integrierte AVI-Ablauf wurde mit **Die Diplomatin – Tod einer Nonne** und **Rubikon**, jeweils OTR-HD-AVI, mit jeweils zwei Cutlists erfolgreich geprüft. Die ausgegebenen MP4-Dateien enthielten H.264 mit 1280×720 bei 50 fps sowie MP3-Stereoton. Der Nutzer bestätigte Schnittgrenzen und Ton-Synchronität.

Das sind konkrete Beispiele, keine Garantie für alle historischen AVI-, MKV- oder sonstigen Codec-Kombinationen. Weitere technische Prüfergebnisse stehen im [Testplan](TESTPLAN.md), die genauen aktuellen Toleranzen im [Projektstatus](STATUS.md).

Ein weiterer Praxistest mit „Enigma – Das Geheimnis“ (AVI, H.264/MP3, 25 fps) führte erfolgreich über FFmpeg-Vorbereitung und MP4Box-Schnitt zur fertigen MP4. Anfang, Mitte, Ende, Abspann und Ton wurden kontrolliert. Dabei aufgetretene Zeitstempel-Auffälligkeiten sind im Testplan dokumentiert.

Bei einer anderen Full-HD-Aufnahme („Wo die Liebe hinfällt“) wurden dagegen bereits bei der Wiedergabe und Frame-Navigation Auffälligkeiten festgestellt. Die Datei besitzt einen AVI-Container, obwohl ihr Name auf `.avi.mp4` endet. Für diese Aufnahme liegt keine erfolgreiche Schnittabnahme vor. Am 11.10.2026 bestätigt der Nutzer das Original als bereits untauglich; diese Aufnahme wird auf seinen Wunsch nicht weiter untersucht. Er wartet auf einen neuen Sendetermin.

Besonders bei solchen älteren AVI-Aufnahmen können Bild-, Ton- oder Navigationsprobleme schon in der unveränderten Originaldatei vorliegen. CAN verändert das Original beim Einlesen nicht. Kontrolliere vor dem Schneiden die Wiedergabe und anschließend das tatsächliche Schnittergebnis sorgfältig.

## Klebecenter-Arbeitsordner ab Build 41

Nach Erfolg werden temporäre Dateien, Erfolgsprotokoll und leerer Arbeitsordner entfernt. Bei Fehler oder Abbruch bleibt die Diagnose erhalten; ihr Pfad steht im Protokoll. Gesperrte Dateien oder fremde Inhalte werden gemeldet und erhalten. Bereits verbliebene Ordner älterer Läufe werden nicht automatisch durchsucht. [Änderung und Prüfung](KLEBECENTER-BEREINIGUNG-20261027.md).

## Mitgelieferten Motor nach Überinstallation prüfen

Der aktuelle Paketsatz enthält **otr-can 0.1.6-audio-diag.1** unter **tools/otr-can/otr_can.exe**. Der otr-can-Schnitt verwendet diese passende mitgelieferte EXE unabhängig von einem alten gespeicherten Motorpfad. Der ffmsindex-Pfad bleibt konfigurierbar. Die Versionsprüfung muss **0.1.6-audio-diag.1** melden. Bei fehlendem Paketmotor den vollständigen Paketsatz verwenden; eine alte Kopie unter runtime wird nicht als Ersatz verwendet.

Das Klebecenter verwendet die konfigurierten FFmpeg-Werkzeuge. AUDIO-ENTHUSIAST verarbeitet genau eine gewählte Spur je Teil mit durchgehender AAC-LC-Neukodierung; erkannte GPAC/MP4Box-Teile sind dafür gesperrt. QUICK AND COPY erhält bestätigte kompatible AAC-/AC-3-Paare ohne Neukodierung.
