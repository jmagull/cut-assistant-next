# Cut Assistant Next 2.0.0.73 – Automatische Power-User-Anordnung

**Technischer Umsetzungsbericht vom 28.11.2026**

## Änderung im Hauptfenster

Build 72 stellte beim Start die gespeicherten Fenstergrenzen bereits korrekt wieder her. Das synchrone Größenereignis der äußeren WPF-ScrollViewer-Fläche konnte dennoch die vorherige Viewport-Breite an die Layoutentscheidung liefern. Der [Untersuchungsbericht](POWER-USER-FENSTERGEOMETRIE-BUILD72-UNTERSUCHUNG-20261128.md) dokumentiert den zeitlichen Ablauf und den Ausgangsfall.

In Build 73 melden der erste WPF-Layoutdurchlauf, Änderungen der äußeren Inhaltsfläche, Fensterzustand, DPI sowie die Marker- und Schnittwerkzeugmessung denselben Dispatcher-Auftrag mit Priorität `Loaded` an. Mehrere Meldungen vor der nächsten Ausführung werden zusammengefasst. Im äußeren `ScrollChanged` zählen nur aktualisierte Viewport-Maße des Haupt-ScrollViewers selbst. Das Scrollen und Ereignisse aus der inneren Schnittliste erfordern über diesen Handler keine Layoutentscheidung. Video und Cutlist verwenden die bestehenden Ladepfade. Auswirkungen auf den Viewport werden über denselben WPF-Ablauf bewertet.

Die Entscheidung verwendet positive, endliche WPF-Viewport-Maße. Die gespeicherte Auswahl bestimmt die gewünschte Ansicht. Die wirksame Ansicht richtet sich nach dem Platzangebot.

| Situation | Wirksame Ansicht |
| --- | --- |
| Standard gewählt | Standard, ohne Verbreiterungshinweis |
| Maße stehen noch aus | Vorherige wirksame Anordnung bis zur nächsten verwendbaren Messung |
| Power-User 1 gewählt und mindestens 1.100 DIP im Viewport | Power-User 1 |
| Power-User 2 gewählt, mindestens 1.100 DIP im Viewport und vier Schnittmarker passen | Power-User 2 |
| Power-User gewählt und eine Bedingung fehlt | Standard mit bestehendem Verbreiterungshinweis |

Eine Änderung des Viewports löst bei Bedarf eine Folgemessung aus. Wenn die gewünschte Ansicht bei gleicher Fläche ihre eigene vertikale Scrollbar benötigt und dadurch zu wenig Platz hat, kann der breitere Viewport der Standardansicht allein den direkten Wiederholungsversuch nicht auslösen. Änderungen der Fensterfläche oder übrigen Messbedingungen ermöglichen einen neuen Versuch. Die Markerbreite stammt aus Messungen mit eingesetzter Power-User-2-Markerreihe. Dadurch bleibt die letzte gültige Breite beim Rückfall erhalten. Spalten und Höhen werden nur bei einer Abweichung gesetzt.

Das Layout verschiebt die vorhandenen Schnittwerkzeuge über die bisherige Anordnungslogik. Die Schnittliste und der Videohost behalten ihre Einbindung. Die gemeinsame Fensterplatzierung, ihre 28 Kennungen, der Fensterkatalog, `AGENTS.md` und der Architekturtest stammen unverändert aus Build 72. Die Darstellungsdatei verwendet im regulären Betrieb denselben Pfad. Die automatisierten WPF-Starts verwenden dafür den bereits vorhandenen isolierten Testprofilordner.

## Reproduzierbare Prüfung

Die neuen WPF-Regressionen zeigen das echte Hauptfenster mit gespeicherten Einstellungen an und warten auf die normalen Dispatcher-Ereignisse. Sie prüfen beide Varianten mit normalen und maximierten Grenzen, die Schwelle bei 1.099, 1.100 und 1.101 DIP, die Reaktion auf eine Scrollbar bei unveränderter Fensterbreite, die Stabilisierung bei automatischem Scrollbar-Wechsel und die Rückkehr zur gewählten Ansicht. Der Markertest prüft zusätzlich den Tabelleneintrag, die Sortierung, die Auswahl, die Bearbeitung der ausgewählten Schnittkante und den HWND des Videohosts. Die bisherigen Pixelprüfungen der Keyframe-Tasten verwenden eine explizit sichtbare Testgruppe, damit ihre Lage unabhängig vom zeitlichen Ablauf der Medienbindung verglichen werden kann. Die Messgrenzen dieser Prüfungen bleiben identisch.

Die QA-Nachweise enthalten den direkten Vergleich mit der archivierten Build-72-App und einen lokalen synthetischen MP4-/Cutlist-Fall. Der lokale Import verwendet Parser, fachliche Importprüfung und Übernahme des gebundenen Schnittplans. Die persönliche Sichtprüfung des modalen Importablaufs gehört zur Windows-11-Abnahme. [Paketbericht und Prüfprotokolle](../PAKETBERICHT.md) · [Windows-11-Abnahme](WINDOWS-11-ABNAHME-2.0.md)

