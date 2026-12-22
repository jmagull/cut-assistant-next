# CAN 2.0 – Build 77 – Cluster B: Weniger Klicks, mehr Bedienkomfort

**Stand: 19.12.2026 · Bestandsaufnahme und Vorschlag zur gemeinsamen Abstimmung**

Basis ist der lokal gesicherte Abschlussstand von Cluster A,
`7e438d2d55c210cc2a8ed3ce3dbb9a61e64c4621` (Branch `can/cluster-a-otr-can-light`).
Die Prüfung des Quellcodes erfolgte im bereits vorhandenen Entwicklungsordner.
Dieser Bericht ist ein Konzept, keine Implementierungsfreigabe. Schnittmotoren,
Tonentscheidungen, Originalschutz und Build 76 sind nicht Gegenstand von Cluster B.

B1/B2 wurden persönlich kurzabgenommen und separat gesichert; siehe
[Prüfhinweise Build 77 B1/B2](PRUEFHINWEISE-BUILD77-B1-B2.md).
B3 und der zugehörige Einstellungspunkt B9 wurden separat umgesetzt und am
20.12.2026 persönlich mit 11/11 abgearbeiteten Prüfpunkten abgenommen; siehe
[Prüfhinweise Build 77 B3/B9](PRUEFHINWEISE-BUILD77-B3-B9.md).
Der Entwicklungsabschnitt B4/B5/B6 wurde am 20.12.2026 ausdrücklich zur Umsetzung
freigegeben; [Prüfhinweise B4/B5/B6](PRUEFHINWEISE-BUILD77-B4-B5-B6.md).
B4/B5/B6: persönliche Zwischenabnahme am 21.12.2026: 9/14 persönlich bestanden.
Punkt 10 auf ausdrücklichen Anwenderentscheid anhand vorhandener automatisierter
Tests technisch akzeptiert, persönliche Prüfung entfällt. Keine Diagnosefassung.
Nachtrag 22.12.2026: Die [zusammengeführte KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md)
bewertet Nr. 9 (optische Nachprüfung), 13 und 14 als hinreichend technisch
bzw. durch bisherige persönliche Praxis abgedeckt. Nr. 11/12: Schutzlogik
technisch nachgewiesen; lediglich der reale Korrekturablauf im normalen
Betrieb bleibt als ein persönlicher Integrationsfall offen.
P1-Praxisabnahme im bestätigten Umfang erfolgreich.
B7/B8 als nächster Abschnitt [vorbereitet](KONZEPT-BUILD77-B7-B8-UMSETZUNGSPLAN.md),
noch keine Implementierungsfreigabe.
Der vollständige grüne Regressionstest ist weiterhin offen.
LosslessCut (LLC) Import/Export ist als eigenständiges offenes Folgepaket nach
Cluster B in der [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md) vorgemerkt.

## 1. Leitidee

**Der Anwender bestimmt.** Ein Klick, der eine eindeutige Entscheidung ausdrückt,
reicht. Das Ergebnis wird angezeigt, nicht noch einmal zur Bestätigung vorgelegt.
Wo Datenverlust, Veröffentlichung, eine Änderung am Schnitt oder eine persönliche
Freigabe möglich sind, bleibt eine bewusste Entscheidung erforderlich.

Einsteiger erhalten verständliche Rückmeldungen und sichere Voreinstellungen.
Erfahrene Anwender können sich wiederkehrende, unkritische Entscheidungen sparen.
Keine globale Option „Alle Warnungen abschalten“, kein separater Expertenmodus.

## 2. Bestandsaufnahme B1–B9

