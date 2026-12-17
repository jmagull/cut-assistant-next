param(
    [Parameter(Mandatory)] [string] $Archive,
    [Parameter(Mandatory)] [string] $Work,
    [switch] $Test
)

$ErrorActionPreference = 'Stop'
if (Test-Path -LiteralPath $Work) {
    throw 'Für den Motorbuild einen neuen Arbeitsordner angeben.'
}
$expected = 'FBFDB1F7828A5292D9C1177C14E42FC9159C0A0271387D005075AC43146B1CE2'
if ((Get-FileHash -LiteralPath $Archive -Algorithm SHA256).Hash -ne $expected) {
    throw 'Bitte das freigegebene Basisquellarchiv otr-can 0.1.7 aus Cluster F verwenden.'
}
Expand-Archive -LiteralPath $Archive -DestinationPath $Work
$source = Join-Path (Resolve-Path -LiteralPath $Work).Path 'otr-can-0.1.7'

# The CAN package supplies the pinned base ZIP. These small, checked hooks keep
# the release and experimental modes on the identical upstream motor source.
function Set-MotorHook([string] $File, [string] $Anchor, [string] $Replacement) {
    $path = Join-Path $source $File
    $contents = [IO.File]::ReadAllText($path).Replace("`r`n", "`n")
    $Anchor = $Anchor.Replace("`r`n", "`n")
    $Replacement = $Replacement.Replace("`r`n", "`n")
    $first = $contents.IndexOf($Anchor, [StringComparison]::Ordinal)
    if ($first -lt 0 -or $first -ne $contents.LastIndexOf($Anchor, [StringComparison]::Ordinal)) {
        throw "Unerwarteter Motorquellstand in $File. Basisarchiv für 0.1.7 prüfen."
    }
    [IO.File]::WriteAllText($path, $contents.Replace($Anchor, $Replacement))
}

Set-MotorHook 'src/cutting/mod.rs' '    pub allow_eac3_reencode: bool,' @'
    pub allow_eac3_reencode: bool,
    pub copy_audio_packets: bool,
'@
Set-MotorHook 'src/main.rs' '        allow_eac3_reencode: bool,' @'
        allow_eac3_reencode: bool,
        /// Frame-accurate video with unchanged compressed audio packets (otr-can Light).
        #[arg(long, conflicts_with = "allow_eac3_reencode")]
        copy_audio_packets: bool,
'@
Set-MotorHook 'src/main.rs' @'
        verify_video,
        allow_eac3_reencode,
        input,
'@ @'
        verify_video,
        allow_eac3_reencode,
        copy_audio_packets,
        input,
'@
Set-MotorHook 'src/main.rs' @'
            full_video_verification: verify_video,
            allow_eac3_reencode,
'@ @'
            full_video_verification: verify_video,
            allow_eac3_reencode,
            copy_audio_packets,
'@
Set-MotorHook 'src/cutting/ffmpeg.rs' 'use anyhow::{anyhow, ensure};' @'
#[path = "audio_packet_copy.rs"]
mod audio_packet_copy;

use anyhow::{anyhow, ensure};
'@
Set-MotorHook 'src/cutting/ffmpeg.rs' '    let has_eac3 = metadata' @'
    if options.copy_audio_packets {
        info!("Stage 1/3: corrected video cutting for otr-can Light");
        video::cut(
            input.as_ref(),
            &video_file,
            &dir,
            intervals.clone(),
            metadata,
            options.full_video_verification,
        )?;
        return audio_packet_copy::mux(input.as_ref(), &video_file, output.as_ref(), &dir, intervals, metadata);
    }
    let has_eac3 = metadata
'@
Copy-Item -LiteralPath (Join-Path $PSScriptRoot 'audio_packet_copy.rs') -Destination (Join-Path $source 'src/cutting')
$manifest = Join-Path $source 'Cargo.toml'
if ($Test) {
    & cargo test --manifest-path $manifest --locked --offline --features experimental-aac-gap
    if ($LASTEXITCODE -ne 0) { throw "Motor-Tests fehlgeschlagen (Exitcode $LASTEXITCODE)." }
}
& cargo build --manifest-path $manifest --release --locked --offline --features experimental-aac-gap
if ($LASTEXITCODE -ne 0) { throw "Motorbuild fehlgeschlagen (Exitcode $LASTEXITCODE)." }
Get-Item -LiteralPath (Join-Path $source 'target/release/otr_can.exe')
