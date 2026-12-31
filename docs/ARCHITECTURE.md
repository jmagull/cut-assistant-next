# Architektur – Cut Assistant Next 2.0

## Build 79 – gemeinsame Infrastruktur

Inkrementelle Batch-Aktualisierung statt Neuaufbau unveränderter Auftragskarten; der statische `BatchRunBanner` trennt Hauptfenster-Status von Detailfortschritt. `AutoBatchSelectionWindow`, `AutoBatchFolderScan` und `AutoBatchPreparation` erzeugen ausschließlich bewusst bestätigte Aufträge für die bestehende `SerialBatchCutQueue`; keine parallele Warteschlange. Lokale und Server-Suche verwenden dieselben Ausstrahlungskriterien aus `CutlistRecordingIdentity`, die Aufnahmeidentität bleibt davon getrennt. `CutlistEditorialSession` / `CutlistServerOwnership` wahren konkrete Herkunfts-, Eigentums- und Versionsnachweise; bloße Namensgleichheit genügt nicht. Die Schnittmotorimplementierungen sind gegenüber Build 77 unverändert. [Release-Prüfbericht](CAN-BUILD79-RELEASE-VORBEREITUNG-20261231.md).

## Aktueller Prüfstand

**Build 77.** Die gemeinsame Audio-/Bildzeit-Entscheidungsansicht trennt Diagnose von ausdrücklich gewähltem Schnittweg. `FrameTimeFallback` und die typisierte FFMS2-Prüfung erlauben den regulär geschützten MP4Box-Pfad nur bei eindeutigem Befund und erfüllten Voraussetzungen; die strengen Zeit- und Paketsicherheitsprüfungen bleiben erhalten. `CutReviewContext` und `CutReviewOutput` binden die ausdrückliche Einzel- bzw. Sammelfreigabe an die konkrete Ausgabeidentität. `CutlistFeedbackBanner`, `BatchPublishedStoragePreference`, `CutlistUploadHistory` und das Batch-Tableau trennen Lade-/Speicherbestätigung, optionale Serveraktionen und persönliche Freigabe. Der Tastenkürzel-Dialog speichert tatsächliche Spaltenbreiten als Teil seiner Fenstergeometrie statt in der Belegungsdatei. [Konsolidierungs- und Prüfbericht](CAN-BUILD77-KONSOLIDIERUNG-20261227.md).

**Cutlist-Speichern in Build 76.** `LocalCutlistImport` entscheidet bei exakt zugeordneter Aufnahme über die Freigabe des Quellpfads. Bei älteren Bestandsdateien berücksichtigt der Import den eingestellten Ordner für eigene Cutlists, den eigenen Autor und eine vorhandene fremde Herkunft. `CutlistWorkState` speichert den geschützten Pfad. Die Datei wird erst nach regulärer Überschreibbestätigung ersetzt. Die Veröffentlichungsverfolgung verwendet weiterhin die Herkunfts- und Schnittstandsdaten. [Technischer Prüfbericht](../CAN-BUILD75-CUTLIST-UEBERSCHREIBSCHUTZ-PRUEFBERICHT-20261217.md)

**Cutlist-Import in Build 75.** Lokale und serverseitige Treffer durchlaufen dieselbe Importprüfung. Bei passenden alternativen OTR-Fassungen kann `CutlistFrameRateConversion` einen separaten Importplan für 25 oder 50 fps anhand realer Zielbildzeiten ermitteln. Erst nach erfolgter Bestätigung und Abschluss der Kompatibilitätsprüfung übernimmt das Hauptfenster den Plan. Technische Medienmetadaten und frei editierbarer Filmnamensvorschlag haben getrennte Zuständigkeiten. [Bildratenübernahme](CUTLIST-BILDRATE-BUILD75.md)

**Hauptfenster in Build 74.** Standard und beide Power-User-Ansichten verwenden dasselbe Schaltflächenpaar für Namensmaske und Batch-CAN. Menü, Schaltfläche und Tastenkürzel öffnen dasselbe Batch-Fenster. Das Standardschema ergänzt freie Belegungen bei der Übernahme älterer Tastenkürzeldateien. `CutPlanViewModel.GetEstimatedOutputPosition` berechnet die Position und die Gesamtdauer aus demselben markierten Plan. Es summiert abgeschlossene Behaltebereiche beziehungsweise zieht abgeschlossene Entfernungsbereiche bis zur jeweiligen Originalposition ab. Der Positionsregler bleibt auf der Zeitachse der Quelle. `ApplicationVersion` liest die Build-Nummer aus der vierten Komponente der Dateiversion der laufenden App-Assembly.