| Punkt | Heute im Quellcode | Vorschlag |
|---|---|---|
| B1 – Laden | Lokal und Server laufen über `LoadCutlistDocument`. Nach Übernahme der Schnittarbeit folgt ein modales „Cutlist erfolgreich geladen“ mit OK. | Kurze Statusmeldung im Hauptfenster, kein OK. |
| B2 – Speichern | `ShowCutlistSaveDialog` speichert sicher, aktualisiert den Arbeitsstand und zeigt im normalen Einzelschnitt ein modales „erfolgreich gespeichert“. Beim Speichern für Batch entfällt diese Meldung bereits. | Nach tatsächlichem Erfolg in der regulären Oberfläche Status anzeigen und Speicherdialog schließen. |
| B3 – Batch-Aufnahme | `EnqueueBatchCutAsync` entscheidet zwischen Required, Published und Modified; `BatchCutlistRequirement.PrepareAsync` findet zuerst eine passende lokale Datei. Andernfalls Speicherung zwingend oder Wahl zwischen lokal und direkt. | Sichere Fälle ohne Rückfrage; konfigurierbarer Standard nur für bereits veröffentlichte, unveränderte Cutlists. |
| B4 – Kontrollplayer | `CutReviewWindow` bietet „Schließen“, Esc und Fensterschließkreuz. `CutReviewController` öffnet bzw. verwendet das modellose Fenster erneut. Der Player selbst meldet keine persönliche Freigabe zurück. | „Schließen“ und „Schließen und freigeben“ für eindeutige Ergebnisprüfung; Schließen bleibt neutral. |
| B5 – Fenster | Nach erfolgreichem Einzelschnitt wird der Fortschrittsdialog durch `CutCompletionDialog` („Schneiden abgeschlossen“) ersetzt. Dessen Prüfstellen öffnen den Kontrollplayer. Abschlussfenster und Player haben jeweils „Schließen“/Esc; der Player gehört zum Hauptfenster. | Zusammengehörige Ergebnisfenster in einer Prüfaktion schließen; nicht Hauptfenster oder Batch-Liste schließen. |
| B6 – Freigabe | Batch: „Als geprüft freigeben“ ruft eine zusätzliche Ja/Nein-Frage auf (`ApproveReviewed`). „Geprüfte Korrektur übernehmen“ hat ebenfalls eine zusätzliche Rückfrage. | Ausdrücklicher Freigabeklick genügt. Korrekturübernahme mit Hinweis auf den bisherigen Film und unveränderten Identitätsprüfungen. |
| B7 – Bewertung | `ConfirmRatingDepartureAsync` ruft beim Wechsel von Film/Cutlist und beim CAN-Ende einen Bewertungsworkflow auf. Batch: nach Freigabe „Über Cutlist-Bewertung entscheiden“, nochmals vorgeschaltete Frage, dann Bewertungsdialog oder Überspringen. | Freiwilliger eigener Button „Cutlist bewerten …“, direkter Bewertungsdialog mit ausdrücklichem Senden. Kein Abfragezwang beim Wechsel oder Beenden. |
| B8 – Sammelfreigabe | `BatchCutRow` trennt technischen Erfolg (`Succeeded`) von `IsApproved`. Die Prüfliste unterstützt bislang nur Einzelauswahl und Einzelzeilenfreigabe. | Persönlich geprüfte Filme per Mehrfachauswahl auswählen und mit „Ausgewählte Filme als persönlich geprüft freigeben (n)“ ausdrücklich freigeben. Kein zusätzlicher Zwischenzustand. |
| B9 – Einstellungen | Separate vorhandene Cutlist- und Schnittanwendungs-Einstellungen; kein gemeinsamer Workflow-Schalter für diese Bestätigungen. | Einen eng begrenzten, verständlichen Standard für B3 ergänzen; reine OK- und doppelte Freigabebestätigungen grundsätzlich entfernen. |

### Entscheidungen und Meldungen, die bleiben

- Laden: Abweichung von Aufnahme, Dateigröße oder Qualität, Übernahme als Vorlage,
  25-/50-fps-Umrechnung, kurze Endfragmente, Verlust ungesicherter Schnittarbeit,
  Lade-/Analysefehler. Keine unbemerkte Änderung der Schnitte.
- Speichern: unvollständiger Schnitt, geschützte fremde/umgerechnete Vorlage,
  Wahl des Dateinamens und Zielorts, Überschreiben einer vorhandenen eigenen
  Cutlist (sicherer Standard Nein), ungesicherte Angaben und Schreibfehler.
- Batch: fehlende passende Cutlist bei neuem Schnitt, ungesicherte Änderungen,
  Verlust der nur sitzungsbezogenen Warteschlange beim Beenden, Zielkonflikte,
  tatsächlich beendete/verworfene Überarbeitung. Die Quelle und der exakt
  passende Schnittstand müssen weiterhin geprüft werden.
- Schneiden: Ausgabekonflikte, Originalschutz, Speicherplatz-/Werkzeugprobleme,
  Warnungen bei Ton- und Schnittfehlern, Zustimmung zu MP4Box-Fallback,
  Tonspur-Abwahl und experimentellen Reparaturen. Cluster A bleibt unverändert.
- Persönliche Prüfung ist eine Aussage des Anwenders, kein technisches
  Ergebnis. Einmal ausdrücklich freigeben genügt, niemals implizit.
- Upload und Bewertung sind voneinander und von der Filmfreigabe unabhängige
  Aktionen. Beide benötigen eine eigene ausdrückliche Zustimmung.

## 3. B1/B2: Eine Rückmeldung statt eines Dialogs

Vorhandenen Statusbereich möglichst wiederverwenden (der Hauptbereich bindet
bereits `StatusMessage`). Falls dieser für andere laufende Operationen benötigt
wird, einen kleinen gemeinsamen, nicht blockierenden Aktionsstatus verwenden.
Beispiele:

* „Cutlist geladen.“
* „Cutlist umgerechnet und geladen.“ – die bisherige Information zur Umrechnung
  bzw. der `FrameRateNotice` muss lesbar bleiben.
* „Cutlist gespeichert: <Dateiname>.“
* „Zu Batch-CAN hinzugefügt.“

