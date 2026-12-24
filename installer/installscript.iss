#define AppName "STARNET Discovery Tool"
#define AppFile "Discovery.exe"
#define ReleaseDir "..\CDPSniffer\bin\Release\net8.0-windows"
#define AppVersion GetFileVersion(AddBackslash(SourcePath) + AddBackslash(ReleaseDir) + AppFile)
#define NpcapInstallerName "npcap-1.90.exe"

#define HomeURL "https://raw.githubusercontent.com/cizekmilan/starnet-discovery-tool/refs/heads/main/"
#define RemoteVerFile "appinfo.ini"

; #define DEBUG

#include "InnoDependency/CodeDependencies.iss"

[Setup]
// .NET 8 Desktop Runtime is supported on Windows 10 and later.
MinVersion=10.0

AppName={#AppName}
AppId={#AppName}
AppPublisher=Mgr. Milan Čížek
AppUpdatesURL=https://github.com/cizekmilan/starnet-discovery-tool/releases/latest
AppContact=cizek.milan@seznam.cz
AppVerName={#AppName} {#AppVersion}
AppMutex=8fe9e5b3-6ab4-4e43-80e9-da2cb7f8c05a

UsePreviousAppDir=true
UsePreviousGroup=true

WindowShowCaption=false
WindowStartMaximized=false
WindowVisible=false
WindowResizable=false

CreateUninstallRegKey=true
Uninstallable=true
UninstallDisplayIcon={app}\{#AppFile}
UninstallDisplayName={#AppName}
UninstallLogMode=append
UninstallFilesDir={app}

DirExistsWarning=auto
CreateAppDir=true
DefaultDirName={code:GetDefaultDirName} 
DefaultGroupName={#AppName}
DisableDirPage=false
AlwaysShowComponentsList=false
DisableStartupPrompt=false
DisableProgramGroupPage=false

WizardImageFile=InstImage.bmp
WizardSmallImageFile=InstImageSmall.bmp

PrivilegesRequired=admin
ArchitecturesAllowed=x86 x64
ArchitecturesInstallIn64BitMode=x64
SolidCompression=yes
; SignTool=signtool

; Downloading and installing dependencies will only work if the memo/ready page is enabled (default behaviour)
DisableReadyPage=no
DisableReadyMemo=no

#ifdef DEBUG
OutputBaseFilename=SDT_setup_debug-{#AppVersion}
#else
OutputBaseFilename=SDT_setup-{#AppVersion}
#endif

SetupIconFile=..\CDPSniffer\CDPSniffer.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "czech"; MessagesFile: "compiler:Languages\Czech.isl"

[Files]
Source: "{#ReleaseDir}\{#AppFile}"; DestDir: "{app}"
Source: "{#ReleaseDir}\*.dll"; DestDir: "{app}"
Source: "{#ReleaseDir}\*.config"; DestDir: "{app}"
Source: "{#ReleaseDir}\*.json"; DestDir: "{app}"

; Don't use flag ignoreversion on any shared system files
Source: "{#NpcapInstallerName}"; DestDir: "{tmp}"; Flags: ignoreversion

#ifdef DEBUG
Source: "{#ReleaseDir}\*.pdb"; DestDir: "{app}"
#endif

[Icons]
Name: "{commonprograms}\{#AppName}\{#AppName}"; Filename: "{app}\{#AppFile}"; WorkingDir: "{app}"; IconFilename: "{app}\{#AppFile}"
Name: "{commonprograms}\{#AppName}\{cm:Uninstall}"; Filename: {uninstallexe}; WorkingDir: "{app}"
Name: "{userdesktop}\{#AppName}"; Filename: "{app}\{#AppFile}"; WorkingDir: "{app}"; IconFilename: "{app}\{#AppFile}"; Tasks: desktopicon
[Run]
Filename: "{tmp}\{#NpcapInstallerName}"; Flags: shellexec waituntilterminated; Check: (not IsNpcapInstalled) or WizardIsTaskSelected('updateNpcap')

Filename: "{app}\{#AppFile}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent unchecked

[Tasks]
Name: desktopicon; Description: "{cm:CreateDesktopIcon}";
Name: updateNpcap; Description: "{cm:UpdateNpcap}"; Flags: unchecked; Check: IsNpcapInstalled


[CustomMessages]
DependenciesDir=SDPDependencies
WindowsServicePack=Windows %1 Service Pack %2
english.NewVersionAvailable=A newer version is available. Would you like to open its release page?
czech.NewVersionAvailable=Byla nalezena novější verze aplikace. Přejete si otevřít stránku jejího vydání?
english.OpenReleaseFailed=Could not open the release page. Setup will continue.
czech.OpenReleaseFailed=Nepodařilo se otevřít stránku vydání. Instalace bude pokračovat.
english.UpdateNpcap=Reinstall or update Npcap
czech.UpdateNpcap=Přeinstalovat nebo aktualizovat Npcap
english.Uninstall=Uninstall
czech.Uninstall=Odinstalovat

[Code]
// Select the native Program Files directory for the current Windows architecture.
function GetDefaultDirName(Param: String): String;
begin
  if IsWin64 then
    Result := AddBackslash(ExpandConstant('{pf64}')) + '{#SetupSetting("AppName")}'
  else
    Result := AddBackslash(ExpandConstant('{pf32}')) + '{#SetupSetting("AppName")}';
end;


// Helpers for comparing dotted numeric application versions.
// https://stackoverflow.com/questions/22269116/inno-setup-check-for-new-updates
type
  // Numeric components parsed from a dotted version string.
  TIntegerArray = array of Integer;
  // Relative order of two version values.
  TCompareResult = (
    crLesser,
    crEquals,
    crGreater
  );

// Return the larger value when comparing version arrays of different lengths.
function Max(A, B: Integer): Integer;
begin
  if A > B then Result := A else Result := B;
end;

// Compare two numeric version components and return their relative order.
function CompareValue(A, B: Integer): TCompareResult;
begin
  if A = B then
    Result := crEquals
  else
  if A < B then
    Result := crLesser
  else
    Result := crGreater;
end;

// Parse one numeric version component and append it to the component array.
function AddVersionChunk(const S: string; var A: TIntegerArray): Integer;
var
  Chunk: Integer;
begin
  Chunk := StrToIntDef(S, -1);
  if Chunk <> -1 then
  begin
    Result := GetArrayLength(A) + 1;
    SetArrayLength(A, Result);
    A[Result - 1] := Chunk;
  end
  else
    RaiseException('Špatný identifikátor verze!');
end;

// Parse a dot-separated numeric version string into its components.
function ParseVersionStr(const S: String; var A: TIntegerArray): Integer;
var
  I: Integer; Count: Integer; Index: Integer;
begin
  Count := 0;
  Index := 1;

  for I := 1 to Length(S) do
  begin
    case S[I] of
      '.':
      begin
        AddVersionChunk(Copy(S, Index, Count), A);
        Count := 0;
        Index := I + 1;
      end;
      '0', '1', '2', '3', '4', '5', '6', '7', '8', '9':
      begin
        Count := Count + 1;
      end;
    else
      RaiseException('Neplatný znak v řetězci verze!');
    end;
  end;
  Result := AddVersionChunk(Copy(S, Index, Count), A);
end;

// Return a version component, treating any missing component as zero.
function GetVersionValue(const A: TIntegerArray; Index,
  Length: Integer): Integer;
begin
  Result := 0;
  if (Index >= 0) and (Index < Length) then
    Result := A[Index];
end;

// Compare dotted numeric versions component by component.
function CompareVersionStr(const A, B: String): TCompareResult;
var
  I: Integer;
  VerLenA, VerLenB: Integer;
  VerIntA, VerIntB: TIntegerArray;
begin
  Result := crEquals;

  VerLenA := ParseVersionStr(A, VerIntA);
  VerLenB := ParseVersionStr(B, VerIntB);

  for I := 0 to Max(VerLenA, VerLenB) - 1 do
  begin
    Result := CompareValue(GetVersionValue(VerIntA, I, VerLenA),
      GetVersionValue(VerIntB, I, VerLenB));
    if Result <> crEquals then
      Exit;
  end;
end;

// Import the Windows API function that reports internet connection status.
function InternetGetConnectedState(var lpdwFlags: Integer; dwReserved: Integer): Boolean;
  external 'InternetGetConnectedState@wininet.dll stdcall';

// Return whether Windows reports an active internet connection.
function IsInternetConnected(): Boolean;
var
  Flags: Integer;
begin
  Result := InternetGetConnectedState(Flags, 0);
end;

// Fetch a successful text response and save it to the specified file.
function DownloadFile(const URL: String; const TargetFile: String): Boolean;
var
  WinHttpRequest: Variant;
begin
  Result := False;
  try
    WinHttpRequest := CreateOleObject('WinHttp.WinHttpRequest.5.1');
    WinHttpRequest.SetTimeouts(5000, 5000, 5000, 10000);
    WinHttpRequest.Open('GET', URL, False);
    WinHttpRequest.Send;
    if WinHttpRequest.Status = 200 then
      Result := SaveStringToFile(TargetFile, WinHttpRequest.ResponseText, False);
  except
    Result := False;
  end;
end;

// Check whether the Npcap driver service is registered on this machine.
function IsNpcapInstalled(): Boolean;
begin
  Result := RegKeyExists(HKLM, 'SYSTEM\CurrentControlSet\Services\npcap');
end;

// Queue the .NET dependency and check whether a newer release is available.
// Return False if the user accepts opening that release instead of this setup.
function InitializeSetup(): Boolean;
var
  RemoteVersion: String; RemoteFileURL: String; ErrorCode: Integer;
begin
  // Add the .NET 8 Desktop Runtime dependency if it is not already installed.
  Dependency_AddDotNet80Desktop;

  if IsInternetConnected() then
  begin
    if DownloadFile('{#HomeURL}' + '{#RemoteVerFile}', ExpandConstant('{tmp}\{#RemoteVerFile}')) then 
      if FileExists(ExpandConstant('{tmp}\{#RemoteVerFile}')) then
      begin
        RemoteVersion := GetIniString('Current', 'Version', '', ExpandConstant('{tmp}\{#RemoteVerFile}'));
        RemoteFileURL := GetIniString('File', 'URL', '', ExpandConstant('{tmp}\{#RemoteVerFile}'));

        if (RemoteVersion <> '') and (RemoteFileURL <> '') then
        try
          if CompareVersionStr(RemoteVersion, '{#AppVersion}') = crGreater then
            if MsgBox(CustomMessage('NewVersionAvailable'), mbInformation, MB_YESNO) = IDYES then
            begin
              if ShellExec('', RemoteFileURL, '', '', SW_SHOW, ewNoWait, ErrorCode) then
              begin
                Result := False;
                Exit;
              end;
              MsgBox(CustomMessage('OpenReleaseFailed'), mbError, MB_OK);
            end;
        except
          // Ignore malformed or unavailable version metadata and continue setup.
        end;
      end;
  end;

	Result := True;
end;
