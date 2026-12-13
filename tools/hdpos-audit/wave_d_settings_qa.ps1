# SmartPOS only: Set-Up > Settings > Invoice → Cancel shell. No HDPOS drive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_bc_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'settings_children_probes.txt'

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
    Start-Sleep -Milliseconds 400
  }
  return $null
}
function Invoke-Named([long]$hwnd, [string]$name, [int]$waitMs = 1200) {
  if ($hwnd -le 0) { return }
  $code = @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.AndCondition(
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Button)),
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty,'$($name.Replace("'","''"))')))
`$e=`$r.FindFirst([System.Windows.Automation.TreeScope]::Descendants,`$c)
if(`$e){`$e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()}
"@
  Start-Process powershell -ArgumentList @('-NoProfile','-Command',$code) -WindowStyle Hidden | Out-Null
  Start-Sleep -Milliseconds $waitMs
}

"" | Set-Content -Encoding utf8 $log
Get-Process SmartPOSv1 -EA SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Start-Process 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'

# Wait out FlashAccess "Initializing" and for main title.
$main = Wait-SpWin { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } 30
# Extra settle so Initializing child is gone before UIA walks MainWindow.
$deadline = (Get-Date).AddSeconds(12)
while ((Get-Date) -lt $deadline) {
  $init = Get-SpWins | Where-Object { $_.Title -eq 'Initializing' }
  if (-not $init) { break }
  Start-Sleep -Milliseconds 400
}
Start-Sleep 1
Log "MAIN|$($main.Title)"

Invoke-Named $main.Hwnd 'Set-Up' 2000
$setup = Wait-SpWin { $_.Title -eq 'Set-Up' } 15
Log "SETUP|$($setup.Title)|$($setup.Hwnd)"
Invoke-Named $setup.Hwnd '3' 1000
Invoke-Named $setup.Hwnd 'Settings' 1800
# Same HWND; Title flips Set-Up → Settings when hub page hosts.
$hub = Wait-SpWin { $_.Title -eq 'Settings' } 10
if (-not $hub) { $hub = Wait-SpWin { $_.Title -match 'Set-Up|Settings' } 5 }
Log "HUB|$($hub.Title)|$($hub.Hwnd)"
Invoke-Named $hub.Hwnd 'Invoice' 1500
$child = Wait-SpWin { $_.Title -match 'Invoice Settings' } 10
Log "CHILD|$($child.Title)|$($child.Hwnd)"
if ($child) {
  [Win]::Shot($child.Hwnd, (Join-Path $out '06_invoice_settings.png'))
  Invoke-Named $child.Hwnd 'Cancel' 800
  Start-Sleep 0.6
  Log 'CHILD|Cancel|CLOSED'
}
$hub = Get-SpWins | Where-Object Title -eq 'Settings' | Select-Object -First 1
if ($hub) { Invoke-Named $hub.Hwnd 'Go Back To Main Screen' 1200 }
Log 'DONE'
