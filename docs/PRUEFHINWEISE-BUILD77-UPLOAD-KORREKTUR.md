# Build 77 – erneuter Upload korrigierter eigener Cutlists

27.12.2026 · Unveröffentlichte Prüffassung 2.0.0.77 · Basis `6fc31724b7a656e0ecb023d9337a8250ae38ad5d`.

## Persönliche Abnahmen und Auftrag

Der Anwender hat das Batch-CAN-Tableau (einschließlich Spalte „Erledigt“, farblicher Kennzeichnung, blauer Auswahlfarbe, erweiterter Statuszeile und neutraler Zustände) persönlich abgenommen. Keine weiteren optischen Änderungen. B7/B8 bleiben abgenommen. Für die Upload-Korrektur sind ausdrücklich sowohl geänderte Schnittgrenzen als auch bewusst korrigierte Cutlist-Angaben freigegeben, letztere auch am bereits freigegebenen passenden Film in „Erledigt“. Am 27.12.2026 bestätigte der Anwender die persönlich erfolgreich getestete Upload-Korrektur als abgenommen; einzelne nicht ausdrücklich berichtete Varianten werden nicht als persönlich geprüft ausgewiesen.

## Technische Ursache und Korrektur

- `CutlistUploadHistory.PublishedStand` fasste Serverkonto, Aufnahmename, Dateigröße und normalisierte Behaltebereiche zusammen. Diese Identität ist für B3 (bereits veröffentlichte Schnittbereiche) weiterhin richtig, reicht aber nicht zur Unterscheidung einzelner fachlicher Fassungen. `MainWindow.BatchCut` schloss deshalb bei `publication.Published` einen erneuten Upload bereits vor der genaueren Prüfung aus. Zusätzlich war der Upload-Kandidat ausschließlich der beim Einreihen erfasste Stand; ein späterer erfolgreicher lokaler Speichervorgang konnte ihn nicht aktualisieren.
- Neue fassungsbezogene Kennung: bisheriger Aufnahme-/Server-/Schnittschlüssel plus normalisierte veröffentlichte Angaben (Filmtitel, Kommentar, eigene Qualitätsangabe, EPG-/Inhalts- und Fehlerangaben). Technische Erstellungs-/Werkzeugversion, bloße lokale Umbenennung, äquivalente Aufteilung angrenzender Bereiche, Author-Wechsel allein und Rand-Leerzeichen lösen keinen neuen Upload aus. Ein nach bestätigtem Upload gespeicherter Fassungsschlüssel verhindert erneuten Versand derselben Fassung; der bisherige Schnittbereichsnachweis bleibt getrennt erhalten.
- Der vorhandene bestätigungspflichtige neue Upload verwendet weiterhin nur einen gesicherten Payload. Der alte Servereintrag wird weder aktualisiert noch gelöscht. Der Serverkontoschutz und der Sperrmechanismus vor dem Versand bleiben erhalten. Im Batch wird je erfolgreicher Fassung einmal gezählt, nicht nach Auswahl, Versuch, Abbruch oder Fehlschlag. Keine automatische Übertragung; eine unklare Serverantwort sollte vor einem erneuten Versuch auf dem Server kontrolliert werden.
- Ältere Historie: Bereichsnachweise allein enthalten keine genaue Metadatenfassung. Unbekannte bzw. unveränderte historische Fassungen bleiben daher gesperrt. Beim bewusst erfolgreichen Speichern einer nachweislich eigenen, fachlich geänderten Fassung mit bekannter eigener Vorgänger-Cutlist wird innerhalb dieses Bereichsnachweises nur die konkrete Revision als Angebot zugelassen, der bekannte vorige lokale Stand bleibt gesperrt. Der vorhandene Bestätigungsdialog weist auf den älteren Nachweis hin, weil nicht rückwirkend beweisbar ist, welche Metadaten damals auf dem Server standen. Ohne vorliegenden eigenen Vorgänger keine pauschale Entsperrung. Für neue Uploads besteht der genaue Fassungsnachweis.
- Nach erfolgreichem CAN-Speichern wird der optionale Upload-Kandidat am passenden fertigen Auftrag aktualisiert, nur bei übereinstimmender Originalaufnahme (Pfad und erfasste Identität), Größe, Behaltebereichen und eigener nachgewiesener Herkunft. Unveränderte fremde Ursprungsbereiche bleiben ausgeschlossen. Zu überarbeitende, fehlgeschlagene oder nicht passende Ausgaben werden nicht umgewidmet. Metadatenkorrektur verändert die persönliche Freigabe nicht; die geänderten Schnittgrenzen brauchen einen neuen erfolgreich geschnittenen und ausdrücklich persönlich freigegebenen Auftrag. Der Batch-Auftrag und seine Schnittlogik bleiben unverändert.
- Der direkte manuelle Upload verwendet dieselben Fassungsnachweise, ohne eine neue Erlaubnis zum erneuten Hochladen unveränderter fremder Schnittbereiche einzuführen. Die serverseitige API bleibt unverändert. Keine Änderung an der Tableau-Gestaltung, Bewertung, Sammelfreigabe oder Schnittmotoren.

