# Nutzeranleitung – Cut Assistant Next 2.0

## Fenstergröße und Position

CAN merkt sich für jedes größenveränderbare Fenster die zuletzt gewählte Größe und Bildschirmposition. Das gilt auch nach einem Neustart oder regulären Upgrade im selben Windows-Profil. Die Auswahl und Verwaltung von Namensskripten merken sich ihre Geometrie getrennt. Kleine Dialoge mit fester Größe behalten ihr vorgesehenes Layout. Die Rollen und Ausnahmen stehen im [Fensterkatalog](FENSTERKATALOG-2.0.md).

Ein maximiert geschlossenes Fenster öffnet wieder maximiert. Ein zuvor minimiertes Fenster öffnet im letzten normalen oder maximierten Zustand. Wenn die frühere Anzeige fehlt oder die gespeicherte Geometrie nicht mehr auf die Arbeitsfläche passt, öffnet CAN das Fenster in einer erreichbaren Position. Beim Ausblenden von Batch-CAN bleiben Größe, Position und die laufende Sitzung erhalten.

## 1. Einmalig einrichten

Starte CAN aus dem Startmenü oder direkt über `CutAssistantNext.App.exe` im vollständig entpackten Portable-Ordner. Das Hauptfenster zeigt **Cut Assistant Next · 2.0**. Setup und Portable verwenden das CAN-Profil des angemeldeten Windows-Benutzers. Die Systemvoraussetzungen und der Upgradepfad stehen in der [README](../README.md).

| Einstellung | Verwendung |
| --- | --- |
| **Einstellungen → Standardordner** | Ausgangs- und Zielvorschläge, lokale Cutlists und den Arbeitsordner für temporäre Dateien festlegen. |
| **Einstellungen → FFmpeg-Werkzeuge** | `ffmpeg.exe`, `ffprobe.exe` und GPAC/MP4Box wählen und die Funktionschecks starten. |
| **Einstellungen → OTR-CAN-Werkzeuge** | FFMS2-Indexer und den Schnittmotor prüfen. Der mitgelieferte Motor liegt in `tools/otr-can/otr_can.exe`. |
| **Einstellungen → Cutlist-Einstellungen …** | Lokale Vorgaben und die von dir genutzte Serververbindung einstellen. |
| **Einstellungen → Namensmaske …** | Klassische Namensmaske als Standard festlegen. Unter **Script-CAN – Skriptverwaltung** öffnet **Script-CAN öffnen …** den gemeinsamen Skriptkatalog. |
| **Einstellungen → Tastenkürzel …** | Belegungen prüfen, ändern oder auf Standard zurücksetzen. Konflikte werden angezeigt. |
| **Einstellungen → Darstellung und Schnittbearbeitung** | Ansicht, rot/grüne Schnittbearbeitung und Verhaltensoptionen einschließlich Tastaturwiederholung einstellen. |

Prüfe die Werkzeuge zuerst im Einstellungsdialog. Ein erfolgreicher Versionsaufruf und ein erfolgreicher Funktionstest geben unterschiedliche Hinweise. Ändere bei Bedarf nur den Pfad zum tatsächlich betroffenen Werkzeug. Konkrete Anforderungen stehen unter [Werkzeuge](BUILD63-WERKZEUGE.md).

## 2. Video laden und navigieren

Öffne die Aufnahme im Hauptfenster. Wiedergabe, Timeline und Frame-Lupe beziehen sich auf die geladene Datei. Die Timeline zeigt Schnittbereiche und Keyframes. Für einen groben Sprung nutze den Positionsregler oder die Sekundensteuerung. Für die präzise Grenze nutze die Einzelbild- und Keyframe-Navigation. Die Frame-Lupe zeigt benachbarte Bilder und erleichtert den Vergleich direkt an der Grenze.

