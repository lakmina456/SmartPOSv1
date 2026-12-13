# Wave B/C QA: HDPOS safe empty probes + SmartPOS UIA for Estimate/Switch User/Set-Up pages.
# No Save / Yes / Delete / Print. Dismiss with OK / No / Esc.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

$outDir = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_bc_qa'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$log = Join-Path $outDir 'probes.txt'
function Log([string]$s) { Add-Content -Encoding utf8 $log $s; Write-Output $s }
"" | Set-Content -Encoding utf8 $log

function Get-SpMain {
  $p = Get-Process -Name SmartPOSv1 -ErrorAction SilentlyContinue | Select-Object -First 1
  if (-not $p) { throw 'SmartPOS not running' }
  foreach ($w in [Win]::Windows([uint32]$p.Id)) {
    $parts = $w.Split('|', 2)
    if ($parts[1] -match 'SmartPOS') { return [long]$parts[0] }
  }
  return [long]$p.MainWindowHandle
}

function Get-SpWins {
  $p = Get-Process -Name SmartPOSv1 -ErrorAction SilentlyContinue | Select-Object -First 1
  $rows = @()
  foreach ($w in [Win]::Windows([uint32]$p.Id)) {
    $parts = $w.Split('|', 2)
    $rows += [pscustomobject]@{ Hwnd = [long]$parts[0]; Title = $parts[1] }
  }
  return $rows
}

function Get-SpBody([long]$hwnd) {
  $root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
  $cond = New-Object System.Windows.Automation.PropertyCondition(
    [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
    [System.Windows.Automation.ControlType]::Text)
  $bits = @()
  foreach ($t in $root.FindAll([System.Windows.Automation.TreeScope]::Descendants, $cond)) {
    if ($t.Current.Name) { $bits += $t.Current.Name }
  }
  return ($bits -join ' || ')
}

function Invoke-NamedButton([long]$hwnd, [string]$name) {
  $root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
  $cond = New-Object System.Windows.Automation.AndCondition(
    (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
    (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $name)))
  $el = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $cond)
  if (-not $el) { return $false }
  # Child process for Invoke to avoid deadlock on modal
  $code = @"
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
`$root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$cond = New-Object System.Windows.Automation.AndCondition(
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, '$($name.Replace("'","''"))')))
`$el = `$root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, `$cond)
if (`$el) { `$el.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke() }
"@
  Start-Process powershell -ArgumentList @('-NoProfile','-Command', $code) -WindowStyle Hidden | Out-Null
  Start-Sleep -Milliseconds 900
  return $true
}

function Dismiss-Sp([long]$main) {
  foreach ($f in @(Get-SpWins | Where-Object { $_.Hwnd -ne $main -and $_.Title })) {
    $root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$f.Hwnd)
    foreach ($nm in @('OK (F8)','OK','No','Cancel')) {
      $cond = New-Object System.Windows.Automation.AndCondition(
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $nm)))
      $btn = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $cond)
      if ($btn) {
        try { $btn.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke() } catch {}
        Start-Sleep -Milliseconds 400
        return
      }
    }
    [Win]::Key($f.Hwnd, 0x1B)
    Start-Sleep -Milliseconds 400
  }
}

# ---- HDPOS safe probes (empty bill) ----
Log '=== HDPOS (safe) ==='
try {
  $hd = Get-HdMain
  [HD]::Sys($hd, 0xF030) | Out-Null
  Start-Sleep -Milliseconds 400
  [HD]::Key($hd, 0x7A) # F11 Estimate
  Start-Sleep -Milliseconds 700
  $f = Get-HdFront
  $kids = @(Get-HdKids $f.Hwnd)
  $msg = ($kids | Where-Object { $_.Class -match 'Static|Label' } | ForEach-Object { $_.Text }) -join ' || '
  Log "HDPOS|Estimate_F11_empty|TITLE|$($f.Text)|MSG|$msg"
  Close-HdFront
  Start-Sleep -Milliseconds 400

  # Switch User tile via MSAA — Confirm then No only
  $hd = Get-HdMain
  $tiles = @(Get-HdTiles $hd)
  $su = $tiles | Where-Object { $_.Name -eq 'Switch User' } | Select-Object -First 1
  if ($su) {
    Invoke-HdTile $su
    Start-Sleep -Milliseconds 700
    $f = Get-HdFront
    $kids = @(Get-HdKids $f.Hwnd)
    $msg = ($kids | Where-Object { $_.Class -match 'Static|Label' } | ForEach-Object { $_.Text }) -join ' || '
    Log "HDPOS|SwitchUser_Confirm|TITLE|$($f.Text)|MSG|$msg"
    $no = $kids | Where-Object { ($_.Text -replace '&','') -eq 'No' } | Select-Object -First 1
    if ($no) { Invoke-HdClick $no.Hwnd }
    else { Close-HdFront }
    Start-Sleep -Milliseconds 400
    Log 'HDPOS|SwitchUser_No|CLOSED'
  } else {
    Log 'HDPOS|SwitchUser|SKIP|tile not found'
  }
} catch {
  Log "HDPOS|ERROR|$($_.Exception.Message)"
}

