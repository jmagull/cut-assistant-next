# CAN 2.0 – Build 77 – Zusammengeführter Abnahmestand

Stand: 22.12.2026 · Entwicklungsstand **2.0.0.77**, unveröffentlicht.

**Späterer Abschluss:** Die nachfolgenden historischen Nachweise bleiben unverändert maßgeblich für den damaligen Stand. B7/B8 und die anschließenden Korrekturen sind inzwischen persönlich abgenommen; die abschließende Rückmeldung und der unveränderte Funktionscommit stehen im [persönlichen Entwicklungsabschluss vom 27.12.2026](ABNAHMESTAND-BUILD77-ABSCHLUSS-20261227.md).

Geprüfter Funktionscommit: `c5deb5b1dacdfb6527551c6be416430e1cf3daf6`.
Die dazugehörige Portable-Prüffassung und die Originalprüfnachweise bleiben
unverändert erhalten. Dieser Nachtrag bündelt die bisherigen Ergebnisse und
setzt den ausdrücklichen Anwenderauftrag zur risikoorientierten, vereinfachten
persönlichen Abnahme um, nicht eine Freigabe zur Veröffentlichung.

## 1. KISS – drei unterschiedliche Nachweisarten

- **Persönlich bestätigt:** tatsächlich vom Anwender gemeldeter Praxistest.
  Eine zusammenfassende Rückmeldung bestätigt die betreffenden genannten
  Praxisfälle, aber nicht automatisch jede denkbare Untervariante.
- **Technisch ausreichend nachgewiesen:** reproduzierbare, erfolgreich
  ausgewertete automatisierte Prüfung bzw. technischer Gegenlauf. Ein
  technisch nachgewiesener Sonderfall muss nicht zusätzlich künstlich
  am Arbeitsplatz ausgelöst werden. Er zählt nicht als persönlich geprüft.
- **Offen:** relevantes Risiko ohne hinreichenden Nachweis. Persönliche
  Abnahme auf den tatsächlichen Arbeitsablauf beschränken; technische
  Umgebungs-/Integrationsprüfungen separat verfolgen.

Die Kriterien für die Freigabe **eines geschnittenen Films** ändern sich
nicht. Technischer Schnitterfolg, Öffnen, Abspielen, Schließen und die
Abnahme des Programms sind keine persönliche Filmfreigabe. Der Anwender
bestimmt bewusst selbst. Alle Schutz- und Warnmechanismen bleiben bestehen.

## 2. Zusammenführung der persönlichen Praxistests

