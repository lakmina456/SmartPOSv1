# Second pass over the Settings hub: open the child dialogs that the tiles' windows launch (pickers, font dialogs,
# Add-user-field forms, Online Shop managers...), screenshot them and list their controls. Read-only.
# Never clicks Apply / OK / Save / Delete / Sync / Reset / Import / Export / Add Suggested; closes with Cancel / Close.
param([int]$Start = 1, [int]$End = 27)
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('RemoteQ' -as [type])) { Add-Type -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\remote.cs.txt")) }
Add-Type -AssemblyName System.Drawing

$Out = 'F:\HDPOS_Files\HDPOS_Investigation\screenshots\19_Settings_Deep'
$Log = Join-Path $Out '_capture_log.txt'
function Log([string]$s) { $l = "$(Get-Date -Format 'HH:mm:ss')|$s"; Add-Content $Log $l -Encoding utf8; $l }
function Safe([string]$s) { ($s -replace '[^a-zA-Z0-9]+', '_').Trim('_') }
function Front { Get-HdFront }

$Tiles = 'Invoice','Printer','Currency','Technical','General','Date Settings','Backup','Email','Weighing Scale',
 'Code Format','FA Fields','Item Fields','Customer Fields','Supplier Fields','Customer Item Fields','Rearrange',
 'Cloud Settings','Pole Display','User Interface','Online Shop','FA Setting','Category Tree','SMS Settings',
 'Appointment Fields','Additional Licenses','Employee Fields','Time Token'

# n = tile number, Tab = tab caption to select first, Btn = caption of the control that opens a child, Tile = toolbar tile name (MSAA)
$Targets = @(
 @{ n = 1;  Tab = 'Page1'; Btn = 'Search with Stock Settings' },
 @{ n = 1;  Tab = 'Page1'; Btn = '...' },
 @{ n = 1;  Tab = 'Customer Display Settings'; Btn = 'Change Font' },
 @{ n = 2;  Btn = '...' },
 @{ n = 3;  Btn = 'Change &Font' },
 @{ n = 5;  Tab = 'Application'; Btn = 'Change &Font' },
 @{ n = 5;  Tab = 'Advance Functionalities'; Btn = 'Manage Translations...' },
 @{ n = 7;  Btn = 'Change...' },
 @{ n = 10; Btn = '...' },
 @{ n = 10; Btn = 'Change' },
 @{ n = 11; Tile = 'Add FA User Field' }, @{ n = 11; Tile = 'View FA User Field' },
 @{ n = 12; Tile = 'Add Item User Field' }, @{ n = 12; Tile = 'View Item User Field' }, @{ n = 12; Tile = 'Item Unique name Template' },
 @{ n = 13; Tile = 'Add Customer User Field' }, @{ n = 13; Tile = 'View Customer User Field' },
 @{ n = 14; Tile = 'Add Supplier User Field' }, @{ n = 14; Tile = 'View Supplier User Field' },
 @{ n = 15; Tile = 'Add Customer Item User Field' }, @{ n = 15; Tile = 'View Customer Item User Field' },
 @{ n = 17; Btn = 'Change...' },
 @{ n = 18; Btn = 'Advance Settings...' },
 @{ n = 19; Btn = 'Change  Col Header Font' }, @{ n = 19; Btn = 'Change Cell Font' },
 @{ n = 20; Tab = 'UI Setting'; Btn = 'Manage Featured Item' },
 @{ n = 20; Tab = 'UI Setting'; Btn = '&Manage Category Display Index' },
 @{ n = 20; Tab = 'UI Setting'; Btn = '&Banner/ Advertisement Settings' },
 @{ n = 20; Tab = 'UI Setting'; Btn = 'Online Shop Logo Setting' },
 @{ n = 20; Tab = 'UI Setting'; Btn = 'Manage Fields For Item Search' },
 @{ n = 20; Tab = 'Payment Related'; Btn = 'Configure Payment Gateway' },
 @{ n = 20; Tab = 'Payment Related'; Btn = 'Manage Payment Gateway Transactions' },
 @{ n = 20; Tab = 'Delivery Setting'; Btn = 'Manages Delivery Pincode Setting' },
 @{ n = 21; Btn = 'Change...' },
 @{ n = 24; Tile = 'Add Appointment User Field' }, @{ n = 24; Tile = 'View Appointment User Field' },
 @{ n = 26; Tile = 'Add Employee User Field' }, @{ n = 26; Tile = 'View Employee User Field' },
 @{ n = 27; Tile = 'Add TimeToken User Field' }, @{ n = 27; Tile = 'View TimeToken User Field' }
)

function Close-To([int64]$keep) {
  for ($i = 0; $i -lt 6; $i++) {
    $f = Front; if ($f.Hwnd -eq $keep) { return }
    $k = @(Get-HdKids $f.Hwnd)
    $okAllowed = $f.Text -match '^(Information|Error|Warning|Message)'
    $c = $k | ? { $_.Kind -match 'push' -and (($_.Text -replace '&', '').Trim() -match '^(Cancel|Close|No)$' -or ($okAllowed -and ($_.Text -replace '&', '').Trim() -eq 'OK')) } | select -First 1
    if ($c) { $null = [HD]::Click($c.Hwnd, $false); Start-Sleep -Milliseconds 800; if ((Front).Hwnd -eq $f.Hwnd) { $null = [HD]::Click($c.Hwnd, $true); Start-Sleep -Milliseconds 800 } }
    else { [HD]::Key($f.Hwnd, 0x1B); Start-Sleep -Milliseconds 700 }
    if ((Front).Hwnd -eq $f.Hwnd) { [HD]::Sys($f.Hwnd, 0xF060); Start-Sleep -Milliseconds 800 }
  }
}
function Tick($bmp, $k, $wl, $wt) {
  $x = $k.L - $wl + 7; $y = [int](($k.T + $k.B) / 2) - $wt
  if ($x -lt 0 -or $y -lt 0 -or $x -ge $bmp.Width -or $y -ge $bmp.Height) { return '?' }
  $b = 0; for ($dx = -2; $dx -le 2; $dx++) { for ($dy = -2; $dy -le 2; $dy++) { $c = $bmp.GetPixel($x + $dx, $y + $dy); if ($c.B -gt 140 -and $c.R -lt 90 -and $c.G -lt 140) { $b++ } } }
  if ($b -ge 6) { 'ON' } else { 'off' }
}
function Dump-Controls([int64]$hwnd, $win, [string]$png) {
  $bmp = $null; if (Test-Path $png) { $bmp = New-Object System.Drawing.Bitmap $png }
  $rows = @()
  foreach ($l in [HD]::Kids($hwnd)) {
    $p = $l.Split('|'); $r = $p[4].Split(',') | % { [int]$_ }
    if ($p[6] -ne 'vis') { continue }
    $cls = ($p[2] -replace 'WindowsForms10\.', '' -replace '\.app\.0\.[0-9a-f_a-z]+$', '')
    $w = $r[2] - $r[0]; $h = $r[3] - $r[1]; if ($w -le 0 -or $h -le 0) { continue }
    $o = [pscustomobject]@{ Hwnd = [int64]$p[0]; Class = $cls; Text = $p[3]; X = $r[0] - $win.L; Y = $r[1] - $win.T; W = $w; H = $h; Enabled = ($p[5] -eq 'en'); Ticked = '' }
    if ($bmp -and $cls -match 'BUTTON' -and $p[3] -and $h -lt 40) { $o.Ticked = Tick $bmp ([pscustomobject]@{ L = $r[0]; T = $r[1]; B = $r[3] }) $win.L $win.T }
    $rows += $o
  }
  if ($bmp) { $bmp.Dispose() }
  return $rows
}
function Md-Table($rows) {
  $s = "| # | Class | Text / value | x | y | w | h | Enabled | Tick |`n|---|---|---|---|---|---|---|---|---|`n"
  $i = 0; foreach ($r in ($rows | sort Y, X)) { $i++; $t = ($r.Text -replace '\|', '/'); $s += "| $i | $($r.Class) | $t | $($r.X) | $($r.Y) | $($r.W) | $($r.H) | $($r.Enabled) | $($r.Ticked) |`n" }
  return $s
}
function Open-Tile([string]$name) {
  $hub = (Front).Hwnd
  $st = Get-HdKids $hub | ? { $_.Class -eq 'STATIC' -and $_.Text -eq $name } | select -First 1
  if (-not $st) { return $false }
  $null = [HD]::Mouse($st.Hwnd, -1, -1, $false, $false)
  for ($i = 0; $i -lt 20; $i++) { Start-Sleep -Milliseconds 500; if ((Front).Text -ne 'Settings') { Start-Sleep -Milliseconds 700; return $true } }
  return $false
}
function Select-Tab([int64]$win, [string]$caption) {
  $tc = Get-HdKids $win | ? { $_.Class -match 'SysTabControl32' } | select -First 1
  if (-not $tc) { return }
  foreach ($q in [RemoteQ]::Tabs($tc.Hwnd)) { $p = $q.Split('|'); if ($p[1] -eq $caption) { $r = $p[2].Split(',') | % { [int]$_ }; $null = [HD]::Mouse($tc.Hwnd, [int](($r[0] + $r[2]) / 2), [int](($r[1] + $r[3]) / 2), $false, $false); Start-Sleep -Milliseconds 900 } }
}

Log "CHILDREN START $Start..$End"
if ((Front).Text -ne 'Settings') { Log "FAIL front is '$((Front).Text)'"; return }
foreach ($n in ($Targets | % { $_.n } | select -Unique | sort)) {
  if ($n -lt $Start -or $n -gt $End) { continue }
  $name = $Tiles[$n - 1]; $dir = Join-Path $Out ('{0:D2}_{1}' -f $n, (Safe $name))
  $mdPath = Join-Path $dir 'CHILD_DIALOGS.md'
  $md = New-Object System.Text.StringBuilder
  $null = $md.AppendLine("# Settings > $name : child dialogs"); $null = $md.AppendLine("")
  $null = $md.AppendLine("Opened from the parent window of this tile, captured, then closed with Cancel / Close (never Apply / OK / Save). Coordinates are relative to the child window top-left.")
  $null = $md.AppendLine("")
  foreach ($t in ($Targets | ? { $_.n -eq $n })) {
    if ((Front).Text -ne 'Settings') { Close-To (Get-HdTop | ? { $_.Text -eq 'Settings' } | select -First 1).Hwnd }
    if (-not (Open-Tile $name)) { Log "CHILD FAIL open $name"; continue }
    $parent = Front
    if ($t.Tab) { Select-Tab $parent.Hwnd $t.Tab }
    $before = @(Get-HdTop | % { $_.Hwnd })
    $label = if ($t.Btn) { $t.Btn } else { $t.Tile }
    if ($t.Btn) {
      $b = Get-HdKids $parent.Hwnd | ? { $_.Text -eq $t.Btn -or ($_.Text -replace '\s+', ' ').Trim() -eq ($t.Btn -replace '\s+', ' ').Trim() } | select -First 1
      if (-not $b) { $null = $md.AppendLine("## $label"); $null = $md.AppendLine("Control not found on tab '$($t.Tab)'."); $null = $md.AppendLine(""); Close-To (Get-HdTop | ? { $_.Text -eq 'Settings' } | select -First 1).Hwnd; continue }
      if ($b.Class -match 'BUTTON') { $null = [HD]::Click($b.Hwnd, $false) } else { $null = [HD]::Mouse($b.Hwnd, -1, -1, $false, $false) }
    } else {
      $tl = Get-HdTiles $parent.Hwnd | ? { $_.Name -eq $t.Tile } | select -First 1
      if (-not $tl) { $null = $md.AppendLine("## $label"); $null = $md.AppendLine("Toolbar tile not found."); $null = $md.AppendLine(""); Close-To (Get-HdTop | ? { $_.Text -eq 'Settings' } | select -First 1).Hwnd; continue }
      $null = Invoke-HdTile $tl
    }
    $child = $null
    for ($i = 0; $i -lt 12; $i++) { Start-Sleep -Milliseconds 500; $child = Get-HdTop | ? { $_.Hwnd -notin $before -and $_.Class -notmatch 'IME|MSCTF|tooltip|SysShadow' } | select -First 1; if ($child) { break } }
    if (-not $child) { $null = $md.AppendLine("## $label"); $null = $md.AppendLine("Nothing opened within 6 s (control disabled, or it acts in place)."); $null = $md.AppendLine(""); Log "CHILD none $name / $label"; Close-To $parent.Hwnd; Close-To (Get-HdTop | ? { $_.Text -eq 'Settings' } | select -First 1).Hwnd; continue }
    Start-Sleep -Milliseconds 800
    $win = Get-HdTop | ? { $_.Hwnd -eq $child.Hwnd }
    $png = Join-Path $dir ('child_{0}_{1}.png' -f (Safe $name), (Safe $label))
    Save-HdShot $child.Hwnd $png
    $rows = @(Dump-Controls $child.Hwnd $win $png)
    $null = $md.AppendLine("## $label  ->  window **$($child.Text)**")
    $null = $md.AppendLine("")
    $null = $md.AppendLine("Opened from tab '$($t.Tab)'. Size $($win.R - $win.L) x $($win.B - $win.T).")
    $null = $md.AppendLine("")
    $null = $md.AppendLine("![$label]($(Split-Path $png -Leaf))")
    $null = $md.AppendLine("")
    $null = $md.AppendLine((Md-Table $rows))
    $tc = Get-HdKids $child.Hwnd | ? { $_.Class -match 'SysTabControl32' } | select -First 1
    if ($tc) {
      $k = 0
      foreach ($q in [RemoteQ]::Tabs($tc.Hwnd)) {
        $p = $q.Split('|'); $r = $p[2].Split(',') | % { [int]$_ }; $k++
        if ($k -eq 1) { continue }
        $null = [HD]::Mouse($tc.Hwnd, [int](($r[0] + $r[2]) / 2), [int](($r[1] + $r[3]) / 2), $false, $false); Start-Sleep -Milliseconds 900
        $png2 = Join-Path $dir ('child_{0}_{1}_tab_{2}.png' -f (Safe $name), (Safe $label), (Safe $p[1]))
        Save-HdShot $child.Hwnd $png2
        $rows2 = @(Dump-Controls $child.Hwnd $win $png2)
        $null = $md.AppendLine("### Tab $($p[1])"); $null = $md.AppendLine(""); $null = $md.AppendLine("![]($(Split-Path $png2 -Leaf))"); $null = $md.AppendLine(""); $null = $md.AppendLine((Md-Table $rows2))
      }
    }
    Log "CHILD $name / $label -> $($child.Text) controls=$($rows.Count)"
    Close-To $parent.Hwnd
    Close-To (Get-HdTop | ? { $_.Text -eq 'Settings' } | select -First 1).Hwnd
  }
  [IO.File]::WriteAllText($mdPath, $md.ToString(), [Text.UTF8Encoding]::new($false))
}
Log 'CHILDREN END'
