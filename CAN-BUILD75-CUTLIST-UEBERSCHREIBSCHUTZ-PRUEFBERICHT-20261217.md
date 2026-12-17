# Cut Assistant Next 2.0 – Prüfbericht zum Cutlist-Überschreibschutz

**17.12.2026 · Prüffassung mit Dateiversion 2.0.0.75**

## Ursache und Reproduktion

`MainWindow.LoadCutlistDocument` übergab für eine lokale Datei das Ergebnis von `CutlistUploadHistory.IsOwn` an `CutlistWorkState.Import`. `IsOwn` prüft einen `.own`-Marker zur konkreten Cutlist im Windows-Profil. Fehlte dieser Marker, setzte der Arbeitsstand `ProtectedLocalPath` auch bei identischer Aufnahme auf den Pfad der geladenen Datei. Der Speicherdialog brach deshalb mit „Bitte unter einem anderen Namen speichern. Die geladene Vorlage bleibt erhalten.“ ab, bevor er die reguläre Überschreibbestätigung anzeigte. Die Entscheidung fiel bereits beim Laden. Das Bearbeiten von Schnittgrenzen änderte sie nicht.

Der Vergleich der Quellarchive ordnet die Ursache ein. Build 73 bot beim Speichern die reguläre Überschreibbestätigung an. Build 74 koppelte den Vorlagenschutz bereits an den `.own`-Marker. Build 75 nutzte dieselbe Sperre zusätzlich, wenn Schnittgrenzen auf eine andere Bildrate umgerechnet wurden. Die Sperre einer eigenen lokalen Bestandsdatei ohne Marker ist im unveränderten Build-75-Code in beiden Schnittmodi reproduzierbar. Das konkrete Marker-Verzeichnis der Windows-11-VM wurde nicht eingesehen. [Reproduktionsprotokoll](artifacts/review-build75-cutlist-ueberschreibschutz-20261217/qa/Reproduktion-Build75.trx)

## Korrektur

Die Entscheidung zum Überschreiben des geladenen Pfads verwendet die Aufnahmezuordnung und Herkunft. Die Freigabe zur Veröffentlichung wird weiterhin anhand der bisherigen Herkunfts- und Schnittstandsdaten ermittelt.

| Geladene Cutlist | Verhalten am ursprünglichen Speicherpfad |
| --- | --- |
| Lokale Cutlist zur identischen Aufnahme mit vorhandenem `.own`-Marker | Reguläre Überschreibbestätigung |
| Lokale Bestandsdatei ohne Marker zur identischen Aufnahme | Reguläre Überschreibbestätigung, wenn sie im eingestellten Ordner „Eigene Cutlists“ liegt, der hinterlegte Autor mit dem eigenen Autor übereinstimmt und keine fremde Herkunft vermerkt ist |
| Lokale fremde Vorlage oder unklare Herkunft | Unter anderem Namen speichern |
| Andere Qualität, andere Containerfassung, abweichende oder unklare Aufnahmezuordnung | Unter anderem Namen speichern |
| Umrechnung 25 → 50 oder 50 → 25 fps oder bestätigte Dateigrößenwarnung | Unter anderem Namen speichern |

`LocalCutlistImport` ermittelt die Freigabe. `MainWindow` übernimmt sie beim Laden in `CutlistWorkState`, wo der geschützte Pfad auch für die spätere Wiederaufnahme des Arbeitsstands gespeichert wird. Die reguläre Ja-/Nein-Abfrage und der sichere Dateiaustausch bleiben bei freigegebenen Pfaden aktiv. Die zusätzliche Regel für Bestandsdateien erzeugt beim Laden keinen Eigentums- oder Veröffentlichungsmarker. [Importentscheidung](src/CutAssistantNext.App/Services/LocalCutlistImport.cs) · [Schnittstand](src/CutAssistantNext.App/Services/CutlistWorkState.cs)

## Prüfungen

| Lauf | Ergebnis |
| --- | --- |
| Reproduktion mit unveränderter Build-75-Logik | Zwei erwartete Fehler am geschützten Zielpfad, je einer im roten und im grünen Schnittmodell |
| Gezielte App-Regression nach Korrektur | 134 von 134 bestanden, keine übersprungen |
| Cutlist-Bibliothek | 80 von 80 bestanden, keine übersprungen |
| Release-Publish und Dateiabgleich | Erfolgreich. Die App-DLL entspricht der getesteten DLL. 313 der 314 Dateien stimmen bytegenau mit dem eingefrorenen Portable überein, einschließlich Startprogramm und Schnittmotor. Einzige Abweichung ist die korrigierte `CutAssistantNext.App.dll`. Alle 80 SHA-256-Einträge des eingefrorenen Build-75-Paketsatzes wurden bestätigt. |

Der Regressionstest lädt eine gespeicherte Cutlist ohne `.own`-Marker, setzt die Schnittkante auf eine als Keyframe-Position vorgegebene Bildzeit und speichert nach simulierter Zustimmung am ursprünglichen Pfad. Er liest die Datei erneut und prüft die gespeicherten Schnittzeiten. Weitere Fälle decken bekannte eigene und fremde Herkunft, Autor und Ordner, beide Bildratenumrechnungen, Qualitäts- und Containerwechsel sowie die Dateigrößenwarnung ab. Die Prüfung des Dialogablaufs in der VM erfolgt persönlich. [App-Tests](artifacts/review-build75-cutlist-ueberschreibschutz-20261217/qa/Cutlist-App-Regression-Korrigiert.trx) · [Cutlist-Tests](artifacts/review-build75-cutlist-ueberschreibschutz-20261217/qa/Cutlists-Regression.trx) · [Dateiabgleich](artifacts/review-build75-cutlist-ueberschreibschutz-20261217/qa/Binärabgleich.csv)

## Persönliche Abnahme

```text
C:\Users\joerg\Documents\GitHub\cut-assistant-next\artifacts\review-build75-cutlist-ueberschreibschutz-20261217\CutAssistantNext.App.exe
```

1. Die Prüffassung aus diesem Ordner starten und die ursprüngliche Aufnahme mit einer Kopie der eigenen lokalen Cutlist laden. Für eine Bestandsdatei ohne Marker den Ordner „Eigene Cutlists“ und den eigenen Autor in den Einstellungen mit der Testdatei abgleichen.
2. Schnittgrenzen auf Keyframes verschieben und die Cutlist am selben Pfad speichern. Die reguläre Überschreibabfrage muss erscheinen. Mit „Nein“ soll der gespeicherte Stand erhalten bleiben. Mit „Ja“ speichern, die Cutlist erneut laden und die geänderten Grenzen kontrollieren.
3. Mit einer fremden Vorlage und einer Cutlist anderer Qualität beziehungsweise Bildrate gegenprüfen. Beim Versuch, den geladenen Pfad zu überschreiben, soll CAN jeweils „Bitte unter einem anderen Namen speichern“ anzeigen.
