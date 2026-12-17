# Script-CAN – Namensskripte und Namensmaske II

## Script-CAN – Namen automatisch erzeugen

Die mitgelieferten Vorlagen können direkt verwendet werden. Für die Auswahl, Vorschau und Übernahme sind keine Skriptkenntnisse erforderlich.

In **Cutlist erzeugen**, **Schneiden mit MP4Box** und **Schneiden mit otr-can** öffnet **Script-CAN – Skript auswählen …** denselben Katalog. Die klassische Namensmaske steht über **Aus obigen Eingaben neu erzeugen** zur Verfügung.

1. Markiere ein Skript. Der Katalog zeigt den ursprünglichen Aufnahmenamen, die Beschreibung und den berechneten Namen.
2. Wähle **Übernehmen**, wenn der Name passt. **Abbrechen** lässt den bisherigen Namen im Dialog stehen.
3. Bearbeite den Namen bei Bedarf direkt im bisherigen Feld. Im Schnittdialog gelangt er in **Ausgabedateiname**. In **Cutlist erzeugen** gelangt der Name ohne Filmdateiendung in **Vorgeschlagener Filmname**. Die gespeicherte Cutlist heißt weiterhin wie die Originalaufnahme mit zusätzlichem `.cutlist`.
4. Mit **In Batch** wird der bestätigte Ausgabename zusammen mit dem Ziel in den Auftrag übernommen. Änderungen am Skript gelten für künftige Vorschläge. Batch-Aufträge gelten innerhalb der laufenden CAN-Sitzung.

## Eigene Namensskripte erstellen

Öffne **Einstellungen → Namensmaske …** und wähle unter **Script-CAN – Skriptverwaltung** die Schaltfläche **Script-CAN öffnen …**. Damit öffnest du **Script-CAN – Skriptkatalog** auch ohne geladene Aufnahme. Die Einstellungen für die klassische Standard-Namensmaske stehen im Namensmasken-Dialog.

1. Wähle **Serie 2 – Staffel, Folge und Folgentitel** und öffne **Skript anzeigen**. Das Feld enthält den vollständigen, schreibgeschützten Ausdruck.
2. Klicke **Als eigenes Skript bearbeiten …**. Im Fenster **Script-CAN – Namensskript bearbeiten** gibst du deiner Kopie einen Namen und eine Beschreibung. **Vorlage laden** übernimmt bei Bedarf einen anderen mitgelieferten Ausdruck. Bearbeite den Skripttext.
3. Wähle die **Testdaten**. Die Werte rechts helfen, die Herkunft von Titel, Staffel oder Folgentitel nachzuvollziehen. Mit **Skript testen** berechnest du die Vorschau. Bei einem Skriptfehler zeigt CAN die betroffene Zeile und Spalte.
4. Speichere die Kopie, starte CAN neu und wähle dein Skript in einem der drei Benennungsdialoge. Das Originalbeispiel bleibt erhalten.

Unter **Eigene Skripte verwalten** kannst du auch mit einem leeren Skript beginnen sowie eigene Skripte bearbeiten, duplizieren und löschen. **Vorlage laden** setzt den Skriptausdruck im Editor auf eines der sechs mitgelieferten Beispiele und wählt die passenden Testdaten. Der Editor zeigt die konkreten Werte für Film, Film mit Edition, Serie oder eine vorhandene aktuelle Aufnahme. **Sprachhilfe mit Beispielen** erklärt kurze Ausdrücke. Eine geänderte Testeingabe kannst du jederzeit erneut testen.

Eigene Skripte stehen nach dem Neustart in allen drei Dialogen bereit. CAN speichert sie unter `%LOCALAPPDATA%\Cut Assistant Next\Settings\naming-scripts.json`. Die klassische Maske hat weiterhin ihre eigene Einstellungsdatei. Ist die Skriptdatei beschädigt oder stammt sie aus einer unbekannten Dateiversion, erscheint eine Meldung im Katalog. Die Beispiele bleiben verfügbar und die vorhandene Skriptdatei bleibt erhalten.

Namensmaske und Skripteditor merken sich Größe, Position und Maximierung getrennt. Im Editor lässt sich der waagerechte Trenner unter dem Skriptausdruck verschieben. Diese Aufteilung bleibt beim Schließen erhalten. Die Sprachhilfe nutzt die verfügbare Höhe und scrollt bei Bedarf. Ein bestätigter Namensvorschlag steht derselben Aufnahme in allen drei Dialogen zur Verfügung. Der Batch-Auftrag behält seinen bereits bestätigten Ausgabepfad.