Normaler Erfolg: ca. vier Sekunden sichtbar, anschließend normale Statusanzeige.
Kein Fokuswechsel, kein Sound, kein neues Fenster, kein OK. Lange Namen lesbar
machen, besondere fachliche Hinweise ausreichend lange bzw. dauerhaft zum
Arbeitsstand anzeigen. Bei parallelen Vorgängen keine alte Statusmeldung über eine
neuere Fehlermeldung legen. Eine Erfolgsmeldung erst nach vollständig bestätigter
Übernahme bzw. gespeichertem Stand; niemals bei Abbruch, veraltetem
Medienkontext oder fehlgeschlagenem Schreiben.

Das Laden selbst, die Metadateneingabe, **Speichern unter**, die Schutzabfragen
und die tatsächliche Dateischreiblogik bleiben unberührt. Keine Einstellung nötig.

## 4. B3/B9: Der Standard für Batch-CAN

Heute bestimmt CAN die Speicherpflicht anhand der aktuell erfassten Aufnahme,
Schnittgrenzen, Herkunft und Veröffentlichung. Eine passende lokale Cutlist
wird bereits ohne weiteren Speicherdialog gefunden. Der veröffentlichte Fall
fragt „Möchtest du zusätzlich eine lokale Kopie speichern?“. Der Modified-Fall
warnt vor Verlust beim Ende der Sitzung. Die Unterscheidung ist wesentlich.

| Tatsächlicher Zustand | Verhalten im Vorschlag |
|---|---|
| Passende lokale Cutlist existiert | Direkt einreihen, unabhängig von der Einstellung. |
| **Published:** nachgewiesen veröffentlichter aktueller Stand, keine passende lokale Datei | Den gewählten Standard anwenden. |
| **Modified:** Änderungen einer vorhandenen Cutlist nicht gesichert | Weiter ausdrücklich entscheiden: speichern, nur für diese Sitzung direkt einreihen (mit Verlustwarnung), abbrechen. |
| **Required:** neu erstellte/sonst speicherpflichtige Cutlist ohne passenden Nachweis | Lokale Speicherung bleibt Voraussetzung. |
| Unsicherer, inzwischen geänderter oder nicht lesbarer Stand | Keine Annahme der Übereinstimmung. Erneut prüfen bzw. geschützten Speicherablauf beibehalten; bei Abbruch nicht einreihen. |

**Eine Auswahl** in den vorhandenen Cutlist-Einstellungen, Abschnitt „Batch-CAN“:
„Bereits veröffentlichte Cutlists ohne lokale Kopie“

- **Nachfragen** (Voreinstellung und Verhalten beim Upgrade).
- **Lokal speichern** – direkt den bisherigen geschützten Speicherablauf öffnen.
- **Direkt einreihen** – ohne zusätzliche Kopie, nur wenn Published nachgewiesen ist.

Abgestimmte Umsetzung vom 20.12.2026: Bei „Nachfragen“ bleibt die bisherige
Abfrage einschließlich Abbruch per Schließkreuz erhalten. Kein weiterer Schalter
neben „In Batch“. Wer trotz „Direkt einreihen“ eine lokale Kopie möchte, kann sie
zuvor bewusst über „Cutlist erzeugen“ speichern. Bei ungesicherten Schnittänderungen
hat die ausdrückliche Entscheidung mit Verlustwarnung Vorrang.

„Lokal speichern“ ist keine Erlaubnis zum Überschreiben oder zum Speichern über
eine fremde Vorlage; Zielwahl, Pflichtangaben und Abbruch bleiben möglich.
„Direkt einreihen“ löst weder einen Upload noch eine Freigabe aus.
Der Standard wird über den vorhandenen Einstellungsspeicher gespeichert,
bei fehlendem/ungültigem Wert sicher auf Nachfragen zurückgesetzt und durch die
vorhandene Rücksetzfunktion (soweit vorhanden) mit zurückgesetzt.

Keine zusätzliche Option für B1, B2, B4, B5, B6 oder zum stillen Wegklicken von
Warnungen. Keine automatische Bewertungs-/Upload-Einstellung. Eine optionale
Bewertungsaktion benötigt zunächst auch keinen Schalter „Bewertungen anbieten“;
bei konkretem Bedarf kann eine reine Anzeigepräferenz später besprochen werden.

## 5. B4–B6: Kontrollplayer und persönliche Freigabe

Einheitliche untere Schaltflächenzeile für die Prüfung eines konkreten
Schnittergebnisses:

| Schließen | Schließen und freigeben |
|---|---|
| Prüfung beenden oder unterbrechen. Status bleibt unverändert. | Ich habe dieses konkrete Schnittergebnis persönlich geprüft und gebe es frei. |

Schließkreuz und Esc entsprechen ausschließlich Schließen, auch bei
Anwendungsende. Kein Hotkey oder Default-Enter, der versehentlich freigibt.
Freigabe nur für die eindeutig zugeordnete, verfügbare und unveränderte Ausgabe;
bei nicht erfolgreich geöffnetem Kontrollplayer/Prüffehler keine Freigabe aus
diesem Player. Das reine Öffnen, Abspielen, Anfahren von Prüfpunkten oder
Schließen ist niemals ein Nachweis der persönlichen Prüfung. Externe persönliche
Prüfung bleibt mit ausdrücklicher Freigabe in der Batch-Zeile möglich.

