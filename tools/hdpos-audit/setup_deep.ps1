# Deep Set-Up walker: each sidebar module in order → inventory + safe tile probes.
# Usage:
#   . .\setup_deep.ps1 -Page 1 -StartIndex 0 -Count 2
#   . .\setup_deep.ps1 -Page 1              # whole page
# Safety: never clicks Save/Delete/Import/Reset/Restore/Print/Email/SMS/Apply/Accept.
param(
  [ValidateRange(1,4)][int]$Page = 1,
  [int]$StartIndex = 0,
  [int]$Count = 99,
  [switch]$SkipOpenSetup,
  [switch]$InventoryOnly
)
$ErrorActionPreference = 'Continue'
if ($env:DEEP_INV_ONLY -eq '1') { $InventoryOnly = $true }
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
# Never click these footers during deep walk
$script:NeverClick = @('DashBoard','Backup Database','Restore Database','About Us')

$root = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\25_Set_Up'
$deep = Join-Path $root 'deep'
$shots = Join-Path $deep 'screenshots'
$log = Join-Path $deep 'deep_log.txt'
New-Item -ItemType Directory -Force -Path $shots | Out-Null
if (-not (Test-Path $log)) { '' | Set-Content -Encoding utf8 $log }

Add-Type -Namespace Native -Name MouseD -MemberDefinition @'
[DllImport("user32.dll")] public static extern bool SetCursorPos(int X,int Y);
[DllImport("user32.dll")] public static extern void mouse_event(uint f,uint dx,uint dy,uint d,UIntPtr e);
[DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h,IntPtr a,int x,int y,int cx,int cy,uint f);
'@ -ErrorAction SilentlyContinue

$Names = @{
  1 = @('Items','GRN','Manage Stock','Transfer Stock','Cash Registers','Sales Invoices','Customers','Receive Payments','Suppliers','Make Payments','Business Locations','Employees','Sales Returns','Access Rights','Reports','Barcode Printing')
  2 = @('Warehouses','Item Locations','Cheques','Transfer Cash','Financial Accounts','Financial Transactions','Sortings','Categories','Reorder Management','Stock Transactions','Stock Ledger','Purchase Orders','Purchase Returns','Credit Card Slips','Measuring Units','Customer Groups')
  3 = @('Offers','Tax Management','Banks','Bank Accounts','Daily Sales','Profit & Loss','Document Notes','Settings','Estimates','Deliveries','SMS','Databases','Access Requests','Schedules','Tax Structures','Companies')
  4 = @('Balance Sheet','Collections','Event Logs','Price Lists','Time Token','Credit Note','Supplier Cheque','Graph','Time In Time Out','Drill Downs')
}

# Skip patterns for tile clicks (still listed in inventory)
# Only open clearly read-only tiles. "Show Invoice KOTs" etc. can leave Set-Up — exclude via negative.
$SafeOpenRe = '(?i)^(view |show filters|show filter$|show categories|show collection|show batch|show stock$|show images|show variants|show purchase price$|show all |show active|show inactive|show only |refresh filters|unselect all|label manager|rate card|.* history$|.* ledger$|.* amount details$)'

