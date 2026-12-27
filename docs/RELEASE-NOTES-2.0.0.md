# Cut Assistant Next 2.0.0 Build 77

Stand 27.12.2026 – **endgültig zur Veröffentlichung freigegeben.** Die persönliche Funktions-, Setup- und Portable-Abnahme ist erfolgreich abgeschlossen. Build 76 und frühere Releases bleiben unverändert erhalten.

## Neuerungen gegenüber Build 76

### Verständliche Entscheidungen bei Ton- und Bildzeitfehlern

- Einheitlicher Entscheidungsdialog für Einzelschnitt und Batch-CAN. Bei geeigneten Tonfehlern bietet otr-can Light **Fehlerhafte Tonspur abwählen – framegenauer Schnitt mit otr-can Light** oder **Alle Tonspuren behalten – keyframebasierter Schnitt mit MP4Box** an. Betroffene und verbleibende Spuren werden benannt, nur tatsächlich verfügbare Alternativen angezeigt. Die Arbeitskopie mit ausgewählten Tonspuren wird streng auf Paket- und Zeitstempelidentität geprüft. Bei nachgewiesen konstanten 50 fps ist dafür auch das 20-ms-Raster unterstützt. Keine automatische Abwahl, Zeitstempelreparatur oder Motorumschaltung.
- Bei eindeutig klassifizierten doppelten oder rückwärts laufenden FFMS2-Bildzeiten bricht otr-can bzw. otr-can Light weiterhin sicher ab. Wenn eine geeignete zeitliche Grundlage und alle technischen Voraussetzungen vorliegen, lässt CAN **Mit MP4Box schneiden** ausdrücklich wählen. Die Schnittbereiche bleiben erhalten. MP4Box arbeitet keyframebasiert und repariert vorhandene Ton- oder Bildzeitfehler nicht; Schnittgrenzen können abweichen. Bild, Ton, Synchronität und sämtliche Übergänge persönlich prüfen.
- **Technische Details** links, **Abbrechen** rechts; in Batch-CAN wird nach ausdrücklicher Auswahl nur der betroffene Auftrag für den nächsten Start eingereiht. Andere Aufträge bleiben unabhängig.

### Weniger Klicks – der Anwender bestimmt

- Lokale und Server-Cutlists melden erfolgreiches Laden kurz im vorhandenen Statusbereich; die Meldung berücksichtigt eine bestätigte Bildratenumrechnung. Auch erfolgreiches Speichern wird ohne OK-Dialog bestätigt. Fehler, fachliche Hinweise, Überschreib-, Herkunfts- und Verlustschutz bleiben erhalten.
- Unter **Cutlist-Einstellungen → Batch-CAN** kann für eine unveränderte, bereits veröffentlichte Cutlist ohne lokale Kopie der Speicherstandard **Nachfragen** (Voreinstellung), **Lokal speichern** oder **Direkt einreihen** bestimmt werden. Passende lokale Cutlists haben Vorrang. Neue eigene Cutlists müssen weiterhin gespeichert werden; ungesicherte Änderungen erfordern die ausdrückliche Entscheidung. Abbrechen reiht nichts ein.
- Der Kontrollplayer bietet **Schließen** und **Schließen und freigeben**. Normales Schließen, Esc und das Fensterschließkreuz ändern den Freigabestatus nicht. Aus dem Einzelschnitt schließt das zugehörige Abschlussfenster mit; im Batch kehrt man zur Übersicht zurück. Die ausdrückliche Freigabe gilt nur für die konkret zugeordnete, unveränderte Ausgabe, ohne redundante Ja-/Nein-Abfrage. Vorherige Filme bleiben bei Schnittkorrekturen geschützt.

### Batch-CAN – persönliche Freigabe, freiwillige Serveraktionen und Übersicht

- B7: Eine tatsächlich verwendete fremde Server-Cutlist lässt sich freiwillig über **Cutlist bewerten …** bewerten. Der Dialog öffnet direkt und schließt nach bestätigtem Versand automatisch mit einer kurzen Erfolgsmeldung. Abbrechen sendet nichts; keine Bewertungsabfrage beim Film- oder Cutlist-Wechsel oder Beenden. Bewertungen und Uploads blockieren weder Freigabe noch normales Beenden, solange keine echte offene Schnittaufgabe oder Übertragung läuft.
- B8: Zuvor persönlich kontrollierte Filme in **Prüfen** mit Strg bzw. Umschalt mehrfach auswählen und über **Ausgewählte Filme als persönlich geprüft freigeben (n)** ausdrücklich freigeben. CAN prüft jede konkrete Ausgabe; fehlende, veränderte oder ungültige Ausgaben bleiben ungeprüft. Keine automatische Auswahl, Freigabe, Bewertung oder Veröffentlichung.
- Das Tableau **Schneiden | Prüfen | Entscheidung erforderlich | Fehlgeschlagen | Erledigt** zeigt freigegebene Filme in „Erledigt“ bis zum Sitzungsende. Protokoll und erneute Prüfung bleiben erreichbar. Freigegebene Filme sind grün, Entscheidungen orange, Fehler/Abbrüche dunkelrot; die Auswahl bleibt blau, neutrale Zustände und Nullwerte neutral. Neun fett dargestellte Statuszähler informieren über die laufende Sitzung. Bewertungs- und Uploadzähler steigen nur bei bestätigtem Erfolg und ohne Doppelzählung. **Entfernen** entfernt einen freigegebenen Auftrag bewusst aus der Arbeitsliste, nicht den Film oder die Cutlist.
- Freiwilliger erneuter Upload einer bewusst gespeicherten Korrektur eigener Cutlists: **Cutlist geändert – Upload möglich** erscheint bei unveränderten Schnittgrenzen und passenden Metadatenkorrekturen auch in „Erledigt“. Bei geänderten Schnittgrenzen muss der neu geschnittene Film erneut persönlich geprüft und freigegeben werden. Unveränderte oder bereits veröffentlichte Fassungen, fremde Vorlagen und frühere Servereinträge bleiben geschützt. Keine automatische oder doppelte Veröffentlichung.

