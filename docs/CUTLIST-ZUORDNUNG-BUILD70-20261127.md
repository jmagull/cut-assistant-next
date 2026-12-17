# Cutlist-Zuordnung in Cut Assistant Next 2.0.0.70

Prüffassung vom **27.11.2026**. Ausgangspunkt ist der [Untersuchungsbericht zur Fassung 2.0.0.69](CAN-2.0.0.69-Cutlist-Suche-Untersuchungsbericht-2026-11-27.md).

Die hier dokumentierte Zuordnung ist der Stand von Build 70. [Erweiterungen in Build 74](CUTLIST-ZUORDNUNG-BUILD74-20261203.md)

## Regeln

- Ein OTR-Treffer braucht einen vollständigen Aufnahmestamm mit Titel-/Folgenblock, gültigem Kalenderdatum und gültiger Startzeit, Senderkennung und positiver nomineller Minutenzahl. Der Stamm wird ohne Beachtung der Groß-/Kleinschreibung verglichen. Senderkennungen und Zeitwerte bleiben unverändert.
- Erkannt werden die vorhandenen Formen `.HQ.avi`, `.HQ.mp4`, `.HD.mp4`, `.HD.avi` und `.avi` sowie die belegten AVI-Formen `.mpg.HQ.avi` und `.mpg.HD.avi`. Die letzten beiden sind in den Berichten [Die Teufelsbrigade](AVI-FRAME-LUPE-SPERRE-20261015.md) und [No Turning Back](AVI-ZEITSTEMPEL-NO-TURNING-BACK-20261015.md) belegt. Bei identischem Aufnahmestamm gelten die jeweilige historische und einfache AVI-Schreibweise als dasselbe Format. AVI und MP4 derselben Qualität werden nicht gleichgesetzt. Bei anderen Qualitäten der gleichen Ausstrahlung können die Container abweichen.
- Für gewöhnliche Dateinamen ohne OTR-Kennzeichnung gilt der volle Basisdateiname einschließlich Endung. Für OTR-markierte Namen mit unvollständigen oder ungültigen Daten lässt sich keine automatische Zuordnung herstellen.
- CAN wendet die Regeln auf jede Serverantwort an. Es lässt nur positive numerische IDs zu, verwirft unklare und abweichende Kandidaten und dedupliziert zugelassene Treffer anhand der numerischen ID. Ein exakter Treffer hat bei gleicher ID Vorrang vor einer Qualitätsalternative. Bei aktivierter Option sind gültige Qualitätsalternativen auch in der Hauptantwort zulässig.
- Vor der Übernahme muss `ApplyToFile` des Downloads sowohl zum Server-Treffer als auch zur geöffneten Aufnahme passen. Fehlende oder unlesbare Herkunft löst eine Meldung aus und unterbricht die Übernahme. Die bestehenden technischen Prüfungen bleiben nach dieser Zuordnung zuständig.
- Einen lokal manuell geöffneten Entwurf mit abweichender oder unklarer Herkunft kann der Anwender ausdrücklich als Vorlage verwenden. So bleiben umbenannte Aufnahmen nutzbar. Die automatische lokale Trefferliste sperrt bekannte Widersprüche. Bei unklarer Herkunft ist die Vorlagenbestätigung auch nach Auswahl eines lokalen Treffers erforderlich.

## Offline-Regression und Live-Befund

Die reproduzierte Aufnahme lautet `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_26.11.26_16-55_voxup_45_TVOON_DE.HQ.mp4`. Die Endung **.mp4 ist angenommen**. Die XML-Testantwort enthält die andere Ausstrahlung `CSI__Miami__Das_Geheimnis_der_verschwundenen_Familie_S10E10_25.07.06_20-15_rtlnitro_45_TVOON_DE.mpg.HQ.avi`. Sie enthält außerdem einen exakten Treffer, eine HD-Alternative und ungültige bzw. doppelte IDs. Der für den exakten Treffer simulierte Download enthält bewusst den fremden Originalnamen. Ein lokaler HTTP-Handler speist feste XML- und Cutlist-Daten ein. Er benötigt weder die Originalaufnahme noch eine Serververbindung.

Der Button für die Cutlist-Suche und das Öffnen einer neuen Aufnahme führen in dieselbe Suchroutine im Hauptfenster. Der Offline-Test prüft deren gemeinsamen Serverdienst, das Ergebnismodell und den Download. Der Windows-11-Abnahmeplan führt beide Auslöser als persönliche Prüfschritte. Die vorhandenen Batch-Prüfungen vergleichen weiterhin gespeicherten Aufnahmebezug, verfügbare Dateigrößen und Schnittgrenzen.

**Live-Serverbefund vom 27.11.2026.** Ralfs tatsächliche XML-Antwort ist noch offen. Der Untersuchungsbericht dokumentiert die öffentlichen Abrufversuche, die keine auswertbare Antwort lieferten. Die Offline-Regression belegt das Programmverhalten bei einer nachgestellten Antwort. Sie liefert keine Aussage darüber, wie der Server seine Treffer auswählt.

