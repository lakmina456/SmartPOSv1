# SmartPOS only: Switch User Confirm Yes → Login as kasun. No HDPOS drive.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
$out = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\wave_e_qa'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'switch_user.txt'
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
function Invoke-Named([long]$hwnd, [string]$name, [int]$waitMs = 900) {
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
function Wait-NoInit {
  $deadline = (Get-Date).AddSeconds(12)
  while ((Get-Date) -lt $deadline) {
    if (-not (Get-SpWins | Where-Object { $_.Title -eq 'Initializing' })) { return }
    Start-Sleep -Milliseconds 200
  }
}
function Set-FirstEdits([long]$hwnd, [string[]]$values) {
  $joined = ($values | ForEach-Object { $_.Replace("'","''") }) -join "','"
  $code = @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Edit)
`$all=`$r.FindAll([System.Windows.Automation.TreeScope]::Descendants,`$c)
`$vals = @('$joined')
`$i=0
foreach(`$e in `$all){
  if(`$i -ge `$vals.Length){ break }
  `$vp=`$e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
  `$vp.SetValue(`$vals[`$i])
  `$i++
}
"SET|$i|" + `$all.Count
"@
  powershell -NoProfile -Command $code
}

"" | Set-Content -Encoding utf8 $log
Get-Process SmartPOSv1 -EA SilentlyContinue | Stop-Process -Force
Start-Sleep 1
Start-Process 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\bin\Debug\net8.0-windows\SmartPOSv1.exe'
$main = Wait-SpWin { $_.Title -match 'SmartPOS' -and $_.Title -notmatch 'Initializing' } 30
Wait-NoInit
Start-Sleep 1
Log "MAIN|$($main.Title)"

# Confirm No path
$open = Invoke-Named $main.Hwnd 'Switch User' 1500
Log "SWITCH|$open"
$confirm = Wait-SpWin { $_.Title -eq 'Confirm?' } 8
Log "CONFIRM|$($confirm.Title)"
if ($confirm) {
  [Win]::Shot($confirm.Hwnd, (Join-Path $out 'switch_confirm.png'))
  $no = Invoke-Named $confirm.Hwnd 'No' 800
  Log "CONFIRM_NO|$no"
}

# Confirm Yes → Login
Invoke-Named $main.Hwnd 'Switch User' 1500 | Out-Null
$confirm = Wait-SpWin { $_.Title -eq 'Confirm?' } 8
Log "CONFIRM2|$($confirm.Title)"
$yes = Invoke-Named $confirm.Hwnd 'Yes' 1500
Log "CONFIRM_YES|$yes"
$login = Wait-SpWin { $_.Title -eq 'Login' } 8
Log "LOGIN|$($login.Title)|$($login.Hwnd)"
if ($login) {
  [Win]::Shot($login.Hwnd, (Join-Path $out 'switch_login.png'))
  $set = Set-FirstEdits $login.Hwnd @('kasun','')
  Log "LOGIN_SET|$set"
  $ok = Invoke-Named $login.Hwnd 'Login (F8)' 1200
  Log "LOGIN_OK|$ok"
  Start-Sleep 0.8
  [Win]::Shot($main.Hwnd, (Join-Path $out 'switch_after.png'))
}
Log 'DONE'
