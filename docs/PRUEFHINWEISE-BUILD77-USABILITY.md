# Build 77 – Zwei Usability-Korrekturen

27.12.2026 · Unveröffentlichte Prüffassung 2.0.0.77 · Basis `2367e207bd962054b7bd29bb9009e32f8613718e`.

Die Upload-Korrektur ist vom Anwender persönlich erfolgreich getestet und abgenommen. Die bisherigen Motoren, Batch-CAN- und Cutlist-Funktionen bleiben unverändert.

## Änderungen

- Der Dateiname im Statuskasten verwendet ein rahmenloses, transparentes, schreibgeschütztes Textfeld mit derselben Textbindung (nur Anzeige), Textfarbe und Umbruch. Teil- und Vollauswahl sowie Strg+C verwenden die WPF-Textbedienung. Kein neuer Eintrag in der Tab-Reihenfolge. Die vorhandene Tastenkürzel-Logik behandelt den Textfokus wie andere Textfelder; bei der Schnittbedienung greifen die vorhandenen Kürzel unverändert.
- Der Tastenkürzel-Dialog speichert die Breiten von Gruppe, Funktion, Standard und Belegung zusammen mit seiner eigenen Fenstergeometrie (`shortcut-window-settings.json` im CAN-Einstellungsordner). Die Breiten werden unabhängig von den Belegungen gespeichert, auch bei Abbrechen. Keine Änderung des Belegungsformats, der Werkseinstellungen oder der Kürzelverwaltung. Vorhandene Installationen ohne gespeicherte Breiten nutzen das bisherige Layout; ungültige Breiten fallen einzeln auf den Standard zurück. Relative WPF-Spaltenbreiten bleiben relativ, feste Breiten bleiben fest.

## Technischer Nachweis

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build 2.0.0.77 | Bestanden, 0 Fehler; 7 bekannte NU1900-Warnungen (NuGet-Sicherheitsdatenquelle nicht erreichbar) |
| Gezielte automatisierte Tests | **184/184 bestanden**, 0 fehlgeschlagen, 0 übersprungen (Tastenkürzel, Layouts, Geometrie, Einstellungen) |
| Neue Tests | Dateiname nach Medienanalyse, Teil- und Vollauswahl, Kopierbefehl verfügbar, kein Ausschneiden, Strg+C nicht abgefangen, bestehender Keyframe-Sprung. Spaltenbreiten nach Abbrechen erneut öffnen und aus gespeicherten Werten neu laden; geänderte Belegungen nicht übernehmen, bestehende Belegungsdatei unverändert. Standardbreiten bei älteren bzw. ungültigen Layoutdaten, relatives Spaltenmaß bleibt erhalten. |
| Vollständiger Regressionstest | Nicht erneut durchgeführt (gezielte Tests beauftragt); früherer vollständig grüner Gesamtregressionsnachweis bleibt offen. |
| Persönliche Abnahme | Dateiname markieren und kopieren persönlich erfolgreich und abgenommen (27.12.2026). Spaltenbreiten in der Erstprüfung nach Ziehen, Speichern und vollständigem CAN-Neustart nicht erfolgreich. Die ursprünglichen automatisierten Spaltentests prüften programmatisch gesetzte Breiten, nicht die tatsächliche WPF-Layoutberechnung nach Ziehen. **Nachkorrektur auf Funktionscommit `882d5d1`:** Speicherung nach CAN-Neustart persönlich erfolgreich und abgenommen. [Gezielte Nachkorrektur](PRUEFHINWEISE-BUILD77-SPALTENBREITEN.md). |

## Persönliche Kurzabnahme

1. Video laden. Dateinamen im hellblauen Statuskasten mit der Maus teilweise und vollständig markieren, per Strg+C kopieren und in einen Texteditor einfügen. Name darf nicht editierbar sein; Erscheinungsbild und Umbruch prüfen. Zur Schnittbedienung zurückwechseln und gewohnte Tastenkürzel probieren.
2. Einstellungen → Tastenkürzel öffnen. Alle vier Spalten nach Wunsch verbreitern oder verkleinern. Testweise eine Belegung ändern, dann **Abbrechen**. Dialog erneut öffnen: Spaltenbreiten bleiben, die vorige Belegung ist erhalten. CAN neu starten und erneut prüfen. Eine regulär bewusst gespeicherte Belegung muss weiterhin funktionieren.

Lokale Portable-Prüffassung, ZIP, Git-Bundle und SHA-256-Nachweise unter `artifacts/prueffassung-2.0.0-build77-usability`. EXE: `Portable\CutAssistantNext.App.exe`. Build 76, main und GitHub-Veröffentlichung bleiben unverändert; kein weiterer Checkout.