**Einzelschnitt:** Die zwei Player-Aktionen schließen nach erfolgreicher
Verarbeitung den Player und genau dessen zugehöriges Abschlussfenster.
Beim neutralen Schließen ist die Ausgabe weiterhin technisch fertig und nicht
persönlich freigegeben. Die vorhandene Aktion zum erneuten Öffnen der
Schnittprüfung bleibt verfügbar. Ein vorhandener persönlicher Freigabezustand
wird nicht durch normales Schließen zurückgesetzt. Pro Ausgabe ist ein expliziter
persönlicher Status (heute im Einzelschnitt nicht durch den Player zurückgemeldet)
nötig, nicht global pro Originalfilm. Wird ein anderer Stand erzeugt, beginnt
seine persönliche Prüfung von Neuem. Ein erneuter Player ohne zugehöriges
Abschlussfenster schließt nur sich selbst.

**Batch:** Der Player schließt und kehrt zur Batch-Liste zurück. Die eindeutig
zugeordnete Zeile wird nur bei „Schließen und freigeben“ freigegeben.
„Als geprüft freigeben“ in der Batch-Zeile bleibt beispielsweise für extern
geprüfte Ausgaben eine ausdrückliche Einzelaktion; der derzeitige zweite
Ja/Nein-Klick entfällt. Bei einer Korrektur ist ihre konkrete Ergebnisidentität
zu verifizieren, der bisherige Film bleibt als Datei erhalten. Den Hinweis
darauf vor dem eindeutigen Button „Geprüfte Korrektur übernehmen“ anzeigen;
keine zweite gleichlautende Rückfrage. Rückfragen über das tatsächliche
Verwerfen einer Überarbeitung bleiben davon unberührt.

Technisch braucht der bisher gemeinsam verwendete modellose Player einen
eindeutigen Prüfungskontext mit Ausgabeidentität, Auftrags-/Korrekturreferenz,
zugehörigem Abschlussfenster (falls existent) und expliziter Aktion.
Nicht aus der aktuell selektierten Batch-Zeile ableiten; diese kann sich
inzwischen geändert haben. Die gemeinsame Abschlussaktion muss
Mehrfachklicks, asynchrone Player-Freigabe, Abschlussfensterwechsel,
Geometrie und Rückkehr zum richtigen Fenster berücksichtigen. Keine
Übernahme von „Window.Closed“ als Freigabesignal.

## 6. B7: Bewertung freiwillig und unabhängig

Die aktuelle Bewertungsfrage kann beim Film-/Cutlist-Wechsel den Anwender
blockieren (`ConfirmRatingDepartureAsync`). In Batch ist der Button erst nach
Freigabe verfügbar und startet den gleichen Frage-/Editor-Workflow.
Darüber hinaus hält `RatingPending` bei `Refresh` eine freigegebene Zeile
im Status „Cutlist-Schritte offen“; `HasOpenJobs` berücksichtigt sie beim
Beenden. Einfach nur das Bewertungsfenster zu entfernen würde also nicht genügen.

Vorschlag:

1. Bei tatsächlich bewertbarer verwendeter Server-Cutlist eine kleine Aktion
   **„Cutlist bewerten …“** im Kontext der Schnittarbeit bzw. freigegebenen
   Ausgabe anbieten. Kein automatisches Öffnen des Editors.
2. Der Klick führt direkt zum vorhandenen Bewertungseditor. Der Anwender
   setzt selbst die Bewertung und sendet ausdrücklich. Abbrechen/Schließen
   sendet nichts; frei bleibende Bewertung ist normal.
3. Nicht bewerten bedeutet nichts tun. Wechsel, persönliche Freigabe und
   Abschluss der Batch-Sitzung hängen nicht von einer Bewertung ab.
4. Schutz vor eigener/unpassender Cutlist, Mehrfachbewertung, falschem Server
   oder Konto, unklarem Antwortstatus und wiederholtem Senden beibehalten.
   Ist der Bewertungsstand unsicher, nur die Bewertungsaktion sperren oder
   den Fehler dort melden – nicht die lokale Schnittarbeit oder Freigabe.
5. **Ergänzung vom 21.12.2026:** Erst nach nachweislich erfolgreichem Absenden
   der ausdrücklich gewählten Bewertung den Bewertungsdialog automatisch
   schließen und eine dezente, nicht blockierende Erfolgsmeldung analog
   B1/B2 (z. B. „Cutlist-Bewertung gesendet.“, etwa vier Sekunden) anzeigen,
   sofern kein weiterer Bewertungsvorgang ansteht. Kein zusätzlicher Klick
   auf „Weiter“ beziehungsweise „Schließen“. Bei einem weiteren tatsächlich
   anstehenden Bewertungsvorgang nicht vorzeitig schließen; keine weitere
   Bewertung automatisch senden. Fehler, Timeout und unklarer Versandstatus
   lassen die bisherige sichere Fehlerbehandlung wirksam; keine falsche
   Erfolgsmeldung oder automatischer erneuter Upload. B7 war zu diesem
   Zwischenstand zurückgestellt und ist am 22.12. als nächster Abschnitt
   vorbereitet, noch nicht umgesetzt.

