# CAN 2.0.0.79 – Konsolidierter Release-Vorbereitungsbericht

Stand: 31.12.2026. Der veröffentlichte Build 77 und main bleiben unangetastet. Kein Release-Tag, Push, Installation oder Veröffentlichung. Vorgesehener Tag: `v2.0.0-build79`.

## Ausgangsstand und Funktionsabnahme

- Entwicklungsbranch: `can/build79-cluster-a-batch`, vorhandener Entwicklungsordner `artifacts/development/can-build79-cluster-a`. Arbeitsstand vor Beginn: sauber, `9874c3aefb15edc497ee96e90d7bf4ef7cd369e7`.
- Verbindlicher persönlich abgenommener Funktionscommit `936933957592e673f1fa99f40e95255f0f10f8be`; nachfolgend ausschließlich Dokumentationsabnahme. Veröffentlichter Build 77: `cbafb85896fa70d3c00ff94f4f5ede56ec5d1d77`; Build 78 nicht übernommen.
- Persönlich abgeschlossen: A1–A5 5/5, A6 6/6, A7 3/3; Cluster B einschließlich Realfilm „The Christmas Chalet“ (Ralfs Vorlage, HQ → eigene HQk, alle drei Schnittmethoden persönlich freigegeben); C3 6/6; C4 lokale Bearbeitung samt korrigiertem Realfilmschnitt „Liftoff“, sowie Server-Nachprüfung 4/4. D1 drei erste automatische Schnitte und nachfolgender Feinschliff persönlich bestätigt.
- Am 31.12.2026 bestätigte der Anwender den [abschließenden D1/C4-Prüfplan](PRUEFHINWEISE-BUILD79-D1-C4-FEINSCHLIFF.md) mit 6/6 Prüfpunkten, einschließlich der [letzten C4-Server-Nachkorrektur](PRUEFHINWEISE-BUILD79-C4-SERVER.md) separat. Keine nicht ausdrücklich berichteten Detailvarianten oder zusätzlichen persönlichen Uploads als bestanden vorausgesetzt.
- [Gesamtnachweise](PRUEFHINWEISE-BUILD79.md) und [Release Notes](RELEASE-NOTES-2.0.0-build79.md) verbinden alle abgeschlossenen Arbeitspakete seit Build 77. C1 finale Paketabnahme offen, C2 TODO erstellt; C5 und weitere Wünsche bleiben zurückgestellt.

## Vollständige technische Qualitätssicherung

Release-Build der Solution mit SDK 10.0.303, Version 2.0.0.79: Exitcode 0, 0 Fehler, 0 Warnungen. Test ohne Filter mit `--no-build --no-restore` gegen exakt denselben Release-Build, Exitcode 0.

| Suite | Gesamt | Bestanden | Fehler | Übersprungen |
| --- | ---: | ---: | ---: | ---: |
| Core | 221 | 221 | 0 | 0 |
| Media einschließlich der nativen MP4Box-Matrix | 435 | 435 | 0 | 0 |
| App | 2.171 | 2.171 | 0 | 0 |
| Cutlists | 80 | 80 | 0 | 0 |
| **Gesamt** | **2.907** | **2.907** | **0** | **0** |

Getrennte TRX-Nachweise und vollständige Ausgaben. Die nativen Tests liefen mit GPAC/MP4Box 26.07-rev0-ga07cbfff-master und FFmpeg/ffprobe 2026-10-12-git-615b07170e (derselbe zusammengehörige Git-Build wie im Build-77-Regressionsnachweis). GPAC meldete bei isoliertem Versionsaufruf fehlenden Profil-Schreibzugriff; alle nativen Tests bestanden, keine Berechtigungen verändert. Der bekannte Realfilm-AAC-Vergleich mit dem neueren FFmpeg-Build bleibt davon getrennt.

