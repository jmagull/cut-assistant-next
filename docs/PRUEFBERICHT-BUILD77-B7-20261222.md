# Build 77 – B7: Umsetzung und technische Prüfung, 22.12.2026

**Entwicklungsbasis:** `69d9c3a463be3e8079e66199a883753e5160040e`, Branch `can/cluster-a-otr-can-light`, Ausgangsstatus sauber. Ausschließlich dieser vorhandene Entwicklungsordner wurde bearbeitet; keine Veröffentlichung und kein weiterer Checkout. B8, Build 76 und main bleiben unverändert.

## Umsetzung

- Bewertbare fremde Server-Cutlist: eine bedingt sichtbare Aktion **Cutlist bewerten …** in der Standard- und den Power-User-Ansichten. Diese öffnet direkt den bestehenden Bewertungsdialog. Der bisherige Vorschaltdialog wurde aus Code und Fensterkatalog entfernt. Erfolgreicher Import aktiviert die Herkunft; Wechsel und normales Beenden lösen keinen Bewertungsdialog aus. Schutz vor Verwerfen ungesicherter Arbeit bleibt erhalten.
- Keine vorausgewählte Note, kein Versand ohne **Absenden**. Bei bestätigter Serverannahme und gespeichertem Abschlussstatus schließt der Editor selbstständig. Die vorhandene `CutlistFeedbackBanner`-Komponente zeigt ungefähr vier Sekunden „Cutlist-Bewertung gesendet.“. Ein gespeicherter Versandversuch bleibt auch bei unklarem Resultat oder fehlgeschlagener Abschluss-Persistenz maßgeblich; die Warnung bleibt dann sichtbar. Keine automatische Wiederholung, keine Änderung des HTTP-Vertrags oder der Herkunfts-/Duplikatschlüssel.
- Batch-Zeilen bleiben auch nach persönlicher Freigabe und optionalem Upload oder Bewertung in der Sitzung sichtbar. Bewertung eines erfolgreich geschnittenen, bewertbaren Films ist nicht an seine persönliche Freigabe gekoppelt. Eigene Uploads bleiben nach persönlicher Freigabe und ausdrücklicher Zustimmung möglich; „Ohne Upload fortfahren“ entfällt. Unausgelöste Serveraktionen sind keine offenen Aufgaben. Tatsächlich offene Aufträge und laufende Übertragungen werden wie bisher beim Beenden berücksichtigt. Keine automatische Auswahl, Freigabe, Bewertung oder Veröffentlichung.
- Bewertungsstatus wird lokal geprüft und bei fehlender sicherer Verfügbarkeit wird keine unsichere Übertragung angeboten. Das Einreihen und die Schnittarbeit werden nicht von freiwilligen Bewertungsmetadaten abhängig gemacht. Dieselbe Herkunft bleibt auch nach dem Einreihen im Hauptfenster verfügbar; der persistierte Versandversuch verhindert Doppelsendungen über Hauptfenster und Batch hinweg. Keine neue Sitzungspersistenz oder Einstellung.
- Keine Änderung der Schnittmotoren, Audio-/Bildzeitprüfungen, Schnittgrenzen oder Freigabe-/Ausgabeidentitätsprüfung, keine Änderung an Originalen oder existierenden Schnittergebnissen.

## Automatisierte Nachweise

Letzter inkrementeller Release-Build `dotnet build CutAssistantNext.sln -c Release --no-restore -p:CanBuildNumber=77 -m:1`: **0 Fehler, 6 vorbestehende NU1900-Warnungen** (NuGet-Sicherheitsdaten in der lokalen Ausführungsumgebung nicht erreichbar). Keine verbleibende neue Compilerwarnung.

Gezielter Testlauf `CutlistRating*`, `CutToolLayoutTests`, `CutlistFeedbackUiTests`, `WindowGeometryCatalogTests`: **162/162 bestanden**, 0 Fehler, 0 übersprungen. Darunter echter modaler Editor mit automatischem Schließen, Schließen ohne Versand, Versandversuchsschutz, unklare Antworten und Persistenzfehler, direkte Aktion, lokale/Server-Cutlist-Wechsel, normales Beenden ohne Bewertung, Schutz ungesicherter Arbeit, laufende Serveraktionen, beibehaltene Batch-Zeilen, Freigabe unabhängig von Bewertung, erneutes Bewerten/Upload ohne Doppelversand. HTTP- und Versandtests verwenden Testdoubles; keine echte Testbewertung oder Testveröffentlichung ausgeführt. Alte Tests für die bewusst entfernten vorgeschalteten Bewertungsentscheidungen wurden durch Prüfungen des neuen Ablaufs ersetzt.

