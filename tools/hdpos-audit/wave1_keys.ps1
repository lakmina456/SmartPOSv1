$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
function FrontMsg {
  $f = Get-HdFront
  $st = @((Get-HdKids $f.Hwnd) | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } |
    ForEach-Object { $_.Text.Trim() } | Select-Object -First 6) -join ' || '
  return "$($f.Text)|$st"
}
function DismissInfo {
  $f = Get-HdFront
  $ok = @(Get-HdKids $f.Hwnd) | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1
  if ($ok) { Invoke-HdClick $ok.Hwnd } else { [HD]::Key($f.Hwnd, 0x1B) }
  Start-Sleep -Milliseconds 500
}
$main = Get-HdMain
if (-not $main) { Write-Output 'NO_MAIN'; exit 1 }
[HD]::Sys($main, 0xF030)
Start-Sleep -Milliseconds 400
Write-Output "MAIN_OK|$main"

[HD]::Key($main, 0x72)
Start-Sleep -Milliseconds 900
Write-Output "F3|$(FrontMsg)"
DismissInfo

[HD]::Key((Get-HdMain), 0x74)
Start-Sleep -Milliseconds 900
Write-Output "F5|$(FrontMsg)"
DismissInfo

[HD]::Key((Get-HdMain), 0x77)
Start-Sleep -Milliseconds 900
Write-Output "F8|$(FrontMsg)"
DismissInfo

[HD]::Key((Get-HdMain), 0x7A)
Start-Sleep -Milliseconds 900
Write-Output "F11|$(FrontMsg)"
DismissInfo

$tile = @(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Change Business Location' })[0]
Write-Output "LOC_TILE|Dis=$($tile.Disabled)|Cx=$($tile.Cx)"
Invoke-HdTile $tile
Start-Sleep -Milliseconds 1100
Write-Output "LOC|$(FrontMsg)"
Save-HdShot (Get-HdFront).Hwnd 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\17_Change_Business_Location\screenshots\201_window_open.png'
[HD]::Key((Get-HdFront).Hwnd, 0x1B)
Start-Sleep -Milliseconds 700
Write-Output "LOC_ESC|$((Get-HdFront).Text)"

$pp = @(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Show Purchase Price' })[0]
$sp = @(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Add Spot Discount' })[0]
$cs = @(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Cancel Spot Discount' })[0]
Write-Output "PP|Dis=$($pp.Disabled)"
Write-Output "SPOT|Dis=$($sp.Disabled)"
Write-Output "CANCEL_SPOT|Dis=$($cs.Disabled)"

$rp = @(Get-HdTiles (Get-HdMain) | Where-Object { $_.Name -eq 'Receive Payments' })[0]
Invoke-HdTile $rp
Start-Sleep -Milliseconds 1300
Write-Output "RP|$((Get-HdFront).Text)"
Save-HdShot (Get-HdFront).Hwnd 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\15_Receive_Payments\screenshots\201_window_open.png'
$save = @(Get-HdKids (Get-HdFront).Hwnd) | Where-Object { $_.Text -match '^Save \(F8\)$' } | Select-Object -First 1
if ($save) {
  Invoke-HdClick $save.Hwnd
  Start-Sleep -Milliseconds 900
  Write-Output "RP_SAVE|$(FrontMsg)"
  Save-HdShot (Get-HdFront).Hwnd 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\15_Receive_Payments\screenshots\202_save_no_customer.png'
  DismissInfo
}
[HD]::Key((Get-HdFront).Hwnd, 0x1B)
Start-Sleep -Milliseconds 700
Write-Output "FINAL|$((Get-HdFront).Text)"
Write-Output 'WAVE1_KEYS_DONE'
