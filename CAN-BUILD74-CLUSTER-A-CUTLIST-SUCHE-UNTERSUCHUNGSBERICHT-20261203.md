# Cut Assistant Next – Build 74, Cluster A

**Untersuchungsbericht vom 03.12.2026 · Priorität 1 · Entwicklungsmerkliste Punkt 9**

## 1. Befund

**Build 73 ordnet die beiden vollständig angegebenen Panem-Dateinamen derselben Ausstrahlung zu.** Mit aktivierter Option für andere Aufnahmequalitäten zeigt CAN einen gültigen HQ-Treffer sowohl aus der HD-Hauptantwort als auch aus der gesonderten HQ-Abfrage. Die vermutete Ablehnung dieses vollständigen Namenspaares durch die Stammprüfung aus Build 70 ist damit widerlegt.

**Zwei Einschränkungen sind im Code und im Offline-Test bestätigt.** Erstens wird ein Wechsel zwischen unterstützten Containern derselben Qualität sowohl bei der Suche als auch bei der Trefferprüfung ausgegrenzt. Der Speicherort der Cutlist entscheidet zusätzlich über die Auffindbarkeit, denn die lokale Automatik sucht ausschließlich den exakten Namen der geladenen Datei. Zweitens verhindert ein Fehler der HD-Hauptabfrage sämtliche HQ-Zusatzanfragen. Ohne aktivierte Qualitätsoption unterdrückt CAN HQ auch dann, wenn der HQ-Treffer bereits im XML der Hauptabfrage steht. Diese Optionswirkung ist beabsichtigt.

**Die Ursache des persönlich beobachteten Panem-Ausfalls bleibt offen.** Eine echte Antwort mit der HQ-ID, der XML-Namensform und dem damaligen Optionsstand liegt nicht vor. Ein leerer Serverbefund, ein Anfragefehler und ein lokal ausgeschlossener XML-Name sind reproduzierbar und liefern unterschiedliche Ursachen. Die dokumentierte CSI-Schutzregel greift mit der nachgestellten fremden Ausstrahlung weiterhin.

## 2. Prüfgrundlage und Änderungen aus Build 70

- Lokaler Branch `main`, HEAD und Release-Tag `v2.0.0-build73` zeigen auf `e79f9f811e3792130c8ad7b3ab165bdc91751157`. Der lokale Build-Zähler in `.build/build-number.txt` steht auf 73.
- Der Arbeitsstand enthielt bereits lokale Änderungen und Archivnachweise. `git diff --name-only --ignore-cr-at-eol` weist unter den verfolgten Dateien nur `AGENTS.md` als inhaltlich geändert aus. Die untersuchten Quellen unter `src` sind sauber. Der Bericht ist die einzige durch diesen Auftrag vorgenommene dauerhafte Änderung im Projektverzeichnis.
- Die lokale Historie führt Build 73 als zusammengefassten Freeze über dem Build-64-Integrationscommit. Separate Tags für Build 69 und 70 fehlen. Der Vergleich stützt sich auf die dokumentierten Build-69-Quellbefunde, die technische Beschreibung von Build 70 und den tatsächlich vorliegenden Build-73-Code. [Untersuchung Build 69](docs/CAN-2.0.0.69-Cutlist-Suche-Untersuchungsbericht-2026-11-27.md) · [Umsetzung Build 70](docs/CUTLIST-ZUORDNUNG-BUILD70-20261127.md)
- Build 69 stellte die Hauptantwort ohne Identitätsprüfung dar. Der Zusatzweg prüfte den wortgleichen Suchnamen und ließ bereits sichtbare Haupt-IDs die Alternativen verdrängen. Build 70 vereinheitlichte den Filter vor der Deduplizierung, verlangt positive numerische IDs, bevorzugt einen exakten Treffer bei gleicher ID und validiert beim Download zusätzlich `ApplyToFile`. Historische HQ-/HD-AVI-Suffixe wurden ausdrücklich berücksichtigt. Die manuelle lokale Vorlagennutzung erhielt eine Bestätigung.

