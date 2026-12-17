# Cut Assistant Next 2.0 – Untersuchung der Cutlist-Suche

Technischer Bericht vom **27.11.2026** zur persönlich geprüften Windows-11-Fassung **2.0.0.69**.

## Ergebnis

**Build 69 hat eine Lücke bei der Zuordnung von Server-Cutlists.** Die Hauptanfrage enthält den vollständigen Aufnahmenamen. CAN übernimmt aber alle Zeilen der Antwort ungefiltert in die Serverliste. Gibt der Server die von Ralf genannte RTL-Nitro-Cutlist auf die VOXup-Hauptanfrage zurück, erscheint sie mit **„Noch nicht geprüft“**, **„AVI HQ“** und aktivierbarer Schaltfläche **„Cutlist laden“**. Die gesonderte Suche nach anderen Qualitäten derselben Ausstrahlung verwirft genau diesen Treffer.

Dieses Verhalten wurde mit einer nachgestellten XML-Antwort reproduziert. Der heruntergeladene Testinhalt ließ sich trotz widersprechendem `ApplyToFile` technisch in einen Schnittplan umsetzen. Im produktiven Import fehlt an dieser Stelle der Namensabgleich. Ein falscher Schnittplan kann daher nach manueller Auswahl auch ohne ausstrahlungsspezifische Warnung im Hauptfenster landen. Ralfs tatsächliche Serverantwort und eine tatsächliche Übernahme bei ihm bleiben offen.

## 1. Was in den Dateinamen steckt

| Merkmal | Bearbeitete Aufnahme | Gemeldeter Treffer |
| --- | --- | --- |
| Serie und Folgentitel | CSI: Miami · Das Geheimnis der verschwundenen Familie | identisch |
| Staffel und Folge | S10E10 | S10E10 |
| OTR-Datum `YY.MM.DD` | `26.11.26` → 26.11.2026 | `25.07.06` → 06.07.2025 |
| Aufnahmebeginn | 16:55 | 20:15 |
| Senderkennung | `voxup` | `rtlnitro` |
| Nominelle Aufnahmedauer im Namen | 45 Minuten | 45 Minuten |
| Qualität und Dateinamenform | HQ, `.HQ.mp4` (angenommen) | HQ, historisches `.mpg.HQ.avi` |

Der CAN-Namensparser `OtrFileNameParser` liest für beide Formen den Titelblock, Datum, Uhrzeit und den rohen Sendercode. Er macht aus Unterstrichen Leerzeichen, belässt `S10E10` im Titelblock, setzt `20` vor das zweistellige Jahr und prüft die Gültigkeit des Kalenders nicht. Die Zahl `45`, Qualitätskennzeichen und Container liest er nicht aus. `NamingScriptContext` kann Staffel und Folge für Script-CAN getrennt ermitteln und prüft das Datum beim Aufbau seines Benennungskontexts. **Die Cutlist-Suche ruft keinen dieser Namensparser auf.** Sie arbeitet mit dem unveränderten Basisdateinamen. Auch die Senderkennungen bleiben in Suchanfragen unverändert. Im Suchpfad gibt es weder eine Sender-Aliasliste noch eine Toleranz für abweichende Aufnahmezeiten.

## 2. Anfragen und tatsächlicher Servernachweis

Nach erfolgreicher Medienanalyse mit positiver Dauer und eingerichteter Serveradresse stellt CAN folgende Anfragen. Bei cutlist.at ist die in Build 69 validierte Basis `http://cutlist.at/<persönlicher FRED>/`. Die folgende Tabelle zeigt den URL-kodierten Parameterwert. Für diese Zeichenfolge erzeugt `Uri.EscapeDataString` keine sichtbare Änderung.

| Ausführung | GET `getxml.php?name=…` – vollständiger Parameterwert |
| --- | --- |
| Hauptanfrage | `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HQ.mp4` |
| Optional, HD MP4 | `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HD.mp4` |
| Optional, HD AVI | `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HD.avi` |
| Optional, Standard AVI | `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.avi` |

