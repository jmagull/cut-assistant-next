# Nutzeranleitung – Cut Assistant Next 2.0

Stand: Build 77 (2.0.0.77), endgültige Release-Freigabe 27.12.2026. [Neuerungen seit Build 76](RELEASE-NOTES-2.0.0.md) · [Batch-CAN kompakt](BATCH-CAN-BUILD77.md).

Ergänzung für die unveröffentlichte Build-79-Prüffassung (Cluster A): [persönliche Prüfhinweise](PRUEFHINWEISE-BUILD79-CLUSTER-A.md). Die nachstehenden Neuerungen in Abschnitt 7 gelten ab Build 79.

## Fenstergröße und Position

CAN merkt sich für jedes größenveränderbare Fenster die zuletzt gewählte Größe und Bildschirmposition. Das gilt auch nach einem Neustart oder regulären Upgrade im selben Windows-Profil. Die Auswahl und Verwaltung von Namensskripten merken sich ihre Geometrie getrennt. Kleine Dialoge mit fester Größe behalten ihr vorgesehenes Layout. Die Rollen und Ausnahmen stehen im [Fensterkatalog](FENSTERKATALOG-2.0.md).

Ein maximiert geschlossenes Fenster öffnet wieder maximiert. Ein zuvor minimiertes Fenster öffnet im letzten normalen oder maximierten Zustand. Wenn die frühere Anzeige fehlt oder die gespeicherte Geometrie nicht mehr auf die Arbeitsfläche passt, öffnet CAN das Fenster in einer erreichbaren Position. Beim Ausblenden von Batch-CAN bleiben Größe, Position und die laufende Sitzung erhalten.

## 1. Einmalig einrichten

Starte CAN aus dem Startmenü oder direkt über `CutAssistantNext.App.exe` im vollständig entpackten Portable-Ordner. Die Kopfzeile zeigt **Cut Assistant Next · 2.0** und die Build-Nummer der laufenden Version. Setup und Portable verwenden das CAN-Profil des angemeldeten Windows-Benutzers. Die Systemvoraussetzungen und der Upgradepfad stehen in der [README](../README.md).

| Einstellung | Verwendung |
| --- | --- |
| **Einstellungen → Standardordner** | Ausgangs- und Zielvorschläge, lokale Cutlists und den Arbeitsordner für temporäre Dateien festlegen. |
| **Einstellungen → FFmpeg-Werkzeuge** | `ffmpeg.exe`, `ffprobe.exe` und GPAC/MP4Box wählen und die Funktionschecks starten. |
| **Einstellungen → OTR-CAN-Werkzeuge** | FFMS2-Indexer und den Schnittmotor prüfen. Der mitgelieferte Motor liegt in `tools/otr-can/otr_can.exe`. |
| **Einstellungen → Cutlist-Einstellungen …** | Lokale Vorgaben und die von dir genutzte Serververbindung einstellen. |
| **Einstellungen → Namensmaske …** | Klassische Namensmaske als Standard festlegen. Unter **Script-CAN – Skriptverwaltung** öffnet **Script-CAN öffnen …** den gemeinsamen Skriptkatalog. |
| **Einstellungen → Tastenkürzel …** | Belegungen prüfen, ändern oder auf Standard zurücksetzen. Konflikte werden angezeigt. Individuelle Spaltenbreiten bleiben auch nach Neustart und Abbrechen erhalten. |
| **Einstellungen → Darstellung und Schnittbearbeitung** | Ansicht, rot/grüne Schnittbearbeitung und Verhaltensoptionen einschließlich Tastaturwiederholung einstellen. |

Prüfe die Werkzeuge zuerst im Einstellungsdialog. Ein erfolgreicher Versionsaufruf und ein erfolgreicher Funktionstest geben unterschiedliche Hinweise. Ändere bei Bedarf nur den Pfad zum tatsächlich betroffenen Werkzeug. Konkrete Anforderungen stehen unter [Werkzeuge](BUILD63-WERKZEUGE.md).

## 2. Video laden und navigieren

Öffne die Aufnahme im Hauptfenster. Wiedergabe, Timeline und Frame-Lupe beziehen sich auf die geladene Datei. Die Timeline zeigt Schnittbereiche und Keyframes. Für einen groben Sprung nutze den Positionsregler oder die Sekundensteuerung. Für die präzise Grenze nutze die Einzelbild- und Keyframe-Navigation. Die Frame-Lupe zeigt benachbarte Bilder und erleichtert den Vergleich direkt an der Grenze.

Ab Build 77 kannst du den Dateinamen im hellblauen Statuskasten ganz oder teilweise mit der Maus markieren und mit **Strg+C** kopieren. Der Name ist nicht editierbar. Für die Schnitt- und Wiedergabekürzel wechsle anschließend wie bei anderen Textfeldern zurück zur Schnittbedienung.

