# Build 77 – Vorbereitung B7/B8

**Nachtrag 26.12.2026:** B7 einschließlich Abschlusskorrektur persönlich abgenommen. B8 auf Basis `02856592dc29ea2b9f3351180ddd558a8209ccec` ausdrücklich zur Umsetzung freigegeben; ausschließlich gezielte B8-/B7-Funktionstests beauftragt. Die ursprüngliche Planung unten bleibt als historischer Stand erhalten. Aktueller Ablauf und Prüfnachweis: [B8-Prüfhinweise](PRUEFHINWEISE-BUILD77-B8.md).

**Nachtrag nach ausdrücklicher Freigabe am 22.12.2026:** B7 wurde zur Umsetzung freigegeben, einschließlich des Wegfalls von „Ohne Upload fortfahren“ und der Einstufung nicht ausgelöster Uploads als freiwillige Aktionen. Der folgende Arbeitsplan beschreibt die damalige Bestandsaufnahme; [B7-Prüfhinweise](PRUEFHINWEISE-BUILD77-B7.md) dokumentieren den neuen Ablauf. B8 bleibt ohne Umsetzungsfreigabe.

22.12.2026 · Vorbereitung/Arbeitsplan, **keine Implementierung**.

Basis `c5deb5b1dacdfb6527551c6be416430e1cf3daf6` mit
[konsolidierter KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md).
Das abgestimmte [Cluster-B-Konzept](KONZEPT-BUILD77-CLUSTER-B.md)
bleibt verbindlich. B7 vor B8, weil das Lebensdauer- und Auswahlverhalten
freigegebener Batch-Zeilen für die Mehrfachauswahl geklärt sein muss.
Jeder Schritt erhält einen eigenen Funktionscommit, gezielte automatisierte
Prüfungen und einen vollständigen Regressionstest. Persönliche Prüfung
beschränkt sich auf normale Arbeitsabläufe, nicht auf künstlich
herbeigeführte Defekte.

## B7 – Cutlist-Bewertung freiwillig und unmittelbar

**Anwenderablauf:** Keine Bewertung erforderlich, kein Dialog beim Wechsel
einer Aufnahme/Cutlist und beim normalen Beenden. Nur bei bewertbarer
fremder Server-Cutlist die eigenständige Aktion „Cutlist bewerten …“
anbieten; direkt in den Bewertungseditor, bewusst eine Bewertung auswählen
und absenden. Ohne Bewertung bzw. beim Abbrechen kein Senden.
Bei eindeutig erfolgreicher Übermittlung automatisch schließen und dezent
„Cutlist-Bewertung gesendet.“ anzeigen (ca. vier Sekunden), analog B1/B2.
Kein Klick auf „Weiter“ oder „Schließen“ erforderlich, sofern kein weiterer
tatsächlich anstehender Bewertungsvorgang vorliegt. Keine automatische
Folgebewertung. Nach Fehler/Timeout/unklarem Versandstatus kein Erfolg,
keine automatische Wiederholung; verständliche Fehleranzeige bleibt.

**Quellcode-Bestandsaufnahme am Funktionscommit:**

- `MainWindow.CutlistRating.cs`: `ConfirmRatingDepartureAsync` fragt
  beim Wechsel/Ende nach; `ShowRatingQuestionAsync` und
  `ShowRatingEditorAsync` trennen Frage und Editor. Aufrufstellen in
  `MainWindow.xaml.cs` (Ende, Cutlist-Import, Medienwechsel) müssen auf
  weiterhin wirksame Schutz- und Abbruchlogik geprüft werden. Keine
  Bewertungsfrage mit der Warnung vor Verlust ungesicherter Arbeit
  verwechseln.
- `Services/CutlistRatingService.cs`: `CutlistRatingWorkflow` erfasst
  nur passende Serverherkunft; `CutlistRatingService.SubmitAsync` hält
  die Identität und den persistierten Versandversuch vor dem POST fest,
  sperrt paralleles/erneutes Senden und behandelt unsichere Zustände.
  `CutlistRatingSettingsStore`, Konto/Server/ID/Herkunftsprüfung und
  Redirectschutz unverändert erhalten. Aus „nicht bewertet“ niemals
  fälschlich „bewertet“ machen.