### Weitere Bedienverbesserungen

- Dateiname im hellblauen Statuskasten vollständig oder teilweise markieren und mit Strg+C kopieren, ohne ihn zu verändern.
- Tastenkürzel-Dialog: Die tatsächlich dargestellten Spaltenbreiten (Gruppe, Funktion, Standard und Belegung) werden dauerhaft gespeichert. **Abbrechen** verwirft Änderungen an den Belegungen, nicht die Layoutbreiten.

## Wichtiger Anwenderhinweis zu FFmpeg und otr-can Light

Bei bestimmten Aufnahmen kann die verlustfreie Abwahl einer fehlerhaften Tonspur aufgrund versionsabhängiger Unterschiede in der FFmpeg-MP4-Verarbeitung scheitern.

Mit dem FFmpeg-Git-Build vom 21.12.2026 (`2d91dece3c`) konnte ein zuvor fehlgeschlagener Schnitt erfolgreich durchgeführt werden.

Bei entsprechenden Problemen empfiehlt sich daher ein Test mit einer aktuellen FFmpeg-Version. FFmpeg und ffprobe sollten aus demselben Build stammen.

Die vorhandenen Sicherheitsprüfungen bleiben uneingeschränkt erhalten.

Unter **Einstellungen → FFmpeg-Werkzeuge** beide EXE-Dateien aus demselben vollständigen Werkzeugpaket auswählen und die vorhandene Funktionsprüfung ausführen. Die persönliche Schnittprüfung bleibt erforderlich. Ein einzelner erfolgreich geprüfter Git-Build ist keine allgemeine Mindestversionsanforderung.

## Voraussetzungen, Abnahme und Dokumentation

Windows 11 x64, .NET 10 Desktop Runtime x64 und Visual C++ v14 Redistributable x64. Mitgeliefert: libmpv 0.41.0 und otr-can 0.1.7 einschließlich Light; FFmpeg/ffprobe, FFMS2 und GPAC/MP4Box separat einrichten. Die bekannten paket-/keyframebezogenen Grenzen der Schnittmotoren bleiben bestehen. CAN ändert keine Originalaufnahme und ersetzt bestehende Ziele nicht ohne die vorgesehenen geschützten Entscheidungen.

Die funktionale persönliche Abnahme ist abgeschlossen; nicht einzeln bestätigte Sonderfälle bleiben separat dokumentiert. Vollständiger Release-Regressionslauf: 2.708/2.708 Tests bestanden, keine Fehler oder übersprungenen Tests. Sieben NU1900-Warnungen des früheren Release-Builds betrafen die nicht erreichbare NuGet-Sicherheitsdatenquelle und nicht Compilerfehler. Der persönliche Sicherheitsdatenabgleich vom 27.12.2026 über nuget.org bestätigte 11/11 Projekte einschließlich transitiver Abhängigkeiten ohne anfällige Pakete, Warnungen oder Abruffehler (Exitcode 0). Die persönliche Paketabnahme bestätigt Setup- und Portable-Start, Installation, Einstellungen und Deinstallation; die Windows-11-VM bestätigte 637/637 installierte Manifestdateien, 8/8 Paketsatz-Prüfsummen und die Version 2.0.0.77. Die endgültige Release-Freigabe wurde am 27.12.2026 erteilt. [Sicherheitsprüfbericht](CAN-BUILD77-NUGET-SICHERHEITSPRUEFUNG-20261227.md).

[Nutzeranleitung](NUTZERANLEITUNG.md) · [Batch-CAN Build 77](BATCH-CAN-BUILD77.md) · [Persönlicher Abnahmestand](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md) · [Entwicklungs- und Prüfbericht](CAN-BUILD77-KONSOLIDIERUNG-20261227.md) · [Historische Build-76-Release-Notes](RELEASE-NOTES-2.0.md).
