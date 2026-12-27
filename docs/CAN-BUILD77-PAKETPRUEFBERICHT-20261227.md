# Cut Assistant Next 2.0 – finaler Paketprüfbericht Build 77

**Stand 27.12.2026 · 2.0.0.77 · Windows 11 x64 · noch nicht veröffentlicht.**

Finale Paketierung ausdrücklich freigegeben, persönliche Setup-/Portable-Abnahme noch ausstehend. Die veröffentlichte stabile Fassung Build 76 bleibt unverändert. Kein Merge, Push, Release-Tag oder GitHub-Release.

## Verbindlicher Stand und Verfahren

- Entwicklungsordner: C:\Users\joerg\Documents\GitHub\cut-assistant-next\artifacts\development\can-build77-cluster-a
- Branch: can/cluster-a-otr-can-light.
- Persönlich abgenommener Funktionscommit: 882d5d160c5610eff851f8d90f01f01834296c20.
- Vollständiger Regressionstest auf unverändertem Funktionscode: d1d581975fdbe0b84a7e0db283f870992d001f31.
- Paketquell-/Dokumentationscommit: 34ae2c4c4f1e50b518a9c6d77931b41b9d94f552. Nachfolgende reine Prüfberichtscommits beeinflussen die nun erzeugten Pakete nicht.
- Keine neue Kompilierung des CAN-Programms und kein Restore. Die 17 nachweislich beim grünen Release-Regressionslauf erzeugten Programmdateien wurden per SHA-256 verifiziert und direkt übernommen. Die sieben CAN-/Spotlight-Bibliotheken entsprechen einzeln den tatsächlichen App-Testbibliotheken.
- Der Default in Version.props wurde in der freigegebenen Paketierungsphase von 76 auf 77 gesetzt; die beim Regressionstest explizit mit Buildnummer 77 gebauten Dateien tragen bereits diese Version. Programm-, Test-, Motorcode und Paketabhängigkeiten unverändert.
- 266/266 Dateien der früher persönlich abgenommenen Portable-Prüffassung erneut geprüft; daraus die unveränderten Lizenz-/Motorbestände übernommen. 13/17 damalige Programmdateien sind bytegleich; die vier bereits beim Konsolidierungslauf dokumentierten Abweichungen sind nicht neu. Entscheidend für diesen Paketsatz: alle 17/17 stimmen exakt mit dem Regression-Build überein.
- Das historische allgemeine package-release.ps1 wird nicht ausgeführt: Es baut und testet erneut und erwartet einen älteren Motor. Stattdessen wurde aus dem nachweislich getesteten Bestand eine gemeinsame neue Paket-Eingabe erzeugt; das unveränderte reguläre Inno-Setup-Skript wurde mit Version 2.0.0, Build 77 und Anzeige 2.0 (Build 77) kompiliert. Keine isolierte Prüffassungs-AppId. Standardpfad und Upgrade-Schutz entsprechen dem regulären Setup.
- Die Programmdateien sind frameworkabhängig; .NET 10 Desktop Runtime x64 und Visual C++ v14 Redistributable x64 bleiben separate Voraussetzungen. Keine PDBs, kein eigenes .NET-Runtime-Paket und keine FFmpeg-, ffprobe-, MP4Box- oder FFMS2-EXE im Programmpaket.

## Pakete und Prüfsummen

Paketordner: C:\Users\joerg\Documents\GitHub\cut-assistant-next\artifacts\development\can-build77-cluster-a\artifacts\review-2.0.0-build77-20261227

| Datei | Größe in Bytes | SHA-256 |
| --- | ---: | --- |
| CutAssistantNext-2.0.0-win-x64-Setup.exe | 23253324 | 6112989888A57010F9019AAF2A482D571EC3102B394BA44D3EB54C5EE5553EDB |
| CutAssistantNext-2.0.0-win-x64.zip | 29128659 | 0C6965F48BDEBD08BD1C3E2BB7EC0F2E29B5B873C8C2024B8A544C889A513B0A |