| Arbeitspaket | Bestätigt durch den Anwender | Besondere Varianten |
|---|---|---|
| Cluster A – Tonfehler | „Bon Appetit“: 50-fps-Spur-Abwahl und anschließender framegenauer Schnitt; „Furiosa Teil 1“: erfolgreicher Mehrspur-Gegenlauf identischer Paket-/Framezahlen zu Build 76; identischer Dialog einzeln und im Batch persönlich sichtbar und akzeptiert. Batch-Tonfehlerdialog später in B3/B9 erneut gesichtet. | Nicht jede einzelne Audio-Abbruch-/MP4Box-/Batch-Variante und letzte Warnhinweisposition separat persönlich bestätigt. Technische Abdeckung siehe Abschnitt 3; kein weiterer künstlicher Abnahmepunkt. |
| B1/B2 | Persönliche Kurzabnahme 20.12.: lokale und Server-Cutlists ohne OK-Dialog laden, dezente Lade-/Speicheranzeige, 25→50-fps-Umrechnung samt Warnhinweis, Überschreibschutz Nein/Ja, Schutz ungesicherter Arbeit. Fremd-Cutlist-Überschreibschutz im späteren B3/B9-Punkt 8 persönlich nachgewiesen. | Nicht einzeln gemeldete Varianten (fehlende Bildrate, spezielle alternative Vorlagen, Fehler-/Timer-/kleine Fensterfälle, Filmwechsel) technisch nachgewiesen, soweit der betreffende Sachverhalt getestet ist. Reale ACL-Sonderprüfung separat offen. |
| B3/B9 | Persönliche Abnahme 20.12.: 11/11 abgearbeitete Prüfpunkte, alle drei Speicherstandards, Abbruch, lokale Kopie, veröffentlichte und geänderte Cutlists, Speicherpflicht, Original der fremden Cutlist, manuelles Speichern, Einstellungsabbruch und Regression. | Unbestätigte Detailvarianten, z. B. Neustart jeder einzelnen Einstellung, kleine Auflösung, weitere Abbrucharten und Negativfälle, nicht als persönlich geprüft ausweisen; technische Nachweise reichen für die Abnahmeentscheidung. |
| B4/B5/B6 | Anwenderbericht 21.12.: 9/14 persönlich bestandene Punkte (1–9). Normales Schließen ohne Freigabe, ausdrückliche Einzel-/Batch-Freigabe, erneute Prüfung, Auftragsidentität, Fokus/Zugehörigkeit und verweigerte Freigaben bei fehlender/veränderter Ausgabe. | Nr. 10 bereits ausdrücklich technisch akzeptiert. Optische Nachprüfung Nr. 9 und Nr. 11–14 werden nach Abschnitt 3/4 bewertet, nicht nachträglich als persönlich bestanden gezählt. |
| P1 – Bildzeit-Fallback | Nach Vorlage des gesicherten Prüfsatzes mit sechs zusammengefassten persönlichen Praxisfällen bestätigt der Anwender **„alles check :-)“**. Die Rückmeldung gilt der zuletzt vorgelegten Liste: „Gletschergrab“ Einzelschnitt/Dialog/Abbrechen, ausdrücklicher MP4Box-Fallback mit neuem Ziel, Batch-Neueinreihen, „Star Wars“ als zweiter Fehlerfall, „Ein Kronprinz zu Weihnachten“ als gültige AVI und „Bon Appetit“ als Tonfehler-Regression. P1-Praxisabnahme im bestätigten Umfang erfolgreich. | Kein gesonderter Bericht über jeden Escape-/X-/Nichtverfügbarkeits-, Mutations-/Überschreib- oder Mehrfachklick-Unterfall der ausführlichen Anleitung. Diese werden nicht als eigene persönliche Erfolge gewertet. |
| FFmpeg – „Das Reich der Sonne“ | Neuer FFmpeg-Git-Build `2d91dece3c` am 21.12. erfolgreicher Light-Schnitt nach ausdrücklicher AC3-Abwahl; strenge Paket-/Zeitstempelprüfung bestanden. Zuvor erfolgreicher MP4Box-Fallback. | Versionsabhängiger AAC-Grenzfall technisch untersucht, verantwortliche FFmpeg-Quellcodeänderung nicht abschließend nachgewiesen. Keine allgemeine Mindestversion, keine herabgesetzte Prüfung. Eigenständiges späteres Werkzeug-Arbeitspaket, keine zusätzliche persönliche Provokation. |

Einzelbelege: [Cluster A](PRUEFHINWEISE-BUILD77-CLUSTER-A.md),
[B1/B2](PRUEFHINWEISE-BUILD77-B1-B2.md),
[B3/B9](PRUEFHINWEISE-BUILD77-B3-B9.md),
[B4/B5/B6](PRUEFHINWEISE-BUILD77-B4-B5-B6.md),
[P1](PRUEFHINWEISE-BUILD77-BILDZEIT-FALLBACK.md),
[FFmpeg-AAC](PRUEFBERICHT-BUILD77-FFMPEG-AAC-20261221.md).

## 3. Begründeter Verzicht auf zusätzliche künstliche Sonderfalltests

Alle unten genannten Testfälle wurden im abschließenden TRX-Lauf des
Funktionscommits als bestanden nachgelesen; die Kürzung der persönlichen
Liste streicht keine automatisierten Tests. Die WPF-/Diensttests enthalten
kontrollierte Player-/Motor-Testdoubles und Testdateien, soweit keine
nativen Medienkomponenten nötig sind. Sie belegen Status-/Entscheidungslogik
und teilweise tatsächliches WPF-Verhalten, nicht die persönliche Qualität
jeder konkreten Filmwiedergabe.