Ein separat angebotener Upload muss weiterhin bewusst ausgelöst und bestätigt
werden. Ein optional ungenutzter Upload sollte nicht als fehlende persönliche
Freigabe zählen. Als ergänzende Bedienvereinfachung kann „Ohne Upload fortfahren“
entfallen, wenn die freigegebene Zeile samt optionaler Uploadaktion in der
laufenden Sitzung erreichbar bleibt; das ist vor Umsetzung ausdrücklich
abzustimmen. Kein automatischer Upload. Die eigenen Cutlist-Metadaten bei der
Erstellung sind nicht mit der freiwilligen Server-Bewertung zu verwechseln.

**Batch-Zeilen:** Freigegebene Zeilen während der laufenden Sitzung weiter
erreichbar halten (statt sie allein nach Erledigen optionaler Cutlist-Schritte
aus der Prüfliste zu entfernen), optisch klar als freigegeben kennzeichnen.
Bei Bedarf eine einfache Anzeige „Freigegebene Filme anzeigen“ anbieten,
ohne eine dauerhafte Historie oder weitere Warteschlange einzuführen.
Damit können Bewertung und Upload nach der Freigabe freiwillig erfolgen.
Die Abschlussanzeige und Beendewarnung unterscheiden dann echte offene
Aufträge/unfreigegebene Filme, laufende Server-Vorgänge und optionale Aktionen.

## 7. B8: Sammelfreigabe ohne automatische persönliche Prüfung

Die bestehende Trennung zwischen technischem Erfolg und persönlicher
Freigabe reicht aus. Zwei klar erkennbare Zustände für erfolgreich
ausgegebene Filme:

1. **Schnitt fertig – persönliche Prüfung ausstehend.**
2. **Persönlich geprüft und freigegeben.**

Zustand 1 entsteht durch den technischen Erfolg. Zustand 2 entsteht
ausschließlich durch die ausdrückliche persönliche Freigabe, einzeln
oder gesammelt. Kein zusätzlicher Zwischenzustand, keine Prüfhäkchen
und keine weitere gespeicherte Prüfaussage.

**Arbeitsablauf:**

1. Der Anwender prüft seine Filme persönlich, im Kontrollplayer oder extern.
2. In der Batch-Prüfliste wählt er die persönlich geprüften Filme per
   üblicher Mehrfachauswahl (z. B. Strg-/Umschalt-Auswahl) aus.
3. Er klickt auf **„Ausgewählte Filme als persönlich geprüft freigeben (n)“**.
   Damit bestätigt er ausdrücklich die persönliche Prüfung aller ausgewählten,
   freigabefähigen Filme und gibt sie frei.

Die Auswahl ist nur ein vorübergehender UI-Zustand. Auswahl, Abwahl,
normales Schließen und technischer Erfolg ändern den Freigabestatus nicht.
Keine automatische Auswahl neu fertiggestellter Filme oder Auswahl eines
Ersatzauftrags nach einer Überarbeitung; keine automatische Freigabe.
Die unmittelbare Einzelaktion „Schließen und freigeben“ im Kontrollplayer
bleibt unverändert vorgesehen.

Die Zahl `n` wird bei Änderungen der Auswahl und des Auftragsstatus
dynamisch aktualisiert: Sie zählt ausschließlich die aktuell ausdrücklich
ausgewählten, erfolgreich geschnittenen, noch nicht freigegebenen und
nach bekanntem Status gültigen Ausgaben der aktuellen Sitzung. Ist
`n = 0`, ist die Aktion deaktiviert. Bereits freigegebene oder nicht
freigabefähige Zeilen zählen nicht mit. Bei gemischter Auswahl sollte
ersichtlich sein, welche Zeilen nicht mitgezählt werden.
Keine zweite Ja/Nein-Abfrage.

Mehrfachauswahl ist nur für die Prüfliste erforderlich. Bestehende
Einzelaktionen (Schnittprüfung öffnen, Protokoll anzeigen, überarbeiten,
bewerten, hochladen) bleiben eindeutig einer Zeile zugeordnet; bei
Mehrfachauswahl keine stillschweigende Anwendung auf mehrere Aufträge.

**Sicherheit bei der Sammelfreigabe:**

- Beim Klick die ausdrücklich ausgewählten freigabefähigen Aufträge
  samt Identität ihrer konkreten erfolgreichen Ausgabe festhalten.
  Keine später ausgewählten oder inzwischen hinzugekommenen Zeilen
  einschließen.
- Vor jeder Freigabe erneut Auftragsstatus, Zugehörigkeit zur aktuellen
  Sitzung, Existenz und Identität der tatsächlich geschnittenen Ausgabe
  gegen die beim technischen Erfolg erfasste Ergebnisidentität prüfen.
  Ein unveränderter Dateiname oder eine frühere erfolgreiche Prüfung
  allein reicht nicht aus.
