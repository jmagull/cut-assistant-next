; Release packages; compile from a verified publish directory.
#ifndef CanPublishDir
  #error CanPublishDir is required
#endif
#ifndef CanOutputDir
  #error CanOutputDir is required
#endif
#ifndef CanVersion
  #error CanVersion is required
#endif
#ifndef CanBuildNumber
  #error CanBuildNumber is required
#endif
#ifndef CanCandidate
  #error CanCandidate is required
#endif

#define ShowCandidate (CanCandidate != "")

[Setup]
#ifdef CanIsolatedReview
#ifdef CanReviewAppId
AppId={#CanReviewAppId}
#else
AppId={{53dc2a98-3480-4ba3-b59d-f0826513e6d8}
#endif
UsePreviousGroup=no
#else
AppId={{cdcdaf11-d631-4f81-b1d0-b50ea6ac606d}
#ifdef CanDisplayVersion
UsePreviousGroup=no
DisableProgramGroupPage=yes
#endif
#endif
AppName=Cut Assistant Next
AppVersion={#CanVersion}.{#CanBuildNumber}
VersionInfoVersion={#CanVersion}.{#CanBuildNumber}
VersionInfoProductVersion={#CanVersion}.{#CanBuildNumber}
#ifdef CanIsolatedReview
AppVerName=Cut Assistant Next
DefaultDirName={autopf}\Cut Assistant Next Build {#CanBuildNumber}
#ifdef CanReviewGroup
DefaultGroupName={#CanReviewGroup}
#else
DefaultGroupName=Cut Assistant Next\Prüffassungen
#endif
#else
#ifdef CanDisplayVersion
AppVerName=Cut Assistant Next {#CanDisplayVersion}
#elif ShowCandidate
AppVerName=Cut Assistant Next {#CanVersion} (Build {#CanBuildNumber}, {#CanCandidate})
#else
AppVerName=Cut Assistant Next {#CanVersion} (Build {#CanBuildNumber})
#endif
DefaultDirName={autopf}\Cut Assistant Next
DefaultGroupName=Cut Assistant Next
#endif
SetupArchitecture=x64
PrivilegesRequired=admin
WizardStyle=modern dynamic
WizardSizePercent=150,150
SetupIconFile=..\assets\can.ico
OutputDir={#CanOutputDir}
#ifdef CanDisplayVersion
OutputBaseFilename=CutAssistantNext-{#CanVersion}-win-x64-Setup
#elif ShowCandidate
OutputBaseFilename=CutAssistantNext-{#CanVersion}-Build{#CanBuildNumber}-win-x64-Setup-{#CanCandidate}
#else
OutputBaseFilename=CutAssistantNext-{#CanVersion}-Build{#CanBuildNumber}-win-x64-Setup
#endif
InfoAfterFile={#CanPublishDir}\VORAUSSETZUNGEN.txt
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\CutAssistantNext.App.exe

[Languages]
Name: "german"; MessagesFile: "compiler:Languages\German.isl"

[Files]
Source: "{#CanPublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

#ifdef CanDisplayVersion
[Tasks]
Name: "desktopicon"; Description: "Desktop-Verknüpfung erstellen"; Flags: unchecked
#endif

[Icons]
Name: "{group}\Cut Assistant Next"; Filename: "{app}\CutAssistantNext.App.exe"; WorkingDir: "{app}"
#ifndef CanIsolatedReview
#ifdef CanDisplayVersion
Name: "{autodesktop}\Cut Assistant Next"; Filename: "{app}\CutAssistantNext.App.exe"; WorkingDir: "{app}"; Tasks: desktopicon
#else
Name: "{autodesktop}\Cut Assistant Next"; Filename: "{app}\CutAssistantNext.App.exe"; WorkingDir: "{app}"
#endif
#endif

#ifdef CanIsolatedReview
[InstallDelete]
; Previous Build 64 review shortcuts used a build suffix. Migrate those exact entries.
Type: files; Name: "{autoprograms}\Cut Assistant Next Build {#CanBuildNumber}\Cut Assistant Next (Build {#CanBuildNumber}).lnk"
Type: files; Name: "{autodesktop}\Cut Assistant Next (Build {#CanBuildNumber}).lnk"
#endif

#ifdef CanDisplayVersion
#ifndef CanIsolatedReview
[Code]
function InitializeSetup(): Boolean;
var
  PreviousInstallationKey: String;
begin
  PreviousInstallationKey :=
    'Software\Microsoft\Windows\CurrentVersion\Uninstall\{cdcdaf11-d631-4f81-b1d0-b50ea6ac606d}_is1';
  Result := True;
  if RegKeyExists(HKLM64, PreviousInstallationKey) or
     RegKeyExists(HKLM32, PreviousInstallationKey) or
     RegKeyExists(HKCU, PreviousInstallationKey) then
    Result := SuppressibleMsgBox(
      'Eine reguläre Installation von Cut Assistant Next ist bereits vorhanden.' + #13#10 +
      'Möchten Sie diese Installation auf Version {#CanDisplayVersion} aktualisieren?',
      mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) = IDYES;
end;
#endif
#endif