Die Hauptanfrage läuft zuerst. Die drei Zusatzanfragen laufen nach erfolgreicher Hauptanfrage parallel, sobald **„Auch Cutlists anderer Aufnahmequalitäten anzeigen“** aktiviert ist. Das gilt auch bei einer regulären leeren Hauptantwort. Die Option ist im Standard aus. Gegenüber der HQ-Ausgangsdatei schließt CAN sämtliche HQ-Kandidaten aus. Ein anderer Container derselben Qualitätsstufe zählt in der Build-69-Regel nicht als alternative Qualität. Bei abweichender tatsächlicher Endung ändert sich mindestens die Hauptanfrage. Ein erkanntes `.HQ.avi` mit unmittelbar vorausgehendem `_TVOON_DE` erzeugt dieselben drei Zusatzanfragen. Ein historisches `_TVOON_DE.mpg.HQ.avi` oder ein Name mit zusätzlichem `.otrkey` erzeugt keine.

**Was CAN sendet.** Es gibt in Build 69 keine Suche nach verkürztem Titelnamen, Staffel oder Folge, keine freie Textsuche im Mediendialog und keine unscharfe oder größen-/hashbasierte Ersatzsuche. Die Verbindungsprüfung in den Einstellungen verwendet separat einen festen Testnamen. Der Download einer ausgewählten Zeile verwendet `GET getfile.php?id=<ID>`. Die tatsächliche Dateigröße wird erst beim Import lokal verglichen. Einen Hash der Videoaufnahme benötigt dieser Such- oder Importpfad nicht.

**Was der Server geliefert hat.** Die öffentlichen Probeanfragen für den Hauptnamen und die drei Alternativen sowie die Kontrollanfragen für die weitere AVI-Schreibweise und den gemeldeten alten Namen ergaben keinen HTTP-Antwortkörper. Der direkte Aufruf scheiterte an der Namensauflösung. Der öffentliche Webzugriff war ebenfalls nicht möglich. Die Proben verwendeten keinen persönlichen FRED-Pfad und liefern deshalb auch keinen Befund zu einer authentifizierten Sitzung. Die Trefferzahl von cutlist.at bleibt damit unbekannt. Es wurde weder eine Filmdatei noch eine Ersatzdatei an den Server übertragen.

Für den Live-Nachweis genügen zunächst der **vollständige tatsächlich geladene Basisdateiname**, die **Serveradresse ohne persönlichen Pfad**, der **Schalterstand** und ein **HTTP-Mitschnitt mit Status und unveränderter XML-Antwort pro `name`**. Der persönliche Pfad kann für den Bericht geschwärzt werden. Eine Treffer-ID oder ein Screenshot mit den Spalten **Quelle**, **Format** und **Befund** würde Ralfs Beobachtung zuordnen. Für den konkreten Importbefund werden zusätzlich die heruntergeladene Cutlist mit `ApplyToFile`, `OriginalFileSizeBytes`, `FramesPerSecond` und Schnittgrenzen sowie die tatsächliche Größe, Dauer und Bildrate der geladenen Aufnahme benötigt. Zur visuellen Prüfung der Grenzen ist eine abspielbare Aufnahme erforderlich.

## 3. Wo der Treffer zugelassen wird

