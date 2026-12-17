# Cut Assistant Next 2.0.0.74 – Cluster B

**04.12.2026 · Lokale Prüffassung für Cluster A und B**

Grundlage sind der persönlich abgenommene Stand von Cluster A und der [Untersuchungsbericht für Cluster B](CAN-BUILD74-CLUSTER-B-UNTERSUCHUNGSBERICHT-20261204.md). Die neue Prüffassung liegt in `artifacts/review-build74-cluster-b`. Der bestehende Prüfordner für Cluster A und der stabile Git-Stand bleiben unverändert.

## Umsetzung

| Punkt | Verhalten |
| --- | --- |
| B1 – Automatische Erkennung tatsächlicher Schnittänderungen | `CutlistWorkState` vergleicht die effektiven Behaltebereiche auf .NET-Ticks genau und fasst direkt angrenzende Bereiche zusammen. Rot und Grün ergeben bei gleicher Schnittwirkung denselben Stand. Ein offener Schnittanfang wird separat geschützt. Medienwechsel, Cutlist-Wechsel, Spotlight-Übernahme und Schließen verwenden die gemeinsame Entscheidung. Der Cutlist-Dialog schützt explizit geänderte Metadaten beim Abbrechen. |
| B2 – Bedarfsgerechte lokale Speicherung | `BatchCutlistRequirement.PrepareAsync` bevorzugt die passende lokale Datei. Die Prüfung umfasst die zuletzt gespeicherte oder geladene Datei, den Ordner für eigene Cutlists und passende Dateinamen neben der Aufnahme. Ohne passende Datei entscheidet der Schnittstand über den Dialog. Ein bestätigter Serverabruf und eine in der Upload-Historie bestätigte eigene Veröffentlichung desselben Schnittstands verwenden denselben Dialog. Die Entscheidungsmatrix beschreibt die Alternativen. |
| B3 – Upload- und Freigabelogik | Kopien fremder Schnittbereiche bleiben fremd. Bei einer tatsächlich veränderten Fassung schützt CAN die ursprüngliche lokale Datei und speichert bei der eigenen Bearbeitung den Herkunftsbezug. `BatchCutWindow` entfernt freigegebene Filme automatisch aus **Prüfen**, sobald kein Upload und keine Bewertung mehr ausstehen. Das gilt auch beim Überspringen der Bewertung. Beim manuellen Upload vergleicht CAN die gespeicherte Datei mit dem Editorstand, warnt bei Abweichung oder offenem Schnittanfang, zeigt den vollständigen Dateipfad und verwendet **Nein** als Voreinstellung. |

Beim Upgrade bleiben exakte Treffer auf die bisherigen Upload-Marker wirksam. Diese älteren Marker enthalten ausschließlich einen Hash des gesamten Dokuments. CAN akzeptiert den Nachweis, wenn das zugehörige Dokument mit passenden Aufnahme- und Schnittdaten noch bekannt ist. Ein historischer Marker allein reicht für eine nachträglich in Metadaten veränderte Fassung nicht aus. Ab einem mit Cluster B bestätigten Upload greift der kontogebundene Vergleich der Schnittbereiche auch nach einem Neustart. Die neuen Marker enthalten Hashwerte und keine Server-URLs oder Zugangsdaten.

CAN bindet das Batch-Upload-Angebot an die beim Einreihen konfigurierte persönliche Server-URL. Fehlt diese, lässt sich der Film regulär verarbeiten. Wird die URL vor dem geplanten Upload geändert, muss der Auftrag für ein Angebot mit der neuen URL erneut eingereiht werden.

Die Nutzeranleitung und die technische Batch-Dokumentation beschreiben den neuen Ablauf. Aufnahmesuche, Kompatibilitäts- und Sicherheitsabfragen aus Cluster A wurden bei dieser Umsetzung beibehalten.

## Endgültige Entscheidungsmatrix

