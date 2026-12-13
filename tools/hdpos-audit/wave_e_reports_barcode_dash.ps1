# SmartPOS only: open Reports (via search), Barcode Printing, DashBoard. No HDPOS drive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_e_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'reports_barcode_dash.txt'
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
function Invoke-Named([long]$hwnd, [string]$name, [int]$waitMs = 1000) {
  if ($hwnd -le 0) { return 'NOHWND' }
  $tmp = Join-Path $env:TEMP ("sp_inv_{0}.ps1" -f [guid]::NewGuid().ToString('N'))
  @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.AndCondition(
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Button)),
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty,'$($name.Replace("'","''"))')))
`$e=`$r.FindFirst([System.Windows.Automation.TreeScope]::Descendants,`$c)
if(`$e){`$e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); 'OK'} else {'MISS'}
"@ | Set-Content -Encoding utf8 $tmp
  $r = powershell -NoProfile -File $tmp
  Remove-Item $tmp -Force -EA SilentlyContinue
  Start-Sleep -Milliseconds $waitMs
  return $r
}
function Wait-NoInit {
  $deadline = (Get-Date).AddSeconds(12)
  while ((Get-Date) -lt $deadline) {
    if (-not (Get-SpWins | Where-Object { $_.Title -eq 'Initializing' })) { return }
    Start-Sleep -Milliseconds 200
  }
}
function Set-Search([long]$hwnd, [string]$text) {
  $tmp = Join-Path $env:TEMP ("sp_search_{0}.ps1" -f [guid]::NewGuid().ToString('N'))
  @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Edit)
`$e=`$r.FindFirst([System.Windows.Automation.TreeScope]::Descendants,`$c)
if(-not `$e){ 'NOEDIT'; exit 1 }
`$vp=`$e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
`$vp.SetValue('$($text.Replace("'","''"))')
'SET'
"@ | Set-Content -Encoding utf8 $tmp
  $r = powershell -NoProfile -File $tmp
  Remove-Item $tmp -Force -EA SilentlyContinue
  return $r
}

"" | Set-Content -Encoding utf8 $log
Get-Process SmartPOSv1 -EA SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Start-Process 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'
$main = Wait-SpWin { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } 30
Wait-NoInit
Start-Sleep 1
Log "MAIN|$($main.Title)"
Invoke-Named $main.Hwnd 'Set-Up' 2200 | Out-Null
Wait-NoInit
$setup = Wait-SpWin { $_.Title -eq 'Set-Up' } 12
Log "SETUP|$($setup.Title)"

# Search mode → fewer nav buttons → open Reports without page-1 flood lingering from Items
Invoke-Named $setup.Hwnd 'Search functions' 700 | Out-Null
$set = Set-Search $setup.Hwnd 'Reports'
Log "SEARCH_REPORTS|$set"
Start-Sleep 0.5
$ir = Invoke-Named $setup.Hwnd 'Reports' 1800
Wait-NoInit
$win = Wait-SpWin { $_.Title -eq 'Reports' } 8
Log "REPORTS|$($win.Title)|inv=$ir"
if ($win) { [Win]::Shot($win.Hwnd, (Join-Path $out 'p1_reports.png')) }

# Clear search / reopen search for Barcode
Invoke-Named $setup.Hwnd 'Search functions' 500 | Out-Null
Invoke-Named $setup.Hwnd 'Search functions' 700 | Out-Null
$set = Set-Search $setup.Hwnd 'Barcode'
Log "SEARCH_BARCODE|$set"
Start-Sleep 0.5
$ir = Invoke-Named $setup.Hwnd 'Barcode Printing' 1800
Wait-NoInit
$win = Wait-SpWin { $_.Title -eq 'Barcode Printing' } 8
Log "BARCODE|$($win.Title)|inv=$ir"
if ($win) { [Win]::Shot($win.Hwnd, (Join-Path $out 'p1_barcode.png')) }

$ir = Invoke-Named $setup.Hwnd 'DashBoard' 1800
$dash = Wait-SpWin { $_.Title -match 'DashBoard|Dashboard' } 8
Log "DASH|$($dash.Title)|inv=$ir"
if ($dash) {
  [Win]::Shot($dash.Hwnd, (Join-Path $out 'dashboard.png'))
  Invoke-Named $dash.Hwnd 'Close' 800 | Out-Null
  if (Get-SpWins | Where-Object { $_.Title -match 'DashBoard|Dashboard' }) {
    [Win]::Focus($dash.Hwnd)
    [Win]::Key($dash.Hwnd, 0x1B) # Esc
    Start-Sleep 0.5
  }
}
Start-Sleep 0.5
Invoke-Named $setup.Hwnd 'Go Back To Main Screen' 1200 | Out-Null
Log 'DONE'
