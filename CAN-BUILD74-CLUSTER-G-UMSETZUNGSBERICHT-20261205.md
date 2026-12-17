# Cut Assistant Next 2.0.0.74 · Cluster G

**Persönliche Entwicklungsfreigabe 05.12.2026 · Technische Abschlussprüfung 06.12.2026**

## Persönliche Freigabe und Auftrag

Die persönliche Machbarkeitsprüfung umfasste 14 von 14 bestandene Prüfpunkte an den vier Vollfilmschnitten. Bei *Geister der Weihnacht* wurde wiederholt zwischen AAC und E-AC-3 gewechselt. Diese Freigabe betrifft die Entwicklung und die nachfolgende persönliche Prüfung der regulären CAN-Integration. Die technischen Ausgangswerte stehen im [Machbarkeitsbericht](CAN-BUILD74-CLUSTER-G-MACHBARKEITSBERICHT-20261205.md).

| Schnittverfahren | Video | Audio |
| --- | --- | --- |
| MP4Box | Schnell, keyframeorientiert | Vorhandene Tonpakete übernehmen |
| otr-can Light | Framegenau | Vorhandene Tonpakete aller Spuren übernehmen |
| otr-can | Framegenau | Bisherige vollständige, kontrollierte Audioverarbeitung |

## Umsetzung

otr-can Light ist ein expliziter Modus der mitgelieferten otr-can-Binärdatei. `cut-can --copy-audio-packets` ruft den gemeinsamen framegenauen Videopfad mit derselben Prüfung der Videoausgabe auf. Anschließend wählt der neue Paketpfad die Audioeinträge anhand ihres Präsentationszeitpunkts in den halboffenen Behalteintervallen aus. Die Zielzeit eines Pakets ergibt sich aus der Summe der zuvor übernommenen Videobereiche und aus seinem Abstand zum Beginn des Quellintervalls. Die Verschiebung wird pro Bereich auf der jeweiligen Paketzeitbasis berechnet. Dadurch hängt der Beginn eines Abschnitts nicht von Rundungen am Ende des vorigen Audioabschnitts ab.

