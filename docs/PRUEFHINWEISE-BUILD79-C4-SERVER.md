# CAN 2.0 – Build 79 – Letzte C4-Nachkorrektur: eigene Server-Cutlists

Stand: 31.12.2026. Branch: `can/build79-cluster-a-batch`. Ausgangscommit: `0af0b84d00a00472c1f9bf16e700c1c5b5fcd63a`.

## Persönlicher Praxisbefund

Der Anwender hat die lokale C4-Bearbeitung mit Schnittkorrektur, Metadatenerhalt und erneutem Realfilmschnitt („Liftoff – Mit dir zum Mars“) erfolgreich persönlich geprüft. Bei derselben Aufnahme zeigte die eigene, ursprünglich mit CAN hochgeladene Server-Cutlist dagegen „Cutlist erzeugen“. Kein Qualitätswechsel, keine Bildratenumrechnung. Das ist der einzige für diese Nachkorrektur beauftragte C4-Punkt. Die erneute persönliche Server-Prüfung wurde am 31.12.2026 erfolgreich abgeschlossen (siehe Abnahme unten).

## Technische Ursache

Losgelöst von der privaten Kontohistorie wurden die beiden tatsächlichen Liftoff-Dateien lesend verglichen: lokale Originalfassung im konfigurierten Cutlist-Verzeichnis und manuell von cutlist.at heruntergeladene Fassung. Beide nennen dieselbe Aufnahme (888.358.356 Bytes, 25 fps), dieselben fünf Behaltebereiche, denselben Autor und dieselben redaktionellen Angaben. Der Server entfernte `IntendedCutApplicationOptions=--copy-audio-packets`, ordnete Felder anders an und ergänzte einen Meta-Abschnitt (ID 2084830, Generierungsdaten). Die bisherige kanonische Dokumentidentität ist dadurch verschieden; die fachliche Veröffentlichungsidentität ist gleich.

| Nachweis | SHA-256 |
| --- | --- |
| Kanonischer Dokument-Fingerabdruck lokal | 5C4A8095D648096A363256B53C9C0741F167BDF96FA3E6C8AAEFF1DE83694564 |
| Kanonischer Dokument-Fingerabdruck Server | C25928680DF13231557BEAA1441391D2EA514C4DD6196BA2709ED5F2D3B0784B |
| Gemeinsamer Veröffentlichungsfingerabdruck mit synthetischem, nicht persönlichem Kontoschlüssel | FEE6C88F91EFD0508568F3EB6B51B9DCAF934BE3C6271C0D22091446D4E2381F |

Die private tatsächliche CAN-Uploadhistorie war aus der Arbeitsumgebung nicht lesbar; die vorhandenen Nachweise werden daher beim persönlichen Laden durch CAN selbst ausgewertet. Für die automatisierten Prüfungen wurden kontrollierte, temporäre Eigentums- und Uploadnachweise verwendet. Keine privaten Server-Zugangsdaten oder Originaldateien verändert.

## Korrektur

- Bei exakt derselben Aufnahme (vollständiger Name und Größe, keine Umrechnung/alternative Aufnahme) wird neben dem bisherigen identischen Dokumentnachweis die vorhandene lokale, konkret als eigen belegte Originalfassung gesucht. Die eigene Originalfassung und ein nachgewiesener Upload derselben fachlichen Fassung müssen zusammenpassen. Nur übereinstimmende Schnittintervalle, Autor, Aufnahmezuordnung und fachliche Metadaten genügen im Zusammenhang mit den beiden Nachweisen; Autorname, bloßer Bereichsnachweis oder Uploadnachweis ohne Eigentum reichen ausdrücklich nicht.
- Die älteren Nachweise werden nur nach eindeutiger Zuordnung übernommen. Herkunftsschlüssel der fremden Vorlage bleiben erhalten, unveränderte fremde Vorlagen bleiben geschützt. Bei fehlendem oder widersprüchlichem Nachweis bleibt „Cutlist erzeugen“ bestehen. Bei alten Serverfassungen ohne geeignete eigene lokale Kopie kann die Zuordnung mangels Alt-Nachweis weiterhin offen bleiben.
- Nach bestätigtem Upload bzw. nach identifizierter eigener Serverfassung wird zusätzlich ein Konten-, Server-ID-, Autor- und Versions-bezogener Eigentumsnachweis gespeichert. Die neue Historienmarkierung enthält keine lesbare persönliche Server-URL und keine Zugangsdaten. Die vorhandene Upload-/Bewertungshistorie und Sitzungszähler werden nicht als neue Uploadaktion aktualisiert.
- Die nachweislich eigene Serverfassung bleibt auch nach Schnittkorrekturen bearbeitbar; vorhandene Metadaten bleiben erhalten. Ist am Ziel die bekannte eigene äquivalente Originalfassung vorhanden, werden deren technische Angaben und zusätzliche Metadaten beibehalten; eine fremde oder unabhängig geänderte Datei wird nicht ersetzt. Bestehende Überschreibentscheidung bei Schnittkorrekturen, Abbrechen und Quellidentitätsprüfung bleiben unverändert.
- Keine automatische Veröffentlichung, kein Server-Update/Löschen, keine Änderung an den Schnittmotoren oder am persönlichen Freigabeverfahren.