Die gleichnamigen Build-76-Pakete liegen in getrennten unveränderten Verzeichnissen. Beide neuen Paketdateien sind ausschließlich in diesem eindeutigen Build-77-Ordner zu verwenden. Setup und App-EXE sind nicht Authenticode-signiert; SHA-256-Abgleich bezeichnet die Integrität gegen diesen lokal dokumentierten Satz, nicht eine digitale Herausgebersignatur.

## Technische Paketprüfung

| Gegenstand | Ergebnis |
| --- | --- |
| Setup-Kompilierung | Inno Setup 7.1.0, Exitcode 0; Setup-Datei- und Produktversion 2.0.0.77 |
| App-EXE | Dateiversion 2.0.0.77, Informationsversion 2.0.0+build.77 |
| Programmdateimanifest | 637 Dateien mit SHA-256 |
| Portable-ZIP | 637/637 Einträge einzeln aus dem ZIP gelesen und SHA-256-identisch zum Manifest; keine fehlenden/zusätzlichen Dateieinträge |
| Frisch entpackter Portable-Ordner | 637/637 Dateien und App-Dateiversion 2.0.0.77 mit dem Paketprüfskript erfolgreich kontrolliert; 8/8 Paketsatz-Prüfsummen erfolgreich |
| Setup-Eingabe | 637/637 komprimierte Eingabedateien im Inno-Protokoll exakt gegen dasselbe Manifest geprüft; nach Kompilierung alle Eingabedateien weiterhin byteidentisch |
| Programmdateien | 17/17 SHA-256-identisch zum vorigen Regression-Build |
| Testbibliotheken | 7/7 SHA-256-identisch zum tatsächlichen Test-Eingabestand |
| Native libmpv-Bibliotheken | 4/4 SHA-256-identisch zu lokalem libmpv-0.41.0-Referenzbestand |
| otr-can 0.1.7 einschließlich Light | 105/105 Motor-Manifestdateien, EXE und Quellarchiv passend zur Provenienz; Motorversion und Fähigkeiten erfolgreich abgefragt |
| NuGet-Auflösungsdateien | 11/11 unverändert gegenüber der Sicherheitsprüfung |
| README, Changelog, aktuelle Anwenderdokumentation | Bytegleich zum Paketquellcommit; aktuelle lokale Markdown-Dateiverweise geprüft |

Die für den aktuellen Nutzer- und Versionsstand relevanten Dokumente sind enthalten. 378 kanonische Dokument-/Begleitdateien einschließlich der referenzierten historischen Dokumentation wurden übernommen. Kurze Einstiegshinweise im Programmordner verweisen auf die kanonischen Dokumente im Ordner docs. 109 nicht paketierte historische Repository-/Quellverweise sind im lokalen Protokoll erfasst; sie sind keine fehlenden aktuellen Anwenderdokumente. Die vollständige Entwicklungshistorie bleibt im Git-Quellstand, nicht im Programmpaket. Die Veröffentlichung separat zugehöriger Quell-/Relink-Archive ist nicht Gegenstand der Paketierungsfreigabe. Der Motorquellstand und seine Lizenzhinweise liegen weiterhin im Motorunterordner.

**Abgrenzung:** Es wurde kein Setup ausgeführt und kein installiertes Programmverzeichnis geändert. Die Übereinstimmung der tatsächlich installierten Dateien mit dem Manifest wird auf dem Arbeitsrechner und in der Windows-11-VM per persönlichem Prüflauf nachgewiesen; der Compiler-Eingabevergleich ersetzt diesen nicht.

## Automatisierte Regression und NuGet-Nachweis

