# Build 79 – C3-Nachkorrektur: Reihenfolge, Beispiele und Favoritenzeilen

Stand 30.12.2026. Ausgangsbasis a4dfdfdb7f0c527c34af8dfb8d551f6572e9f2da. Die frühere C1/C3-Prüffassung bleibt erhalten. Keine Änderung der Schnittmotoren, an Suche, Trefferreihenfolge, Batch-CAN oder Aufnahmeidentität.

## Änderungen

- Beide Einstellungslisten verwenden denselben Ziehgriff ⠿. Nur der Griff startet nach Überschreiten der Mausbewegungsschwelle das Verschieben; Eingabefelder und Plus-/Minus-Aktionen bleiben erhalten. Vor/zwischen/nach den Zeilen erscheint eine blaue Einfügemarkierung. Lange Listen können nahe dem Viewportrand scrollen. Loslassen innerhalb derselben Liste übernimmt die neue Reihenfolge; Abbruch, ungültiges Ziel, gleichbleibende Position und Ziehen in die jeweils andere Liste verändern die ursprüngliche Liste nicht. Speichern persistiert die Reihenfolge; Abbrechen des Einstellungsdialogs verwirft Änderungen. Schnellbausteine werden in dieser Reihenfolge als Schaltflächen angeboten.
- Yoda, LukeSkywalker und ObiWan sind nun echte editierbare Beispieltexte. Ein bisher uninitialisiertes leeres Favoritenprofil erhält die Beispiele einmalig beim Öffnen, wirksam erst durch Speichern. Frühere leere Listen der Platzhalter-Fassung lassen nicht erkennen, ob sie absichtlich leer waren; sie zeigen einmalig die Beispiele, ohne das Profil automatisch zu verändern. Individuell vorhandene Namen werden nicht überschrieben oder durch Beispiele aufgefüllt. Nach erstmaligem Speichern verhindert FavoriteAuthorsInitialized, dass eine bewusst leere Liste erneut gefüllt wird. Leere/duplizierte Namen weiterhin beim Speichern ignorieren.
- Beide fachlich gewünschten Hinweistexte stehen in der Favoritenrubrik. Beide Suchquellen: hellgrüne Zeilen #E8F7E8 bei Favoriten, dunkelgrüne/fette Autorennamen; aktive Auswahl hat Vorrang, bei aktiver Auswahl bleibt die lesbare hellgrüne Autorenschrift erhalten. Andere Treffer, Gruppierung, bisherige Ergebnissortierung und bewusste Auswahl bleiben unverändert.

## Technische Nachweise

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen, Exitcode 0, ohne Restore, NuGetAudit=false.
- Erste gezielte C3-Prüfung: 19/20 bestanden; ein Test machte eine fehlende WPF-Änderungsbenachrichtigung für eine programmatische Textänderung sichtbar. Korrigiert durch INotifyPropertyChanged in EditableCutlistText. Erster TRX bleibt als Nachweis erhalten.
- Korrigierte gezielte C3-Prüfung: **20/20 bestanden**, keine Fehler/übersprungenen Tests. Beide Listen inkl. sichtbarem Griff, Einfügemarkierung, Verschiebe-/Abbruchlogik, ungültiger Ziele, Duplikatidentität, Reihenfolge beim JSON-Neuladen und im tatsächlichen Erzeugungsdialog, editierbare Beispiele, unveränderte vorhandene Favoriten, leere Liste, grün/fette Autoren und hellgrüne Zeilen in beiden Quellen, Auswahlvorrang.
- Gezielte Regression: **708/708 bestanden** (697 App, 5 Cutlists, 6 Core), 0 Fehler, 0 übersprungen; die 20 gezielten Fälle sind darin enthalten und nicht zusätzlich addiert. A1–A7, B und C1/C3 im bisherigen gezielt getesteten Umfang; keine vollständige Release-Regression.
- WPF-Tests prüfen die echten Dialoge und visuellen Eigenschaften sowie die gemeinsame Drop- und Einfügelogik. Der physische Mausdrag einschließlich Scrollrand/Escape bleibt Teil der persönlichen Abnahme, nicht als bereits persönlich oder per nativer Mausautomation geprüft ausgewiesen.

## Kompakte persönliche Nachprüfung (offen)

1. Schnellbausteine: Teil 2 hinter Teil 1 ziehen; blaue Einfügeposition sichtbar, Reihenfolge auch nach CAN-Neustart und im Cutlist-Erzeugungsdialog korrekt, Plus/Minus und Texte erhalten.
2. Autorenfavoriten: vorhandene Namen direkt bearbeiten, per Ziehgriff hoch/herunter verschieben, +/− prüfen und speichern. Neue bzw. bisher leere uninitialisierte Liste zeigt editierbare Beispielnamen und die beiden Hinweistexte. Vorhandene individuelle Namen bleiben erhalten; bewusst leer speichern und erneut öffnen.
3. Bei laufendem Ziehen Escape drücken bzw. außerhalb der eigenen Liste loslassen; keine Änderung. Bei langen Listen am Rand scrollen lassen. Einstellungsänderung mit Abbrechen verwerfen.
4. Eine Suche mit lokalen und Server-Favoriten ausführen: vollständige hellgrüne Zeile samt dunkelgrün/fettem Autor; aktive Auswahl sichtbar, normale Treffer unverändert, keine automatische Vorauswahl oder neue Sortierung.
5. C1-Namenskonvention weiterhin korrekt; die vorige C1/C3-Abnahme bleibt im tatsächlich geprüften Umfang maßgeblich. Keine neue Setup-Erstellung.

Persönliche Abnahme offen; noch keine Veröffentlichung, keine Installation, kein Merge nach main. C4 und C5 bleiben zurückgestellt.

## Portable- und Integritätsnachweis

- Portable: artifacts/prueffassung-2.0.0-build79-c3-reihenfolge/Portable/CutAssistantNext.App.exe, Dateiversion 2.0.0.79.
- Vorherige Portable: 686/686 SHA-256 bestätigt. Vorhandene 106 Motor-Dateien, drei CAN-Kernbibliotheken und vier libmpv-Dateien byteidentisch, keine fehlende Vorgängerdatei.
- Neue Portable: 688 Dateien. Versioniertes Portable-ZIP als Prüffassung, kein finales Setup-/Release-Paket. Die detaillierten TRX und Hashnachweise liegen im Prüfungsordner.
