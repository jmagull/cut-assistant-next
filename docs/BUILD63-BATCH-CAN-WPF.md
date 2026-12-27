# Cut Assistant Next – Batch-CAN für Windows 11

**Historischer Nachweis zu Build 63 und frühen 2.0-Ständen.** Für Build 77 gilt ausschließlich die aktuelle [Batch-CAN-Anleitung](BATCH-CAN-BUILD77.md), insbesondere für die fünf Spalten, persönliche Freigabe, freiwillige Bewertung/Upload und Speicherstandard. Die nachfolgenden historischen Abläufe sind keine aktuellen Bedienanweisungen.

Lokale Prüffassung **1.0.3.63** im Entwicklungszweig `codex/build63-next`. Die veröffentlichte Version 1.0.3 Build 62 und ihre Pakete bleiben unverändert. Die dynamischen Shortcut-Tooltips wurden am 21.11.2026 bereits persönlich abgenommen.

[Technischer Abschluss und Portable-Paketprüfung](BUILD63-ABSCHLUSS-UND-PAKETPRUEFUNG.md) · [Merkliste für CAN 2.0](CAN-2.0-MERKLISTE.md)

## Benutzung

1. Film und Schnittbereiche in CAN vorbereiten, MP4Box oder otr-can wählen und **In Batch** drücken. CAN verwendet eine passende lokale Cutlist direkt. Ist der Schnittstand nachweislich veröffentlicht, fragt CAN bei fehlender lokaler Datei nach einer optionalen Kopie. Wurden die Bereiche einer vorhandenen Cutlist geändert, erlaubt CAN nach einer Verlustwarnung auch die direkte Übergabe für die laufende Sitzung. Neue eigene Schnittbereiche müssen zuerst lokal gesichert werden. Ein abgebrochener Speichervorgang oder eine offene Schnittmarke verhindert das Einreihen. **Batch starten** startet die aufgenommenen Aufträge.
2. Weitere Filme auf dieselbe Weise vorbereiten. Im Menü **Werkzeuge → Batch-CAN**, direkt nach Spotlight-CAN, lässt sich die Warteschlange jederzeit wieder öffnen.
3. Mit **Batch starten** werden die wartenden Aufträge der Reihe nach geschnitten. Der rote Hinweis **BATCH LÄUFT – BITTE CAN NICHT BEENDEN!** zeigt in beiden Fenstern den aktuellen Auftrag, den Film, den Motor und die Arbeitsphase. Ein Prozentwert erscheint bei gemessenem Fortschritt des Arbeitsschritts. Andernfalls zeigt der Balken eine laufende Aktivität. **Batch abbrechen** beendet den laufenden Auftrag kontrolliert. Die noch übrigen Aufträge bleiben als **Nicht gestartet** erhalten und können später gestartet werden.
4. Den gewünschten Auftrag auswählen, um Quelle, Ziel, Arbeitsordner, Status und Protokoll einzusehen. Aufeinanderfolgende gleiche Fortschrittsmeldungen erscheinen einmal mit dem letzten Messwert, sofern vorhanden. Diagnosen und Fehler erscheinen vollständig. **Protokoll kopieren** übernimmt den angezeigten Text in die Zwischenablage.

| Spalte | Was dort landet |
| --- | --- |
| **Schneiden** | Wartende und laufende Aufträge mit Motor, Ziel und Status. Soweit ein Motor einen gemessenen Fortschritt liefert, steht der Prozentwert für den aktuellen Arbeitsschritt. |
| **Prüfen** | Technisch fertige Filme mit dem Status **Schnitt fertig – persönliche Prüfung ausstehend**. **Schnittprüfung öffnen** startet den CAN-Kontrollplayer. **Als geprüft freigeben** bestätigt die persönliche Prüfung. In 2.0 bleibt der freigegebene Eintrag mit einer als eigene erkannten Cutlist für den optionalen Upload in der Übersicht. Die Filmdatei bleibt erhalten. |
| **Entscheidung erforderlich** | Belegtes Ziel, bestätigungspflichtige Vorbereitung oder Audiofehler mit einer konkret verfügbaren Alternative. Die Diagnose und die möglichen Schritte stehen beim Auftrag. Der Batch fährt mit den übrigen Aufträgen fort. |
| **Fehlgeschlagen** | Technische Probleme mit der Fehlermeldung und dem Protokoll. Ein bewusst beendeter Auftrag trägt hier den eigenen Status **Vom Anwender abgebrochen**. |

