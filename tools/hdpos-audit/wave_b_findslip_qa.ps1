# SmartPOS only: Cash Transfer Find-slip with seeded CardSlips. No HDPOS drive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_bc_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'findslip_probes.txt'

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
if(`$e){`$e.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); 'OK'} else {'MISS'}
"@
  $r = powershell -NoProfile -Command $code
  Start-Sleep -Milliseconds $waitMs
  return $r
}
function Set-EditValue([long]$hwnd, [string]$value) {
  $code = @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Edit)
`$e=`$r.FindFirst([System.Windows.Automation.TreeScope]::Descendants,`$c)
if(-not `$e){ 'NOEDIT'; exit 1 }
`$vp=`$e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
`$vp.SetValue('$($value.Replace("'","''"))')
'SET'
"@
  powershell -NoProfile -Command $code
}

"" | Set-Content -Encoding utf8 $log
Get-Process SmartPOSv1 -EA SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Start-Process 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'
$main = Wait-SpWin { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } 30
$deadline = (Get-Date).AddSeconds(12)
while ((Get-Date) -lt $deadline) {
  if (-not (Get-SpWins | Where-Object { $_.Title -eq 'Initializing' })) { break }
  Start-Sleep -Milliseconds 400
}
Start-Sleep 1
Log "MAIN|$($main.Title)"

$open = Invoke-Named $main.Hwnd 'Cash Register Transfer Document' 2000
Log "OPEN_TRANSFER|$open"
$xfer = Wait-SpWin { $_.Title -eq 'Add New Cash Transfer' } 12
Log "XFER|$($xfer.Title)|$($xfer.Hwnd)"
if (-not $xfer) { Log 'FAIL|no cash transfer'; Log 'DONE'; exit 1 }

[Win]::Shot($xfer.Hwnd, (Join-Path $out '07_cash_transfer_slips.png'))
$find = Invoke-Named $xfer.Hwnd 'Find slip' 1500
Log "FIND|$find"
$prompt = Wait-SpWin { $_.Title -eq 'Find slip' } 8
Log "PROMPT|$($prompt.Title)|$($prompt.Hwnd)"
if ($prompt) {
  $set = Set-EditValue $prompt.Hwnd '712345'
  Log "PROMPT_SET|$set"
  $ok = Invoke-Named $prompt.Hwnd 'OK (F8)' 1200
  Log "PROMPT_OK|$ok"
  Start-Sleep 0.8
  $info = Get-SpWins | Where-Object { $_.Title -eq 'Find slip' -or $_.Title -eq 'Information' } | Select-Object -First 1
  if ($info) {
    Log "FIND_FAIL|$($info.Title)"
    Invoke-Named $info.Hwnd 'OK' 800
  } else {
    Log 'FIND|selected|712345'
  }
  [Win]::Shot($xfer.Hwnd, (Join-Path $out '08_findslip_selected.png'))
}
Invoke-Named $xfer.Hwnd 'Cancel' 1000
Start-Sleep 0.6
Log 'DONE'
