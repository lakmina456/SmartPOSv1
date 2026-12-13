# Wave 3: Settings children Cancel-only. Real mouse_event required (posted Mouse misses Set-Up icons).
param([int]$StartIndex = 0, [int]$Count = 27)
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"

$root = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\25_Set_Up\deep\settings'
$shots = Join-Path $root 'screenshots'
New-Item -ItemType Directory -Force -Path $root,$shots | Out-Null
$log = Join-Path $root 'settings_log.txt'

Add-Type -Namespace Native -Name W3 -MemberDefinition @'
[DllImport("user32.dll")] public static extern bool SetCursorPos(int X,int Y);
[DllImport("user32.dll")] public static extern void mouse_event(uint f,uint dx,uint dy,uint d,UIntPtr e);
[DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int cx,int cy,uint f);
[DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
'@ -ErrorAction SilentlyContinue

$Names = @(
  'Invoice','Printer','Currency','Technical','General','Date Settings','Backup','Email','Weighing Scale',
  'Code Format','FA Fields','Item Fields','Customer Fields','Supplier Fields','Customer Item Fields',
  'Rearrange','Cloud Settings','Pole Display','User Interface','Online Shop','FA Setting',
  'Category Tree','SMS Settings','Appointment Fields','Additional Licenses','Employee Fields','Time Token'
)

function Front { Get-HdFront }
function Log([string]$s) { $l="$(Get-Date -Format 'HH:mm:ss')|$s"; Add-Content $log $l -Encoding utf8; Write-Output $l }
function Pin([int64]$h) { [void][Native.W3]::SetWindowPos([IntPtr]$h,[IntPtr](-1),0,0,1008,734,0x0040); [void][Native.W3]::SetForegroundWindow([IntPtr]$h) }
function Dbl([int]$x,[int]$y) {
  [void][Native.W3]::SetCursorPos($x,$y); Start-Sleep -Milliseconds 40
  [Native.W3]::mouse_event(0x0002,0,0,0,[UIntPtr]::Zero); [Native.W3]::mouse_event(0x0004,0,0,0,[UIntPtr]::Zero)
  Start-Sleep -Milliseconds 50
  [Native.W3]::mouse_event(0x0002,0,0,0,[UIntPtr]::Zero); [Native.W3]::mouse_event(0x0004,0,0,0,[UIntPtr]::Zero)
}
function Click([int]$x,[int]$y) {
  [void][Native.W3]::SetCursorPos($x,$y); Start-Sleep -Milliseconds 30
  [Native.W3]::mouse_event(0x0002,0,0,0,[UIntPtr]::Zero); [Native.W3]::mouse_event(0x0004,0,0,0,[UIntPtr]::Zero)
}
function DismissNoise {
  for ($i=0;$i -lt 8;$i++) {
    $t=(Front).Text
    if ($t -match '^(Information|Error|Warning)$') {
      $ok=Get-HdKids (Front).Hwnd | ? { ($_.Text -replace '&','') -match '^(OK|Continue)$' } | select -First 1
      if ($ok) { [void][HD]::Click($ok.Hwnd,$true) } else { [void][HD]::Key((Front).Hwnd,0x1B) }
      Start-Sleep 400; continue
    }
    if ($t -match 'Confirm') {
      $no=Get-HdKids (Front).Hwnd | ? { ($_.Text -replace '&','') -match '^(No|Cancel)$' } | select -First 1
      if ($no) { [void][HD]::Click($no.Hwnd,$true) } else { [void][HD]::Key((Front).Hwnd,0x1B) }
      Start-Sleep 400; continue
    }
    break
  }
}
function CancelChild {
  for ($i=0;$i -lt 12;$i++) {
    $t=(Front).Text
    if ($t -eq 'Settings' -or $t -eq 'HDPOS Smart V2' -or $t -eq 'Set-Up') { return }
    # never Apply
    $kids=@(Get-HdKids (Front).Hwnd)
    $c=$kids | ? { ($_.Text -replace '&','') -match '^(Cancel|Close)$' } | select -First 1
    if ($c) { [void][HD]::Click($c.Hwnd,$true); Start-Sleep 500; continue }
    [void][HD]::Key((Front).Hwnd,0x1B); Start-Sleep 400
  }
}
function InventoryFront {
  $f=Front; $kids=@(Get-HdKids $f.Hwnd)
  $push=@($kids | ? { $_.Kind -eq 'push' -and $_.Text.Trim() } | % { $_.Text.Trim() } | select -Unique)
  $tabs=@($kids | ? { $_.Class -match 'Tab' -or $_.Kind -eq 'tab' } | % { $_.Text.Trim() } | ? { $_ })
  $check=@($kids | ? { $_.Kind -eq 'check' -and $_.Text.Trim() } | % { $_.Text.Trim() })
  $radio=@($kids | ? { $_.Kind -eq 'radio' -and $_.Text.Trim() } | % { $_.Text.Trim() })
  $static=@($kids | ? { $_.Class -eq 'STATIC' -and $_.Text.Trim().Length -gt 1 } | % { $_.Text.Trim() } | select -First 100)
  $edits=@($kids | ? { $_.Kind -eq 'edit' }).Count
  [pscustomobject]@{ Title=$f.Text; Buttons=$push; Tabs=$tabs; Checks=$check; Radios=$radio; Statics=$static; EditCount=$edits }
}
function EnsureMain {
  if (-not (Get-Process HDPOSsmartV2.SA -EA SilentlyContinue)) {
    Start-Process 'C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe'; Start-Sleep 8
  }
  [void][HD]::Sys((Get-HdMain), 0xF030); Start-Sleep 400
}
function EnsureSettings {
  DismissNoise
  for ($i=0;$i -lt 20;$i++) {
    $t=(Front).Text
    if ($t -eq 'Settings') { Pin (Front).Hwnd; return $true }
    if ($t -eq 'HDPOS Smart V2') {
      $b=Get-HdKids (Get-HdMain) | ? { $_.Text -eq 'Set-Up' } | select -First 1
      if ($b) { [void][HD]::Click($b.Hwnd,$true); Start-Sleep 2 }
      continue
    }
    if ($t -match '^(Information|Error|Warning|Confirm)') { DismissNoise; continue }
    if ($t -ne 'Set-Up' -and $t -ne 'Settings') {
      # leave other module via Go Back or Cancel
      $g=Get-HdKids (Front).Hwnd | ? { $_.Text -eq 'Go Back To Main Screen' } | select -First 1
      if ($g) { [void][HD]::Click($g.Hwnd,$true); Start-Sleep 800; continue }
      CancelChild; continue
    }
    # Set-Up welcome: page 3 + Settings icon
    $shell=Front; Pin $shell.Hwnd
    $p3=Get-HdKids $shell.Hwnd | ? { $_.Text -eq '3' -and $_.Kind -eq 'push' } | select -First 1
    if ($p3) { [void][HD]::Click($p3.Hwnd,$true); Start-Sleep 700 }
    $shell=Front; Pin $shell.Hwnd
    $s=Get-HdKids $shell.Hwnd | ? { $_.Text -eq 'Settings' } | select -First 1
    if (-not $s) { Start-Sleep 400; continue }
    Dbl ([int]($s.L+$s.W/2)) ([int]($s.T-45))
    Start-Sleep 1200
    if ((Front).Text -eq 'Settings') { Pin (Front).Hwnd; return $true }
  }
  return ((Front).Text -eq 'Settings')
}
function FindTile([string]$name) {
  $f=Front
  Get-HdKids $f.Hwnd | ? { $_.Class -eq 'STATIC' -and $_.Text -eq $name -and $_.W -gt 100 } | select -First 1
}

Log "START|wave3_settings|start=$StartIndex|count=$Count"
EnsureMain
if (-not (EnsureSettings)) { Log 'FAIL|Settings'; exit 1 }

$end=[Math]::Min($StartIndex+$Count-1, $Names.Count-1)
for ($i=$StartIndex; $i -le $end; $i++) {
  if (-not (EnsureSettings)) { Log "FAIL|lost|$i"; break }
  $name=$Names[$i]
  $safe=($name -replace '[^a-zA-Z0-9]+','_')
  $lab=FindTile $name
  if (-not $lab) { Log "MISS_LABEL|$name"; continue }
  $cx=[int]($lab.L+$lab.W/2); $cy=[int]($lab.T+$lab.H/2)
  Log "CHILD_BEGIN|$i|$name|xy=$cx,$cy"
  Click $cx $cy
  Start-Sleep 900
  if ((Front).Text -eq 'Settings') { Dbl $cx $cy; Start-Sleep 900 }
  DismissNoise
  # Backup may open save dialog — Cancel only
  if ((Front).Text -match 'Save As|Backup|Open') {
    Log "CHILD_OPEN|$name|FRONT=$((Front).Text)|SAVE_DIALOG"
    CancelChild
    Log "CHILD_DONE|$name|cancelled_save"
    continue
  }
  $inv=InventoryFront
  Log "CHILD_OPEN|$name|FRONT=$($inv.Title)|btns=$($inv.Buttons.Count)|checks=$($inv.Checks.Count)|tabs=$($inv.Tabs.Count)|edits=$($inv.EditCount)"
  try { Save-HdShot (Front).Hwnd (Join-Path $shots ("s{0:D2}_{1}.png" -f $i,$safe)) } catch {}
  $lines=@(
    "NAME=$name","TITLE=$($inv.Title)",
    ($inv.Buttons | % { "BTN|$_" }),
    ($inv.Tabs | % { "TAB|$_" }),
    ($inv.Checks | % { "CHECK|$_" }),
    ($inv.Radios | % { "RADIO|$_" }),
    "EDITS|$($inv.EditCount)",
    ($inv.Statics | % { "STATIC|$_" })
  )
  [IO.File]::WriteAllLines((Join-Path $root ("s{0:D2}_{1}.inv.txt" -f $i,$safe)), $lines)
  $md=@"
# Settings → $name

Status: **DEEP** (Cancel only)  
Date: 2026-12-13  
Opened title: ``$($inv.Title)``

## Buttons
$(($inv.Buttons | % { "- $_" }) -join "`n")

## Tabs
$(($inv.Tabs | % { "- $_" }) -join "`n")

## Checks (first 50 of $($inv.Checks.Count))
$(($inv.Checks | select -First 50 | % { "- $_" }) -join "`n")

## Radios
$(($inv.Radios | % { "- $_" }) -join "`n")

## Labels (sample)
$(($inv.Statics | select -First 50 | % { "- $_" }) -join "`n")

## Notes
- Apply / Save **not** clicked.
- Closed with Cancel/Close/Esc.
"@
  [IO.File]::WriteAllText((Join-Path $root ("s{0:D2}_{1}.md" -f $i,$safe)), $md, [Text.UTF8Encoding]::new($false))
  CancelChild
  Log "CHILD_DONE|$name|back=$((Front).Text)"
}
Log 'BATCH_DONE'
# return to main
if ((Front).Text -eq 'Settings' -or (Front).Text -eq 'Set-Up') {
  $g=Get-HdKids (Front).Hwnd | ? { $_.Text -eq 'Go Back To Main Screen' } | select -First 1
  if ($g) { [void][HD]::Click($g.Hwnd,$true) }
}
Log 'END'
