# Deep-walk Settings hub right-pane tiles (27). Open each, inventory, Cancel (never Apply).
param([int]$StartIndex = 0, [int]$Count = 99)
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"

$root = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\25_Set_Up\deep\settings'
New-Item -ItemType Directory -Force -Path $root | Out-Null
$log = Join-Path $root 'settings_log.txt'
if (-not (Test-Path $log)) { '' | Set-Content -Encoding utf8 $log }

Add-Type -Namespace Native -Name MouseS -MemberDefinition @'
[DllImport("user32.dll")] public static extern bool SetCursorPos(int X,int Y);
[DllImport("user32.dll")] public static extern void mouse_event(uint f,uint dx,uint dy,uint d,UIntPtr e);
[DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int cx,int cy,uint f);
'@ -ErrorAction SilentlyContinue

$Tiles = @(
  # col-major? No — visual is 3 columns reading left-to-right per row:
  @{ N='Invoice'; C=0; R=0 }, @{ N='Printer'; C=1; R=0 }, @{ N='Currency'; C=2; R=0 },
  @{ N='Technical'; C=0; R=1 }, @{ N='General'; C=1; R=1 }, @{ N='Date Settings'; C=2; R=1 },
  @{ N='Backup'; C=0; R=2 }, @{ N='Email'; C=1; R=2 }, @{ N='Weighing Scale'; C=2; R=2 },
  @{ N='Code Format'; C=0; R=3 }, @{ N='FA Fields'; C=1; R=3 }, @{ N='Item Fields'; C=2; R=3 },
  @{ N='Customer Fields'; C=0; R=4 }, @{ N='Supplier Fields'; C=1; R=4 }, @{ N='Customer Item Fields'; C=2; R=4 },
  @{ N='Rearrange'; C=0; R=5 }, @{ N='Cloud Settings'; C=1; R=5 }, @{ N='Pole Display'; C=2; R=5 },
  @{ N='User Interface'; C=0; R=6 }, @{ N='Online Shop'; C=1; R=6 }, @{ N='FA Setting'; C=2; R=6 },
  @{ N='Category Tree'; C=0; R=7 }, @{ N='SMS Settings'; C=1; R=7 }, @{ N='Appointment Fields'; C=2; R=7 },
  @{ N='Additional Licenses'; C=0; R=8 }, @{ N='Employee Fields'; C=1; R=8 }, @{ N='Time Token'; C=2; R=8 }
)

function Front { Get-HdFront }
function Log([string]$s) { $l="$(Get-Date -Format 'HH:mm:ss')|$s"; Add-Content $log $l -Encoding utf8; Write-Output $l }
function Pin([int64]$h) { [void][Native.MouseS]::SetWindowPos([IntPtr]$h,[IntPtr](-1),0,0,1008,734,0x0040) }
function ClickXY([int]$x,[int]$y) {
  [void][Native.MouseS]::SetCursorPos($x,$y)
  Start-Sleep -Milliseconds 30
  [Native.MouseS]::mouse_event(0x0002,0,0,0,[UIntPtr]::Zero)
  [Native.MouseS]::mouse_event(0x0004,0,0,0,[UIntPtr]::Zero)
}
function DblXY([int]$x,[int]$y) { ClickXY $x $y; Start-Sleep -Milliseconds 40; ClickXY $x $y }

function EnsureSettings {
  for ($i=0;$i -lt 20;$i++) {
    $t=(Front).Text
    if ($t -eq 'Settings') { Pin (Front).Hwnd; return $true }
    if ($t -eq 'HDPOS Smart V2') {
      $b=Get-HdKids (Get-HdMain) | ? { $_.Text -eq 'Set-Up' } | select -First 1
      if ($b) { $null=[HD]::Click($b.Hwnd,$true); Start-Sleep 1800 }
      continue
    }
    if ($t -match '^(Information|Error|Warning)$') {
      $ok=Get-HdKids (Front).Hwnd | ? { ($_.Text -replace '&','') -match 'OK|Cancel|Close|No' } | select -First 1
      if ($ok) { $null=[HD]::Click($ok.Hwnd,$true) } else { $null=[HD]::Key((Front).Hwnd,0x1B) }
      Start-Sleep 500; continue
    }
    # Inside Set-Up shell but wrong module — open Settings via page3
    if ($t -ne 'Settings') {
      # page 3 circle
      ClickXY 100 55; Start-Sleep 400
      # Settings icon page3 idx7: col1 row3 → 68+94, 136+75*3
      DblXY 162 361; Start-Sleep 900
      if ((Front).Text -eq 'Settings') { Pin (Front).Hwnd; return $true }
      # try go back + reopen setup
      $g=Get-HdKids (Front).Hwnd | ? { $_.Text -eq 'Go Back To Main Screen' } | select -First 1
      if ($g -and $t -notmatch 'Settings|Invoice Settings|Technical|General') { $null=[HD]::Click($g.Hwnd,$true); Start-Sleep 800 }
      else {
        $c=Get-HdKids (Front).Hwnd | ? { ($_.Text -replace '&','') -match '^(Cancel|Close)$' } | select -First 1
        if ($c) { $null=[HD]::Click($c.Hwnd,$true) } else { $null=[HD]::Key((Front).Hwnd,0x1B) }
        Start-Sleep 500
      }
    }
  }
  return ((Front).Text -eq 'Settings')
}

