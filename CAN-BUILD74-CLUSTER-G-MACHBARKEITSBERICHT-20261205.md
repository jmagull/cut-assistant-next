# Cut Assistant Next 2.0 – Cluster G: Machbarkeit von otr-can Light

**Stand 05.12.2026 · Technische Untersuchung für Build 74**

**Ergebnis: machbar und zur weiteren Entwicklung empfohlen.** Der Laborprototyp erzeugte unter anderem aus „Geschenkte Jahre“ eine vollständig decodierbare MP4 mit genau 132.237 Videobildern und 247.944 bytegleich übernommenen AAC-Paketen. Der reguläre Motor reproduzierte in demselben Schnittplan den bekannten 40-ms-Abbruch. Die volle Player-Kompatibilität und ein reproduzierbarer Geschwindigkeitsvorteil bleiben Gegenstand einer separaten Freigabe.

## Ziel und Maßstab

Der vorhandene otr-can-Videopfad soll exakt die gewählten Bilder behalten. AAC und E-AC-3 sollen aus der Originalaufnahme paketweise in die Ausgabe gelangen, mit unverändertem komprimiertem Inhalt und einer an den Videoschnitt angepassten Zeitachse. MP4Box ist der Vergleich für die unkomplizierte Audioübernahme. Paketbedingte Übergänge und bereits vorhandene Tonunregelmäßigkeiten sind zulässig. Die technische Prüfung konzentriert sich auf eine abspielbare Datei, die korrekten Videoframes, intakte Audiopakete und das Ausbleiben verfahrensbedingter kumulativer Verschiebungen.

## G1 – Was wiederverwendbar ist

