# CAN 2.0 – Build 79 – C4: Vorhandene Cutlist bearbeiten

Stand 30.12.2026. Entwicklungsbasis e22a38fb85fc5f6b31c099944c5b35a1aee69617, Branch can/build79-cluster-a-batch. C4 am 30.12.2026 im dokumentierten Umfang persönlich abgenommen; A1–A7, B und C3 sind bereits im dokumentierten Umfang persönlich abgenommen.

## Bedienung

- Im Hauptfenster wechselt die bestehende Schaltfläche von „Cutlist erzeugen“ auf „Cutlist bearbeiten“, wenn eine passende eigene lokale Cutlist zum unveränderten Schnittplan vorliegt. Bei verändertem Schnittplan wird wieder der Erzeugungsablauf angeboten.
- In Batch-CAN erscheint „Cutlist bearbeiten …“ bei einem einzeln ausgewählten, erfolgreich geschnittenen eigenen Auftrag in „Prüfen“ oder „Erledigt“. Die bisherige „Cutlist überarbeiten“-Funktion für Schnittkorrekturen bleibt getrennt.
- Der bekannte Dialog übernimmt Autor, vorgeschlagenen Filmnamen, Eigenbewertung, Kommentar, EPG-Fehler, tatsächlichen Inhalt, alle Fehlerkennzeichnungen und Fehlerbeschreibung. C3-Schnellbausteine stehen zur Verfügung; die Auswahl des Schnittmotors ist im Bearbeitungsmodus ausgeblendet.
- „Cutlist speichern“ ändert ausschließlich redaktionelle Angaben in der lokalen Original-Cutlist; unbekannte Zeilen und Abschnitte, Zeit-/Framewerte sowie General-Metadaten bleiben erhalten. Geänderte mehrzeilige Eingaben werden als einzeilige INI-Werte gespeichert; nicht darstellbare Zeichen in älteren Codepages werden nicht still ersetzt. Kein erneuter Filmschnitt, keine Änderung der persönlichen Freigabe und keine Umbenennung. Abbrechen schreibt nichts.
- Erfolgreiches Speichern zeigt die bekannte dezente Statusmeldung. Kein zusätzlicher Bestätigungsklick. Exakte Aufnahmezuordnung, Größe, Schnittstand, Herkunft und unveränderte lokale Datei werden erneut geprüft; veränderte oder geschützte Dateien werden nicht überschrieben. Ältere lokale Dateien ohne CAN-Eigentumsnachweis sind nur entsprechend der vorhandenen lokalen Überschreibregel bearbeitbar; dadurch entsteht keine neue Upload-Berechtigung.

## Serververhalten

Die vorhandene cutlist.at-Schnittstelle in CutlistServerClient sendet einen Multipart-Upload und erwartet eine Cutlist-ID als Ergebnis. Eine dokumentierte Möglichkeit zum gezielten Aktualisieren einer bereits existierenden Server-ID konnte weder im vorhandenen Client noch durch die Recherche zur öffentlichen Schnittstelle bestätigt werden. Daher wird kein nicht verifizierter Update-/Löschaufruf implementiert. Die bisherige Versions- und Duplikatprüfung bleibt erhalten: eine tatsächlich geänderte veröffentlichbare Fassung (z. B. Titel/Kommentar, Bewertung, Fehlerangaben) kann nach ausdrücklicher Zustimmung erneut hochgeladen werden; frühere Serverfassungen bleiben erhalten. Eine reine Änderung des Autorennamens löst gemäß vorhandener Versionsregel keinen zusätzlichen Upload aus. Die Upload-Historie, Sitzungszähler und Freigabe werden getrennt behandelt. Keine Test-Uploads auf den Realserver.

## Technische Nachweise

