# Cut Assistant Next 2.0.0.74 – Cluster C

**04.12.2026 · Lokale Prüffassung für Cluster A bis C**

Grundlage ist der [Untersuchungsbericht zu Cluster C](CAN-BUILD74-CLUSTER-C-UNTERSUCHUNGSBERICHT-20261204.md). Die neue Prüffassung liegt in `artifacts/review-build74-cluster-c`.

## C1 – Fehlerbehandlung in Batch-CAN

Einzel- und Batch-Schnitt verwenden dieselbe Audio-Vorprüfung. Der Befund im Batch-Protokoll enthält Diagnose, verfügbare Schritte und Gründe für gesperrte Alternativen. Nach einer fehlgeschlagenen Folgebehandlung bleiben nur die vom gemeinsamen Ausführungspfad unterstützten Entscheidungen verfügbar.

| Entscheidung | Ausführung in Batch-CAN |
| --- | --- |
| Mit MP4Box erneut einreihen | Nach Bestätigung bleibt derselbe Schnittauftrag mit Original, Behaltebereichen, Ausgabename und Ziel bestehen. Der nächste Batch-Start verwendet den geprüften MP4Box-Fallback mit den aktuell gespeicherten Werkzeugpfaden. Eine erforderliche Endbereichsprüfung verweist weiterhin auf den Einzelschnitt. |
| AAC-Zeitlücken reparieren | Nur mit erneut überprüfbarem Befund und ausdrücklicher Zustimmung. Sicherheitsprüfungen und Grenzen der experimentellen Reparatur gelten unverändert. |
| Mit geprüften Resttonspuren einreihen | CAN nennt ausgeschlossene und erhaltene Spuren. Der nächste Lauf akzeptiert die Zustimmung ausschließlich bei erneut bestätigter identischer Spurauswahl für den Auftrag. |
| E-AC-3 neu kodieren und einreihen | Nur bei der vom Motor bestätigten Befundklasse. Der Hinweis auf verlustbehaftete Neukodierung erscheint vor der Zustimmung. |
| Auftrag abbrechen | Beendet die Entscheidung für den einzelnen Auftrag und erhält das Protokoll. Weitere Aufträge laufen unabhängig weiter. |

Ein bestätigter Audio-Folgeversuch muss ausdrücklich gestartet werden. Ein Motorwechsel behält die Herkunft der Cutlist und vorhandene Bewertungs- und Upload-Informationen. Ausgabe- und Quellprüfungen gelten auch für Folgeversuche.

### Entscheidungshilfe im regulären Batch-Betrieb

Im aktiven Batch-Fenster erscheint beim ersten Audiobefund je Auftrag ein nichtmodales Fenster. Es nennt den Film, die Dauer einer nachgewiesenen Audiolücke und die tatsächlich verfügbaren Handlungen. Bei mehreren nachgewiesenen Stellen zeigt es ihre Gesamtdauer. Berechnungsgrundlage sind die fehlenden Samplevektoren und die Abtastrate des validierten Motorbefunds. Ohne einen solchen Nachweis erscheint eine allgemeine Fehlermeldung. **Technische Details** legt das vollständige Protokoll frei. **Nein** oder Schließen stellt keine neue Verarbeitung ein. **Audio-Entscheidung öffnen** ruft dieselbe Entscheidung für die ausgewählte Zeile erneut auf.

**Mit MP4Box schneiden** ist die Zustimmung zu einer alternativen Schnittmethode. Der Auftrag bleibt bis zum nächsten ausdrücklichen Batch-Start in der Warteschlange. Die laufende Auftragsliste wird unabhängig abgearbeitet. Der Dialog weist auf die persönliche Kontrolle von Bild, Ton und Synchronität hin.

### Warum die MP4Box-Endbereichsprüfung im Einzelschnitt bleibt

