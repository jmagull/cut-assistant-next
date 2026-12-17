# Cut Assistant Next 2.0 – Power-User-Anordnung nach dem Wiederherstellen der Fenstergeometrie

**Technischer Untersuchungsbericht vom 28.11.2026 · Build 2.0.0.72**

## Befund

Der Startfehler ist mit der unveränderten App-DLL aus dem Portable-Paket von Build 72 reproduzierbar. Beim Wiederherstellen eines 1.850 × 1.010 DIP großen Hauptfensters bleibt die gewünschte Anordnung **Power-User 2** zunächst auf Standard. Der sichtbare Inhaltsbereich ist zu diesem Zeitpunkt bereits 1.769 DIP breit und erfüllt die bestehende Mindestbreite von 1.100 DIP. Die falsche Entscheidung stammt aus einem früheren WPF-Layoutdurchlauf. Eine spätere Aktualisierung der Inhaltsbreite löst in Build 72 keine Neubewertung aus. Eine Änderung um 1 DIP am rechten Rand genügt, weil sie ein weiteres Größenereignis erzeugt.

Die persönliche Abnahme auf dem regulären Windows-11-Arbeitsrechner bestätigt die bisher geprüfte Geometriespeicherung insbesondere für Cutlist-Fenster und Batch-CAN. Die gemeldete Auffälligkeit betrifft die Anordnung im Hauptfenster. Die Quellprüfung und die Messung zeigen, dass die gespeicherte Fenstergröße dort ebenfalls wiederhergestellt wird. Beim Vergleich mit Build 71 sind `MainWindow.Layout.cs` und `CutToolStripPanel.cs` bytegleich. Der Zeitpunkt der Wiederherstellung hat sich geändert und legt eine bestehende Annahme im Layoutcode offen.

## Ablauf im Quellcode

1. Der Hauptfenster-Konstruktor von Build 72 setzt den Standard aus XAML und ruft `InitializeAppearance()` auf. Dabei liest CAN die gespeicherte Auswahl in `_preferredLayout` und wertet sie sofort aus. Vor der Messung stehen verwendbare Inhaltsmaße noch aus. `_activeLayout` hält die aktuell dargestellte Variante getrennt von der Auswahl. Der automatische Rückfall schreibt weder `_preferredLayout` noch `appearance-settings.json` um. [Initialisierung und Entscheidung](../src/CutAssistantNext.App/MainWindow.Layout.cs:17)
2. Build 71 stellte deklarierte Fenstermaße im Konstruktor vor der Layoutinitialisierung ein. Build 72 stellt die gespeicherten Grenzen über den gemeinsamen Geometriedienst beim nativen `SourceInitialized` wieder her. Der Dienst setzt die echte Fensterposition und -größe und prüft sie später gegebenenfalls gegen die Arbeitsfläche. Bei Maximieren, Wiederherstellen und Monitor-/DPI-Wechsel können danach weitere WPF-Messdurchläufe folgen. [Fenstergeometrie](../src/CutAssistantNext.App/Dialogs/WindowGeometryPersistence.cs:68)
3. Das `SizeChanged` des Haupt-ScrollViewers ruft `ApplyInterfaceLayout()` synchron auf. Power-User 2 zieht einen bereits positiven `ViewportWidth`-Wert der `ActualWidth` vor. Beim Größenereignis können die äußeren Maße schon neu sein, während `ViewportWidth` noch den vorherigen Durchlauf beschreibt. `ScrollChanged` meldet die aktualisierte Größe des sichtbaren Bereichs. Der Haupt-ScrollViewer hat dafür in Build 72 keinen Layout-Handler. Die schon vorhandenen weiteren Auslöser für Markerbreite und Schnittwerkzeugbereich liefern für den gemessenen Start im Standard-Rückfall keine erneute Entscheidung. [Breitenprüfung](../src/CutAssistantNext.App/MainWindow.Layout.cs:53) · [WPF ScrollChanged](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.scrollviewer.scrollchanged?view=windowsdesktop-10.0)
4. Power-User 1 verwendet in Build 72 den gemessenen äußeren ScrollViewer `ActualWidth`. Power-User 1 startete im breiten Prüffall korrekt. In einem schmaleren Versuch lag die äußere ScrollViewer-Breite bei 1.101 DIP und der tatsächliche sichtbare Bereich bei 1.084 DIP. Power-User 1 war bereits aktiv. Beide Varianten sollen sich auf die tatsächlich nutzbare Breite stützen. Power-User 2 prüft zusätzlich, ob die gemessene Viererreihe der Schnittmarker in die linke Spalte passt. [Markerbreitenmessung](../src/CutAssistantNext.App/Controls/CutToolStripPanel.cs:16)
5. Der Ladevorgang aktualisiert Analyse, Player, Keyframes und Schnittplan. Das Laden einer Cutlist aktualisiert den Schnittplan und damit die gebundene Tabelle. Beide Abläufe haben keinen eigenen Neuaufruf für die Entscheidung über die Darstellungsvariante. Inhaltsänderungen können den sichtbaren Bereich beeinflussen, etwa durch eine automatisch eingeblendete Scrollbar. Sie müssen über die regulären Messereignisse berücksichtigt werden. [Videoladepfad](../src/CutAssistantNext.App/MainWindow.xaml.cs:2238) · [Übernahme des Schnittplans](../src/CutAssistantNext.App/MainWindow.xaml.cs:1738)

