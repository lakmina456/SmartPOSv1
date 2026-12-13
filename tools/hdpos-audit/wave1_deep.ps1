# Wave 1 deep probes: 16,18,19,20,17,15,23/24 empty — validation only.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
$MapRoot = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map'

function Ensure-Main {
  $main = Get-HdMain
  for ($i = 0; $i -lt 20; $i++) {
    $tops = @(Get-HdTop | Where-Object { $_.Class -notmatch 'IME|MSCTF|tooltip' -and $_.Hwnd -ne $main })
    if ($tops.Count -eq 0) { return $true }
    $f = $tops[0]; $kids = @(Get-HdKids $f.Hwnd)
    $cont = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Continue' } | Select-Object -First 1
    $quit = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Quit' } | Select-Object -First 1
    if ($cont -and $quit) { Invoke-HdClick $cont.Hwnd; Start-Sleep 600; continue }
    $btn = $null
    if ($f.Text -match '^(Information|Error|Warning)$') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
    } elseif ($f.Text -match 'Confirm') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'No' } | Select-Object -First 1
    } else {
      $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No|Go Back To Main Screen)$') } | Select-Object -First 1
    }
    if ($btn) { Invoke-HdClick $btn.Hwnd } else { [HD]::Key($f.Hwnd, 0x1B) }
    Start-Sleep 600
  }
  return $true
}
function Close-To([string]$parent) {
  for ($i = 0; $i -lt 12; $i++) {
    $f = Get-HdFront
    if ($f.Text -eq $parent) { return $true }
    if ($f.Text -eq 'HDPOS Smart V2') { return $false }
    $kids = @(Get-HdKids $f.Hwnd)
    $cont = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Continue' } | Select-Object -First 1
    $quit = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Quit' } | Select-Object -First 1
    if ($cont -and $quit) { Invoke-HdClick $cont.Hwnd; Start-Sleep 600; continue }
    $btn = $null
    if ($f.Text -match '^(Information|Error|Warning)$') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
    } elseif ($f.Text -match 'Confirm') {
      $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'No' } | Select-Object -First 1
    } else {
      $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No)$') } | Select-Object -First 1
    }
    if ($btn) { Invoke-HdClick $btn.Hwnd } else { [HD]::Key($f.Hwnd, 0x1B) }
    Start-Sleep 600
  }
  return ((Get-HdFront).Text -eq $parent)
}
function MsgFront {
  $st = @((Get-HdKids (Get-HdFront).Hwnd) | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } |
    ForEach-Object { $_.Text.Trim() } | Select-Object -First 8) -join ' || '
  return $st
}

Ensure-Main | Out-Null
$main = Get-HdMain
[HD]::Sys($main, 0xF030)
Start-Sleep 400

# ---- 16 F3 empty ----
$dir = Join-Path $MapRoot '16_Change_Item_Price'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L16([string]$s) { Add-Content $log $s; Write-Output "16|$s" }
Save-HdShot $main (Join-Path $shot '200_main_before.png')
# F3 via posted key on main
[HD]::Key($main, 0x72) # F3
Start-Sleep 900
$f = Get-HdFront
L16 "F3_EMPTY|$($f.Text)|$(MsgFront)"
Save-HdShot $f.Hwnd (Join-Path $shot '201_f3_empty.png')
if ($f.Text -match 'Information|Error') {
  $ok = @(Get-HdKids $f.Hwnd) | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
  if ($ok) { Invoke-HdClick $ok.Hwnd; Start-Sleep 600 }
}
L16 'DONE_16'

# ---- 18 Purchase Price empty (tile DIS) ----
$dir = Join-Path $MapRoot '18_Show_Purchase_Price'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L18([string]$s) { Add-Content $log $s; Write-Output "18|$s" }
Ensure-Main | Out-Null
$main = Get-HdMain
$tile = @(Get-HdTiles $main | Where-Object { $_.Name -eq 'Show Purchase Price' })[0]
L18 "TILE|Dis=$($tile.Disabled)|Cx=$($tile.Cx)|Cy=$($tile.Cy)"
if (-not $tile.Disabled) {
  Invoke-HdTile $tile; Start-Sleep 900
  L18 "OPENED|$((Get-HdFront).Text)|$(MsgFront)"
  Close-To 'HDPOS Smart V2' | Out-Null
}
L18 'DONE_18'

# ---- 19 Spot empty DIS ----
$dir = Join-Path $MapRoot '19_Add_Spot_Discount'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L19([string]$s) { Add-Content $log $s; Write-Output "19|$s" }
Ensure-Main | Out-Null
$main = Get-HdMain
$tile = @(Get-HdTiles $main | Where-Object { $_.Name -eq 'Add Spot Discount' })[0]
L19 "TILE|Dis=$($tile.Disabled)"
L19 'DONE_19'

# ---- 20 Cancel Spot empty DIS ----
$dir = Join-Path $MapRoot '20_Cancel_Spot_Discount'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L20([string]$s) { Add-Content $log $s; Write-Output "20|$s" }
$tile = @(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Cancel Spot Discount' })[0]
L20 "TILE|Dis=$($tile.Disabled)"
L20 'DONE_20'

# ---- 17 Change Business Location ----
$dir = Join-Path $MapRoot '17_Change_Business_Location'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L17([string]$s) { Add-Content $log $s; Write-Output "17|$s" }
Ensure-Main | Out-Null
$main = Get-HdMain
$tile = @(Get-HdTiles $main | Where-Object { $_.Name -eq 'Change Business Location' })[0]
L17 "TILE|Dis=$($tile.Disabled)|Cx=$($tile.Cx)|Cy=$($tile.Cy)"
Invoke-HdTile $tile; Start-Sleep 1200
$parent = (Get-HdFront).Text
L17 "OPENED|$parent"
Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '201_window_open.png')
$kids = @(Get-HdKids (Get-HdFront).Hwnd)
$kids | Where-Object { $_.Kind -eq 'push' -or $_.Text -match 'Select|Address|Location|Register' } |
  ForEach-Object { L17 "CTRL|$($_.Kind)|en=$($_.En)|$($_.Text)" }
