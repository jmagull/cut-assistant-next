# CAN 2.0.0.77 – NuGet-Sicherheitsdatenabgleich

Stand: 27.12.2026. **Abgeschlossen.** Persönlicher Sicherheitsdatenabgleich außerhalb der Sandbox am 27.12.2026 erfolgreich; 11/11 Projekte einschließlich transitiver Abhängigkeiten, keine anfälligen Pakete, keine Warnungen oder Abruffehler, Exitcode 0. Keine funktionalen Änderungen oder Paketupdates.

## Ausgangsstand und Prüfbereich

- Verbindlicher Entwicklungsordner: `artifacts/development/can-build77-cluster-a` im lokalen CAN-Repository.
- Branch: `can/cluster-a-otr-can-light`.
- Konsolidierter Ausgangscommit: `bac578a9961fb671a5381ff4832e22bd17aee088` (Git-Status vor Beginn leer).
- Letzter persönlich abgenommener Funktionscommit: `882d5d160c5610eff851f8d90f01f01834296c20`.
- Vollständige Regression des unveränderten Funktionsstands: 2.708/2.708 Tests bestanden, keine Fehler, keine übersprungenen Tests.
- .NET SDK 10.0.303; Release-Build 2.0.0.77.
- 11 vorhandene `project.assets.json` aus App, Core, Media, Cutlists, vier Testprojekten und drei Spotlight-Projekten gelesen. Alle 11 waren anschließend SHA-256-identisch. 72 Paketauflösungen, 18 unterschiedliche Paket-/Versionskombinationen; davon vier im Programm und 14 ausschließlich in Testprojekten. Die vollständige CSV unterscheidet direkte und transitive Auflösungen pro Projekt und Zielplattform: `artifacts/nuget-audit-build77-20261227/resolved-packages.csv`. Prototypen außerhalb der Build-77-Solution und native Werkzeuge (etwa FFmpeg, GPAC, libmpv-Binärdateien) sind nicht Gegenstand dieses NuGet-Abgleichs.

## Prüfung auf bekannte Sicherheitslücken

Die einzelnen öffentlich abrufbaren NuGet-Gallery-Seiten wurden für sämtliche tatsächlich aufgelösten Versionen überprüft. Bei HanumanInstitute.LibMpv wurde die Hauptseite genutzt, die ausdrücklich Version 0.10.1 ausweist. Bei allen 18 Versionen wurde nach Sicherheitskennzeichnungen gesucht; die Treffer waren ausschließlich der allgemeine Versionsfilter bzw. bei Newtonsoft.Json Kennzeichnungen älterer Versionen. Diese Sicht-/Suchprüfung ersetzt ausdrücklich nicht den vollständigen Abgleich mit der VulnerabilityInfo-Datenbank. Sie umfasst bekannte öffentlich sichtbare Meldungen, keine Garantie der Schwachstellenfreiheit.