- Release-Build 2.0.0.79: 0 Fehler, 0 Warnungen, Exitcode 0; ohne Restore, NuGetAudit=false, CLI-Telemetrie deaktiviert. Ein erster Buildaufruf wurde durch die Umgebung wegen Telemetrie nicht freigegeben; nach expliziter Deaktivierung erfolgreich.
- Erster C4-Testlauf: 1/6 bestanden; eine ungültige leere Namensvorlage in der Testfixture wurde korrigiert.
- Zweiter gezielter Lauf: 3/7 bestanden; Windows verweigerte das atomare Ersetzen bei noch gehaltenem Lesehandle. Korrektur: Leseprüfung vor Ersetzung, atomarer Austausch mit Backup und Abgleich der ersetzten Datei, Konfliktbehandlung.
- Korrigierter gezielter Lauf: 7/7 bestanden (6 C4-Fälle einschließlich Datenübernahme, Abbruch, UTF-8 mit/ohne BOM, Windows-1252, Fremd-/Identitäts- und Änderungsschutz, unveränderte Datei, geänderter Upload; 1 erweiterter Batch-Test mit Erledigt-Status, Auswahl, falscher Zuordnung, veraltetem Upload und Sitzungszählern).
- Gezielte Regression: **789/789 bestanden** (703 App, 80 Cutlists, 6 Core), 0 Fehler, 0 übersprungen; die gezielten Tests sind darin enthalten, nicht zusätzlich addiert. TRX in Nachweise. Keine vollständige Release-Regression.
- Keine Änderung an MP4Box, otr-can oder otr-can Light. Keine Installation oder Veröffentlichung.

## Kompakte persönliche Abnahme

1. Eigene lokale Cutlist laden: „Cutlist bearbeiten“ erscheint. Autor, Filmname, Bewertung, Kommentar, Fehlerangaben und Schnellbausteine überprüfen.
2. Kommentar/Titel ändern und speichern: dezente Erfolgsmeldung, erneut öffnen und Änderungen kontrollieren; Schnittbereiche unverändert. Kein neuer Schnitt.
3. Erneut bearbeiten, Änderung vornehmen und „Abbrechen“ wählen; bisherige Angaben bleiben erhalten. Bei fremder oder alternativer Vorlage keine redaktionelle Bearbeitung der geschützten Vorlage anbieten.
4. Einen eigenen geschnittenen Auftrag in Batch-CAN persönlich freigeben, in „Erledigt“ auswählen, Cutlist bearbeiten. Der Film bleibt freigegeben, die Datei unverändert; erneutes Öffnen zeigt die gespeicherten Angaben.
5. Optional: bereits veröffentlichte eigene Cutlist in „Erledigt“ redaktionell ändern. „Cutlist geändert – Upload möglich“ und unveränderte Freigabe prüfen. Nur falls gewünscht ausdrücklich hochladen; Erfolgsstatus/Sitzungszähler prüfen. Keine doppelte Veröffentlichung einer unveränderten Fassung.

C4 am 30.12.2026 im persönlich bestätigten Umfang erfolgreich abgenommen: Hauptfenster (Kommentar speichern, Video-Wechsel, Abbruch) und Batch-CAN (Praxisablauf insgesamt erfolgreich). Die nicht einzeln bestätigten Prüfpunkte werden nicht als persönlich bestanden gewertet. [Abschlussnachweis](ABNAHMESTAND-BUILD79-C4-ABSCHLUSS-20261231.md). Die vollständige Release-Regression und finale Setup-/Paketabnahme bleiben separat offen. C5 bleibt zurückgestellt.

Portable-Prüffassung: artifacts/prueffassung-2.0.0-build79-c4/Portable/CutAssistantNext.App.exe.
## Paket- und Integritätsprüfung

- Vorgänger-Portable 688/688 SHA-256 bestätigt. 106 Dateien im Werkzeugverzeichnis, drei CAN-Kernbibliotheken und vier libmpv-Bibliotheken byteidentisch. Programmdateiversion 2.0.0.79, Produktversion 2.0.0+build.79.
