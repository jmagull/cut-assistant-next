# Cut Assistant Next 2.0 · Build 74 · Cluster F

Stand 05.12.2026. Als Grundlage dient der persönlich abgenommene Cluster-D-Nachtrag. Im regulären Quellbestand sind die einzeilige Standardansicht und die neue Sicherheitsabfrage beim Überarbeiten eines Batch-Auftrags vorhanden. Die abgenommene Cluster-D-EXE meldet 2.0.0.74.

## Vorprüfung und Umsetzung

| Paket | Vorprüfung | Umsetzung |
| --- | --- | --- |
| F1 · Schnittshuffle | Die beiden Schaltflächen rufen die gemeinsame Grenzsuche und den Player-Seek auf. Eigene Werkstasten gab es bisher nicht. ← und → gehören zur Einzelbildnavigation. | Nach ausdrücklicher Entscheidung von Jörg sind **Umschalt+←** und **Umschalt+→** die Werkstasten. Die vorhandene Tastenkürzelverwaltung, der gemeinsame Wiederholmechanismus und dieselbe Grenzsuche werden verwendet. Die Schaltflächen rufen ihre bestehenden Aktionen auf. |
| F2 · Sprungweite | Die vorhandenen Stufen und eigenen Dezimalwerte teilen das Feld `JumpSecondsText`. Im Hauptfenster waren ↑ und ↓ in der CAN-Kürzelverwaltung frei. Die Pfeiltasten im separaten Kontrollplayer bleiben dort verfügbar. | **↑** und **↓** wählen die nächstgrößere und nächstkleinere Stufe aus **1, 5, 10, 30, 60**. Das Auswahlfeld zeigt denselben Wert an, den der nächste Sprung verwendet. |
| F3 · Mausrad | Der Hauptplayer verwendet einen WPF-Host mit nativem Videofenster. Die vorhandene Einzelbildfunktion ist bei pausierter Wiedergabe verfügbar. Im CAN-Quellcode war für die Vorschau keine eigene Mausradaktion eingerichtet. | Das aktive Hauptfenster nimmt Mausradereignisse nur über der tatsächlichen Videofläche an. Dabei prüft CAN den Treffer gegen das native Fenster. Pro vollem Rastschritt wird die normale Einzelbildaktion unmittelbar ausgeführt. |

Die WPF-Eingabe und der native Nachrichtenweg sind auf die Vorschau des Hauptfensters beschränkt. Eingaben an Text- und Auswahlfeldern haben bei Kürzeln wie bisher Vorrang. Beim Laden eines älteren Profils bleiben individuell belegte Tasten erhalten. Bei einem Konflikt bleibt die neue Aktion unbelegt. Die Einzelrücksetzung kann einen Konflikt melden. Tooltips zeigen die wirksame Zuordnung.

Ein Pfeiltastendruck ändert ausschließlich die aktive Sprungweite. Am oberen und unteren Ende bleibt die Auswahl stehen. Bei einem eigenen Zwischenwert wie 20 Sekunden führt ↑ zu 30 und ↓ zu 10 Sekunden. Das bisherige Feld bleibt editierbar, und der letzte gültige Wert wird beim regulären Schließen im vorhandenen Fensterspeicher über `SeekStepSeconds` gesichert.

Für das Mausrad zählt CAN 120 Delta-Einheiten pro Bild. Teilbewegungen summieren sich innerhalb derselben Richtung. Pro laufendem Schritt können höchstens vier weitere Schritte offen sein. Darüber hinausgehende Schritte werden verworfen. Ein Richtungswechsel verwirft den ausstehenden Teil der alten Richtung. Ein bereits begonnener Einzelbildbefehl endet regulär. Die bestehenden Pause-, Medien- und Positionsgrenzen bleiben maßgeblich. Das Mausrad nutzt den vorhandenen Einzelschritt ohne die Verzögerung für gehaltene Tasten und Maustasten. Die Anzeige der geschnittenen Position folgt weiterhin derselben Timeline-Bindung wie zuvor.

