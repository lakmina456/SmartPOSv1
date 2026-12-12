. "$PSScriptRoot\audit.ps1"
$S = '01 Main Billing - empty invoice'
$main = Get-HdMain
function Brief($r) {
    Show-HdRec $r
    foreach ($w in $r.newWindows) { if ($w.controls.Count -le 10) { $w.controls | ForEach-Object { "      $_" } } }
}
function Step([string]$name, [scriptblock]$act) {
    $r = Invoke-HdProbe -Screen $S -Name $name -Act $act
    Brief $r
    if ($r.newWindows.Count) { $ok = Close-HdFront; if (-not $ok) { "   !! could not close dialog"; Get-HdTop | % { "      open: '$($_.Text)' $($_.Hwnd)" } } }
}
# Toolbar tiles
foreach ($t in @(Get-HdTiles $main)) {
    $tt = $t
    Step ("Tile: " + $t.Name + $(if ($t.Disabled) { ' (disabled)' } else { '' })) { [HD]::Mouse($tt.Strip, $tt.Cx, $tt.Cy, $false, $false) }.GetNewClosure()
}
# Header / panel controls by geometry (screen coords from the maximized layout)
$k = Get-HdKids $main
function At($x, $y) { ($k | Where-Object { $_.L -le $x -and $_.R -ge $x -and $_.T -le $y -and $_.B -ge $y -and $_.Class -notmatch 'Window' } | Sort-Object { $_.W * $_.H } | Select-Object -First 1) }
$targets = @(
    @('Gear (Manage Tool Strip Button)', 1620, 142), @('Help ? tile', 1897, 39),
    @('Item Name ... lookup', 1867, 84), @('Search Code ... lookup', 1655, 108),
    @('Customer ... lookup', 1901, 883), @('Sales Executive ... lookup', 1901, 911)
)
foreach ($g in $targets) {
    $c = At ([int]$g[1]) ([int]$g[2]); if (-not $c) { "-- no control at $($g[1]),$($g[2]) for $($g[0])"; continue }
    $hh = $c.Hwnd; Step $g[0] { [HD]::Click($hh) }.GetNewClosure()
}
# link labels (STATIC): posted mouse click at centre
$labels = @(@{n='Customer link'; rx='^\s*Customer\s*:'}, @{n='Sales Executive label'; rx='^\s*Sales Executive'}, @{n='Discount Amount label'; rx='^\s*Discount Amount'})
foreach ($l in $labels) {
    $c = $k | Where-Object { $_.Class -eq 'STATIC' -and $_.Text -match $l.rx } | Select-Object -First 1
    if (-not $c) { "-- no label for $($l.n)"; continue }
    $hh = $c.Hwnd; Step $l.n { [HD]::Mouse($hh, -1, -1, $false, $false) }.GetNewClosure()
}