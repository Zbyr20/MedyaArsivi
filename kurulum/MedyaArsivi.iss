; Medya Arşivi kurulum dosyası (Inno Setup 6)
; Önce programı yayımlayın (depo klasöründe):
;   dotnet publish Arsiv.UI -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:SatelliteResourceLanguages=tr -p:DebugType=none -o ..\MedyaArsivi-Yayin
; Sonra bu dosyayı Inno Setup ile açıp derleyin.

#define Ad "Medya Arşivi"
#define Surum "1.0.0"
#define Yayin "..\..\MedyaArsivi-Yayin"

[Setup]
AppId={{7C1E0B52-3D0A-4E0B-9B5B-6A0C5A3E21D4}
AppName={#Ad}
AppVersion={#Surum}
AppPublisher=Zübeyir Aslan
; Yönetici izni istemez ve veritabanının yazılabildiği kullanıcı klasörüne kurar
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\MedyaArsivi
DisableDirPage=no
DisableWelcomePage=no
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#Yayin}
OutputBaseFilename=MedyaArsivi-Setup
UninstallDisplayName={#Ad}
UninstallDisplayIcon={app}\Arsiv.UI.exe
WizardStyle=modern
CloseApplications=yes

[Languages]
Name: "turkce"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#Yayin}\Arsiv.UI.exe"; DestDir: "{app}"; Flags: ignoreversion
; Kullanıcının değiştirdiği ayarlar güncellemede ezilmesin
Source: "{#Yayin}\appsettings.json"; DestDir: "{app}"; Flags: onlyifdoesntexist

[Icons]
Name: "{autoprograms}\{#Ad}"; Filename: "{app}\Arsiv.UI.exe"
Name: "{autodesktop}\{#Ad}"; Filename: "{app}\Arsiv.UI.exe"; Tasks: masaustu

[Run]
Filename: "{app}\Arsiv.UI.exe"; Description: "{cm:LaunchProgram,{#Ad}}"; Flags: nowait postinstall skipifsilent