Die drei Ansichten Standard, Power-User 1 und Power-User 2 organisieren dieselben Schnittfunktionen unterschiedlich. Wähle die Ansicht in den Darstellungseinstellungen. Power-User 1 und 2 benötigen mindestens 1.100 geräteunabhängige WPF-Einheiten tatsächlich sichtbarer Inhaltsbreite. Power-User 2 benötigt zudem Platz für die vier Schnittmarker. Wenn der Platz fehlt, zeigt CAN vorübergehend die Standardanordnung mit Verbreiterungshinweis. Sobald genug Platz verfügbar ist, erscheint die gewählte Ansicht wieder automatisch. Die Inhaltsbreite kann sich beim Ein- oder Ausblenden einer Scrollbar ändern. Die vier Schnittgrenzen-Tooltips geben die aktuelle Tastenbelegung an. In den Werkseinstellungen markiert **A** den Schnittanfang und **E** das Schnittende. **Umschalt+A** setzt den Videoanfang und **Umschalt+E** das Videoende. Textfelder haben Vorrang vor Schnittkürzeln. [Tastaturnavigation](BUILD63-TASTENKUERZEL.md)

## 3. Eine Cutlist wählen oder selbst beginnen

Unter der Timeline zeigt **Geschnitten** die geschätzte Position im späteren Film und dessen geschätzte Gesamtdauer. Innerhalb eines entfernten Bereichs bleibt die geschätzte Position konstant. Die Anzeige folgt der Wiedergabe und dem Positionsregler und berücksichtigt abgeschlossene rote oder grüne Bereiche. Die Originalposition bleibt separat sichtbar.

**Batch-CAN** steht in allen drei Ansichten neben **Namensmaske**. Das Fenster lässt sich auch ohne geladene Aufnahme unter **Werkzeuge → Batch-CAN** oder mit **Umschalt+B** öffnen. Unter **Einstellungen → Tastenkürzel** kannst du das Kürzel ändern.

CAN sucht beim Öffnen der Aufnahme und über die Schaltfläche für die Cutlist-Suche. In der gemeinsamen Liste erscheinen passende Server-Treffer und die gefundenen lokalen Dateien. Bei OTR-Aufnahmen vergleicht CAN Titel- und Folgenblock, Datum, Aufnahmebeginn, Sender und nominelle Dauer. Der Befund **Aufnahme zugeordnet** bezieht sich auf den gemeldeten Dateinamen. CAN prüft beim Herunterladen zusätzlich den Originalnamen aus der Cutlist.

Bei derselben OTR-Ausstrahlung berücksichtigt CAN die unterstützten AVI- und MP4-Fassungen. Die Trefferliste zeigt die Quelle, das Format und die alternative Fassung an. Liegt dieselbe Cutlist auf dem Server und lokal vor, erscheinen beide Treffer.

**Auch Cutlists anderer Aufnahmequalitäten anzeigen** ist ab Build 74 standardmäßig aktiviert. Die Option gilt für den Server, den Aufnahmeordner und den eingestellten Cutlist-Ordner. Deine gespeicherte Auswahl bleibt nach einem Neustart oder Upgrade erhalten. Bei ausgeschalteter Option bleiben Treffer mit gleicher Aufnahmequalität in einem anderen unterstützten Container sichtbar. Bestätige vor der Übernahme die Rückfrage zur abweichenden Fassung und prüfe die Schnittgrenzen im Film. Bei einer deutlich abweichenden Dateigröße folgt standardmäßig die separate Größenrückfrage.

Bei derselben Ausstrahlung in einer alternativen Aufnahmefassung kann CAN Cutlists zwischen **25 und 50 fps** in beide Richtungen übernehmen. Nach den bisherigen Sicherheitsrückfragen prüft CAN die tatsächlichen Bildzeiten der geladenen Datei und fragt standardmäßig, ob du die Grenzen auf dieses Bildraster umrechnen und laden möchtest. Die Schnittzeiten werden nur auf benachbarte Bildgrenzen gerundet. Bei unbelegten Grenzen oder wesentlich abweichendem Videoende bleibt die Cutlist ungeladen. Prüfe danach alle Übergänge im Film. Beim Speichern verwendet CAN Dateiname, Größe und Bildrate der geladenen Aufnahme. Die Vorlage bleibt erhalten.