- Vollständiger vorhandener Release-Regressionslauf: Core 221/221, Media 435/435, App 1972/1972, Cutlists 80/80, insgesamt 2708/2708, 0 Fehler, 0 übersprungen. Vier ehemalige ACL- und drei Prozessfälle sowie sechs native MP4Box-Varianten bestanden.
- Historischer Release-Build: 0 Fehler / 7 NU1900-Warnungen. Persönlicher NuGet-Audit außerhalb der Sandbox vom 27.12.2026 laut ausdrücklicher Anwender-Rückmeldung über https://api.nuget.org/v3/index.json: 11/11 Projekte einschließlich transitiver Abhängigkeiten geprüft, keine anfälligen Pakete, keine Warnungen, keine Abruffehler, Exitcode 0. Sicherheitsdatenabgleich abgeschlossen; keine Paketupdates.
- Keine erneute Regression nötig, da die für die spätere Veröffentlichung vorgesehenen Programmdateien exakt diejenigen des bereits bestandenen vollständigen Tests sind. Die historische persönliche Funktionsabnahme bleibt erhalten; nicht gesondert berichtete Fälle werden nicht nachträglich als persönlich bestanden behauptet.

## Persönliche Abnahme – nur Paket- und Installationsprüfung

1. Im Paketordner die Prüfsummen prüfen: pwsh -NoProfile -File .\Test-Can77Package.ps1. Das Skript liest nur die Paketdateien, prüft die Setup-Version und jeden ZIP-Eintrag gegen DATEIMANIFEST.sha256.
2. Arbeitsrechner: CAN und zugehörige Fenster schließen, laufende Arbeiten abschließen. Die Setup-EXE starten und bei vorhandener regulärer Installation die ausdrückliche Upgradeabfrage prüfen. Standardinstallationspfad, Startmenü und optionale Desktop-Verknüpfung kontrollieren. CAN starten: Produktanzeige 2.0 / Build 77; Dateiversion 2.0.0.77. Bestehende Benutzereinstellungen, Fensterpositionen, Werkzeuge, Namensskripte und Tastenkürzelspalten prüfen.
3. Arbeitsrechner oder Windows-11-VM: ZIP vollständig in einen separaten frischen Ordner entpacken; Anwendung starten und einen kurzen normalen Bedienablauf prüfen. Portable und Setup verwenden dasselbe Benutzerprofil; getrenntes Konto/VM für Isolation.
4. Windows-11-VM: geeigneten Snapshot nutzen; frische Installation und gegebenenfalls Upgrade, Start und Deinstallation kontrollieren. Keine Originalaufnahmen oder Cutlists löschen.
5. Nach der Installation/Entpackung dieselbe Integritätsprüfung mit -ProductDir ausführen:
   - pwsh -NoProfile -File .\Test-Can77Package.ps1 -ProductDir 'C:\Program Files\Cut Assistant Next'
   - pwsh -NoProfile -File .\Test-Can77Package.ps1 -ProductDir 'C:\Pfad\zum\entpackten\Portable'
   - Erwartet: 637/637 Manifestdateien, Version 2.0.0.77. Zusätzliche Installationsdateien, etwa die Deinstallation, werden bewusst nicht gelöscht oder als Programmdateien gezählt.

Keine persönliche Vollregression der bereits abgenommenen Cluster A/B erforderlich. Nur relevante Installations-/Upgrade-/Start-/Integritätsbefunde melden. Veröffentlichung und Übernahme nach main bedürfen weiterhin eigener ausdrücklicher Freigabe.

## Endgültige Release-Freigabe – 27.12.2026

Der Anwender hat die persönliche Funktions- und Paketabnahme ausdrücklich bestätigt: Setup und Portable erfolgreich, Installation, Start, Einstellungen und Deinstallation geprüft. 8/8 Paketsatz-Prüfsummen, 637/637 Portable-ZIP-Dateien und 637/637 installierte Manifestdateien in der Windows-11-VM; Programm und Setup 2.0.0.77. Regression 2.708/2.708 und persönlicher NuGet-Audit 11/11 bleiben gültig. Endgültige Freigabe zur Übernahme nach GitHub main, Veröffentlichung und Latest-Status erteilt. Keine erneute Kompilierung, Paketierung oder Regression. Der frühere Paketsatz und sein eingebetteter Dokumentationsstand bleiben byteidentisch; dieser Nachtrag dokumentiert die nach der Paketierung erfolgte Abnahme. Eine tatsächlich erfolgte Veröffentlichung wird erst durch Remote-Prüfnachweise bestätigt.