## Sprachversion 1

Ein Skript besteht aus einem Ausdruck. Literale stehen in doppelten Anführungszeichen. Innerhalb eines Literals sind `\\` für einen Rückstrich und `\"` für ein Anführungszeichen zulässig. Eine Zeile oder ein Teil einer Zeile ab `#` außerhalb von Anführungszeichen ist ein Kommentar. Groß- und Kleinschreibung sind bei Funktionen und Feldnamen relevant. `+` verbindet Texte. Felder mit fehlenden Daten ergeben einen leeren Text.

| Feld | Verfügbare Daten |
| --- | --- |
| `OriginalName` | Ursprünglicher Aufnahmename einschließlich Dateiendung, ohne Ordnerpfad. |
| `Name`, `Series`, `Season`, `Episode`, `EpisodeTitle` | Benennungsdaten aus dem Dialog und der Aufnahme. Eingetragene Serienangaben haben Vorrang. Bei OTR-Namen mit eindeutigem Seriennummernblock wie `_S02E07_` oder `_02x07_` können fehlende Angaben ergänzt werden. Bei einem unverändert übernommenen Aufnahmenamen kann der letzte doppelte Unterstrich vor dem Nummernblock den Folgentitel abtrennen. |
| `ReleaseYear`, `Year`, `Edition` | Explizite Zusätze im Namen, etwa `Blade Runner (1982) - Final Cut`. |
| `AirDate`, `AirTime`, `Sender` | Ausstrahlungsangaben aus dem OTR-Namen, soweit vorhanden. Datum als JJJJ-MM-TT, Uhrzeit als HH:MM. |

Alle Funktionsbeispiele in dieser Tabelle verwenden die Serie NCIS Sydney, Staffel 2, Folge 7, Folgentitel Breathless, mit Ausstrahlungsdatum 2026-11-03. Die Ergebnisse sind vor dem Anfügen der Dateiendung angegeben. `contains` und `equals` liefern Wahrheitswerte für Bedingungen. Groß- und Kleinschreibung sind bei Vergleichen relevant.

| Funktion und Parameter | Bedeutung | Beispielausdruck | Ergebnis |
| --- | --- | --- | --- |
| `text(Wert)` | Stellt den Wert als Text dar. | `text(Season)` | `2` |
| `trim(Text)` | Entfernt Rand-Leerraum. | `trim(" NCIS ")` | `NCIS` |
| `upper(Text)` | Schreibt den Text in Großbuchstaben. | `upper("Sydney")` | `SYDNEY` |
| `lower(Text)` | Schreibt den Text in Kleinbuchstaben. | `lower("NCIS")` | `ncis` |
| `pad(Zahl, Breite)` | Stellt bei Bedarf Nullen voran. Die Breite ist auf 32 begrenzt. | `pad(Episode, 3)` | `007` |
| `pad2(Zahl)` | Stellt bei Bedarf eine führende Null voran. | `pad2(Episode)` | `07` |
| `contains(Text, Suche)` | Prüft, ob der Text die exakte Zeichenfolge enthält. | `if(contains(Series, "Sydney"), "Australien", "Andere")` | `Australien` |
| `equals(A, B)` | Vergleicht beide Werte exakt. | `if(equals(Episode, "7"), "Folge 7", "Andere")` | `Folge 7` |
| `if(Bedingung, Dann, Sonst)` | Wertet den passenden Zweig für einen Wahrheitswert aus. | `if(true, "Ja", "Nein")` | `Ja` |
| `ifPresent(Wert, Dann, Sonst)` | Wählt den ersten Zweig, wenn der Wert vorhanden ist. Leerraum gilt als fehlend. | `ifPresent(Edition, Edition, "Standardausgabe")` | `Standardausgabe` |
| `coalesce(A, B, …)` | Liefert den ersten vorhandenen Wert. | `coalesce(Edition, Name)` | `NCIS Sydney` |
| `join(Trenner, A, B, …)` | Verbindet vorhandene Werte mit dem Trennzeichen. | `join(" - ", Series, Edition, EpisodeTitle)` | `NCIS Sydney - Breathless` |
| `replace(Text, Suche, Ersatz)` | Ersetzt die exakte Zeichenfolge. | `replace("NCIS_Sydney", "_", " ")` | `NCIS Sydney` |
| `substring(Text, Start, Länge)` | Liest ab Index 0 eine Anzahl UTF-16-Codeeinheiten. | `substring(Series, 0, 4)` | `NCIS` |
| `date(Muster)` | Formatiert das Ausstrahlungsdatum. Verfügbar sind d, M, y und einfache Trenner. | `date("dd.MM.yyyy")` | `03.11.2026` |
| `regexReplace(Text, Muster, Ersatz)` | Ersetzt Muster mit begrenztem regulärem Ausdruck. Fanggruppen lassen sich im Ersatz als $1 verwenden. | `regexReplace("NCIS__Sydney", "_+", " ")` | `NCIS Sydney` |