## Betroffene Dateien

- `PlaybackShortcuts.cs`, `MainWindow.xaml.cs` und `MainWindow.SecondsJump.cs` binden die Aktionen an die vorhandene Navigation an.
- `PlaybackViewModel.cs` wechselt die Sprungweite anhand der vorhandenen Stufen.
- `MpvVideoHost.cs` prüft den nativen Maustreffer. `FrameWheelInput.cs` verarbeitet Deltas. `SecondsJumpRepeat.cs` stellt den vorhandenen Belegtstatus für die Einzelschritte bereit.
- `ShortcutFactoryDefaultsTests.cs`, `PlayerSecondsNavigationTests.cs`, `KeyframeShortcutTests.cs` und `FrameWheelInputTests.cs` prüfen die Ergänzungen. Die bestehende Layout-Prüfung bestätigt zusätzlich, dass Name für Bedienungshilfen und Tooltip des Schnittshuffles in allen drei Ansichten übereinstimmen.
- [Entwicklungsmerkliste](docs/CAN-2.0-MERKLISTE.md), [Nutzeranleitung](docs/NUTZERANLEITUNG.md), [Tastenkürzelübersicht](docs/BUILD63-TASTENKUERZEL.md) und [technische Navigationsdokumentation](docs/PLAYER-SEKUNDEN-NAVIGATION-BUILD55.md) dokumentieren die Bedienung.

## Persönliche Abnahme

1. CAN aus `artifacts/review-build74-cluster-f` starten und **Build 74** prüfen. Eine Aufnahme mit mindestens zwei Schnittbereichen öffnen.
2. Beide Schnittshuffle-Schaltflächen und **Umschalt+←/→** an mehreren Schnittgrenzen vergleichen. Eine Taste halten und die hinterlegte Wiederholung prüfen. Dann beide Kürzel individuell belegen, Tooltips und Konfliktmeldung prüfen und CAN neu starten.
3. Mit **↑/↓** durch die Stufen wechseln und an beiden Enden weiterdrücken. Der Positionsregler bleibt beim Wechsel stehen. Danach mit den bisherigen Sekundenaktionen springen und die Entfernung prüfen. Einen eigenen Wert eingeben und die Stufen auf beiden Seiten prüfen. CAN schließen und die zuletzt gültige Auswahl nach Neustart kontrollieren.
4. Bei pausiertem Video langsam und schnell über der Vorschau drehen, dann schnell die Richtung wechseln. Videoanfang, Videoende, laufende Wiedergabe und leeren Player prüfen. Über Schnittliste, Lautstärkeregler, Sprungweitenauswahl und anderen Fenstern die bisherige Bedienung kontrollieren.
5. In Standard, Power-User 1 und Power-User 2 Originalposition, **Geschnitten**, Frame-Anzeige und Timeline bei allen drei Navigationsarten prüfen. Tastatur- und Maustastenwiederholung mit den eigenen Verzögerungen vergleichen.

Die persönliche Prüfung eines realen Mausrads einschließlich hochauflösender Hardware und eines Mehrmonitoraufbaus bleibt offen. Windows 10 ist kein persönliches Abnahmekriterium.

## Technischer Nachweis

Der finale Release-Build meldete **0 Fehler und 0 Warnungen**. Der Build-Parameter für diese Prüffassung ist 74. Der reguläre Build-Zähler bleibt 73. Beide MP4Box-Integrationstests liefen erfolgreich. Die erneute vollständige App-Prüfung ersetzt für die App die Ergebnisse des ersten Gesamtlaufs. Die übergreifenden Regressionstests wurden ohne Ausschluss ausgeführt.

| Prüfbereich | Bestanden | Gesamt | Offen |
| --- | ---: | ---: | --- |
| App | 1.783 | 1.787 | Vier bekannte NTFS-Berechtigungsprüfungen |
| Core | 221 | 221 | 0 |
| Cutlists | 80 | 80 | 0 |
| Media | 418 | 421 | Drei bekannte Prozessprüfungen |
| **Gesamt** | **2.502** | **2.509** | **Sieben Fehler, keine übersprungenen Tests** |

