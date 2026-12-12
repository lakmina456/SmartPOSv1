# Walk Set-Up hub pages 1-4: click each icon tile, log result, return to Set-Up.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
$root = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\25_Set_Up'
New-Item -ItemType Directory -Force -Path "$root\screenshots" | Out-Null
$log = Join-Path $root 'probes.txt'
function Front { Get-HdFront }
function Kids { Get-HdKids (Front).Hwnd }
function Log([string]$s) { Add-Content $log $s; Write-Output $s }
function EnsureSetup {
  for ($i = 0; $i -lt 20; $i++) {
    $f = Front
    if ($f.Text -eq 'Set-Up') { return $true }
    if ($f.Text -eq 'HDPOS Smart V2') {
      $b = Get-HdKids (Get-HdMain) | Where-Object { $_.Text -eq 'Set-Up' } | Select-Object -First 1
      if ($b) { Invoke-HdClick $b.Hwnd; Start-Sleep -Milliseconds 1500 }
      continue
    }
    $kids = @(Get-HdKids $f.Hwnd)
    $cont = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Continue' } | Select-Object -First 1
    $quit = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Quit' } | Select-Object -First 1
    if ($cont -and $quit) { Invoke-HdClick $cont.Hwnd; Start-Sleep -Milliseconds 800; continue }
    $btn = $null
    if ($f.Text -eq 'Manage Document Note') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'Close' } | Select-Object -First 1 }
    elseif ($f.Text -match '^(Information|Error|Warning)$') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1 }
    elseif ($f.Text -match 'Confirm') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'No' } | Select-Object -First 1 }
    elseif ($f.Text -match 'Backup|Restore|Save Print|Save As') { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -match 'Cancel|No|Close' } | Select-Object -First 1 }
    else { $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No|Go Back To Main Screen)$') } | Select-Object -First 1 }
    if ($btn -and $btn.Text -eq 'Go Back To Main Screen' -and $f.Text -ne 'Set-Up') {
      # only use go-back if we're lost outside setup
    }
    if ($btn -and $f.Text -eq 'Set-Up' -and $btn.Text -eq 'Go Back To Main Screen') { return $true }
    if ($btn) { Invoke-HdClick $btn.Hwnd } else { [HD]::Key($f.Hwnd, 0x1B) }
    Start-Sleep -Milliseconds 700
  }
  return ((Front).Text -eq 'Set-Up')
}
function ClickPage([int]$n) {
  $b = Kids | Where-Object { $_.Kind -eq 'push' -and $_.Text -eq "$n" } | Select-Object -First 1
  if ($b) { Invoke-HdClick $b.Hwnd; Start-Sleep -Milliseconds 800; Log "PAGE|$n" }
}
function GetIconPane {
  # leftmost icon host ~467,268
  Kids | Where-Object { $_.Class -match 'Window\.8' -and $_.L -ge 460 -and $_.L -le 480 -and $_.T -ge 260 -and $_.H -gt 500 } | Select-Object -First 1
}
function ListIcons {
  $pane = GetIconPane
  if (-not $pane) { return @() }
  $items = @([Msaa]::Items($pane.Hwnd) | ForEach-Object {
      $q = $_.Split('|')
      [pscustomobject]@{ Idx = [int]$q[0]; Name = $q[1]; Role = [int]$q[2]; State = [int]$q[3]; Rect = $q[4] }
    })
  $setup = Front
  foreach ($it in $items) {
    if ($it.Role -ne 9) { continue } # graphic
    $r = $it.Rect.Split(',') | ForEach-Object { [int]$_ }
    if ($r[2] -lt 40 -or $r[3] -lt 40) { continue }
    $cx = [int]($r[0] + $r[2] / 2 - $setup.L)
    $cy = [int]($r[1] + $r[3] / 2 - $setup.T)
    $it | Add-Member Cx $cx -PassThru | Add-Member Cy $cy -PassThru | Add-Member ScreenRect $it.Rect -PassThru
  }
}