## Vollständige Film- und Serienbeispiele

Für die Wetterfee-Beispiele dient der Titel **Wetterfee sucht Weihnachtswunder** mit Erscheinungsjahr 2024 und Ausstrahlung am 17.11.2026. Das Edition-Beispiel verwendet **Blade Runner (1982) – Final Cut**. Für die Serienbeispiele im Editor **Serie – NCIS Sydney** auswählen.

### Filmtitel

```text
Name
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `Wetterfee sucht Weihnachtswunder.mp4`.

### Film mit Jahr

```text
join(" ", Name, ifPresent(ReleaseYear, "(" + ReleaseYear + ")", ""))
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `Wetterfee sucht Weihnachtswunder (2024).mp4`.

### Film mit Datum

```text
join(" ", Name, ifPresent(AirDate, "[" + date("dd.MM.yyyy") + "]", ""))
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `Wetterfee sucht Weihnachtswunder [17.11.2026].mp4`.

### Film mit Edition

```text
join(" - ", join(" ", Name, ifPresent(ReleaseYear, "(" + ReleaseYear + ")", "")), Edition)
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `Blade Runner (1982) - Final Cut.mp4`.

### Serie mit Nummer

```text
join(" ", coalesce(Series, Name),
  ifPresent(Season, ifPresent(Episode, "S" + pad2(Season) + "E" + pad2(Episode), ""), ""))
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `NCIS Sydney S02E07.mp4`.

### Serie mit Folgentitel

```text
join(" - ", join(" ", coalesce(Series, Name),
  ifPresent(Season, ifPresent(Episode, "S" + pad2(Season) + "E" + pad2(Episode), ""), "")), EpisodeTitle)
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `NCIS Sydney S02E07 - Breathless.mp4`.

### Serie mit alternativer Nummerierung

```text
join(" - ", join(" ", coalesce(Series, Name),
  ifPresent(Season, ifPresent(Episode, pad2(Season) + "x" + pad2(Episode), ""), "")), EpisodeTitle)
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `NCIS Sydney 02x07 - Breathless.mp4`.

### Eigene Serie mit Unterstrich

```text
join(" _ ", join(" ", coalesce(Series, Name),
  ifPresent(Season, ifPresent(Episode, "S" + pad2(Season) + "E" + pad2(Episode), ""), "")), EpisodeTitle)
```

Ergebnis in der Schnittvorschau mit den passenden Testdaten: `NCIS Sydney S02E07 _ Breathless.mp4`.

Im letzten Beispiel wurde gegenüber Serie 2 nur der Trenner des äußeren `join` von `" - "` zu `" _ "` geändert. Der innere `join` baut aus Name und Nummer den ersten Teil. Ein fehlender Folgentitel führt zu keinem abschließenden Trenner.

Ein Skript darf bis zu 8 KiB UTF‑8, 256 Ausdrucksknoten und 24 geschachtelte Ebenen belegen. Einzelne Texte sind auf 4.096 UTF‑16-Codeeinheiten begrenzt. Reguläre Ausdrücke nutzen den nicht rückverfolgenden Modus mit Zeitgrenze, höchstens 256 Zeichen für Muster und Ersatz und höchstens 512 Treffern. Skripte können ausschließlich die freigegebenen Benennungsdaten und Funktionen verwenden. Schleifen, Rekursion, externe Programmausführung und Zugriffe auf Dateien, Netzwerk oder Prozesse stehen in der Sprache nicht zur Verfügung. Für den Zielnamen gelten weiterhin die Windows-Dateinamenregeln.