1. **XML-Einlesung.** `CutlistServerClient.SearchAsync` erstellt für jedes direkte Element unter dem XML-Wurzelelement eine Zeile. Aus `<name>` wird der Cutlist-Dateiname mit ergänztem `.cutlist`, falls nötig. `<filename>` ist der vorgeschlagene Ausgabename. Autor, Bewertungen, Kommentare, Schnittzahl, Dauer, Fehler und registrierte Downloads dienen der Anzeige. Der Client sortiert nach numerischer ID absteigend. Er prüft weder Aufnahmeidentität noch Gültigkeit einer Haupttreffer-ID. Ein fehlendes `<name>` wird sogar zu `.cutlist`.
2. **Hauptantwort.** In `MainWindow.CutlistSearch.cs:96–98` wird unmittelbar nach dem Abruf aus jeder Zeile ein `CutlistResultRow.FromServer(result, url)`. Hier fehlt der Vergleich zwischen angefragtem Dateinamen und `<name>`. `FromServer` setzt den Befund **„Noch nicht geprüft“** und lässt `CanLoad = true`. Die Statuszeile zählt auch diese Zeilen als Server-Treffer. Ein eigener Typ „ähnliche Ausstrahlung“ existiert nicht.
3. **Zusatzantworten.** `CutlistQualityAlternatives.Matches` verlangt eine nichtleere ID und die Übereinstimmung von Basisdateiname plus `.cutlist` mit dem konkreten Zusatzsuchnamen, ohne Beachtung der Groß-/Kleinschreibung. Die IDs werden gegen die Hauptantwort und bereits akzeptierte Alternativen abgeglichen. Ein ungefilterter Haupttreffer mit derselben ID kann damit einen andernfalls gültigen Zusatztreffer verdrängen. Zugelassene Zusatztreffer tragen **„Alternative: HD“**, **„Alternative: HQ“** oder **„Alternative: Standard“**. Der Ralf-Treffer fällt wegen mehrerer abweichender Aufnahmemerkmale durch diesen Filter.
4. **Tabelle.** Server vor Lokal, innerhalb der Servergruppe standardmäßig numerische ID absteigend. Die Trefferart und die Übereinstimmung mit der Aufnahme beeinflussen die Standardreihenfolge nicht. Ein Spaltenklick sortiert innerhalb der Quellen neu. **„AVI HQ“** ist nur die Endungsanzeige, **„Dauer“** ist bei Serverzeilen der gemeldete XML-Wert und kein Abgleich mit der nominellen `45` aus dem Aufnahmenamen. Es gibt keine automatische Übernahme. **„Cutlist laden“** erfordert Abschluss beider Suchen und eine ladbare Auswahl.

| Mögliche Ursache | Befund |
| --- | --- |
| CAN stellt eine zu breite Anfrage | Die beobachtete Anfragestruktur enthält den vollständigen Namen einschließlich Datum, Zeit, Sender, Dauer und Endung. |
| Server liefert eine großzügige Liste | Möglich. Ohne Ralfs XML ist weder ein Treffer der Hauptanfrage noch die serverseitige Matching-Regel belegt. |
| CAN filtert unzureichend | Bestätigt. Die Hauptantwort und die Dokumentübernahme prüfen die Identität der Ausstrahlung nicht. |
| Anzeige ähnlicher Ausstrahlungen ist beabsichtigt | Der Quellstand enthält dafür weder eigene Klassifizierung noch eine besondere Übernahme. Die Nutzeranleitung beschreibt passende Aufnahmen und ausdrücklich gekennzeichnete Qualitätsalternativen. |
| Historischer OTR-Dateiname wird falsch interpretiert | Für diesen Fehlpfad ist der Parser unbeteiligt. Das historische `.mpg.HQ.avi` wird als AVI HQ angezeigt und bei der Hauptsuche als Eingabe unverändert weitergereicht. Der Qualitätszweig deckt einzelne historische Varianten jedoch nicht als Suchstamm oder Zusatzantwort ab. |

## 4. Übernahme und Auswirkungen