Ab Build 79 A6 kannst du unter **Einstellungen → Cutlists → Cutlist laden** für **Abweichende Mediendateigröße** zwischen **Nachfragen** und **Direkt laden** wählen und unabhängig davon für **Bildratenumrechnung (25 ↔ 50 fps)** zwischen **Nachfragen** und **Automatisch umrechnen und laden**. Beide stehen zunächst auf Nachfragen. Direkt laden erfasst auch eindeutig zugeordnete alternative Aufnahmequalitäten und Containerformate. Bei automatischer Entscheidung entfällt nur die jeweilige informative Bestätigung, nicht die fachliche Prüfung. Das gilt beim direkten lokalen Laden und für lokale sowie Server-Suchergebnisse. Sind beide Automatiken aktiv, entfallen die betreffenden Rückfragen vollständig. Der Statusbereich weist auf die Größen-/Formatabweichung und die erfolgte Umrechnung hin; fachliche Warnungen bleiben bis zur nächsten erfolgreich geladenen Cutlist oder zum Medienwechsel sichtbar. Unklare oder fremde Aufnahmezuordnung, Verlustschutz und notwendige technische Entscheidungen bleiben ausdrücklich geschützt.

**CAN erspart das Suchen. Der Schnitt-Master entscheidet.** Fremde Cutlists liefern eine Schnittvorlage. CAN übernimmt ihre Zeiten ohne automatische Verschiebung oder Streckung und ermittelt passende Framegrenzen der Zielaufnahme. Prüfe und korrigiere die Übergänge besonders bei verschiedenen Aufnahmequalitäten und Bildraten. Mit **Nein** bleibt dein bisheriger Schnittstand erhalten. Ein aus der Vorlage übernommener Filmnamensvorschlag kann weiterhin einen Zusatz wie **HQ** enthalten und lässt sich frei bearbeiten. [Technische Details zur Bildratenübernahme](CUTLIST-BILDRATE-BUILD75.md)

Eigene lokale Cutlists zur identischen Aufnahme lassen sich nach der regulären Ja-/Nein-Abfrage am selben Pfad speichern. Bei einer Bestandsdatei ohne CAN-Herkunftsmarker müssen der Autor mit deinem eingestellten Autor und der Speicherort mit **Eigene Cutlists** übereinstimmen. Fremde, nicht eindeutig zuordenbare und qualitäts- oder bildratenübergreifend übernommene Vorlagen bearbeitest du als neue Datei mit **Speichern unter**.

Wenn einzelne Serverabfragen fehlschlagen, zeigt CAN die verwertbaren Treffer und einen Hinweis auf die unvollständige Suche an. [Technische Regeln zur Cutlist-Suche](CUTLIST-ZUORDNUNG-BUILD74-20261203.md)

Öffnest du über **Cutlist laden** eine lokale Datei mit unklarer oder abweichender Herkunft, kannst du sie nach ausdrücklicher Bestätigung als Vorlage verwenden. Prüfe dann die Grenzen in der aktuellen Aufnahme. Dateigröße, Bildrate, Schnittgrenzen und kurze Endfragmente werden wie bisher geprüft.

Mit **Cutlist erzeugen** speicherst du den aktuellen Schnittplan. Ein offener Anfang ist vorher abzuschließen. Die Namensmaske und der Skriptkatalog können den vorgeschlagenen Filmnamen befüllen. Der technische Dateiname der Cutlist bleibt der Originalaufnahme zugeordnet. Prüfe vor dem Speichern den Zielordner. Wenn du die Schnitte einer fremden Cutlist verändert hast, kannst du die bearbeitete Fassung mit Verweis auf den ursprünglichen Autor als eigene Arbeit speichern. Eine unveränderte Kopie bleibt der fremden Quelle zugeordnet.

CAN bestätigt erfolgreiches Laden lokaler und Server-Cutlists kurz oben im Statusbereich mit „Cutlist geladen.“ bzw. „Cutlist umgerechnet und geladen.“. Bei erfolgreichem Speichern schließt der Speicherdialog und es erscheint „Cutlist gespeichert: [Dateiname]“. Normale Erfolgsmeldungen verschwinden nach ungefähr vier Sekunden, ohne zusätzlichen OK-Klick oder Fokuswechsel. Wichtige Warnungen, fachliche Hinweise und tatsächliche Fehler bleiben erhalten; ein Erfolg verdrängt keinen neueren Fehler.

Bei einer tatsächlich verwendeten, bewertbaren fremden Server-Cutlist erscheint **Cutlist bewerten …** bei den Cutlist-Aktionen (auch in den Power-User-Ansichten). Die Bewertung ist freiwillig: Die Aktion öffnet den Editor direkt, ohne Vorauswahl auf der Skala von 0 bis 5. Erst **Absenden** übermittelt die gewählte Bewertung. Bei sicher bestätigtem Erfolg schließt der Editor selbstständig; CAN zeigt kurz „Cutlist-Bewertung gesendet.“ an. Abbrechen oder Schließen vor dem Absenden sendet nichts. Beim Film- oder Cutlist-Wechsel und beim Beenden gibt es keine Bewertungsabfrage. Das Hochladen eigener Cutlists bleibt eine separate, ausdrücklich ausgelöste Aktion. [Prüfhinweise Build 77 B7](PRUEFHINWEISE-BUILD77-B7.md)

