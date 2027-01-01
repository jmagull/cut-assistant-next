# Cut Assistant Next 2.0 – Installation, Upgrade und Portable

Stand: Build 79 (2.0.0.79), endgültige Release-Freigabe vom 01.01.2027. Die persönliche Funktions- und Paketabnahme (Arbeitsrechner und Windows-11-VM) ist vollständig abgeschlossen. Der veröffentlichte Build 77 bleibt unverändert.

## Voraussetzungen
- Windows 11 x64, **.NET 10 Desktop Runtime x64** und Microsoft Visual C++ v14 Redistributable x64.
- Mitgeliefert: libmpv 0.41.0 und otr-can 0.1.7 einschließlich otr-can Light. GPAC/MP4Box, FFmpeg/ffprobe (aus demselben Build) und FFMS2 separat einrichten. [Werkzeugübersicht](BUILD63-WERKZEUGE.md).
- Beide Pakete verwenden dasselbe CAN-Benutzerprofil. Für getrennte Tests ein separates Windows-Konto oder eine VM verwenden. Keine Windows-10-Kompatibilitätszusage.

## Setup neu installieren oder aktualisieren
1. CAN, Spotlight-CAN und Kontrollplayer schließen; laufende Schnitte abwarten.
2. `Get-FileHash .\CutAssistantNext-2.0.0-build79-Setup.exe -Algorithm SHA256` mit der Prüfsummenliste desselben Paketsatzes vergleichen.
3. Setup öffnen, Upgradeabfrage für vorhandene reguläre Build-77-Installation prüfen und den Assistenten durchgehen. Standardpfad: `C:\Program Files\Cut Assistant Next`.
4. Start → Cut Assistant Next → Cut Assistant Next öffnen. Kopfzeile **2.0 / Build 79**, EXE- und Setup-Dateiversion **2.0.0.79**.
5. Vorhandene Standardordner, Werkzeugpfade, Fensterpositionen, Cutlist-Einstellungen, Favoriten, Schnellbausteine und Tastenkürzel kontrollieren. Bestehende Werkzeugpfade werden nicht eigenmächtig geändert.

Für die Deinstallation Windows-Einstellungen → Apps → Installierte Apps → Cut Assistant Next → Deinstallieren wählen. Ältere getrennte Prüffassungen besitzen eigene Einträge. Keine Aufnahmen oder Cutlists löschen.

## Portable
1. Prüfsumme von `CutAssistantNext-2.0.0-build79-Portable.zip` mit der zugehörigen SHA-256-Liste vergleichen.
2. Vollständig in einen separaten frischen Ordner entpacken; `CutAssistantNext.App.exe` starten. `tools\otr-can` und alle übrigen Dateien zusammen belassen. Die Programmdatei bleibt unverändert benannt.
3. Version, Start und Einstellungen prüfen; die tatsächliche installierte/entpackte Programmablage gegen das Dateimanifest prüfen (siehe [Paketabnahme](PRUEFANLEITUNG-BUILD79-PAKET.md)).
4. [Nutzeranleitung](NUTZERANLEITUNG.md) und Lizenzinformationen im Programmordner unter `third-party` bzw. `tools\otr-can` beachten.

Die historischen Build-77-Paketdateien `CutAssistantNext-2.0.0-win-x64-Setup.exe` und `CutAssistantNext-2.0.0-win-x64.zip` behalten ihren Namen und ihre Prüfsummen. Kein Vermischen der Paketsätze.
