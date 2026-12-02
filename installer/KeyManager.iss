; Inno Setup script for KeyManager.
; Build:  ISCC.exe /DAppVersion=1.1.0 installer\KeyManager.iss   (after:  dotnet publish ... -o publish)
#ifndef AppVersion
  #define AppVersion "1.1.0"
#endif
#define AppName "KeyManager"
#define AppExe "KeyManager.exe"
#define AppUrl "https://github.com/ngudger2021/KeyManager"

[Setup]
; Fixed id so upgrades replace the previous install instead of installing side by side. Never change it.
AppId={{8E32E6AD-0EC0-40D5-BE5A-B4523A4490F1}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=KeyManager
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}/issues
AppUpdatesURL={#AppUrl}/releases
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
; Per-user install by default (no admin prompt); the wizard offers "install for all users" via the dialog.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=output
OutputBaseFilename=KeyManager-Setup-{#AppVersion}
SetupIconFile=..\src\KeyManager.App\app.ico
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
LicenseFile=..\LICENSE
CloseApplications=yes
RestartApplications=no
VersionInfoVersion={#AppVersion}
MinVersion=10.0.17763

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Shortcuts:"; Flags: unchecked
Name: "assoc"; Description: "Open KeyManager vault files (.kmv) with KeyManager"; GroupDescription: "File association:"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Registry]
Root: HKA; Subkey: "Software\Classes\.kmv"; ValueType: string; ValueName: ""; ValueData: "KeyManager.Vault"; Flags: uninsdeletevalue; Tasks: assoc
Root: HKA; Subkey: "Software\Classes\KeyManager.Vault"; ValueType: string; ValueName: ""; ValueData: "KeyManager vault"; Flags: uninsdeletekey; Tasks: assoc
Root: HKA; Subkey: "Software\Classes\KeyManager.Vault\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#AppExe},0"; Tasks: assoc
Root: HKA; Subkey: "Software\Classes\KeyManager.Vault\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#AppExe}"" ""%1"""; Tasks: assoc

[Run]
Filename: "{app}\{#AppExe}"; Description: "Launch {#AppName}"; Flags: nowait postinstall skipifsilent

; Uninstalling removes only the program. Your vault and settings (%APPDATA%\KeyManager) are never deleted.