Der Schutz greift bei einem einzelnen oder einem separaten letzten Behaltebereich, dessen Anfang höchstens drei Sekunden vor dem ermittelten Videoende liegt. Das grenzt die Vorprüfung ein und erklärt den Bereich noch nicht für unbrauchbar. Bildanfänge können am Aufnahmeende unregelmäßig liegen. Ein kurzer Bereich kann nur einen Bildanfang enthalten oder ohne verwertbares MP4Box-Segment enden. Ton kann bereits vorher enden. Der Einzelschnitt misst deshalb die konkreten Bildzeiten und versucht bei erkanntem Fragment einen echten MP4Box-Probeschnitt in eine temporäre Datei. Ein verwertbarer Probeschnitt liefert den geprüften Bereich. Schlägt er fehl, kann der Anwender einen separaten letzten Bereich ausdrücklich entfernen oder abbrechen. Bei einem einzigen zu kurzen Bereich muss er die Grenzen selbst anpassen.

Batch-CAN führt diese interaktive Prüfung nicht aus. Der Anwender kann denselben Schnitt im Hauptfenster mit MP4Box prüfen, die Grenzen korrigieren und den Auftrag neu einreihen oder eine andere für den konkreten Befund angebotene Verarbeitung wählen. Offene Entscheidungen können stehen bleiben oder für den betroffenen Auftrag bewusst abgebrochen werden. Ein Wechsel zu MP4Box umgeht die Endbereichsprüfung nicht.

## C2 – Cutlist überarbeiten

**Cutlist überarbeiten** lädt aus **Prüfen** die Originalaufnahme und stellt die beim Einreihen erfassten Behaltebereiche auf Tick-Ebene wieder her. CAN prüft Dateigröße, Erstellungs- und Änderungszeit, Erreichbarkeit und beim erneuten Laden die Videodauer. Zusätzlich vergleicht es einen SHA-256-Inhaltsfingerabdruck. Dateien bis 192 KiB werden vollständig gelesen. Bei größeren Dateien stammen je 64 KiB aus Anfang, Mitte und Ende. Der Fingerabdruck wird beim Einreihen erfasst und bei der Wiederaufnahme und vor der Verarbeitung geprüft. Die nachgeschalteten Metadatenprüfungen lesen die Stichproben nicht erneut.

Die Ergänzung verwendet dieselbe SHA-256-Basis und dieselbe Metadatenprüfung vor und nach dem Lesen wie bestehende Integritätsprüfungen. Das Ausgabemodul `CutOutputIdentityVerifier` und der AAC-Reparaturvertrag verwenden für ihre jeweiligen Nachweise vollständige Datei-Hashes. Diese bleiben für ihre Aufgaben erhalten. Für die Batch-Originalaufnahme wäre der wiederholte Vollscan großer Filme unnötig. Die Stichprobe erkennt Änderungen innerhalb der gelesenen Bereiche auch bei gleichbleibenden Metadaten. Außerhalb dieser Bereiche können gleich große Änderungen mit identischen Zeitstempeln unerkannt bleiben. Der Fingerabdruck wird nur in der laufenden Batch-Sitzung gespeichert.

