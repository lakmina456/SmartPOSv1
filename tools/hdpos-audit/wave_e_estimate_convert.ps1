# SmartPOS only: Estimates → Convert → Yes → Info OK. No HDPOS drive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_e_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'estimate_convert.txt'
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
Invoke-Named $setup.Hwnd 'Set-Up Page 3' 800 | Out-Null
Invoke-Named $setup.Hwnd 'Estimates' 1600 | Out-Null
Wait-NoInit
$est = Wait-SpWin { $_.Title -eq 'Estimates' } 8
Log "EST|$($est.Title)|$($est.Hwnd)"
[Win]::Shot($est.Hwnd, (Join-Path $out 'p3_estimates_before_convert.png'))

$conv = Invoke-Named $est.Hwnd 'Convert Estimate To Invoice' 1500
Log "CONVERT|$conv"
$ask = Wait-SpWin { $_.Title -eq 'Convert Estimate To Invoice' } 8
Log "ASK|$($ask.Title)"
if ($ask) {
  [Win]::Shot($ask.Hwnd, (Join-Path $out 'estimate_convert_confirm.png'))
  Invoke-Named $ask.Hwnd 'Yes' 1500 | Out-Null
}
$info = Wait-SpWin { $_.Title -eq 'Convert Estimate To Invoice' } 8
Log "INFO|$($info.Title)"
if ($info) {
  [Win]::Shot($info.Hwnd, (Join-Path $out 'estimate_convert_done.png'))
  Invoke-Named $info.Hwnd 'OK' 1000 | Out-Null
}
Start-Sleep 0.6
[Win]::Shot($est.Hwnd, (Join-Path $out 'p3_estimates_after_convert.png'))
# Total records text
$tmp = Join-Path $env:TEMP ("sp_txt_{0}.ps1" -f [guid]::NewGuid().ToString('N'))
@"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$($est.Hwnd))
`$c=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Text)
`$all=`$r.FindAll([System.Windows.Automation.TreeScope]::Descendants,`$c)
foreach(`$t in `$all){ if(`$t.Current.Name -match 'Total Records'){ `$t.Current.Name } }
"@ | Set-Content -Encoding utf8 $tmp
$rec = powershell -NoProfile -File $tmp
Remove-Item $tmp -Force -EA SilentlyContinue
Log "RECORDS|$rec"
Invoke-Named $est.Hwnd 'Go Back To Main Screen' 1200 | Out-Null
Log 'DONE'