# Esc
[HD]::Key((Get-HdFront).Hwnd, 0x1B); Start-Sleep 700
L17 "AFTER_ESC|$((Get-HdFront).Text)"
# Reopen Cancel
Ensure-Main | Out-Null
Invoke-HdTile (@(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Change Business Location' })[0])
Start-Sleep 1000
$cancel = @(Get-HdKids (Get-HdFront).Hwnd) | Where-Object { ($_.Text -replace '&', '') -eq 'Cancel' } | Select-Object -First 1
if ($cancel) { Invoke-HdClick $cancel.Hwnd; Start-Sleep 700 }
L17 "AFTER_CANCEL|$((Get-HdFront).Text)"
L17 'DONE_17'

# ---- 15 Receive Payment ----
$dir = Join-Path $MapRoot '15_Receive_Payments'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L15([string]$s) { Add-Content $log $s; Write-Output "15|$s" }
Ensure-Main | Out-Null
$main = Get-HdMain
$tile = @(Get-HdTiles $main | Where-Object { $_.Name -eq 'Receive Payments' })[0]
Invoke-HdTile $tile; Start-Sleep 1400
$parent = (Get-HdFront).Text
L15 "OPENED|$parent"
Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '201_window_open.png')
# Save empty customer
$save = @(Get-HdKids (Get-HdFront).Hwnd) | Where-Object { $_.Text -match '^Save \(F8\)$' } | Select-Object -First 1
if ($save) {
  Invoke-HdClick $save.Hwnd; Start-Sleep 900
  L15 "SAVE_EMPTY|$((Get-HdFront).Text)|$(MsgFront)"
  Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '202_save_no_customer.png')
  Close-To $parent | Out-Null
}
# Pick Message
$pick = @(Get-HdKids (Get-HdFront).Hwnd) | Where-Object { $_.Text -match 'Pick Message' } | Select-Object -First 1
if ($pick) {
  Invoke-HdClick $pick.Hwnd; Start-Sleep 900
  L15 "PICK|$((Get-HdFront).Text)|$(MsgFront)"
  Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '203_pick_message.png')
  Close-To $parent | Out-Null
}
# View Invoice empty grid
$tiles = @(Get-HdTiles (Get-HdFront).Hwnd)
foreach ($t in @($tiles | Where-Object { $_.Name -match 'View Sales Invoice|Select All Invoice|Unselect All Invoice|Invert Invoice' })) {
  if ($t.Disabled) { L15 "DIS|$($t.Name)"; continue }
  Invoke-HdTile $t; Start-Sleep 800
  $front = Get-HdFront
  if ($front.Text -ne $parent) {
    L15 "TILE|$($t.Name)|$($front.Text)|$(MsgFront)"
    Close-To $parent | Out-Null
  } else { L15 "STAY|$($t.Name)" }
}
[HD]::Key((Get-HdFront).Hwnd, 0x1B); Start-Sleep 800
L15 "AFTER_ESC|$((Get-HdFront).Text)"
Ensure-Main | Out-Null
L15 'DONE_15'

# ---- 23/24 empty pay ----
$dir = Join-Path $MapRoot '23_Main_Right_Pay_Header'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L23([string]$s) { Add-Content $log $s; Write-Output "23|$s" }
Ensure-Main | Out-Null
$main = Get-HdMain
# Pay Now F8
[HD]::Key($main, 0x77)
Start-Sleep 900
L23 "F8_EMPTY|$((Get-HdFront).Text)|$(MsgFront)"
Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '201_pay_now_empty.png')
Close-To 'HDPOS Smart V2' | Out-Null
# Estimate F11
Ensure-Main | Out-Null
$main = Get-HdMain
[HD]::Key($main, 0x7A)
Start-Sleep 900
L23 "F11_EMPTY|$((Get-HdFront).Text)|$(MsgFront)"
Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '202_estimate_empty.png')
Close-To 'HDPOS Smart V2' | Out-Null
L23 'DONE_23'

$dir = Join-Path $MapRoot '24_Express_Pay'
$shot = Join-Path $dir 'screenshots'
$log = Join-Path $dir 'deep_probes.txt'
New-Item -ItemType Directory -Force -Path $shot | Out-Null
'' | Set-Content $log
function L24([string]$s) { Add-Content $log $s; Write-Output "24|$s" }
Ensure-Main | Out-Null
$main = Get-HdMain
[HD]::Key($main, 0x74) # F5
Start-Sleep 900
L24 "F5_EMPTY|$((Get-HdFront).Text)|$(MsgFront)"
Save-HdShot (Get-HdFront).Hwnd (Join-Path $shot '200_f5_empty.png')
Close-To 'HDPOS Smart V2' | Out-Null
L24 'DONE_24'

Ensure-Main | Out-Null
Write-Output 'WAVE1_DEEP_DONE'
