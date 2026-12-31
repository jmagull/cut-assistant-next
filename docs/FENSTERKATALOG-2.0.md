# Cut Assistant Next 2.0 – Fensterkatalog (Stand Build 79)

Die 28 größenveränderbaren Fenster bilden 29 gespeicherte Rollen. Der Script-CAN-Katalog verwendet eine Fensterklasse für zwei Rollen. Jede Rolle speichert Normalgröße, Bildschirmposition und den letzten normalen oder maximierten Zustand im gemeinsamen Setup- und Portable-Benutzerprofil. Die Kennungen bleiben bei Änderungen an Beschriftungen oder Klassennamen gültig.

Die Dateien liegen in `%LOCALAPPDATA%\Cut Assistant Next\Settings`. Für die neun bereits in Build 71 gespeicherten Fenster wurden die vorhandenen Dateinamen übernommen. Das Hauptfenster und der Skripteditor behalten zusätzlich ihre bisherigen Wiedergabe- beziehungsweise Layoutwerte.

Der Tastenkürzel-Dialog speichert ab Build 77 auch seine vier tatsächlich dargestellten Spaltenbreiten in `shortcut-window-settings.json`, getrennt von der Belegungsdatei `shortcuts.json`. Die frühere feste Vorschaltabfrage zum Bewerten/Ohne Bewertung fortfahren entfällt, die drei unten aufgeführten Ausnahmen bleiben.

| Fensterrolle | WPF-Klasse | Kennung | Einstellungsdatei |
| --- | --- | --- | --- |
| Hauptfenster | `MainWindow` | `window` | `window-settings.json` |
| Tonspur nach Schnittfehler auswählen | `AacEmergencyDialog` | `aac-emergency-window` | `aac-emergency-window-settings.json` |
| Darstellung und Schnittbearbeitung | `AppearanceSettingsDialog` | `appearance-window` | `appearance-window-settings.json` |
| Audioproblem erkannt (otr-can) | `AudioMp4BoxFallbackDialog` | `audio-recovery-window` | `audio-recovery-window-settings.json` |
| Tonspur für Filmteile auswählen | `AudioTrackCopyDialog` | `audio-track-copy-window` | `audio-track-copy-window-settings.json` |
| Batch-CAN · Schnittaufträge | `BatchCutWindow` | `batch-window` | `batch-window-settings.json` |
| Auto-Batch-CAN · Filmübersicht | `AutoBatchSelectionWindow` | `auto-batch-selection-window` | `auto-batch-selection-window-settings.json` |
| Credits und Dank | `CreditsDialog` | `credits-window` | `credits-window-settings.json` |
| Schnittanwendung | `CutApplicationSettingsDialog` | `cut-application-settings-window` | `cut-application-settings-window-settings.json` |
| Schneiden abgeschlossen | `CutCompletionDialog` | `cut-completion-window` | `cut-completion-window-settings.json` |
| Schneiden · Namens- und Ausgabeoptionen | `CutOutputDialog` | `cut-output-window` | `cut-output-window-settings.json` |
| Kontrollplayer | `CutReviewWindow` | `cut-review-window` | `cut-review-window-settings.json` |
| Cutlist erzeugen | `CutlistGenerationDialog` | `cutlist-window` | `cutlist-window-settings.json` |
| Cutlist bewerten | `CutlistRatingDialog` | `cutlist-rating-window` | `cutlist-rating-window-settings.json` |
| Cutlists für diesen Film | `CutlistSearchResultsDialog` | `cutlist-search-results-window` | `cutlist-search-results-window-settings.json` |
| Cutlist-Einstellungen | `CutlistSettingsDialog` | `cutlist-settings-window` | `cutlist-settings-window-settings.json` |
| FFmpeg-Werkzeuge | `FfmpegSettingsDialog` | `ffmpeg-window` | `ffmpeg-window-settings.json` |
| Frame-Lupe | `FrameLoupeDialog` | `frame-loupe-window` | `frame-loupe-window-settings.json` |
| Klebecenter | `JoinDialog` | `join-window` | `join-window-settings.json` |
| Video vorbereiten und schneiden · Fortschritt und Protokoll | `Mp4BoxProgressDialog` | `cut-progress-window` | `cut-progress-window-settings.json` |
| Script-CAN · Skriptauswahl | `NamingScriptCatalogDialog` | `naming-script-catalog-picker-window` | `naming-script-catalog-picker-window-settings.json` |
| Script-CAN · Namensskript bearbeiten | `NamingScriptEditorDialog` | `naming-script-window` | `naming-script-window-settings.json` |
| Klassische Namensmaske | `NamingSettingsDialog` | `naming-window` | `naming-window-settings.json` |
| OTR-CAN-Werkzeuge | `OtrCanSettingsDialog` | `otr-can-window` | `otr-can-window-settings.json` |
| Tastenkürzel | `ShortcutSettingsDialog` | `shortcut-window` | `shortcut-window-settings.json` |
| Standardordner | `VideoFolderSettingsDialog` | `video-folders-window` | `video-folders-window-settings.json` |
| Video-Informationen | `VideoInformationDialog` | `video-information-window` | `video-information-window-settings.json` |
| Spotlight-CAN im CAN-Host | `SpotlightCan.App.MainWindow` | `spotlight-window` | `spotlight-window-settings.json` |
| Script-CAN · Skriptverwaltung | `NamingScriptCatalogDialog` | `naming-script-catalog-manage-window` | `naming-script-catalog-manage-window-settings.json` |

## Begründete Ausnahmen mit fester Größe

| Dialog | WPF-Klasse | Begründung |
| --- | --- | --- |
| Batch-CAN · offene Aufträge | `BatchExitDialog` | Kurze Bestätigung vor dem Beenden bei offenen Aufträgen. |
| Kurzer Behaltebereich am Videoende | `CutlistEndFragmentDialog` | Sicherheitsabfrage für einen konkreten Schnittbefund. |
| Frame-Lupe einstellen | `FrameLoupeSettingsDialog` | Kompaktes Einstellungsformular für die Startweite der halbierten Suche. |

[Architektur](ARCHITECTURE.md) · [Benutzerhandbuch](NUTZERANLEITUNG.md) · [Windows-11-Abnahme](WINDOWS-11-ABNAHME-2.0.md)