function TileXY($t) {
  # Settings right-pane grid when window @ 0,0 (calibrated from Invoice open ~323,73)
  $x = 280 + ($t.C * 200)
  $y = 95 + ($t.R * 58)
  return @{ X=$x; Y=$y }
}

function CancelChild {
  for ($i=0;$i -lt 8;$i++) {
    $t=(Front).Text
    if ($t -eq 'Settings') { return }
    if ($t -eq 'HDPOS Smart V2') { return }
    # NEVER Apply / Save / OK that persists — Cancel/Close only
    $kids=@(Get-HdKids (Front).Hwnd)
    $c=$kids | ? { ($_.Text -replace '&','') -match '^(Cancel|Close)$' } | select -First 1
    if ($c) { $null=[HD]::Click($c.Hwnd,$true); Start-Sleep 500; continue }
    $null=[HD]::Key((Front).Hwnd,0x1B); Start-Sleep 400
  }
}

function InventoryFront {
  $f=Front
  $kids=@(Get-HdKids $f.Hwnd)
  $push=@($kids | ? { $_.Kind -eq 'push' -and $_.Text.Trim() } | % { $_.Text.Trim() } | select -Unique)
  $tabs=@($kids | ? { $_.Class -match 'Tab' -or $_.Kind -eq 'tab' } | % { $_.Text.Trim() } | ? { $_ })
  $check=@($kids | ? { $_.Kind -eq 'check' -and $_.Text.Trim() } | % { $_.Text.Trim() })
  $radio=@($kids | ? { $_.Kind -eq 'radio' -and $_.Text.Trim() } | % { $_.Text.Trim() })
  $static=@($kids | ? { $_.Class -eq 'STATIC' -and $_.Text.Trim().Length -gt 2 } | % { $_.Text.Trim() } | select -First 60)
  $tiles=@(Get-HdTiles $f.Hwnd | % { $_.Name })
  return [pscustomobject]@{ Title=$f.Text; Buttons=$push; Tabs=$tabs; Checks=$check; Radios=$radio; Statics=$static; Tiles=$tiles; EditCount=@($kids|?{$_.Kind -eq 'edit'}).Count }
}

Log "START|settings_children|start=$StartIndex|count=$Count"
if (-not (EnsureSettings)) { Log 'FAIL|Settings'; exit 1 }

$end = [Math]::Min($StartIndex + $Count - 1, $Tiles.Count - 1)
for ($i=$StartIndex; $i -le $end; $i++) {
  if (-not (EnsureSettings)) { Log "FAIL|lost_settings|i=$i"; break }
  $t = $Tiles[$i]
  $xy = TileXY $t
  $safe = ($t.N -replace '[^a-zA-Z0-9]+','_')
  Log "CHILD_BEGIN|$i|$($t.N)|xy=$($xy.X),$($xy.Y)"
  DblXY $xy.X $xy.Y
  Start-Sleep -Milliseconds 900
  # if still Settings, single click
  if ((Front).Text -eq 'Settings') { ClickXY $xy.X $xy.Y; Start-Sleep 800 }
  $inv = InventoryFront
  Log "CHILD_OPEN|$($t.N)|FRONT=$($inv.Title)|btns=$($inv.Buttons.Count)|checks=$($inv.Checks.Count)|edits=$($inv.EditCount)"
  $lines = @(
    "NAME=$($t.N)",
    "TITLE=$($inv.Title)",
    ($inv.Buttons | % { "BTN|$_" }),
    ($inv.Tabs | % { "TAB|$_" }),
    ($inv.Checks | % { "CHECK|$_" }),
    ($inv.Radios | % { "RADIO|$_" }),
    ($inv.Tiles | % { "TILE|$_" }),
    "EDITS|$($inv.EditCount)",
    ($inv.Statics | % { "STATIC|$_" })
  )
  [IO.File]::WriteAllLines((Join-Path $root ("s{0:D2}_{1}.inv.txt" -f $i, $safe)), $lines)
  $md = @"
# Settings → $($t.N)

Status: **DEEP** (Cancel only)  
Date: 2026-12-12  
Opened title: ``$($inv.Title)``

## Buttons
$(($inv.Buttons | % { "- $_" }) -join "`n")

## Tabs
$(($inv.Tabs | % { "- $_" }) -join "`n")

## Checks
$(($inv.Checks | % { "- $_" }) -join "`n")

## Radios
$(($inv.Radios | % { "- $_" }) -join "`n")

## Tiles
$(($inv.Tiles | % { "- $_" }) -join "`n")

## Labels (sample)
$(($inv.Statics | % { "- $_" }) -join "`n")

## Notes
- Apply / Save **not** clicked.
- Closed with Cancel/Close/Esc.
"@
  [IO.File]::WriteAllText((Join-Path $root ("s{0:D2}_{1}.md" -f $i, $safe)), $md, [Text.UTF8Encoding]::new($false))
  CancelChild
  Log "CHILD_DONE|$($t.N)"
}
Log 'BATCH_DONE|settings_children'
