# Probe one main-toolbar tile into behaviour_map/<folder>.
# Usage: .\behaviour_one.ps1 -Folder 12_Change_Cash_Register -TileName 'Change Cash Register'
param(
  [Parameter(Mandatory)] [string]$Folder,
  [Parameter(Mandatory)] [string]$TileName,
  [int]$MaxButtons = 15,
  [int]$MaxTiles = 10
)
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
$MapRoot = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map'
$dir = Join-Path $MapRoot $Folder
$shot = Join-Path $dir 'screenshots'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
$probeLog = Join-Path $dir 'probes.txt'
function Front { Get-HdFront }
function Kids { Get-HdKids (Front).Hwnd }
function Log([string]$s) { Add-Content $probeLog $s; Write-Output $s }
function EnsureMain {
  for ($i = 0; $i -lt 30; $i++) {
    $tops = @(Get-HdTop | Where-Object { $_.Class -notmatch 'IME|MSCTF|tooltip' })
    $main = Get-HdMain
    $extra = @($tops | Where-Object { $_.Hwnd -ne $main })
    if ($extra.Count -eq 0 -and ((Front).Text -eq 'HDPOS Smart V2')) { return $true }
    # prefer exception Continue on any top window
    $acted = $false
    foreach ($w in $extra) {
      $kids = @(Get-HdKids $w.Hwnd)
      $cont = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Continue' } | Select-Object -First 1
      $quit = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Quit' } | Select-Object -First 1
      if ($cont -and $quit) { Invoke-HdClick $cont.Hwnd; Start-Sleep -Milliseconds 800; $acted = $true; break }
    }
    if ($acted) { continue }
    foreach ($w in $extra) {
      $kids = @(Get-HdKids $w.Hwnd)
      $btn = $null
      if ($w.Text -eq 'Manage Document Note') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Close' } | Select-Object -First 1 }
      elseif ($w.Text -match '^(Information|Error|Warning)$') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1 }
      elseif ($w.Text -match 'Confirm') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'No' } | Select-Object -First 1 }
      else { $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No|Go Back To Main Screen)$') } | Select-Object -First 1 }
      if ($btn) { Invoke-HdClick $btn.Hwnd; Start-Sleep -Milliseconds 800; $acted = $true; break }
    }
    if (-not $acted -and $extra.Count -gt 0) { [HD]::Key($extra[0].Hwnd, 0x1B); Start-Sleep -Milliseconds 650 }
  }
  return ((Get-HdTop | Where-Object { $_.Hwnd -ne (Get-HdMain) }).Count -eq 0)
}
function CloseTo([string]$parent) {
  for ($i = 0; $i -lt 15; $i++) {
    if (DismissIfException) { continue }
    $f = Front
    if ($f.Text -eq $parent) { return $true }
    if ($f.Text -eq 'HDPOS Smart V2') { return $false }
    $kids = @(Get-HdKids $f.Hwnd)
    $btn = $null
    if ($f.Text -eq 'Manage Document Note') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Close' } | Select-Object -First 1
    } elseif ($f.Text -match '^(Information|Error|Warning)$') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
    } elseif ($f.Text -match 'Confirm') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'No' } | Select-Object -First 1
    } else {
      $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No)$') } | Select-Object -First 1
    }
    if ($btn) { Invoke-HdClick $btn.Hwnd } else { [HD]::Key($f.Hwnd, 0x1B) }
    Start-Sleep -Milliseconds 650
  }
  return ((Front).Text -eq $parent)
}
function IsDestructive([string]$t) {
  $x = ($t -replace '&', '').Trim()
  # -> often opens Save As export; OK changes parent state
  return $x -match '^(Save|Save && Print|Accept|Accept && Print|Print \(F5\)|Print|OK|Yes|Delete|Send email|Send SMS|Post|Approve|Estimate|Express Pay|Load Missing Numbers|->)$'
}
function DismissIfException {
  $f = Front
  $kids = @(Kids)
  $cont = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Continue' } | Select-Object -First 1
  $quit = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Quit' } | Select-Object -First 1
  if ($cont -and $quit) {
    $st = @($kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 6)
    Log "EXCEPTION|$($st -join ' || ')"
    Invoke-HdClick $cont.Hwnd
    Start-Sleep -Milliseconds 900
    return $true
  }
  return $false
}

