# Build 77 – Nachkorrektur der Spaltenbreiten im Tastenkürzel-Dialog

Unveröffentlichte Prüffassung 2.0.0.77 · Basis `7e961491783d1a20c69ccecdf08c5221a0c79707`.

## Persönliche Erstabnahme

Der Anwender hat das Markieren und Kopieren des Dateinamens im Statuskasten erfolgreich geprüft und abgenommen. Die Kopierfunktion bleibt unverändert. Spaltenbreiten nach individuellem Ziehen, „Speichern“, vollständigem Beenden und Neustart von CAN stimmten in der Erstprüfung nicht mehr mit der vorherigen Darstellung überein. Nach der unten dokumentierten Korrektur bestätigte der Anwender am 27.12.2026, dass die Speicherung nach CAN-Neustart einwandfrei funktioniert. Beide Usability-Korrekturen sind damit persönlich abgenommen.

## Ursache und Gegenlauf

In der bisherigen Implementierung wurde `DataGridColumn.Width` mittels `DataGridLengthConverter` gesichert. Bei einer Sternspalte – standardmäßig „Funktion“ – bezeichnet `Width.Value` das relative Gewicht, nicht ihre sichtbare Breite. Der WPF-Header-Resize kann dieses Gewicht auch nach manuellem Ziehen beibehalten; eine spätere Layoutberechnung verteilt den verfügbaren Platz erneut. Der neue Test verwendet die WPF-Spaltengriffe (DragStarted, DragDelta, DragCompleted) und die tatsächliche Schaltfläche „Speichern“. Im Gegenlauf ohne Nachkorrektur (nur isolierter Speicherpfad für den Test) blieb die Breite der Funktionsspalte als `0.7838616714697406*` in der Datei erhalten. Der Test scheiterte erwartungsgemäß an der Anforderung einer festen Breite. Der zuvor grüne Test hatte nur programmatisch gesetzte Spaltenmaße und noch nicht gerenderte wiedergeöffnete Dialoge geprüft.

Die im persönlichen Windows-Profil gespeicherte Layoutdatei ist in der Ausführungsumgebung nicht lesbar; es wurde keine persönliche Einstellungsdatei geändert. Die technische Reproduktion fand mit demselben Dialog und einem isolierten Testprofil statt.

## Korrektur

Beim Sichern der Dialoggeometrie wird die Layoutberechnung abgeschlossen und für jede der vier benannten Spalten die tatsächlich dargestellte `ActualWidth` als fester, kulturunabhängig gespeicherter Wert in geräteunabhängigen WPF-Einheiten erfasst. Beim nächsten Öffnen werden diese Werte wieder als feste Spaltenbreiten gesetzt. Relative oder fehlende Werte aus früheren Einstellungen bleiben lesbar und können beim nächsten Schließen in feste Werte überführt werden. Der Anwender muss die gewünschte Darstellung mit der korrigierten Fassung gegebenenfalls einmal neu einstellen, da die früher tatsächlich dargestellte Breite in einem Sternwert nicht enthalten war. Bei veränderter Fensterbreite bleiben die Grenzen der gespeicherten Spalten erhalten; wenn nötig kann die Tabelle horizontal gescrollt werden. Der Standard beim allerersten Öffnen ohne vorhandene Breiten bleibt unverändert.

Die Breiten werden weiterhin unabhängig von Änderungen der Tastenbelegungen in `shortcut-window-settings.json` gespeichert; Abbrechen verwirft Belegungsänderungen. Die Tastenkürzel-Verwaltung selbst bleibt unverändert; zur Prüfung des wirklichen Speichern-Klicks wird ausschließlich im Test ein separater Pfad für die Belegungsdatei angegeben.

## Technischer Nachweis

| Prüfung | Ergebnis |
| --- | --- |
| Gegenlauf vor Nachkorrektur | Erwartet fehlgeschlagen: eine relative Sternbreite gespeichert, 1 gezielter Test. |
| Release-Build 2.0.0.77 | Bestanden, 0 Fehler; 7 bekannte NU1900-Warnungen (NuGet-Sicherheitsdatenquelle nicht erreichbar). |
| Gezielte automatisierte Tests | **130/130 bestanden**, 0 fehlgeschlagen, 0 übersprungen (Spaltengriffe, Speichern, Tastenkürzel, Fenstergeometrie, Einstellungen incl. Kopierfunktionsregression). |
| Neuer Regressionstest | Nach Ziehen aller vier Spaltengriffe und „Speichern“ werden die gemessenen Breiten mit der Layoutdatei verglichen. Ein neu erstellter, vollständig gerenderter Dialog mit neu geladenen Einstellungen stellt die vier Breiten und Spaltengrenzen innerhalb 0,5 WPF-Einheiten wieder her. Auch bei Verbreiterung des Fensters bleiben diese Werte erhalten. Die gesicherte Tastenbelegung wird korrekt geladen. Vorhandener Abbrechen-Test sichert die getrennte Behandlung weiter ab. |
| Vollständiger Regressionstest | Nicht erneut durchgeführt (gezielte Funktionsprüfung beauftragt). Früherer vollständig grüner Gesamtregressionsnachweis bleibt offen. |
| Persönliche Abnahme | **Erfolgreich, abgenommen (27.12.2026):** Spaltenbreiten nach CAN-Neustart einwandfrei; Kopierfunktion bereits abgenommen. Optionaler Abbrechen-Sonderfall nicht gesondert persönlich berichtet, automatisierter Nachweis erhalten. |

## Persönliche Nachabnahme

1. Mit der neuen Prüffassung Einstellungen → Tastenkürzel öffnen. Gewünschte Grenzen der vier Spalten einmal einstellen und „Speichern“ anklicken.
2. CAN vollständig schließen, dieselbe Prüffassung starten und den Dialog erneut öffnen. Die Spaltengrenzen müssen mit der gewählten Darstellung übereinstimmen.
3. Optional Breiten nochmals ändern und „Abbrechen“ anklicken: Beim Wiederöffnen bleiben die Breiten, die Tastenbelegungen bleiben unverändert, sofern nicht bewusst gespeichert.

Portable-Prüffassung unter `artifacts/prueffassung-2.0.0-build77-spaltenbreiten/Portable/CutAssistantNext.App.exe`; ZIP, Git-Bundle und SHA-256-Nachweise im zugehörigen Prüffassungsordner. Kein weiterer Checkout, keine Änderung an Build 76 oder main, keine Veröffentlichung.