## 4. Schnittgrenzen bearbeiten

- **Rot** markiert Bereiche, die entfernt werden. Beispiel Werbung zwischen zwei Programmteilen.
- **Grün** markiert Bereiche, die der fertige Film behalten soll. Prüfe vor dem Start die Anzahl und Dauer der Behaltebereiche.
- Beim **Schnittshuffle** mit den beiden Schaltflächen oder mit **Umschalt+←** und **Umschalt+→** zwischen Schnittgrenzen wechseln. Beide Tastenkürzel sind unter **Einstellungen → Tastenkürzel** änderbar. Fortgesetztes Wechseln führt zum benachbarten Schnitt. Einzelbildkorrekturen aktualisieren die Auswahl in Tabelle und Timeline.
- Mit **↑** oder **↓** wechselst du während der Filmsuche zwischen **1, 5, 10, 30 und 60 Sekunden**. Die Auswahl neben den Sekundenpfeilen zeigt die aktive Sprungweite. Erst ein anschließender Sekundensprung bewegt die Filmposition. Du kannst weiterhin eigene Werte im Feld eingeben. Beim regulären Beenden speichert CAN den letzten gültigen Wert.
- Bei pausierter Wiedergabe über der Videovorschau im Hauptfenster geht ein Mausrad-Rastschritt nach oben ein Bild vor und nach unten ein Bild zurück. Das Mausrad reagiert sofort. Bei sehr schnellem Drehen begrenzt CAN den Rückstand, damit die Vorschau zügig auf einen Richtungswechsel reagiert.
- Für unsichere Übergänge die **Frame-Lupe** verwenden. Mit den Keyframe-Tasten prüfen, wo MP4Box sauber ansetzen kann. Für framegenaue Schnitte stehen otr-can Light und otr-can zur Verfügung.
- Im **Spotlight-CAN** grobe Werbegrenzen visuell finden und an CAN zurückgeben. Einen offenen Entfernen-Bereich kannst du dort bis zum tatsächlichen Videoende abschließen. [Spotlight-Bedienung](SPOTLIGHT-README.md)

CAN vergleicht die Bereiche, die im fertigen Film bleiben. Ein Wechsel zwischen Rot und Grün und das exakte Zurücksetzen geänderter Grenzen gelten daher als unveränderter Schnittstand. Bei ungesicherten Schnitten oder einem offenen Schnittanfang fragt CAN vor dem Verlassen des aktuellen Schnittplans nach. Geänderte Angaben im Dialog **Cutlist erzeugen** werden beim Abbrechen gesondert behandelt.

## 5. Namen für Film und Cutlist festlegen

Im Schnittdialog kannst du den Namen aus den Eingaben neu erzeugen, per Skript auswählen oder im Ausgabefeld frei bearbeiten. Bei **Cutlist erzeugen** landet die Vorschau im Feld für den vorgeschlagenen Filmnamen. Eine Ausgabe und die Originalaufnahme liegen in getrennten Rollen. Prüfe vor dem Start, dass der Zielname auf den gewünschten Ordner verweist.

In **Schneiden mit MP4Box**, **Schneiden mit otr-can** und **Cutlist erzeugen** öffnet **Script-CAN – Skript auswählen …** den gemeinsamen Katalog. Wähle eine mitgelieferte Vorlage, vergleiche die Vorschau und klicke **Übernehmen**. Der Name bleibt danach im Benennungsdialog bearbeitbar. **Aus obigen Eingaben neu erzeugen** verwendet die klassische Namensmaske. Der [Script-CAN-Leitfaden](NAMENSMASKE-II.md) beschreibt eigene Skripte, Eingabefelder, Testdaten und Beispiele.

Nach dem bestätigten Schnittstart, Einreihen oder Speichern einer Cutlist stehen die Metadaten und der Namensvorschlag in den anderen beiden Dialogen derselben Aufnahme bereit. **Abbrechen** verwirft die Änderungen des offenen Dialogs. **Aus obigen Eingaben neu erzeugen** ersetzt den Vorschlag bewusst. Der frei bearbeitbare Vorschlag ändert den eingegebenen Serien- oder Filmtitel und den technischen Cutlist-Dateinamen nicht. Beim Laden einer anderen Aufnahme beginnt ein neuer Namensstand.

## 6. Videos schneiden und kontrollieren