Cut Assistant Next 2.0 verwendet WPF für Oberfläche und Dialoge, Core für Schnittbereiche und Namensausdrücke, Cutlists für Import und Export sowie Media für Analyse und Werkzeugprozesse. Das App-Projekt verbindet diese Schichten. Das Hauptfenster bindet die festgelegten Spotlight-Core-, Media- und WPF-Bibliotheken gemeinsam ein. MP4Box und der Rust-Motor otr-can 0.1.7 laufen als externe Prozesse. libmpv 0.41.0 liefert die Wiedergabe.

**Daten- und Dateischutz.** Quell- und Zielrollen werden vor dem Schnitt geprüft. Temporäre Arbeitsbereiche und verfügbarer Speicherplatz werden vor dem Start geprüft. Die vorhandene Vorschau und kontrollierte Dateiübernahme bleiben Teil der Einzel- und Batch-Verarbeitung. Bei einer erforderlichen Audiotransformation ist die angebotene Entscheidung maßgeblich.

**Script-CAN.** Der begrenzte Interpreter wertet nur freigegebene Felder und Funktionen aus. Zeit- und Größenlimits begrenzen Ausdrücke und reguläre Ersetzungen. Skripte können keine Programme starten und haben keinen Zugriff auf Dateien oder Netzwerk. Der Katalog speichert eigene Skripte atomar im Benutzerprofil. Die Benennungsdialoge prüfen ihre jeweilige Ausgabe. Batch-CAN übernimmt den bestätigten Zielpfad und arbeitet in der bestehenden Sitzung.

**Fenstergeometrie.** Die gemeinsame WPF-Basisklasse `GeometryWindow` bindet CAN-eigene veränderbare Fenster an `WindowGeometryPersistence` an. Der CAN-Host bindet die integrierte Spotlight-Bibliothek vor dem ersten Anzeigen an. Der `WindowGeometryCatalog` verwaltet die stabilen Dateikennungen. Der Skriptkatalog verwendet je eine Kennung für Auswahl und Verwaltung. Der [Fensterkatalog](FENSTERKATALOG-2.0.md) führt alle 29 gespeicherten Rollen und die drei begründeten Ausnahmen mit fester Größe auf.

`WindowSettingsStore` speichert pro Fensterrolle eine JSON-Datei im gemeinsamen Benutzerprofil von Setup und Portable unter `%LOCALAPPDATA%\Cut Assistant Next\Settings`. Die neun bisherigen Dateinamen bleiben erhalten. Alte Einträge mit reinen WPF-Maßen und alte native Einträge mit Positions- und DPI-Angaben bleiben lesbar. Das neue Format kennzeichnet native Normalmaße, DPI-Faktor und optionalen Bildschirmbezug. Hauptfensterlautstärke, Sekundenstufe und das Teilungsverhältnis des Skripteditors bleiben in ihren vorhandenen Dateien. Der Speicher ersetzt die Datei erst nach vollständigem Schreiben der temporären Datei.

`WindowGeometrySettings` berechnet eine gültige Position auf der verfügbaren Arbeitsfläche. `NativeWindowGeometry` erfasst die Bildschirmkoordinaten und platziert ohne Aktivierung oder Änderung der Z-Reihenfolge. Die EXE verwendet den Windows-DPI-Modus `PerMonitorV2`. Beim Schließen werden vorhandene Normalgrenzen und der letzte Normal- oder Maximiertzustand gespeichert. Beim bewussten Ausblenden sichert Batch-CAN dieselben Werte. Nach Bildschirmänderungen wird die Geometrie erneut geprüft. Eine automatisch erzwungene Ersatzposition erhält die frühere Benutzerwahl bis zu einer manuellen Änderung.

**Fensteraktivierung in Batch-CAN.** Der Batch-Abschluss aktualisiert die Auftragsdarstellung und sendet den neuen Status an den Hinweis im Hauptfenster. Das Batch-Fenster gehört dem Hauptfenster und wird beim Schließen ausgeblendet. Ein Benutzeraufruf über das Menü oder den Abschlusshinweis aktiviert das Batch-Fenster. Der Kontrollplayer hat einen eigenen Rückkehrpfad im bestehenden Controller. Er berücksichtigt, ob der Kontrollplayer unmittelbar vor dem Schließen noch aktiv ist. Der automatisierte WPF-Test kontrolliert die Aktivierung beim Abschluss mit sichtbarem und ausgeblendetem Batch-Fenster. Der Kontrollplayer und der Wechsel zwischen Windows-Anwendungen gehören zusätzlich zur persönlichen Prüfung.