- **Manuell und automatisch.** Der Button für die Server-Suche und der automatische Aufruf nach Analyse und Playerladen nutzen beide `SearchCutlistsForCurrentMediaAsync`. Nach Auswahl muss noch dieselbe Aufnahme aktiv sein. Die gesonderte Qualitätswarnung erscheint nur bei `IsAlternativeQuality`. Für die aus der Hauptantwort stammende RTL-Nitro-Zeile greift sie nicht.
- **Serverdownload und Schnittplan.** `CutlistSelectionReader` lädt anhand der ID und parst das Dokument im Speicher. `LoadCutlistDocument` vergleicht `OriginalFileSizeBytes` mit der analysierten Größe der aktuellen Datei. Mehr als 5 % Abweichung, bezogen auf die in der Cutlist gespeicherte Größe, lösen eine übergehbare Rückfrage aus. Bei fehlender oder nichtpositiver Größe oder bei höchstens 5 % Abweichung entfällt diese Warnung. Bekannt unterschiedliche Bildraten von mehr als 0,001 fps, ungültige Schnittbereiche und Grenzen nach dem ermittelten Videoende können die Übernahme verhindern. Fehlende oder nicht verlässlich vergleichbare Bildraten führen bei gültigen Zeitbereichen zu Hinweisen, ein auffällig kurzer Endbereich zu einer zusätzlichen Prüfung. Danach kommen gegebenenfalls Rückfragen zum Ersetzen aktueller Arbeit und zur Bewertung einer zuvor geladenen Cutlist. `ApplyToFile` wird eingelesen und im Erfolgslog ausgegeben. Ein abweichender Originalname stoppt die Übernahme an keiner dieser Stellen.
- **Lokale Cutlists.** Die lokale automatische Suche prüft nur `Originaldateiname + .cutlist` im Filmordner und im eingerichteten Cutlist-Ordner. Ein abweichendes vorhandenes `ApplyToFile` führt in der Tabelle zu **„Widerspruch“** und sperrt das Laden. Ein fehlendes Feld ergibt **„Unklar“**. **„Cutlist laden“** per Dateiauswahldialog geht direkt in dieselbe allgemeine Dokumentprüfung. Der Dateiauswahldialog umgeht daher die Identitätsprüfung und den Befund der lokalen Trefferliste.
- **Batch-CAN.** Batch sucht selbst keine Server-Cutlists. Es übernimmt die Schnittbereiche aus dem Hauptfenster. Für den Auftrag muss der Schnittstand in einer zur aktuellen Quelle passenden Cutlist gespeichert sein. `BatchCutlistRequirement` vergleicht dazu `ApplyToFile`, beide Dateigrößen, falls vorhanden, und die Schnittgrenzen. Die fremde Cutlist selbst fällt durch. Werden dieselben bereits falsch importierten Grenzen mit Name und Größe der aktuellen Aufnahme neu gespeichert, kann Batch diese Grenzen verarbeiten. Die Stapelprüfung erkennt die frühere Herkunft der Grenzen dann nicht.
- **Script-CAN.** Die Namensskripte dienen der Benennung. Ein vorgeschlagener Filmname oder eine Staffel-/Folgenangabe kann die Herkunft der Aufnahme nicht belegen und steuert die Serveranfrage nicht.

## 5. Gezielte Prüffälle

Die Dateigrößen-, Bildraten- und Zeitwerte der Offline-Probe sind Testdaten im Speicher. Es wurde kein Video benötigt. Die Testergebnisse zeigen das Verhalten dieser Fassung unter einer kontrollierten Antwort.

| Fall | Beobachtung in Build 69 | Erwartung für eine Korrektur |
| --- | --- | --- |
| Identischer Name inklusive Endung | Haupttreffer ist ladbar, Befund „Noch nicht geprüft“. | Exakter Namenskandidat, Dokument vor Übernahme prüfen. |
| Gleiche Ausstrahlung, andere Qualität | `.HD.mp4` mit exakt erwartetem Namen erscheint als „Alternative: HD“. Falscher Name, leere ID und doppelte ID werden im Qualitätszweig verworfen. | Qualitätsalternativen der gleichen Ausstrahlung samt Hinweis erhalten. |
| Nur Datum anders | Als Hauptantwort ladbar. | Als abweichende Ausstrahlung ausschließen. |
| Nur Sender anders | Als Hauptantwort ladbar. | Ausschließen, sofern keine nachgewiesene Senderalias-Entsprechung vorliegt. |
| Nur Aufnahmebeginn anders | Als Hauptantwort ladbar. | Ausschließen, solange kein tragfähiger Nachweis derselben Aufnahme vorliegt. |
| Ralfs Fall, gleiche Folge und 45 Minuten, Datum/Sender/Zeit anders | Als Hauptantwort „Noch nicht geprüft“, „AVI HQ“, ladbar. Als Antwort auf einen Qualitätsabruf verworfen. | Aus der ladbaren Liste entfernen. |
| AVI- und MP4-Varianten | `.HQ.avi`, `.HQ.mp4` und `.mpg.HQ.avi` werden angezeigt. Der historische volle Name funktioniert als exakte Haupteingabe. Legacy-Zusatzantworten `.mpg.HD.avi` und `.mpg.avi` scheitern am wörtlichen Vergleich. | Anerkannte OTR-Formen erhalten. Provenienz aus dem Aufnahmestamm ermitteln, Qualität und Container separat berücksichtigen. |
| Fehlendes Datum, unmögliches Datum oder fehlendes `<name>` | Im Hauptzweig jeweils ladbar. Fehlendes `<name>` wird zu `.cutlist`. | Ohne eindeutige Zuordnung kein ladbarer passender Treffer. |
| Fremdes `ApplyToFile` bei gültigen Schnittzeiten und gleicher Bildrate | Download und Parser behalten den Widerspruch. Bei 2 % Größenabweichung entsteht keine Warnung, die Importprüfung erzeugt einen Schnittplan. | Widerspruch vor Übernahme abfangen, auch bei scheinbar richtigem XML-Namen. |
| Batch nach falsch importierten Grenzen | Fremd benannte Cutlist scheitert. Neu mit der aktuellen Aufnahme gespeichert, werden die gleichen Grenzen vom Batch-Abgleich akzeptiert. | Fehler beim ursprünglichen Import abfangen. Batch-Abgleich weiterhin testen. |