- Fehlende, nicht erreichbare, fehlerhafte, veränderte, ersetzte oder
  inzwischen ungültige Ausgaben nicht freigeben. Ausgaben in Überarbeitung,
  abgebrochene/fehlgeschlagene Aufträge und offene Tonentscheidungen sind
  ebenfalls nicht geeignet. Eine frühere Auswahl darf nicht auf einen
  Ersatzauftrag bzw. ein neues Schnittergebnis übertragen werden.
- Nach der asynchronen Prüfung den aktuellen konkreten Auftrag und
  Ergebnisbezug unmittelbar vor der Statusänderung erneut abgleichen.
  Bei Teilfehlern nur weiterhin gültige ausgewählte Ausgaben freigeben,
  ungültige Ausgaben offen lassen und verständlich pro Zeile melden.
  Zahl und Statusanzeige anschließend aktualisieren; Mehrfachklicks
  dürfen keine weitere Freigabe oder Folgeaktion auslösen.
- Keine automatische Bewertung, kein automatischer Upload. Keine
  Freigabewirkung beim Schließen des Kontrollplayers oder von Batch-CAN.

Damit bleiben zwei einfache Wege: unmittelbar im Kontrollplayer
freigeben oder persönlich geprüfte Filme in der Prüfliste auswählen
und mit einem Klick gesammelt freigeben. Kein zusätzlicher Prüfmodus
nötig.

## 8. Vorgeschlagene Arbeitsabläufe

### Einzelschnitt

1. Film öffnen, Cutlist lokal/Server laden → kurzer Status; echte Warnungen
   und Entscheidungen wie bisher.
2. Schnitt bearbeiten, ggf. Cutlist speichern → kurzer Status; beim
   Überschreiben weiterhin gezielte Zustimmung.
3. Schnittverfahren wählen und schneiden. Technische Probleme wie bisher
   lösen, keine automatischen Motor- oder Spurwechsel.
4. Abschlussfenster zeigt Schnittergebnis, Kontrollplayer starten.
   Film persönlich prüfen → „Schließen und freigeben“ schließt das Paar
   und dokumentiert den Freigabestatus. Alternativ „Schließen“ ohne Freigabe;
   erneute Prüfung möglich.
5. Bei Bedarf Cutlist bewerten/hochladen, jeweils bewusst über eigene Aktion.
   Nichts davon ist Voraussetzung zum Beenden.

### Batch-CAN

1. Film + Cutlist vorbereiten → „In Batch“. Passende lokale Cutlist direkt,
   Published nach Einstellung, ungesicherte Änderungen mit Entscheidung
   und neue Cutlist nach geschützter Speicherung.
2. „Batch starten“ bleibt ausdrücklich. Während der Verarbeitung Schutz-
   und Tonentscheidungen wie in Cluster A; andere Aufträge nicht blockieren.
3. Technisch beendete Filme stehen zur persönlichen Prüfung, nicht zur
   automatischen Freigabe.
4. Kontrollplayer je Film: sofort persönlich freigeben oder neutral schließen.
   Für Sammelfreigabe persönlich geprüfte Filme per Mehrfachauswahl auswählen
   und „Ausgewählte Filme als persönlich geprüft freigeben (n)“ klicken.
   Nicht ausgewählte oder nicht freigabefähige Filme bleiben unverändert.
5. Freigegebene Zeilen in der Sitzung erreichbar, optional Upload/Bewertung
   bewusst nutzen. Batch-Fenster schließen = wie bisher keine Freigabe
   oder Verwerfung der Warteschlange. Beim CAN-Ende echte offene Arbeit
   weiterhin schützen.

## 9. Abhängigkeiten und empfohlene Umsetzungsschritte (erst nach Freigabe)

| Teil | Schwerpunkt | Abhängigkeiten |
|---|---|---|
| B1/B2 | Gemeinsames nicht blockierendes Erfolgsfeedback | Vorhandene Statusanzeige, Import/Save-As, Metadaten, Mediengeneration, asynchrone Vorgänge. Kleinster isolierbarer Schritt. |
| B3/B9 | Batch-Speicherstandard | `BatchCutlistRequirement`, `CutlistUploadHistory`, `CutlistWorkState`, Cutlist-Einstellungen, sichere lokale Speicherung. Neue Einstellung abwärtskompatibel. |
| B4/B5/B6 | Prüfungskontext und gemeinsamer expliziter Freigabeweg | `CutReviewController`, `CutReviewWindow`, `CutCompletionDialog`, Batch-Zuordnung, Ergebnisidentität, Korrekturworkflow. Kein Freigabezustand aus Player-Lebenszyklus ableiten. |
| B7/B8 | Freiwillige Serveraktionen und persönliche Sammelfreigabe | Gemeinsamer Freigabestatus ohne neuen Zwischenzustand, Mehrfachauswahl und dynamischer Zähler, Ergebnisidentität und Auftragsstatus; Bewertungsworkflow/Server-ID, Batch-Zeilenleben und Beendewarnung; gleichbleibende Upload-/Bewertungssicherheit. |

