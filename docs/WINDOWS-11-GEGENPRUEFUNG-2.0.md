# Cut Assistant Next 2.0 – Gegenprüfung unter Windows 11

**Aktueller Build-77-Konsolidierungslauf vom 27.12.2026:** alle 2.708 Tests bestanden, einschließlich der vier ACL- und vormals fehlerhaften Prozessprüfungen sowie der sechs nativen MP4Box-Varianten. Die nachfolgenden Befehle und Ergebnisse dokumentieren die historischen Build-76-/Build-74-Paketbibliotheken; sie sind nicht als bereits erfolgte Prüfung eines finalen Build-77-Pakets zu lesen. [Aktueller technischer Nachweis](CAN-BUILD77-KONSOLIDIERUNG-20261227.md).

Der technische Paketbericht enthält die Ergebnisse der Entwicklungsumgebung. Ein unveränderter automatisierter Gegenlauf mit denselben Produktbibliotheken erhält eigene TRX-Dateien. Persönliche Befunde werden in der Tabelle am Ende erfasst.

## Vier offene NTFS-Fälle mit der endgültigen Prüffassung

Der persönliche Build-76-Gegenlauf vom 17.12.2026 bestätigte **4/4 NTFS-Tests und 3/3 Medienprozesstests**. Die Prüfsummen aller sieben Bibliotheken stimmen mit dem Programmdateimanifest überein. Der persönliche Gegenlauf vom 06.12.2026 für Build 74 ist als historischer Nachweis dokumentiert.

In einer regulären PowerShell-7-Sitzung unter Windows 11 ausführen. Für die Prüfung genügt ein normales Benutzerkonto. Der folgende Aufruf verwendet frisch entpackte Test- und Programmdateien aus Build 76 und vergleicht vorab die sieben gemeinsamen Produktbibliotheken per SHA-256.

```powershell
Set-Location 'C:\Users\joerg\Documents\GitHub\cut-assistant-next\artifacts\review-2.0.0-build76-20261217'
pwsh -NoProfile -File .\Test-Can20Gegenlauf.ps1 -AclOnly -ProductDir .\Portable -TestBin .\QA-Testbin
```

Der Lauf erwartet **ACL 4/4**. Er erfasst automatisches Cutlist-Speichern, Ausgabeziel sowie fehlenden Schreib- und Lesezugriff im Arbeitsordner. Die Tests setzen Zugriffsbeschränkungen auf neu angelegten Testordnern und stellen deren Ausgangszustand wieder her. Unter `Nachweise:` gibt das Skript den Ordner mit `ACL.trx` und `Bibliotheken.csv` aus. Bei einem abweichenden Ergebnis die erzeugten Dateien als Befund aufbewahren.

## Automatisierter Gegenlauf der sieben Fälle

Für **2.0.0.76** das Portable-ZIP und das QA-Testbinärarchiv aus `artifacts\review-2.0.0-build76-20261217` verwenden. Die obigen Beispielpfade setzen voraus, dass die ZIPs in `Portable` und `QA-Testbin` entpackt wurden. Ohne `-AclOnly` werden zusätzlich die drei Medienprozesstests ausgeführt. Den Ergebnisordner mit TRX und `Bibliotheken.csv` als Build-76-Nachweis aufbewahren.

In einer normalen Windows-11-x64-Sitzung mit .NET SDK 10 und PowerShell 7 ausführen. Für den Test genügen die Rechte des eigenen Windows-Benutzers. Das Arbeitsverzeichnis muss auf einem lokalen NTFS-Datenträger liegen.

In PowerShell zuerst in den Ordner mit dem 2.0-Paketsatz wechseln. Die ZIPs werden in einen frisch angelegten Pfad unter `%TEMP%` entpackt.