Die drei Ansichten Standard, Power-User 1 und Power-User 2 organisieren dieselben Schnittfunktionen unterschiedlich. Wähle die Ansicht in den Darstellungseinstellungen. Power-User 1 und 2 benötigen mindestens 1.100 geräteunabhängige WPF-Einheiten tatsächlich sichtbarer Inhaltsbreite. Power-User 2 benötigt zudem Platz für die vier Schnittmarker. Wenn der Platz fehlt, zeigt CAN vorübergehend die Standardanordnung mit Verbreiterungshinweis. Sobald genug Platz verfügbar ist, erscheint die gewählte Ansicht wieder automatisch. Die Inhaltsbreite kann sich beim Ein- oder Ausblenden einer Scrollbar ändern. Die vier Schnittgrenzen-Tooltips geben die aktuelle Tastenbelegung an. In den Werkseinstellungen markiert **A** den Schnittanfang und **E** das Schnittende. **Umschalt+A** setzt den Videoanfang und **Umschalt+E** das Videoende. Textfelder haben Vorrang vor Schnittkürzeln. [Tastaturnavigation](BUILD63-TASTENKUERZEL.md)

## 3. Eine Cutlist wählen oder selbst beginnen

CAN sucht beim Öffnen der Aufnahme und über die Schaltfläche für die Cutlist-Suche. In der gemeinsamen Liste erscheinen passende Server-Treffer und die gefundenen lokalen Dateien. Bei OTR-Aufnahmen vergleicht CAN Titel- und Folgenblock, Datum, Aufnahmebeginn, Sender und nominelle Dauer. Der Befund **Aufnahme zugeordnet** bezieht sich auf den gemeldeten Dateinamen. CAN prüft beim Herunterladen zusätzlich den Originalnamen aus der Cutlist.

Mit **Auch Cutlists anderer Aufnahmequalitäten anzeigen** in den Cutlist-Einstellungen erhältst du gekennzeichnete Alternativen derselben Ausstrahlung. Bestätige die Rückfrage und prüfe die Schnittgrenzen im Film. Andere Aufnahmequalitäten können abweichende Bildraten oder Schnittgrenzen haben.

Öffnest du über **Cutlist laden** eine lokale Datei mit unklarer oder abweichender Herkunft, kannst du sie nach ausdrücklicher Bestätigung als Vorlage verwenden. Prüfe dann die Grenzen in der aktuellen Aufnahme. Dateigröße, Bildrate, Schnittgrenzen und kurze Endfragmente werden wie bisher geprüft.

Mit **Cutlist erzeugen** speicherst du einen eigenen Schnittplan. Ein offener Anfang ist vorher abzuschließen. Die Namensmaske und der Skriptkatalog können den vorgeschlagenen Filmnamen befüllen. Der technische Dateiname der Cutlist bleibt der Originalaufnahme zugeordnet. Prüfe vor dem Speichern den Zielordner, insbesondere wenn bereits eine gleichnamige Cutlist existiert.

Bei einer tatsächlich verwendeten fremden Server-Cutlist bietet CAN **Bewerten** an. Die Skala reicht von 0 bis 5. **Absenden**, **Überspringen** und **Abbrechen** haben eigene Wirkungen. Das Hochladen einer eigenen Cutlist wird im entsprechenden Cutlist-Ablauf ausdrücklich ausgelöst. [Details zur Bewertung](CUTLIST-BEWERTUNG-BUILD55.md)

## 4. Schnittgrenzen bearbeiten

- **Rot** markiert Bereiche, die entfernt werden. Beispiel Werbung zwischen zwei Programmteilen.
- **Grün** markiert Bereiche, die der fertige Film behalten soll. Prüfe vor dem Start die Anzahl und Dauer der Behaltebereiche.
- Beim **Schnittshuffle** den Schnitt auswählen und zwischen Anfang und Ende wechseln. Fortgesetztes Wechseln führt zum benachbarten Schnitt. Einzelbildkorrekturen aktualisieren die Auswahl in Tabelle und Timeline.
- Für unsichere Übergänge die **Frame-Lupe** verwenden. Mit den Keyframe-Tasten prüfen, wo MP4Box sauber ansetzen kann. Der framegenaue Weg steht über otr-can bereit.
- Im **Spotlight-CAN** grobe Werbegrenzen visuell finden und an CAN zurückgeben. Einen offenen Entfernen-Bereich kannst du dort bis zum tatsächlichen Videoende abschließen. [Spotlight-Bedienung](SPOTLIGHT-README.md)

## 5. Namen für Film und Cutlist festlegen