**Erneut einreihen** setzt nach einer Korrektur denselben vorbereiteten Auftrag ans Ende der Warteschlange. Bei einem belegten Ziel kann **Anderes Ziel …** einen freien MP4-Dateinamen übernehmen. Ein belegtes Ziel wird in dieser Prüffassung nie überschrieben. Nach einer Änderung von Film, Schnittbereichen, Motor oder Werkzeugpfaden wird ein neuer Auftrag über den normalen Schnittdialog vorbereitet.

AAC-Reparatur, bestätigungspflichtiges Umverpacken oder Konvertieren, MP4Box-Ausweichschnitt und die notwendige Prüfung eines sehr kurzen MP4Box-Endbereichs erfolgen im Einzelschnitt mit den dortigen Bestätigungen. Wenn ein Film eine bestätigungspflichtige Video- oder Tonvorbereitung benötigt, zeigt Batch-CAN **Nicht für den Batch-Betrieb geeignet** und verweist auf den normalen CAN-Einzelschnitt. Der nächste Auftrag läuft automatisch weiter.

Das Schließen des Batch-Fensters blendet es aus. Aufträge, Protokolle und Lauf bleiben in derselben CAN-Sitzung erhalten. Bei offenen Aufträgen bietet das Beenden von CAN **Nein, CAN geöffnet lassen** oder **Ja, Batch beenden und CAN schließen** an. Nach Zustimmung wartet CAN auf den kontrollierten Abbruch des laufenden Schnitts. Nach dem Schließen von CAN, einem Absturz oder einem Stromausfall beginnt die nächste Sitzung mit leerer Batch-Liste. Gespeicherte Cutlists können wieder geöffnet und daraus neue Aufträge vorbereitet werden. Vollständig übernommene Filme behalten ihre Zieldatei. Nach einem ungeplanten Abbruch kann ein unterbrochener Schnitt Arbeitsdateien zurücklassen. Eine unfertige Ausgabe wird beim Neustart weder wiederaufgenommen noch als fertig eingestuft. Fensterposition und Größe werden beim Ausblenden gespeichert und beim nächsten Start für die verfügbare Monitorfläche geprüft.

## Abschlusshinweis und Upload in Cut Assistant Next 2.0

Nach dem Lauf bleibt der Batch-Hinweis im Hauptfenster sichtbar. Er nennt die prüfbereiten Ergebnisse, fehlgeschlagene Aufträge, offene Entscheidungen und gegebenenfalls abgebrochene oder nicht gestartete Aufträge. Ein Klick öffnet die Übersicht. **Hinweis ausblenden** bestätigt den Hinweis. Der nächste Lauf ersetzt ihn durch den roten Fortschrittshinweis.

Nach der persönlichen Freigabe kannst du eine in CAN als eigene gespeicherte Cutlist über **Cutlist auf Server hochladen** für den persönlichen Cutlist-Server bestätigen. **Ohne Upload fortfahren** verschiebt diese Entscheidung. Wähle zum Nachholen den freigegebenen Auftrag. Bei einem Uploadfehler bleibt der Film freigegeben und der Upload kann erneut ausgeführt werden. Ein bestätigter Erfolg wird im Benutzerprofil für die bekannte Cutlist-Fassung vermerkt. Fremde Cutlists behalten ihren bestehenden Bewertungsablauf.

