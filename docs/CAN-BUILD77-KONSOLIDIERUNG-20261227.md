# Cut Assistant Next 2.0.0.77 – Konsolidierungs- und Prüfbericht

Stand 27.12.2026 · **funktional abgeschlossen, persönlich abgenommen, konsolidiert; unveröffentlicht.** Kein weiterer Checkout, keine Änderung am regulären Repository oder an main, kein Push oder neuer Tag. Finale Programm-/Setup-/ZIP-Paketierung ausschließlich nach gesonderter Freigabe.

## 1. Verbindlicher Quellstand

| Rolle | Commit |
| --- | --- |
| Eingefrorener veröffentlichter Build 76 (aus vorhandener Release-Dokumentation) | `697830b7279310419196e94ee9d62309ea6199cc` |
| Persönlich abgenommener letzter Funktionsstand Build 77 | `882d5d160c5610eff851f8d90f01f01834296c20` |
| Dokumentierte persönliche Gesamtabnahme / Arbeitsbasis / Release-Testlauf | `d1d581975fdbe0b84a7e0db283f870992d001f31` |

Der bestehende Arbeitsordner `C:\Users\joerg\Documents\GitHub\cut-assistant-next\artifacts\development\can-build77-cluster-a` und Branch `can/cluster-a-otr-can-light` wurden vor Arbeitsbeginn verifiziert; Git-Status war sauber. Alle Funktionsänderungen zwischen Build 76 und dem persönlich abgenommenen Funktionsstand sind dort bereits in der gemeinsamen Historie enthalten; kein Merge erforderlich. Der Vergleich `697830b..882d5d1` umfasst 113 geänderte Dateien (7.629 Einfügungen, 840 Löschungen, einschließlich der Entwicklungsdokumentation). Die Nachfolger des Funktionscommits bis einschließlich Konsolidierung ändern ausschließlich Markdown-Dokumentation. Keine Änderung an Programmcode, Testcode, Schnittmotoren, Versionseinstellungen, Build- oder Paketierskripten. Die vollständige Commit- und Dateiliste seit Build 76 sowie der neue Dokumentationscommit/Git-Status stehen im lokalen Nachweisordner.

## 2. Nachvollziehbare Neuerungen seit Build 76