Im Schnittdialog kannst du den Namen aus den Eingaben neu erzeugen, per Skript auswählen oder im Ausgabefeld frei bearbeiten. Bei **Cutlist erzeugen** landet die Vorschau im Feld für den vorgeschlagenen Filmnamen. Eine Ausgabe und die Originalaufnahme liegen in getrennten Rollen. Prüfe vor dem Start, dass der Zielname auf den gewünschten Ordner verweist.

In **Schneiden mit MP4Box**, **Schneiden mit otr-can** und **Cutlist erzeugen** öffnet **Script-CAN – Skript auswählen …** den gemeinsamen Katalog. Wähle eine mitgelieferte Vorlage, vergleiche die Vorschau und klicke **Übernehmen**. Der Name bleibt danach im Benennungsdialog bearbeitbar. **Aus obigen Eingaben neu erzeugen** verwendet die klassische Namensmaske. Der [Script-CAN-Leitfaden](NAMENSMASKE-II.md) beschreibt eigene Skripte, Eingabefelder, Testdaten und Beispiele.

Nach dem bestätigten Schnittstart, Einreihen oder Speichern einer Cutlist stehen die Metadaten und der Namensvorschlag in den anderen beiden Dialogen derselben Aufnahme bereit. **Abbrechen** verwirft die Änderungen des offenen Dialogs. **Aus obigen Eingaben neu erzeugen** ersetzt den Vorschlag bewusst. Der frei bearbeitbare Vorschlag ändert den eingegebenen Serien- oder Filmtitel und den technischen Cutlist-Dateinamen nicht. Beim Laden einer anderen Aufnahme beginnt ein neuer Namensstand.

## 6. Videos schneiden und kontrollieren

### MP4Box

Für einen schnellen MP4-Schnitt einen geeigneten Satz Keyframe-Grenzen wählen. Bei mehreren Bereichen führt CAN die Segmente zusammen. Die vorhandenen Tonspuren und die Ausgabeordner in der Vorbereitung prüfen. Bei ungeeigneten Übergängen können kurze Bildblitzer auftreten. Prüfe nach dem Schnitt besonders die Werbegrenzen.

### otr-can und E-AC-3

