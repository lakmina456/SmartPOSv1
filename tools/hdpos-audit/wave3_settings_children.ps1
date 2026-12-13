# Assumes Settings hub is already the front window. Cancel-only inventory of all 27 tiles.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"

$root = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\25_Set_Up\deep\settings'
$shots = Join-Path $root 'screenshots'
New-Item -ItemType Directory -Force -Path $root, $shots | Out-Null
$log = Join-Path $root 'settings_log.txt'

Add-Type -Namespace Native -Name W3ch -MemberDefinition @'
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
function Log([string]$s) {
  $l = "$(Get-Date -Format 'HH:mm:ss')|$s"
  Add-Content $log $l -Encoding utf8
  Write-Output $l
}
function Pin([int64]$h) {
  [void][Native.W3ch]::SetWindowPos([IntPtr]$h, [IntPtr](-1), 0, 0, 1008, 734, 0x0040)
  [void][Native.W3ch]::SetForegroundWindow([IntPtr]$h)
}
function ClickXY([int]$x, [int]$y) {
  [void][Native.W3ch]::SetCursorPos($x, $y)
  Start-Sleep -Milliseconds 30
  [Native.W3ch]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
  [Native.W3ch]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
}
function CancelChild {
  for ($i = 0; $i -lt 12; $i++) {
    $t = (Front).Text
    if ($t -eq 'Settings') { return }
    $kids = @(Get-HdKids (Front).Hwnd)
    $c = $kids | Where-Object { ($_.Text -replace '&', '') -match '^(Cancel|Close)$' } | Select-Object -First 1
    if ($c) { [void][HD]::Click($c.Hwnd, $false); Start-Sleep -Milliseconds 500; continue }
    [void][HD]::Key((Front).Hwnd, 0x1B)
    Start-Sleep -Milliseconds 400
  }
}

if ((Front).Text -ne 'Settings') { Log "FAIL|front=$((Front).Text)"; exit 1 }
Pin (Front).Hwnd
Log 'START|children_only'

for ($i = 0; $i -le 26; $i++) {
  if ((Front).Text -ne 'Settings') {
    Log "LOST|$i|front=$((Front).Text)"
    break
  }
  Pin (Front).Hwnd
  $name = $Names[$i]
  $safe = ($name -replace '[^a-zA-Z0-9]+', '_')
  $lab = Get-HdKids (Front).Hwnd | Where-Object { $_.Class -eq 'STATIC' -and $_.Text -eq $name -and $_.W -gt 100 } | Select-Object -First 1
  if (-not $lab) { Log "MISS|$name"; continue }
  $cx = [int]($lab.L + $lab.W / 2)
  $cy = [int]($lab.T + $lab.H / 2)
  Log "BEGIN|$i|$name|$cx,$cy"
  ClickXY $cx $cy
  Start-Sleep -Milliseconds 900
  $title = (Front).Text
  if ($title -eq 'Settings') {
    ClickXY $cx $cy
    Start-Sleep -Milliseconds 800
    $title = (Front).Text
  }
  if ($title -match 'Save As|Open') {
    Log "OPEN|$name|SAVE_DIALOG"
    CancelChild
    Log "DONE|$name"
    continue
  }
  $kids = @(Get-HdKids (Front).Hwnd)
  $push = @($kids | Where-Object { $_.Kind -eq 'push' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -Unique)
  $tabs = @($kids | Where-Object { $_.Class -match 'Tab' -or $_.Kind -eq 'tab' } | ForEach-Object { $_.Text.Trim() } | Where-Object { $_ })
  $check = @($kids | Where-Object { $_.Kind -eq 'check' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
  $radio = @($kids | Where-Object { $_.Kind -eq 'radio' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
  $static = @($kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim().Length -gt 1 } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 80)
  $edits = @($kids | Where-Object { $_.Kind -eq 'edit' }).Count
  Log "OPEN|$name|FRONT=$title|btns=$($push.Count)|checks=$($check.Count)|tabs=$($tabs.Count)|edits=$edits"
  try { Save-HdShot (Front).Hwnd (Join-Path $shots ("s{0:D2}_{1}.png" -f $i, $safe)) } catch {}
  $lines = @(
    "NAME=$name",
    "TITLE=$title"
  ) + ($push | ForEach-Object { "BTN|$_" }) + ($tabs | ForEach-Object { "TAB|$_" }) +
    ($check | ForEach-Object { "CHECK|$_" }) + ($radio | ForEach-Object { "RADIO|$_" }) +
    @("EDITS|$edits") + ($static | ForEach-Object { "STATIC|$_" })
  [IO.File]::WriteAllLines((Join-Path $root ("s{0:D2}_{1}.inv.txt" -f $i, $safe)), $lines)
  $md = @"
# Settings → $name

Status: **DEEP** (Cancel only)  
Date: 2026-12-13  
Opened title: ``$title``

## Buttons
$(($push | ForEach-Object { "- $_" }) -join "`n")

## Tabs
$(($tabs | ForEach-Object { "- $_" }) -join "`n")

## Checks (first 40 of $($check.Count))
$(($check | Select-Object -First 40 | ForEach-Object { "- $_" }) -join "`n")

## Radios
$(($radio | ForEach-Object { "- $_" }) -join "`n")

## Labels (sample)
$(($static | Select-Object -First 40 | ForEach-Object { "- $_" }) -join "`n")

## Notes
- Apply / Save **not** clicked.
- Closed with Cancel/Close/Esc.
"@
  [IO.File]::WriteAllText((Join-Path $root ("s{0:D2}_{1}.md" -f $i, $safe)), $md, [Text.UTF8Encoding]::new($false))
  CancelChild
  Log "DONE|$name|back=$((Front).Text)"
}
Log 'BATCH_DONE'
