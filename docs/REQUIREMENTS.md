# Anforderungen

## Ergänzte Anforderungen – lokale Entwicklung 1.0.3, 03.11.2026

**03.11.2026 – eingefrorener Entwicklungsstand CAN 1.0.3, Buildzähler 48.** Gemeinsame Server-/Lokal-Cutlist-Tabelle, Rot/Entfernen und Grün/Behalten mit dynamischer Vorschau sowie Standard / Power-User 1 / Power-User 2 einschließlich Buttonausrichtung sind umgesetzt. Letzter technischer Stand: **1.728/1.728 Tests**, Release-Build ohne Warnungen/Fehler. Quellstand und Dokumentation werden auf Nutzerauftrag committet und gepusht; keine neuen Pakete und keine Veröffentlichung ohne gesonderte Freigabe. Öffentlich bleibt der dokumentierte stabile Stand **CAN 1.0.2 Build 48**. [Freeze und Prüfgrenzen](FREEZE-1.0.3-20261103.md).

[Entwicklungsnotizen 1.0.3](RELEASE-NOTES-1.0.3.md) · [Cutlist-Tabelle](CUTLIST-TABELLE-IMPLEMENTIERUNG-20261103.md) · [Schnittmodi und Vorschau](SCHNITTMODI-TIMELINE-20261103.md).

- Erwarteten lokalen Cutlist-Namen aus der gemeinsamen vorhandenen Namensregel bilden: vollständiger Originaldateiname plus `.cutlist`. Ausschließlich eingerichtetes Cutlist-Verzeichnis und Filmverzeichnis prüfen; keine Rekursion oder Ähnlichkeitssuche.
- Alle Server- und lokalen Treffer in einer Tabelle ohne Vorauswahl anbieten. Gleicher Name bedeutet nicht gleicher Inhalt; bytegleiche lokale Treffer zusammenfassen, Unterschiede getrennt sichtbar halten.
- Fertige gültige und begonnene gültige Cutlists verwendbar halten; technische Beschädigung gesondert prüfen. Fertigstellung nicht aus Anzahl oder Lage von Schnitten ableiten.
- Eigene lokale Datei durch Quellenwahl, Ablehnung und Download unverändert lassen. Bestehende aktuelle Arbeit vor Ersetzen bestätigen; spätere Dateiüberschreibung gesondert entscheiden. Keine Quellmischung oder automatische Bevorzugung.
- Rot/Entfernen als Standard und Grün/Behalten als dauerhafte alternative Editorbedienung; Einstellung gilt erst für den nächsten Film.
- Offenen Anfang fest anzeigen, Vorschau zwischen Anfang und aktueller Sliderposition ohne Planänderung aktualisieren; gültiges Ende übernimmt, Esc verwirft nur die offene Markierung.
- Unmarkierte grüne Bereiche nicht im Editor ergänzen. Vor Speichern/Schneiden nur grüne Ausgabe mit Anzahl/Dauer und Weglassen unmarkierter Teile bestätigen. Offener Anfang verhindert Speichern in beiden Modi.
- Bestehende Tabellen-/Kanten-/Lupenfunktionen wiederverwenden. Kanonische Entfernungspläne, Motoren, Klebecenter und Cutlist-Dateiformat erhalten; keine zusätzliche Projektdatei.

Umsetzung und Grenzen: [gemeinsame Tabelle](CUTLIST-TABELLE-IMPLEMENTIERUNG-20261103.md), [Schnittmodi](SCHNITTMODI-TIMELINE-20261103.md). Die folgenden POC- und früheren Anforderungen bleiben als Grundlage erhalten.

**Umsetzungsstand 27.10.2026: CAN 1.0.2 Build 41.** Die nachfolgenden POC-0.1-Anforderungen sind die ursprüngliche Grundlage, keine aktuelle Versionsbezeichnung. [Projektstand](AKTUELLER-STAND.md).

## Ergänzte Anforderungen