## 3. Identität, Anfragen, Filter und übrige Suchwege

| Station | Verhalten in Build 73 |
| --- | --- |
| `CutlistRecordingIdentity.ParseOtr` / `Compare` | Validiert Titel-/Folgenblock, Kalenderdatum, Startzeit, Senderkennung und positive nominelle Minutenzahl. Vergleicht den vollständigen Stamm mit `OrdinalIgnoreCase`. Intern endet der Stamm vor dem Punkt, weil der Punkt bereits zum erkannten Suffix gehört. Inhaltlich prüft das denselben Grenzpunkt wie `_TVOON_DE.`. Änderungen innerhalb des Stamms bleiben relevant. |
| Formatkatalog | `.HQ.avi`, `.HQ.mp4`, `.HD.mp4`, `.HD.avi`, `.avi`, `.mpg.HQ.avi`, `.mpg.HD.avi`. Die historischen HQ-/HD-AVI-Formen sind Aliasse ihrer einfachen AVI-Form. `.mpg.avi` ohne Qualitätskennung wird aktuell nicht erkannt. Der Namensskriptparser `OtrFileNameParser` hat andere Aufgaben und prüft den vollständigen Ausstrahlungsstamm nicht. |
| Einstufung | Gleicher Stamm und andere Qualität ergibt `AlternativeQuality`, auch über Containergrenzen. Gleicher Stamm, gleiche Qualität und gleicher Container ergibt `Exact`. Ein anderer Container bei gleicher Qualität ergibt derzeit `Different`. Ungültig interpretierbare OTR-Namen ergeben `Unclear`. Bei gewöhnlichen Nicht-OTR-Namen zählt der vollständige Basisdateiname einschließlich Endung. |
| `MainWindow.SearchCutlistsForCurrentMediaAsync` | Button und Automatik nach Medienanalyse führen in denselben Ablauf. Er liest die persönliche Serverbasis und `IncludeOtherQualities`. Der Schalter ist standardmäßig aus. Lokale und serverseitige Suche laufen getrennt an. |
| `CutlistServerSearch.SearchAsync` / `CutlistServerClient.BuildSearchUri` | Pro Abfrage ein HTTP-GET an `getxml.php?name=<URL-kodierter vollständiger Basisdateiname>`. Erst Hauptabfrage, dann bei aktivierter Option parallele Abfragen aller bekannten Suffixe **anderer** Qualität gemäß `OtherQualities`. Es gibt keine Stammsuche und keine zusätzlichen Versions-, Qualitäts- oder Größenparameter. Der Client behandelt fehlgeschlagene HTTP-Status als Fehler. |
| XML und Filterung | `CutlistServerClient.SearchAsync` liest `<name>` als Herkunftsnamen und ergänzt bei Bedarf `.cutlist`. `<filename>` ist der Ausgabenamensvorschlag. Die Herkunftsprüfung entfernt `.cutlist` wieder und vergleicht jeden Treffer mit der geladenen Aufnahme. Der Suchname einer Zusatzanfrage ist kein Ersatz für das vom Server gelieferte `<name>`. Ein falscher oder unvollständiger XML-Name kann den Treffer lokal ausschließen. |
| Deduplizierung und Rangfolge | Positive numerische IDs sind Voraussetzung. Filterung erfolgt vor der Deduplizierung und gleiche IDs wie `20` und `020` zählen als eine ID. Bei gleicher ID hat `Exact` Vorrang. Die Dialogansicht sortiert standardmäßig Server vor Lokal und innerhalb der Servergruppe nach numerischer ID absteigend. Spalten können innerhalb der Quellen sortiert werden. Bewertungen und Vorschlagsnamen bleiben Metadaten. |
| Fehlerbehandlung | Ein Fehler der Hauptabfrage beendet den Serverzweig vor den Alternativen. Fehler einzelner Zusätze verlieren nur deren Antwort und führen zu „Alternative Suche unvollständig“. Der Status einer leeren, erfolgreichen Antwort lautet „0 Treffer“. |
| Lokale Trefferliste | `LocalCutlistDiscoveryService.CandidatePaths` prüft ausschließlich `<Originaldateiname>.cutlist` in Aufnahmeordner und konfiguriertem Cutlist-Ordner. Bytegleiche Kopien werden zusammengeführt. `CutlistResultRow.FromLocal` nimmt `ApplyToFile` über dieselbe Identitätsprüfung ab, sperrt bekannte Abweichungen einschließlich anderer Qualität und zeigt unbekannte Herkunft als „Unklar“. |
| Auswahl, Download und Dateiauswahl | `CutlistSelectionReader.ReadAsync` prüft bei Serverzeilen den angezeigten Namen vor dem HTTP-Download und anschließend `ApplyToFile` gegen angebotene Fassung und geöffnete Aufnahme. Lokal wird die Dateifassung beim Auswählen mit den zuvor gelesenen Bytes verglichen. `LocalCutlistImport.ConfirmAssignment` verlangt bei unklarer oder abweichender lokaler Herkunft ausdrücklich Zustimmung zur Vorlagennutzung. |