if (-not (Test-Path $log) -or (Get-Content $log -Raw).Length -lt 10) { '' | Set-Content $log }
EnsureSetup | Out-Null
if ((Front).Text -ne 'Set-Up') { Log 'FAIL_OPEN_SETUP'; exit 1 }
Save-HdShot (Front).Hwnd "$root\screenshots\001_setup_open.png"

# Known names by page (from investigation)
$names = @{
  1 = @('Items','GRN','Manage Stock','Transfer Stock','Cash Registers','Sales Invoices','Customers','Receive Payments','Suppliers','Make Payments','Business Locations','Employees','Sales Returns','Access Rights','Reports','Barcode Printing')
  2 = @('Warehouses','Item Locations','Cheques','Transfer Cash','Financial Accounts','Financial Transactions','Sortings','Categories','Reorder Manager','Stock Transactions','Stock Ledger','Purchase Orders','Purchase Returns','Credit Card Slips','Measuring Units','Customer Groups')
  3 = @('Offers','Tax Management','Banks','Bank Accounts','Daily Sales','Profit & Loss','Document Notes','Settings','Estimates','Deliveries','SMS','Databases','Access Requests','Schedules','Tax Structures','Companies')
  4 = @('Balance Sheet','Collections','Event Logs','Price Lists','Time Token','Credit Note','Supplier Cheque','Graph','Time In Time Out','Drill Downs')
}

for ($page = 1; $page -le 4; $page++) {
  EnsureSetup | Out-Null
  ClickPage $page
  Start-Sleep -Milliseconds 500
  Save-HdShot (Front).Hwnd ("$root\screenshots\page_{0}_grid.png" -f $page)
  $icons = @(ListIcons)
  Log "PAGE_$page|ICON_COUNT|$($icons.Count)"
  $labelList = @($names[$page])
  $i = 0
  foreach ($ic in ($icons | Sort-Object Cy, Cx)) {
    if (-not (EnsureSetup)) { Log "LOST_SETUP|page=$page idx=$i"; break }
    ClickPage $page
    Start-Sleep -Milliseconds 400
    $icons2 = @(ListIcons | Sort-Object Cy, Cx)
    if ($i -ge $icons2.Count) { break }
    $ic = $icons2[$i]
    $label = if ($i -lt $labelList.Count) { $labelList[$i] } else { "icon_$i" }
    $safe = ($label -replace '[^a-zA-Z0-9]+', '_')
    Log "CLICK_ICON|page=$page|idx=$i|label=$label|cx=$($ic.Cx)|cy=$($ic.Cy)|rect=$($ic.Rect)"
    $before = (Front).Text
    [HD]::Mouse((Front).Hwnd, $ic.Cx, $ic.Cy, $false, $false)
    Start-Sleep -Milliseconds 1200
    $after = (Front).Text
    # Right-pane statics if still Set-Up
    $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 25)
    Save-HdShot (Front).Hwnd ("$root\screenshots\p{0}_{1:D2}_{2}.png" -f $page, $i, $safe)
    if ($after -eq 'Set-Up') {
      Log "ICON|$label|STAY_SETUP|RIGHT|$($st -join ' || ')"
      # maybe opened embedded - dump buttons on right
      $rbtns = @(Kids | Where-Object { $_.Kind -eq 'push' -and $_.L -gt 700 } | ForEach-Object { $_.Text.Trim() } | Where-Object { $_ } | Select-Object -First 20)
      Log "ICON|$label|RIGHT_BUTTONS|$($rbtns -join ' | ')"
    } else {
      Log "ICON|$label|OPENS|$after|MSG|$($st -join ' || ')"
      $cl = @("CHILD=$after|FROM=$label")
      foreach ($k in @(Kids | Select-Object -First 100)) { $cl += "CTRL|$($k.Class)|$($k.Kind)|en=$($k.En)|$($k.Text)" }
      foreach ($t in @(Get-HdTiles (Front).Hwnd | Select-Object -First 30)) { $cl += "TILE|$($t.Name)|Dis=$($t.Disabled)" }
      [IO.File]::WriteAllLines(("$root\screenshots\child_p{0}_{1:D2}.txt" -f $page, $i), $cl)
      # close child back to Set-Up (never Go Back To Main from here)
      for ($c = 0; $c -lt 12; $c++) {
        if ((Front).Text -eq 'Set-Up') { break }
        if ((Front).Text -eq 'HDPOS Smart V2') { break }
        $kids = Kids
        $btn = $kids | Where-Object { $_.Kind -eq 'push' -and (($_.Text -replace '&', '') -match '^(Cancel|Close|No)$') } | Select-Object -First 1
        if (-not $btn) { $btn = $kids | Where-Object { ($_.Text -replace '&', '') -eq 'OK' } | Select-Object -First 1 }
        if ($btn) { Invoke-HdClick $btn.Hwnd } else { [HD]::Key((Front).Hwnd, 0x1B) }
        Start-Sleep -Milliseconds 650
      }
      if ((Front).Text -ne 'Set-Up') { EnsureSetup | Out-Null }
    }
    $i++
  }
}