**Bau und Prüfung.** Produktversion `2.0.0`, Dateiversion `2.0.0.76`. Für diesen Prüfstand das .NET SDK 10, die vier freigegebenen libmpv-DLLs und otr-can 0.1.7 verwenden. Bei einem Paketbau den Git-Basisstand und das vollständige Quellmanifest sichern.

```powershell
dotnet restore .\CutAssistantNext.sln
dotnet build .\CutAssistantNext.sln -c Release --no-restore -p:CanBuildNumber=69
dotnet test .\CutAssistantNext.sln -c Release --no-build --no-restore
```

Der final geprüfte App-Host und seine Bibliotheken bilden zusammen mit den eingefrorenen nativen Dateien die gemeinsame Nutzlast für Setup und Portable. Der Qualitätsnachweis umfasst CAN und Spotlight, WPF und Script-CAN sowie native Medien- und Audiofälle. Die tatsächlichen Resultate stehen im Paketbericht. Installation, Upgrade, Deinstallation, Portable und die sieben offenen Umgebungsfälle werden nach der [Windows-11-Prüfanleitung](WINDOWS-11-ABNAHME-2.0.md) und der [Gegenprüfung](WINDOWS-11-GEGENPRUEFUNG-2.0.md) erfasst.

[Versionen](VERSIONEN.md) · [Quellen und Relink-Material](libmpv/v0.41.0/README.md) · [Offene Folgeaufgaben](CAN-2.0-MERKLISTE.md)

## Historische Entwicklungs- und Freigabestände

### Damaliger Release-Build – 1.0.3 Build 54

Die Produktfunktionalität entspricht dem persönlich geprüften Quellcommit `249511d001c327526e447b6a94127f3ac0c085f2`. Die Veröffentlichung ergänzt ausschließlich Dokumentation und Quellen-/Paketnachweise. Der zugehörige Release-Tag ist `v1.0.3-build54`; die vollständige zugehörige Quellen-ZIP ist gegenüber GitHubs automatischem Quellarchiv zu bevorzugen, weil sie das angeheftete Spotlight-Submodul vollständig enthält. Dessen ursprüngliches README beschreibt den damaligen privaten Entwicklungsstand; für Einrichtung und Veröffentlichung ist die CAN-Dokumentation maßgeblich.

Windows 11 x64 und .NET 10 SDK verwenden. Die vier geprüften libmpv-0.41.0-DLLs mit `tools/setup-libmpv.ps1 -SourceDirectory <DLL-Ordner>` bereitstellen. Dann für die vorhandenen win-x64-Sperrdateien:

```powershell
dotnet restore .\CutAssistantNext.sln --locked-mode -r win-x64
dotnet build .\CutAssistantNext.sln -c Release --no-restore -p:CanBuildNumber=54
dotnet test .\CutAssistantNext.sln -c Release --no-build --no-restore
dotnet test .\external\spotlight-can\tests\SpotlightCan.Tests\SpotlightCan.Tests.csproj -c Release
dotnet test .\external\spotlight-can\tests\SpotlightCan.App.Tests\SpotlightCan.App.Tests.csproj -c Release
```

`tools/build.ps1` ist für neue Entwicklungsbuilds nummerierend; für die exakte Reproduktion von Build 54 den expliziten Parameter verwenden. Spotlight- und Motorquellcommit, Quellmanifest, SDK und Produktzuordnung stehen in `SOURCE-SNAPSHOT.json` bzw. `RELEASE-PROVENANCE.json`. Der Motor liegt unter `tools/otr-can/otr_can.exe`. Die Motorquellen sind als Archiv enthalten; Rust 1.99, gesperrte Abhängigkeiten und Feature `experimental-aac-gap` entsprechen dem dokumentierten Neubau. Native Ressourcen und externe FFmpeg-/MP4Box-/FFMS-Werkzeuge weiterhin getrennt bereitstellen.

Bei einem Git-Checkout zunächst das angeheftete Submodul initialisieren; falls das ursprüngliche Komponentenrepository nicht erreichbar ist, den vollständigen angebotenen Release-Quellsnapshot verwenden. Keine separaten CAN-Funktions-Repositories fortentwickeln. [Release und Nachweise](RELEASE-1.0.3-BUILD54-PUBLISHED-20261108.md).