| Aktueller Schnittstand | Ohne passende lokale Datei | Mit passender lokaler Datei | Nach Filmfreigabe |
| --- | --- | --- | --- |
| Neue eigene ungesicherte Cutlist | Lokal speichern ist Pflicht. | Vorhandene Datei wiederverwenden. | Upload-Angebot bei nachgewiesener eigener Herkunft und gültiger persönlicher Server-URL, sofern noch kein gleicher Stand veröffentlicht ist. |
| Nachweislich veröffentlicht, Bereiche unverändert oder exakt wiederhergestellt | „Diese Cutlist wurde bereits auf den Cutlist-Server hochgeladen. Möchtest du zusätzlich eine lokale Kopie speichern?“ Auswahl **Lokal speichern** oder **Direkt zu Batch-CAN**. | Direkt einreihen. | Automatisch aus **Prüfen** entfernen, sobald eine gegebenenfalls offene Bewertung abgeschlossen oder bewusst übersprungen ist. |
| Vorhandene Cutlist mit geänderten Schnittbereichen | Verlustwarnung mit **Lokal speichern**, **Direkt zu Batch-CAN** oder **Abbrechen**. Bei direkter Übergabe bleiben die Änderungen nur für die laufende Batch-Sitzung erhalten. | Direkt einreihen. | Ein Upload-Angebot setzt eine bewusst als eigene Bearbeitung gespeicherte passende Datei voraus. |
| Eigene oder fremde lokale Cutlist unverändert und ohne Nachweis eines Uploads | Eine passende lokale Datei wiederherstellen oder den Stand lokal speichern. | Direkt einreihen. | Bei fremder oder unbekannter Herkunft entfällt das Upload-Angebot. |
| Fremde Cutlist kopiert, nur Metadaten geändert oder Schnittbereiche vollständig zurückgesetzt | Maßgeblich sind der Nachweis der Veröffentlichung und die tatsächlichen Bereiche. | Direkt einreihen. | Kein Upload-Angebot. Ohne offene Bewertung verschwindet der Film unmittelbar nach Freigabe aus **Prüfen**. |
| Offener Schnittanfang, abgebrochener oder fehlgeschlagener Speichervorgang, unverifizierbare Datei oder geänderter Editorstand während der Vorbereitung | Keine Aufnahme in die Warteschlange. Die direkte Übergabe setzt eine ausdrückliche Auswahl voraus. | Offener Schnittanfang oder veralteter Editorstand verhindern auch hier das Einreihen. | Kein Auftrag erzeugt. |

## Technische Prüfung

- Release-Build mit 0 Fehlern und 0 Warnungen. Der NuGet-Audit war beim Restore in der verwalteten Umgebung deaktiviert.
- Insgesamt 2.456 bestandene, 4 fehlgeschlagene und 0 übersprungene Tests von 2.460. Der App-Lauf wurde mit wiederhergestellter Lösungsdatei im temporären Verzeichnis wiederholt, damit der bestehende WPF-Render-Test seine Ablage findet. Die verbleibenden Fehler sind die bereits bekannten Dateiberechtigungstests `WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe`, `RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind`, `RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions` und `MissingReadPermissionIsReportedAndAclIsRestored`. Die drei im Cluster-A-Lauf auffälligen PowerShell-Prozesstests bestanden.
- `BatchCutlistRequirementTests` deckt die Speicherpflicht für neue Stände, lokale Wiederverwendung, optionale Speicherung bei bestätigter Veröffentlichung, direkten Batch für bearbeitete Stände sowie Abbruch, Speicherfehler und zwischenzeitlich geänderte Editorstände ab.
- `CutlistWorkStateTests` prüft Wiederherstellung, fremde Herkunft nach erneutem Laden einer Kopie, exakte historische und kontogebundene Upload-Nachweise sowie die Erkennung abweichender oder offener Schnittbereiche vor dem manuellen Upload in beiden Schnittmodi. `BatchAutomaticallyCompletesForeignCutlistsWithOrWithoutRating` prüft das automatische Entfernen aus **Prüfen** mit realer WPF-Batch-Ansicht.
- Die sechs nativen MP4Box-Fälle für Segmentverkettung und Endbereich sind bestanden.
- Aktualisierte Prüffassung Build `2.0.0.74`. Gegen den Build und die übernommenen otr-can-Laufzeitdateien wurden 257 Dateien per SHA-256 abgeglichen. Die SHA-256 der `CutAssistantNext.App.dll` lautet `3C4E6FE41320AF3D0CCFCC7C7B77B83A8B48F5814B151BC9F23C2D5CF79A43D4`.
- Die fertige EXE wurde aus dem Prüfordner gestartet und hat die dort mitgelieferte libmpv geladen. Die vier TRX-Dateien liegen unter `artifacts/review-build74-cluster-b/qa`. Der temporäre Build-Ordner ist bereinigt.