# ---- SmartPOS ----
Log '=== SmartPOS ==='
$exe = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'
Get-Process SmartPOSv1 -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 500
Start-Process $exe
# wait for main (loader may show first)
$deadline = (Get-Date).AddSeconds(25)
$main = 0L
while ((Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 500
  try {
    $wins = Get-SpWins
    $m = $wins | Where-Object { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } | Select-Object -First 1
    if ($m) { $main = $m.Hwnd; break }
  } catch {}
}
if ($main -eq 0) { Log 'SmartPOS|ERROR|main window not found'; return }
Log "SmartPOS|MAIN|$main"
Start-Sleep -Milliseconds 800
[Win]::Shot($main, (Join-Path $outDir '01_main.png'))

# F11 empty
[Win]::Focus($main)
[Win]::Key($main, 0x7A)
Start-Sleep -Milliseconds 800
$front = Get-SpWins | Where-Object { $_.Hwnd -ne $main -and $_.Title } | Select-Object -First 1
if ($front) {
  $body = Get-SpBody $front.Hwnd
  Log "SmartPOS|Estimate_F11_empty|TITLE|$($front.Title)|MSG|$body"
  [Win]::Shot($front.Hwnd, (Join-Path $outDir '02_estimate_empty.png'))
  Dismiss-Sp $main
} else {
  Log 'SmartPOS|Estimate_F11_empty|NO_DIALOG'
}

# Switch User via UIA AutomationId/Name if present — otherwise skip (tile has no Name often)
$switched = Invoke-NamedButton $main 'Switch User'
if (-not $switched) {
  # try Help / status path: post nothing; log skip
  Log 'SmartPOS|SwitchUser|SKIP|button name not found via UIA (image tile)'
} else {
  Start-Sleep -Milliseconds 700
  $front = Get-SpWins | Where-Object { $_.Hwnd -ne $main -and $_.Title } | Select-Object -First 1
  if ($front) {
    $body = Get-SpBody $front.Hwnd
    Log "SmartPOS|SwitchUser_Confirm|TITLE|$($front.Title)|MSG|$body"
    [Win]::Shot($front.Hwnd, (Join-Path $outDir '03_switch_user.png'))
    Dismiss-Sp $main # prefers No
    Log 'SmartPOS|SwitchUser_No|CLOSED'
  }
}

# Set-Up open
$opened = Invoke-NamedButton $main 'Set-Up'
Start-Sleep -Milliseconds 1200
$setup = Get-SpWins | Where-Object { $_.Title -match 'Set-Up|Set Up|Initializing' } | Select-Object -First 1
# wait past FlashAccess
$deadline = (Get-Date).AddSeconds(8)
while ((Get-Date) -lt $deadline) {
  $setup = Get-SpWins | Where-Object { $_.Title -eq 'Set-Up' -or $_.Title -match '^Set-Up' } | Select-Object -First 1
  if ($setup -and $setup.Title -notmatch 'Initializing') { break }
  Start-Sleep -Milliseconds 400
}
if ($setup) {
  Log "SmartPOS|SetUp|TITLE|$($setup.Title)"
  [Win]::Shot($setup.Hwnd, (Join-Path $outDir '04_setup.png'))
  foreach ($page in @('Reports','Barcode Printing','Settings','Estimates')) {
    # Refresh Set-Up hwnd (FlashAccess can recreate UI)
    $setup = Get-SpWins | Where-Object { $_.Title -eq 'Set-Up' -or $_.Title -eq $page -or $_.Title -match 'Reports|Barcode|Settings|Estimates' } |
      Select-Object -First 1
    if (-not $setup) { Log "SmartPOS|Open|$page|ERROR|setup missing"; continue }
    # Page 3 modules need page-dot 3 first
    if ($page -in @('Settings','Estimates')) {
      Invoke-NamedButton $setup.Hwnd '3' | Out-Null
      Start-Sleep -Milliseconds 600
      $setup = Get-SpWins | Where-Object { $_.Title -match 'Set-Up|Settings|Estimates|Reports|Barcode' } | Select-Object -First 1
    } elseif ($page -in @('Reports','Barcode Printing')) {
      Invoke-NamedButton $setup.Hwnd '1' | Out-Null
      Start-Sleep -Milliseconds 400
      $setup = Get-SpWins | Where-Object { $_.Title -match 'Set-Up|Settings|Estimates|Reports|Barcode' } | Select-Object -First 1
    }
    $ok = Invoke-NamedButton $setup.Hwnd $page
    Start-Sleep -Milliseconds 1400
    # After FlashAccess, title becomes the function caption
    $cur = Get-SpWins | Where-Object { $_.Title -eq $page } | Select-Object -First 1
    if (-not $cur) {
      $cur = Get-SpWins | Where-Object { $_.Title -match 'Set-Up|Reports|Barcode|Settings|Estimates' } | Select-Object -First 1
    }
    Log "SmartPOS|Open|$page|invoked=$ok|title=$($cur.Title)"
    $shotName = ($page -replace '[^a-zA-Z0-9]', '_').ToLowerInvariant()
    if ($cur) { [Win]::Shot($cur.Hwnd, (Join-Path $outDir ("05_$shotName.png"))) }
    Dismiss-Sp $cur.Hwnd
  }
  $setup = Get-SpWins | Where-Object { $_.Title -match 'Set-Up|Reports|Barcode|Settings|Estimates' } | Select-Object -First 1
  if ($setup) {
    Invoke-NamedButton $setup.Hwnd 'Go Back To Main Screen' | Out-Null
    Start-Sleep -Milliseconds 800
  }
  Log 'SmartPOS|SetUp|CLOSED'
} else {
  Log 'SmartPOS|SetUp|ERROR|not opened'
}

Log '=== DONE ==='