```powershell
dotnet --version
$qa = Join-Path $env:TEMP ('CAN-2.0-QA-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $qa | Out-Null
$product = Join-Path $qa 'Portable'
$tests = Join-Path $qa 'Testbin'
Expand-Archive -LiteralPath '.\CutAssistantNext-2.0.0-win-x64.zip' -DestinationPath $product
Expand-Archive -LiteralPath '.\CutAssistantNext-2.0.0-QA-Testbin.zip' -DestinationPath $tests
pwsh -NoProfile -File '.\Test-Can20Gegenlauf.ps1' -ProductDir $product -TestBin $tests
$LASTEXITCODE
```

Der Launcher vergleicht zuerst sieben Paketbibliotheken mit den Testkopien. Er setzt TEMP und TMP nur für seine eigenen Prozesse, führt die sieben ursprünglichen Tests mit ihren vorhandenen Timeouts aus und zeigt den separaten Ergebnisordner an. Erwartet sind `ACL.trx` mit **4/4**, `Medienprozesse.trx` mit **3/3**, alle mit Ausgang `Passed`, sowie Exitcode `0`. `Bibliotheken.csv` enthält den Hashabgleich. Beide TRX-Dateien und den Hashabgleich zum Paketbericht nehmen. Ergebnisse der Entwicklungsumgebung und persönliche Gegenläufe haben getrennte Protokolle.

## Persönliche Gegenprüfungen mit Testmaterial

Verwende eine Windows-11-VM mit Snapshot oder ein separates Testbenutzerprofil. So lassen sich Testordner in CAN einstellen, ohne die Werkzeugpfade und Ordner des Arbeitsprofils zu ändern. Erzeuge eine Quelle mit künstlichem Bild und Ton an einem neuen Pfad. `ffmpeg.exe` muss über PATH erreichbar sein. Alternativ im ersten Befehl den vollständig konfigurierten Pfad zur EXE einsetzen.

```powershell
$ffmpeg = (Get-Command ffmpeg.exe -CommandType Application).Path
$manual = Join-Path $env:TEMP ('CAN-2.0-Manuell-' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $manual | Out-Null
foreach ($name in 'Quelle','Cutlists','Ausgabe','TempLesen','TempSchreiben','Normal') {
    New-Item -ItemType Directory -Path (Join-Path $manual $name) | Out-Null
}
$movie = Join-Path $manual 'Quelle\CAN_Test_26.11.22_12-00_test_99_TVOON_DE.HD.mp4'
& $ffmpeg -hide_banner -v error -n -f lavfi -i 'testsrc2=size=320x180:rate=25' -f lavfi -i 'sine=frequency=400:sample_rate=48000' -t 8 -c:v libx264 -g 25 -pix_fmt yuv420p -c:a aac $movie
if ($LASTEXITCODE -ne 0) { throw 'Testfilm konnte nicht erzeugt werden.' }
Get-FileHash -LiteralPath $movie
```

### ACL 1–4

Die folgende Hilfsfunktion setzt eine ausdrücklich angegebene Sperre nur auf einem der vier gerade angelegten Prüfordner. Alle vier Testordner müssen echte Unterordner im neuen Prüflauf sein. Beim Verlassen des Prüfschritts stellt der `finally`-Block die vorher gelesene ACL wieder her. Die PowerShell-Sitzung bleibt bis zur Rücksetzung geöffnet.