| Bisher offener persönlicher Detailpunkt | Tragfähiger technischer Nachweis / Entscheidung |
|---|---|
| A: MP4Box nach Tonfehler, Abbruch, verfügbare Alternativen | `AudioMp4BoxFallbackTests.OnlyExplicitConsentRestartsOnceWithSameImmutableRequestAndWarnsAtCompletion`, `LightChannelFailureOffersOnlyAvailableMp4BoxAfterCleanup` (alle Varianten), `DeclinePreservesOriginalFailureTargetAndCutTimes`, `ExistingMp4BoxWorkflowProtectsTargetAndCleansPartialFiles`; reale Light- und MP4Box-Praxisschnitte belegt. Keine neue gezielte Fehlerprovokation. |
| A: Batch-Fallback/Spur-Abwahl und Warnhinweis | `CutToolLayoutTests.ConfirmedBatchFallbackKeepsRequestAndDoesNotStartBeforeBatchStart`, `AudioChoiceWhileBatchIsRunningWaitsForTheNextStart`, `SerialBatchCutQueueTests.Eac3ConsentBelongsToRequeuedSnapshotAndDoesNotBlockOtherJobs`, `VerifiedTracksNeedExplicitMatchingConsentAndUnavailableReasonsRemainVisible`, `AudioMp4BoxFallbackDialogTests.Mp4BoxWarningStaysFullyVisibleWithLongDetailsInCompactDialog` (Einzel/Batch); `OtrCanAudioTrackRecoveryTests`. Gemeinsame Dialoggestaltung bereits persönlich akzeptiert. Weitere Einzelfälle technisch ausreichend. |
| B1/B2: Fehler, altes Status-Timerereignis, fachlicher Hinweis, Filmwechsel, einzelne Vorlagen | `CutlistFeedbackUiTests.TimerRestartsForNewSuccessAndDoesNotHideImportantNotice`, `NewerCancelledOrFailedOperationSuppressesAStaleSuccess`, `ChangingMediaInvalidatesBothSuccessAndNoticeFromPreviousContext`, `CutlistRatingUiTests.ActualLocalAndServerImportReturnWithoutAnOkDialog`, `CutlistFrameRateConversionTests`, `CutlistEndReviewTests.MalformedFrameRateIsReportedAndFrameOnlyInputUsesItsOwnTimeBase`, `CutlistAutomaticSaveTests.PreservesExistingCutlistWhenConsentIsRefused`, `LateConflictAfterDestinationCheckCannotBeOverwritten`. Die realen ACL-Tests bleiben gesondert offen; kein künstlicher persönlicher Fehlerfall. |
| B3/B9: Einstellungsvarianten, Speicherung, Abbruch bei ungültigem Nachweis | `BatchCutlistRequirementTests.PublishedWithoutLocalCopyObeysPreferenceAndInvalidPreferenceAsks`, `MatchingLocalCopyAlwaysWinsRegardlessOfStorageModeOrPreference`, `NoPreferenceBypassesTheCurrentEditorCheck`, `FailedOrUnverifiableSaveCannotSatisfyTheRequirement`, `PublishedAutomaticSaveCannotEnqueueAfterCancellationFailureWrongRangesOrStaleContext`, `CutlistSettingsStoreTests.PublishedBatchStorageSurvivesReopeningSettings` (alle drei Varianten), `CutlistBatchStorageSettingsUiTests.SelectionBindingAndDialogResultControlPersistence`. Persönliche Kernabnahme 11/11 bleibt, Detailvarianten technisch ausreichend. |
| B4/B5/B6 Nr. 9: optische Fehleranzeige | `CutToolLayoutTests.BatchOutputErrorIsGermanBoldRedAndKeepsTheConcretePath` (fehlende Ausgabe vor Playeröffnung/Freigabe, geänderte Ausgabe vor Freigabe): tatsächlicher roter Farbwert, Fettdruck, deutscher Text, konkreter Pfad, keine Freigabe beider Jobs, Rückkehr zur normalen Statusfarbe geprüft. Erneute persönliche Provokation entfällt. |
| B4/B5/B6 Nr. 10: Playerfehler | Bereits technisch akzeptiert. Aktueller TRX-Name: `CutReviewViewModelTests.ExplicitApprovalUsesOnlyTheOpenedResultAndClosesItsOwnCompanion` (load-failure/player-error/dispose-failure); die ältere Bezeichnung `CutReviewApprovalUiTests` im Zwischenbericht bezeichnete diesen UI-Test. Inklusive gültiger Ausgabeidentität und Freigabesperre. Keine native Decoderstörung persönlich erzeugen. |
| B4/B5/B6 Nr. 11/12: Korrektur – Schutz-, Zuordnungs- und Freigabelogik | `CutToolLayoutTests.BatchRevisionBlocksApprovalAndPreservesPreviousOutputAndProtocol`, `PersonallyReviewedSingleCorrectionFinishesOnlyOneBatchJobAndKeepsBothFiles` (Testdouble: erfolgreich geöffnet, zunächst nicht freigegeben, ausdrückliche Übernahme genau einmal, beide Dateien unverändert), `CutReviewOutputTests.OnlyCurrentByteIdenticalOutputCanBeApproved`, `CutReviewViewModelTests.ExplicitApprovalUsesOnlyTheOpenedResultAndClosesItsOwnCompanion`. Schutzlogik ausreichend nachgewiesen; realer vollständiger Korrekturablauf als einziger verbleibender persönlicher Integrationsfall siehe Abschnitt 4. |
| B4/B5/B6 Nr. 13: Fenster/Multi-Monitor | `WindowGeometrySettingsTests.PreservesSecondAndThirdMonitorCoordinates`, `MissingMonitorMovesWholeWindowToAvailableWorkArea`, `NewMonitorOriginAndDpiUseRelativePositionAndLogicalSize`, `WindowGeometryPersistenceTests.EveryAvailableMonitorPreservesNativePosition`, `BatchClosePersistsLatestBoundsWhenWindowIsHiddenAndNextInstanceRestoresThem`; `CutReviewViewModelTests.ControlPlayerReturnsActivationOnlyAfterAnActiveUserClose` und tatsächliche frühere persönliche Fokus-/Batch-Prüfung. Keine weitere erzwungene Zwei-Monitor-/DPI-Abnahme. Geometrie im normalen Betrieb beobachten; spezielle physische Monitor-/DPI-Kombinationen nicht als persönlich geprüft ausweisen. |
| B4/B5/B6 Nr. 14: B1–B3/B9 und Cluster A | Persönliche Abnahmen der jeweiligen Pakete, B3/B9 Nr. 11 und P1-Bon-Appetit-Rückmeldung; vollständiger aktueller Regressionstest. Keine erneute repetitive persönliche Komplettprüfung. Die nachstehend benannten technischen Fehler/Skips bleiben offen. |
| P1: fehlende Alternative, Abbruch, veränderte Quelle/Ziel, Mehrfachklick, andere Jobs | `FrameTimeFallbackTests.OnlyExplicitAvailableChoiceStartsExactlyOnce`, `RechecksAfterConsentAndDoesNotRunIfChanged`, `BatchDecisionIsSpecificAndDoesNotStartAlternative`, `CutToolLayoutTests.FrameTimeChoiceRequeuesOnlyAffectedJobForNextStart`, `AudioMp4BoxFallbackDialogTests.FrameTimeDialogsShareLayoutAndOnlyExplicitMp4BoxIsAvailable`, `OtrCanCutServiceTests.ObservedDuplicateAtFrame257StopsBothEnginesWithoutImplicitFallback`. Reale Zeitlisten und erfolgreicher separater MP4Box-Gegenlauf, zusätzlich persönliche P1-Praxisabnahme. Kein künstliches Entfernen der Werkzeuge/Ändern echter Ausgaben. |