- Die bisherige Ausgabe bleibt erhalten. Der Arbeitsstand im Hauptfenster ist vor dem Wechsel durch die bestehende Abfrage geschützt. Die ursprüngliche Zeile wechselt erst nach erfolgreichem Laden auf **In Überarbeitung** und kann in dieser Phase nicht freigegeben werden.
- Lokale Cutlists dienen als Sicherungsnachweis, wenn die Datei noch passt. Bei fremden Vorlagen, bestätigten Serverständen und ungesicherten Batch-Ständen bleiben die in Cluster B erfassten Unterschiede erhalten. Eine ausschließlich in der Batch-Sitzung vorhandene Bearbeitung bleibt auch nach dem Laden ungesichert. Der normale Bewertungs- und Upload-Ablauf bleibt bei seiner zuständigen Zeile.
- Die korrigierte Ausgabe erhält einen freien Namen. CAN schlägt den Zusatz **(Korrektur)** vor. Der Nachfolger erhält eine eigene Kennung und das Vorgängerprotokoll. Schlägt der Korrekturauftrag fehl, stellt **Bisherigen Film wieder prüfen** den Vorgänger mitsamt Protokoll des fehlgeschlagenen Versuchs wieder her. Ein Abbruch der Speicher- oder Zielauswahl lässt den bisherigen Auftrag in Überarbeitung.
- Ein fertiger Einzelschnitt bleibt zunächst unveröffentlicht. **Korrektur prüfen** öffnet die konkrete Ausgabe im regulären Kontrollplayer. **Geprüfte Korrektur übernehmen** erfordert eine persönliche Bestätigung und prüft erneut die Ausgabeidentität. Der Vorgänger wird dabei abgeschlossen und die freigegebene Korrektur übernimmt die nach Cluster B berechtigten Folgeschritte. Nur diese Zeile kann eine Bewertung oder einen Upload anbieten. Eine abgelehnte Freigabe lässt den Auftrag in Überarbeitung.
- **Überarbeitung beenden** stellt den bisherigen Film wieder zur Prüfung. Ungesicherte Schnitte bleiben im Hauptfenster. Beim abgelehnten Medienwechsel oder Schließen bleiben Editor und Überarbeitungsstatus erhalten. Ein bestätigter Wechsel beendet die Editorzuordnung und gibt die bisherige Ausgabe wieder zur Prüfung frei. Ein bestätigtes Schließen beendet die sitzungsgebundene Warteschlange nach den bestehenden Schutzabfragen. Bilddateien und gespeicherte Cutlists bleiben erhalten.
- Andere laufende Batch-Aufträge können weiterarbeiten. Ein erneut eingereihter korrigierter Auftrag wartet auf einen späteren Batch-Start.

## Technische Prüfung

- Release-Build mit 0 Fehlern und 0 Warnungen. Der NuGet-Audit war beim Restore in der verwalteten Umgebung deaktiviert.
- 2.470 von 2.474 automatisierten Tests bestanden. Kein Test wurde übersprungen. Vier bekannte Dateiberechtigungstests schlugen in der verwalteten Umgebung weiterhin fehl. Die sechs nativen MP4Box-Fälle waren erfolgreich. Die Testnachweise liegen im Unterordner `qa`.
- Die Tests decken unter anderem den bestätigten Motorwechsel, die neu geprüfte Spurauswahl, auf Tick-Ebene rekonstruierte Schnitte und die Freigabesperre während einer Überarbeitung ab. Die Folgeprüfung erfasst außerdem gleich große Dateiänderungen mit wiederhergestelltem Zeitstempel in allen drei gelesenen Bereichen und dokumentiert die Grenzen der Stichprobe.
- Die WPF-Tests prüfen die Rückkehr zum unveränderten Ausgabefilm nach fehlgeschlagenem Korrekturauftrag, getrennte persönliche Prüfung und bewusste Übernahme des Einzelschnitts, genau eine Freigabe und jeweils höchstens eine Bewertungs- und Upload-Entscheidung. Die vorhandenen Abbruch- und Schließtests prüfen zusätzlich die Überarbeitungszuordnung im Hauptfenster.
- Ein Diagnose-Test berechnet aus einem unabhängigen Samplewert eine Lückendauer von 23,5 ms und unterdrückt die Dauer bei unklassifiziertem Befund. Ein WPF-Test prüft Filmname, angebotene Aktion, vollständiges Protokoll und **Nein**. Ein weiterer Test bestätigt, dass eine während eines anderen aktiven Auftrags getroffene MP4Box-Entscheidung erst beim nächsten Batch-Start ausgeführt wird.
- Die aktualisierte Prüffassung startete am vorgesehenen Ort und lud die dort mitgelieferte libmpv. 257 Build- und Laufzeitdateien wurden per SHA-256 abgeglichen. Der Hash der aktualisierten `CutAssistantNext.App.dll` ist `2C7DE9A8923BECF155D78016F2A276CAA43B8DC072FBB5DAB97E0D0EDF617494`. Die Nutzeranleitung wurde aktualisiert und das temporäre Arbeits- und Build-Verzeichnis nach Übernahme der Nachweise entfernt.

