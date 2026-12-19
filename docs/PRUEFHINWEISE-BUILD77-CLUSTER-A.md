# Cut Assistant Next 2.0.0.77 – Cluster A zur persönlichen Abnahme

Stand 19. Dezember 2026. Die Ausgangsbasis ist der veröffentlichte Tag `v2.0.0-build76` mit Commit `697830b7279310419196e94ee9d62309ea6199cc`. Der separate Checkout wurde aus dem lokalen Veröffentlichungsbundle aufgebaut. Die Prüffassung verwendet weiterhin den mit Build 76 ausgelieferten otr-can-Motor 0.1.7.

## Verhalten

- **A1 – MP4Box nach Light-Audiofehler.** Wenn der Motor eine kopierte Tonspur bei der Paket-, Zeitstempel- oder Metadatenprüfung verwirft, zeigt CAN den erkannten Befund. Ein Wechsel zu MP4Box erfordert die ausdrückliche Auswahl und die vorhandene Werkzeugprüfung. CAN verwendet dieselben Behaltebereiche. MP4Box arbeitet keyframe-orientiert. Bild, Ton, Synchronität und Übergänge anschließend im Kontrollplayer prüfen.
- **Batch-CAN.** Der Auftrag wartet auf die Entscheidung. Andere Aufträge können weiterlaufen. Die gewählte Alternative wird erneut eingereiht. Quellidentität und Ausgabeziel werden vor dem Start erneut geprüft.
- **A2 – Spur-Abwahl für Light.** CAN bietet die Abwahl an, wenn genau eine nicht verwendbare Spur identifiziert ist und alle verbleibenden Spuren die bestehenden Prüfungen bestehen. Der Dialog nennt die ausgeschlossene und sämtliche verbleibenden Spuren. Erst die Zustimmung startet den neuen Light-Schnitt. CAN erstellt die Arbeitskopie per Streamcopy und vergleicht Pakete und Zeitstempel. Der Light-Motor prüft danach seine Ausgabe erneut.
- **Zeitraster.** Für 25 fps gilt das geprüfte 40-ms-Raster. Grenzen auf dem 20-ms-Raster sind bei Light möglich, wenn FFMS2 einen nullbasierten, konstanten 50-fps-Zeitindex nachgewiesen hat und Medienanalyse und Auftrag 50 fps melden. Die Grenzen werden unverändert übernommen. Jeder Neustart prüft die Arbeitsquelle erneut.
- **AC-3-Kanalwechsel.** ffprobe kann nach der Dekodierung die zuletzt gelesene Konfiguration in den Spurdaten melden. Für die Abwahl akzeptiert CAN eine solche Abweichung nur bei passender, tatsächlich dekodierter Konfiguration und nachgewiesener Spuridentität. Eine so erkannte Spur qualifiziert sich nicht als verbleibende Spur.

## Persönliche Abnahme

Die Portable-Dateien in einem eigenen Ordner öffnen. Die Prüffassung verwendet die vorhandenen CAN-Einstellungen und benötigt die üblichen externen Pfade für FFmpeg, ffprobe, FFMS2 und GPAC.

| Fall | Prüfung |
|---|---|
| „Bon Appetit“ einzeln mit Light | Kanalbefund prüfen. Dialog abbrechen und kontrollieren, dass keine Ausgabe übernommen wurde. Erneut starten, MP4Box ausdrücklich wählen und Bild, Ton und Übergänge prüfen. |
| „Bon Appetit“ mit Spur-Abwahl | Wenn angeboten, die im Dialog genannte AC-3-Spur und alle verbleibenden Spuren prüfen. Neustart ausdrücklich bestätigen. Danach prüfen, dass nur die angegebene Spur fehlt und die Schnittgrenzen stimmen. |
| „Bon Appetit“ in Batch-CAN | Auf den Status zur Entscheidung achten. Einen weiteren gesunden Auftrag in derselben Stapelverarbeitung fertigstellen lassen. Die gewünschte Alternative wählen und kontrollieren, dass ausschließlich der betroffene Auftrag erneut eingereiht wird. |
| Gesunde Light-Aufnahme mit mehreren Tonspuren | Gewohnten Schnitt ausführen. Alle Tonspuren und Übergänge im Kontrollplayer prüfen. |

Die persönliche Abnahme von „Bon Appetit“ steht aus. Cluster B ist als eigener Arbeitsabschnitt vorgesehen.

## Technische Nachweise

| Prüfung | Ergebnis |
|---|---|
| Release-Build mit .NET SDK 10.0.303 | 0 Fehler, 0 Warnungen |
| Gezielte Tests zu Fehlerdialog, Einwilligung, Batch-Entscheidung, Spur-Abwahl und Produktoberfläche | 74 bestanden |
| Gesamtlauf | 2.572 bestanden, 7 fehlgeschlagen, 2 übersprungen |
| Gegenlauf mit den archivierten Build-76-Testbinärdateien | Dieselben vier NTFS-Berechtigungstests und drei Tests für Windows-Kindprozesse schlagen in dieser Umgebung fehl. |
| Synthetisches 50-fps-MP4 mit AAC und AC-3 in Stereo und 5.1 | Der native Aufruf bricht am Kanalcheck ab. Im CAN-Schnittservice führt Abbrechen zu keiner Ausgabe. Nach bestätigter Abwahl von Spur 2 hat die Ausgabe 94 Bilder und ausschließlich die ursprüngliche AAC-Spur mit 88 byteidentischen Paketen. |
| Nativer Gegenlauf mit zwei Behaltebereichen auf dem 20-ms-Raster | 192 Bilder, 180 byteidentische AAC-Pakete und vollständige Dekodierung. |
