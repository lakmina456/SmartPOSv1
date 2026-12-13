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
function Set-NamedEdit([long]$hwnd, [string]$editName, [string]$value) {
  $tmp = Join-Path $env:TEMP ("sp_edit_{0}.ps1" -f [guid]::NewGuid().ToString('N'))
  @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
`$c=New-Object System.Windows.Automation.AndCondition(
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Edit)),
 (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty,'$($editName.Replace("'","''"))')))
`$e=`$r.FindFirst([System.Windows.Automation.TreeScope]::Descendants,`$c)
if(-not `$e){ 'NOEDIT'; exit 1 }
`$vp=`$e.GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern)
`$vp.SetValue('$($value.Replace("'","''"))')
'SET'
"@ | Set-Content -Encoding utf8 $tmp
  $r = powershell -NoProfile -File $tmp
  Remove-Item $tmp -Force -EA SilentlyContinue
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

Invoke-Named $main.Hwnd 'Switch User' 1500 | Out-Null
$confirm = Wait-SpWin { $_.Title -eq 'Confirm?' } 8
Log "CONFIRM|$($confirm.Title)"
if ($confirm) {
  [Win]::Shot($confirm.Hwnd, (Join-Path $out 'switch_confirm.png'))
  Invoke-Named $confirm.Hwnd 'Yes' 1500 | Out-Null
}
$login = Wait-SpWin { $_.Title -eq 'Login' } 8
Log "LOGIN|$($login.Title)|$($login.Hwnd)"
if ($login) {
  [Win]::Shot($login.Hwnd, (Join-Path $out 'switch_login.png'))
  $set = Set-NamedEdit $login.Hwnd 'User Name' 'kasun'
  Log "LOGIN_SET|$set"
  $ok = Invoke-Named $login.Hwnd 'Login (F8)' 1200
  Log "LOGIN_OK|$ok"
  Start-Sleep 0.8
  [Win]::Shot($main.Hwnd, (Join-Path $out 'switch_after_kasun.png'))
  # Read status / login via UIA text
  $tmp = Join-Path $env:TEMP ("sp_txt_{0}.ps1" -f [guid]::NewGuid().ToString('N'))
  @"
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes
`$r=[System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$($main.Hwnd))
`$c=New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty,[System.Windows.Automation.ControlType]::Text)
`$all=`$r.FindAll([System.Windows.Automation.TreeScope]::Descendants,`$c)
foreach(`$t in `$all){
  `$n=`$t.Current.Name
  if(`$n -match 'kasun|Switched user|Login'){ `$n }
}
"@ | Set-Content -Encoding utf8 $tmp
  $texts = powershell -NoProfile -File $tmp
  Remove-Item $tmp -Force -EA SilentlyContinue
  Log "TEXTS|$($texts -join '; ')"
}
Log 'DONE'