### Reproduzierter Katie-Fforde-Befund

Der native otr-can-Versuch mit Ralfs fünf Bereichen bestätigte eine interne Lücke in AAC-Tonspur 1 bei 48 kHz. Der vierte Behaltebereich enthält ab **01:33:36,810** eine fehlende Abdeckung von **1.920 Samples (40 ms)**. Erwartet waren 253.895.040 Samples, vorhanden waren 253.893.120. Die strenge Verarbeitung brach ab. Die Prüfung per SHA-256 bestätigte eine unveränderte Originalaufnahme. Die Ursache der fehlenden Abdeckung bleibt offen. Der vorherige Paketzeitstempelvergleich prüfte eine andere Ebene.

Der native Batch-Lauf der ersten Cluster-C-Prüffassung mit exakt übernommenen Schnittzeiten erreichte **Entscheidung erforderlich**. Er bot MP4Box an und begründete beide gesperrten Optionen. Die vorhandene AAC-Reparatur kann den Befund nicht vollständig durch die unterstützten Lücken von je 512 Samples erklären. Eine Spur-Abwahl scheidet bei der einzigen Tonspur aus. Der native Lauf endete ohne Ausgabefilm. Der Befund ist als `qa/katie-batch-befund.json` erhalten. Die ergänzte Entscheidungshilfe übernimmt bei diesem Befund rechnerisch 40 ms. Die persönliche Kontrolle des daraus erzeugten MP4Box-Films erfolgt im Rahmen der Abnahme.

## Persönliche Abnahme

1. **Katie Fforde:** Originalaufnahme und Ralfs Cutlist laden und mit otr-can einreihen. Im aktiven Batch-Fenster erscheint die Entscheidungshilfe mit **40 Millisekunden**, Filmname und **Mit MP4Box schneiden**. Mit **Technische Details** die Begründungen für die gesperrte AAC-Reparatur und Spur-Abwahl lesen. **Nein** schließt das Fenster. Der Auftrag bleibt unter **Entscheidung erforderlich** und lässt sich über **Audio-Entscheidung öffnen** erneut aufrufen. Weitere wartende Filme laufen weiter.
2. **Motorwechsel:** Sofern MP4Box angeboten wird, den Zielnamen im Protokoll prüfen, den Wechsel bestätigen und erst dann **Batch starten**. Ausgabe im Kontrollplayer auf Ton, Synchronität und Übergänge prüfen.
3. **Nachbearbeitung:** Einen noch nicht freigegebenen Schnitt mit **Cutlist überarbeiten** öffnen. Das mit einer lokalen Cutlist und einem nur für die Sitzung übernommenen Schnittstand prüfen. Die ursprünglichen Bereiche in Rot und Grün vergleichen. Eine Grenze ändern und mit freiem Ziel erneut einreihen. Nach einem fehlgeschlagenen Korrekturauftrag **Bisherigen Film wieder prüfen** wählen. Prüfen, dass die alte Ausgabe und das Fehlerprotokoll verfügbar sind.
4. **Einzelschnitt übernehmen:** Mit einem freien Namen schneiden. In der Batch-Zeile **Korrektur prüfen** wählen, die korrigierte Ausgabe persönlich prüfen und **Geprüfte Korrektur übernehmen** bestätigen. Die bisherige Ausgabe bleibt als Datei erhalten. Prüfen, dass nur die Korrektur freigegeben ist und Bewertung oder Upload nach den Regeln aus Cluster B höchstens einmal angeboten werden.
5. **Abbruch und zwei Monitore:** Einen Medienwechsel oder das Schließen von CAN mit ungesicherter Arbeit ablehnen. Anschließend die Überarbeitung bewusst beenden. Der frühere Film steht wieder in **Prüfen**, die ungesicherten Schnitte bleiben im Hauptfenster. Fokusübergabe und Rückkehr bei getrennten Bildschirmen kontrollieren.
