. "$PSScriptRoot\audit.ps1"
$S = '01 Main Billing - empty invoice'
$main = Get-HdMain
function Brief($r) {
    Show-HdRec $r
    foreach ($w in $r.newWindows) { if ($w.controls.Count -le 14) { $w.controls | ForEach-Object { "      $_" } } }
}
function Step([string]$name, [scriptblock]$act, [switch]$KeepOpen) {
    $r = Invoke-HdProbe -Screen $S -Name $name -Act $act
    Brief $r
    if ($r.newWindows.Count -and -not $KeepOpen) { $ok = Close-HdFront; if (-not $ok) { "   !! could not close dialog" } }
}
function Btn([string]$rx) { (Get-HdKids $main | Where-Object { $_.Kind -eq 'push' -and $_.Text -match $rx } | Select-Object -First 1).Hwnd }

# Right-hand action buttons (empty invoice)
foreach ($b in @(
    @('Change Quantity F2', 'Change\s+Quantity'), @('Remove Item F4', 'Remove\s+Item'), @('Hold Invoice F6', 'Hold\s+Invoice'),
    @('Pick Held Invoice F7', 'Pick\s+Held'), @('Cancel Invoice F10', 'Cancel\s+Invoice'), @('Show Tax Details (1st click: on)', 'Show\s+Tax|Hide\s+Tax'), @('Show Tax Details (2nd click: off)', 'Show\s+Tax|Hide\s+Tax'),
    @('Show Offer Details F12 (1st click: on)', 'Offer\s+Details'), @('Show Offer Details F12 (2nd click: off)', 'Offer\s+Details'), @('Set-Up', '^Set-Up'), @('Estimate F11', '^Estimate'),
    @('Save and Print Estimate Alt F11', 'Save\s*&&?\s*Print'), @('Express Pay F5', 'Express'), @('Pay Now F8', '^Pay\s+Now')
)) {
    $h = Btn $b[1]; if (-not $h) { "-- not found: $($b[0])"; continue }
    $hh = $h; Step $b[0] { [HD]::Click($hh) }.GetNewClosure()
}