| Arbeitspaket / Funktionscommit(s) | Funktionsumfang | Persönlicher und technischer Entwicklungsnachweis |
| --- | --- | --- |
| Cluster A (`fa20910`, `2f77342`, `71a9f13`, `7e438d2`) | Strenge Spur-Abwahl für Light einschließlich nachgewiesen konstanten 50 fps / 20-ms-Raster, ausdrücklich bestätigte MP4Box-Alternative, gemeinsame verständliche und kompakte Einzel-/Batch-Entscheidungsansicht, nur tatsächlich verfügbare Optionen, sichtbarer Warnhinweis. | „Bon Appetit“ und „Furiosa Teil 1“, gemeinsame Dialog-Sichtprüfung, weitere Unterfälle technisch abgedeckt. [Cluster A](PRUEFHINWEISE-BUILD77-CLUSTER-A.md) |
| B1/B2 (`a3a336e`; Abnahme `acc923e`) | Nicht blockierende kurze Erfolgsmeldungen beim lokalen/Server-Laden und Speichern, besondere Umrechnungs-/Warnhinweise sowie Schutzmechanismen bleiben erhalten. | Persönlich erfolgreich am 20.12.; Fremd-Cutlist-Überschreibschutz später nachgeholt. [B1/B2](PRUEFHINWEISE-BUILD77-B1-B2.md) |
| B3/B9 (`506c0d9`; Abnahme `145f37c`) | Einstellbarer und persistenter Batch-Speicherstandard für veröffentlichte unveränderte Cutlists ohne lokale Kopie. Vorrang passender lokaler Dateien, Speicherpflicht und Verlustschutz folgen unveränderter Fachlogik. | Persönlich 11/11 am 20.12. [B3/B9](PRUEFHINWEISE-BUILD77-B3-B9.md) |
| B4/B5/B6 (`d99e398`, `6ca26f8`) | Explizite Kontrollplayer- und Einzel-/Batch-Freigabe ohne doppelte Bestätigung, zugehöriges Abschlussfenster schließt mit, gültige Ausgabeidentität und alter Film geschützt, deutsch/fett/dunkelrot dargestellte Batch-Fehlerhinweise. | Persönlich 9/14 (1–9), Nr. 10 ausschließlich technisch akzeptiert, weitere Layout-/Schutzprüfungen ausreichend technisch bzw. durch vorhandene Praxis belegt. Nr. 11/12 vollständiger natürlicher Batch-Korrekturablauf nicht gesondert persönlich berichtet; Schutzlogik nachgewiesen. [B4/B5/B6](PRUEFHINWEISE-BUILD77-B4-B5-B6.md) |
| FFmpeg-Vergleich (`cb294ac`, nur Dokumentation) | Versionsabhängiger AAC-Grenzfall untersucht; neuer Git-Build `2d91dece3c` funktionierte im vorher gescheiterten Fall, ohne Prüfabschwächung. Keine allgemeine Mindestversion abgeleitet. | „Das Reich der Sonne“, strenge Paket-/Zeitstempelverifikation nach Spur-Abwahl erfolgreich. [FFmpeg-AAC](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md) |
| P1 Bildzeit-Fallback (`c5deb5b`) | Typisierte uneindeutige Bildzeiten, sicherer Abbruch, nach Eignungsprüfung bewusst wählbarer MP4Box-Fallback mit unveränderten Behaltebereichen; erneutes Einreihen nur des betroffenen Auftrags für nächsten Start. Kein automatischer Wechsel und keine Zeitstempelkorrektur. | Zusammengefasste persönliche Praxisabnahme „alles check :-)“, reale positive und negative AVI-/MP4-Fälle, Detailvarianten technisch. [P1](PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md) |
| B7 (`74e4887`, `0285659`) | Freiwillige direkte Cutlist-Bewertung ohne Abfrage beim Wechsel/Beenden; nach bestätigtem Versand automatisch schließen; kein Pflicht-Upload, offene Schnittaufgaben und laufende Übertragungen geschützt. Abschlusslogik korrigiert, später durch Tableau-Anzeige weiterentwickelt. | Zwei reale erfolgreich bewertete Filme, Bewertungen auf cutlist.at angekommen; Abschlusspunkt persönlich abgenommen. [B7](PRUEFHINWEISE-BUILD77-B7.md), [Abschlusskorrektur](PRUEFBERICHT-BUILD77-B7-ABSCHLUSSLOGIK-20261226.md) |
| B8 (`667f397`) | Mehrfachauswahl in Prüfen und dynamischer Zähler freigabefähiger ausgewählter Aufträge; ausdrücklicher Klick, Identitätsprüfung je Ausgabe, kein automatisches Freigeben. | Persönlich abgenommen, 42/42 gezielte Tests. [B8](PRUEFHINWEISE-BUILD77-B8.md) |
| Tableau (`6fc3172`) | Fünf Spalten einschließlich Erledigt, neun farbige Sitzungszähler, Status-/Aktionskennzeichnung, bewusstes Entfernen ohne Dateilöschung, Protokoll und erneute Prüfung bleiben erreichbar. | Sicht-/Praxisabnahme einschließlich blauer Auswahl und neutraler Zustände, 100/100 gezielte Tests. [Tableau](PRUEFHINWEISE-BUILD77-TABLEAU.md) |
| Upload-Korrektur (`2367e20`) | Eigene bewusst korrigierte Cutlist-Fassung erneut ausdrücklich hochladbar; reine Metadatenkorrektur in Erledigt bei passendem Film, geänderte Grenzen erst nach neuem geprüftem Schnitt. Schutz fremder und unveränderter Fassungen und früherer Servereinträge; bestätigte Fassung einmal zählen. | Persönlich abgenommen, 156/156 gezielte Tests. [Upload](PRUEFHINWEISE-BUILD77-UPLOAD-KORREKTUR.md) |
| Usability (`7e96149`, `882d5d1`) | Kopierbarer schreibgeschützter Dateiname; dauerhaft gespeicherte tatsächlich dargestellte Breiten der vier Tastenkürzelspalten unabhängig von Tastenbelegungen. | Kopierfunktion persönlich abgenommen; nach negativen ersten Spaltentest Nachkorrektur und erfolgreiche persönliche Wiederherstellung nach Neustart; 184/184 zuvor, 130/130 gezielte Tests der Nachkorrektur. [Usability](PRUEFHINWEISE-BUILD77-USABILITY.md), [Spaltenbreiten](PRUEFHINWEISE-BUILD77-SPALTENBREITEN.md) |

