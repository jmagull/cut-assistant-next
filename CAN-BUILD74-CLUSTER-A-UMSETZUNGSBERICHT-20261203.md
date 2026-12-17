# Cut Assistant Next 2.0.0.74 – Cluster A

**Stand 03.12.2026 · Gemeinsame Prüffassung A1 bis A4**

## Umsetzung

| Paket | Ergebnis |
| --- | --- |
| A1 | Die persönliche Windows-11-Abnahme des Panem-Falls ist bestätigt. Die lokale und die serverseitige HQ-Cutlist erscheinen getrennt bei geladener HD-Aufnahme. Qualitäts- und Größenrückfrage folgen wie persönlich abgenommen aufeinander. |
| A2 | Dieselbe OTR-Ausstrahlung kann in unterstützten AVI- und MP4-Fassungen gefunden werden. Der Vergleich unterscheidet Qualität und Container. Bei gleicher Qualität bleiben andere Container auch mit ausgeschalteter Qualitätsoption sichtbar. Historische AVI-Aliasse werden berücksichtigt. Die angebotene Fassung wird beim Import gegen `ApplyToFile` geprüft. |
| A3 | Isolierte HTTP-, XML- und Zeitlimitfehler der Hauptabfrage verhindern die Zusatzabfragen nicht mehr. CAN behält geprüfte Treffer, kennzeichnet unvollständige Suchen oder einen vollständigen Ausfall und verwendet weiterhin Abbruchtoken, Zeitlimits und ID-Deduplizierung mit Vorrang exakter Treffer. |
| A4 | Bei einer neuen Konfiguration oder einem fehlenden JSON-Feld ist die Qualitätsoption an. Explizites Ein und Aus bleiben über denselben Einstellungspfad erhalten. Beim Speichern wird die alte JSON-Datei nach vollständigem Schreiben der neuen Fassung ersetzt. |

Der Schutz aus Build 70 prüft weiterhin den vollständigen OTR-Ausstrahlungsstamm vor der Aufnahme eines Treffers und den gemeldeten Originalnamen beim Import. Die CSI-Regression prüft den Ausschluss einer anderen Ausstrahlung. Die Zuordnungsregeln und Benutzerhinweise stehen in der [technischen Dokumentation](docs/CUTLIST-ZUORDNUNG-BUILD74-20261203.md) und in der [Nutzeranleitung](docs/NUTZERANLEITUNG.md).

## Qualitätssicherung

- Der Release-Build für 2.0.0.74 war erfolgreich. Der NuGet-Sicherheitsdatenabruf meldete sieben Warnungen `NU1900` wegen verweigerten Zugriffs. Der Build hatte 0 Fehler.
- **131 gezielte Tests bestanden.** Darunter Panem mit ein- und ausgeschalteter Option, getrennte lokale und serverseitige Treffer, AVI/MP4 in beide Richtungen mit ausgeschalteter Qualitätsoption, Abbruch, Teilergebnis, Deduplizierung, falsche Ausstrahlung sowie Vorgabe und Speicherung der Option.
- Der Gesamtlauf ergab **2.443 bestanden, 7 fehlgeschlagen und 0 übersprungen** bei 2.450 Tests. Die zwei zuvor übersprungenen nativen MP4Box-Testmethoden liefen diesmal mit MP4Box, FFmpeg und ffprobe. Alle sechs Fälle ihrer Testmatrix bestanden.
- Die vier bekannten Dateiberechtigungstests schlugen in der verwalteten Umgebung erneut fehl. Die beabsichtigten Lese- und Schreibsperren wurden in den Tests nicht wirksam. Betroffen sind `WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe`, `RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind`, `RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions` und `MissingReadPermissionIsReportedAndAclIsRestored`.
- Drei weitere Tests liefen beim Start ihrer Windows-PowerShell-Hilfsprozesse ins Zeitlimit. Betroffen sind `ConcurrentReadersAvoidDeadlockOnLargeHelpOutput`, `ReadsBothOutputStreamsAndPreservesFailureExitCode` und `CancellationTerminatesChildProcessBeforeReturning`. Die drei Fehler wurden mit den unveränderten Build-73-Testbinärdateien in derselben Umgebung reproduziert. Der Gesamtlauf bleibt dadurch offen für eine Abnahme in einer regulären Windows-Sitzung.

## Persönliche Abnahme

1. **Start.** Im Projektordner `artifacts\review-build74-cluster-a\CutAssistantNext.App.exe` öffnen und im Programm Build 74 prüfen.
2. **Panem und Option.** Bei geladener HD-Aufnahme und aktiver Option die beiden HQ-Treffer mit Quelle **Server** und **Lokal** prüfen. Beim Laden der lokalen Alternative erscheinen die Qualitäts- und die Größenrückfrage nacheinander. Mit ausgeschalteter Option verschwinden beide HQ-Treffer. Die Auswahl einmal im ausgeschalteten und einmal im eingeschalteten Zustand über einen vollständigen Neustart prüfen.
3. **AVI und MP4.** Wenn ein passendes OTR-Paar mit gleicher Qualität und unterschiedlichen Containern vorliegt, die vorhandene Cutlist im Aufnahmeordner oder im eingestellten Cutlist-Ordner belassen. In der anderen Fassung muss sie auch bei ausgeschalteter Qualitätsoption als alternative AVI- oder MP4-Fassung erscheinen. Beim Laden die Container-Rückfrage und die Schnittgrenzen prüfen. Eine Cutlist einer anderen Ausstrahlung darf dabei nicht als ladbare Alternative erscheinen.
4. **Server-Teilergebnis.** Bei auftretenden Serverfehlern den Suchstatus prüfen. Erfolgreich gelieferte passende Treffer bleiben sichtbar und der Status nennt die unvollständige Abfrage. Die reproduzierbaren Fehlerfälle und die neue Vorgabe für fehlende Einstellungsfelder sind bereits automatisiert geprüft. Eine absichtliche Änderung der persönlichen Serverkonfiguration ist für die Abnahme nicht erforderlich.

## Bereitstellung

Die gemeinsame Prüffassung liegt in `artifacts\review-build74-cluster-a`. Die 258 Dateien wurden beim Austausch per SHA-256 abgeglichen. Der Start am vorgesehenen Pfad mit geladenem libmpv und der Versionsaufruf von otr-can 0.1.7 waren erfolgreich. Der lokale reguläre Build-Zähler bleibt bei 73.

SHA-256 der Programmdatei `CutAssistantNext.App.dll` dieser Prüffassung

```text
6B4FA0A354CD7229E02989A53D168B1A6DC64BB4AB7B572F72FA4B3E816DFDD7
```

Die Prüffassung enthält die CAN-Laufzeitdateien, libmpv 0.41.0 und otr-can 0.1.7. Sie verwendet die installierte .NET 10 Desktop Runtime und die Visual-C++-Laufzeit auf dem Prüf-PC. Die separat eingerichteten Werkzeuge werden über die bestehenden CAN-Werkzeugpfade eingebunden. Die endgültige Release-Paketierung, Installation und Veröffentlichung folgen einer gesonderten Freigabe.
