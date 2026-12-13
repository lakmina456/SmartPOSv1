# Open Set-Up page 3 Settings + Estimates; PrintWindow shots. SmartPOS only.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
. "$PSScriptRoot\audit.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_bc_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null

function Get-SpWins {
  $p = Get-Process SmartPOSv1 -ErrorAction SilentlyContinue | Select-Object -First 1
  if (-not $p) { return @() }
  $rows = @()
  foreach ($w in [Win]::Windows([uint32]$p.Id)) {
    $parts = $w.Split('|', 2)
    $rows += [pscustomobject]@{ Hwnd = [long]$parts[0]; Title = $parts[1] }
  }
  return $rows
}

function Invoke-Named([long]$hwnd, [string]$name) {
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
  Start-Process powershell -ArgumentList @('-NoProfile', '-Command', $code) -WindowStyle Hidden | Out-Null
  Start-Sleep -Milliseconds 1100
}

Get-Process SmartPOSv1 -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
Start-Process 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'
$deadline = (Get-Date).AddSeconds(22)
$main = $null
while ((Get-Date) -lt $deadline) {
  Start-Sleep -Milliseconds 400
  $main = Get-SpWins | Where-Object { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } | Select-Object -First 1
  if ($main) { break }
}
Write-Output "MAIN=$($main.Title)|$($main.Hwnd)"
Invoke-Named $main.Hwnd 'Set-Up'
Start-Sleep -Milliseconds 1500
$setup = Get-SpWins | Where-Object { $_.Title -eq 'Set-Up' } | Select-Object -First 1
Write-Output "SETUP=$($setup.Title)|$($setup.Hwnd)"
Invoke-Named $setup.Hwnd '3'
Start-Sleep -Milliseconds 700
$setup = Get-SpWins | Where-Object { $_.Title -match 'Set-Up|Settings|Estimates' } | Select-Object -First 1
Invoke-Named $setup.Hwnd 'Settings'
Start-Sleep -Milliseconds 1500
$cur = Get-SpWins | Where-Object { $_.Title -eq 'Settings' } | Select-Object -First 1
Write-Output "SETTINGS=$($cur.Title)|$($cur.Hwnd)"
if ($cur) { [Win]::Shot($cur.Hwnd, (Join-Path $out '05_settings.png')) }
Invoke-Named $cur.Hwnd 'Estimates'
Start-Sleep -Milliseconds 1500
$cur = Get-SpWins | Where-Object { $_.Title -eq 'Estimates' } | Select-Object -First 1
Write-Output "ESTIMATES=$($cur.Title)|$($cur.Hwnd)"
if ($cur) { [Win]::Shot($cur.Hwnd, (Join-Path $out '05_estimates.png')) }
if ($cur) { Invoke-Named $cur.Hwnd 'Go Back To Main Screen' }
Write-Output 'DONE'