### NuGet-Sicherheitsprüfung
Lokaler CLI-Versuch mit `--vulnerable --include-transitive --no-restore` und expliziter nuget.org-Quelle: Exitcode 1, kein Zugriff auf Benutzer-NuGet.Config. Der Anwender meldete anschließend den erfolgreichen **persönlichen** Liveabgleich in regulärer Windows-PowerShell am 31.12.2026: 11/11 Projekte einschließlich Spotlight-CAN, direkte und transitive Abhängigkeiten geprüft, keine anfälligen Pakete gemeldet, keine Warnungen/Abruffehler, Exitcode 0. Kein Restore, keine Paketupdates. Auflösungsdateien der 11 Projekte per SHA-256 erfasst; Projekt- und Lockdateien gegenüber Build 77 unverändert. Kein ungeprüfter Nullbefund aus dem lokal gescheiterten Lauf abgeleitet. Die aktuelle Sicherheitsprüfung ist durch den persönlichen Gegenlauf abgeschlossen.

### Nachweis der unveränderten Schnittmotoren
Git-Vergleich mit dem veröffentlichten Build-77-Tag: Core-, Media-, Cutlists-, native otr-can-Quellen und Spotlight-Gitlink unverändert; App-Änderungen an Cutting-Diensten betreffen Auto-Batch-Vorbereitung und Queue, nicht die Motorimplementierungen. 106/106 Dateien des mitgelieferten otr-can-0.1.7-Bestands einschließlich Manifest und gemeinsamer Light-Funktion sind byteidentisch zur Build-77-Portable-Referenz, vier libmpv-Bibliotheken ebenfalls. MP4Box ist ein separat eingerichtetes Werkzeug, kein mitgeliefertes Programm; seine CAN-Schnittimplementierung ist unverändert. Die Testversion entspricht Build 77; eine historische Hashidentität der externen EXE wird mangels Altnachweis nicht behauptet.

## Dokumentation und Paketierung
README und Dokumentationsindex (keine weiteren Projekt-README-Sprachversionen im Git-Bestand; fremde gepinnte Komponenten-READMEs unverändert), konsolidierter Changelog, Nutzeranleitung, Release Notes, technische Architektur, Fensterkatalog, Werkzeug-/Lizenzhinweise, Prüfnachweise, Merkliste und öffentliche TODO.md. Vergangene Zwischenstände bleiben in ihren datierten Berichten nachvollziehbar.
Produkt 2.0.0.79, Informationsversion 2.0.0+build.79, Programmdatei CutAssistantNext.App.exe. Versionierte Setup- und ZIP-Namen aus tatsächlicher Dateiversion. Bei der Skriptprüfung wurde die bestehende Build-77-Upgradeabfrage im allgemeinen Paketierungsskript für Build 79 ausdrücklich sichergestellt (Inno-Define CanDisplayVersion); keine Änderung am Programmcode oder an der App-ID. Das persönliche Prüfskript wurde auf Build 79 und das aktuelle Manifest angepasst. Beide Kandidaten aus identischem getestetem Binärstand; separate Paketprüfung mit Quellmanifest, Provenienz und SHA-256.
Verbindlicher lokaler Paketordner: `artifacts/review-2.0.0-build79-20261231`. Tatsächliche Hashes, Paketinhalt, Setup-Eingabe, ZIP- und Entpackprüfung sowie Paketquellcommit stehen im abschließenden lokalen `PAKETBERICHT.md` samt maschinenlesbaren Manifesten. Diese Nachweise werden nach Compiler-Abschluss erstellt und können nicht selbst in der vorher eingebetteten Dokumentation nachträglich enthalten sein.

## Damals noch offen (31.12.2026)
Persönliche [Paketabnahme auf Arbeitsrechner und Windows-11-VM](PRUEFANLEITUNG-BUILD79-PAKET.md), danach erneute ausdrückliche Freigabe für Merge, Tag und Veröffentlichung. Keine weitere funktionale Entwicklung in Build 79.

**Nachtrag 01.01.2027:** Persönliche Paketabnahme und endgültige Veröffentlichungsfreigabe abgeschlossen. [Finaler Abnahmenachweis](ABNAHMESTAND-BUILD79-RELEASE-20270101.md). Zentrale Paketablage im Hauptrepository: artifacts/release-2.0.0-build79. Die ursprüngliche Paketierung bleibt unverändert nachvollziehbar.