## Technische Nachweise

Gezielte Release-Testserie 153/153 bestanden, 0 Fehler, 0 übersprungen; Release-Build 0 Fehler, 0 Warnungen. Enthalten: nachgebildete Servernormalisierung, WPF-Beschriftung nach dem Laden und nach Grenzänderung, Persistenz, Herkunft, fremder Autor, anderer Account/Server-ID, geänderte Aufnahme oder Version, ungenügende Nachweise, sichere lokale Speicherung und bestehende Cutlist-/Upload-/Bewertungstests. Der erste Lauf (150/153) legte zwei unzulässige Test-Server-URLs und die Behandlung einer unlesbaren belegten Zieldatei offen; nach Korrektur der Testdaten und konsistenter Fehlerbehandlung vollständig grün. TRX- und Release-Build-Protokolle befinden sich im Paketordner `Nachweise`.

Vorheriger Stand: 856/856 gezielte Tests; keine erneute vollständige Release-Regression im Rahmen der eng begrenzten Nachkorrektur. Die persönliche lokale Abnahme bleibt bestehen.

## Persönliche Nachprüfung – nur noch der konkrete Serverfall

1. Neue Portable-EXE starten, Originalaufnahme „Liftoff – Mit dir zum Mars“ laden. Die ursprünglich hochgeladene lokale Cutlist im eingestellten eigenen Cutlist-Verzeichnis belassen.
2. Dieselbe eigene Server-Cutlist (ID 2084830) aus der **Serverliste** laden. Erwartung: „Cutlist bearbeiten“.
3. Schnittgrenze vorübergehend korrigieren, „Cutlist bearbeiten“ öffnen. Vorhandene Angaben müssen korrekt vorbelegt sein. Abbrechen; keine Cutlist-Datei wird geändert. Kein erneuter Upload oder Realfilmschnitt für diese Nachprüfung erforderlich.

Prüffassung: `artifacts/prueffassung-2.0.0-build79-c4-server/Portable/CutAssistantNext.App.exe` (2.0.0.79). Keine Installation, kein Merge nach main, kein Push, keine Veröffentlichung. Build 77 unverändert.

## Persönliche Abnahme – 31.12.2026

Funktionscommit: `936933957592e673f1fa99f40e95255f0f10f8be`.

Der Anwender bestätigte alle vier zuletzt vorgelegten persönlichen Prüfungen ausdrücklich: „alles prima, check“.

- Originalaufnahme „Liftoff – Mit dir zum Mars“ geladen: bestanden.
- Eigene Cutlist aus der Serverliste geladen: bestanden.
- Beschriftung „Cutlist bearbeiten“: bestanden.
- Schnittpunkt verändert; Beschriftung und vorhandene Metadaten bleiben erhalten: bestanden.

Persönliche Abnahme 4/4 bestanden. C4 ist im dokumentierten Umfang vollständig abgeschlossen. Ein erneuter Server-Upload, erneuter Schnitt und eine bytegenaue Prüfung aller Metadaten wurden in dieser Nachprüfung nicht verlangt und sind nicht als zusätzlich persönlich bestanden dokumentiert. Die vorherige lokale Realfilmabnahme und 153/153 gezielten Tests bleiben gültig. Vollständige Release-Regression, finale Paketierung und persönliche Setup-Abnahme bleiben offen.

Nur Dokumentationsnachtrag. Keine neue Kompilierung, keine Änderung der abgenommenen Portable-Prüffassung, keine Installation, kein Merge nach main und keine Veröffentlichung.
