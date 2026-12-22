#define AppName "NexVPN"
#define AppVersion "0.1.0-beta.1"
[Setup]
AppId={{65C04E8E-17ED-401B-8EFB-953051F1AE07}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=NexVPN (independent Access fork)
DefaultDirName={autopf}\NexVPN
DefaultGroupName=NexVPN
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\artifacts
OutputBaseFilename=NexVPN-{#AppVersion}-win-x64-setup
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\NexVPN.exe
SetupIconFile=..\src\Access\Assets\access.ico
LicenseFile=..\LICENSE
CloseApplications=no
RestartApplications=no
DisableReadyMemo=no
[Files]
Source: "..\dist\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; Flags: unchecked
[Icons]
Name: "{group}\NexVPN"; Filename: "{app}\NexVPN.exe"; WorkingDir: "{app}"
Name: "{autodesktop}\NexVPN"; Filename: "{app}\NexVPN.exe"; WorkingDir: "{app}"; Tasks: desktopicon