Bei geeigneten Keyframe-Grenzen empfiehlt CAN **MP4Box – schnell, keyframeorientiert**. Andernfalls empfiehlt CAN je nach technischer Eignung **otr-can Light – framegenau, Ton kopieren** und **otr-can – framegenau, Ton neu kodieren** gleichberechtigt. Alle technisch verfügbaren Verfahren bleiben manuell auswählbar. Im Dialog **Cutlist erzeugen** erscheinen sie in derselben Reihenfolge unter **Vorgesehener Schnittmotor**.

### MP4Box

Für einen schnellen MP4-Schnitt einen geeigneten Satz Keyframe-Grenzen wählen. Bei mehreren Bereichen führt CAN die Segmente zusammen. Die vorhandenen Tonspuren und die Ausgabeordner in der Vorbereitung prüfen. Bei ungeeigneten Übergängen können kurze Bildblitzer auftreten. Prüfe nach dem Schnitt besonders die Werbegrenzen.

### otr-can Light

Light schneidet das Bild framegenau und übernimmt die vorhandenen komprimierten Tonpakete sämtlicher Spuren. An Schnittstellen sind kurze hörbare Übergänge möglich. Prüfe im Kontrollplayer die Übergänge, die Tonspuren und die Synchronität am Filmende.

Eine AC-3-Tonspur, die innerhalb derselben Aufnahme zwischen Stereo und Dolby Digital 5.1 wechselt, kann einen kontrollierten Abbruch auslösen. Im Praxistest mit „Bon Appetit“ brach Build 76 bei der abschließenden Audiokanalprüfung von otr-can Light ab. Reguläres otr-can hielt bei der PCM-Verarbeitung an. Der anschließende Schnitt mit MP4Box war erfolgreich. Build 77 kann bei einem eindeutigen Befund und geprüften verbleibenden Tonspuren zusätzlich die fehlerhafte Spur abwählen, auch bei nachgewiesen konstanten 50 fps. Die gemeinsame Frage **Wie möchtest Du den Film schneiden?** bietet die verfügbaren Alternativen **Fehlerhafte Tonspur abwählen** (framegenau mit otr-can Light) bzw. **Alle Tonspuren behalten** (keyframebasiert mit MP4Box) an. Die konkrete fehlerhafte Spur und verbleibende Spuren werden angezeigt. MP4Box repariert vorhandene Tonfehler nicht. Nur die ausdrückliche Auswahl startet den alternativen Schnitt mit den bisherigen Bereichen. [Prüfhinweise Build 77](PRUEFHINWEISE-BUILD77-CLUSTER-A.md) · [Build-76-Praxisnachweis](CAN-BUILD76-PRAXISNACHWEISE-20261217.md)

