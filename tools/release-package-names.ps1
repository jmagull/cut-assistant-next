# One naming contract for packaging and publishing. FileVersion must contain all four numeric parts.
function Get-CanReleasePackageNames([string]$FileVersion) {
    if ($FileVersion -notmatch '^\d+\.\d+\.\d+\.\d+$') { throw "Invalid CAN file version: $FileVersion" }
    $actualVersion = [version]$FileVersion
    $prefix = "CutAssistantNext-$($actualVersion.ToString(3))-build$($actualVersion.Revision)"
    [pscustomobject]@{
        Setup = "$prefix-Setup.exe"
        Portable = "$prefix-Portable.zip"
    }
}