## Spotlight-CAN im Entwicklungsbranch – 04.11.2026

Gemeinsame UI-/Medienbibliotheken über die fest versionierte Spotlight-Git-Komponente; CAN adaptiert nur vorhandene Mediendaten, Werkzeugverwaltung und direkten RemoveSegment-Ersatz. Keine Zwischen-Cutlist, kein zweiter Player oder Prozess. [Architektur, Dateisperre, atomare Übernahme und Prüfergebnisse](SPOTLIGHT-INTEGRATION-20261104.md).

## Power-User 2 – UI-Erweiterung 03.11.2026

Drei eindeutige gewünschte/aktive Layoutzustände ersetzen die bisherige boolesche UI-Unterscheidung. Dieselben Controls werden zwischen vorhandenen Hosts und dem neuen `Power2EditingDock` mit ausdrücklichem Schnittplan-DataContext versetzt. `CutToolStripPanel` misst nur die Marker-/Suchgruppen und ordnet die vorhandene Suche daneben oder darunter an. `MainWindow.PowerUser2` sichert/restauriert Darstellungswerte und gestaltet den bestehenden Vormerkzustand; kein neues Schnittmodell und keine neue Command-Schicht. [Umsetzung und Prüfungen](POWER-USER-2-IMPLEMENTIERUNG-20261103.md).

## Lokale Erweiterung 1.0.3 – 03.11.2026

**03.11.2026 – eingefrorener Entwicklungsstand CAN 1.0.3, Buildzähler 48.** Gemeinsame Server-/Lokal-Cutlist-Tabelle, Rot/Entfernen und Grün/Behalten mit dynamischer Vorschau sowie Standard / Power-User 1 / Power-User 2 einschließlich Buttonausrichtung sind umgesetzt. Letzter technischer Stand: **1.728/1.728 Tests**, Release-Build ohne Warnungen/Fehler. Quellstand und Dokumentation werden auf Nutzerauftrag committet und gepusht; keine neuen Pakete und keine Veröffentlichung ohne gesonderte Freigabe. Öffentlich bleibt der dokumentierte stabile Stand **CAN 1.0.2 Build 48**. [Freeze und Prüfgrenzen](FREEZE-1.0.3-20261103.md).

[Entwicklungsnotizen 1.0.3](RELEASE-NOTES-1.0.3.md) · [Cutlist-Tabelle](CUTLIST-TABELLE-IMPLEMENTIERUNG-20261103.md) · [Schnittmodi und Vorschau](SCHNITTMODI-TIMELINE-20261103.md).

**Cutlist-Auswahl:** `CutlistRecordingIdentity` validiert OTR-Aufnahmenamen. `CutlistServerSearch` wendet dieselbe Regel auf Haupt- und Zusatzantworten vor der ID-Deduplizierung an. `CutlistSelectionReader` vergleicht `ApplyToFile` mit Treffer und geöffneter Aufnahme, bevor ein Serverdokument die allgemeine technische Importprüfung erreicht. [Zuordnungsregeln und Regression](CUTLIST-ZUORDNUNG-BUILD70-20261127.md)

 `MainWindow.CutlistSearch` verbindet Serversuche und `LocalCutlistDiscoveryService` in `CutlistSearchResultsViewModel`/`CutlistResultRow`. `CutlistFileName` erzeugt den gemeinsamen exakten Originalnamen. Die lokale Suche prüft nur zwei vollständige Pfade, begrenzt Größe/Anzahl und behandelt Fehler pro Quelle. Bytegleiche lokale Treffer werden zusammengefasst, unterschiedliche Inhalte erhalten. `CutlistSelectionReader` prüft lokale Inhalte vor Übernahme erneut; Medienkontext-/Generationsprüfungen schützen vor veralteten Suchergebnissen. Beide Quellen benutzen den bestehenden fachlichen Import und die vorhandenen Ersetzungs-/Metadatenentscheidungen.

**Editor:** `CutEditingMode` wird beim Filmöffnen aus `AppearanceSettingsStore` erfasst. `CutPlanViewModel.MarkedSegments` enthält modeabhängig Entfernen oder Behalten; der private vorhandene Intervallcontainer prüft Grenzen. `LoadCutPlan` passt nur die Darstellung an, `CreateCutPlanSnapshot` exportiert immer einen unabhängigen kanonischen Entfernungsplan. Vorhandene `CutlistKeepSegmentBuilder`/`CutlistRemoveSegmentBuilder` bilden das Komplement; keine zweite Schnittlogik im Motor. Die alte Eigenschaft `RemoveSegments` ist im Editor eine kompatible Bindung und darf im grünen Modus nicht direkt als Ausgabeplan verwendet werden.