## 4. Verbleibende persönliche Abnahme: genau ein natürlicher Arbeitsablauf

**Einmal eine wirklich benötigte Schnittkorrektur eines Batch-Films prüfen
(B4/B5/B6 Nr. 11 und 12 zusammen).** Hier geht es ausdrücklich nur um die
bislang nicht nachgewiesene reale Integration von Wiederöffnen des Editors,
geändertem Schnittplan, nativer Verarbeitung, zugehörigem Kontrollplayer
und Übernahme der konkreten neuen Ausgabe. Kein weiterer künstlicher
Korrekturfehler und keine eigens konstruierte fehlerhafte Ausgabe nötig.

1. Einen tatsächlich zu korrigierenden Batch-Film über „Cutlist überarbeiten“
   bearbeiten und mit einem neuen freien Ausgabenamen schneiden.
2. Korrektur im Kontrollplayer ansehen, zunächst neutral schließen:
   bisheriger Film und Korrektur bleiben erhalten; keine implizite Übernahme.
3. Korrektur bei erneutem Öffnen bewusst prüfen und einmal ausdrücklich
   freigeben/übernehmen: nur der richtige Auftrag wechselt seinen Status,
   keine redundante Bestätigung, beide Dateien bleiben erhalten.

Dieser eine praktische Ablauf kann bei der nächsten tatsächlich anfallenden
Schnittkorrektur ohne zusätzlichen Sondertest abgearbeitet werden. Bis eine
entsprechende Rückmeldung vorliegt, bleibt diese reale Integration ehrlich
offen. Sie ist kein Grund, die Vorbereitung von B7/B8 zu verzögern.