Die [persönliche Gesamtabnahme](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md) ist maßgeblich; die [historische KISS-Abnahme](ABNAHMESTAND-BUILD77-KISS-20261222.md) und die jeweiligen Einzelbelege bleiben erhalten. Nicht einzeln berichtete persönliche Detailvarianten werden nicht nachträglich als bestanden behauptet. Keine neue umfangreiche persönliche Funktionsprüfung verlangt.

## 3. Abschließender Release-Build und vollständige Regression

Die vollständige Solution wurde im bestehenden Verzeichnis mit .NET SDK 10.0.303 erstellt und ohne Testfilter ausgeführt:

```powershell
dotnet build CutAssistantNext.sln -c Release --no-restore -p:CanBuildNumber=77 -m:1
dotnet test CutAssistantNext.sln -c Release --no-build --no-restore -p:CanBuildNumber=77 -m:1 --logger trx --results-directory <lokaler-Nachweisordner>
```

In diesem Testprozess waren CLI-/VSTest-Telemetrie deaktiviert und TEMP/TMP auf einen separaten projektlokalen Ordner unter dem Nachweisverzeichnis gesetzt. Für die vollständige native Matrix waren `CAN_MP4BOX_TEST_EXE`, `CAN_FFMPEG_TEST_EXE` und `CAN_FFPROBE_TEST_EXE` auf die vorhandenen EXE-Dateien gesetzt. Keine Änderung der Benutzerprofile oder globalen Werkzeugkonfiguration. Testwerkzeuge: GPAC 26.07-rev0-ga07cbfff-master, zusammengehöriger FFmpeg-/ffprobe-Build 2026-10-12-git-615b07170e. Der Versionstest von MP4Box meldete zusätzlich fehlenden Schreibzugriff auf seine GPAC-Profil-Testdatei; native Tests liefen dennoch sämtlich erfolgreich. Der ältere FFmpeg-Build in dieser synthetischen Testmatrix ist nicht der reale erfolgreiche AAC-Grenzfall mit dem späteren Git-Build.

| Suite | Gesamt | Bestanden | Fehlgeschlagen | Übersprungen |
| --- | ---: | ---: | ---: | ---: |
| Core | 221 | 221 | 0 | 0 |
| Media (einschließlich nativer MP4Box-Matrix) | 435 | 435 | 0 | 0 |
| App | 1.972 | 1.972 | 0 | 0 |
| Cutlists | 80 | 80 | 0 | 0 |
| **Gesamt** | **2.708** | **2.708** | **0** | **0** |

Build-Exitcode **0**, Test-Exitcode **0**. Vier TRX-Dateien enthalten gemeinsam 2.708 Ergebniseinträge, alle `Passed`. Gegenprüfung der zuvor offenen Fälle im vollständigen Lauf:

- Alle vier ACL-Fälle (`RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind`, `RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions`, `WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe`, `MissingReadPermissionIsReportedAndAclIsRestored`) **bestanden**.
- Beide vormals zeitweise fehlerhaften `ToolProbeRunnerTests` (parallele Leser und Ausgabeströme/Exitcode) und `CutToolRunnerTests.CancellationTerminatesChildProcessBeforeReturning` **bestanden**.
- Alle sechs nativen MP4Box-Varianten (vier Verkettungen/Spurreihenfolgen und zwei Endsegmentfälle) **bestanden**, nicht übersprungen.

Die Ergebnisse der früheren vollständigen und gezielten Läufe bleiben als historische Nachweise unverändert; keine Addition unterschiedlicher Testläufe. Damit ist der zuvor offene vollständig grüne Regressionstest für diesen unveränderten Funktionsstand nachgewiesen.

### Einordnung der sieben Buildwarnungen