Untersucht wird der mit der Cluster-F-Prüffassung ausgelieferte Stand `otr-can 0.1.7`, dessen Quellarchiv neben der EXE liegt. Der Ausgangspunkt der Motorfamilie ist [mipi/otr](https://codeberg.org/mipi/otr), Basisversion 0.12.0. `HERKUNFT.md` im Quellpaket dokumentiert den Ursprungscommit `52877fa6a26255a356488d1efad2d2aa059dc23ea`, die Übernahme des FFmpeg-Schnittpfads und die CAN-spezifische CLI. Der Upstream-Tag war beim Abruf nicht zugänglich. Die Funktionsbefunde beziehen sich auf die lokal ausführbare CAN-Version und ihre mitgelieferten Quellen.

| Bereich | Relevanter Quellpfad im Motorarchiv | Verwendung in Light |
|---|---|---|
| Schnittintervalle, Zeit-/Framebezug | `src/cutting/keep.rs`, `src/cutting/interval.rs`, `src/cutting/info.rs` | Dieselben Behalteintervalle und normalisierten Videozeitpunkte für Bild und Ton verwenden. |
| Video, GOP-Grenzen, Smart-Rendering | `src/cutting/video.rs` | Bestehende Planung, Kodierung notwendiger Randbereiche und Paketkopie geeigneter Videobereiche gemeinsam verwenden. |
| AAC-Verarbeitung und E-AC-3-Sonderpfad | `src/cutting/audio.rs`, `src/cutting/audio_eac3.rs` | Der reguläre Motor verarbeitet AAC samplebasiert. Für bestimmte E-AC-3-Schnitte gibt es bereits Paketkopie. Deren Paketprüfung und FFmpeg-Aufrufe sind ein unmittelbarer Wiederverwendungskandidat. |
| Ablauf, Werkzeugaufrufe und Container | `src/cutting/mod.rs`, `src/cutting/ffmpeg.rs` | Gemeinsame Schnittgrundlage beibehalten, im Versuch getrennte Pfade zusammen multiplexen. |

`video.rs` plant mit `plan` Kopier- und Kodierstücke. `is_idr` und `safe_local_seek` prüfen sichere Einstiege für die Kopierstücke. `check_packets` und `verify` kontrollieren den erzeugten Videopfad. `audio.rs` bildet im regulären samplebasierten Pfad die Zeitintervalle auf Samples ab und prüft die decodierte Länge. Der Sonderpfad `audio_eac3.rs` nutzt `boundaries_aligned` und `expected_packets`, prüft Struktur und vollständige Abdeckung und vergleicht nach `copy_aligned` Paketdaten, Zeitstempel und Dauern. Genau diese bereits vorhandene Trennung ist der Ansatzpunkt. Die Voraussetzungen einer samplegenauen oder exakt paketgrenzenidentischen Audiobearbeitung sind bei Light kein generelles Erfolgsziel. Die vorhandenen Prozesse und Prüfschranken der bestehenden Motoren bleiben bestehen.

## G2 – Paketzuordnung und Zeitachse

Die Untersuchung verwendet pro Spur den Präsentationsbeginn eines komprimierten Pakets als Zuordnungsmerkmal. Für jedes halboffene Behalteintervall `[S, E)` werden Pakete mit `S ≤ PTS < E` einmal übernommen. Ein Paket, das vor `S` beginnt, wird nicht angeschnitten. Ein Paket, das vor `E` beginnt und diese Grenze überschreitet, bleibt vollständig. Bei sehr kurzen Intervallen sind daher null Pakete für eine bestimmte Spur möglich. Ob die Spur als Ganzes noch sinnvoll gemuxt werden kann, ist gesondert zu prüfen.

Der Start jedes Ausgabebereichs stammt direkt aus der Summe der zuvor behaltenen Videodauern. Mit `Z` als Videozielzeit für den Bereich lautet die Zuordnung `PTS_neu = Z + (PTS_Quelle − S)`. Derselbe Offset gilt für DTS. Die Verschiebung wird unabhängig je Bereich und Spur in deren Zeitbasis gerundet. Dadurch wird der Paketüberhang des vorherigen Bereichs nicht als zusätzlicher Offset in die Folgebereiche übernommen. Das beweist allein die Zuordnung im Remuxplan. Der MP4-Muxer und die anschließende Wiedergabe können die Zeitachse durch Sample-Dauern, Edit Lists und Decoderverhalten anders abbilden. Für den Nachweis zählen deshalb auch die aus der fertigen MP4 gelesenen Paketzeiten und die Bild- und Tonprüfung.

Der Laboraufbau verwendet eine getrennte Binärdatei aus dem ausgelieferten Quellarchiv. Ihre zusätzliche Verzweigung in `ffmpeg::cut` ruft `video::cut` direkt mit den vorhandenen Prüfungen auf. Die ursprüngliche CLI führt auch für eine reine Videodatei den Audiopfad aus, der eine Tonspur voraussetzt. Der Laborbuild kann direkt aus der Originaldatei lesen und benötigt keine vollständige Video-only-Kopie der Quelle. Als endgültige Audioimplementierung bietet sich ein sequenzieller Paketdurchlauf mit einem Intervallzeiger pro Spur an. Das vermeidet einen FFmpeg-Ausdruck, dessen Länge mit der Zahl der Schnitte wächst. Der Versuch setzt wie der vorhandene E-AC-3-Pfad die Paketfilter `noise` mit `amount=0` und `setts` ein. Die Paket-Hashes müssen bestätigen, dass der Filter im konkreten Werkzeugstand die Nutzdaten erhält. [FFmpeg Bitstream Filters](https://ffmpeg.org/ffmpeg-bitstream-filters.html#noise), [FFmpeg setts](https://ffmpeg.org/ffmpeg-bitstream-filters.html#setts)

Die Prüfregeln unterscheiden technisch unbrauchbare Paketfolgen oder nicht unterstützte Containerkonstellationen von vorhandenen Quelllücken und lokalen Übergängen. Dazu gehören lesbare Streamparameter, erwartete Spurzuordnung, gültige Zeitstempel und ein erfolgreich abgeschlossener MP4-Mux. Eine Dekodierung der fertigen Ausgabe dient im Labor der Kontrolle. Für die spätere Verarbeitung selbst ist sie keine Voraussetzung. Die Ausgabe entsteht unter einem separaten Namen und darf eine bestehende Datei nicht überschreiben.

## G3 bis G5 – Prüfprotokoll

Der ausführbare PowerShell-Prototyp und die Messnachweise werden gemeinsam unter `artifacts/review-build74-cluster-g/qa` geführt. Vorhandene Prüffassungen dienen ausschließlich als Werkzeugquelle. Die Prüfläufe unterscheiden die gezielt markierten synthetischen Bilder von persönlichen Player-Kontrollen. Die Vergleichsschnitte in MP4Box verwenden dieselben Behalteintervalle, soweit sich diese über dessen zeitbasierte Split-Schnittstelle ausdrücken lassen. Der tatsächlich an einer Random-Access-Grenze beginnende MP4Box-Auszug ist aus der Ausgabe zu messen. [GPAC MP4Box File Splitting](https://wiki.gpac.io/MP4Box/mp4box-gen-opts/)

### Synthetischer Nachweis

FFmpeg `2026-10-12-git-615b07170e`, der vorhandene FFMS2-Indexer, MP4Box und `otr-can 0.1.7` liefen unter Windows. Beide Testsequenzen sind H.264 mit B-Frames. Eine binäre Markierung im Bild kodiert die laufende Quellframenummer. Aus der Ausgabe wurde **jeder** Marker gelesen und mit der erwarteten Reihenfolge verglichen. Die Audiopaketprüfung vergleicht pro Spur jedes erwartete Paket in Reihenfolge per SHA-256. Der abschließende FFmpeg-Decodiertest verarbeitete alle Video- und Audioströme der Light-Ausgaben bis zum Ende.

| Versuch | Behaltebereiche | Light | MP4Box mit denselben Grenzen | Reguläres otr-can |
|---|---:|---|---|---|
| `SYN-25`, 25 fps, AAC-Stereo mit künstlicher Zeitlücke in einem Behaltebereich | 10 | 447/447 richtige Bilder in richtiger Reihenfolge, Decode-Exit 0 | 483 statt 447 Bilder. Erste Abweichung auf Ausgabeindex 51 | Video zunächst verifiziert. Strenger Audiopfad brach beim nachgewiesenen Defizit von 1.920 Samples bzw. 40 ms ab. |
| `SYN-50`, 1280×720, 50 fps, AAC-Stereo und E-AC-3 5.1 | 19 | 547/547 richtige Bilder in richtiger Reihenfolge, Decode-Exit 0 | 931 statt 547 Bilder. Erste Abweichung auf Ausgabeindex 34 | Audiopfad lehnte den Schnitt ab. |
| `SYN-25-CLEAN`, 25 fps, AAC-Stereo mit durchgehender Quellzeitachse | 2 | 530/530 richtige Bilder in richtiger Reihenfolge, Decode-Exit 0 | 565 statt 530 Bilder. Erste Abweichung auf Ausgabeindex 0 | 530/530 richtige Bilder in richtiger Reihenfolge. |

Die Pläne enthalten einzelne Ein-Frame-Bereiche und Kanten auf sowie zwischen Keyframes. Bildmarker prüfen die tatsächliche Identität und Reihenfolge. Die Videopaketprüfung im Motor prüft zusätzlich die Videotimestamps. In der Light-Ausgabe habe ich für 147 von 447 H.264-Paketen in `SYN-25` und 441 von 530 in `SYN-25-CLEAN` identische Paketnutzdaten in der Quelle gefunden. `SYN-50` hatte bei kurzen Bereichen und 100-Frame-GOPs 0 von 547 identische Pakete. Diese Ausgabe belegt die framegenaue Verarbeitung auch ohne geeigneten GOP-Innenbereich.

| Versuch und Spur | Erwartete / vorhandene Pakete | Nutzdatenabweichung | Größter PTS-/DTS-Fehler gegenüber dem Plan | Paketanfänge nach jeweiliger Videokante | Paketende relativ zum jeweiligen Videoende |
|---|---:|---:|---:|---:|---:|
| `SYN-25` · AAC (deu) | 836 / 836 | 0 | 0 ms | 0 bis 16,0 ms | +2,67 bis +18,67 ms |
| `SYN-50` · AAC (deu) | 511 / 511 | 0 | 0 ms | 0 bis 20,0 ms | 0 bis +20,0 ms |
| `SYN-50` · E-AC-3 (eng) | 340 / 340 | 0 | 0 ms | +2,67 bis +30,67 ms | +2,67 bis +30,67 ms |
| `SYN-25-CLEAN` · AAC (deu) | 994 / 994 | 0 | 0 ms | +2,67 bis +10,67 ms | 0 bis +18,67 ms |

DTS stieg in allen drei Spuren streng an. Codecattribute einschließlich Kanalbelegung und Sprachkennzeichnung blieben im Vergleich gleich. Die 25-fps-AAC-Spur hatte innerhalb eines Behaltebereichs einen größten Paketstartabstand von 61,33 ms, bestehend aus der normalen Paketdauer von 21,33 ms und der Quellzeitlücke von 40 ms. Das Kopieren hat diese Quellzeitlücke nicht repariert. Der MP4-Mux änderte deklarierte Paketdauern bei neun bzw. 18 AAC-Paketen. Der Vergleich der PTS, DTS und Nutzdaten blieb exakt. Die Tabellenzeilen zur Kante beziehen sich auf die im Behaltebereich tatsächlich vorhandenen Pakete. Ein Bereich ohne Audiopaket hat an dieser Stelle keinen Messwert.

Die Messung zeigt in diesen Dateien keine Aufsummierung im Paketzeitplan. Sie ist keine Hörmessung und kein A/V-Synchronitätstest im persönlichen CAN-Kontrollplayer. AAC-Decoder können einen Quellfehler oder eine lokale Paketkante hörbar wiedergeben. Das ist bei diesem Verfahren zulässig, solange die Zeitachse der Folgebereiche stabil bleibt.

Im erfolgreichen Dreiervergleich `SYN-25-CLEAN` benötigte der unveränderte otr-can für Index und Schnitt 2,826 s, Light für Index, Video und Paketmux 1,410 s und der direkte MP4Box-Vergleich für Split und Merge 0,569 s. Light war bei diesem kurzen Sample rund doppelt so schnell wie otr-can. Einzelmessung auf demselben Rechner, jeweils ohne Anlage der synthetischen Quelle und ohne nachgelagerte QA-Scans. Die Zahlen sind keine Prognose für komplette Filme. Bei vielen GOP-Randkodierungen bestimmt der Videopfad die Laufzeit. Zwischen Videoausgabe und finaler Datei liegen beim Laboraufbau vorübergehend beide MP4-Dateien auf dem Datenträger.

### Originalaufnahmen

Die Datei `Katie_Fforde_-_Wie_Feuer_und_Wasser__Wie_Feuer_und_Wasser_26.09.28_20-15_swiss1_105_TVOON_DE.HQ.mp4` enthält **„Geschenkte Jahre“**. Die nachgereichte Cutlist 2082869 führt `EPGError=1` und `ActualContent=E015_Geschenkte_Jahre`. Herkunftsname, 1.204.345.633 Bytes und 25 fps stimmen mit der Originalaufnahme überein. Der dokumentierte Cluster-C-Befund bei 01:33:36,810 liegt im vierten Originalbereich von 01:26:12,880 bis 01:46:41,320. Die kurze Stichprobe `Katie-C1` prüft die ersten vier Sekunden jedes Cutlist-Bereichs. Sie enthält die Fehlerstelle noch nicht. Der Vollfilmversuch verwendet die fünf Bereiche der eingereichten Cutlist.

Für **NCIS: Sydney – Breathless** dokumentiert `AAC-GAP-ENTWICKLUNG-20261105.md` aus dem Motorarchiv die 512 fehlenden Samples auf der Quellzeitachse, eine explizit freigegebene Reparatur mit 512 Stillevektoren und den dortigen AAC-Neuencode. Die damalige Vollfilmmessung prüfte 60.198 Bilder, darunter 60.007 bytegleich kopierte Bilder. Der kurze aktuelle Test enthält dieselbe nachgewiesene Quellstelle. Er rechnet die historische Vollfilmmessung nicht in einen Laufzeitvergleich um.

| Originalstichprobe | Reguläres otr-can | Light · Bilder Soll/Ist | Bytegleich kopierte Tonpakete | Light-Ausgabe |
|---|---|---:|---|---:|
| NCIS: Sydney, 18 s | Abbruch bei 512 fehlenden AAC-Samples bei 01:04:18,645333 | 450 / 450 | 843 AAC | 2.862.130 B |
| Wild Card, 20 s | Erfolgreich | 500 / 500 | 939 AAC Spur 1, 938 AAC Spur 2, beide `deu` | 3.911.746 B |
| Swiss1 HD, Geister der Weihnacht, 20 s | E-AC-3-Neukodierung wäre wegen einer Kante im Paket gesondert zu genehmigen | 500 / 500 | 939 AAC, 625 E-AC-3, beide Stereo `deu` | 10.094.849 B |
| Katie Fforde, fünf Cutlist-Anfänge, 20 s | Erfolgreich | 500 / 500 | 939 AAC | 3.454.690 B |

Alle vier Light-MP4s durchliefen den vollständigen Decodiertest ihrer Ausgabe. Die PTS und DTS aller übernommenen Tonpakete entsprachen je Spur exakt dem Zeitplan. Bei Wild Card lagen die Versätze am jeweiligen Beginn des Behaltebereichs zwischen 0 und 16 ms für Spur 1 und 3,65 und 19,65 ms für Spur 2. In Swiss1 lag der größte Startversatz der E-AC-3-Spur bei 24 ms. Die E-AC-3-Paketbytes, Abtastrate, Kanäle und Sprache blieben erhalten. FFmpeg schrieb den E-AC-3-Codec-Konfigurationsblock im MP4 neu. FFprobe zeigt sechs Bytes in der Quelle und fünf in der Ausgabe mit unterschiedlichen SHA-256-Werten. Die Bedeutung der Containerdifferenz für die Player-Kompatibilität bleibt zu prüfen. Dieses Ergebnis darf nicht als Gleichheit sämtlicher MP4-Metadaten ausgelegt werden.

Der unabhängige Bildinhaltsvergleich prüfte an jedem Ausgabeanfang und -ende eines Abschnitts das erwartete Quellbild gegen seine direkten Nachbarn. In 38 von 38 Vergleichen hatte das erwartete Bild die geringste mittlere Luma-Differenz oder teilte sich den kleinsten Wert mit einem direkten Nachbarbild. Die JSON-Kantenprotokolle enthalten die einzelnen Abstände. Gerade bei stehenden Bildern bleiben Gleichstände möglich. Die synthetischen Bildmarker liefern für alle dortigen Frames den eindeutigen Nachweis.

Bei Wild Card lagen Index und Schnitt des regulären Motors bei 23,54 s und der Light-Werkzeugpfad bei 23,74 s. Bei den Katie-Cutlist-Anfängen waren es 17,21 s gegenüber 15,13 s. Die Kopie liefert in diesen kurzen Originalfällen keinen einheitlichen Geschwindigkeitsvorteil. Bei NCIS und Swiss1 endete der reguläre Vergleich mit einem Fehler und eignet sich deshalb nicht als Geschwindigkeitsvergleich erfolgreicher Schnitte. Zusätzliches gleichzeitiges Ausgabevolumen der Light-Videodatei lag in den vier Stichproben zwischen 2.493.072 und 9.314.677 B, zuzüglich des Arbeitsindexes und der kurzlebigen Videoteile. Das ist eine sichtbare Zwischenbelegung und keine Messung ihres Spitzenwerts.

### Geschenkte Jahre · Vollfilmvergleich mit Cutlist 2082869

Alle drei Programme erhielten dieselben fünf Behaltebereiche. Aus 5.289,480 s Soll-Videodauer bei 25 fps ergeben sich 132.237 Sollbilder. In der regulären Ausgabe dauerten Schnitt und Index 34,05 s bis zum Abbruch. Die strenge AAC-Prüfung erhielt 253.893.120 von 253.895.040 erwarteten Samples. Sie lokalisierte 1.920 fehlende Samples ab 01:33:36,810666 in der Quelle. Der Light-Lauf behielt den Bereich einschließlich seiner ursprünglichen Audiolücke.

| Verfahren | Video | Audio | Werkzeugzeit |
|---|---|---|---:|
| otr-can 0.1.7 | Vollständiger Videopfad lief, gemeinsame Ausgabe verworfen | Abbruch wegen 40 ms fehlender Abdeckung | 34,05 s bis Abbruch |
| Light | 132.237 Bilder, 5.289,480 s | 247.944 von 247.944 ausgewählten AAC-Paketen bytegleich, Deutsch, Stereo, 48 kHz | 19,00 s |
| MP4Box | 132.242 Bilder, 5.289,682 s | AAC, 247.954 Container-Samples, 5.289,642 s | 12,85 s |

Light erzeugte 846.943.297 B MP4 und hielt beim Multiplexen zusätzlich 738.161.408 B Videozwischenstand. MP4Box erzeugte 845.593.669 B und lag mit fünf zusätzlichen Bildern und 0,202 s Mehrdauer außerhalb der exakten Videovorgabe. Der vollständige Light-Decodiertest endete mit Exitcode 0. Alle PTS und DTS der Light-Audiopakete entsprachen dem Plan exakt. Der größte innere Paketstartabstand betrug 61,33 ms, einschließlich der vorhandenen 40-ms-Lücke. Am Filmanfang lag der erste Paketbeginn 2,67 ms hinter dem Videoanfang. Am Ende des fünften Bereichs überragte das letzte übernommene Paket das Videoende um 18,67 ms. Vier AAC-Paketdauern wurden vom MP4-Mux neu beschrieben. Der Versuch hat dabei weder AAC-Daten geändert noch Stille erzeugt. Die Werkzeugzeiten schließen nachgelagerte QA und Wiederholungsmessungen aus. Der Abbruchlauf erlaubt keinen gleichwertigen Vollfilm-Geschwindigkeitsvergleich mit einem erfolgreichen regulären otr-can-Schnitt.

Die Vollfilmausgaben beider Verfahren ließen sich vollständig mit FFmpeg decodieren. In Light entsprach an allen zehn kontrollierten Schnittkanten der geringste Bildabstand dem erwarteten Quellbild. Der Test umfasst Anfang und Ende jedes der fünf Behaltebereiche. Einzelwerte stehen in `Katie-C1-Originalcutlist-frames.json`.

### Reproduzierbarkeit

PowerShell 7 im Projektstamm. Der temporäre Ordner, die Arbeitsunterordner und der Offline-Rust-Toolchain müssen verfügbar sein. Der Laborbuild setzt Rust 1.99 und den bereits vorhandenen Cargo-Paketcache voraus. Verwendet wurden die lokal vorhandenen FFmpeg-, FFprobe-, MP4Box- und FFMS2-Werkzeuge. Ein eigener frischer Arbeitsordner ist je Ausführung erforderlich.

```powershell
$qa = Join-Path $PWD 'artifacts/review-build74-cluster-g/qa'
$otr = Join-Path $PWD 'artifacts/review-build74-cluster-f/tools/otr-can'
$work = Join-Path ([IO.Path]::GetTempPath()) ('can-g-' + [guid]::NewGuid())
$lab = & "$qa/New-OtrCanLightVideoEngine.ps1" `
    -Archive "$otr/sources/otr-can-0.1.7-source.zip" -Work "$work/lab"
$evidence = New-Item -ItemType Directory -Path "$work/evidence"
& "$qa/Invoke-OtrCanLightProbe.ps1" `
    -Work "$work/run" -Engine "$otr/otr_can.exe" -VideoEngine $lab.FullName `
    -Index 'C:/tools/ffms2/x64/ffmsindex.exe' -Qa $evidence.FullName `
    -Mode all -InputDirectory 'C:/Users/joerg/Desktop/down'
```

`-Mode synthetic` benötigt keine Originalaufnahmen. `-Mode control` startet nur den sauberen Dreiervergleich. `-SkipRealMp4Box` lässt bei Bedarf lediglich die teuren Originaldatei-Splits weg. Die kurzen Originalstichproben wurden mit dieser Option gemessen. Mit `-Mode real -RealCase Katie-C1 -CutlistOverride <Datei>` lässt sich die komplette Cutlist 2082869 gegen dieselbe Aufnahme testen. Das Hilfsskript `Test-OtrCanLightFrameEdges.ps1` vergleicht die Bilder an den Schnittkanten eines abgeschlossenen Laufs und schreibt die Einzelmessungen als JSON. Die MP4-Ausgaben entstehen im temporären Arbeitsordner und werden von der QA getrennt aufbewahrt.

## Entscheidung vor einer Produktintegration

Der technische Kern ist ein bestehender Videopfad und eine unabhängige Audiopaket-Zuordnung. Erforderlich sind belastbare Ausgabemessungen für beide Codecs, mehrere Spuren, kurze Abschnitte und viele Schnitte. Zusätzlich gehören unterschiedliche Quellen-Zeitbasen, diskontinuierliche Audiozeitachsen, ein sauberer Umgang mit Clip- und Containergrenzen sowie ein persönlicher Kontrollplayer-Test zu einer Integrationsfreigabe. Rechnerisch stabile Paketzeiten ersetzen die persönliche Prüfung hörbarer Übergänge und der Synchronität nicht.

Vor einer Integration sind insbesondere Anfangsversatz, Edit Lists und AAC-Vorlauf, spätere Spurstarts, unterschiedliche Abtastraten und Zeitbasen, Dateienden und Track-Ausgabe ohne ein einziges geeignetes Paket zu prüfen. Das Labor legt CFR und die am Quellbeginn normalisierte Videozeit zugrunde. Für einen späteren Motor ist der Bezug auf tatsächliche Video-PTS aus den vorhandenen Metadaten erforderlich. Ein Paketzeitplan allein darf keine fehlerhafte Ausgabedatei freigeben. Ein erfolgreiches Multiplexen und eine strukturierte Verifikation müssen vor der atomaren Ausgabe stehen.

Der Aufwand für eine eigenständige Produktintegration ist nur sinnvoll, wenn der kompakte Paketpfad mit üblichen OTR-Quellen die heute nötigen Ausweichschnitte reduziert und der Geschwindigkeitsgewinn bei kompletten Filmen messbar bleibt. Der Nachweis erfordert einen wiederholbaren Vollfilmvergleich auf demselben Schnittplan mit dem Kontrollplayer. Ein optionaler Motor würde zusätzlich eine klar erkennbare Auswahl und eine Zeile im Schnittprotokoll benötigen, die Paketkopie und bekannte Unregelmäßigkeiten erklärt. Eine neue Audio-Reparaturfunktion ist dafür nicht erforderlich.

Die Untersuchung verwendet den bestehenden FFMS2-/FFmpeg-Videopfad. Die Projektänderungen beschränken sich auf diesen Bericht, den Laborreproducer und die Messnachweise im Cluster-G-QA-Ordner. Acht erfolgreiche Light-Ausgaben wurden vor der Bereinigung gegen die gespeicherten Audio- und Decodiernachweise geprüft. Die 53 QA-Dateien sind gesichert, der temporäre Arbeitsordner einschließlich Testfilmen und Laborbuild wurde entfernt. Die Empfehlung betrifft einen separaten nächsten Entwicklungsschritt und setzt die persönliche Beurteilung typischer Übergänge, der Synchronität am Filmende und der mehrspurigen Ausgabe voraus.