**Vorschau und Schutz:** `CutTimelineTrack` zeichnet offene Fläche und feste Anfangslinie in einem separaten `DrawingVisual`; Sliderbewegungen ändern keine Intervalle und zeichnen die statischen Keyframes nicht erneut. Tabelle und Timeline verwenden dieselbe markierte Kollektion. `CutlistSaveGuard` sperrt offene Anfänge, `MainWindow.CutEditing` bestätigt die grüne Ausgabeauswahl mit Anzahl/Dauer. Das klassische Format, Core-/Media-Schnittmodelle, Motoren, Klebecenter und Kontrollplayer bleiben unverändert.

[Detailbericht und WPF-Nachweise](SCHNITTMODI-TIMELINE-20261103.md), [Quellenschutz und Suchgrenzen](CUTLIST-TABELLE-IMPLEMENTIERUNG-20261103.md). Die folgenden datierten Abschnitte beschreiben die vorhandene Grundarchitektur und frühere Ausbaustufen.

**01.11.2026 – CAN 1.0.2 Build 48 als stabile Latest-Version veröffentlicht.** Kontrollplayer-EOF-Absturz und Positionssprung korrigiert; 1634 Pakettests, 1362 finale DLL-Tests, 32 native/WPF-Kontrollen und persönliche Ghosts-Teil-1-/Teil-2-Abnahme. Build 47 und ältere datierte Nachweise bleiben erhalten. [Veröffentlichung](RELEASE-1.0.2-BUILD48-PUBLISHED-20261101.md), [Paketprüfung](RELEASE-1.0.2-BUILD48-RESULT.md). Die folgenden datierten Angaben bewahren ihren damaligen Stand.

**Arbeitsabgleich 31.10.2026: CAN 1.0.2 Build 47 als stabile Latest-Version veröffentlicht; otr-can 0.1.6, libmpv 0.41.0.** [Versionen](VERSIONEN.md), [Projektstand](AKTUELLER-STAND.md).

## Klebecenter und Paketierung – umgesetzt

- WPF: **JoinDialog/MainWindow.Join** wählen zwei ganze Filmteile, zuerst Reihenfolge, danach Tonspuren und bewusst eines der zwei Verfahren. Die Hauptplayer-Schnittliste wird nicht angewendet oder verändert. QUICK erfordert sichtbare, eindeutige Mehrspurzuordnung und ausdrückliche Bestätigung; keine automatische Verfahrensumschaltung.
- **QuickCopyJoinService/QuickCopyMediaProbe**: kurze Medienkopf-/Kompatibilitätsprüfung, FFmpeg concat mit `-c copy`, bei unterschiedlicher Streamanordnung nur Streamcopy-Vorbereitung. Alle gewählten kompatiblen AAC-/AC-3-Paare erhalten. Keine Vollton-/Vollvideo-/Paketprüfung oder Sampleabweichungsgrenze im QUICK-Weg. Unterschiedliche H.264-Konfigurationshashes und Werkzeugwarnungen sind allein keine Fehler.
- Die QUICK-**Meckerecke – technische Hinweise** sammelt vorhandene Medienangaben und Werkzeugmeldungen über einen temporären Spool im bestehenden Protokoll. Keine zusätzlichen aufwendigen Prüfungen nur für Hinweise. Echte Prozess-, Ausgabe- und Dateischutzfehler bleiben Fehler.
- **Mp4BoxOriginDetector** liest begrenzt und asynchron die GPAC-Herstellerkennung aus MP4-Containerköpfen, ohne Medienpayload zu scannen oder Dateinamen zu raten. **JoinDialog** sperrt AUDIO-ENTHUSIAST bei mindestens einem erkannten GPAC/MP4Box-Teil, führt den Herkunftszustand bei Tauschen/Ersetzen mit und zeigt den Grund im festen Fußbereich. **Mp4JoinService** prüft die Sperre nochmals unter Lesesperren vor Medienverarbeitung. Fehlende Kennung bleibt unbekannt; bestehende Prüfungen bleiben aktiv.
- **Mp4JoinService** ist AUDIO-ENTHUSIAST: genau eine Spur je Teil, strenge Prüfung, direkte geprüfte RF64-Zusammensetzung ohne zusätzliche Gesamt-PCM-Kopie, einmaliges durchgehendes AAC-LC-Encoding und unveränderte Videokopie. **FfprobeStreamCopyVerifier.Join** behält seine strengen Uhren-/Audio-/Raster-/Paketprüfungen. Alte QUICK-Verifikationshelfer bleiben samt Tests als historische Prüflogik erhalten, werden vom pragmatischen Produktweg nicht aufgerufen.
- **JoinPhaseTimer** protokolliert Phasenzeiten. **BoundedJoinToolRunner** kapselt FFmpeg-Ressourcengrenzen und Abbruch für beide Dienste.
- **CutResult/CutOutputTimeline** tragen Ausgabedauer, Prüfstellen und Dateiidentität. QUICK meldet die Naht als **Estimated** aus der Concat-Containerlaufzeit, AUDIO-ENTHUSIAST behält nachgewiesene Zeiten. **CutCompletionDialog/CutReviewController** ermöglichen drei Sekunden Vorlauf und Tonspurwahl anhand tatsächlicher libmpv-IDs; Auswahl wird zurückgelesen.
- Der AAC-Notfallschnitt bleibt in **OtrCanAacEmergencyCutService/SelectedAudioSource** gesondert. Gemeinsame strenge Prüfungen und der eigenständige Tonspurkopiedienst bleiben unverändert; dessen zusätzlicher Menüeintrag ist ausgeblendet und für spätere Werkzeuge vorgemerkt.
- Feste Quellsnapshots, gesperrter Restore, Publish-Manifeste, Setup/Portable und SHA-256 sind umgesetzt. Seit Build 40 zusätzlicher Abgleich zwischen Voraussetzungstext und Motorversion. Nach Erfolg bekannte Arbeitsdateien löschen, bei Fehler/Abbruch Diagnose erhalten; unbekannte Inhalte nicht löschen. Alte Archive bleiben erhalten. Paketstand Build 47 mit ausdrücklicher Freeze-/Commit-/Push-/Veröffentlichungsfreigabe vom 31.10.2026.