Die UI ist der Schwerpunkt; neuer Zustand und Änderungen in
Workflow-Komponenten sind erforderlich, jedoch keine Änderungen an den
drei Schnittmotoren, Audio-/Video-Zeitberechnungen oder der Schnittprüfung
von Cluster A. Jede Stufe einzeln bauen, testen und persönlich abnehmen.

## 10. Verbindlicher Regressionstestplan

| Bereich | Zieltests und Negativfälle |
|---|---|
| B1/B2 | Lokaler und Server-Import, alternativer Qualitätsstand und 25/50-fps-Umrechnung; Erfolg ohne modales OK; tatsächlicher Abschluss vor Meldung; Lade-/Schreibfehler, Abbruch, veralteter Kontext, unvollständiger Schnitt; Save-As, Überschreibschutz und fremde/umgerechnete Vorlage; ungesicherte Arbeitsstände. |
| B3/B9 | Matrix lokaler Treffer/Published/Modified/Required × drei Voreinstellungen; nicht passende Größe/Name/Bereiche, unsichere Veröffentlichung, Abbruch der Speicherung, Quelle/Plan während Dialog geändert, aktuelle Sitzung verloren, fehlende/alte/ungültige Einstellung und einmaliges Abweichen; kein ungefragter Upload. |
| B4–B6 | Beide Playerbuttons, X, Esc, normales Programmende, Wiederöffnen, externe persönliche Prüfung, veraltete Auswahl, Doppelklick, ungültige Ausgabe und Playerfehler; zwei gleichzeitige Abschlusskontexte, Korrektur und alter Film erhalten; asynchrones Schließen/Freigeben; korrekte Fensteraktivierung und Geometrie auf zwei Monitoren, bei DPI-Wechsel und kleiner Auflösung. |
| B7 | Wechsel Film/Cutlist und Batch-Abschluss ohne Bewertung; optional bewerten/abbrechen/senden; nach bestätigtem Erfolg bei letztem Vorgang automatisch schließen, dezente Statusmeldung ohne weiteren Klick (Einzel und Batch); bei weiteren anstehenden Bewertungen Editor nicht vorzeitig schließen, keine automatische Bewertung; Fehler/Timeout/unklarer Versandstatus ohne Erfolgsmeldung und ohne falsches Schließen; falscher Server, eigene Cutlist, doppelter Request, Fehler bei Statusabfrage; kein HTTP-POST ohne Zustimmung; keine Pflicht zu Upload/Bewertung nach Freigabe. |
| B8 | Keine automatische Auswahl oder Freigabe nach technischem Erfolg, Fensteröffnung/-schließung oder neuem Auftrag; Einzel-/Mehrfachauswahl (Strg/Umschalt, Tastatur), Abwahl und gemischte Auswahl ohne Statusänderung; Zähler bei 0/1/mehreren freigabefähigen Ausgaben, deaktivierter Button bei 0, dynamische Neuberechnung bei Statuswechsel; nur ausdrücklicher Klick ohne Ja/Nein-Abfrage gibt die festgehaltenen ausgewählten gültigen Ergebnisse frei; nicht ausgewählte/bereits freigegebene/fehlerhafte/abgebrochene/in Überarbeitung befindliche oder auf Tonentscheidung wartende Aufträge ausschließen; Ausgabe fehlt, ist verändert, ersetzt oder nicht erreichbar, Auftrag/Ergebnis während Prüfung gewechselt; keine Auswahlübernahme auf Ersatzauftrag, parallele Auswahländerung ohne Erweiterung der Freigabemenge; idempotente Freigabe bei Mehrfachklick, zutreffender Zähler und Zeilenmeldung bei Teilfehler; Einzelaktionen eindeutig, unmittelbare Player-Freigabe weiterhin möglich, normales Schließen ohne Freigabe; kein automatischer Upload/Bewertungsversand. |
| Cluster A und Sicherheitsregression | Unveränderter Bon-Appetit-Fall 50 fps inkl. Spur-Abwahl und MP4Box-Alternative, Furiosa-Mehrspurvergleich, Abbruch, Batch-Neueinreihen, Fehlerwarnungen, Original-/Ausgabe- und Cutlist-Identität, Uploadherkunft, Schnittplan und technische Checks. Offene persönliche Abnahmepunkte aus Cluster A nicht als bestanden verbuchen. |

Ergänzend Release-Build und komplette Solution-Tests wiederholen. Die sieben
bekannten umgebungsabhängigen Fehlschläge des Cluster-A-Laufs und zwei
übersprungenen Tests gesondert vergleichen statt sie als bestanden zu werten.
Die persönliche Abnahme sollte jeden der beiden Arbeitsabläufe einmal
komplett durchlaufen und ausdrücklich zeigen, dass neutral geschlossen,
abgebrochen oder nicht bewertet werden kann, ohne dass ungewollt freigegeben
oder veröffentlicht wird.

Vorhandene Testgruppen, an die anzuknüpfen ist (keine Tests für den
Konzeptstand neu ausgeführt; der Cluster-A-Abschlusslauf ist separat belegt):