## 6. Vorschlag zur Korrektur nach Freigabe

1. **Antworten einheitlich validieren.** Vor dem Anzeigen und vor der ID-Deduplizierung gültige Zeilen sowie eindeutige Aufnahmenamen prüfen. Für OTR den Aufnahmestamm aus Titel-/Folgenblock, gültigem Kalenderdatum, geplanter Startzeit, Senderkennung und nomineller Dauer bilden. Qualitätskennzeichen und Container separat erkennen. Historische Suffixe wie `.mpg.HQ.avi` nur nach belegten Formatregeln normalisieren. Exakte Übereinstimmung des Basisdateinamens bleibt ein eigener Fall für Nicht-OTR-Aufnahmen. Frei formulierter Ausgabename, Titelähnlichkeit, gleiche Dauer oder gleiche Dateigröße sind keine Identitätsmerkmale.
2. **Optionale Qualitätsalternativen erhalten.** Nur andere Qualitäten derselben eindeutig zugeordneten Ausstrahlung im Qualitätszweig anbieten und die bestehende Warnung behalten. Ein vom Server schon in der Hauptantwort gelieferter Zusatzkandidat darf nur nach derselben Regel und mit eingeschalteter Option als Qualitätsalternative gelten. Abweichende oder nicht eindeutig zuordenbare Ausstrahlungen aus der ladbaren Trefferliste entfernen. Senderaliases und außergewöhnliche Zeitabweichungen erst mit dokumentierten OTR-Beispielen und Positiv-/Negativtests zulassen.
3. **Dateiinhalte am Import prüfen.** Den Serverkandidaten gegen `ApplyToFile` und den aktuellen Aufnahmekontext validieren. Ein bloß richtig aussehender `<name>` darf einen Widerspruch im Download nicht verdecken. Bei fehlenden Angaben die Herkunft als ungeklärt behandeln. Für absichtlich umbenannte Medien oder die manuelle Nutzung als Vorlage ist eine ausdrücklich anders bezeichnete Bedienentscheidung denkbar. Die vorhandenen Prüfungen für Dateigröße, Bildrate, Schnittgrenzen und Endfragmente bleiben für die technische Eignung erforderlich.

## 7. Regression ohne Originalvideo

Der reproduzierbare Kernfall verwendet einen `HttpMessageHandler` mit zwei festen XML-Antworten und die vollständigen Dateinamen. Die IDs und Inhalte unten sind Testdaten. Der HTTP-Handler prüft Methode, Pfad und Parameter. Er gibt für unbekannte Zusatzanfragen `<cutlists/>` zurück.

**Eingabe und Hauptantwort** für `…_26.11.26_16-55_voxup_45_TVOON_DE.HQ.mp4`

```xml
<cutlists>
  <cutlist>
    <id>20</id>
    <name>CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HQ.mp4.cutlist</name>
  </cutlist>
  <cutlist>
    <id>30</id>
    <name>CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_25.07.06_20-15_rtlnitro_45_TVOON_DE.mpg.HQ.avi.cutlist</name>
  </cutlist>
</cutlists>
```

**Zusatzantwort** für den HD-MP4-Suchnamen. Die absichtlich abweichende ID 99 prüft den Namensfilter unabhängig von der Deduplizierung.

```xml
<cutlists>
  <cutlist>
    <id>42</id>
    <name>CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HD.mp4</name>
  </cutlist>
  <cutlist>
    <id>99</id>
    <name>CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_25.07.06_20-15_rtlnitro_45_TVOON_DE.mpg.HQ.avi</name>
  </cutlist>
</cutlists>
```