Die Verbindungsschaltfläche in den Einstellungen nutzt nur `SearchRawAsync` und erstellt keine ladbaren Treffer. Batch-CAN sucht keine Cutlists beim Server. `BatchCutlistRequirement` verlangt eine zur geladenen Datei gespeicherte Cutlist mit passendem Originalnamen, gegebenenfalls übereinstimmender Dateigröße und identischen Grenzen. Script-CAN und der Servervorschlag `<filename>` beeinflussen die Benennung der Ausgabedatei.

## 4. Referenzfälle und reproduzierbarer Nachweis

Verwendet wurden die unveränderten Build-73-Quellen `CutlistRecordingIdentity.cs`, `CutlistServerSearch.cs`, `CutlistServerClient.cs` und `CutlistSearchResult.cs` in einer temporären .NET-10-Konsole. Ein `HttpMessageHandler` protokollierte die dekodierten `name`-Parameter und lieferte HTTP-Status und XML aus dem Speicher zurück. Die Ergebniszeile wurde durch einen kleinen Datenträger für ID und Qualitätsmerkmal ersetzt. Der gesetzte Filter, seine Deduplizierung und die XML-Verarbeitung stammen aus dem Produktcode. WPF, der echte Server und Videodateien waren außerhalb dieser Probe. **23 von 23 Prüfaussagen bestanden.**

### A – Panem, HQ zu HD

Gemeinsamer Stamm für die Testdaten

```text
Die_Tribute_von_Panem_-_The_Ballad_of_Songbirds_and_Snakes_26.11.29_20-15_4plus_150_TVOON_DE
```

Geöffnet wird `<Stamm>.HD.mp4`. Mit aktiver Option geht genau dieser Name in die erste Anfrage. In der zweiten Stufe folgen `.HQ.avi`, `.HQ.mp4`, `.avi` und `.mpg.HQ.avi`, jeweils am selben Stamm. Bei ausgeschalteter Option bleibt es bei der HD-Hauptabfrage.

