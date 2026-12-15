#define AppName "Disk Switcher"
#define AppVersion "1.9.58"
#define AppPublisher "G??kmen Erba??"
#define AppExeName "DiskSwitcher.exe"

[Setup]
AppId={{3E7B5372-6638-481F-A110-89E65D3D517E}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\Disk Switcher
DefaultGroupName=Disk Switcher
OutputDir=dist
OutputBaseFilename=DiskSwitcher-Setup-{#AppVersion}
SetupIconFile=DiskSwitcher.ico
UninstallDisplayIcon={app}\{#AppExeName}
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
MinVersion=6.1sp1
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
DisableWelcomePage=yes
DisableReadyPage=yes
DisableFinishedPage=yes
CloseApplications=yes
RestartApplications=no

[Tasks]
Name: "startup"; Description: "Windows a????ld??????nda Disk Switcher'?? ba??lat"; GroupDescription: "Ek se??enekler:"
Name: "startmenuicon"; Description: "Ba??lat men??s??ne k??sayol ekle"; GroupDescription: "K??sayollar:"
Name: "desktopicon"; Description: "Masa??st??ne k??sayol ekle"; GroupDescription: "K??sayollar:"

[Files]
Source: "bin\Release\DiskSwitcher.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\Disk Switcher"; Filename: "{app}\{#AppExeName}"; Tasks: startmenuicon
Name: "{autodesktop}\Disk Switcher"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "DiskSwitcher"; ValueData: """{app}\{#AppExeName}"" --startup"; Tasks: startup; Flags: uninsdeletevalue

[Code]
function InitializeSetup(): Boolean;
var
  Release: Cardinal;
begin
  Result := True;
  if RegQueryDWordValue(HKLM64, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release) then
  begin
    if Release < 528040 then
    begin
      MsgBox('Disk Switcher, .NET Framework 4.8 veya ??zerini gerektirir. L??tfen ??nce .NET Framework 4.8 kurun.', mbError, MB_OK);
      Result := False;
    end;
  end
  else
  begin
    MsgBox('Disk Switcher, .NET Framework 4.8 veya ??zerini gerektirir (kay??t defterinde bulunamad??). L??tfen ??nce .NET Framework 4.8 kurun.', mbError, MB_OK);
    Result := False;
  end;
end;

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Disk Switcher'?? ba??lat"; Flags: postinstall nowait skipifsilent
Filename: "https://www.instagram.com/gokmenerbas/"; Flags: postinstall nowait skipifsilent shellexec runasoriginaluser