## Persönliche Kurzabnahme (nur normale Arbeitsabläufe)

1. Eine eigene, bereits veröffentlichte Cutlist verwenden. Unveränderte Fassung: Status „Cutlist hochgeladen“, keine erneute Übertragung angeboten.
2. Titel oder Kommentar bewusst ändern und die Cutlist geschützt speichern. Bei unveränderten Schnittgrenzen am zugehörigen bereits freigegebenen Film in „Erledigt“ muss „Cutlist geändert – Upload möglich“ erscheinen. Nur wenn eine echte Korrektur veröffentlicht werden soll, die vorhandene Uploadbestätigung bejahen. Bei älteren Nachweisen die korrigierte Fassung vorher auf dem Server kontrollieren. Nach Erfolg wieder „Cutlist hochgeladen“, Sitzungszähler +1; derselbe Stand bleibt gesperrt. Kein künstlicher Test-Upload erforderlich. Bei Nein bleibt der Stand uploadfähig, ohne Transfer.
3. Bei einer tatsächlich notwendigen Schnittkorrektur die geänderten Schnittgrenzen speichern, neuen Film korrekt schneiden und persönlich freigeben. Erst dann darf die neue Fassung hochgeladen werden. Alter Film und bisheriger Servereintrag bleiben erhalten. Nicht vorbereitete Sonderfälle müssen nicht künstlich erzeugt werden.

## Technische Prüfergebnisse

| Prüfung | Ergebnis |
| --- | --- |
| Release-Build 2.0.0.77 | Bestanden, 0 Fehler; 7 bekannte NU1900-Warnungen (NuGet-Sicherheitsdatenquelle nicht erreichbar) |
| Gezielte Tests | **156/156 bestanden**, 0 fehlgeschlagen, 0 übersprungen (Upload-Historie, eigene/fremde Cutlists, Auftrags- und Cutlist-Zuordnung, B3/B9, B7/B8, Tableau, Korrektur und Serveraktionen) |
| Erster Teststart | Von der Ausführungsumgebung wegen möglicher externer Visual-Studio-Telemetrie blockiert; kein vollständiger TRX-Nachweis. Nicht als bestanden gewertet. Lokaler Abschlusslauf mit explizit deaktivierter CLI-/VSTest-Telemetrie ohne Restore erfolgreich. |
| Vollständiger Regressionstest | Nicht erneut durchgeführt (gezielte Tests beauftragt); früherer vollständig grüner Gesamtregressionsnachweis bleibt offen. |
| Persönliche Abnahme der Upload-Korrektur | Vom Anwender am 27.12.2026 als erfolgreich bestätigt und abgenommen. Keine echten Server-Uploads oder Bewertungen für automatisierte Tests ausgelöst. |

Neue Prüfungen: eigene Metadaten- und Schnittkorrektur, gleichbleibende / bereits erfolgreiche Fassungen, Serverkonto, fremde Herkunft, alte Bereichshistorie einschließlich ausdrücklicher Änderung und Rückkehr zum alten Stand, äquivalente Bereiche und technische Metadaten, Wiedererkennen nach Neustart, keine Umwidmung bei abweichender Aufnahme/Behaltebereichen, persönlicher Freigabestatus, Zuordnung einer später gespeicherten Cutlist, Abbruch und fehlgeschlagener Upload, korrekte drei getrennte Erfolge in einer Sitzung. Vorhandene Tests sichern B7/B8 und das Tableau weiter ab.

Lokale Portable-Prüffassung, ZIP, Git-Bundle und SHA-256-Nachweise unter `artifacts/prueffassung-2.0.0-build77-upload-korrektur`. EXE: `Portable\CutAssistantNext.App.exe`. Build 76, main und GitHub-Veröffentlichung bleiben unverändert; kein weiterer Checkout.