```powershell
function Invoke-CanAclProbe {
    param(
        [Parameter(Mandatory)]
        [ValidateSet('Cutlists','Ausgabe','TempLesen','TempSchreiben')][string]$Name,
        [Parameter(Mandatory)][Security.AccessControl.FileSystemRights]$Rights
    )
    $folder = Get-Item -LiteralPath (Join-Path $manual $Name)
    if ($folder.Parent.FullName -ne $manual -or
        ($folder.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        ((Get-Item -LiteralPath $manual).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw 'Der ACL-Prüfordner liegt außerhalb des erzeugten Prüflaufs oder ist ein Verknüpfungsziel.'
    }
    $previous = Get-Acl -LiteralPath $folder.FullName
    $edited = Get-Acl -LiteralPath $folder.FullName
    $userSid = [Security.Principal.WindowsIdentity]::GetCurrent().User
    $rule = [Security.AccessControl.FileSystemAccessRule]::new(
        $userSid, $Rights, [Security.AccessControl.AccessControlType]::Deny)
    $edited.AddAccessRule($rule)
    try {
        Set-Acl -LiteralPath $folder.FullName -AclObject $edited
        Write-Host $folder.FullName
        Read-Host 'Jetzt CAN-Prüfschritt ausführen. Danach Eingabetaste für die Rücksetzung' | Out-Null
    }
    finally {
        Set-Acl -LiteralPath $folder.FullName -AclObject $previous
        if ((Get-Acl -LiteralPath $folder.FullName).Sddl -ne $previous.Sddl) {
            throw 'ACL wurde nicht vollständig wiederhergestellt.'
        }
    }
}

# Jeweils nur die zum aktuellen Prüfschritt passende Zeile ausführen.
Invoke-CanAclProbe -Name Cutlists -Rights CreateFiles
Invoke-CanAclProbe -Name Ausgabe -Rights CreateFiles
Invoke-CanAclProbe -Name TempLesen -Rights ListDirectory
Invoke-CanAclProbe -Name TempSchreiben -Rights CreateFiles
```

| Testfall | Persönliches Vorgehen | Erwartetes Ergebnis |
| --- | --- | --- |
| ACL 1 · Cutlist-Ziel | Testfilm öffnen. Für den Test den lokalen Cutlist-Prüfordner `Cutlists` als Speicherziel verwenden und während der Sperre eine neu erzeugte Test-Cutlist im betreffenden Arbeitsablauf speichern. | Verständliche Meldung zum Schreibzugriff. Im Zielordner befindet sich keine neu geschriebene Cutlist oder Prüfdatei. Nach Rücksetzung der ACL denselben Vorgang mit Testmaterial erneut ausführen. |
| ACL 2 · Ausgabeziel | Testfilm öffnen, einen Schnitt vorbereiten und `Ausgabe` als Zielordner wählen. Während der Sperre den Schnitt starten. | CAN weist auf den unbeschreibbaren Ordner hin. Es entsteht keine neue Ausgabe, und der separate Testfilm bleibt bytegleich. |
| ACL 3 · Arbeitsordner lesen | Unter **Einstellungen → Standardordner** den benutzerdefinierten Ordner `TempLesen` verwenden. Bei aktiver Sperre die Anzeige aktualisieren. | CAN meldet die Ordnergröße als unbekannt oder den Lesezugriff als fehlend. Null Bytes allein bilden eine verweigerte Messung nicht ab. Nach Rücksetzung lässt sich der Ordner wieder auslesen. |
| ACL 4 · Arbeitsordner schreiben | Unter **Einstellungen → Standardordner** `TempSchreiben` als benutzerdefinierten Arbeitsordner eintragen. `Normal` bleibt beschreibbares Ausgabeziel. Den Testschnitt bei aktiver Sperre starten. | CAN meldet den fehlenden Schreibzugriff frühzeitig. In Arbeits- und Ausgabeordner bleiben keine neuen Prüf- oder Ergebnisdateien zurück. Nach Rücksetzung ist der normale Testschnitt möglich. |

Überprüfe nach jeder Rücksetzung die betroffenen Ordner mit `Get-ChildItem -LiteralPath (Join-Path $manual 'Ausgabe') -Force` beziehungsweise dem jeweiligen Testordner. Den Quellhash nach Abschluss erneut mit `Get-FileHash -LiteralPath $movie` abfragen.

### Medienprozesse 1–3

Für den Abbruch einen synthetischen längeren Clip unter `$manual\Quelle` erzeugen, sofern der Achtsekundenclip für einen reproduzierbaren Abbruch zu kurz ist. Unter **Einstellungen → Standardordner** vor dem Schnitt `$manual\Normal` als Ziel und einen beschreibbaren temporären Prüfordner wählen. In den CAN-Werkzeugeinstellungen nur die Pfade des getrennten Testprofils verwenden.