Release-Build **0 Fehler / 7 Warnungen**. Alle Warnungen sind **NU1900**: NuGet konnte den Dienstindex der Sicherheitsrisikodatenquelle `https://api.nuget.org/v3/index.json` in dieser Umgebung nicht laden. Betroffen sind App, Media, das temporäre WPF-Projekt der App sowie die vier Testprojekte. Keine Compilerwarnung im funktionalen Quellcode, keine erkannte neue Funktionsregression. Die Warnungen wurden nicht unterdrückt. Die fehlenden aktuellen Sicherheitsdaten sind jedoch **kein Nachweis von Schwachstellenfreiheit**; regulären NuGet-Sicherheitsdatenabgleich vor der Veröffentlichung ermöglichen bzw. dokumentiert bewerten. Die Abhängigkeiten wurden nicht aktualisiert, um den persönlich abgenommenen Stand zu erhalten.

## 4. Versions- und Integritätsprüfung

Die Release-EXE weist Dateiversion **2.0.0.77** und Informationsversion **2.0.0+build.77** aus. Die sichtbare Produktversion bleibt 2.0, libmpv 0.41.0 und otr-can 0.1.7 einschließlich Light bleiben unverändert. `Version.props` belässt bis zur ausdrücklich freigegebenen Paket-/Veröffentlichungsphase den stabilen Standard 76; für lokale Build-77-Builds wird die Buildnummer ausdrücklich übergeben. Dies vermeidet einen vorgezogenen stabilen Versionswechsel oder das Hochzählen per Entwicklungs-Buildskript. `package-release.ps1` verlangt die explizite Buildnummer.

Alle sieben neu gebauten Programmbibliotheken entsprechen per SHA-256 den vom App-Testprojekt tatsächlich verwendeten DLLs. Vergleich der 17 Programmdateien des neu gebauten Release-Verzeichnisses mit der vorhandenen persönlich abgenommenen Portable-Prüffassung:

- **13/17 bytegleich**, darunter EXE, Core, Media, Cutlists und die nativen Wiedergabebibliotheken. App-DLL und die drei Spotlight-DLLs sind nicht bytegleich. Die drei Spotlight-Informationsversionen enthalten die jeweils andere Git-Revision (vorher `7e96149…`, jetzt `d1d5819…`), entsprechend dem Neubuild nach Dokumentationscommits. Die App-DLL hat weiterhin dieselbe Dateiversion und Informationsversion; ihre genaue binäre Abweichungsursache wurde nicht vollständig aufgeschlüsselt.
- Bei allen vier abweichenden DLLs stimmen die verglichenen geordneten Methodennamen, IL-Bytes der Methoden, geprüften Basisfelder der Methodenkörper/Exception-Regionen und der gesamte eingebettete verwaltete Ressourcenbereich überein (Methodendefinitionen 5.116 / 150 / 107 / 207). Dies belegt die geprüften Inhalte, nicht Byteidentität oder die Gleichheit sämtlicher Metadaten. Quellcode und Abhängigkeiten sind seit dem persönlich abgenommenen Funktionscommit unverändert. Die SHA-Vergleichs- und verwalteten Inhaltsnachweise liegen separat vor.
- Vorhandene abgenommene Portable-Dateien und ZIP-/Bundle-Nachweise sind nicht ersetzt worden; 266/266 Dateien der früheren Portable-Prüffassung und 12/12 Dateien ihrer Sicherung wurden erneut per SHA-256 erfolgreich kontrolliert. Finales Setup/ZIP muss später anhand der tatsächlich für die Paketierung verwendeten und getesteten Programmdateien sowie des passenden Quellstands geprüft werden. Der neue Dokumentationscommit kann beim späteren Neubuild wiederum Versionsmetadaten der Spotlight-Bibliotheken beeinflussen; die Übereinstimmung des späteren Paketsatzes nicht vorwegnehmen.

## 5. Dokumentationsstand und Folgeschritte

Aktualisiert sind README (Projekt und Dokumentationsindex), CHANGELOG, Versionsübersicht, aktueller Projektstand, integrierte Funktionen, Architektur/Fensterkatalog, Nutzer-, Werkzeug-, Tastenkürzel- und Installationsanleitung, die historischen Paketabnahmen mit eindeutiger Zuordnung sowie die [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md). Die neue [Batch-CAN-Anleitung](BATCH-CAN-BUILD77.md) beschreibt Speicherstandard, fünf Spalten, Zähler, Einzel-/Sammelfreigabe, Korrektur, freiwillige Bewertung und erneuten Upload. Alte Build-63-Anleitung und Build-77-Entwurf sind als historisch gekennzeichnet. Die vollständigen [Release Notes 2.0.0](RELEASE-NOTES-2.0.0.md) unter dem vom Paketierskript erwarteten Dateinamen und die [Build-77-Prüfhinweise](PRUEFHINWEISE-BUILD77.md) sind vorbereitet, nicht veröffentlicht. Frühere Build-76-Nachweise bleiben erhalten.