Die drei Media-Fehler sind die bereits dokumentierten Zeitüberschreitungen in `ConcurrentReadersAvoidDeadlockOnLargeHelpOutput`, `ReadsBothOutputStreamsAndPreservesFailureExitCode` und `CancellationTerminatesChildProcessBeforeReturning`. Der reguläre NuGet-Audit ist weiterhin offen. Die Wiederherstellung der vorhandenen Pakete für diesen Prüfbau lief mit deaktiviertem Audit. [QA-Nachweise](artifacts/review-build74-cluster-f/qa)

Die finale [Prüffassung](artifacts/review-build74-cluster-f/CutAssistantNext.App.exe) meldet die Dateiversion `2.0.0.74`. Der Start aus dem Prüfordner, das Laden der mitgelieferten libmpv und reguläres Beenden mit Exitcode 0 wurden bestätigt. Der SHA-256-Abgleich umfasst 151 App- und Laufzeitdateien sowie 106 Motor- und Herkunftsdateien. Der vorhandene otr-can-Motor stammt bytegleich aus der abgenommenen D-Prüffassung. Das eigens angelegte temporäre Arbeitsverzeichnis wurde nach Prüfung des Pfades und Übernahme der Nachweise entfernt.

## F3-Nachtrag · Mausrad-Zustellung unter Windows 11

Im persönlichen Test der ersten F-Prüffassung blieb die Filmposition bei Mausradbewegungen über dem pausierten Videobild unverändert. Die damaligen App-Tests hatten die Frame-Verarbeitung direkt aufgerufen. Der Weg der Windows-Nachricht bis zu dieser Verarbeitung war damit ungeprüft.