| Kontrollierte Antwort | Ergebnis von Build 73 |
| --- | --- |
| XML-ID 42 mit `<Stamm>.HQ.mp4.cutlist` nur in der Antwort auf die HQ-MP4-Anfrage, sonst `<cutlists/>` | Eine gültige HQ-Alternative. |
| Gleiche ID mit `<Stamm>.HQ.mp4` ohne `.cutlist` nur in der HD-Hauptantwort | Eine gültige HQ-Alternative. |
| HQ-Treffer in der Hauptantwort bei ausgeschalteter Option | Keine Alternative. Die HQ-Anfrage entfällt. |
| Alle Abfragen liefern HTTP 200 mit `<cutlists/>` | HQ wurde abgefragt, der Treffer fehlt bereits in der Serverantwort. |
| XML-ID 42 mit `<Stamm>.HQ` ohne Container oder mit nachgestelltem Leerzeichen am vollständigen Namen | Der Server liefert einen Kandidaten. Build 73 verwirft den Namen lokal. Das sind Testvarianten, für die keine Panem-Live-Antwort vorliegt. |
| XML-ID 43 mit `<Stamm>.HD.avi` | Lokaler Filter verwirft den anderen Container gleicher Qualität. Die HD-AVI-Abfrage fehlt ebenfalls. |
| XML-ID 43 mit `<Stamm>.mpg.HQ.avi` in der historischen Zusatzantwort | Eine gültige HQ-Alternative. |
| HTTP 503 für HQ-AVI, gültiger HQ-MP4-Treffer | HQ-MP4 bleibt sichtbar, Zusatzsuche ist als unvollständig markiert. |
| HTTP 503 für HD-MP4, HQ würde antworten | Die Hauptabfrage schlägt fehl. Kein HQ-Abruf wird ausgeführt. |

Für die gezielte Wiederholung genügt zum Beispiel diese HQ-Antwort als einzige nichtleere XML-Antwort. Die Nummer ist eine Test-ID.

```xml
<cutlists><cutlist><id>42</id><name>Die_Tribute_von_Panem_-_The_Ballad_of_Songbirds_and_Snakes_26.11.29_20-15_4plus_150_TVOON_DE.HQ.mp4.cutlist</name></cutlist></cutlists>
```

