# Cut Assistant Next 2.0 – Persönliche und technische Praxisnachweise

Diese Nachweise wurden bei der Paketierung von Build 76 erfasst. Aufgeführt ist jeweils der tatsächlich geprüfte Stand.

## Persönliche Abschlussabnahme von Build 76

| Prüfung | Bestätigtes Ergebnis |
| --- | --- |
| Manifestprüfung auf der Windows-11-VM | 87/87 Paketdateien und 319/319 installierte Programmdateien stimmten per SHA-256 überein. Bestätigte Dateiversion 2.0.0.76. |
| Persönlicher Gegenlauf mit Build 76 | 4/4 NTFS-Tests und 3/3 Medienprozesstests bestanden. Die SHA-256-Werte aller sieben Testbibliotheken stimmen mit dem Build-76-Programmdateimanifest überein. |
| Schutz fremder, qualitätsübergreifender und bildratenumgerechneter Cutlists | Die automatisierten Ergebnisse wurden als ausreichend akzeptiert. Auf persönliche Wiederholungen wurde bewusst verzichtet. |
| „Bon Appetit“, 17.12.2026 | AC-3-Tonspur mit Wechseln zwischen Stereo und Dolby Digital 5.1. otr-can Light brach bei der abschließenden Audiokanalprüfung kontrolliert ab. Reguläres otr-can brach bei der PCM-Verarbeitung kontrolliert ab. Der MP4Box-Fallback war erfolgreich. |

Die Ursache des Kanalprüfungsfehlers ist offen. Für einen späteren Entwicklungsstand sind ein verständlicher Fehlerdialog bei geeigneten Light-Fehlern und die Untersuchung der sicheren Audio-Paketkopie bei Kanalwechseln vorgemerkt. [Entwicklungsmerkliste](CAN-2.0-MERKLISTE.md)

## Build 75 und korrigierte Build-75-Prüffassung

| Prüfung | Technisches Ergebnis | Persönliche Kontrolle |
| --- | --- | --- |
| Windows-11-VM Installation und System | Build 75 meldete beim Dateiabgleich 80 gültige Paketsummen und 314 gültige Programmdateien. | **9/9** laut Freigabe. Bestätigt wurden unter anderem Upgrade, Version 2.0.0.75, Benutzereinstellungen, Fensterpositionen, Werkzeugpfade und Skripte. |
| „Beautiful Creatures – Eine unsterbliche Liebe“ | Historische OTR-HD-AVI-Aufnahme mit historischer Cutlist und MP3. Verlustfreie MP4-Vorbereitung, sechs Behaltebereiche, 169.353 Videoframes, davon 168.877 kopiert und 476 neu kodiert. 282.256 MP3-Audiopakete byteidentisch verifiziert. | Bild, Ton und Schnittübergänge am 13.12.2026 persönlich geprüft. Beide temporären Arbeitsordner wurden bereinigt. |
| Ergänzende Batch-CAN-Praxis | 18 erfolgreiche Batch-Schnitte am 12.12.2026. Die weiteren Protokolle enthalten die nachstehenden MP4Box- und Light-Fälle. | Persönlicher Einsatz von Build 75. |
| „Joyful Mrs. Miracle – Unser wunderbarer Weihnachtsengel“ | Zwei getrennte SRTL-HQ-Ausstrahlungen, 13.12. um 20:15 Uhr und 14.12. um 21:55 Uhr. Beide MP4Box-Läufe mit je vier Behaltebereichen waren am 15.12. technisch erfolgreich. Reguläres otr-can hielt bei der ersten Ausstrahlung wegen einer abweichenden AAC-PCM-Samplezahl zur Entscheidung an. | Die Schnittprotokolle führen die persönliche Freigabe zum jeweiligen Protokollzeitpunkt als offen. |
| MP4Box auf der Windows-11-VM | Praxisschnitte mit „Grey’s Anatomy“ und „NCIS: Sydney“ laut Freigabe technisch erfolgreich. | Technische Verarbeitung belegt. Einzelfallbezogene Wiedergabeprotokolle sind hier nicht ausgewiesen. |
| otr-can Light mit „NCIS: Sydney“ | 60.196 vollständig kopierte Videoframes und 112.866 byteidentisch verifizierte Audiopakete laut persönlicher Rückmeldung. | Technische Verarbeitung belegt. |
| otr-can Light mit „Wild Card“ | 123.448 Videoframes, davon 123.206 kopiert und 242 neu kodiert. 462.932 byteidentische Pakete aus zwei gleichartigen AAC-Tonspuren verifiziert. | Technisch erfolgreicher framegenauer Schnitt laut persönlicher Rückmeldung. |
| Cutlist-Überschreibschutz mit korrigierter Prüffassung | Eigene lokale Cutlist zur identischen Aufnahme erreicht nach bearbeiteten Grenzen wieder die reguläre Überschreibabfrage. | **6/6** persönlich bestanden. Laden, Grenzen auf Keyframes verschieben, Bestätigung sehen, „Nein“, „Ja“ und Kontrolle nach erneutem Laden. |
| Vorlagenschutz bei fremder Herkunft, anderer Qualität und Bildratenumrechnung | Alle drei Fälle automatisiert abgesichert. | **3 persönliche Gegenprüfungen offen.** |

Der Build-75-Gesamtlauf aus der Entwicklungsumgebung umfasste 2.559 CAN-Tests. Der Auftrag zur Build-76-Paketierung bestätigt die ausstehenden Fälle für Build 75 durch einen persönlichen Gegenlauf. Die ursprünglichen technischen Ergebnisse und die persönliche Rückmeldung gehören zum historischen Build-75-Nachweis. Die Build-76-Ergebnisse stehen im neuen Paketbericht.

[Build-75-Praxisabnahme „Beautiful Creatures“](../CAN-BUILD75-ERGAENZENDE-PRAXISABNAHME-20261213.md) · [Prüfbericht zum Cutlist-Speichern](../CAN-BUILD75-CUTLIST-UEBERSCHREIBSCHUTZ-PRUEFBERICHT-20261217.md) · [Windows-11-Abnahme für Build 76](WINDOWS-11-ABNAHME-2.0.md)