## 5. Technischer Freigabestand bleibt separat

Maßgeblich ist der unveränderte vollständige Testlauf vom 22.12. auf
`c5deb5b` (TRX erneut ausgewertet):

| Prüfart | Ergebnis |
|---|---|
| Release-Build 2.0.0.77 | 0 Fehler, 7 bekannte NU1900-Warnungen |
| Gezielte P1- und Regressionstests | 142/142 bestanden |
| Vollständige Solution-Regression | 2.687 bestanden, 4 fehlgeschlagen, 2 übersprungen; 2.693 gesamt |
| Portable-/ZIP-Integrität | 257/257 Dateien, 17 geprüfte Programmdateien, 106 unveränderte Werkzeugdateien |

Die vier bekannten ACL-Fehler bleiben technisch offen:
`MovieOutputTargetResolverTests.RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind`,
`CutlistAutomaticSaveTests.RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions`,
`Build62SettingsTests.WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe`
und `WorkingDirectoryInfoTests.MissingReadPermissionIsReportedAndAclIsRestored`.
Keine künstliche Änderung realer Zugriffsrechte beim Anwender. In einer
geeigneten Testumgebung später erneut ausführen. Die zwei unverändert
übersprungenen nativen MP4Box-Tests
`ConcatenatesThreeSegmentsWithAllStreamsInOriginalOrder` und
`TailSplitReportsMissingOutputOrKeepsOneValidFrame` nicht als bestanden
zählen. Reale erfolgreiche MP4Box-Schnitte ersetzen diese gezielten
Integrationsfälle nicht vollständig. Die drei vorherigen Prozessfehler
traten im maßgeblichen Lauf nicht mehr auf; die frühere WPF-Zeitüberschreitung
ebenfalls nicht erneut. Ein vollständig grüner technischer Lauf bleibt offen.

Keine Zeitstempelkorrektur, keine neue Neukodierung, kein automatischer
Motorwechsel, kein automatischer Upload, keine automatische Bewertung oder
Freigabe. Die geschätzten Prüfpositionen nach MP4Box bei uneindeutigen
Bildzeiten bleiben eindeutig gekennzeichnet.

## 6. Nächster Entwicklungsabschnitt

B7 (freiwillige Bewertung) und anschließend B8 (ausdrückliche
Sammelfreigabe) auf der gesicherten Funktionsbasis vorbereiten. Siehe
[Umsetzungsplanung B7/B8](KONZEPT-BUILD77-B7-B8-UMSETZUNGSPLAN.md).
Noch keine funktionale Umsetzung dieser Pakete.

**Späterer Folgeauftrag:** B7 wurde anschließend ausdrücklich freigegeben. Die neue Funktion und ihr eigener technischer/persönlicher Prüfstand werden getrennt dokumentiert ([B7-Prüfhinweise](PRUEFHINWEISE-BUILD77-B7.md)). Dieser konsolidierte Abnahmestand bleibt ein historischer Nachweis; B8 ist weiterhin offen.

Für diesen rein dokumentarischen Abschluss wurde kein erneuter Programmbuild,
kein neuer Testsatz und keine neue Portable-Fassung erzeugt. Die bereits
getestete Prüffassung bleibt unverändert. Der separate Dokumentationscommit,
das verifizierte Git-Bundle und die Integritätsnachweise sichern den Stand.
Build 76, main und GitHub-Veröffentlichung bleiben unverändert.