function Front { Get-HdFront }
function Log([string]$s) {
  $line = "$(Get-Date -Format 'HH:mm:ss')|$s"
  Add-Content -Path $log -Value $line -Encoding utf8
  Write-Output $line
}
function PinSetupWin {
  $f = Front
  if ($f -and $f.Hwnd) {
    [Native.MouseD]::SetWindowPos([IntPtr]$f.Hwnd, [IntPtr](-1), 0, 0, 1008, 734, 0x0040) | Out-Null
  }
}
function DblClickScreen([int]$x, [int]$y) {
  [void][Native.MouseD]::SetCursorPos($x, $y)
  Start-Sleep -Milliseconds 40
  [Native.MouseD]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
  [Native.MouseD]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
  Start-Sleep -Milliseconds 50
  [Native.MouseD]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
  [Native.MouseD]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
}
function ClickScreen([int]$x, [int]$y) {
  [void][Native.MouseD]::SetCursorPos($x, $y)
  Start-Sleep -Milliseconds 30
  [Native.MouseD]::mouse_event(0x0002, 0, 0, 0, [UIntPtr]::Zero)
  [Native.MouseD]::mouse_event(0x0004, 0, 0, 0, [UIntPtr]::Zero)
}
function DismissNoise {
  for ($i = 0; $i -lt 10; $i++) {
    $f = Front
    if (-not $f) { return }
    $t = $f.Text
    if ($t -match '^(Information|Error|Warning)$') {
      $ok = Get-HdKids $f.Hwnd | Where-Object { ($_.Text -replace '&','') -eq 'OK' } | Select-Object -First 1
      if ($ok) { [HD]::Click($ok.Hwnd, $true) } else { [HD]::Key($f.Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 500; continue
    }
    if ($t -match 'Confirm') {
      # Prefer No unless message is close-document (handled by caller). Default No.
      $no = Get-HdKids $f.Hwnd | Where-Object { ($_.Text -replace '&','') -match '^(No|Cancel)$' } | Select-Object -First 1
      if ($no) { $null = [HD]::Click($no.Hwnd, $true) } else { $null = [HD]::Key($f.Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 500; continue
    }
    if ($t -eq 'Warning') {
      $c = Get-HdKids $f.Hwnd | Where-Object { ($_.Text -replace '&','') -match '^(Cancel|No)$' } | Select-Object -First 1
      if ($c) { $null = [HD]::Click($c.Hwnd, $true) } else { $null = [HD]::Key($f.Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 500; continue
    }
    if ($t -match 'Save As|Save Print|Backup|Restore|Open|Select') {
      $c = Get-HdKids $f.Hwnd | Where-Object { ($_.Text -replace '&','') -match '^(Cancel|Close|No)$' } | Select-Object -First 1
      if ($c) { [HD]::Click($c.Hwnd, $true) } else { [HD]::Key($f.Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 500; continue
    }
    if ($t -eq 'View Offer' -or $t -match 'View ') {
      $c = Get-HdKids $f.Hwnd | Where-Object { ($_.Text -replace '&','') -match '^(Close|Cancel)$' } | Select-Object -First 1
      if ($c) { [HD]::Click($c.Hwnd, $true) } else { [HD]::Key($f.Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 500; continue
    }
    break
  }
}
function EnsureOnSetupShell {
  for ($i = 0; $i -lt 25; $i++) {
    DismissNoise
    $f = Front
    $t = $f.Text
    # Any Set-Up module title counts as inside shell (title changes with icon)
    $mods = @($Names[1] + $Names[2] + $Names[3] + $Names[4] + @('Set-Up','Initializing'))
    if ($mods -contains $t) { PinSetupWin; return $true }
    if ($t -eq 'HDPOS Smart V2') {
      $b = Get-HdKids (Get-HdMain) | Where-Object { $_.Text -eq 'Set-Up' } | Select-Object -First 1
      if ($b) { [HD]::Click($b.Hwnd, $true); Start-Sleep -Milliseconds 1800 }
      continue
    }
    $kids = @(Get-HdKids $f.Hwnd)
    $btn = $kids | Where-Object { ($_.Text -replace '&','') -match '^(Cancel|Close|No|Go Back To Main Screen)$' } | Select-Object -First 1
    if ($btn -and $btn.Text -eq 'Go Back To Main Screen') {
      # stay in setup: do not exit to main unless we are truly lost
      [HD]::Key($f.Hwnd, 0x1B)
    } elseif ($btn) {
      [HD]::Click($btn.Hwnd, $true)
    } else {
      [HD]::Key($f.Hwnd, 0x1B)
    }
    Start-Sleep -Milliseconds 600
  }
  return $false
}
function ClickPageCircle([int]$n) {
  # Physical page circles when window @ 0,0 — calibrated
  $xs = @{ 1 = 40; 2 = 70; 3 = 100; 4 = 130 }
  ClickScreen $xs[$n] 55
  Start-Sleep -Milliseconds 500
  # BM_CLICK backup
  $b = Get-HdKids (Front).Hwnd | Where-Object { $_.Kind -eq 'push' -and $_.Text -eq "$n" } | Select-Object -First 1
  if ($b) { [HD]::Click($b.Hwnd, $true); Start-Sleep -Milliseconds 400 }
}
function IconXY([int]$idx) {
  # 2-column row-major grid of page icons
  $col = $idx % 2
  $row = [int][math]::Floor($idx / 2)
  $x = 68 + ($col * 94)
  $y = 136 + ($row * 75)
  return @{ X = $x; Y = $y }
}
function OpenModule([string]$name, [int]$idx) {
  ClickPageCircle $Page
  Start-Sleep -Milliseconds 300
  $xy = IconXY $idx
  DblClickScreen $xy.X $xy.Y
  Start-Sleep -Milliseconds 1000
  DismissNoise
  $t = (Front).Text
  if ($t -ne $name -and $t -ne 'Set-Up') {
    DblClickScreen ($xy.X - 10) ($xy.Y)
    Start-Sleep -Milliseconds 900
    DismissNoise
    $t = (Front).Text
  }
  return ,$t
}
function InventoryModule([string]$name) {
  $f = Front
  $kids = @(Get-HdKids $f.Hwnd)
  $tiles = @(Get-HdTiles $f.Hwnd)
  $push = @($kids | Where-Object { $_.Kind -eq 'push' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -Unique)
  $radio = @($kids | Where-Object { $_.Kind -eq 'radio' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
  $check = @($kids | Where-Object { $_.Kind -eq 'check' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
  $edit = @($kids | Where-Object { $_.Kind -eq 'edit' } | Measure-Object).Count
  $static = @($kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim().Length -gt 1 -and $_.L -gt 200 } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 40)
  # DataGridView headers via MSAA if present
  $headers = @()
  foreach ($g in @($kids | Where-Object { $_.Class -match 'DataGrid|SysListView' })) {
    try {
      $items = @([Msaa]::Items($g.Hwnd) | Select-Object -First 80)
      foreach ($it in $items) {
        $q = $it.Split('|'); if ($q[1]) { $headers += $q[1] }
      }
    } catch {}
  }
  return [pscustomobject]@{
    Title = $f.Text
    Tiles = @($tiles | ForEach-Object { [pscustomobject]@{ Name = $_.Name; Disabled = $_.Disabled; Strip = $_.Strip; Cx = $_.Cx; Cy = $_.Cy } })
    Buttons = $push
    Radios = $radio
    Checks = $check
    EditCount = $edit
    Statics = $static
    Headers = @($headers | Select-Object -Unique -First 40)
  }
}
function CloseChildToModule([string]$moduleName) {
  for ($i = 0; $i -lt 10; $i++) {
    DismissNoise
    $t = (Front).Text
    if ($t -eq $moduleName -or $t -eq 'Set-Up') { return }
    if ($t -eq 'HDPOS Smart V2') { return }
    # Prefer Cancel over Save on editor dialogs
    $kids = @(Get-HdKids (Front).Hwnd)
    $btn = $kids | Where-Object { ($_.Text -replace '&','') -match '^(Cancel|Close|No)$' } | Select-Object -First 1
    if ($btn) { $null = [HD]::Click($btn.Hwnd, $true) } else { $null = [HD]::Key((Front).Hwnd, 0x1B) }
    Start-Sleep -Milliseconds 450
  }
}
function ProbeSafeTiles($inv, [string]$moduleName, [string]$safeName) {
  $results = @()
  $n = 0
  foreach ($tile in $inv.Tiles) {
    $nm = $tile.Name
    if (-not $nm) { continue }
    if ($tile.Disabled) {
      $results += "DIS|$nm"
      continue
    }
    if ($nm -notmatch $SafeOpenRe) {
      $results += "SKIP|$nm|reason=not_safe_open_use_inventory_only"
      continue
    }
    $n++
    if ($n -gt 18) { $results += "CAP|remaining_safe_tiles_not_probed"; break }
    $before = (Front).Text
    try {
      $null = [HD]::Mouse([int64]$tile.Strip, [int]$tile.Cx, [int]$tile.Cy, $false, $false)
    } catch {
      $results += "FAIL|$nm|$($_.Exception.Message)"
      continue
    }
    Start-Sleep -Milliseconds 900
    DismissNoise
    $after = (Front).Text
    $msg = ''
    if ($after -match '^(Information|Error|Warning)$') {
      $msg = (@(Get-HdKids (Front).Hwnd | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim().Length -gt 3 } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 3) -join ' || ')
      $ok = Get-HdKids (Front).Hwnd | Where-Object { ($_.Text -replace '&','') -eq 'OK' } | Select-Object -First 1
      if ($ok) { [HD]::Click($ok.Hwnd, $true) } else { [HD]::Key((Front).Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 400
    }
    $shot = Join-Path $shots ("{0}_tile_{1}.png" -f $safeName, ($nm -replace '[^a-zA-Z0-9]+','_'))
    try { Save-HdShot (Front).Hwnd $shot } catch {}
    if ($after -ne $before -and $after -ne $moduleName -and $after -notmatch '^(Information|Error|Warning)$') {
      $childTiles = @((Get-HdTiles (Front).Hwnd) | ForEach-Object { $_.Name } | Select-Object -First 20)
      $childBtns = @(Get-HdKids (Front).Hwnd | Where-Object { $_.Kind -eq 'push' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -Unique -First 25)
      $results += "OPEN|$nm|WIN=$after|TILES=$($childTiles -join ', ')|BTNS=$($childBtns -join ' | ')"
      CloseChildToModule $moduleName
    } else {
      $results += "CLICK|$nm|FRONT=$after|MSG=$msg"
    }
    # ensure still on module
    if ((Front).Text -ne $moduleName -and (Front).Text -ne 'Set-Up') { CloseChildToModule $moduleName }
  }
  # Probe filter radios (toggle then leave)
  foreach ($r in $inv.Radios) {
    if ($r -match '^(1|2|3|4)$') { continue }
    $btn = Get-HdKids (Front).Hwnd | Where-Object { $_.Kind -eq 'radio' -and $_.Text.Trim() -eq $r } | Select-Object -First 1
    if (-not $btn) { continue }
    [HD]::Click($btn.Hwnd, $true)
    Start-Sleep -Milliseconds 400
    $results += "RADIO|$r|clicked"
  }
  # Advanced Search !
  $bang = Get-HdKids (Front).Hwnd | Where-Object { $_.Kind -eq 'push' -and $_.Text -eq '!' } | Select-Object -First 1
  if ($bang) {
    $before = (Front).Text
    [HD]::Click($bang.Hwnd, $true)
    Start-Sleep -Milliseconds 800
    $after = (Front).Text
    if ($after -ne $before) {
      $results += "OPEN|!|WIN=$after"
      CloseChildToModule $moduleName
    } else { $results += "CLICK|!" }
  }
  return $results
}
function WriteDeepMd([string]$name, [int]$page, [int]$idx, $inv, $probes) {
  $safe = ($name -replace '[^a-zA-Z0-9]+', '_')
  $path = Join-Path $deep ("p{0}_{1:D2}_{2}.md" -f $page, $idx, $safe)
  $tileLines = ($inv.Tiles | ForEach-Object {
      $flag = if ($_.Disabled) { 'DIS' } elseif ($_.Name -match $SafeOpenRe) { 'SAFE' } else { 'SKIP' }
      "- [$flag] $($_.Name)"
    }) -join "`n"
  $probeLines = ($probes | ForEach-Object { "- $_" }) -join "`n"
  $md = @"
# $name

Status: **DEEP** (safe probes)  
Page: $page · Index: $idx  
Date: 2026-12-12  
Window title when open: ``$($inv.Title)``

## Toolbar tiles

$tileLines

## Buttons / filters

$(($inv.Buttons | ForEach-Object { "- $_" }) -join "`n")

## Radios

$(($inv.Radios | ForEach-Object { "- $_" }) -join "`n")

## Checks

$(($inv.Checks | ForEach-Object { "- $_" }) -join "`n")

## Edit boxes

Count: $($inv.EditCount)

## Right-pane static / labels (sample)

$(($inv.Statics | ForEach-Object { "- $_" }) -join "`n")

## Grid / list headers (MSAA sample)

$(($inv.Headers | ForEach-Object { "- $_" }) -join "`n")

## Safe probes

$probeLines

## Notes

- Destructive / persist tiles listed as SKIP — not clicked.
- Child dialogs closed with Cancel/Close/Esc; Confirm answered No.
"@
  [IO.File]::WriteAllText($path, $md, [Text.UTF8Encoding]::new($false))
  return $path
}

# ---- main ----
Log "START|page=$Page|start=$StartIndex|count=$Count"
if (-not $SkipOpenSetup) {
  if (-not (EnsureOnSetupShell)) { Log 'FAIL|cannot_open_setup'; exit 1 }
}
# If on main, open Set-Up
if ((Front).Text -eq 'HDPOS Smart V2') {
  $b = Get-HdKids (Get-HdMain) | Where-Object { $_.Text -eq 'Set-Up' } | Select-Object -First 1
  if ($b) { [HD]::Click($b.Hwnd, $true); Start-Sleep -Milliseconds 1800 }
}
PinSetupWin
ClickPageCircle $Page
Start-Sleep -Milliseconds 400

$list = @($Names[$Page])
$end = [Math]::Min($StartIndex + $Count - 1, $list.Count - 1)
for ($i = $StartIndex; $i -le $end; $i++) {
  $name = $list[$i]
  $safe = ($name -replace '[^a-zA-Z0-9]+', '_')
  Log "MODULE_BEGIN|$Page|$i|$name"
  EnsureOnSetupShell | Out-Null
  PinSetupWin
  $opened = OpenModule $name $i
  Log "MODULE_OPEN|$name|FRONT=$opened"
  if ($opened -ne $name -and $opened -ne 'Set-Up') {
    # still proceed — title may differ slightly
  }
  PinSetupWin
  $inv = InventoryModule $name
  try { Save-HdShot (Front).Hwnd (Join-Path $shots ("p{0}_{1:D2}_{2}_main.png" -f $Page, $i, $safe)) } catch {}
  # dump raw inventory sidecar
  $raw = @("TITLE=$($inv.Title)")
  $raw += ($inv.Tiles | ForEach-Object { "TILE|$($_.Name)|Dis=$($_.Disabled)" })
  $raw += ($inv.Buttons | ForEach-Object { "BTN|$_" })
  $raw += ($inv.Radios | ForEach-Object { "RADIO|$_" })
  $raw += ($inv.Checks | ForEach-Object { "CHECK|$_" })
  $raw += "EDITS|$($inv.EditCount)"
  $raw += ($inv.Headers | ForEach-Object { "HDR|$_" })
  [IO.File]::WriteAllLines((Join-Path $deep ("p{0}_{1:D2}_{2}.inv.txt" -f $Page, $i, $safe)), $raw)
  $probes = @()
  if (-not $InventoryOnly) {
    # Normalize expected title (ignore pipeline pollution)
    $modTitle = (Front).Text
    $probes = @(ProbeSafeTiles $inv $modTitle $safe)
    foreach ($p in $probes) { Log "PROBE|$name|$p" }
  } else {
    $probes = @('MODE|InventoryOnly')
    # Still toggle one filter radio if present (non-destructive)
    foreach ($r in @($inv.Radios | Where-Object { $_ -notmatch '^(1|2|3|4)$' } | Select-Object -First 3)) {
      $btn = Get-HdKids (Front).Hwnd | Where-Object { $_.Kind -eq 'radio' -and $_.Text.Trim() -eq $r } | Select-Object -First 1
      if ($btn) { $null = [HD]::Click($btn.Hwnd, $true); Start-Sleep -Milliseconds 300; $probes += "RADIO|$r" }
    }
  }
  $md = WriteDeepMd $name $Page $i $inv $probes
  Log "MODULE_DONE|$name|md=$md|tiles=$($inv.Tiles.Count)|btns=$($inv.Buttons.Count)"
}
Log "BATCH_DONE|page=$Page"
