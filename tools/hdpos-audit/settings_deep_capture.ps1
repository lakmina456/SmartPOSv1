# Deep capture of the ORIGINAL Settings hub (27 tiles): every tab, every control, every combo drop-down.
# Output: F:\HDPOS_Files\HDPOS_Investigation\screenshots\19_Settings_Deep\NN_<Tile>\ (png, controls.json, NOTES.md)
# Safety: window-targeted posted messages only (hd.ps1), PrintWindow capture, read-only queries (remote.cs.txt).
# Never clicks Apply / OK / Save. Closes each tile with Cancel / Close / Esc. Never changes a value.
param([int]$Start = 1, [int]$End = 27)
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('RemoteQ' -as [type])) { Add-Type -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\remote.cs.txt")) }
Add-Type -AssemblyName System.Drawing

$Out = 'F:\HDPOS_Files\HDPOS_Investigation\screenshots\19_Settings_Deep'
New-Item -ItemType Directory -Force $Out | Out-Null
$Log = Join-Path $Out '_capture_log.txt'
function Log([string]$s) { $l = "$(Get-Date -Format 'HH:mm:ss')|$s"; Add-Content $Log $l -Encoding utf8; $l }

$Tiles = 'Invoice','Printer','Currency','Technical','General','Date Settings','Backup','Email','Weighing Scale',
 'Code Format','FA Fields','Item Fields','Customer Fields','Supplier Fields','Customer Item Fields','Rearrange',
 'Cloud Settings','Pole Display','User Interface','Online Shop','FA Setting','Category Tree','SMS Settings',
 'Appointment Fields','Additional Licenses','Employee Fields','Time Token'

function Front { Get-HdFront }
function Safe([string]$s) { ($s -replace '[^a-zA-Z0-9]+', '_').Trim('_') }

function Close-Front {
  for ($i = 0; $i -lt 6; $i++) {
    $f = Front
    if ($f.Text -eq 'Settings' -or $f.Text -eq 'HDPOS Smart V2') { return }
    $k = @(Get-HdKids $f.Hwnd)
    $c = $k | ? { $_.Kind -match 'push' -and ($_.Text -replace '&', '').Trim() -match '^(Cancel|Close|Exit)$' } | select -First 1
    if ($c) { $null = [HD]::Click($c.Hwnd, $false); Start-Sleep -Milliseconds 700
      if ((Front).Hwnd -eq $f.Hwnd) { $null = [HD]::Click($c.Hwnd, $true); Start-Sleep -Milliseconds 700 } }
    else {
      $ok = $k | ? { $_.Kind -match 'push' -and ($_.Text -replace '&', '').Trim() -match '^(OK|No)$' } | select -First 1
      if ($f.Text -match '^(Information|Error|Warning)$' -and $ok) { $null = [HD]::Click($ok.Hwnd, $false) } else { [HD]::Key($f.Hwnd, 0x1B) }
      Start-Sleep -Milliseconds 700
      # dialogs with no Cancel (e.g. Additional Licenses): title-bar close (SC_CLOSE), same as the X button
      if ((Front).Hwnd -eq $f.Hwnd) { [HD]::Sys($f.Hwnd, 0xF060); Start-Sleep -Milliseconds 800 }
    }
  }
}

# Is the owner-drawn check / radio ticked? Blue pixel in its box.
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
    $o = [pscustomobject]@{ Hwnd = [int64]$p[0]; Parent = [int64]$p[1]; Class = $cls; Text = $p[3]; X = $r[0] - $win.L; Y = $r[1] - $win.T; W = $w; H = $h; Enabled = ($p[5] -eq 'en'); Kind = $p[7]; Ticked = '' }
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
  $null = [HD]::Mouse($st.Hwnd, -1, -1, $false, $true)
  for ($i = 0; $i -lt 12; $i++) { Start-Sleep -Milliseconds 500; if ((Front).Text -ne 'Settings') { Start-Sleep -Milliseconds 700; return $true } }
  return $false
}

Log "START tiles $Start..$End"
if ((Front).Text -ne 'Settings') { Log "FAIL front is '$((Front).Text)', open the Settings hub first"; return }

