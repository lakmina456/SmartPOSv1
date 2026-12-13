# SmartPOS only: targeted Set-Up pages after QA2 merge. Skip Reports (UIA tree flood). No HDPOS drive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_e_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'setup_walk.txt'
function Log([string]$s) { Add-Content -Encoding utf8 $log $s; Write-Output $s }
function Get-SpWins {
  $p = Get-Process SmartPOSv1 -EA SilentlyContinue | Select-Object -First 1
  if (-not $p) { return @() }
  foreach ($w in [Win]::Windows([uint32]$p.Id)) {
    $parts = $w.Split('|', 2)
    [pscustomobject]@{ Hwnd = [long]$parts[0]; Title = $parts[1] }
  }
}
function Wait-SpWin([scriptblock]$pred, [int]$sec = 20) {
  $deadline = (Get-Date).AddSeconds($sec)
  while ((Get-Date) -lt $deadline) {
    $hit = Get-SpWins | Where-Object $pred | Select-Object -First 1
    if ($hit) { return $hit }
    Start-Sleep -Milliseconds 300
  }
  return $null
}
function Invoke-Named([long]$hwnd, [string]$name, [int]$waitMs = 800) {
  if ($hwnd -le 0) { return 'NOHWND' }
  $code = @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.AndCondition(
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Button)),
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty,'$($name.Replace("'","''"))')))
`$e=`$r.FindFirst([System.Windows.Automation.TreeScope]::Descendants,`$c)
if(`$e){`$e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); 'OK'} else {'MISS'}
"@
  $r = powershell -NoProfile -Command $code
  Start-Sleep -Milliseconds $waitMs
  return $r
}
function Wait-NoInit([int]$sec = 10) {
  $deadline = (Get-Date).AddSeconds($sec)
  while ((Get-Date) -lt $deadline) {
    if (-not (Get-SpWins | Where-Object { $_.Title -eq 'Initializing' })) { return }
    Start-Sleep -Milliseconds 200
  }
}
function Open-Mod([long]$hwnd, [string]$pageName, [string]$cap, [string]$shot) {
  $pr = Invoke-Named $hwnd $pageName 700
  $ir = Invoke-Named $hwnd $cap 500
  Wait-NoInit 8
  Start-Sleep -Milliseconds 400
  $win = Get-SpWins | Where-Object { $_.Title -ne 'SmartPOS' -and $_.Title -ne 'Initializing' } | Select-Object -First 1
  $ok = if ($win.Title -eq $cap) { 'HIT' } else { 'DIFF' }
  Log "MOD|$cap|$ok|$($win.Title)|page=$pr|inv=$ir"
  if ($shot -and $win) { [Win]::Shot($win.Hwnd, (Join-Path $out $shot)) }
  return $win
}

"" | Set-Content -Encoding utf8 $log
Get-Process SmartPOSv1 -EA SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Start-Process 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'
$main = Wait-SpWin { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } 30
Wait-NoInit 15
Start-Sleep 1
Log "MAIN|$($main.Title)"
Invoke-Named $main.Hwnd 'Set-Up' 2200 | Out-Null
Wait-NoInit 10
$setup = Wait-SpWin { $_.Title -eq 'Set-Up' } 12
Log "SETUP|$($setup.Title)|$($setup.Hwnd)"

Open-Mod $setup.Hwnd 'Set-Up Page 1' 'Items' 'p1_items.png' | Out-Null
Open-Mod $setup.Hwnd 'Set-Up Page 2' 'Cheques' 'p2_cheques.png' | Out-Null
Open-Mod $setup.Hwnd 'Set-Up Page 2' 'Credit Card Slips' 'p2_credit_card_slips.png' | Out-Null
Open-Mod $setup.Hwnd 'Set-Up Page 2' 'Measuring Units' 'p2_measuring_units.png' | Out-Null
Open-Mod $setup.Hwnd 'Set-Up Page 3' 'Daily Sales' 'p3_daily_sales.png' | Out-Null
Open-Mod $setup.Hwnd 'Set-Up Page 3' 'Estimates' 'p3_estimates.png' | Out-Null
Open-Mod $setup.Hwnd 'Set-Up Page 3' 'Settings' 'p3_settings.png' | Out-Null

$hub = Wait-SpWin { $_.Title -eq 'Settings' } 5
Log "HUB|$($hub.Title)"
$inv = Invoke-Named $hub.Hwnd 'Invoice' 1600
Log "INVOICE_INVOKE|$inv"
$child = Wait-SpWin { $_.Title -match 'Invoice Settings' } 8
Log "CHILD|$($child.Title)"
if ($child) {
  [Win]::Shot($child.Hwnd, (Join-Path $out 'invoice_settings.png'))
  Invoke-Named $child.Hwnd 'Cancel' 700 | Out-Null
  Log 'CHILD|Cancel'
}

Open-Mod $setup.Hwnd 'Set-Up Page 4' 'Graph' 'p4_graph.png' | Out-Null
$gb = Invoke-Named $setup.Hwnd 'Go Back To Main Screen' 1200
Log "GOBACK|$gb"
Log 'DONE'