- `Dialogs/CutlistRatingDialog.xaml.cs`: `SendSelectedAsync`
  lässt die Schaltfläche nach Erfolg zu „Weiter“ werden. Nur den sicher
  bestätigten Erfolgsweg auf automatisches Schließen umstellen;
  Fehlerstatus, laufende Übermittlung, Schutz vor Mehrfachklick
  und Abschlussstatusfehler erhalten. Eine Warnung wegen nicht
  speicherbarem Abschlussstatus darf nicht durch die Erfolgsmeldung
  untergehen; der bereits persistierte Versandversuch bleibt maßgeblich.
- `MainWindow.BatchCut.cs`: `RateBatchCutlistAsync` und
  `BatchCutWindow.xaml(.cs)`: `RateReviewedAsync`, `RatingPending`,
  `HasOpenJobs`, `CreateCompletionNotice`, `Refresh`, `RateCutlistButton`.
  Freigegebene Zeilen während der Sitzung erreichbar halten, optisch
  klar freigegeben; optionales Nichtbewerten weder offene Schnittarbeit
  noch Verlassenshindernis. Laufende Serveraktionen bleiben geschützt.
  Kein neues dauerhaftes Prüf-/Bewertungsarchiv.

**Upload-Abgrenzung:** Upload ist keine Filmfreigabe und keine
Bewertung. Bestehende eigene Upload-Zustimmung, Herkunft, Duplikat- und
Fehlerschutz bleiben erhalten. Die im ursprünglichen Konzept noch offen
formulierte ergänzende Änderung („Ohne Upload fortfahren“ entfallen lassen
und optionale Uploads nicht als offenen Folgeschritt zählen) vor einer
tatsächlichen Änderung separat abstimmen; nicht stillschweigend mit B7
verändern. Kein automatischer Upload.

**Technische Abnahme:** lokale/Server-Medien- und Cutlist-Wechsel, Ende,
Abbruch/Fehler einer Statusprüfung ohne Beeinträchtigung der Schnittarbeit;
ausdrückliche Wahl ohne Vorschaltfrage; erfolgreiche letzte Übermittlung
schließt automatisch, dezenter Status ohne Fokuswechsel, ggf. tatsächlich
anstehender weiterer Vorgang bleibt erreichbar. Bei Fehler, Timeout,
unklarem Status, Abschluss-Speicherfehler oder Doppelaktion kein falscher
Erfolg oder doppelter POST. Eigener/fremder Autor, Server-ID, Konto,
Herkunft, Duplikate, HTTP-Fehler und Redirects. Keine Bewertung beim Öffnen,
Schließen, Freigeben oder technischen Erfolg. Freigegebene Zeilen
weiter erreichbar, echte offene Aufträge und laufende Serveraktionen bleiben
in Abschluss-/Beendewarnung. Bestehende `CutlistRatingTests`,
`CutlistRatingWorkflowTests`, `CutlistRatingUiTests`, `CutToolLayoutTests`
und `CutlistFeedbackUiTests` gezielt erweitern.

**Persönlicher Minimaltest:** bei normaler Arbeit eine fremde Server-Cutlist
laden und die Arbeit ohne Bewertung fortsetzen; bei einer anderen
tatsächlich persönlich geprüften bewertbaren Cutlist freiwillig eine
ehrliche Bewertung auswählen und einmal absenden (falls der Anwender
bewerten möchte). Direktes Öffnen/Abbruch ohne Versand, Erfolg/Schließen/
Status prüfen. Künstliche HTTP-/Konto-/Timeout-/Duplikatfehler automatisiert,
nicht am echten Server provozieren. Falls kein echter freiwilliger
Bewertungswunsch besteht, dies nicht als gesendet/ persönlich bestanden
dokumentieren; technische Übermittlung mit isolierten Tests nachweisen.

## B8 – Ausdrückliche Sammelfreigabe persönlich geprüfter Filme

**Anwenderablauf:** persönlich im Kontrollplayer oder extern prüfen.
Normales Schließen bleibt neutral. Die unmittelbare Wahl „Schließen und
freigeben“ bleibt unverändert. Alternativ in Batch-CAN mehrere tatsächlich
geprüfte Filme bewusst auswählen (Strg/Umschalt/Tastaturnavigation) und
**„Ausgewählte Filme als persönlich geprüft freigeben (n)“** klicken.
Keine zusätzliche Ja/Nein-Frage, kein zusätzlicher Zwischenzustand, kein
automatisch ausgewählter oder freigegebener Film. Der dynamische Zähler
umfasst ausschließlich freigabefähige ausgewählte Jobs.

**Quellcode-Anknüpfung:**

