; Inno Setup script for Prevent Screen Saver
; Build the app publish output first:
; dotnet publish src/PreventScreenSaver/PreventScreenSaver.csproj -c Release -r win-x64 --self-contained true -o artifacts/publish/win-x64

#define MyAppName "Prevent Screen Saver"
#define MyAppVersion "0.2.0"
#define MyAppPublisher "Alfredo Pinto Molina"
#define MyAppURL "https://github.com/proteo5/Prevent-Screen-Saver"
#define MyAppExeName "PreventScreenSaver.exe"

[Setup]
AppId={{2A281436-DBCB-4D97-B00A-687A84D9E0C4}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\Prevent Screen Saver
DefaultGroupName=Prevent Screen Saver
DisableProgramGroupPage=yes
LicenseFile=..\LICENSE
OutputDir=..\artifacts\installer
OutputBaseFilename=PreventScreenSaver-Setup-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "..\artifacts\publish\win-x64\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion

[Icons]
Name: "{autoprograms}\Prevent Screen Saver"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\Prevent Screen Saver"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch Prevent Screen Saver"; Flags: nowait postinstall skipifsilent