# reset folder probes / keep screenshots folder
'' | Set-Content $probeLog
Get-ChildItem $shot -File -ErrorAction SilentlyContinue | Remove-Item -Force -ErrorAction SilentlyContinue

EnsureMain | Out-Null
$main = Get-HdMain
Save-HdShot $main (Join-Path $shot '000_main_before.png')
$tile = @(Get-HdTiles $main | Where-Object { $_.Name -eq $TileName })[0]
if (-not $tile) { Log "MISSING_TILE|$TileName"; exit 2 }
Log "TILE_STATE|Disabled=$($tile.Disabled)|Cx=$($tile.Cx)|Cy=$($tile.Cy)"
if ($tile.Disabled) {
  Log "DISABLED_ON_MAIN|$TileName"
  Save-HdShot $main (Join-Path $shot '001_disabled_on_main.png')
  exit 0
}

Invoke-HdTile $tile
Start-Sleep -Milliseconds 1300
$parent = (Front).Text
Log "OPENED|$parent"
# inventory
$lines = @("WINDOW=$parent")
foreach ($k in @(Kids)) { $lines += "CTRL|$($k.Class)|$($k.Kind)|en=$($k.En)|L=$($k.L)|T=$($k.T)|W=$($k.W)|H=$($k.H)|$($k.Text)" }
foreach ($t in @(Get-HdTiles (Front).Hwnd)) { $lines += "TILE|Idx=$($t.Idx)|Dis=$($t.Disabled)|Cx=$($t.Cx)|Cy=$($t.Cy)|$($t.Name)" }
[IO.File]::WriteAllLines((Join-Path $shot 'raw_001_open.txt'), $lines)
Save-HdShot (Front).Hwnd (Join-Path $shot '001_window_open.png')

if ($parent -eq 'HDPOS Smart V2') {
  Log 'OPEN_FAILED_STILL_MAIN'
  exit 3
}

# probe enabled push buttons on parent only — Cancel/Close last
$n = 0
$btns = @(Kids | Where-Object { $_.Kind -eq 'push' -and $_.En -eq 'en' })
$btns = @($btns | Where-Object { ($_.Text -replace '&', '') -notmatch '^(Cancel|Close|Go Back To Main Screen)$' }) + @($btns | Where-Object { ($_.Text -replace '&', '') -match '^(Cancel|Close|Go Back To Main Screen)$' })
foreach ($b in $btns) {
  if ($n -ge $MaxButtons) { break }
  if ((Front).Text -ne $parent) {
    if (DismissIfException) { }
    CloseTo $parent | Out-Null
    if ((Front).Text -ne $parent) { break }
  }
  $cap = $b.Text.Trim()
  if (IsDestructive $cap) { Log "SKIP_DESTRUCTIVE|$cap"; continue }
  # defer exit buttons until end
  if (($cap -replace '&', '') -match '^(Cancel|Close|Go Back To Main Screen)$') { continue }
  $live = Kids | Where-Object { $_.Kind -eq 'push' -and $_.Text -eq $b.Text -and $_.L -eq $b.L -and $_.T -eq $b.T } | Select-Object -First 1
  if (-not $live) { continue }
  $n++
  Invoke-HdClick $live.Hwnd
  Start-Sleep -Milliseconds 950
  if (DismissIfException) { Log "CLICK|$cap|EXCEPTION_DISMISSED"; continue }
  $after = (Front).Text
  if ($after -ne $parent) {
    $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 10)
    $safe = ($cap -replace '[^a-zA-Z0-9]+', '_')
    if ($safe.Length -gt 40) { $safe = $safe.Substring(0, 40) }
    if ([string]::IsNullOrWhiteSpace($safe)) { $safe = 'blank' }
    Save-HdShot (Front).Hwnd (Join-Path $shot ("probe_{0:D2}_{1}.png" -f $n, $safe))
    Log "CLICK|$cap|OPENS|$after|MSG|$($st -join ' || ')"
    $cl = @("CHILD=$after")
    foreach ($k in @(Kids | Select-Object -First 80)) { $cl += "CTRL|$($k.Class)|$($k.Kind)|en=$($k.En)|$($k.Text)" }
    foreach ($t in @(Get-HdTiles (Front).Hwnd | Select-Object -First 40)) { $cl += "TILE|$($t.Name)|Dis=$($t.Disabled)" }
    [IO.File]::WriteAllLines((Join-Path $shot ("child_{0:D2}.txt" -f $n)), $cl)
    CloseTo $parent | Out-Null
    DismissIfException | Out-Null
  } else {
    Log "CLICK|$cap|STAY|$after"
  }
}