- `CutlistImportWorkflowTests`, `CutlistAutomaticSaveTests`,
  `BatchCutlistRequirementTests`, `BatchCutEditorSnapshotTests`
  und `SerialBatchCutQueueTests`.
- `CutReviewViewModelTests`, `CutReviewFocusTests`,
  `CutReviewAudioRegressionTests`, `CutCompletionViewModelTests`
  und `CutCompletionMeasuredTimesTests`.
- `CutlistRatingUiTests`, `CutlistRatingWorkflowTests`,
  `CutlistRatingTests`, `CutlistServerUploadDocumentFactoryTests`
  und `CutlistServerUploadPayloadFactoryTests`.

Die bisherigen Bewertungs-Pflichtfragen sind ausdrücklich nur die
zu ändernde Bedienregel; vorhandene Sicherheits-, Fehler- und Duplikattests
dürfen nicht entfallen. Neue Tests für die Mehrfachauswahl, den dynamischen
Freigabezähler, die beiden vorhandenen Ergebniszustände (ohne Zwischenzustand)
und die korrekte Zuordnung des modellosen Players sind nötig.

## 11. Quellcode-Nachweise der Bestandsaufnahme

Pfade relativ zu `src/CutAssistantNext.App/` am gesicherten Cluster-A-Stand:

- `MainWindow.xaml.cs`, `LoadCutlistFromFile` / `LoadCutlistDocument`
  (Zeilen 1691–1881), `ShowCutlistSaveDialog` (1913–2125):
  Meldungen, Quell- und Vorlagenschutz, Umrechnung, sicherer Schreibvorgang.
- `MainWindow.CutlistSearch.cs`, `SearchCutlistsForCurrentMediaAsync`,
  `ConfirmCutlistReplacement`: gemeinsamer Importpfad und Arbeitsstandschutz.
- `MainWindow.BatchCut.cs`, `EnqueueBatchCutAsync` (53–146),
  `RateBatchCutlistAsync` (289–290): Speichermodus, Herkunft, Quelle,
  Zustand und Bewertung beim Einreihen.
- `Services/Cutting/BatchCutlistRequirement.cs` (9–70),
  `Dialogs/BatchCutlistStorageDialog.xaml(.cs)`: local/direct, Required,
  Published, Modified, Wiederlesen der Datei.
- `Services/CutlistSaveGuard.cs`: Schutz unvollständiger Schnitte.
- `MainWindow.xaml.cs` (1502–1574), `MainWindow.CutReview.cs`,
  `Services/CutReviewController.cs`, `Dialogs/CutReviewWindow.xaml(.cs)`,
  `Dialogs/CutCompletionDialog.xaml(.cs)`:
  erfolgreicher Schnitt, Fortschritts-/Abschlussfenster, wiederverwendeter
  Kontrollplayer, getrenntes asynchrones Schließen.
- `Dialogs/BatchCutWindow.xaml(.cs)`: `HasOpenJobs` (85–89),
  `ReviewButton_Click` (365–386), `ApproveReviewed` (388–405),
  Upload/Bewertung (407–502), Korrektur (534–615),
  `Refresh` (800 ff.), `BatchCutRow` (893 ff.): getrennte
  Zustände, Zeilenaktionen, Folgeaktionen und Freigabe.
- `MainWindow.CutlistRating.cs` (21–64),
  `Dialogs/CutlistRatingQuestionDialog.xaml`,
  `Dialogs/CutlistRatingDialog.xaml(.cs)`,
  `Settings/CutlistRatingSettingsStore.cs`: Frage vor Verlassen,
  expliziter Editor, persistierter Bewertungs-/Versandstatus.
- `MainWindow.xaml.cs` (1022–1097), `MainWindow.xaml` (63 ff., 198):
  vorhandene Einstellungsdialoge und Statusbereich.

## 12. Zur Abstimmung

1. B1/B2 ohne zusätzliche Einstellung und B4–B6 ohne doppelte
   Freigabebestätigung als allgemeines Verhalten?
2. B3: drei sichere Standards nur für nachgewiesen veröffentlichte
   Cutlists, Nachfragen als Voreinstellung, Modified-Warnung erhalten?
3. B7: freiwillige Bewertung und freigegebene Zeilen während der Sitzung
   weiter erreichbar; optional auch kein Pflichtklick „Ohne Upload fortfahren“?
4. B8: abschließende Abstimmung der vereinfachten Mehrfachauswahl mit
   „Ausgewählte Filme als persönlich geprüft freigeben (n)“, ohne
   Zwischenzustand und zusätzliche Ja/Nein-Abfrage; alternativ sofortige
   Player-Freigabe?

Andere Merkliste-Punkte (insbesondere individuell einstellbare
Sekundensprungweiten und dynamische Schnellbausteine) bleiben für
spätere Cluster vorgesehen. Keine Veröffentlichung, kein weiterer Checkout,
keine Änderung an main. Keine Umsetzung von Cluster B in diesem Stand.