Die neu vorgemerkten Punkte MPEG-2 für OTR-R-Gruppen, optionale H.264-Arbeitskopie, benutzerübergreifende Cutlist-Suche/Zeitachsenkompatibilität, favorisierte Autoren, Auto-Batch-CAN und Schnittvorschau aller Übergänge mit einstellbarer Dauer bleiben zukünftigen Builds vorbehalten; bestehende Merkliste-Punkte erhalten. Keine Funktion vorgezogen.

**Zum ursprünglichen Konsolidierungsabschluss noch ausstehend:** finale Paketierung, vollständiger NuGet-Audit und anschließende persönliche Paketabnahme. Am 27.12.2026 wurden der persönliche NuGet-Gegenlauf (11/11, keine anfälligen Pakete oder Abruffehler) und die ausdrückliche Freigabe zur finalen Paketierung gemeldet; siehe [Sicherheitsprüfbericht](CAN-BUILD77-NUGET-SICHERHEITSPRUEFUNG-20261227.md). Gezielt offen bleibt die persönliche Paketabnahme (Installation/Upgrade/Portable/Version, keine erneute umfassende Funktionsprüfung). Die vorhandene generische Paketierlogik erwartet die nun bereitgestellten Release Notes und Prüfhinweise; bei der späteren Paketfreigabe muss die Aufnahme aller aktuellen Build-77-Anwenderdokumente und passenden relativen Verweise in das Paket überprüft werden. Kein Paketier- oder Veröffentlichungsskript in diesem Abschnitt ausgeführt oder verändert. Der bislang nicht gesondert persönlich gemeldete natürliche B4/B5/B6-Korrekturablauf bleibt als genau solcher historischer Nachweis vermerkt, nicht als neues Pflichtprogramm.

Lokale technische Nachweise ausschließlich unter `artifacts/konsolidierung-build77-20261227`: Build-/Testprotokolle, vier TRX-Dateien, Versions-/Hash-Vergleiche, vollständige Commit-/Dateiliste, Dokumentationscommit, Git-Bundle und SHA-256-Manifest. Das Bundle sichert nur den Quell- und Dokumentationsstand; es wird kein neuer Programmpaketsatz erzeugt. Auf ausdrücklichen Folgeauftrag warten.

**Nachtrag, Paketierungsfreigabe 27.12.2026:** Sicherheitsdatenabgleich außerhalb der Sandbox persönlich erfolgreich (11/11 Projekte, direkte und transitive Abhängigkeiten, keine anfälligen Pakete, keine Warnungen/Abruffehler, Exitcode 0). Die Versionseinstellung wird ausschließlich auf den bereits getesteten Build 77 angeglichen. Der Paketsatz nutzt die vorhandenen, per SHA-256 mit dem vollständigen Regressionstest abgeglichenen Programmdateien, statt diese neu zu bauen. Setup und Portable werden aus demselben Bestand erstellt. Veröffentlichungsfreigabe bleibt ausdrücklich ausstehend.

## Endgültige Release-Freigabe – 27.12.2026

Der Anwender hat die persönliche Funktions- und Paketabnahme ausdrücklich bestätigt: Setup und Portable erfolgreich, Installation, Start, Einstellungen und Deinstallation geprüft. 8/8 Paketsatz-Prüfsummen, 637/637 Portable-ZIP-Dateien und 637/637 installierte Manifestdateien in der Windows-11-VM; Programm und Setup 2.0.0.77. Regression 2.708/2.708 und persönlicher NuGet-Audit 11/11 bleiben gültig. Endgültige Freigabe zur Übernahme nach GitHub main, Veröffentlichung und Latest-Status erteilt. Keine erneute Kompilierung, Paketierung oder Regression. Der frühere Paketsatz und sein eingebetteter Dokumentationsstand bleiben byteidentisch; dieser Nachtrag dokumentiert die nach der Paketierung erfolgte Abnahme. Eine tatsächlich erfolgte Veröffentlichung wird erst durch Remote-Prüfnachweise bestätigt.