# Footer probes (safe)
EnsureSetup | Out-Null
foreach ($cap in @('About Us', 'DashBoard')) {
  $b = Kids | Where-Object { $_.Text -eq $cap } | Select-Object -First 1
  if (-not $b) { Log "MISSING_FOOTER|$cap"; continue }
  Invoke-HdClick $b.Hwnd; Start-Sleep -Milliseconds 1000
  $after = (Front).Text
  $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 15)
  Log "FOOTER|$cap|OPENS|$after|MSG|$($st -join ' || ')"
  Save-HdShot (Front).Hwnd ("$root\screenshots\footer_{0}.png" -f ($cap -replace '\s', '_'))
  if ($after -ne 'Set-Up') {
    $btn = Kids | Where-Object { ($_.Text -replace '&', '') -match '^(OK|Close|Cancel|No)$' } | Select-Object -First 1
    if ($btn) { Invoke-HdClick $btn.Hwnd; Start-Sleep -Milliseconds 700 }
    EnsureSetup | Out-Null
  }
}
foreach ($cap in @('Backup Database', 'Restore Database')) {
  $b = Kids | Where-Object { $_.Text -eq $cap } | Select-Object -First 1
  if (-not $b) { Log "MISSING_FOOTER|$cap"; continue }
  Invoke-HdClick $b.Hwnd; Start-Sleep -Milliseconds 1000
  $after = (Front).Text
  $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 12)
  Log "FOOTER|$cap|OPENS|$after|MSG|$($st -join ' || ')|CANCELLED"
  Save-HdShot (Front).Hwnd ("$root\screenshots\footer_{0}.png" -f ($cap -replace '\s', '_'))
  # always cancel
  $btn = Kids | Where-Object { ($_.Text -replace '&', '') -match '^(Cancel|No|Close)$' } | Select-Object -First 1
  if ($btn) { Invoke-HdClick $btn.Hwnd; Start-Sleep -Milliseconds 700 }
  EnsureSetup | Out-Null
}

# Header rearrange / search blank buttons
EnsureSetup | Out-Null
$blanks = @(Kids | Where-Object { $_.Kind -eq 'push' -and [string]::IsNullOrWhiteSpace($_.Text) -and $_.T -lt 230 })
$bi = 0
foreach ($b in $blanks) {
  $bi++
  Invoke-HdClick $b.Hwnd; Start-Sleep -Milliseconds 1000
  $after = (Front).Text
  $st = @(Kids | Where-Object { $_.Class -eq 'STATIC' -and $_.Text.Trim() } | ForEach-Object { $_.Text.Trim() } | Select-Object -First 12)
  Log "HEADER_BLANK_$bi|@$($b.L),$($b.T)|OPENS|$after|MSG|$($st -join ' || ')"
  Save-HdShot (Front).Hwnd ("$root\screenshots\header_blank_{0}.png" -f $bi)
  if ($after -ne 'Set-Up') {
    $btn = Kids | Where-Object { ($_.Text -replace '&', '') -match '^(Cancel|Close|No|OK)$' } | Select-Object -First 1
    if ($btn) { Invoke-HdClick $btn.Hwnd; Start-Sleep -Milliseconds 700 }
    EnsureSetup | Out-Null
  }
}

Log 'SETUP_WALK_DONE'
EnsureSetup | Out-Null
Write-Output "FRONT=$((Front).Text)"