[Verfahren, Nachweise und Grenzen](KLEBECENTER-QUICK-PRAGMATISCH-20261029.md), [Paketprüfung](RELEASE-1.0.2-BUILD47-RESULT.md).

Die folgenden POC-Abschnitte erläutern Grundarchitektur und Entstehung.

## Zielbild

```text
WPF-Oberfläche
      |
Anwendungslogik / ViewModels
      |
+----------------------+----------------------+
| Medienwiedergabe     | Medienanalyse        |
| mpv/libmpv           | ffprobe              |
+----------------------+----------------------+
      |
Cutlists            | Schnittmotoren | Server | später: Renamer | Stapel
```

## Projekte

- `CutAssistantNext.App` – WPF-Oberfläche und Startpunkt
- `CutAssistantNext.Core` – Modelle, Verträge und Anwendungslogik
- `CutAssistantNext.Media` – mpv/libmpv, ffprobe, gekapselte Werkzeuge und Klebecenter-Verarbeitung
- `CutAssistantNext.Cutlists` – Cutlist-Modell, Metadaten, Parser, Serialisierung sowie Datei-Ein- und -Ausgabe
- passende Testprojekte unter `tests/`

## Architekturregeln

- Die Oberfläche kennt keine DirectShow- oder ffprobe-Details.
- Externe Prozesse und native Bibliotheken werden hinter Schnittstellen gekapselt.
- Fachlogik bleibt unabhängig von WPF testbar.
- Pfade und Laufzeitabhängigkeiten werden nicht fest codiert.
- Fehler werden in verständliche Anwendungsmeldungen und technische Logs getrennt.

## Wiedergabe-POC – umgesetzte Architektur

Der libmpv-Spike verwendet folgende Aufteilung:

```text
CutAssistantNext.App
├── MainWindow und ViewModel
└── MpvVideoHost auf Basis von HwndHost
          |
          | stellt ein Windows-HWND bereit
          v
CutAssistantNext.Media
├── IMediaPlayerService
├── MpvMediaPlayerService
└── HanumanLibMpvClient
          |
          v
libmpv-2.dll
```

