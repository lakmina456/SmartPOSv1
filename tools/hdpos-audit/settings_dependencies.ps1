# Third pass: "what enables what" in the ORIGINAL Settings windows.
# For every check box / radio button on every tab: click it, diff the enabled state of all controls, note any pop-up,
# click back to restore, then Cancel the window at the end (so nothing is ever saved).
# Writes 19_Settings_Deep\NN_<Tile>\DEPENDENCIES.md + dependencies.json. Never touches Apply / OK / Save.
param([int]$Start = 1, [int]$End = 27, [int[]]$Only = @())
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('RemoteQ' -as [type])) { Add-Type -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\remote.cs.txt")) }
Add-Type -AssemblyName System.Drawing

$Out = 'F:\HDPOS_Files\HDPOS_Investigation\screenshots\19_Settings_Deep'
$Log = Join-Path $Out '_capture_log.txt'
$Tmp = Join-Path $env:TEMP 'hd_dep.png'
function Log([string]$s) { $l = "$(Get-Date -Format 'HH:mm:ss')|$s"; Add-Content $Log $l -Encoding utf8; $l }
function Safe([string]$s) { ($s -replace '[^a-zA-Z0-9]+', '_').Trim('_') }
function Front { Get-HdFront }
$Tiles = 'Invoice','Printer','Currency','Technical','General','Date Settings','Backup','Email','Weighing Scale',
 'Code Format','FA Fields','Item Fields','Customer Fields','Supplier Fields','Customer Item Fields','Rearrange',
 'Cloud Settings','Pole Display','User Interface','Online Shop','FA Setting','Category Tree','SMS Settings',
 'Appointment Fields','Additional Licenses','Employee Fields','Time Token'
# push-button captions that must never be clicked (anchored, so "Always ask for price change..." or "Apply Additional Tax" stay testable)
$SkipText = '^(Apply|Cancel|Close|Clear|Copy|Reset|Sync|Delete|Remove|Backup Database|Restore|Factory|Update all|Import|Export|Send|Test|Change( |&|\.\.\.)|Manage |Manages |&Manage|&Banner|Configure|Refresh|Take Picture|Set As|Set For|Mark As Synced|Force |\.\.\.)'

function Close-To([int64]$keep) {
  for ($i = 0; $i -lt 6; $i++) {
    $f = Front; if ($f.Hwnd -eq $keep) { return }
    $k = @(Get-HdKids $f.Hwnd); $okAllowed = $f.Text -match '^(Information|Error|Warning|Message)'
    $c = $k | ? { $_.Kind -match 'push' -and (($_.Text -replace '&', '').Trim() -match '^(Cancel|Close|No)$' -or ($okAllowed -and ($_.Text -replace '&', '').Trim() -eq 'OK')) } | select -First 1
    if ($c) { $null = [HD]::Click($c.Hwnd, $false); Start-Sleep -Milliseconds 800; if ((Front).Hwnd -eq $f.Hwnd) { $null = [HD]::Click($c.Hwnd, $true); Start-Sleep -Milliseconds 800 } }
    else { [HD]::Key($f.Hwnd, 0x1B); Start-Sleep -Milliseconds 700 }
    if ((Front).Hwnd -eq $f.Hwnd) { [HD]::Sys($f.Hwnd, 0xF060); Start-Sleep -Milliseconds 800 }
  }
}
function Tick($bmp, $r, $wl, $wt) {
  $x = $r[0] - $wl + 7; $y = [int](($r[1] + $r[3]) / 2) - $wt
  if ($x -lt 0 -or $y -lt 0 -or $x -ge $bmp.Width -or $y -ge $bmp.Height) { return '?' }
  $b = 0; for ($dx = -2; $dx -le 2; $dx++) { for ($dy = -2; $dy -le 2; $dy++) { $c = $bmp.GetPixel($x + $dx, $y + $dy); if ($c.B -gt 140 -and $c.R -lt 90 -and $c.G -lt 140) { $b++ } } }
  if ($b -ge 6) { 'ON' } else { 'off' }
}
# hwnd -> @{En; Ticked; Text; Parent; ...} for the visible controls of a window
function Snap([int64]$hwnd) {
  $win = Get-HdTop | ? { $_.Hwnd -eq $hwnd }
  Save-HdShot $hwnd $Tmp
  $bmp = New-Object System.Drawing.Bitmap $Tmp; $m = @{}
  foreach ($l in [HD]::Kids($hwnd)) {
    $p = $l.Split('|'); if ($p[6] -ne 'vis') { continue }
    $r = $p[4].Split(',') | % { [int]$_ }; if (($r[2] - $r[0]) -le 0) { continue }
    $cls = ($p[2] -replace 'WindowsForms10\.', '' -replace '\.app\.0\.[0-9a-f_a-z]+$', '')
    $t = ''; if ($cls -eq 'BUTTON' -and $p[3] -and ($r[3] - $r[1]) -lt 40) { $t = Tick $bmp $r $win.L $win.T }
    $m[[int64]$p[0]] = [pscustomobject]@{ Hwnd = [int64]$p[0]; Parent = [int64]$p[1]; Class = $cls; Text = $p[3]; En = ($p[5] -eq 'en'); Tick = $t; H = ($r[3] - $r[1]); Y = $r[1]; X = $r[0] }
  }
  $bmp.Dispose(); return $m
}
function Open-Tile([string]$name) {
  $hub = (Front).Hwnd
  $st = Get-HdKids $hub | ? { $_.Class -eq 'STATIC' -and $_.Text -eq $name } | select -First 1
  if (-not $st) { return $false }
  $null = [HD]::Mouse($st.Hwnd, -1, -1, $false, $false)
  for ($i = 0; $i -lt 20; $i++) { Start-Sleep -Milliseconds 500; if ((Front).Text -ne 'Settings') { Start-Sleep -Milliseconds 700; return $true } }
  return $false
}
function Hub { (Get-HdTop | ? { $_.Text -eq 'Settings' } | select -First 1).Hwnd }

Log "DEPENDENCIES START $Start..$End"
if ((Front).Text -ne 'Settings') { Log "FAIL front is '$((Front).Text)'"; return }
for ($n = $Start; $n -le $End; $n++) {
  if ($Only.Count -and $n -notin $Only) { continue }
  $name = $Tiles[$n - 1]; $dir = Join-Path $Out ('{0:D2}_{1}' -f $n, (Safe $name))
  if ((Front).Text -ne 'Settings') { Close-To (Hub) }
  if (-not (Open-Tile $name)) { Log "DEP FAIL open $name"; continue }
  $win = Front; $hw = $win.Hwnd
  $tc = Get-HdKids $hw | ? { $_.Class -match 'SysTabControl32' } | select -First 1
  $tabs = @(); if ($tc) { $tabs = @([RemoteQ]::Tabs($tc.Hwnd) | % { $p = $_.Split('|'); [pscustomobject]@{ Caption = $p[1]; R = ($p[2].Split(',') | % { [int]$_ }) } }) } else { $tabs = @([pscustomobject]@{ Caption = '(no tabs)'; R = $null }) }
  $md = New-Object System.Text.StringBuilder; $json = @()
  $null = $md.AppendLine("# Settings > $name : what each check box / radio enables"); $null = $md.AppendLine("")
  $null = $md.AppendLine("Each check box / radio was clicked once, the enabled state of every control compared, then clicked back. Window closed with Cancel, nothing saved. Pop-ups noted. Date $(Get-Date -Format 'yyyy-MM-dd').")
  $null = $md.AppendLine("")
  $count = 0
  foreach ($tab in $tabs) {
    if ($tab.R) { $null = [HD]::Mouse($tc.Hwnd, [int](($tab.R[0] + $tab.R[2]) / 2), [int](($tab.R[1] + $tab.R[3]) / 2), $false, $false); Start-Sleep -Milliseconds 900 }
    $base = Snap $hw
    $cands = @($base.Values | ? { $_.Class -eq 'BUTTON' -and $_.Text.Trim() -and $_.Tick -in 'ON', 'off' -and $_.H -le 20 -and $_.En -and $_.Text -notmatch $SkipText } | sort Y, X)
    $null = $md.AppendLine("## Tab: $($tab.Caption)"); $null = $md.AppendLine("")
    if (-not $cands) { $null = $md.AppendLine("No enabled check box / radio on this tab."); $null = $md.AppendLine(""); continue }
    $null = $md.AppendLine("| Control | Was | After click | Enables | Disables | Pop-up |"); $null = $md.AppendLine("|---|---|---|---|---|---|")
    foreach ($c in $cands) {
      $count++
      $before = Snap $hw; $b0 = $before[$c.Hwnd]
      $top0 = @(Get-HdTop | % { $_.Hwnd })
      $null = [HD]::Click($c.Hwnd, $false); Start-Sleep -Milliseconds 600
      $pop = ''
      $new = Get-HdTop | ? { $_.Hwnd -notin $top0 -and $_.Class -notmatch 'IME|MSCTF|tooltip|SysShadow' } | select -First 1
      if ($new) {
        $pop = "$($new.Text)"; $pk = Get-HdKids $new.Hwnd | ? { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | % { $_.Text.Trim() }
        $pop += ": " + ($pk -join ' / '); Save-HdShot $new.Hwnd (Join-Path $dir ('dep_popup_{0}.png' -f (Safe $c.Text)))
        Close-To $hw; Start-Sleep -Milliseconds 400
      }
      $after = Snap $hw; $a0 = $after[$c.Hwnd]
      $en = @(); $dis = @()
      foreach ($k in $after.Keys) { if ($before.ContainsKey($k) -and $k -ne $c.Hwnd) {
          if (-not $before[$k].En -and $after[$k].En) { $en += ($after[$k].Text.Trim() + $(if (-not $after[$k].Text.Trim()) { "[$($after[$k].Class)@$($after[$k].X),$($after[$k].Y)]" } else { '' })) }
          if ($before[$k].En -and -not $after[$k].En) { $dis += ($after[$k].Text.Trim() + $(if (-not $after[$k].Text.Trim()) { "[$($after[$k].Class)@$($after[$k].X),$($after[$k].Y)]" } else { '' })) } } }
      $newVis = @($after.Keys | ? { -not $before.ContainsKey($_) } | % { $after[$_].Text.Trim() } | ? { $_ })
      if ($newVis) { $en += ($newVis | % { "(appears) $_" }) }
      $goneVis = @($before.Keys | ? { -not $after.ContainsKey($_) } | % { $before[$_].Text.Trim() } | ? { $_ })
      if ($goneVis) { $dis += ($goneVis | % { "(hides) $_" }) }
      $null = $md.AppendLine("| $($c.Text.Trim() -replace '\|','/') | $($b0.Tick) | $($a0.Tick) | $($en -join '; ') | $($dis -join '; ') | $pop |")
      $json += [pscustomobject]@{ Tab = $tab.Caption; Control = $c.Text.Trim(); Before = $b0.Tick; After = $a0.Tick; Enables = $en; Disables = $dis; Popup = $pop }
      # restore
      if ($a0.Tick -ne $b0.Tick) {
        $null = [HD]::Click($c.Hwnd, $false); Start-Sleep -Milliseconds 500
        $chk = Snap $hw
        if ($chk[$c.Hwnd].Tick -ne $b0.Tick) { # radio: re-select the sibling that was ON
          $sib = $before.Values | ? { $_.Parent -eq $c.Parent -and $_.Tick -eq 'ON' -and $_.Hwnd -ne $c.Hwnd } | select -First 1
          if ($sib) { $null = [HD]::Click($sib.Hwnd, $false); Start-Sleep -Milliseconds 500 }
        }
      } elseif ($a0.Tick -eq $b0.Tick -and $b0.Tick -eq 'ON') { $null = $md.AppendLine("") } 
    }
    $null = $md.AppendLine("")
  }
  [IO.File]::WriteAllText((Join-Path $dir 'DEPENDENCIES.md'), $md.ToString(), [Text.UTF8Encoding]::new($false))
  [IO.File]::WriteAllText((Join-Path $dir 'dependencies.json'), ($json | ConvertTo-Json -Depth 4), [Text.UTF8Encoding]::new($false))
  Log "DEP $name toggled=$count"
  Close-To (Hub)
}
Log 'DEPENDENCIES END'