Der Fehler wurde in einem separaten WPF-Prüfprozess mit dem tatsächlich mitgelieferten libmpv und einem synthetischen 25-fps-Clip reproduziert. Das native Renderfenster und sein WPF-Host haben verschiedene Fenster-Threads. Der archivierte Quellstand von libmpv 0.41.0 legt das Renderfenster im eigenen GUI-Thread an und schließt `WM_MOUSEWHEEL` im Renderer nach der Verarbeitung ab. Der direkte Kontrollversuch an den Host lieferte eine Nachricht. Bei Zustellung an den Renderer blieb der Host ohne Nachricht. Damit fehlte in der ursprünglichen Prüffassung eine Zustellung vom Renderer an den CAN-Eingang. [Win32-Mausradnachricht](https://learn.microsoft.com/en-us/windows/win32/inputdev/wm-mousewheel)

`VideoWheelMessageBridge.cs` erfasst Mausradnachrichten beim Entnehmen aus der Warteschlange auf den zum Hauptplayer gehörenden Renderer-Threads im CAN-Prozess. Die Weiterleitung setzt pausierte Wiedergabe, ein aktives Hauptfenster und einen nativen Treffer im Videohost oder dessen Kindfenster voraus. Nach erfolgreicher Übergabe an den Host wird die ursprüngliche Nachricht neutralisiert. Das verhindert eine zweite Verarbeitung. Nachrichten außerhalb der Vorschau sowie andere Nachrichtentypen durchlaufen ihren bisherigen Weg. Die Registrierung wird mit dem Host freigegeben. Der Host ruft weiterhin die vorhandene Frame-Navigation auf. [Threadgebundene Hooks](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-setwindowshookexw) · [GetMsgProc](https://learn.microsoft.com/en-us/windows/win32/winmsg/getmsgproc)

| Automatisierter nativer Versuch | Beobachtung |
| --- | --- |
| `WM_MOUSEWHEEL` direkt an den Host | Host empfängt eine Nachricht |
| `WM_MOUSEWHEEL` an den Renderer ohne Weiterleitung | Host empfängt keine Nachricht |
| `+120` mit Korrektur | Host empfängt genau eine Nachricht. Playerposition 1.000 → 1.040 ms. |
| `−120` mit Korrektur | Host empfängt genau eine Nachricht. Playerposition 1.040 → 1.000 ms. |
| Simulierte Koordinaten außerhalb der Testfläche oder deaktivierte Weiterleitung | Keine Zustellung an den Host |

Der native Prüflauf adressierte die echten HWND-Nachrichtenwarteschlangen über `PostMessageW`. Fokus und Trefferkoordinaten wurden für diese Diagnose kontrolliert vorgegeben. Er war kein interaktiver Test mit einem physischen Mausrad. Die erneute persönliche Abnahme von F3 bleibt offen. [Nativer Prüfnachweis](artifacts/review-build74-cluster-f/qa/F3-native-probe.log)

Der finale Release-Build hatte 0 Fehler und 0 Warnungen. Alle **186 gezielten Regressionstests** bestanden. Für die optische Kontrolle der Sprungweitenauswahl wartet der bestehende F1/F2-Test jetzt auf den WPF-Layout- und Bindingdurchlauf. Die Produktionseinstellungen und Logik von F1 und F2 sind vom Nachtrag unberührt. Die App-Assembly und ihre Debugsymbole wurden im vorhandenen Prüfordner aktualisiert und per SHA-256 abgeglichen. Die EXE meldet weiterhin `2.0.0.74`. Der Start, das Laden der libmpv aus dem Prüfordner und das reguläre Beenden wurden bestätigt. Der Abgleich bestätigte die vier vorhandenen libmpv-DLLs und 106 Motor- und Herkunftsdateien unverändert. Die temporären Arbeitsdateien wurden nach der Prüfung und Übernahme entfernt. [Buildprotokoll](artifacts/review-build74-cluster-f/qa/build-F3-nachtrag.log) · [Regressionstests](artifacts/review-build74-cluster-f/qa/Build74ClusterF3-Nachtrag.trx)

## F3-Diagnose nach dem zweiten persönlichen Praxistest

Auch die Prüffassung mit nativer Nachrichtenbrücke reagierte beim persönlichen Test nicht auf das Mausrad über der pausierten Vorschau. Die Ursache dieses Befunds ist noch offen. F1 und F2 wurden persönlich abgenommen.

Die damalige separate Diagnosefassung verwendete die bestehenden F3-Entscheidungs- und Einzelbildpfade. Sie ergänzte eine Protokolldatei und passive Beobachter für die WPF-Nachrichtenwarteschlange und die Fensterprozeduren des Hauptfensters sowie der erkannten Renderer-Threads im CAN-Prozess. Die Beobachter änderten oder konsumierten keine Nachrichten. Eine temporäre Markierungsdatei aktivierte die Protokollierung beim Start.

Protokolliert werden Fenster-, Prozess- und Thread-IDs, Registrierung und beobachtete Nachrichten pro Renderer-Warteschlange, Fensterwechsel, Fenstergrenzen, DPI, Position und tatsächlich getroffenes Fenster. Empfangene Mausradnachrichten enthalten Ziel, Delta, Bildschirmkoordinaten der Nachricht und die aktuelle Mausposition. Der weitere Verlauf zeigt die Treffer- und Aktivitätsprüfung, die Weiterleitung, Player- und Navigationszustand, die Frame-Anforderung und den Abschluss des vorhandenen Befehls. Nach einem angeforderten Schritt werden Positions- und Frame-Meldungen erfasst. Eine Zustellung oder ein abgeschlossener Befehl für sich belegt noch keine Bewegung. Auch ohne Mausradnachricht werden sekündlich Registrierungs- und Zustandsdaten aufgezeichnet.

Für die Ursachenklärung wurde ein Film geladen und pausiert. Das Mausrad wurde mit dem Zeiger über dem Videobild mehrfach nach oben und nach unten gedreht. Die damalige Diagnosefassung schrieb beim Schließen das persönliche Protokoll. Die Auswertung dieses Laufs steht im folgenden Abschnitt.

Der Diagnose-Build lief mit 0 Fehlern und 0 Warnungen. Alle **81 gezielten Tests** bestanden. Ein automatisierter Start aus dem Diagnoseordner mit einem synthetischen Film bestätigte den Protokollbeginn, ein erkanntes pausiertes Video mit eigenem Renderer-Thread, erfolgreiche Registrierungen und den Eintrag beim Schließen. Dabei wurde kein Mausrad betätigt. Der Laufzeitbestand entspricht bis auf App-Assembly, Debugsymbole und Markierungsdatei bytegleich der vorhandenen F-Prüffassung. Die temporären Build-Dateien wurden bereinigt. [Startprotokoll](artifacts/review-build74-cluster-f/qa/F3-Diagnose-Startprobe.log) · [Testnachweis](artifacts/review-build74-cluster-f/qa/Build74F3-Field.trx)

## F3-Korrektur nach Auswertung der persönlichen Mausraddiagnose

Der persönliche Mitschnitt vom 05.12.2026 enthält jeweils 167 Mausradereignisse in der Hauptfenster-Warteschlange, der nativen Hauptfensterprozedur und dem WPF-Preview-Ereignis. Die Delta-Werte waren 54-mal +120, 112-mal −120 und einmal +240. Der Abgleich mit den zuletzt protokollierten Hostgrenzen ergibt 167 Treffer innerhalb der Videofläche. Die bisherige native Trefferprüfung meldete 167-mal `videoHit=False`. In diesem Abschnitt blieb der pausierte Film auf Frame 8058. Um 17:52:46.033 lag der Mauszeiger beispielsweise bei (2423,595) innerhalb des Hosts (1972,266)–(3320,822). Das native Trefferfenster war das CAN-Hauptfenster. In WPF war der Vorschau-Rand das Ereignisziel.

Im WPF-Pfad prüft CAN jetzt die aktuell angeordnete und sichtbare Vorschau. Die Bildschirmkoordinaten für den nativen Treffersuchlauf stammen aus der WPF-Transformation. Ein Treffer auf dem eigenen Hauptfenster ist gültig, wenn der Punkt im Videohost liegt und der WPF-Treffer auf der Vorschau ankommt. Der WPF-Treffertest berücksichtigt geänderte Fenstergröße, Clipping und überlagernde Bedienelemente. Ein fremdes Trefferfenster, ein Dialog oder ein inaktives Hauptfenster lässt das Ereignis durchfallen. Die bereits vorhandenen Prüfungen für pausierte Wiedergabe und zulässige Einzelbildnavigation werden weiterhin am selben Einstieg ausgeführt.

Im persönlichen Lauf war die Renderer-Brücke registriert, erhielt aber keine dieser Mausradnachrichten. Der frühere Win32-Versuch am echten libmpv-Renderer wies separat nach, dass direkt an das Renderfenster zugestellte Nachrichten ohne die Brücke nicht am Host ankommen. Dieser Pfad bleibt deshalb bestehen. Er neutralisiert eine übergebene Originalnachricht, der Host markiert übernommene Ereignisse als behandelt. Der WPF-Pfad übernimmt ausschließlich unbehandelte Preview-Ereignisse. Die Korrektur ergänzt keine weitere Weiterleitung.

Auf die Korrektur folgte die persönliche Abnahme mit dem physischen Mausrad.

Der finale Release-Build meldete **0 Fehler und 0 Warnungen**. **188 gezielte Regressionstests** bestanden. Die neuen WPF-Tests bilden den Treffer auf das Hauptfenster mit tatsächlicher Vorschau-Hitprüfung nach. Sie prüfen beide Richtungen, +240 mit exakt zwei Frame-Schritten, fremde HWNDs, eine überlagernde WPF-Fläche, einen Punkt außerhalb der Vorschau, inaktives Hauptfenster, laufende Wiedergabe, leeren Player und verkleinerte Vorschau. Die beiden Testkonfigurationen verwenden unterschiedliche Fensterursprünge und WPF-Layoutskalierungen von 100 % und 150 %. Die persönliche Prüfung mit tatsächlicher Monitor-DPI bleibt davon getrennt.

Die korrigierten App-Dateien wurden in die vorhandene Prüffassung und die Diagnosefassung übernommen und per SHA-256 abgeglichen. Der Start und das reguläre Beenden der Standard-EXE wurden bestätigt. Beide Fassungen melden weiterhin 2.0.0.74. Die vier libmpv-Binärdateien stimmen mit dem bisherigen Laufzeitbestand überein. Das persönliche Diagnoseprotokoll wurde beim Aktualisieren beibehalten. Die temporären Build-Dateien wurden nach der Prüfung bereinigt. [Buildprotokoll](artifacts/review-build74-cluster-f/qa/build-F3-hit.log) · [Testnachweis](artifacts/review-build74-cluster-f/qa/Build74F3-Hit.trx)

## Persönliche Gesamtabnahme vom 05.12.2026

Die korrigierte Prüffassung 2.0.0.74 bestand **15 von 15 persönlichen Prüfpunkten**. Der Test mit dem physischen Mausrad bestätigte, dass die Korrektur der Trefferprüfung in der Vorschau den persönlich reproduzierten Fehler behoben hat.

| Prüfbereich | Ergebnis |
| --- | --- |
| F1 · Schnittshuffle | 3 von 3. Tastaturbedienung, Wiederholnavigation und individuelle Tastenbelegung. |
| F2 · Sekundensprungweite | 4 von 4. Wechsel, tatsächlicher Sprung, individueller Wert und Speicherung. |
| F3 · Mausradnavigation | 5 von 5. Langsames und schnelles Drehen, Richtungswechsel, Grenzen und andere Fensterbereiche. |
| Regression | 3 von 3. Positionsanzeigen, Wiederholverzögerung und Hauptfenster. |

Die technische Bereinigung entfernt die temporäre Protokollierung und die ausschließlich dafür eingerichteten Beobachter. Die native Nachrichtenbrücke für Eingaben am Renderer und die abgenommene Trefferprüfung im WPF-Pfad bleiben erhalten. Das persönliche Fehlerprotokoll wurde vor der Bereinigung bytegleich in die vorhandenen QA-Nachweise übernommen. Der ursprüngliche native Fehlernachweis und die Nachweise der Trefferkorrektur bleiben dort ebenfalls verfügbar. [Persönliches Diagnoseprotokoll](artifacts/review-build74-cluster-f/qa/F3-Persoenlicher-Diagnoselauf-20261205.log) · [Nativer Fehlernachweis](artifacts/review-build74-cluster-f/qa/F3-native-probe.log) · [Trefferkorrektur](artifacts/review-build74-cluster-f/qa/Build74F3-Hit.trx)

Die sieben bekannten offenen Umgebungstests und der reguläre NuGet-Audit bleiben für die abschließende Gesamtprüfung von Build 74 vorgemerkt. Der kurze persönliche Kontrolltest der bereinigten Fassung steht noch aus.

Der bereinigte Release-Build meldete **0 Fehler und 0 Warnungen**. **188 gezielte Regressionstests** bestanden. Die bereinigte [Prüffassung 2.0.0.74](artifacts/review-build74-cluster-f/CutAssistantNext.App.exe) wurde aus dem vorhandenen Cluster-F-Prüfordner gestartet und regulär beendet. Der Abgleich bestätigte die vier vorhandenen libmpv-Binärdateien unverändert. Die App-Assembly enthält weiterhin die native Nachrichtenbrücke. Die temporäre Diagnoseklasse ist daraus entfernt. Diagnose-Unterordner und temporäre Build-Dateien wurden nach Prüfung der gesicherten Nachweise entfernt. [Buildprotokoll](artifacts/review-build74-cluster-f/qa/build-F3-cleanup.log) · [Regressionstests](artifacts/review-build74-cluster-f/qa/Build74F3-Cleanup.trx)