## Messung mit Build 72

Die isolierte WPF-Probe verwendete die entpackte App-DLL aus dem archivierten Portable-Paket und eine eigene Geometriedatei. Die gewünschte Variante setzte die Probe vor dem ersten Anzeigen im Speicher, um die Darstellungsdatei des Anwenders beim Test nicht zu verändern. Der Einstellungsdialog und das Speichern der Varianten sind durch die vorhandenen Layouttests separat abgedeckt. Alle angegebenen Breiten sind geräteunabhängige WPF-Einheiten (DIP). Die Messung lief bei 100 %.

| Zeitpunkt bei Wiederherstellung mit gewünschtem Power-User 2 | Hauptfensterbreite | ScrollViewer außen | Sichtbare Inhaltsbreite | Aktive Anordnung |
| --- | ---: | ---: | ---: | --- |
| Erster gemessener Ausgangszustand | 960 | 896 | 879 | Standard |
| `SizeChanged` während der Wiederherstellung | 1.850 | 1.786 | **879** | Standard |
| Nachfolgendes `ScrollChanged` des äußeren ScrollViewers | 1.850 | 1.786 | **1.769** | Standard |
| Nach abgeschlossener Startinitialisierung | 1.850 | 1.786 | 1.769 | Standard mit Verbreiterungshinweis |
| Nach Größenänderung um 1 DIP und Folge-Layout | 1.851 | 1.787 | 1.787 | Power-User 2 |
| Nach Rückkehr zu den ursprünglichen Fenstermaßen | 1.850 | 1.786 | 1.786 | Power-User 2 |

Im Messraster mit 40 Kombinationen aus zehn Breiten, zwei Höhen und beiden gespeicherten Varianten trat der veraltete Startzustand bei **allen zwölf** Power-User-2-Kombinationen ab 1.200 DIP äußerer Fensterbreite auf. Bei 1.180 DIP betrug die nutzbare Breite im Standardlayout zunächst 1.099 DIP, also unterhalb der Schwelle. Eine spätere Bewertung oberhalb der Schwelle konnte den kompakten Modus aktivieren. Dort entfiel im gemessenen Fall die vertikale Scrollbar, und die zusätzliche Inhaltsbreite blieb beim Rückwechsel auf 1.180 DIP verfügbar. Diese Grenzfälle müssen nach einer Änderung stabil bleiben.

Im Gegenversuch stellte die Probe vor dem ersten Anzeigen denselben breiten Ausgangswert ein und sah Power-User 2 sofort. In einer unabhängigen Probe genügte ein temporärer Beobachter für die Änderung von Breite oder Höhe des **äußeren** Viewports. Er nutzte die bestehende Layoutmethode und die bereits verwendete Dispatcher-Priorität `Loaded`. Power-User 2 wurde dadurch ohne Ziehen und bei exakt 1.850 × 1.010 DIP aktiviert. Bei 1.150 × 700 DIP und 1.069 DIP sichtbarer Inhaltsbreite blieb die Probe auf Standard mit Hinweis. Der Beobachter war auf den Prüfprozess begrenzt.

**Medienprobe.** Ein künstlicher MP4-Testfilm wurde mit der echten Medienladefunktion und ffprobe erfolgreich analysiert. Die Probe las eine dazu passende lokale Cutlist mit dem produktiven Parser, der fachlichen Importprüfung und der normalen Übernahme in das gebundene Schnittplanmodell ein. Der Modellaufruf klammerte den modalen Bestätigungsablauf aus. Nach der Medienanalyse und nach der Übernahme einer Schnittzeile blieb das Hauptfenster bei 1.769 DIP sichtbarer Breite auf Standard. Der Verbreiterungshinweis blieb stehen. Erst die Größenänderung um 1 DIP aktivierte Power-User 2. Die Medienprobe blieb lokal. Die persönliche Abnahme mit realem DPI-Wechsel wurde im Rahmen dieser Untersuchung nicht wiederholt.

Die **68 vorhandenen Layout- und Schnittwerkzeugtests** aus dem Build-72-QA-Archiv bestanden. Der vorhandene Layout-Helfer misst den Inhalt mehrfach künstlich und ruft `ApplyInterfaceLayout()` ausdrücklich auf. Er überprüft Layoutgeometrie, Umschalten und Bindungen, deckt aber die automatische Neubewertung mit realer Wiederherstellung beim Start nicht ab. [Bestehender Testhelfer](../tests/CutAssistantNext.App.Tests/PowerUser2LayoutTests.cs:273)

## Lösungsvorschlag zur Freigabe