Die Zuordnung zum Upload wird beim Einreihen an die geprüfte Cutlist-Fassung gebunden. Speichere für einen Prüfauftrag deine ältere eigene Cutlist einmal mit der aktuellen Fassung in CAN. Eine lokale Datei allein gilt noch nicht als Herkunftsnachweis.

## Technische Umsetzung

`BatchCutlistRequirement` liest die vorhandene oder neu gespeicherte Cutlist und gleicht Quellname, eine vorhandene Dateigröße und die Behaltebereiche ab. Speichern nutzt den vorhandenen Cutlist-Dialog und den sicheren Schreibvorgang mit ausdrücklicher Bestätigung beim Überschreiben. Der Cutlist-Lese- und Schreibvorgang erhält exakt als .NET-Ticks darstellbare Sekundenwerte. Ein abgebrochener oder fehlerhafter Speichervorgang reiht keinen Auftrag ein. `CutRequestFactory` übernimmt die aufgelösten Behaltebereiche in einen unveränderlichen `CutRequest`. Der Auftrag hält Schnittmodell, Motor, Arbeitsordner, Quell- und Zielfilm und Werkzeugkonfiguration fest. Der Cutlist-Pfad dient danach der Anzeige im Protokoll. Die Ausführung benötigt den lesbaren Quellfilm.

`SerialBatchCutQueue` nutzt weiterhin `ICutEngine` und die vorhandenen Schnittmotoren, TEMP-Prüfungen und sicheren Dateiübernahmen. Sie liefert für jede Aufgabe genau ein Ergebnis. Das Fenster verschiebt die Zeile anhand dieses Ergebnisses und hält Protokoll und Kontrollpunkte beim selben Auftrag. Die bestehende Audioprüfung in otr-can bewertet die Alternativen. Der Batch übernimmt die Diagnose und die verfügbaren Optionen und lässt vor dem nächsten Auftrag die Vorbereitungsdateien wieder bereinigen. Seit Build 74 gehört otr-can Light bei geeigneter Quelle und verfügbaren Werkzeugen zu den Alternativen. Die ausdrückliche Auswahl setzt für den nächsten Start den Motor auf Light. Cutlist, Schnittbereiche, Ziel und bisheriges Protokoll bleiben dem Auftrag zugeordnet.

Die lokale App liegt unter `src/CutAssistantNext.App/bin/Release/net10.0-windows/CutAssistantNext.App.exe`. Der aus Build 62 übernommene otr-can-Motor im lokalen Programmordner ist bytegleich. FFmpeg, ffprobe, FFMS2 und MP4Box werden wie beim bisherigen CAN-Schnitt über die vorhandene Installation oder die Einstellungen gefunden.

## Prüfergebnisse

- Release-Build von CAN und Batch-Prototyp mit **0 Fehlern und 0 Warnungen**.
- Core **200/200**, Cutlists **80/80**, Media **421/421** mit nativer MP4Box-Matrix und App **1.601/1.605**. Insgesamt **2.302/2.306**, keine übersprungenen Tests. Die vier übrigen App-Tests betreffen Windows-Dateiberechtigungen. Der TRX-Abgleich mit `.build/test-results/Build62-Baseline-ACL.trx` ergibt dieselben vier Fehlversuche. Für Build 62 waren diese Fälle außerhalb der Sandbox unter Windows 11 erfolgreich.
- Die Prüfungen decken die Speichervoraussetzung in beiden Schnittmodi, Abbruch und Fehler beim Speichern, Schutz einer vorhandenen Cutlist, Entfernen der Cutlist nach dem Einreihen, eindeutige Spaltenzuordnung, Weiterlauf nach einer Entscheidung oder einem Fehler, Fortschritt im Hauptfenster, Abbruch und Fenstergeometrie ab. Schnittprüfung und ausdrücklich bestätigte Freigabe werden separat geprüft.
- Der native Versuch mit den vorhandenen Motoren lieferte **MP4Box erfolgreich → otr-can erfolgreich** und mit fehlender Quelle **technisch fehlgeschlagen → otr-can erfolgreich**. Alle drei Ausgaben waren per ffprobe prüfbar. Die Eingabe blieb unverändert und alle Auftragsverzeichnisse wurden bereinigt. Die AAC-Entscheidung wurde mit einem diagnostizierten Testangebot geprüft.