| Testfall | Persönliches Vorgehen | Erwartetes Ergebnis |
| --- | --- | --- |
| Prozess 1 · Abbruch | Mit otr-can einen Testschnitt starten und abbrechen, während CAN einen Medienprozess als aktiv meldet. Den Log des Laufes und den unveränderten Testfilm prüfen. Falls im Log eine eindeutige Prozess-ID genannt wird, `Get-Process -Id <PID> -ErrorAction SilentlyContinue` verwenden. Ausschließlich die ID dieses Testlaufs prüfen. | CAN meldet den Abbruch und lässt in den Prüfordnern keine als fertig übernommene Ausgabe zurück. Der nachweislich zu diesem Aufruf gehörende Kindprozess ist beendet. Wenn die Zuordnung fehlt, den Teilbefund zur Kindprozessbeendigung offen lassen. |
| Prozess 2 · stdout, stderr und Fehlercode | Automatisierten Gegenlauf ausführen. Als ergänzende Bedienprüfung in den Werkzeugeinstellungen das reguläre FFmpeg prüfen. Im selben Testprofil anschließend die bekannte `ffprobe.exe` vorübergehend als FFmpeg auswählen und den Funktionscheck wiederholen. Werkzeugpfad nach dem Test zurückstellen. | Reguläres FFmpeg besteht die Werkzeugprüfung. Der untaugliche Kandidat wird als fehlerhaft ausgewiesen. Die getrennte Erfassung beider Streams und des Exitcodes nach dem automatisierten Test beurteilen, sofern im UI nur eine Zusammenfassung erscheint. |
| Prozess 3 · umfangreiche Ausgabe | Automatisierten Gegenlauf ausführen. Ergänzend unter den Werkzeugeinstellungen die vorhandenen Funktionschecks mit gültigen Werkzeugen auslösen und die Navigation während des Prüflaufs sowie die Ergebnisse beobachten. | Die Checks kehren zurück und liefern ein nachvollziehbares Ergebnis. Ob die ursprüngliche große Ausgabe auf beiden Streams vollständig gelesen wird, steht im gezielten automatisierten Gegenlauf. Die Bedienprüfung allein belegt diesen Grenzfall nicht. |

Bei jedem Medienbefund Konsolenausgabe, CAN-Protokoll oder Screenshot mit Bezug auf den künstlichen Testfall erfassen. Keine Zugangsdaten oder privaten Aufnahmen in die Nachweise übernehmen.

## Protokoll der persönlichen Gegenprüfung

Datum, Windows-11-Build, PowerShell-Version, Paket-SHA-256 und verwendete Testwerkzeugversionen vor dem Lauf eintragen.

| Testfall | Vorgehensweise oder Abweichung | Erwartet | Tatsächlicher Befund und Nachweis |
| --- | --- | --- | --- |
| ACL 1 · Cutlist-Ziel | Wie oben | Schreibsperre erkannt und temporäre Dateien geprüft | Offen |
| ACL 2 · Ausgabeziel | Wie oben | Schreibsperre erkannt und Quelle erhalten | Offen |
| ACL 3 · Arbeitsordner lesen | Wie oben | Fehlende Größenmessung ausgewiesen | Offen |
| ACL 4 · Arbeitsordner schreiben | Wie oben | Schnittstart kontrolliert abgewiesen | Offen |
| Prozess 1 · Abbruch | Wie oben | Kontrolliertes Ende und nachweislich beendeter Testprozess | Offen |
| Prozess 2 · Werkzeugfehler | Wie oben | Gültiges Werkzeug erkannt und Fehler verständlich ausgewiesen | Offen |
| Prozess 3 · Werkzeugfunktion und Rückkehr | Wie oben | Prüfung endet und Oberfläche bleibt bedienbar | Offen |

Persönliche Ergebnisse werden separat als **bestanden**, **fehlgeschlagen** oder **offen** protokolliert. Ein persönlicher Befund ändert die Zähler und Ergebnisse der ursprünglichen automatisierten Testläufe nicht.