- Die Entscheidung über die Darstellung nach dem ersten verwendbaren WPF-Layoutdurchlauf und bei tatsächlichen Änderungen des Haupt-Viewports über eine gemeinsame, zusammengefasste Aktualisierung ausführen. Für die Initialisierung eignet sich ein vorgemerkter Lauf bei `Loaded`. Zusätzlich die Größenänderung des ScrollViewers und dessen eigenes `ScrollChanged` bei geänderter Viewport-Breite oder -Höhe berücksichtigen. Weitergeleitete Ereignisse aus der Schnittliste sowie reine Scrollpositionen oder Extent-Änderungen ohne neuen Viewport lösen keine Neubewertung aus.
- Die responsive Entscheidung für **Power-User 1 und 2** aus gültigen, gemessenen WPF-Inhaltsmaßen ableiten. Vorübergehend ungültige Maße sind ein ausstehender Messzustand. Bei einer gültigen, zu schmalen Messung bleibt die bestehende Standardanordnung einschließlich Hinweis aktiv. Die 1.100-DIP-Schwelle, die Spaltenvorgaben und die Zusatzprüfung für die Power-User-2-Markerreihe bleiben bestehen. Bereits gemessene Markerbreite bei ihrer Änderung weiterhin berücksichtigen.
- Änderungen von Maximierungszustand oder DPI über die folgenden WPF-Layout-/Viewport-Meldungen verarbeiten. Bei Bedarf können `StateChanged` und `DpiChanged` dieselbe verzögerte Aktualisierung anfordern, falls ein Regressionstest eine fehlende Folgemeldung zeigt. Eine feste Wartezeit oder ein erzwungener Fenstergrößenwechsel ist dafür nicht erforderlich.
- Layoutänderungen zusammenfassen und nur bei wirksamen Änderungen anwenden. Die Breite nahe der Schwelle mit ein- und ausgeblendeter automatischer Scrollbar prüfen. Die Anordnung muss sich nach Folge-Messungen stabilisieren. `_preferredLayout` wird ausschließlich durch die vorhandene Benutzerwahl geändert. Fenstergeometrie, Fokus, Z-Reihenfolge, Videohost und Tabellenbindungen liegen außerhalb dieser Korrektur.

## Regressionstests für die Umsetzung

| Fall | Erwartung |
| --- | --- |
| Echter WPF-Start mit gespeicherter Normalgeometrie, je Power-User 1 und 2 | `Show()` mit regulärem Geometriedienst und isolierten Einstellungen. Nach Dispatcher-Leerlauf ist der gewünschte Modus aktiv. Der Test ruft die Layoutmethode nicht selbst auf und verändert weder Breite noch Höhe. |
| Gespeichert maximierter Start sowie Maximieren und Wiederherstellen | Der wirksame Modus folgt der nutzbaren Breite in jedem Zustand. Normalmaße und gespeicherte Wahl bleiben erhalten. |
| Bewusst zu schmal und Rückkehr | Standard plus bestehendem Hinweis für beide Varianten. Sobald die nutzbare Breite wieder ausreicht, kehrt die gewählte Variante zurück. Die Einstellungsdatei bleibt unverändert. |
| Inhaltsbreite ändert sich ohne Fensterbreitenänderung | Scrollbar ein-/ausblenden, unterhalb und an der bestehenden Schwelle sowie darüber prüfen. Änderungen am äußeren Viewport werden berücksichtigt. Reines Scrollen in der Schnittliste löst keine Anordnungswechsel aus. |
| Power-User-2-Markerreihe | Reguläre sowie überbreite Markerbeschriftungen mit den bisherigen Schwellwerten prüfen. Bei ausreichender Breite bleiben alle vier Marker zusammen. Nach Rückfall ist die erneute Aktivierung möglich. |
| Video und Cutlist | Testvideo und passende Cutlist nach dem Start laden. Sofort richtige Anordnung und sichtbare Tabelle bei hinreichender Breite. Zeilen, Auswahl, Sortierung, Ereignishandler und Videohost bleiben beim Wechsel erhalten. |
| Monitor, DPI und Fokus | WPF-Vergleich mit mehreren logischen Skalierungen. Windows-11-Abnahme mit zwei unterschiedlich skalierten Monitoren, inklusive Wechsel in beide Richtungen, Maximieren, Wiederherstellen und Größenänderung. Kein Fokus- oder Z-Reihenfolgenwechsel als Folge der Neubewertung. |

## Integrität

Die Probe-DLL aus Portable wurde per SHA-256 gegen den archivierten Publish-Bestand von Build 72 geprüft. Fünf für die Ursache maßgebliche Quelldateien stimmen mit dem archivierten Quellpaket überein. Alle **57 Paket- und Dokumentprüfsummen** sowie alle **294 Publish-Dateien** stimmen mit den vorhandenen Manifesten überein. Der produktive Arbeitsstand und die Pakete wurden für diese Untersuchung nicht bearbeitet. [Build-72-Paketbericht](sandbox:/C:/Users/joerg/Documents/GitHub/cut-assistant-next/artifacts/review-2.0.0-build72-20261128/PAKETBERICHT.md)

