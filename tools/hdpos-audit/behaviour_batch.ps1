# Batch behaviour-map probes for remaining main toolbar tiles.
# Safe only: never clicks Save/Print/OK-on-change/Yes-on-destructive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"

$MapRoot = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map'
function Front { Get-HdFront }
function Kids { Get-HdKids (Front).Hwnd }
function EnsureMain {
  for ($i = 0; $i -lt 20; $i++) {
    $f = Front
    if ($f.Text -eq 'HDPOS Smart V2') { return $true }
    $kids = @(Get-HdKids $f.Hwnd)
    $btn = $null
    if ($f.Text -eq 'Manage Document Note') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Close' } | Select-Object -First 1
    } elseif ($f.Text -match 'Information|Error|Warning') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
    } elseif ($f.Text -match 'Confirm') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'No' } | Select-Object -First 1
    } else {
      $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No)$') } | Select-Object -First 1
    }
    if ($btn) { [HD]::Click($btn.Hwnd, $true) } else { [HD]::Key($f.Hwnd, 0x1B) }
    Start-Sleep -Milliseconds 600
  }
  return ((Front).Text -eq 'HDPOS Smart V2')
}
function CloseToParent([string]$parent) {
  for ($i = 0; $i -lt 12; $i++) {
    $f = Front
    if ($f.Text -eq $parent -or $f.Text -eq 'HDPOS Smart V2') { return }
    $kids = @(Get-HdKids $f.Hwnd)
    if ($f.Text -eq 'Manage Document Note') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Close' } | Select-Object -First 1
    } elseif ($f.Text -match 'Information|Error|Warning') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
    } else {
      $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No)$') } | Select-Object -First 1
      if (-not $btn) { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1 }
    }
    if ($btn) { [HD]::Click($btn.Hwnd, $true) } else { [HD]::Key($f.Hwnd, 0x1B) }
    Start-Sleep -Milliseconds 650
  }
}
function SkipDestructive([string]$t) {
  $x = ($t -replace '&', '').Trim()
  return $x -match '^(Save|Save && Print|Accept|Accept && Print|Print|OK|Yes|Delete|Remove|Send email|Send SMS|Post|Approve|Estimate)'
}
function DumpWindow([string]$dir, [string]$tag) {
  $f = Front
  $path = Join-Path $dir "raw_$tag.txt"
  $lines = @("WINDOW=$($f.Text)", "HWND=$($f.Hwnd)")
  foreach ($k in @(Kids)) {
    $lines += "CTRL|$($k.Class)|$($k.Kind)|en=$($k.En)|L=$($k.L)|T=$($k.T)|W=$($k.W)|H=$($k.H)|$($k.Text)"
  }
  foreach ($t in @(Get-HdTiles $f.Hwnd)) {
    $lines += "TILE|Idx=$($t.Idx)|Dis=$($t.Disabled)|Cx=$($t.Cx)|Cy=$($t.Cy)|$($t.Name)"
  }
  [IO.File]::WriteAllLines($path, $lines)
  Save-HdShot $f.Hwnd (Join-Path $dir "shot_$tag.png")
  return $f.Text
}
function ProbeSafeButtons([string]$dir, [string]$parentTitle, [int]$max = 12) {
  $probed = @{}
  $n = 0
  $buttons = @(Kids | Where-Object { $_.Kind -eq 'push' -and $_.En -eq 'en' })
  foreach ($b in $buttons) {
    if ($n -ge $max) { break }
    $cap = $b.Text.Trim()
    $key = "$cap@$($b.L),$($b.T)"
    if ($probed.ContainsKey($key)) { continue }
    if (SkipDestructive $cap) {
      Add-Content (Join-Path $dir 'probes.txt') "SKIP_DESTRUCTIVE|$cap"
      continue
    }
    $probed[$key] = $true
    $n++
    $before = (Front).Text
    try {
      Invoke-HdClick $b.Hwnd
      Start-Sleep -Milliseconds 900
      $after = (Front).Text
      $msg = ''
      if ($after -ne $parentTitle -and $after -ne $before) {
        $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
        $msg = ($st | Select-Object -First 8) -join ' || '
        Save-HdShot (Front).Hwnd (Join-Path $dir ("probe_{0:D2}_{1}.png" -f $n, ($cap -replace '[^a-zA-Z0-9]+', '_' | ForEach-Object { $_.Substring(0, [Math]::Min(40, $_.Length)) })))
        Add-Content (Join-Path $dir 'probes.txt') "CLICK|$cap|OPENS|$after|MSG|$msg"
        CloseToParent $parentTitle
      } else {
        Add-Content (Join-Path $dir 'probes.txt') "CLICK|$cap|STAY|$after"
      }
    } catch {
      Add-Content (Join-Path $dir 'probes.txt') "CLICK|$cap|ERR|$($_.Exception.Message)"
      CloseToParent $parentTitle
    }
  }
  # tiles
  $tiles = @(Get-HdTiles (Front).Hwnd | Where-Object { -not $_.Disabled -and $_.Name })
  $ti = 0
  foreach ($t in $tiles) {
    if ($ti -ge 8) { break }
    if ($t.Name -match 'Save|Delete|Print|Send|Email|SMS') {
      Add-Content (Join-Path $dir 'probes.txt') "SKIP_TILE|$($t.Name)"
      continue
    }
    $ti++
    try {
      Invoke-HdTile $t
      Start-Sleep -Milliseconds 900
      $after = (Front).Text
      $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
      $msg = ($st | Select-Object -First 8) -join ' || '
      Save-HdShot (Front).Hwnd (Join-Path $dir ("tile_{0:D2}_{1}.png" -f $ti, ($t.Name -replace '[^a-zA-Z0-9]+', '_' | ForEach-Object { $_.Substring(0, [Math]::Min(40, $_.Length)) })))
      Add-Content (Join-Path $dir 'probes.txt') "TILE|$($t.Name)|OPENS|$after|MSG|$msg"
      if ($after -ne $parentTitle) { CloseToParent $parentTitle }
    } catch {
      Add-Content (Join-Path $dir 'probes.txt') "TILE|$($t.Name)|ERR|$($_.Exception.Message)"
      CloseToParent $parentTitle
    }
  }
}
function RunTileEntry([string]$folder, [string]$tileName, [string]$expectedTitlePattern) {
  EnsureMain | Out-Null
  $dir = Join-Path $MapRoot $folder
  New-Item -ItemType Directory -Force -Path (Join-Path $dir 'screenshots') | Out-Null
  '' | Set-Content (Join-Path $dir 'probes.txt')
  $main = Get-HdMain
  Save-HdShot $main (Join-Path $dir 'screenshots\000_main_before.png')
  $tile = @(Get-HdTiles $main | Where-Object { $_.Name -eq $tileName })[0]
  if (-not $tile) {
    Add-Content (Join-Path $dir 'probes.txt') "MISSING_TILE|$tileName"
    Write-Output "MISSING $tileName"
    return
  }
  Add-Content (Join-Path $dir 'probes.txt') "TILE_STATE|Disabled=$($tile.Disabled)|Cx=$($tile.Cx)"
  if ($tile.Disabled) {
    Write-Output "DISABLED $tileName"
    DumpWindow (Join-Path $dir 'screenshots') 'main_tile_disabled_context' | Out-Null
    return
  }
  Invoke-HdTile $tile
  Start-Sleep -Milliseconds 1200
  $title = DumpWindow (Join-Path $dir 'screenshots') '001_open'
  Write-Output "OPENED $tileName -> $title"
  Add-Content (Join-Path $dir 'probes.txt') "OPENED|$title"
  ProbeSafeButtons (Join-Path $dir 'screenshots') $title
  # Prefer Cancel to exit parent
  $cancel = Kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close)$') } | Sort-Object T -Descending | Select-Object -First 1
  if ($cancel) {
    Invoke-HdClick $cancel.Hwnd
    Start-Sleep -Milliseconds 900
    $after = (Front).Text
    Add-Content (Join-Path $dir 'probes.txt') "EXIT|$($cancel.Text)|NOW|$after"
    if ($after -match 'Confirm') {
      $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() })
      Add-Content (Join-Path $dir 'probes.txt') "CONFIRM_MSG|$($st -join ' || ')"
      Save-HdShot (Front).Hwnd (Join-Path $dir 'screenshots\090_confirm_exit.png')
      $yes = Kids | Where-Object { ($_.Text -replace '&', '') -eq 'Yes' } | Select-Object -First 1
      if ($yes) { Invoke-HdClick $yes.Hwnd; Start-Sleep -Milliseconds 800 }
    }
  }
  EnsureMain | Out-Null
  Save-HdShot (Get-HdMain) (Join-Path $dir 'screenshots\099_main_after.png')
  Write-Output "DONE $tileName front=$((Front).Text)"
}

# --- entries ---
RunTileEntry '12_Change_Cash_Register' 'Change Cash Register' 'Change'
RunTileEntry '13_Sales_Invoice' 'Sales Invoice' 'Sales Invoice'
RunTileEntry '14_Sales_Return' 'Sales Return' 'Sales Return'
RunTileEntry '15_Receive_Payments' 'Receive Payments' 'Receive'
RunTileEntry '16_Change_Item_Price' 'Change Item Price (F3)' 'Change'
RunTileEntry '17_Change_Business_Location' 'Change Business Location' 'Change'
RunTileEntry '18_Show_Purchase_Price' 'Show Purchase Price' 'Purchase'
RunTileEntry '19_Add_Spot_Discount' 'Add Spot Discount' 'Spot'
RunTileEntry '20_Cancel_Spot_Discount' 'Cancel Spot Discount' 'Spot'
RunTileEntry '21_Pictorial_Billing' 'Pictorial Billing' 'Pictorial'
RunTileEntry '22_Switch_User' 'Switch User' 'Switch'

Write-Output 'BATCH_TOOLBAR_DONE'
EnsureMain | Out-Null
Write-Output "FRONT=$((Front).Text)"