Vollständiger Regressionstest derselben Release-Fassung, ohne Ausschlussfilter:

| Suite | Gesamt | Bestanden | Fehler | Übersprungen |
| --- | ---: | ---: | ---: | ---: |
| Core | 221 | 221 | 0 | 0 |
| Media | 431 | 427 | 2 | 2 |
| App | 1956 | 1952 | 4 | 0 |
| Cutlists | 80 | 80 | 0 | 0 |
| **Summe** | **2688** | **2680** | **6** | **2** |

Referenz: zuletzt gesicherte P1-Gesamtregression 2693 gesamt, 2687 bestanden, 4 ACL-Fehler, 2 übersprungen. Die Nettozahl verändert sich auch durch den Wegfall der separaten Vorschaltentscheidung und ihre abgelösten Testvarianten. Kein neuer B7-/App-Funktionsfehler im vorliegenden Lauf. Ein vollständig grüner Regressionstest bleibt offen.

**Unverändert reproduzierte ACL-/Berechtigungsfälle** (Testumgebung; nicht als bestanden zählen):

- `Build62SettingsTests.WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe`
- `CutlistAutomaticSaveTests.RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions`
- `WorkingDirectoryInfoTests.MissingReadPermissionIsReportedAndAclIsRestored`
- `MovieOutputTargetResolverTests.RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind`

**Werkzeugprozess-Timeouts:** `ToolProbeRunnerTests.ConcurrentReadersAvoidDeadlockOnLargeHelpOutput` und `ToolProbeRunnerTests.ReadsBothOutputStreamsAndPreservesFailureExitCode`; jeweils Timeout bei zehn Sekunden im unveränderten Werkzeug-Prüfpfad. Die derzeit instabile lokale PowerShell-Initialisierung ist ein plausibler Umgebungseinfluss. Der anschließende isolierte Lauf der gesamten Testklasse bestand **6/6 in einer Sekunde**, einschließlich der beiden zuvor fehlgeschlagenen Fälle. Dies spricht gegen einen reproduzierbaren B7-Funktionsfehler. Der vollständige erste Lauf bleibt unverändert dokumentiert; die Einzelnachprüfung wird nicht hineingerechnet.

**Unverändert übersprungen:** `Mp4BoxRunnerConcatIntegrationTests.TailSplitReportsMissingOutputOrKeepsOneValidFrame` und `ConcatenatesThreeSegmentsWithAllStreamsInOriginalOrder`. Keine künstliche Ausweitung der persönlichen Abnahme auf diese Fälle.

**Abschließender vollständiger Wiederholungslauf:** erneut exakt 2688 gesamt / 2680 bestanden / 6 fehlgeschlagen / 2 übersprungen, mit denselben sechs Fehlernamen und denselben zwei übersprungenen Fällen. Damit bleibt insbesondere der Werkzeug-Timeout im Gesamt-Testkontext offen, obwohl die isolierte Klasse grün ist. Die Ergebnisse sind nicht zusammen- oder schöngerechnet. Kein B7-Funktionstest ist fehlgeschlagen. Beide vollständigen TRX-Sätze und der isolierte Nachlauf werden gesichert.

## Portable, Sicherung und persönliche Abnahme

Die separate Portable-Prüffassung befindet sich in `artifacts/prueffassung-2.0.0-build77-b7/Portable/CutAssistantNext.App.exe`, Version 2.0.0.77, Produktversion `2.0.0+build.77`. 17 Programmdateien entsprechen per SHA-256 dem Build; 106 Werkzeugdateien der vorherigen Bildzeit-Fallback-Prüffassung sind bytegleich. Die App-DLL hat SHA-256 `84C0D92CD1309F825BBED23AA86A91238200D94950471C11216BA1C23965DBCB`. Paket- und Bundle-Prüfsummen, Commit-ID und Test-TRX liegen separat im B7-Artefaktordner.

**Persönlicher B7-Stand:** noch nicht durchgeführt. [Kurze Anleitung für normale Arbeitsabläufe](PRUEFHINWEISE-BUILD77-B7.md), kein künstlicher Serverfehler und keine verpflichtende Testbewertung. Der [KISS-Abnahmestand](ABNAHMESTAND-BUILD77-KISS-20261222.md) bleibt bestehen, insbesondere noch offene reale Korrekturprüfung B4/B5/B6 und vollständig grüner technischer Lauf. B8 bleibt ohne Freigabe zurückgestellt.
