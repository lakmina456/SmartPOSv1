. "$PSScriptRoot\audit.ps1"
$S = '02 Main Billing - invoice with 1 item'
$main = Get-HdMain
function Brief($r) {
    Show-HdRec $r
    foreach ($w in $r.newWindows) { if ($w.controls.Count -le 14) { $w.controls | ForEach-Object { "      $_" } } }
}
function Step([string]$name, [scriptblock]$act) {
    $r = Invoke-HdProbe -Screen $S -Name $name -Act $act
    Brief $r
    if ($r.newWindows.Count) { $ok = Close-HdFront; if (-not $ok) { "   !! could not close dialog"; Get-HdTop | % { "      open: '$($_.Text)' $($_.Hwnd)" } } }
}
function Btn([string]$rx) { (Get-HdKids $main | Where-Object { $_.Kind -eq 'push' -and $_.Text -match $rx } | Select-Object -First 1).Hwnd }
function Tile([string]$nm) { Get-HdTiles $main | Where-Object { $_.Name -like "$nm*" } | Select-Object -First 1 }

$h = Btn 'Change\s+Quantity'; Step 'Change Quantity F2' { [HD]::Click($h) }.GetNewClosure()
$t = Tile 'Change Item Price'; Step 'Tile: Change Item Price (F3)' { [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) }.GetNewClosure()
$t = Tile 'Show Purchase Price'; Step 'Tile: Show Purchase Price' { [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) }.GetNewClosure()
$t = Tile 'Add Spot Discount'; Step 'Tile: Add Spot Discount' { [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) }.GetNewClosure()
$t = Tile 'Cancel Spot Discount'; Step 'Tile: Cancel Spot Discount (no spot applied)' { [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) }.GetNewClosure()
$h = Btn 'Show\s+Stock'; Step 'Show Stock' { [HD]::Click($h) }.GetNewClosure()
$h = Btn 'Remove\s+Item'; Step 'Remove Item F4 (answer No)' { [HD]::Click($h) }.GetNewClosure()
$h = Btn 'Show\s+Tax|Hide\s+Tax'; Step 'Show Tax Details (1st click: on)' { [HD]::Click($h) }.GetNewClosure()
Step 'Show Tax Details (2nd click: off)' { [HD]::Click($h) }.GetNewClosure()
$h = Btn 'Offer\s+Details'; Step 'Show Offer Details F12 (1st click: on)' { [HD]::Click($h) }.GetNewClosure()
Step 'Show Offer Details F12 (2nd click: off)' { [HD]::Click($h) }.GetNewClosure()
$h = Btn 'Cancel\s+Invoice'; Step 'Cancel Invoice F10 (answer No)' { [HD]::Click($h) }.GetNewClosure()
$h = Btn 'Pick\s+Held'; Step 'Pick Held Invoice F7 (with invoice in progress)' { [HD]::Click($h) }.GetNewClosure()
$t = Tile 'Change Cash Register'; Step 'Tile: Change Cash Register (invoice in progress)' { [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) }.GetNewClosure()
$t = Tile 'Change Business Location'; Step 'Tile: Change Business Location (invoice in progress)' { [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) }.GetNewClosure()
$h = Btn '^Set-Up'; Step 'Set-Up (invoice in progress)' { [HD]::Click($h) }.GetNewClosure()
