; Installer for the WinUI 3 application. Build it with Inno Setup 6.3 or later:
;   ISCC.exe /DArch=x64 winui\setup\setup.iss
; The application must have been published to winui\artifacts\win-<Arch> before.

#ifndef Arch
  #define Arch "x64"
#endif
#define SourceDir "..\artifacts\win-" + Arch
#define AppVersion GetVersionNumbersString(SourceDir + "\TransGui.exe")
#define AppVersion Copy(AppVersion, 1, RPos(".", AppVersion) - 1)
#define AppName "Torrhelm"
; Shortcuts had this name up to version 1.1.0.
#define OldAppName "Transmission Remote GUI (WinUI)"
#define AppURL "https://github.com/mvasiliev/transgui"

[Setup]
; Never change the id: it lets a new version replace the installed one.
AppId=TransGuiWinUI
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=mvasiliev
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}
AppUpdatesURL={#AppURL}/releases
VersionInfoVersion={#AppVersion}
UninstallDisplayIcon={app}\TransGui.exe
SetupIconFile=..\src\TransGui\Assets\transgui.ico
LicenseFile=..\..\LICENSE

; Installs for the current user, without administrator rights.
PrivilegesRequired=lowest
DefaultDirName={autopf}\TransGUI-Net
DisableProgramGroupPage=yes
MinVersion=10.0.22000
#if Arch == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif

; The application stays in the notification area, so ask to exit it instead of closing its window.
AppMutex=TransGuiWinUI
CloseApplications=no
ChangesAssociations=yes

OutputDir=..\artifacts
OutputBaseFilename=TransGui-{#AppVersion}-win-{#Arch}-setup
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "pt_br"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"
Name: "cs"; MessagesFile: "compiler:Languages\Czech.isl"
Name: "nl"; MessagesFile: "compiler:Languages\Dutch.isl"
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"
Name: "de"; MessagesFile: "compiler:Languages\German.isl"
Name: "it"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "ja"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "pl"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "pt"; MessagesFile: "compiler:Languages\Portuguese.isl"
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "uk"; MessagesFile: "compiler:Languages\Ukrainian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[InstallDelete]
Type: files; Name: "{autoprograms}\{#OldAppName}.lnk"
Type: files; Name: "{autodesktop}\{#OldAppName}.lnk"

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.ini"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\TransGui.exe"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\TransGui.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\TransGui.exe"; Description: "{cm:LaunchProgram,{#StringChange(AppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
const
  Classes = 'Software\Classes\';
  ProgId = 'TransGuiWinUI.torrent';

{ The application registers itself for .torrent files and magnet links when the user asks for it. }
function IsOurs(const Key: String): Boolean;
var
  Command: String;
begin
  Result := RegQueryStringValue(HKCU, Classes + Key + '\shell\open\command', '', Command) and
    (Pos(Lowercase(ExpandConstant('{app}\TransGui.exe')), Lowercase(Command)) > 0);
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Current: String;
begin
  if CurUninstallStep <> usUninstall then
    Exit;
  if IsOurs(ProgId) then
  begin
    if RegQueryStringValue(HKCU, Classes + '.torrent', '', Current) and (Current = ProgId) then
      RegDeleteValue(HKCU, Classes + '.torrent', '');
    RegDeleteValue(HKCU, Classes + '.torrent\OpenWithProgids', ProgId);
    RegDeleteKeyIncludingSubkeys(HKCU, Classes + ProgId);
  end;
  if IsOurs('magnet') then
    RegDeleteKeyIncludingSubkeys(HKCU, Classes + 'magnet');
end;