Eine reale Cutlist-ID, die rohe Antwort pro Anfrage und der tatsächliche Schalterstand fehlen. Der öffentliche Probeaufruf auf `cutlist.at` scheiterte aus der Prüfumgebung an der Namensauflösung. Auch der unabhängige öffentliche Webabruf war nicht verfügbar. Damit ist offen, ob die historische Panem-Antwort leer war, eine Anfrage fehlschlug oder CAN einen anders geschriebenen Namen erhielt. Ein öffentlich einsehbarer Altclient verwendet eine suffixlose Suche mit `name` und zusätzlichem `version`-Parameter. Das belegt nur den Weg dieses Clients und erlaubt einen gezielten Vergleich der Anfragevarianten. [multicut_light, Funktion getXml](https://github.com/Monikae/multicut_light/blob/master/multicut_light.sh)

### B – CSI: Miami, andere Ausstrahlung

Geöffnet wird `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HQ.mp4`. Die nachgestellte fremde Fassung aus der Build-70-Dokumentation verwendet den Aufnahmestamm `…_25.07.06_20-15_rtlnitro_45_TVOON_DE` und endet auf `.mpg.HQ.avi`. Diese Fassung ist ein Testdatensatz. Ralfs tatsächlicher XML-Name und die gemeldete Uhrzeit 23:05 waren daraus nicht belegbar. Im isolierten Negativtest wurde deshalb auch ausschließlich `16-55` durch `23-05` ersetzt.

- Die Hauptantwort enthält die exakte ID 20 und fremde Treffer unter 30 und 42. Eine Zusatzantwort enthält die gültige HD-Alternative unter 42, den fremden Kandidaten unter 99 und eine weitere Alternative unter `020`. Übrig bleiben der exakte Treffer 20 und die gültige HD-Alternative 42.
- Einzeländerungen an Datum, Startzeit, Sender, Dauer und Folgennummer führen jeweils zum Ausschluss. Ein unmögliches Kalenderdatum bleibt selbst bei identischer Schreibweise ungeklärt.
- Die vorhandene Regression `RalfsServerResponseOnlyOffersTheCurrentBroadcast` deckt zusätzlich beide Stellungen der Qualitätsoption, ungültige IDs und den Abbruch bei fremdem `ApplyToFile` ab.

## 5. Allgemeiner Lösungsvorschlag nach Freigabe

1. **Ausstrahlung und Dateifassung unabhängig ermitteln.** Aus dem validierten vollständigen OTR-Namen einen Schlüssel bis einschließlich `_TVOON_DE.` bilden. Den Stamm weiterhin ohne Beachtung der Groß-/Kleinschreibung vergleichen. Qualität, Container und belegte historische Schreibweise separat erfassen. Gleicher Stamm mit anderem unterstütztem Container ist eine alternative Fassung, auch bei gleicher Qualität. Der Befund soll den Formatwechsel für den Anwender erkennbar machen. Titelähnlichkeit, freie Ausgabenamen und die Ausstrahlungsdaten einzelner Felder reichen für sich allein nicht aus.
2. **Abfragen gezielt vervollständigen.** Den exakten Abruf und die bekannte Suffixmatrix beibehalten, fehlende Containerfassungen und belegte Aliasse aus demselben Katalog erzeugen und identische Parameter vor dem HTTP-Abruf zusammenführen. Andere Qualitäten bleiben an die vorhandene Option gebunden. Gleichqualitative Containerkandidaten folgen der neuen fachlichen Formatregel mit der zugehörigen Kennzeichnung. Die Zusatzabrufe sollen nach einem isolierten Hauptfehler ausführbar bleiben. Abbruch beim Aufnahmewechsel, Zeitlimits und Meldungen über Teilergebnisse müssen dabei erhalten bleiben. Eine zusätzliche Stammanfrage nur einführen, wenn die kontrollierte Serverprobe einen tatsächlichen Mehrwert zeigt. Auch deren Resultate müssen den vollständigen Stamm und eine eindeutig bestimmte Dateifassung belegen. 
3. **XML- und Download-Herkunft weiterhin prüfen.** Bei einem dokumentierten Server-Schreibformat nur dessen eindeutige Normalisierung ergänzen. Aus der bloßen Anfrage keinen fehlenden Container oder Originalnamen ableiten. `ApplyToFile` muss zur tatsächlichen angebotenen Fassung passen, einschließlich erlaubter historischer Aliasse, und dieselbe Ausstrahlung wie die geöffnete Datei belegen. Mehrdeutige oder fremde Downloads vor Änderung des Schnittplans stoppen.
4. **Lokale Auffindbarkeit am gleichen Formatkatalog ausrichten.** In den beiden vorhandenen Ordnern nur konkrete Pfade für die geladenen und zugelassenen Varianten anfragen. Andere Qualität folgt derselben Option. Treffer nach `ApplyToFile` einstufen und vor Übernahme die vorhandenen Warnungen und den Inhaltsvergleich anwenden. Für exakte Treffer, lokale Entwürfe mit unbekannter Herkunft und die manuelle Vorlagennutzung gelten weiterhin die jeweiligen Bestätigungsregeln. Bytegleiche lokale Kopien und numerische Server-IDs werden wie bisher innerhalb ihrer Quelle dedupliziert.
5. **Technische Eignung nach der Zuordnung prüfen.** Anzeige und Herkunftsbefund entscheiden über die Auswahl, die Importprüfung entscheidet über die Schnittdaten. `LoadCutlistDocument` und `CutlistImportReview.Analyze` prüfen Dateigröße, Bildrate, Zeitbereiche, Videoende und kurze Endfragmente. Die Qualitätswarnung und die vorhandene Behandlung zeitbasierter Schnittdaten bleiben erhalten. Im untersuchten Importpfad erfolgt keine automatische HQ↔HD-Umrechnung bei bekannter Bildratenabweichung. Eine solche Abweichung von mehr als 0,001 fps führt zum Abbruch. Die Suche liefert deshalb keinen Anlass, eine neue Umrechnung einzuführen oder bestehende Prüfungen zu lockern.

### Voraussichtlich betroffene Dateien

| Datei im Projekt | Änderung im Umsetzungsschritt |
| --- | --- |
| `src/CutAssistantNext.App/Services/CutlistRecordingIdentity.cs` | Validierten Ausstrahlungsschlüssel, Dateifassung und daraus abgeleitete Varianten getrennt nutzbar machen. |
| `src/CutAssistantNext.App/Services/CutlistServerSearch.cs` | Abfragevarianten, Teilerfolg bei Hauptfehler und Auswahl nach gemeinsamer Zuordnung. ID-Priorität erhalten. |
| `src/CutAssistantNext.App/Services/CutlistServerClient.cs` | Nur bei nachgewiesenem XML- bzw. Anfrageformat gezielt ergänzen. |
| `src/CutAssistantNext.App/Services/LocalCutlistDiscoveryService.cs`, `CutlistResultRow.cs`, `CutlistSelectionReader.cs` | Konkrete lokale Varianten, wiederverwendbare Befunde und Prüfungen beim Server- und Lokalimport. |
| `src/CutAssistantNext.App/MainWindow.CutlistSearch.cs` | Optionsstand durchreichen und die passende Qualitäts- bzw. Formatwarnung anzeigen. |
| `tests/CutAssistantNext.App.Tests/Services/CutlistRecordingAssignmentTests.cs`, `CutlistQualityAlternativesTests.cs`, `Services/LocalCutlistDiscoveryTests.cs`, `Services/CutlistResumeAndSelectionTests.cs` | Such-, Zuordnungs- und Übernahmeregressionen ergänzen. |
| `docs/CUTLIST-ZUORDNUNG-BUILD70-20261127.md` oder Nachfolgedoku | Neu gültige Such- und Importregeln dokumentieren. |

## 6. Regressionsplan und Folgewirkungen

| Prüfpunkt | Vorhandene Abdeckung und nötige Ergänzung |
| --- | --- |
| Exakte Ausstrahlung und Qualität | Vorhanden. Exakten Treffer, Optionswirkung und korrekten Download weiterhin prüfen. |
| Panem HQ↔HD | Allgemeiner Qualitätswechsel vorhanden. Panem als feste Server-Fixture ergänzen, in beide Richtungen und mit Treffern allein in der Haupt- bzw. Zusatzantwort. Leere Antwort und ausgeschaltete Option getrennt abdecken. |
| Gleiche Ausstrahlung, abweichender Container | Vorhandener Test erwartet bei gleicher Qualität `Different`. Diesen fachlich überholten Erwartungswert durch einen positiven Identitätstest **und** einen separaten Import-/Kompatibilitätstest ersetzen. Fremde Fassung im Download weiterhin ablehnen. |
| Andere Folge, anderes Datum, andere Startzeit, anderer Sender oder andere nominelle Dauer | Einzelne Parserfälle bereits vorhanden. Regel in Haupt-, Zusatz- und gegebenenfalls Stammantwort mit dem CSI-Fall aufrechterhalten. |
| Historische Varianten | HQ-/HD-AVI und ihr Alias sind vorhanden. Anfrage und Import je Alias prüfen. Für weitere Formen erst ein belastbares Originalbeispiel mit Positiv- und Negativtest hinterlegen. |
| Mehrdeutige Namen und Herkunft | Vorhandene Tests für fehlende und ungültige Felder erhalten. Unvollständige XML-Namen, unerwartete Suffixe, fremdes und fehlendes `ApplyToFile` über den tatsächlichen Such-/Auswahlpfad ergänzen. |
| Fehler, Abbruch, Deduplizierung und Reihenfolge | Exakter Vorrang und numerische ID-Aliasse sind vorhanden. Fehler der Hauptantwort bei erfolgreichem Zusatz, Fehler nur eines Zusatzes, Abbruch beim Aufnahmewechsel und ID-/Bewertungsanzeige vollständig prüfen. |
| Lokale Varianten und Import | Exakte Pfade, bytegleiche Kopien und unveränderte Auswahlprüfung fortführen. Beide Ordner, Fremdherkunft, abweichende Version nach der Suche, lokale HQ-/HD- und AVI-/MP4-Alternativen sowie Vorlagenbestätigung gezielt abdecken. |
| Kompatibilität | Abweichende und fehlende Bildrate, Größenrückfrage, Endgrenze und Endfragment mit einem formal richtigen Kandidaten prüfen. Anwenderbestätigung und spätere Sichtprüfung der Grenzen berücksichtigen. |

Weitere Abnahmepunkte sind der manuelle Suchbutton und die automatische Suche im Hauptfenster, die Bewertung der tatsächlich gewählten Server-ID sowie Batch-CAN nach Speichern der aus einer Alternative übernommenen Grenzen unter der aktuellen Aufnahme. Zusätzliche Abfragen erhöhen Aufwand und können den Abschluss der Suche verzögern. Der begrenzte Formatkatalog, die Zusammenführung identischer Parameter und getrennte Fehlerbehandlung halten dieses Verhalten überprüfbar. Die vorhandenen Rating- und Uploadpfade brauchen wegen der Klassifikation keine neuen Schnittdaten.

## 7. Offene Prüfung und Ausführungsergebnis

Für den Panem-Live-Nachweis sind pro tatsächlich gestellter Anfrage der dekodierte `name`-Parameter, HTTP-Status und unverändertes XML mit HQ-ID und `<name>` erforderlich. Dazu gehören die beiden geladenen Basisdateinamen und der aktuelle Optionsstand. Die persönliche Serverkennung kann aus der Aufzeichnung entfernt werden. Mit diesen Daten lässt sich zwischen Serverauswahl, Anfragefehler und lokalem Namensfilter entscheiden. Ein zusätzlicher Vergleich mit einer sendungsstammbasierten Abfrage ist erst dann aussagekräftig. Für eine Bewertung der tatsächlichen Schnittgrenzen sind die Cutlist und Medienmetadaten nötig.

- **Release-Build von Build 73** mit .NET SDK 10.0.303, Restore und Build-Ausgaben in einem temporären Arbeitsbereich. Build erfolgreich mit 0 Fehlern und 7 Warnungen `NU1900`, weil der NuGet-Dienstindex für den Sicherheitsdatenabruf nicht erreichbar war. Der erste Buildversuch scheiterte mit `ResolvePackageAssets` im verwalteten TEMP-Pfad. Der Wiederholungsbuild mit einem einfachen Arbeitsbereichspfad war erfolgreich. Der Prüfbuild wurde mit `-p:CanBuildNumber=73` ausgeführt. Restore regenerierte acht verfolgte NuGet-Lockdateien mit aktualisierten Projektversionsverweisen bzw. ohne Runtime-Einträge. Die Dateien waren vor der Untersuchung unverändert und wurden nach dem Prüflauf aus dem unveränderten Git-Stand wiederhergestellt. Der Prüflauf bildet damit keine Abnahme des eingefrorenen Release-Paketgraphen.
- **Gezielte vorhandene Tests** zu Zuordnung, Qualitätsvarianten, Serverclient, lokaler Suche, Auswahl, Dialog und Batch-Bezug. 88 von 88 bestanden. Die zusätzliche isolierte HTTP-Probe bestand 23 von 23 Prüfaussagen.
- **Vollständiger Testlauf** mit 2.421 bestandenen, 5 fehlgeschlagenen und 2 übersprungenen Tests von insgesamt 2.428. Vier bestehende Zugriffstests erhielten im verwalteten Lauf nicht die erwartete Lese- oder Schreibsperre. `RenderRatingDialogForVisualReview` fand aus dem externen Build-Ausgabeordner keinen Projektstamm. Die zwei übersprungenen Tests betreffen die native MP4Box-Integration. Die vollständige Suite ist in dieser Ausführung damit nicht grün.

Die Untersuchung liefert den Lösungsvorschlag zur Entscheidung über die Umsetzung. Branch und Release-Tag referenzieren weiterhin Build 73, und der Build-Zähler führt weiterhin 73.

