# Build 79 – persönliche Abschlussabnahme und endgültige Release-Freigabe

**Datum: 01.01.2027. Produktversion 2.0.0.79. Release-Tag: v2.0.0-build79.**

Der Anwender hat die vollständige persönliche Funktions- und Paketabnahme bestätigt und die endgültige GitHub-Veröffentlichung ausdrücklich freigegeben. Die folgenden Resultate sind persönlich gemeldete Nachweise; sie sind von der automatisierten Regression zu unterscheiden.

## Persönliche Abnahmen

- Abschließende D1/C4-Prüfung 6/6 bestanden; eigene lokale und serverseitige Cutlists erfolgreich bearbeitet (separate Server-Nachprüfung 4/4).
- Auto-Batch-CAN einschließlich Negativfall, Autorenfavoriten und Schnellbausteine erfolgreich geprüft.
- Setup-Upgrade auf Arbeitsrechner erfolgreich.
- Reguläres Setup, Realfilmtest und Deinstallation in Windows-11-VM erfolgreich.
- Portable-ZIP frisch entpackt, Einstellungen kontrolliert und Auto-Batch-CAN-Realfilm in der VM erfolgreich.
- Versionierte Paketnamen und Versionsanzeige in der Windows-Systemsteuerung bestätigt.

| Realfilmtest am 01.01.2027 | Persönlich geprüft und freigegeben |
| --- | --- |
| Deep Blue Sea – otr-can Light | Ja |
| Todesmelodie – otr-can Light | Ja |
| Todesmelodie – otr-can Standard | Ja |
| NCIS Sydney – Breathless – Setup in der VM, Auto-Batch-CAN und Autorenfavoriten | Ja |
| Grey – Portable in der VM, Auto-Batch-CAN | Ja |

## Technische und persönliche Paketnachweise

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build | 0 Fehler, 0 Warnungen |
| Vollständige Regression | 2.907/2.907, 0 Fehler, 0 übersprungen |
| Persönlicher NuGet-Liveabgleich 31.12.2026 | 11/11 Projekte einschließlich transitiver Abhängigkeiten, keine bekannten anfälligen Pakete gemeldet, Exitcode 0 |
| Persönlicher Paketintegritätslauf in Windows-11-VM | 18/18 Paketprüfsummen, 707/707 ZIP-Dateien, 707/707 Portable-Manifestdateien, Setup-/Programmversion 2.0.0.79, Exitcode 0 |

## Herkunft der abgenommenen Programmpakete

Der am 31.12.2026 erstellte und am 01.01.2027 persönlich abgenommene Paketquellcommit lautet 46d2a7e5d3f34b0caf1979219d51cfb73e527392. Funktionscommit: 936933957592e673f1fa99f40e95255f0f10f8be; vollständige Regression am Ausgangsdokumentationscommit 9874c3aefb15edc497ee96e90d7bf4ef7cd369e7. Die drei Schnittmotoren bleiben gegenüber Build 77 unverändert.

- CutAssistantNext-2.0.0-build79-Setup.exe: SHA-256 414541F374A8E96C4B0AF5AFED5BE2C3922380B333B71B075A540499545C62D3.
- CutAssistantNext-2.0.0-build79-Portable.zip: SHA-256 4B9346B48E0A26E8B72352E477CD9E31BC128CC063FCFD88E9613B11FB82DE77.

Kein erneuter Programm-Build, keine erneute Binärpaketierung und kein weiterer Funktionscode. Der abschließende Release-Commit ergänzt ausschließlich Markdown-Dokumentation. Ein separater, verifizierter Git-Quellexport für diesen Dokumentationsstand wird veröffentlicht; die ursprüngliche Paketprovenienz und der lokale 18-Dateien-Prüfsatz bleiben erhalten. Eingebettete Dokumente der bereits persönlich geprüften Binärpakete dokumentieren ihren Erstellungsstand vom 31.12.2026. Der öffentliche Prüfsummensatz bezieht sich ausschließlich auf die öffentlichen Release-Dateien.

Alle weiteren Entwicklungsideen bleiben Build 80 und späteren Builds vorbehalten. Die tatsächliche Veröffentlichung, deren URL, Release-ID und Upload-Integrität werden separat im Veröffentlichungsbericht nach erfolgreicher GitHub-Gegenprüfung dokumentiert.
