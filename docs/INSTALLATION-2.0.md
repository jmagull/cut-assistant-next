# Cut Assistant Next 2.0 – Installation, Upgrade und Portable

Stand: Build 77 (2.0.0.77), endgültige Release-Freigabe am 27.12.2026 nach erfolgreicher persönlicher Setup- und Portable-Abnahme. Die folgende Anleitung gilt für den finalen Paketsatz. Die bisherigen Build-77-Portable-Prüffassungen und der frühere Build 76 sind davon getrennt.

**Namenskonvention ab Build 79 (noch nicht veröffentlicht):** Setup CutAssistantNext-2.0.0-build79-Setup.exe, Portable CutAssistantNext-2.0.0-build79-Portable.zip. Die Versions- und Buildkennung stammt aus der tatsächlich gebauten Anwendung. In künftigen Paketsätzen die jeweils gleichnamigen Einträge in SHA256SUMS.txt verwenden, beispielsweise Get-FileHash mit dem neuen Setup-Dateinamen. Die nachfolgenden historischen Dateinamen des veröffentlichten Build 77 bleiben weiterhin gültig. Die Programmdatei heißt in allen Fassungen unverändert CutAssistantNext.App.exe.

## Voraussetzungen

- Windows 11 x64, .NET 10 Desktop Runtime x64 und Microsoft Visual C++ v14 Redistributable x64.
- Das Paket enthält libmpv 0.41.0 und den Schnittmotor otr-can 0.1.7 mit regulärem Modus und otr-can Light. Die separat installierten Werkzeuge GPAC/MP4Box, FFmpeg, ffprobe und FFMS2 in CAN einrichten. Die Zuordnung steht in der [Werkzeugübersicht](BUILD63-WERKZEUGE.md).

## Setup neu installieren oder aktualisieren

1. CAN, Spotlight-CAN und den Kontrollplayer schließen und laufende Schnitte abwarten.
2. Die SHA-256-Prüfsumme der Setup-EXE mit `SHA256SUMS.txt` aus demselben Paketsatz vergleichen. In PowerShell liefert `Get-FileHash .\CutAssistantNext-2.0.0-win-x64-Setup.exe -Algorithm SHA256` den Wert.
3. Das Setup öffnen und den Assistenten durchgehen. Der reguläre Installationsordner ist `C:\Program Files\Cut Assistant Next`. Das Setup fragt bei einem regulär installierten Vorgänger vor dem Upgrade nach.
4. CAN über **Start → Cut Assistant Next → Cut Assistant Next** öffnen. Die Anwendung zeigt **2.0**, die Dateiversion des Build-77-Paketsatzes lautet **2.0.0.77**. Die Hauptfenster-Kopfzeile zeigt **Build 77**. Für den bereits veröffentlichten Build 76 lauten diese Angaben weiterhin 2.0.0.76 und Build 76.
5. In **Einstellungen** Standardordner, Werkzeuge und Tastenkürzel kontrollieren. Das Programm verwendet weiterhin das Benutzerprofil der angemeldeten Person. Vorhandene Fenstereinstellungen werden aus den bisherigen Dateien übernommen.

Für eine Deinstallation **Windows-Einstellungen → Apps → Installierte Apps → Cut Assistant Next** öffnen und **Deinstallieren** wählen. Getrennt installierte ältere Prüffassungen haben eigene Einträge. Die [Windows-11-Abnahmeanleitung](WINDOWS-11-ABNAHME-2.0.md) führt durch die Prüfung von Neuinstallation, Upgrade und Deinstallation.

## Portable starten

1. Die SHA-256-Prüfsumme von `CutAssistantNext-2.0.0-win-x64.zip` mit der Prüfsummenliste vergleichen.
2. Den gesamten ZIP-Inhalt in einen eigenen Ordner entpacken und dort `CutAssistantNext.App.exe` öffnen. Den Unterordner `tools\otr-can` und die übrigen Dateien zusammen mit der Anwendung belassen.
3. Die normale und die portable Fassung verwenden dasselbe CAN-Benutzerprofil. Für einen vollständig getrennten Test ein eigenes Windows-Benutzerkonto oder eine Test-VM verwenden.
4. Die [Nutzeranleitung](NUTZERANLEITUNG.md) beschreibt MP4Box, otr-can, Spotlight-CAN, Batch-CAN und Script-CAN. Lizenzinformationen liegen im Programmordner unter `third-party` und beim Schnittmotor unter `tools\otr-can`.