for ($n = $Start; $n -le $End; $n++) {
  $name = $Tiles[$n - 1]; $dir = Join-Path $Out ('{0:D2}_{1}' -f $n, (Safe $name)); New-Item -ItemType Directory -Force $dir | Out-Null
  if ((Front).Text -ne 'Settings') { Close-Front }
  if ((Front).Text -ne 'Settings') { Log "FAIL lost hub before tile $n"; break }
  Log "TILE $n $name"
  if (-not (Open-Tile $name)) { Log "FAIL could not open $name"; continue }
  $seq = 0; $md = New-Object System.Text.StringBuilder; $all = @()
  $f = Front
  $null = $md.AppendLine("# Settings > $name")
  $null = $md.AppendLine("")
  $null = $md.AppendLine("Opened from the System Settings hub by one click on the tile. Window title: **$($f.Text)**.")
  $null = $md.AppendLine("Window size (incl. frame): $($f.R - $f.L) x $($f.B - $f.T), screen position $($f.L),$($f.T). Captured $(Get-Date -Format 'yyyy-MM-dd HH:mm'). Read-only: Apply / OK / Save never clicked.")
  $null = $md.AppendLine("")

  # windows opened (title can be a popup, e.g. a warning)
  $stack = @(Get-HdTop | ? { $_.Class -notmatch 'IME|MSCTF|tooltip|SysShadow' -and $_.Text -notin 'Settings', 'HDPOS Smart V2' })
  foreach ($w in $stack | select -First 1) {
    $hw = $w.Hwnd
    $tabs = @(Get-HdKids $hw | ? { $_.Class -match 'SysTabControl32' })
    $states = @()
    if ($tabs.Count -eq 0) { $states += [pscustomobject]@{ Tab = $null; Idx = -1; Caption = '(no tabs)'; Rect = $null } }
    else {
      $tc = $tabs[0]
      $items = @([RemoteQ]::Tabs($tc.Hwnd) | % { $q = $_.Split('|'); $r = $q[2].Split(',') | % { [int]$_ }; [pscustomobject]@{ Tab = $tc.Hwnd; Idx = [int]$q[0]; Caption = $q[1]; Rect = $r } })
      $states += $items
    }
    foreach ($s in $states) {
      if ($s.Rect) { $cx = [int](($s.Rect[0] + $s.Rect[2]) / 2); $cy = [int](($s.Rect[1] + $s.Rect[3]) / 2); $null = [HD]::Mouse($s.Tab, $cx, $cy, $false, $false); Start-Sleep -Milliseconds 900 }
      $seq++; $cap = Safe $s.Caption
      $png = Join-Path $dir ('{0:D4}_{1}_{2}.png' -f $seq, (Safe $name), $cap)
      $win = (Get-HdTop | ? { $_.Hwnd -eq $hw })
      Save-HdShot $hw $png
      $rows = @(Dump-Controls $hw $win $png)
      $all += [pscustomobject]@{ Tab = $s.Caption; Png = (Split-Path $png -Leaf); Controls = $rows }
      $null = $md.AppendLine("## Tab: $($s.Caption)")
      $null = $md.AppendLine("")
      $null = $md.AppendLine("![$($s.Caption)]($(Split-Path $png -Leaf))")
      $null = $md.AppendLine("")
      $null = $md.AppendLine("Control coordinates are relative to the window top-left (frame included).")
      $null = $md.AppendLine("")
      $null = $md.AppendLine((Md-Table $rows))
      # combos: open each list and shoot it
      foreach ($cb in ($rows | ? { $_.Class -match 'COMBOBOX' })) {
        [RemoteQ]::Drop($cb.Hwnd, $true); Start-Sleep -Milliseconds 1000
        $lb = Get-HdTop | ? { $_.Class -eq 'ComboLBox' -and ($_.B - $_.T) -gt 8 } | sort { ($_.R - $_.L) * ($_.B - $_.T) } -Descending | select -First 1
        if ($lb) {
          $seq++; $cpng = Join-Path $dir ('{0:D4}_{1}_{2}_combo_{3}.png' -f $seq, (Safe $name), $cap, $cb.Hwnd)
          Save-HdShot $lb.Hwnd $cpng
          $null = $md.AppendLine("Combo at ($($cb.X),$($cb.Y)) value **$($cb.Text)** drop-down: ![]($(Split-Path $cpng -Leaf)) list size $($lb.R - $lb.L) x $($lb.B - $lb.T)")
          $null = $md.AppendLine("")
        }
        [RemoteQ]::Drop($cb.Hwnd, $false); Start-Sleep -Milliseconds 500
      }
    }
  }
  [IO.File]::WriteAllText((Join-Path $dir 'controls.json'), ($all | ConvertTo-Json -Depth 5), [Text.UTF8Encoding]::new($false))
  $null = $md.AppendLine("## Not covered by this pass")
  $null = $md.AppendLine("- Child dialogs opened by buttons / `...` / links inside this window (listed as controls above, not opened).")
  $null = $md.AppendLine("- Behaviour after Apply (never clicked).")
  [IO.File]::WriteAllText((Join-Path $dir 'NOTES.md'), $md.ToString(), [Text.UTF8Encoding]::new($false))
  Log "DONE $name shots=$seq tabs=$($all.Count) controls=$(($all | % { $_.Controls.Count } | measure -Sum).Sum)"
  Close-Front
  if ((Front).Text -ne 'Settings') { Log "WARN after close front='$((Front).Text)'" }
}
Log 'END'