## Persönliche Abnahme

1. **Eigene Schnitte schützen.** Werbung markieren und vor dem Speichern die Aufnahme wechseln. Die Rückfrage ablehnen und den erhaltenen Plan prüfen. Die Grenze exakt zurücksetzen und zwischen Rot und Grün wechseln. Bei identischen Behaltebereichen und ohne offenen Anfang soll keine Verwerf-Rückfrage erscheinen. Einen offenen Anfang separat prüfen.
2. **Neue eigene Cutlist sichern.** Mit einem neuen Schnittstand und eigenem Ausgabeziel **In Batch** wählen. Speichern abbrechen und die leere Warteschlange prüfen. Erneut wählen, speichern und dann dieselben Bereiche mit einem anderen Ausgabeziel nochmals einreihen. Beim zweiten Einreihen soll keine erneute Speicherung angefordert werden.
3. **Veröffentlichte Cutlist einreihen.** Eine unveränderte Server-Cutlist ohne lokale Kopie übernehmen. **In Batch** wählen und die beiden Schaltflächen prüfen. Einmal direkt einreihen. Danach bei einem neuen Ausgabeziel bewusst lokal speichern und bei einem dritten Einreihen prüfen, dass die Rückfrage entfällt. Den Ablauf mit einer bekannten eigenen veröffentlichten Cutlist ohne aktuell vorhandene lokale Kopie wiederholen, sofern ein sicherer Upload-Nachweis für genau diesen Schnittstand vorliegt.
4. **Vorhandene Cutlist bearbeiten.** Eine Schnittgrenze ändern und ohne passende Kopie **In Batch** wählen. Verlustwarnung und drei Schaltflächen prüfen. Im ersten Versuch **Abbrechen**, im zweiten **Lokal speichern** wählen und den Speicherdialog abbrechen. Beide Male bleibt die Warteschlange unverändert. Im dritten Versuch direkt einreihen. Das Original der fremden Cutlist bleibt erhalten.
5. **Freigabe abschließen.** Fremde Cutlists als Serverstand, lokale Kopie, mit geändertem Kommentar sowie mit vollständig zurückgesetzten Grenzen einreihen. Nach Schnitt und persönlicher Freigabe einen gegebenenfalls angebotenen Bewertungsschritt abschließen oder bewusst überspringen. Der Eintrag verschwindet automatisch aus **Prüfen**.
6. **Manuellen Upload prüfen.** Eine eigene Cutlist lokal speichern, anschließend eine Schnittgrenze ändern und **Cutlist hochladen** wählen. Die Warnung zeigt die Abweichung und den Pfad zur gespeicherten Cutlist. **Nein** ist vorausgewählt und beendet den Vorgang ohne Übertragung.
7. **Cluster A kurz gegenprüfen.** Die Panem-HD-Aufnahme öffnen und die lokale sowie serverseitige HQ-Cutlist prüfen. Die alternative lokale Cutlist übernehmen und die beiden bekannten Sicherheitsabfragen kontrollieren.

Der eigene Upload kann bis zur Anzeige der Entscheidung geprüft werden. Einen echten Upload nur für eine dafür vorgesehene eigene Cutlist bestätigen.