Für `getfile.php?id=30` oder einen absichtlich falsch zugeordneten Download unter der exakten ID 20 genügt diese Cutlist. Die simulierte aktuelle Aufnahme hat 102.000 Bytes, 25 fps und 45 Minuten Dauer. Der Download unter ID 20 ist ein zusätzlicher Regressionstest für die Inhaltsprüfung.

```ini
[General]
ApplyToFile=CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_25.07.06_20-15_rtlnitro_45_TVOON_DE.mpg.HQ.avi
OriginalFileSizeBytes=100000
FramesPerSecond=25
NoOfCuts=1
[Info]
RatingByAuthor=5
[Cut0]
Start=60
Duration=1200
```

Nach einer Korrektur mit ausgeschalteter Option **nur ID 20** erwarten. Mit eingeschalteter Option kommen **ID 42 und die HD-Kennzeichnung** hinzu. IDs 30 und 99 sind für diese Aufnahme nie ladbar. Die Downloadprüfung soll bei einem gleich aussehenden XML-Kandidaten mit fremdem `ApplyToFile` die Übernahme verhindern. Die Einzelabweichungen für Datum, Sender und Zeit, Groß-/Kleinschreibung, fehlende Felder, ungültige Datumsangaben, historische AVI-/MP4-Formen, ID-Deduplizierung nach Filterung, die manuelle und automatische Suche, die lokale Vorlagennutzung und der Batch-Folgeschritt ergänzen denselben Testdatensatz.

## 8. Prüfgrundlage

- **Quellstand.** Der reguläre Arbeitscheckout steht auf einer älteren Branch-Basis. Verwendet wurde der Quellsnapshot aus dem Build-69-Prüfpaket. Die SHA-256-Werte von Quellarchiv und QA-Testbin stimmten mit dem Paketmanifest überein. Basis laut Snapshot `a3764aed44ffb79fba55d9fee6fe881533f88223`. Das Quellarchiv hat SHA-256 `D5A51D2E32DFFE479ECF849C48FEB0044B542C107A50A24003D20A914C2E5FC2`.
- **Pakettests.** **53/53 bestanden** mit den archivierten Testbibliotheken, davon 43 App-, 4 Parser- und 6 Cutlist-Tests. Alle vier beteiligten CAN-Produktbibliotheken wurden als Version 2.0.0.69 erkannt und stimmen bytegenau mit den Publish-Bibliotheken überein.
- **Offline-Probe.** Der unveränderte Suchkörper der lokalen Funktion `SearchServerAsync` wurde mit injizierten Einstellungen und kontrollierter HTTP-Antwort außerhalb des Repositories übersetzt. XML-Client, Ergebniszeilen, WPF-Dialog/Sortierung, Parser, Importprüfung und Batch-Abgleich stammen aus den Build-69-Bibliotheken. **37/37 Prüfaussagen bestanden**, der isolierte Release-Build meldete 0 Warnungen und 0 Fehler. Die Übernahme bis zum Schnittplan wurde über die echten Dienstmethoden und anhand des produktiven Aufrufpfads geprüft. Die vollständige Hauptfenstersitzung mit Wiedergabe, Live-Server und Ralfs Aufnahme war nicht Teil der Probe.
- **Fundstellen im Snapshot.** `src/CutAssistantNext.App/MainWindow.CutlistSearch.cs:25,56,96–113`, `MainWindow.xaml.cs:1645,1719–1825,2352`, `Services/CutlistServerClient.cs:23,278–398`, `Services/CutlistQualityAlternatives.cs:7–25`, `Services/CutlistResultRow.cs:53–104`, `Services/CutlistSelectionReader.cs:11–39`, `Services/CutlistImportReview.cs:24–60`, `Dialogs/CutlistSearchResultsDialog.xaml.cs:15–18`, `MainWindow.BatchCut.cs:58–90`, `Services/Cutting/BatchCutlistRequirement.cs:34–47` und `src/CutAssistantNext.Core/Naming/OtrFileNameParser.cs:8–77`.
- **Arbeitsumfang.** Die Untersuchung beruht auf Lesezugriffen auf das vorhandene Build-69-Paket. Ihre Ergebnisse sind dieser Bericht und die temporären Prüfdaten.