Die lokalen TRX-Berichte stehen in `.build/batch-refine-results-final`, die Schnittprotokolle in `.build/batch-refine-native-final`. Die drei archivierten Build-62-Produktpakete und der übernommene otr-can-Motor wurden anhand ihrer SHA-256-Prüfsummen bestätigt.

## Persönliche Windows-11-Prüfung

Der vorherige Stand wurde mit **Geister der Weihnacht – Königin des Winters** (MP4Box) und **Ghosts 2x09** (otr-can) erfolgreich geschnitten. Beide Ausgaben gelangten in die Spalte **Prüfen**. Kontrollplayer und getrennte Freigabe wurden erfolgreich bedient. **Ein Kronprinz zu Weihnachten** erforderte als AVI eine Entscheidung. Die Warteschlange verarbeitete die weiteren Aufträge.

Im anschließenden Neun-Aufträge-Batch auf Commit `4c37499` schnitt CAN acht Filme mit MP4Box und otr-can erfolgreich. Alle acht wurden persönlich geprüft und freigegeben. Ein otr-can-Auftrag mit E-AC-3-Befund ging in **Entscheidung erforderlich**. Die übrigen Aufträge liefen weiter. Beim bereits belegten Ziel für **Doc S02E22 – Leben, Tod und Liebe** blieb die MP4Box-Ausgabe erhalten. **Anderes Ziel …** und erneutes Einreihen wurden bestätigt. Der zusätzliche otr-can-Schnitt mit neuem Ziel war bei der Übergabe gestartet.

Die vier Spalten, die Cutlist-Speicherpflicht und die unveränderte Wiederverwendung, der Bewertungsdialog für fremde Cutlists, der protokollierte Cutlist-Pfad und die rote Laufanzeige sind persönlich bestätigt. Die Beendigungswarnung wurde sichtbar geprüft. Die vollständige Liste der noch offenen persönlichen Prüfungen steht im Abschlussbericht. Die folgenden Schritte dokumentieren den vollständigen Bedienablauf.

1. Einen Film ohne passende Cutlist vorbereiten. **In Batch** wählen, den Speicherdialog abbrechen und die leere Warteschlange prüfen. Erneut versuchen und speichern. Dieselben Bereiche mit einem neuen Ausgabeziel einreihen. CAN verwendet die Cutlist ohne Rückfrage. Nach dem Ändern einer Grenze **Speichern unter …** mit eigenem Namen prüfen.
2. Zwei Aufträge starten. Das Batch-Fenster am X schließen, den roten Hinweis im Hauptfenster prüfen und Batch-CAN wieder öffnen. CAN beenden und **Nein, CAN geöffnet lassen** wählen. Der laufende Batch bleibt erhalten. Bei einem separaten Versuch nach **Ja, Batch beenden und CAN schließen** neu starten. Die Cutlists und abgeschlossenen Ausgaben bleiben verfügbar, die Liste beginnt leer.
3. Einen fertig geschnittenen Film auswählen und **Schnittprüfung öffnen**. Die Ausgabe im Kontrollplayer prüfen, ihn schließen und anschließend die separate Freigabe bestätigen. Vor der Bestätigung bleibt der Film in **Prüfen**.
4. Eine AVI-Datei mit erforderlicher Vorbereitung und danach einen regulären Auftrag einreihen. Die AVI erscheint in **Entscheidung erforderlich** mit dem Hinweis zum Einzelschnitt. Der reguläre Auftrag wird weiterverarbeitet.
5. Batch-CAN verschieben und seine Größe ändern. Ausblenden, die Sitzung beenden und erneut starten. Die wiederhergestellte Position und Größe auf der eigenen Monitorkonfiguration prüfen, bei Bedarf auch nach Entfernen eines Monitors.