Wenn die Grenze auf einem konkreten Bild liegen soll, otr-can wählen. CAN prüft Werkzeuge, Zeitstruktur und Audioverarbeitung und zeigt Fortschritt im Schnittfenster. Bei geeigneter Paketlage kann otr-can E-AC-3 kopieren. Bei einem bildgenauen Schnitt innerhalb eines Pakets kann CAN die verlustbehaftete E-AC-3-Neukodierung ausdrücklich anbieten. Vor Zustimmung Audioformat und mögliche Auswirkungen beachten. Bei AAC-Lücken oder nicht verarbeitbaren Spuren stehen nur die vom Dialog für den konkreten Befund angebotenen Entscheidungen bereit. [Schnittmotoren und Audio](CAN-2.0-FUNKTIONEN.md#mp4box-und-otr-can)

### Arbeitsordner und Speicherplatz

Unter **Standardordner** den Arbeitsordner im Ausgabeordner, Windows-TEMP oder einen eigenen Ordner wählen. CAN prüft Zugriff und freien Speicherplatz vor der Arbeit. Arbeits- und Ziellaufwerk können getrennt sein. Die angezeigte Ordnergröße bezeichnet belegten Platz, der freie Speicher bezieht sich auf den Datenträger. Prüfe bei einer Warnung den Platz auf beiden Laufwerken und lies das Protokoll. CAN übernimmt ein Ergebnis erst über den vorgesehenen Zielvorgang. Bei einer vorhandenen Zieldatei die angebotene Entscheidung bewusst treffen.

### Kontrolle

Nach dem Schnitt den Film im Kontrollplayer öffnen. Bild, Ton und Synchronität an den Übergängen prüfen. Der zuletzt geschnittene Film lässt sich in derselben Sitzung erneut prüfen. Bei Problemstellen zuerst das Schnittprotokoll ansehen, bei Bedarf über **In Zwischenablage** sichern und den konkreten Schnittzeitpunkt notieren.

## 7. Stapeln mit Batch-CAN

Gespeicherte Cutlist und gewünschten Schnittmotor wählen. Im Benennungsdialog Ziel und Namen bestätigen und **In Batch** anklicken. Das Batch-Fenster zeigt Fortschritt, zu entscheidende Situationen, Fehler und fertige Aufträge. Bei einer Entscheidung bearbeitet CAN nach Möglichkeit die nächsten geeigneten Aufträge weiter. Fertige Ausgaben im Kontrollplayer prüfen und manuell freigeben. Der bei der Einreihung bestätigte Ausgabename bleibt beim Auftrag. Die Warteschlange gilt für die laufende Sitzung. [Batch-CAN im Detail](BUILD63-BATCH-CAN-WPF.md)

Nach Ende des Laufs bleibt der **Batch-Abschlusshinweis** im Hauptfenster sichtbar. Er nennt fertige Ergebnisse, fehlgeschlagene Aufträge und offene Entscheidungen. Ein Klick öffnet die Batch-Übersicht. **Hinweis ausblenden** bestätigt ihn. Nach **Als geprüft freigeben** kann eine als eigene bekannte Cutlist per **Cutlist auf Server hochladen** ausdrücklich veröffentlicht werden. **Ohne Upload fortfahren** schließt den Cutlist-Schritt ohne Upload ab. Fehlgeschlagene Uploads bleiben sichtbar und können erneut versucht werden.

Für eine fremde bewertbare Server-Cutlist führt **Über Cutlist-Bewertung entscheiden** zur Bewertung oder zum bewussten Überspringen. Sobald keine Aufgabe mehr offen ist, verschwindet der Film aus **Prüfen**. Seine Freigabe zählt in der laufenden Sitzung weiter.

Bei nachgewiesener AAC-Zeitlücke bietet **Entscheidung erforderlich** die experimentelle Reparatur an. Sie benötigt eine ausdrückliche Bestätigung und einen neuen Batch-Start. Nach dem Schnitt prüfst und bestätigst du das Ergebnis wie jeden anderen Film. Ein neuer Batch-Start liest die gespeicherten Werkzeugpfade auch für wartende Wiederholungsaufträge ein. Im Protokoll stehen die verwendeten Werkzeuge. Unter **Einstellungen → Schnittanwendung → MP4Box-Funktion prüfen** kannst du Pfad, Version und Teststatus prüfen.

## 8. Filmteile im Klebecenter verbinden

Im **Klebecenter** zwei bereits geschnittene MP4-Teile auswählen. CAN zeigt die vorgesehenen Ziel- und Verfahrensoptionen. **QUICK AND COPY** eignet sich für kompatible Streams. **AUDIO-ENTHUSIAST** bietet bei geeigneten Eingaben eine alternative Behandlung des Tons. Ausgabefilm und Ton am Übergang prüfen. [Klebecenter](KLEBECENTER-20261027.md)

## 9. Protokolle und Fehler

| Beobachtung | Vorgehen |
| --- | --- |
| Werkzeugprüfung schlägt fehl | Den Pfad in den passenden Werkzeugeinstellungen prüfen, Version und Funktion erneut ausführen und den konkreten Fehler lesen. |
| Ausgabeordner oder Temp nicht erreichbar | Unter **Standardordner** den gewählten Ordner und den Schreibzugriff des Benutzers prüfen. |
| Audioentscheidung oder Abbruch | Das Schnittprotokoll und die angebotenen Entscheidungen prüfen. Die kontrollierte Prüfung einer Testdatei trennt Medienprobleme von Pfad- oder Freiplatzproblemen. |
| Skriptvorschau meldet einen Fehler | Zeile und Spalte lesen, Testdaten kontrollieren und erneut **Skript testen**. Die klassische Namensmaske bleibt nutzbar. |
| Beschädigte Skripteinstellung | Katalogmeldung beachten. Mitgelieferte Vorlagen sind weiterhin auswählbar. Die betroffene Benutzerskriptdatei vor Änderungen separat sichern. |

Für die persönliche 2.0-Prüfung stehen die [Windows-11-Abnahme](WINDOWS-11-ABNAHME-2.0.md) und die [Gegenprüfung](WINDOWS-11-GEGENPRUEFUNG-2.0.md) bereit.