| Paket / Quelle | Aufgelöste Version | Verwendung | Ergebnis der Gallery-Prüfung |
| --- | --- | --- | --- |
| [HanumanInstitute.LibMpv](https://www.nuget.org/packages/HanumanInstitute.LibMpv) | 0.10.1 | Programm und Tests | Kein konkreter Warnhinweis gefunden |
| [HanumanInstitute.Validators](https://www.nuget.org/packages/HanumanInstitute.Validators/2.1.2) | 2.1.2 | Programm und Tests | Kein konkreter Warnhinweis gefunden |
| [JetBrains.Annotations](https://www.nuget.org/packages/JetBrains.Annotations/2025.2.4) | 2025.2.4 | Programm und Tests | Kein konkreter Warnhinweis gefunden |
| [System.ComponentModel.Annotations](https://www.nuget.org/packages/System.ComponentModel.Annotations/5.0.0) | 5.0.0 | Programm und Tests | Kein konkreter Warnhinweis gefunden |
| [coverlet.collector](https://www.nuget.org/packages/coverlet.collector/6.0.4) | 6.0.4 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [Microsoft.CodeCoverage](https://www.nuget.org/packages/Microsoft.CodeCoverage/17.14.1) | 17.14.1 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [Microsoft.NET.Test.Sdk](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/17.14.1) | 17.14.1 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [Microsoft.TestPlatform.ObjectModel](https://www.nuget.org/packages/Microsoft.TestPlatform.ObjectModel/17.14.1) | 17.14.1 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [Microsoft.TestPlatform.TestHost](https://www.nuget.org/packages/Microsoft.TestPlatform.TestHost/17.14.1) | 17.14.1 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [Newtonsoft.Json](https://www.nuget.org/packages/Newtonsoft.Json/13.0.3) | 13.0.3 | Nur Tests | Keine Kennzeichnung dieser Version; älterer Advisory geprüft |
| [xunit](https://www.nuget.org/packages/xunit/2.9.3) | 2.9.3 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.abstractions](https://www.nuget.org/packages/xunit.abstractions/2.0.3) | 2.0.3 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.analyzers](https://www.nuget.org/packages/xunit.analyzers/1.18.0) | 1.18.0 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.assert](https://www.nuget.org/packages/xunit.assert/2.9.3) | 2.9.3 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.core](https://www.nuget.org/packages/xunit.core/2.9.3) | 2.9.3 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.extensibility.core](https://www.nuget.org/packages/xunit.extensibility.core/2.9.3) | 2.9.3 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.extensibility.execution](https://www.nuget.org/packages/xunit.extensibility.execution/2.9.3) | 2.9.3 | Nur Tests | Kein konkreter Warnhinweis gefunden |
| [xunit.runner.visualstudio](https://www.nuget.org/packages/xunit.runner.visualstudio/3.1.4) | 3.1.4 | Nur Tests | Kein konkreter Warnhinweis gefunden |

Der bekannte [GitHub Advisory GHSA-5crp-9r3c-p9vr / CVE-2024-21907](https://github.com/advisories/GHSA-5crp-9r3c-p9vr) betrifft Newtonsoft.Json-Versionen vor 13.0.1. Die hier ausschließlich in Testprojekten verwendete Version 13.0.3 liegt außerhalb dieses betroffenen Bereichs. Eine konkrete Sicherheitslücke in einer tatsächlich verwendeten Version wurde bei der verfügbaren Teilprüfung nicht gefunden; ein abschließendes Nullbefund-Zertifikat wird daraus nicht abgeleitet.

## Sieben NU1900-Warnungen

Der abgeschlossene Release-Build meldete sieben gleichartige NU1900-Warnungen (App, Media, temporäres WPF-Projekt und vier Testprojekte). Nach [Microsofts NuGet-Audit-Dokumentation](https://learn.microsoft.com/de-de/nuget/concepts/auditing-packages) bedeutet NU1900 einen Fehler bei der Abfrage der Schwachstellendatenquelle; die Warncodes NU1901 bis NU1904 sind dagegen tatsächliche Sicherheitsmeldungen nach Schweregrad.

Die lokale CLI-Abfrage ohne Restore, mit ausschließlich nuget.org als expliziter projektlokaler Auditquelle, wurde versucht:

```powershell
dotnet list CutAssistantNext.sln package --vulnerable --include-transitive --no-restore --configfile artifacts/nuget-audit-build77-20261227/NuGet.audit.config --format json --output-version 1
```

Ergebnis: Exitcode 1, Zugriff auf das Verzeichnis `C:\Users\joerg\AppData\Roaming\NuGet` beim Lesen der Benutzer-Konfiguration verweigert. Der anschließende direkte HTTPS-Abruf von `https://api.nuget.org/v3/index.json` scheiterte mit SSL-Verbindungsfehler (Exitcode 1). Dies sind zwei konkret beobachtete Hindernisse der aktuellen Ausführungsumgebung; eine genauere netzwerkseitige Ursache der historischen NU1900-Warnungen ist nicht nachgewiesen. Keine Berechtigungsänderung, keine Abschaltung der Sicherheitsprüfung und keine Unterdrückung von Warnungen.

Über die öffentliche Web-Recherche war der [NuGet-Schwachstellenindex](https://api.nuget.org/v3/vulnerabilities/index.json) mit Basis- und Aktualisierungsstand 24.12.2026 (03:31 UTC) erreichbar. Die beiden dort angegebenen eigentlichen Datendateien waren jedoch über diesen Recherchezugang nicht abrufbar. Nach [offizieller API-Spezifikation](https://learn.microsoft.com/en-us/nuget/api/vulnerability-info) werden beide Datenbestände zusammen ausgewertet. Nur der Index ist daher kein vollständiger Sicherheitsabgleich. Auch der alternative öffentliche GitHub-Advisory-API-Abruf für eine exakte Paketversion war nicht verfügbar.

## Historischer Zwischenstand vor dem persönlichen Gegenlauf

Die lokale NuGet-Abfrage in einer regulären PowerShell mit funktionierendem Netzwerkzugang und Zugriff auf die eigene NuGet-Konfiguration ausführen. Kein Restore, kein Update, kein Build, kein Testlauf erforderlich. Exitcode und vollständige Ausgabe prüfen; insbesondere dürfen keine NU1900- oder anderen Datenquellenfehler vorhanden sein. Ein Exitcode 0 allein ist kein ausreichender Nachweis, falls Sicherheitsmeldungen oder Datenquellenwarnungen auftreten. Falls betroffene Versionen gemeldet werden, diese einschließlich Schweregrad und Advisory-URL vor einer Entscheidung über Maßnahmen dokumentieren. Keine automatischen Updates.

Die sieben Warnungen waren fachlich eingeordnet; der Live-Audit blieb zu diesem Zeitpunkt aus technischen Gründen offen. Der nachfolgende persönliche Gegenlauf hat diesen Prüfpunkt abgeschlossen.

Lokaler Nachweisordner: `artifacts/nuget-audit-build77-20261227`, einschließlich Paketliste, SHA-256-Vergleich der Assets-Dateien, CLI-Ausgaben, Gallery-Prüfbefunden und Prüfsummenmanifest.

## Persönlicher Abschlussnachweis vom 27.12.2026

Der Anwender hat den regulären NuGet-Sicherheitsdatenabgleich außerhalb der Sandbox ausdrücklich als erfolgreich gemeldet:

| Merkmal | Persönlich gemeldeter Befund |
| --- | --- |
| Prüfdatum | 27.12.2026 |
| Quelle | https://api.nuget.org/v3/index.json |
| Projekte | 11/11, einschließlich transitiver Abhängigkeiten |
| Anfällige Pakete | Keine gemeldet |
| Warnungen / Abruffehler | Keine |
| Exitcode | 0 |

Die sieben NU1900-Warnungen des früheren Builds bleiben historisch dokumentiert und sind durch den erfolgreichen persönlichen Gegenlauf fachlich abgeschlossen. Die Angabe beruht auf der ausdrücklichen Rückmeldung des Anwenders, nicht auf einem neu lokal ausgeführten Audit. Es wurden keine Paketupdates oder Abhängigkeitsänderungen vorgenommen. Die vollständige Regression 2.708/2.708 bleibt gültig. Der Anwender hat die finale Paketierung nach diesem Gegenlauf ausdrücklich freigegeben. Die Veröffentlichungsentscheidung bleibt separat.