# probe tiles on parent only (not main)
if ((Front).Text -eq $parent) {
  $ti = 0
  $tiles = @(Get-HdTiles (Front).Hwnd | Where-Object { $_.Name -and -not $_.Disabled })
  foreach ($t in $tiles) {
    if ($ti -ge $MaxTiles) { break }
    if ((Front).Text -ne $parent) { break }
    if ($t.Name -match 'Save|Delete|Print|Send Email|Send SMS|Email|SMS') { Log "SKIP_TILE|$($t.Name)"; continue }
    $ti++
    Invoke-HdTile $t
    Start-Sleep -Milliseconds 950
    if (DismissIfException) {
      Log "TILE|$($t.Name)|EXCEPTION_NRE_NO_SELECTION"
      continue
    }
    $after = (Front).Text
    $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 10)
    $safe = ($t.Name -replace '[^a-zA-Z0-9]+', '_')
    if ($safe.Length -gt 40) { $safe = $safe.Substring(0, 40) }
    Save-HdShot (Front).Hwnd (Join-Path $shot ("tile_{0:D2}_{1}.png" -f $ti, $safe))
    Log "TILE|$($t.Name)|OPENS|$after|MSG|$($st -join ' || ')"
    if ($after -ne $parent) {
      $cl = @("CHILD=$after")
      foreach ($k in @(Kids | Select-Object -First 80)) { $cl += "CTRL|$($k.Class)|$($k.Kind)|en=$($k.En)|$($k.Text)" }
      [IO.File]::WriteAllLines((Join-Path $shot ("tile_child_{0:D2}.txt" -f $ti)), $cl)
      CloseTo $parent | Out-Null
      DismissIfException | Out-Null
    }
  }
}

# exit parent
if ((Front).Text -eq $parent) {
  $cancel = Kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|Go Back To Main Screen)$') } | Sort-Object T -Descending | Select-Object -First 1
  if ($cancel) {
    Invoke-HdClick $cancel.Hwnd
    Start-Sleep -Milliseconds 900
    $after = (Front).Text
    Log "EXIT|$($cancel.Text)|NOW|$after"
    if ($after -match 'Confirm') {
      $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
      Log "CONFIRM_MSG|$($st -join ' || ')"
      Save-HdShot (Front).Hwnd (Join-Path $shot '090_confirm_exit.png')
      $yes = Kids | Where-Object { ($_.Text -replace '&', '') -eq 'Yes' } | Select-Object -First 1
      if ($yes) { Invoke-HdClick $yes.Hwnd; Start-Sleep -Milliseconds 800 }
    }
  }
}
EnsureMain | Out-Null
Save-HdShot (Get-HdMain) (Join-Path $shot '099_main_after.png')
Log "FINAL|$((Front).Text)"