Falls die verlustfreie Spur-Abwahl an der strengen Paket-/Zeitstempelprüfung scheitert, kann ein Test mit einer aktuellen zusammengehörigen FFmpeg-/ffprobe-Version helfen. Siehe [Werkzeughinweis](BUILD63-WERKZEUGE.md#ergänzung-für-build-77-entwicklung-21122026). Die Sicherheitsprüfung wird nicht umgangen.

### otr-can und E-AC-3

Wenn die Grenze auf einem konkreten Bild liegen soll, otr-can wählen. CAN prüft Werkzeuge, Zeitstruktur und Audioverarbeitung und zeigt Fortschritt im Schnittfenster. Bei geeigneter Paketlage kann otr-can E-AC-3 kopieren. Bei einem bildgenauen Schnitt innerhalb eines Pakets kann CAN die verlustbehaftete E-AC-3-Neukodierung ausdrücklich anbieten. Vor Zustimmung Audioformat und mögliche Auswirkungen beachten. Bei einem Audioabbruch zeigt der Dialog die verfügbaren Möglichkeiten. **Mit otr-can Light schneiden** startet im Einzelbetrieb nach deiner Wahl mit denselben Schnittgrenzen und vorhandenen Tonpaketen. In Batch-CAN wird der Auftrag für den nächsten Start eingereiht. Vorhandene Tonfehler können hörbar bleiben. Prüfe danach Bild, Ton und Synchronität. [Schnittmotoren und Audio](CAN-2.0-FUNKTIONEN.md#mp4box-und-otr-can)

### Bildzeitfehler

**Bildzeitfehler (Build-77-Prüffassung):** CAN bricht den framegenauen Schnitt bei doppelten oder rückwärts laufenden FFMS2-Bildzeiten sicher ab. Ist ein zeitbasierter Schnitt nachgewiesenermaßen möglich, kann der Anwender **Mit MP4Box schneiden** ausdrücklich auswählen. MP4Box arbeitet keyframebasiert, repariert die Bildzeitfehler nicht und kann Schnittgrenzen verschieben. Bitte Bild, Ton, Synchronität und alle Schnittübergänge persönlich prüfen. Technische Details stehen links, Abbrechen rechts. Ist die Alternative nicht verfügbar, wird sie nicht angeboten. [Prüfhinweise](PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md).

### Arbeitsordner und Speicherplatz

Unter **Standardordner** den Arbeitsordner im Ausgabeordner, Windows-TEMP oder einen eigenen Ordner wählen. CAN prüft Zugriff und freien Speicherplatz vor der Arbeit. Arbeits- und Ziellaufwerk können getrennt sein. Die angezeigte Ordnergröße bezeichnet belegten Platz, der freie Speicher bezieht sich auf den Datenträger. Prüfe bei einer Warnung den Platz auf beiden Laufwerken und lies das Protokoll. CAN übernimmt ein Ergebnis erst über den vorgesehenen Zielvorgang. Bei einer vorhandenen Zieldatei die angebotene Entscheidung bewusst treffen.

### Kontrolle

Nach dem Schnitt den Film im Kontrollplayer öffnen. Bild, Ton und Synchronität an den Übergängen prüfen. **Schließen** (auch Esc und das Fensterschließkreuz) beendet die Prüfung ohne Änderung des persönlichen Freigabestatus. Erst **Schließen und freigeben** bestätigt ausdrücklich die persönliche Prüfung des konkreten, unveränderten Schnittergebnisses. Im Einzelschnitt schließt der zugehörige Schnittabschluss mit; der zuletzt geschnittene Film lässt sich in derselben Sitzung über **Schnittprüfung erneut öffnen** erneut prüfen. Die Anzeige unterscheidet „Schnitt fertig – persönliche Prüfung ausstehend“ von „Persönlich geprüft und freigegeben“. Bei Problemstellen zuerst das Schnittprotokoll ansehen, bei Bedarf über **In Zwischenablage** sichern und den konkreten Schnittzeitpunkt notieren.

## 7. Stapeln mit Batch-CAN

Gewünschten Schnittmotor wählen, im Benennungsdialog Ziel und Namen bestätigen und **In Batch** anklicken. Eine passende lokale Cutlist verwendet CAN direkt. Für einen nachweislich veröffentlichten, unveränderten Schnittstand ohne passende lokale Kopie kannst du in den **Cutlist-Einstellungen → Batch-CAN** den Speicherstandard einstellen: **Nachfragen** (wie bisher, Voreinstellung), **Lokal speichern** (den geschützten Speicherdialog direkt öffnen) oder **Direkt einreihen** (ohne zusätzliche lokale Kopie). Möchtest du entgegen dem Standard eine Kopie anlegen, kannst du sie zuvor bewusst über **Cutlist erzeugen** speichern. Hast du eine vorhandene Cutlist bearbeitet, ist die direkte Übergabe weiterhin nur nach ausdrücklicher Entscheidung mit Verlustwarnung möglich. Diese Änderungen bleiben dann nur in der laufenden Batch-Sitzung erhalten. Bei einem neuen eigenen Schnittstand ohne passende Datei ist lokales Speichern Pflicht. Ein abgebrochener Speichervorgang reiht keinen Auftrag ein. Der Speicherstandard erlaubt weder Überschreiben noch Hochladen oder persönliche Freigabe. [Batch-CAN im Detail](BATCH-CAN-BUILD77.md)

Das Batch-Fenster zeigt fünf Spalten: **Schneiden | Prüfen | Entscheidung erforderlich | Fehlgeschlagen | Erledigt**. Prüfe fertige Ausgaben im Kontrollplayer. **Schließen und freigeben** gibt ausschließlich den dort geprüften Auftrag frei; **Schließen** kehrt ohne persönliche Freigabe zur Batch-Übersicht zurück. Für die gemeinsame Freigabe prüfe die Filme zuerst persönlich, im Kontrollplayer oder extern. Wähle anschließend in „Prüfen“ genau diese Filme (Strg für einzelne weitere Zeilen, Umschalt für einen zusammenhängenden Bereich) und klicke **Ausgewählte Filme als persönlich geprüft freigeben (n)**. Der Zähler umfasst nur grundsätzlich freigabefähige ausgewählte Aufträge; die endgültige Identitätsprüfung erfolgt pro Ausgabe beim Klick. Auch ein einzelner Film kann so freigegeben werden. Ungültige Ausgaben bleiben ungeprüft, der Status nennt die betroffenen Pfade. Freigegebene Filme wechseln unmittelbar nach „Erledigt“; Protokoll, erneute Schnittprüfung, freiwillige Bewertung und Upload bleiben bei Auswahl einer einzelnen Zeile verfügbar. Öffnen, Wiedergabe, Auswahl oder technischer Erfolg allein bedeuten keine persönliche Freigabe.

Die fett dargestellten Statuszähler zeigen Wartend, Prüfen, Überarbeitung, Freigegeben, Cutlists bewertet, Cutlists hochgeladen, Entscheidungen, Fehler und Abgebrochen. Nullwerte bleiben neutral. Freigegebene Filme und erfolgreiche Serveraktionen sind grün, Entscheidungen orange, Fehler/Abbrüche dunkelrot; die Auswahl bleibt blau. Eine tatsächlich erfolgreiche Bewertung wird pro eindeutiger Herkunft und ein erfolgreicher Upload pro eindeutiger Cutlist-Fassung in der laufenden Batch-Sitzung einmal gezählt. Bereits nachweislich in früheren Sitzungen erfolgte Serveraktionen sind gekennzeichnet, zählen aber nicht erneut. Bei einem bestätigten erfolgreichen Versand steht auch am jeweiligen Auftrag „Cutlist bewertet“ beziehungsweise „Cutlist hochgeladen“.

Mit **Cutlist überarbeiten** öffnest du aus **Prüfen** die Originalaufnahme mit den Bereichen des Auftrags. Das funktioniert auch bei einer Cutlist, die nur in der Batch-Sitzung vorliegt. Wähle für den korrigierten Schnitt einen freien Ausgabenamen. Während der Überarbeitung bleibt der bisherige Film erhalten und seine Freigabe ist gesperrt. Scheitert ein neu eingereihter Korrekturauftrag, führt **Bisherigen Film wieder prüfen** zum ursprünglichen Auftrag zurück.

Nach einem erfolgreichen Einzelschnitt wählst du in Batch-CAN **Korrektur prüfen** oder prüfst die Ausgabe direkt im zugehörigen Schnittabschlussfenster. **Schließen und freigeben** übernimmt ausschließlich die persönlich geprüfte, weiterhin gültige Korrektur. Alternativ kannst du nach erfolgreicher Korrekturprüfung neutral schließen und **Geprüfte Korrektur übernehmen** ausdrücklich anklicken. Die bisherige Filmdatei bleibt erhalten; es gibt keine zweite Ja/Nein-Frage zur Übernahme. **Überarbeitung beenden** stellt den bisherigen Film wieder zur Prüfung. Ungesicherte Schnitte bleiben dabei im Hauptfenster und können dort gespeichert werden.

Nach Ende des Laufs bleibt der **Batch-Abschlusshinweis** im Hauptfenster sichtbar. Er nennt fertige Ergebnisse, fehlgeschlagene Aufträge und offene Entscheidungen. Ein Klick öffnet die Batch-Übersicht. **Hinweis ausblenden** bestätigt ihn. Nach der persönlichen Freigabe kann eine als eigene bekannte Cutlist per **Cutlist auf Server hochladen** ausdrücklich veröffentlicht werden. Unveränderte fremde Schnittbereiche und eigene bereits hochgeladene Fassungen erzeugen kein Upload-Angebot. Bei einer bewusst gespeicherten Korrektur von Titel, Kommentar oder anderen veröffentlichten Angaben erscheinen bei übereinstimmender Originalaufnahme und unveränderten Schnittgrenzen auch in „Erledigt“ **Cutlist geändert – Upload möglich** und die bisherige Upload-Aktion. Bei geänderten Schnittgrenzen den korrigierten Film schneiden, persönlich prüfen und freigeben. Ein erfolgreich hochgeladener korrigierter Stand erhöht den Sitzungszähler einmal; bloße Umbenennung der lokalen Datei, technische Versionsangaben und unveränderte Schnittfassungen nicht. Ältere reine Schnittbereichsnachweise bleiben geschützt; bei ausdrücklich gespeicherter, nachweislich eigener geänderter Fassung weist CAN im Uploaddialog auf den älteren Nachweis hin. Keine automatische Übertragung, keine Änderung oder Löschung bestehender Servereinträge. Fehlgeschlagene Uploads bleiben sichtbar; bei unklarer Serverantwort vor einem erneuten Versuch den Server kontrollieren.

Für eine fremde bewertbare Server-Cutlist eines erfolgreich geschnittenen Films öffnet **Cutlist bewerten …** direkt den Bewertungseditor, unabhängig von der persönlichen Freigabe. Nicht abgegebene Bewertungen und nicht ausgelöste Uploads zählen nicht als offene Aufgaben. Freigegebene Aufträge bleiben auch nach Abschluss aller freiwilligen Aktionen in „Erledigt“ bis zum Sitzungsende sichtbar. Möchtest du einen freigegebenen Auftrag bewusst ausblenden, wähle ihn und klicke **Entfernen** – ohne zusätzlichen Bestätigungsdialog; Filme und Cutlists bleiben unverändert. Die Erfolgszähler der Sitzung bleiben erhalten. Batch-CAN und CAN können ohne diese Aktionen geschlossen werden; echte offene Schnittaufträge und laufende Server-Vorgänge werden weiterhin berücksichtigt.

**Ab Build 79:** In „Erledigt“ kannst du mit Strg/Umschalt mehrere Filme auswählen und die verfügbaren eigenen Cutlist-Fassungen gemeinsam hochladen. Bestätige die Auswahl einmal; jeder Upload wird einzeln geprüft und sein Ergebnis im Statusbereich und im Protokoll festgehalten. Kein zusätzlicher OK-Klick nach Erfolg. **Erledigte entfernen** blendet bei ruhendem Batch alle freigegebenen erledigten Einträge auf einmal aus, ohne Dateien zu löschen oder die Zähler zurückzusetzen. Offene Aufträge bleiben stehen. Mit **In den Hintergrund** blendest du das Batch-Fenster aus; auch ein laufender Schnitt läuft weiter. Über **Batch-CAN** im Hauptfenster öffnest du dieselbe Sitzung jederzeit wieder. Das Beenden von CAN selbst bleibt geschützt. Während des Batch-Laufs siehst du im Hauptfenster nur den statischen Batch-Warnhinweis **BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!**. Alle laufenden Auftrags- und Fortschrittsdetails findest du im Batch-Fenster. Nach Ende des Laufs erscheint der bisherige Abschlusshinweis. Separate Cutlist-Statushinweise bleiben erhalten.

Bei einem Tonfehler mit otr-can oder otr-can Light zeigt das aktive Batch-Fenster dieselbe Entscheidungshilfe wie der Einzelschnitt, mit Filmname, verwendetem Schnittverfahren und erkanntem Befund. Über **Audio-Entscheidung öffnen** kannst du sie erneut aufrufen. Unter den Schnittoptionen steht **Technische Details** links und **Abbrechen** rechts. Abbrechen lässt den Auftrag zur späteren Entscheidung stehen; die technischen Details zeigen das vollständige Protokoll. Bei otr-can Light stehen je nach Befund **Fehlerhafte Tonspur abwählen** (framegenau mit otr-can Light) und **Alle Tonspuren behalten** (keyframebasiert mit MP4Box) zur Auswahl. **Fehlerhafte Tonspur:** und **Verbleibende Tonspur(en):** benennen die betroffenen Spuren. MP4Box repariert vorhandene Tonfehler nicht. Bei otr-can können je nach Befund weitere geprüfte Möglichkeiten angeboten werden, etwa E-AC-3-Neukodierung oder die experimentelle AAC-Zeitlückenreparatur. Weitere Aufträge laufen unabhängig weiter. Ein gewählter Folgeversuch wartet auf den nächsten Batch-Start und übernimmt dann die gespeicherten Werkzeugpfade.

Bei einem sehr kurzen letzten Behaltebereich kann MP4Box unter Umständen kein nutzbares Bild liefern. Verwende dann die Endbereichsprüfung im MP4Box-Einzelschnitt oder korrigiere die Schnittgrenzen und reihe neu ein. Prüfe nach einem Wechsel zu MP4Box Bild, Ton, Synchronität und Übergänge.

Bei einem qualifizierten Bildzeitfehler zeigt CAN **Entscheidung erforderlich** nur für den betroffenen Auftrag; **Bildzeit-Entscheidung öffnen** ruft den gemeinsamen Dialog erneut auf. Erst die ausdrückliche MP4Box-Auswahl reiht ihn für den nächsten Start ein. Die verlustfreie AVI-Vorbereitung erfordert zuvor eine eigene Zustimmung. Weitere Batch-Aufträge bleiben unabhängig. Normales Schließen und technischer Abschluss sind keine persönliche Freigabe.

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

Die persönliche Funktionsabnahme von Build 77 ist abgeschlossen. Die [Abnahme- und Prüfnachweise](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md) unterscheiden persönliche Bestätigungen und technische Prüfungen. Die endgültige Paketabnahme erfolgt erst nach gesonderter Freigabe; ältere [Windows-11-Abnahme](WINDOWS-11-ABNAHME-2.0.md) und [Gegenprüfung](WINDOWS-11-GEGENPRUEFUNG-2.0.md) bleiben als historische Nachweise erhalten.

## Danksagung

Michael Picht (mipi) und den Mitwirkenden an otr und otr-utils wird für die technische Grundlage von otr-can und otr-can Light gedankt. Martin wird für die Idee der visuellen Werbesuche und die ursprüngliche AutoIt-Implementierung gedankt. [Herkunft und Danksagung](DANKSAGUNG.md)
