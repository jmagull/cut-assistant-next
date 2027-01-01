# Build 79 – persönliche Paketabnahme (Arbeitsrechner und Windows-11-VM)

Stand: 31.12.2026. **Nur Paket-/Upgrade-/Startprüfungen**; bereits persönlich abgenommene Funktionen nicht umfassend wiederholen. Keine Veröffentlichung ohne ausdrückliche Freigabe.

## Vorab
- [ ] Aus dem eindeutigen Build-79-Paketordner in einer regulären PowerShell `pwsh -NoProfile -File .\Test-Can79Package.ps1` ausführen. Alle SHA-256-Prüfsummen, Setup-Version und sämtliche ZIP-Einträge müssen stimmen. Keine Installation wird dabei ausgelöst.

## Arbeitsrechner – Upgrade von Build 77
- [ ] CAN schließen, laufende Aufträge beenden. `CutAssistantNext-2.0.0-build79-Setup.exe` aus dem geprüften Ordner starten und ausdrückliche Upgradeabfrage bestätigen; regulärer Pfad/Startmenü und optionaler Desktop-Eintrag wie gewünscht.
- [ ] CAN starten: Kopfzeile 2.0 / Build 79, EXE-Dateiversion 2.0.0.79. Vorhandene Einstellungen, Fenstergrößen/-positionen, Cutlist-/Namensvorgaben, Tastenkürzelspalten und Werkzeugpfade kontrollieren; keine ungefragte Rücksetzung.
- [ ] `pwsh -NoProfile -File .\Test-Can79Package.ps1 -ProductDir 'C:\Program Files\Cut Assistant Next'` aus dem Paketordner. Erwartung: alle Manifestdateien und App-Version stimmen; zusätzliche Installations-/Deinstallationsdateien werden nicht gelöscht oder bewertet.

## Windows-11-VM – Portable und Setup
- [ ] Optional VM-Snapshot erstellen; Voraussetzungen .NET 10 Desktop Runtime x64 und Visual C++ v14 Redistributable x64 vorhanden. ZIP vollständig in einen separaten frischen Ordner entpacken; `CutAssistantNext.App.exe` starten. Build-79-Anzeige und Einstellungs-/Werkzeugdialoge prüfen.
- [ ] `pwsh -NoProfile -File .\Test-Can79Package.ps1 -ProductDir 'C:\Pfad\zum\entpackten\Portable'`. Alle Manifestdateien und Dateiversion müssen stimmen.
- [ ] In VM reguläre Neuinstallation (oder Upgrade, wenn Build 77 vorhanden), Start, Einstellungen und Programmablage mit demselben Prüfskript kontrollieren. Danach Deinstallation über Windows-Einstellungen prüfen. Keine Film- oder Cutlist-Dateien löschen.
- [ ] Ergebnisse, konkrete Fehler und gegebenenfalls Anzahl bestätigter Manifestdateien melden.

Setup und Portable verwenden dasselbe Profil innerhalb eines Windows-Kontos. Kein echter Upload, keine erneute Realfilm-Vollregression, keine erneute künstliche Sonderfallprüfung nötig. Den Status der persönlichen Paketabnahme erst nach ausdrücklicher Rückmeldung ändern.

## Abschluss 01.01.2027
Die persönliche Paketabnahme ist im vom Anwender ausdrücklich bestätigten Umfang vollständig abgeschlossen. Die obige historische Checkliste bleibt als Prüfvorlage erhalten; der [finale Abnahmenachweis](ABNAHMESTAND-BUILD79-RELEASE-20270101.md) enthält die tatsächlich gemeldeten Ergebnisse. Zentrale Paketablage: artifacts/release-2.0.0-build79. Keine Wiederholung erforderlich.