- Windows 11 x64, .NET 10/WPF, libmpv 0.41.0, ffprobe, MP4Box und optional otr-can 0.1.6 ohne DirectShow.
- Zwei fertige MP4-Dateien vollständig im Klebecenter wählen; Reihenfolge vor Tonspurwahl, eine bewusst gewählte Spur je Teil, keine Vorab-Einzelkopie.
- Kompatibles H.264-Video unverändert übernehmen; gewählten AAC-/AC-3-Ton streng prüfen und samplegenau zu einer einmal durchgehend kodierten AAC-LC-Spur verbinden.
- Exakte Quell-/Ausgabezeit-, Paket- und Sampleprüfung; sicherer Abbruch, Original-/Zieldateischutz, vorhandener Kontrollplayer mit tatsächlicher Klebestelle und drei Sekunden Vorlauf.
- Grenzen sichtbar: genau zwei Teile, passende Kanäle/Abtastraten und Zeitstruktur; keine allgemeine Reparatur oder Video-Neukodierung.
- Paketquellen/Prüfsummen passen zum Build; Voraussetzungstext und tatsächliche Motor-EXE weisen dieselbe Version aus. Ungeprüfte Installationsvarianten nicht als abgenommen ausgeben.

[Grenzen](KLEBECENTER-20261027.md), [Versionen](VERSIONEN.md).

## Muss-Anforderungen POC 0.1

- Windows-11-x64-Anwendung
- moderne WPF-Oberfläche
- MP4-Dateien sowie OTR-Dateien mit tatsächlichem MP4-Inhalt und Dateiendung `.avi` über Dateidialog öffnen
- Video im Hauptfenster wiedergeben
- Play/Pause
- Zeitleiste und Zeitangaben
- Einzelbild vorwärts und rückwärts
- Lautstärkeregelung
- Tastatursteuerung für Play/Pause und Einzelbildnavigation
- Schnittanfang und Schnittende an der aktuellen Videoposition setzen
- mehrere zu entfernende Schnittbereiche verwalten
- vorhandene Schnittbereiche auswählen, korrigieren und löschen
- Schnittbereiche proportional auf einer eigenen Timeline darstellen
- aus den zu entfernenden Schnittbereichen komplementäre Behaltebereiche für klassische Cutlists erzeugen
- klassische Cutlists mit `[General]`-, `[CutN]`- und `[Info]`-Bereichen erzeugen
- Cutlist-Metadaten wie vorgeschlagenen Filmnamen, Autor, Benutzerkommentar und technische Hinweise abbilden
- Namensbildung für Cutlists über eine konfigurierbare Namensmaske ermöglichen
- erzeugte Cutlists lokal als `.cutlist`-Datei speichern
- Erfassungs- und Korrekturmodus klar voneinander trennen
- zuletzt verwendete Fenstergröße und maximierten Zustand wiederherstellen
- Medieninformationen über ffprobe
- Logdatei mit verständlichen Fehlermeldungen
- keine DirectShow-/DSPack-Abhängigkeit
- keine installierten Codec-Pakete erforderlich

## Qualitätsanforderungen

- reproduzierbarer Release-Build
- keine blockierte Oberfläche bei Medienoperationen
- saubere Ressourcenfreigabe
- verständliche Meldung bei fehlendem mpv oder ffprobe
- keine fest codierten Benutzerpfade
- keine fest codierten Installationspfade für spätere Schnittmotoren
- Cutlist-Zeit- und Zahlenwerte kulturunabhängig serialisieren
- erzeugte Cutlists als UTF-8 ohne BOM mit CRLF-Zeilenenden schreiben
- Unit-Tests für testbare Fachlogik
- manueller Test mit mindestens drei OTR-MP4-Dateien

## Veröffentlichter Stand Build 41

CAN 1.0.2 Build 41 mit otr-can 0.1.6 veröffentlicht. Nach erfolgreichem Kleben werden bekannte Arbeitsdateien, Erfolgsprotokoll und leerer Arbeitsordner bereinigt; Fehler/Abbruch erhalten Diagnose. Gesperrte oder fremde Inhalte werden gemeldet und erhalten. [Veröffentlichungsnachweis](RELEASE-1.0.2-PUBLISHED-20261027.md).