- `BatchCutWindow.xaml`: nur Prüfliste `ReviewJobs` auf geeignete
  Mehrfachauswahl umstellen; andere Spalten bleiben Einzelauswahl.
  `Jobs_SelectionChanged` und `_selected` heute auf eine Zeile
  beschränkt. Einzelaktionen (Prüfen, Bewertung, Upload, Korrektur,
  Protokoll) bei Mehrfachauswahl eindeutig begrenzen. Auswahl darf nie
  eine Filmfreigabe bewirken; neu fertige/ersetzte Zeile nicht automatisch
  auswählen. Bei erneuter Anzeige alte echte Auswahl nur solange
  Auftragsreferenzen gültig sind.
- `CanApproveRow`, `CommitRowApproval`, `ApproveReviewedAsync`,
  `CreateRowReviewContext` und `CutReviewOutput.ApproveAsync` sind
  der bestehende sichere Freigabepfad. Den vorhandenen
  Identitätsnachweis (SHA-256/Metadaten und Lesezugriffssperre bis zur
  Statusänderung) und erneute Status-/Ergebnisprüfung **für jede**
  festgehaltene Ausgabe nutzen, nicht einen neuen ungesicherten
  Stapel-Markierungsweg. Korrekturen unter Bearbeitung/Übernahme bleiben
  ihr separater geschützter Prozess.
- Beim ausdrücklichen Klick Snapshot aus ausgewählten Auftragsreferenzen,
  konkreten `CutResult`-Referenzen und Identitäten bilden; nur
  `Succeeded`, nicht freigegeben, nicht in Überarbeitung, vorhandene
  Identität und aktuelle Ergebniszuordnung. Zähler bezeichnet
  voraussichtlich freigabefähige Ausgaben; die erneute Integritätsprüfung
  entscheidet erst pro konkreter Ausgabe. Nicht still auf Zeilenwechsel,
  andere Dateien oder Ersatzaufträge ausweiten. Während des asynchronen
  Vorgangs weitere Freigabeaktionen sperren. Ungültige/fehlende/
  veränderte oder inzwischen ersetzte Ausgaben nicht freigeben.
- Teilfehler verständlich mit betroffenen Aufträgen/Dateien ausweisen;
  erfolgreich freigegebene Filme bleiben freigegeben, übrige ungeprüft.
  Kein automatischer Upload/Bewertungsversand, kein automatisches
  Freigeben bei Batch-Ende, Fensterabschluss oder Cancel.

**Technische Abnahme:** dynamischer Zähler 0/1/n, gemischte Auswahl,
Auswahl-/Statusänderung, Mehrfachklick, aktuelle Aufträge und fremde
Auswahl, ersetzte Ergebnisse, fehlende/inkonsistente Identität,
Änderung vor/während Prüfung, Zugriffssperre, Teilfehler, nicht ausgewählte
Aufträge, in Überarbeitung, bereits freigegeben, fehlgeschlagen,
abgebrochen/wartend/Entscheidung erforderlich. Enter/Escape/Fensterkreuz
und Kontrollplayer ohne Zustimmung sind keine Freigabe. Einzelaktion
bleibt gültig. WPF-Auswahltest plus reale Testdatei-Identitätsprüfung
und Abschluss-/Serveraktionsregression; bestehende Tests nicht ersetzen.

**Persönlicher Minimaltest:** im normalen Batch mit mindestens zwei
tatsächlich persönlich geprüften Filmen neutral aus dem Player
zurückkehren, diese bewusst auswählen, Zähler prüfen, gesammelt
freigeben. Falls vorhanden einen weiteren ungeprüften Film nicht
auswählen und unveränderten Status kontrollieren; danach noch die
einzelne Freigabe im üblichen Arbeitsablauf nutzen. Die künstlichen
Datei-/Statuskonflikte gehören in die automatisierten Tests.

## Grenzen und Startentscheidung

Keine Änderungen an Schnittmotoren, Zeiten, Audioverarbeitung,
Original-/Ausgabeschutz oder den bereits abgenommenen Lade-/Speicher-
und Dialogfunktionen. Keine zusätzliche Diagnosefassung und kein
globaler Warnungsabschalter. Vor Implementierung jedes Pakets separate
Freigabe einholen; B7/B8 sind vorbereitet, nicht umgesetzt. Die letzte
reale Korrekturprüfung und die technische Freigabe bleiben getrennt offen.
Build 76, main, Veröffentlichung und übrige Merkliste bleiben unberührt.
