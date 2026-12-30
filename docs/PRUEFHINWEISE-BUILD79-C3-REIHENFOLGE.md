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
- WPF-Tests prüfen die echten Dialoge und visuellen Eigenschaften sowie die gemeinsame Drop- und Einfügelogik. Der physische Mausdrag einschließlich Scrollrand/Escape wurde zunächst nicht per nativer Mausautomation geprüft. Am 30.12.2026 bestätigte der Anwender die persönliche Praxisabnahme dieser Funktionen ausdrücklich.

## Persönliche Abnahme C3 (30.12.2026)

Der Anwender hat alle sechs persönlichen Prüfpunkte für die Prüffassung auf Funktionscommit 456ce202e9dcf05f0ef7348e73d9e456d955011f ausdrücklich erfolgreich bestätigt:

| Nr. | Persönlich geprüfter Ablauf | Ergebnis |
| --- | --- | --- |
| 1 | Schnellbausteine per Drag & Drop verschieben | Bestanden |
| 2 | Reihenfolge nach Neustart und im Erzeugungsdialog erhalten | Bestanden |
| 3 | Autorenfavoriten direkt bearbeiten und verschieben | Bestanden |
| 4 | Editierbare Beispielnamen und Hinweistexte | Bestanden |
| 5 | Escape-Abbruch und Scrollen während des Ziehens | Bestanden |
| 6 | Hellgrüne Favoritenzeilen bei lokalen und Server-Cutlists | Bestanden |

**Persönliche Abnahme: 6/6 bestanden.** Bedienung und optische Darstellung ausdrücklich akzeptiert; keine weiteren Änderungswünsche für C3. Die automatisierten 708/708 Tests bleiben der separate technische Nachweis. Nicht ausdrücklich persönlich geprüfte Sonderfälle (z. B. leeres Favoritenprofil, Duplikat- und Fremdlisten-Drop-Schutz) bleiben technisch nachgewiesen; keine zusätzliche persönliche Abnahme behauptet. C1 finale Setup-/Paketprüfung bleibt separat offen.

**C3 abgeschlossen.** Keine Veröffentlichung, keine Installation, kein Merge nach main. C4 und C5 bleiben zurückgestellt. [Abschlussnachweis](ABNAHMESTAND-BUILD79-C3-ABSCHLUSS-20261230.md).

## Portable- und Integritätsnachweis

- Portable: artifacts/prueffassung-2.0.0-build79-c3-reihenfolge/Portable/CutAssistantNext.App.exe, Dateiversion 2.0.0.79.
- Vorherige Portable: 686/686 SHA-256 bestätigt. Vorhandene 106 Motor-Dateien, drei CAN-Kernbibliotheken und vier libmpv-Dateien byteidentisch, keine fehlende Vorgängerdatei.
- Neue Portable: 688 Dateien. Versioniertes Portable-ZIP als Prüffassung, kein finales Setup-/Release-Paket. Die detaillierten TRX und Hashnachweise liegen im Prüfungsordner.