- Der WPF-spezifische Video-Host verbleibt in `CutAssistantNext.App`.
- `MpvVideoHost` erstellt ein natives untergeordnetes Windows-Fenster und stellt dessen Handle bereit.
- Die Einbettung erfolgt über die mpv-Option `wid`.
- Player-Zustand und Wiedergabesteuerung sind hinter `IMediaPlayerService` gekapselt.
- `MpvMediaPlayerService` verarbeitet Zustände, Position, Dauer, Fehler und libmpv-Ereignisse.
- `HanumanLibMpvClient` kapselt die konkrete Anbindung über `HanumanInstitute.LibMpv` 0.10.1.
- ViewModels kennen weder WPF-Fensterklassen noch mpv- oder native Typen.
- Die Ereignisschleife wird beim Beenden kontrolliert abgebrochen.
- libmpv wird freigegeben, bevor WPF das native Videofenster zerstört.
- Die vier nativen DLLs werden beim Build automatisch in den Ausgabe- und Publish-Ordner kopiert.

Die native Laufzeit wird mit `tools/setup-libmpv.ps1 -SourceDirectory <Ordner mit vier DLLs>` aus dem verifizierten CAN-libmpv-Kandidaten bereitgestellt. Das Skript prüft jede DLL vor und nach dem Kopieren gegen die SHA-256-Werte in [der Kandidaten-Dokumentation](libmpv/v0.41.0/README.md). Publish und internes Test-Setup übernehmen auch die zugehörigen Drittanbieterhinweise. Der zuvor verwendete Zhongfly-Build bleibt lokal als historischer Vergleich erhalten:

```text
Release:
  2026-07-30-74356c0fc6

Archiv:
  mpv-dev-lgpl-x86_64-20260730-git-74356c0fc6.7z

Archiv-SHA-256:
  a0a74229523685ba364d0c93168fa3a03e1af5b84a5bca592833b28aa9fe0023

libmpv-2.dll-SHA-256:
  B41C7D9F6499AB4F44978D6B30673EA403A471FD2069A49085C6185AB1CA3D94
```

Die eingebettete Wiedergabe wurde mit einer realen MP4-Datei einschließlich Bild und Ton erfolgreich geprüft. Die Anwendung beendet sich nach dem kontrollierten Freigeben von libmpv vollständig.

Die libmpv-Render-API bleibt eine spätere Alternative, falls HWND-Einbettung, WPF-Airspace oder gewünschte Overlays dies erforderlich machen.

## Schnittplanung – umgesetzte Architektur

- `RemoveSegment` in `CutAssistantNext.Core` beschreibt einen Bereich, der entfernt werden soll.
- `CutPlan` verwaltet Mediendauer und Entfernungsbereiche, sortiert sie chronologisch und verhindert ungültige Überschneidungen.
- `CutPlanViewModel` bildet Erfassung, Auswahl, Korrektur und Löschen für die WPF-Oberfläche ab; ab lokaler 1.0.3 enthalten die markierten Editorintervalle je nach Modus Entfernen oder Behalten. Erst der exportierte Snapshot ist stets ein echter Entfernungsplan.
- `CutTimelineTrack` visualisiert die Schnittbereiche, enthält aber keine fachliche Schnittlogik.
- Tabelle und Schnitt-Timeline verwenden dieselbe Auswahl.
- Die Benutzeroberfläche arbeitet bewusst mit Remove-Bereichen.
- Die klassische Cutlist-Ausgabe berechnet daraus die komplementären Keep-Bereiche.

## Cutlist-Erzeugung – umgesetzte Architektur

Die Cutlist-Erzeugung ist als eigenes Modul umgesetzt und von WPF sowie konkreten Schnittmotoren getrennt.

```text
CutAssistantNext.Core
├── Editing
│   ├── RemoveSegment
│   └── CutPlan
├── Naming
│   ├── NameTemplateContext
│   └── NameTemplateRenderer
└── Metadata
    ├── TechnicalNotice
    └── TechnicalNoticeDetector
          |
          v
CutAssistantNext.Cutlists
├── Editing
│   ├── CutlistKeepSegment
│   └── CutlistKeepSegmentBuilder
├── Metadata
│   ├── CutlistGeneralMetadata
│   ├── CutlistInfoMetadata
│   └── CutApplicationInfo
├── Model
│   └── CutlistDocument
├── Serialization
│   ├── CutlistParser
│   └── CutlistSerializer
└── IO
    ├── CutlistFileReader
    └── CutlistFileWriter
```

Architekturregeln:

- `CutAssistantNext.Cutlists` hängt von `CutAssistantNext.Core` ab, nicht von `CutAssistantNext.App` oder `CutAssistantNext.Media`.
- Die Benutzeroberfläche und das Core-Schnittmodell arbeiten mit Remove-Bereichen; `CutlistKeepSegmentBuilder` bildet daraus die komplementären Keep-Bereiche für das klassische Cutlist-Format.
- `NoOfCuts` wird aus der tatsächlichen Anzahl der Keep-Bereiche abgeleitet und gegen das Dokumentmodell validiert.
- `CutlistDocument` bündelt `[General]`, Keep-Bereiche und `[Info]` als typisiertes Modell.
- `CutlistSerializer` erzeugt den Cutlist-Inhalt unabhängig vom Dateisystem.
- `CutlistFileWriter` übernimmt die Dateiausgabe als UTF-8 ohne BOM mit CRLF-Zeilenenden.
- Zeit- und Zahlenwerte werden kulturunabhängig serialisiert.
- `StartFrame` und `DurationFrames` bleiben optionale spätere Kompatibilitätsfelder.
- Technische Hinweise wie eine `.avi`-Dateiendung bei tatsächlich erkanntem MP4/ISO-BMFF-Container entstehen in `CutAssistantNext.Core` und werden erst im Cutlist-Modul auf `OtherError` und `OtherErrorDescription` abgebildet.
- Die Namensbildung liegt in `CutAssistantNext.Core.Naming`, weil derselbe erzeugte Basisname für `SuggestedMovieName` und später für den Ausgabedateinamen verwendet werden soll.
- Namensmaske, Standardautor und Schnelltexte sind Benutzereinstellungen und keine fest codierten Cutlist-Werte.
- Die Identität eines Schnittprogramms wird über `CutApplicationInfo` beschrieben. Der lokale Installationspfad eines Schnittmotors gehört nicht in die Cutlist-Metadaten.
- Cutlist-Reader und Parser sind umgesetzt. Beim Einlesen wird zunächst UTF-8 verwendet; historische Windows-1252-/ANSI-Dateien werden als Kompatibilitätsfall unterstützt.
- Serversuche, Download und direkter Upload sind in `CutAssistantNext.App` gekapselt und verwenden dieselbe konfigurierte persönliche Server-URL.
- Heruntergeladene Server-Cutlists verwenden denselben fachlichen Lade- und Prüfweg wie lokale Cutlists.
- Der direkte Upload arbeitet ausschließlich mit einer zuvor lokal gespeicherten oder bewusst lokal geladenen Cutlist.
- Für den Server-Upload wird aus dem gespeicherten `CutlistDocument` eine separate kompatible Kopie erzeugt; die lokale Original-Cutlist wird nicht verändert.

Die Kompatibilitätsdetails der erzeugten Dateien sind in ADR-007 festgelegt und durch automatisierte Tests abgesichert.

## Offene Entscheidungen

- möglicher späterer Wechsel von der HWND-Einbettung zur libmpv-Render-API
- Strategie für Aktualisierungen der fest versionierten nativen Laufzeit
- MVVM-Hilfsbibliothek oder möglichst wenige externe Pakete
- Persönliche neue Paket-/Installationsabnahme; Setup-/Portable-Konzept ist umgesetzt

## Veröffentlichter Stand Build 41

CAN 1.0.2 Build 41 mit otr-can 0.1.6 veröffentlicht. Nach erfolgreichem Kleben werden bekannte Arbeitsdateien, Erfolgsprotokoll und leerer Arbeitsordner bereinigt; Fehler/Abbruch erhalten Diagnose. Gesperrte oder fremde Inhalte werden gemeldet und erhalten. [Veröffentlichungsnachweis](RELEASE-1.0.2-PUBLISHED-20261027.md).


## Responsive Ansicht des Hauptfensters

Die native Fensterplatzierung und die WPF-Anordnung arbeiten getrennt. Nach dem ersten WPF-Layout und bei Änderungen des äußeren Inhaltsbereichs bündelt ein Dispatcher-Auftrag die Neubewertung. Beide Power-User-Ansichten benötigen mindestens 1.100 DIP nutzbare Viewport-Breite. Power-User 2 prüft zusätzlich die gemessene Schnittmarkerreihe. Die Benutzerauswahl und die aktive Ansicht sind getrennt. Das Viewport-Ereignis berücksichtigt ausschließlich das Haupt-ScrollViewer-Steuerelement mit geänderter Breite oder Höhe. Änderungen des Scrollversatzes und Ereignisse von untergeordneten ScrollViewern führen zu keiner Neubewertung über diesen Handler. Der [Umsetzungs- und Prüfbericht](POWER-USER-LAYOUT-UMSETZUNG-BUILD73-20261128.md) erläutert die Rückkopplung der automatischen Scrollbar.