FFmpeg filtert und multiplexiert die komprimierten Pakete per Streamcopy. Der Filterplan wird aus einer Arbeitsdatei gelesen, damit zahlreiche Bereiche die Windows-Kommandozeile des Multiplexers nicht überfüllen. `noise` entfernt ausgewählte Pakete mit `amount=0` und `setts` setzt deren Ausgabestempel. Der Paketpfad setzt keine Audioreparatur, PCM-Zwischenstufe oder Audiokodierung ein. [FFmpeg-Kommandooptionen](https://ffmpeg.org/ffmpeg.html#Description) · [FFmpeg-Bitstreamfilter](https://ffmpeg.org/ffmpeg-bitstream-filters.html)

Das Ergebnis wird vor der Veröffentlichung geprüft. Die Ausgabe behält Videoanzahl, Videotimestamps, Videonutzdaten und Videodecoderkonfiguration des verifizierten Videoschnitts. Bei den Audiopaketen werden Anzahl, Reihenfolge, Zeitposition und SHA-256 der Nutzdaten je Spur geprüft. Audio-PTS und DTS müssen nach der Umrechnung bis auf die Auflösung der beteiligten Zeitbasen zur Schnittzeitachse passen. Das ist eine Kontrolle der Containerzeitbasis. Quellenlücken bleiben erhalten. Die Spurprüfung vergleicht unter anderem Typ, Profil, Kanalbelegung, Abtastrate, Sprache und Spurdisposition. Der bestehende Arbeitsordner, FFMS2, Prozessabbruch und atomare Dateiveröffentlichung gelten auch im Light-Modus.

Der Basismotor 0.1.7 einschließlich der bestehenden Audiofunktionen wird aus seinem Basisquellarchiv gebaut. Die kleinen Integrationspunkte und das zusätzliche Rust-Modul liegen unter `tools/otr-can`. `New-CanOtrEngine.ps1` fügt sie nachvollziehbar in eine temporäre Kopie des Basisquellarchivs ein. Dadurch existiert für Bildschnitt, CLI und reguläre Tonverarbeitung weiterhin eine gemeinsame Motorbasis.

## CAN-Integration

Die drei Schaltflächen stehen im Hauptfenster in der Standard- und in den Power-User-Ansichten zur Verfügung. Derselbe Ausgangsdialog führt in den Einzel- oder Batchschnitt. Die bestehende Auftragsstruktur hält den ausgewählten Motor fest. Motornamen erscheinen im Schnittdialog, in Batch-CAN und im Schnittprotokoll. Erfolgreiche Light-Schnitte behalten die Schnittprüfstellen und den Hinweis zum Ton im Kontrollplayer und beim erneuten Öffnen der Schnittprüfung. Beim Speichern einer Cutlist wird das ausgewählte Verfahren als Schnittanwendung angeboten. Das Cutlist-Metadatum übernimmt für Light einen eigenen Namen und den Modusparameter. Der bestehende Korrekturablauf führt zum Hauptfenster und zur erneuten bewussten Motorwahl.

Die Standardansicht zeigt die drei Motoren in einer horizontalen Gruppe. Power-User 1 und 2 zeigen sie untereinander über die ganze Breite. Überall gilt die Reihenfolge **MP4Box → otr-can Light → otr-can** mit denselben Kurzbeschreibungen. In den Power-User-Ansichten erhält die Schnittliste den verbleibenden Platz und scrollt bei zusätzlichen Zeilen innerhalb der Liste. Die persönliche Layoutabnahme am 06.12.2026 ist abgeschlossen.

Die bestehende Keyframe-Prüfung empfiehlt MP4Box bei geeigneten Grenzen. Liegen Grenzen zwischen Keyframes, werden die technisch verfügbaren und geeigneten framegenauen Verfahren gleichrangig angeboten. Die Empfehlung wählt keinen Motor vor. Alle verfügbaren Motoren bleiben bewusst auswählbar.

Das bisherige Standardverhalten bleibt maßgeblich. Eine reguläre otr-can-Audiomeldung startet keinen Light-Schnitt. Die bestehenden Audio-Entscheidungsdialoge gelten für den regulären Pfad. Bei Light informiert ein kurzer Hinweis über mögliche hörbare Übergänge.

## Grenzen und persönliche Prüfung

Light übernimmt die Videoanforderungen der gemeinsamen Motorbasis. Der native Pfad verarbeitet den unterstützten H.264-/AVC-Zeitaufbau mit konstanten 25 oder 50 fps und einem Videozeitursprung bei null. Audio darf zeitversetzt beginnen. Wenn bei einem extrem kurzen Gesamtschnitt für eine vorhandene Spur kein Paket im Behalteintervall liegt, meldet der Motor den Paketverlust und veröffentlicht keine Datei. Ein einzelner kurzer Bereich darf paketbedingt ohne neues Audiopaket bleiben, solange die Spur in der Gesamtausgabe vorhanden ist.

Der Pakettest bezieht sich auf die komprimierten Nutzdaten. Der MP4-Multiplexer darf die Codec-Konfigurationsbeschreibung des Containers neu schreiben. Die persönlichen Filmschnitte und Workflow-Prüfungen sind abgeschlossen und unten dokumentiert.

## Persönliche Praxistests

**Laborprototyp am 05.12.2026 · 14 von 14 Prüfpunkten bestanden.** Getestet wurden *Katie Fforde – Geschenkte Jahre* mit bekannter 40-ms-Audiolücke, *NCIS: Sydney – Breathless* mit 512 fehlenden Samples, *Wild Card* mit zwei AAC-Spuren und *Geister der Weihnacht* mit AAC und E-AC-3. Bild, Ton, Schnittübergänge und Synchronität am Filmende wurden erfolgreich geprüft. In *Geister der Weihnacht* wurde zusätzlich mehrfach erfolgreich zwischen beiden Tonspuren gewechselt.

**Reguläre CAN-Integration am 06.12.2026 · persönlich bestanden.**

| Originalaufnahme | Persönlich geprüfte Motoren | Ergebnis |
| --- | --- | --- |
| Rebellion der Magier, alte HQ-AVI mit MP3 | otr-can Light und otr-can | Bild, Ton und Schnittübergänge einwandfrei |
| Unwrapping Christmas – Zwei Weihnachtsdates für Lily | MP4Box, otr-can Light und otr-can | Bild, Ton und Schnittübergänge bei allen drei Verfahren einwandfrei |
| NCIS: Sydney – Breathless | otr-can Light | Bild, Ton und Schnittübergänge einwandfrei |

Die persönlichen Filmschnitte sind abgeschlossen. Der gesicherte Auszug aus dem CAN-Anwendungsprotokoll dokumentiert alle sechs im Kontrollplayer geöffneten Ausgaben und die vier erfolgreichen MP4Box-Teilbereiche samt Zusammenfügen bei *Unwrapping Christmas*. Die technischen Motorprotokolle der separaten Integrationsläufe stehen im selben QA-Ordner. Die erste Abnahme umfasste 26 von 26 Prüfpunkten (Machbarkeit 14/14, Layout und Motorempfehlung 8/8, Workflow 4/4). Die persönliche Gesamtabnahme einschließlich der Nachprüfung ist mit **32 von 32** abgeschlossen. [Abschlussbericht](CAN-BUILD74-CLUSTER-G-ABSCHLUSSBERICHT-20261206.md) [CAN-Protokollauszug vom 06.12.2026](artifacts/review-build74-cluster-g/qa/Integration-Build74/Persoenlicher-Praxistest-20261206.log)

| Ergänzende persönliche Prüfung am 06.12.2026 | Ergebnis |
| --- | --- |
| Gemischter Batchbetrieb | Alle drei Schnittmotoren erfolgreich verarbeitet |
| Weihnachten in Wien | Cutlist überarbeitet und Korrekturschnitt mit otr-can Light erfolgreich |
| Erneute Schnittprüfung | Ausgabe von otr-can Light erfolgreich erneut geprüft |
| Geister der Weihnacht | Regulärer CAN-Filmschnitt mit otr-can Light und Wechsel zwischen AAC und E-AC-3 erfolgreich |
| Die Tribute von Panem | Neun Schnittlisteneinträge, internes Scrollen und gleichberechtigte Empfehlung von otr-can Light und otr-can bestätigt |

## Technische Nachweise

| Original und vollständiger Schnittplan | Videobilder Soll/Ist | Prüfstellen am Abschnittsanfang und -ende | Bytegleich bestätigte Tonpakete |
| --- | ---: | ---: | --- |
| Katie Fforde – Geschenkte Jahre, Cutlist 2082869 | 132.237 / 132.237 | 10 / 10 | 247.944 AAC |
| NCIS: Sydney – Breathless | 60.198 / 60.198 | 6 / 6 | 112.871 AAC |
| Wild Card | 123.445 / 123.445 | 10 / 10 | 231.460 AAC je Spur |
| Geister der Weihnacht | 122.057 / 122.057 | 10 / 10 | 228.858 AAC und 152.572 E-AC-3 |

Alle vier Dateien aus dem regulären Light-Motor ließen sich vollständig dekodieren. Für die Schnittkanten wurde das jeweilige Ausgabebild gegen das erwartete Quellbild und dessen Nachbarbilder verglichen. An allen 36 Prüfstellen hatte das erwartete Bild die geringste Distanz oder teilte sich das Minimum. Die beiden bekannten Audiofehlerstellen bei Katie Fforde und NCIS waren Teil der jeweiligen Ausgabe. Die vorhandenen Quellenfehler blieben ohne Reparatureingriff erhalten.

Ein zusätzlicher nativer Test verwendete 64 Ein-Frame-Bereiche bei 50 fps. Die MP4 enthält exakt 64 Videobilder bei einer Videozeitbasis von 1/12800, dazu 56 unveränderte AAC-Pakete bei 44,1 kHz und 39 unveränderte Pakete einer zeitversetzt startenden E-AC-3-Spur bei 48 kHz. Die vollständige Dekodierung war erfolgreich. Weitere Motortests prüfen die Auswahlgrenzen, die Umrechnung unterschiedlicher Audiozeitbasen, das Erkennen geänderter oder verlorener Pakete und die Filterplandatei mit vielen Intervallen.

| Automatisierter Testbereich | Bestanden | Fehlgeschlagen | Übersprungen |
| --- | ---: | ---: | ---: |
| Nativer Motor einschließlich CLI und bisheriger Audiofunktionen | 83 | 0 | 0 |
| CAN Core | 221 | 0 | 0 |
| CAN Cutlists | 80 | 0 | 0 |
| CAN App, vollständiger Wiederholungslauf nach Anpassung der Layoutprüfungen | 1.789 | 4 | 0 |
| CAN Media, vollständiger Lauf | 412 | 3 | 2 |
| Nativer MP4Box-Regressionstest mit expliziten lokalen Toolpfaden | 6 | 0 | 0 |

Die sieben Fehler entsprechen den bekannten Cluster-F-Umgebungsbefunden. Vier NTFS-Tests beobachten die erwartete Zugriffsbeschränkung in dieser Umgebung nicht. Drei Prozessprüfungen erreichen ihr Zeitlimit. Die native MP4Box-Matrix wurde anschließend ausdrücklich aktiviert, da sie im allgemeinen Testlauf ohne ihre Umgebungsvariablen übersprungen wird. [Cluster-F-Umsetzungsbericht](CAN-BUILD74-CLUSTER-F-UMSETZUNGSBERICHT-20261205.md)

Die separate Workflow-Prüfung verwendete den mit der Prüffassung ausgelieferten Motor und die CAN-Schnittdienste mit einer synthetischen Datei mit zwei AAC-Spuren. Der Light-Einzelschnitt lieferte beide Spuren und den erwarteten Hinweis für die Schnittprüfung. Ein Batch mit MP4Box, Light und regulärem otr-can endete mit drei erfolgreichen Aufträgen. Im Fehlerlauf fehlte die Quelle des ersten Auftrags. Der Folgeauftrag lief erfolgreich weiter. Ein zusätzlicher Abbruch während der nativen Light-Verarbeitung hinterließ keine Zieldatei. Insgesamt entstanden fünf geprüfte Ausgaben. Die Prüfroutine bestätigte die unveränderte Quelle und bereinigte ihre Auftragsordner. Der Workflow-Build endete mit 0 Warnungen und 0 Fehlern.

Die QA-JSONs und Motorprotokolle der Originalfälle, die 50-fps-Nachweise und die .NET-Testprotokolle liegen unter `artifacts/review-build74-cluster-g/qa/Integration-Build74`. Die Originalaufnahmen und die vier zuvor persönlich geprüften Filme verbleiben in ihren bisherigen Ordnern.

## Abschlusskorrekturen am 06.12.2026

Die aktualisierte Prüffassung und die Ergebnisse des vollständigen Release-Builds, des NuGet-Audits und aller Regressionstests stehen im [QA- und Dokumentationsabgleich](CAN-BUILD74-CLUSTER-G-QA-DOKUMENTATIONSABGLEICH-20261206.md).

Power-User 2 behält beim Kompaktieren der Motorschaltflächen die vertikalen Abstände von Power-User 1. CAN zeigt die bereits erkannten Tonspuren in der Motorempfehlung in einer eigenen Zeile.

Beim Audioabbruch des regulären otr-can erscheint Light als weitere ausdrückliche Wahl, wenn CAN eine unterstützte MP4-Schnittquelle mit H.264 und kopierbaren Audiocodecs sowie die benötigten Werkzeuge und den Light-Modus erkennt. Der neue Schnitt verwendet unveränderte Behaltebereiche. Im Einzelbetrieb startet er nach der Wahl. Batch-CAN übernimmt die Auswahl für den nächsten Start über dieselbe Wiederholungslogik wie bei den übrigen Audioentscheidungen. Die bestehende Freigabe und Ausgabeprüfung gelten weiter. Light kopiert vorhandene Tonpakete, einschließlich vorhandener Unregelmäßigkeiten. MP4Box und die vorhandenen experimentellen Tonentscheidungen bleiben verfügbar, wenn ihre Voraussetzungen passen.

Light verwendete bereits null PCM-Bytes in der Speicherplatzschätzung. Der Hinweis nennt jetzt die Tonpaketkopie. Arbeits- und Zielbedarf bleiben bytegleich zur bisherigen Light-Schätzung.

## E-AC-3 in der Motorempfehlung

Beim persönlichen Kontrolltest mit *Geister der Weihnacht* enthielt die Aufnahme AAC und E-AC-3. Die gemeinsame Codec-Prüfung wies E-AC-3 vor dem Vergleich der Schnittgrenzen mit den Keyframes zurück. Build 74 wertet diese bereits erkannten Tonspuren jetzt aus. Bei geeigneten Keyframe-Grenzen bleibt MP4Box die Empfehlung. Bei abweichenden Grenzen erscheint der verfügbare Light-Modus unabhängig von der E-AC-3-Freigabe des regulären otr-can. Das reguläre Verfahren erscheint gleichberechtigt, wenn die Werkzeugabfrage E-AC-3-Unterstützung meldet. Der Hinweis auf eine mögliche Entscheidung zur Tonverarbeitung bleibt sichtbar. Die tatsächliche Paketgrenzenprüfung erfolgt beim Schnitt. [Gezielte Regression](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-EAC3-Empfehlung.trx)

## Nachprüfung von Motorempfehlung und Oberfläche am 06.12.2026

112 von 112 gezielten automatisierten Tests bestanden. Darin enthalten sind sieben gerenderte WPF-Fenstergrößen von 760 × 640 bis 1680 × 1050 logischen Pixeln. Geprüft wurden Reihenfolge, einzeilige Beschriftungen, gleiche Schaltflächenmaße, die Grenzen des sichtbaren Bereichs sowie mindestens sieben sichtbare Listeneinträge und internes Scrollen bei 32 Schnittbereichen in den Power-User-Ansichten. Diese Größen decken unterschiedliche verfügbare logische Bildschirmflächen ab. Die angegebenen Größen sind automatisierte WPF-Prüfungen. Die persönliche Layoutabnahme ist separat mit 8/8 dokumentiert. [Automatisiertes Testprotokoll](artifacts/review-build74-cluster-g/qa/Integration-Build74/net-tests/Cluster-G-Empfehlung-Layout.trx)

Die Empfehlungsprüfung umfasst passende Keyframes, abweichende Grenzen mit beiden framegenauen Alternativen, jeweils nur eine verfügbare Alternative sowie fehlende Keyframe-Daten. Die neutrale Danksagung steht in den Credits, im Projekt-README, in der Nutzeranleitung und in den aktuellen Begleittexten der Prüffassung. Die Motorbinärdatei und das historische Quellarchiv wurden anhand der vorhandenen SHA-256-Nachweise geprüft.

## Laufzeitvergleich

Für die Messungen kamen je Paar dieselbe Originaldatei, dieselbe vollständige Cutlist, dieselben lokalen Werkzeuge und dieselbe Motorbinärdatei zum Einsatz. Gemessen wurde der Motorlauf einschließlich Ausgabevalidierung. Indexierung und nachgelagerte vollständige Dekodierprüfung wurden separat erfasst. Die Werte sind Einzelläufe auf demselben Rechner. Dateicache und Hintergrundlast wurden nicht kontrolliert.

| Vollfilmschnitt | otr-can regulär | otr-can Light | Videobilder je Ausgabe |
| --- | ---: | ---: | ---: |
| Wild Card, zwei AAC-Spuren | 224,58 s | 58,68 s | 123.445 |
| NCIS: Sydney – Shucked, AAC | 71,42 s | 17,02 s | 61.477 |

Bei *Wild Card* dauerte die Indexierung 2,22 s im regulären Lauf und 2,07 s im Light-Lauf. Bei *Shucked* waren es 0,69 s und 0,89 s. Alle vier Ausgaben ließen sich nach dem Schnitt vollständig dekodieren. Die Einsparung in diesen Messungen lag bei rund 166 s beziehungsweise 54 s Motorzeit.

## Prüffassung und Wiederholbarkeit

Der persönliche Abschluss einschließlich der 32 Prüfpunkte, der letzten kosmetischen Anpassung und der Windows-11-Gegenprüfung ist im [Abschlussbericht vom 06.12.2026](CAN-BUILD74-CLUSTER-G-ABSCHLUSSBERICHT-20261206.md) dokumentiert.

Die aktualisierte Prüffassung 2.0.0.74 wurde am 06.12.2026 in den bestehenden Cluster-G-Prüfordner übernommen. Alle 25 Dateien des Publish-Ausgabeverzeichnisses wurden per SHA-256 verglichen. Aktualisiert wurden die Anwendungs-DLL und ihre Debugsymbole.

Startdatei `artifacts/review-build74-cluster-g/CutAssistantNext.App.exe`, Dateiversion **2.0.0.74**. Der Ordner enthält die CAN-Programmbibliotheken, libmpv, Spotlight-CAN, den gemeinsamen otr-can-Motor, dessen zugehöriges Quellarchiv und die Komponentenhinweise. Die bisher eingerichteten Werkzeuge und Benutzereinstellungen werden weiterverwendet. Unter Windows x64 gelten die bisherigen Voraussetzungen für .NET 10 Desktop Runtime und das Microsoft Visual C++ v14 Redistributable.

Der Release-Compile für die Prüffassung verwendet `CanBuildNumber=74`. Der Motornachweis `tools/otr-can/ENGINE-PROVENANCE.json` innerhalb der Prüffassung ordnet die SHA-256-Werte von Binärdatei und Quellarchiv dem Basismotor zu. Beide Hashes wurden in der bereitgestellten Prüffassung bestätigt. `tools/tests/Test-OtrCanLightOriginals.ps1` führt die beschriebenen vollständigen Originalschnittpläne mit dem angegebenen Motor aus. `Test-OtrCanLightFrameEdges.ps1` im bisherigen QA-Ordner kontrolliert die Bildinhalte an den Schnittkanten. Die Originalaufnahmen werden zur Wiederholung von ihrem vorhandenen Speicherort geladen. Laufzeitmessungen und Workflow-Protokolle sind im QA-Ordner gesichert. Der temporäre Integrationsordner wurde anschließend entfernt.
