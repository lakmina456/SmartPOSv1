# SmartPOS UIA QA for parity 11-14. Uses a child PowerShell for InvokePattern
# so modal dialogs do not deadlock the driver (AGENT_LOG gotcha).
$ErrorActionPreference = 'Continue'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$code = Get-Content "$PSScriptRoot\win.cs.txt" -Raw
try { Add-Type -TypeDefinition $code -ReferencedAssemblies System.Drawing } catch {}

$out = 'F:\HDPOS_Files\HDPOS_Investigation\behaviour_map\_parity_qa_2026-12-13'
New-Item -ItemType Directory -Force -Path $out | Out-Null
$log = Join-Path $out 'smartpos_qa.txt'
function L([string]$s) { Add-Content $log $s; Write-Output $s }

function Get-SpHwnd {
  $p = Get-Process -Name SmartPOSv1 | Select-Object -First 1
  foreach ($line in [Win]::Windows([uint32]$p.Id)) {
    $parts = $line.Split('|', 2)
    if ($parts[1] -eq 'SmartPOS') { return [long]$parts[0] }
  }
  return 0
}
function WinByTitle([string]$title) {
  $p = Get-Process SmartPOSv1 | Select-Object -First 1
  foreach ($line in [Win]::Windows([uint32]$p.Id)) {
    $parts = $line.Split('|', 2)
    if ($parts[1] -eq $title) { return [long]$parts[0] }
  }
  return 0
}
function Titles {
  $p = Get-Process SmartPOSv1 | Select-Object -First 1
  ([Win]::Windows([uint32]$p.Id) | ForEach-Object { ($_ -split '\|', 2)[1] }) -join ' || '
}
function Wait-Title([string]$title, [int]$ms = 10000) {
  $until = [datetime]::UtcNow.AddMilliseconds($ms)
  while ([datetime]::UtcNow -lt $until) {
    $h = WinByTitle $title
    if ($h -ne 0) { return $h }
    Start-Sleep -Milliseconds 250
  }
  return 0
}
function Start-Child([string]$body) {
  $tmp = Join-Path $env:TEMP ("sp_qa_" + [guid]::NewGuid().ToString('N') + '.ps1')
  Set-Content -Path $tmp -Value $body -Encoding UTF8
  Start-Process powershell -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', $tmp) -WindowStyle Hidden | Out-Null
}

$enumHelper = @'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
Add-Type -TypeDefinition @"
using System; using System.Runtime.InteropServices; using System.Text;
public static class SpFind {
  [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc p, IntPtr l);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder sb, int n);
  delegate bool EnumProc(IntPtr h, IntPtr l);
  public static long Find(uint pid, string title) {
    long found = 0;
    EnumWindows((h, l) => {
      uint p; GetWindowThreadProcessId(h, out p);
      if (p == pid && IsWindowVisible(h)) {
        var sb = new StringBuilder(256); GetWindowText(h, sb, 256);
        if (sb.ToString() == title) found = h.ToInt64();
      }
      return true;
    }, IntPtr.Zero);
    return found;
  }
}
"@
$p = Get-Process -Name SmartPOSv1 | Select-Object -First 1
'@

function Invoke-HelpAsync([string]$help) {
  $body = $enumHelper + @"

`$hwnd = [SpFind]::Find([uint32]`$p.Id, 'SmartPOS')
`$root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]`$hwnd)
`$c = New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::HelpTextProperty, '$help')
`$el = `$root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, `$c)
if (`$el) { `$el.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke() }
"@
  Start-Child $body
}

function Invoke-BtnAsync([string]$winTitle, [string]$btnName) {
  $body = $enumHelper + @"

`$hwnd = [SpFind]::Find([uint32]`$p.Id, '$winTitle')
if (`$hwnd -eq 0) { exit 1 }
`$root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]`$hwnd)
`$c = New-Object System.Windows.Automation.AndCondition(
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, '$btnName')))
`$el = `$root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, `$c)
if (`$el) { `$el.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke() }
"@
  Start-Child $body
}

if (-not (Get-Process SmartPOSv1 -ErrorAction SilentlyContinue)) {
  Start-Process (Join-Path (Split-Path (Split-Path $PSScriptRoot -Parent) -Parent) 'bin\Debug\net8.0-windows\SmartPOSv1.exe')
  Start-Sleep 4
}

L '---two_process---'
[Win]::Shot((Get-SpHwnd), (Join-Path $out '00_main.png'))

# 12 Change Cash Register
Invoke-HelpAsync 'Change Cash Register'
$dlg = Wait-Title 'Change Cash Register'
L "CR_DLG|$dlg|$(Titles)"
if ($dlg) {
  [Win]::Shot($dlg, (Join-Path $out '12_change_register.png'))
  $dotsBody = $enumHelper + @'

$hwnd = [SpFind]::Find([uint32]$p.Id, 'Change Cash Register')
$root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
$dots = $root.FindAll([System.Windows.Automation.TreeScope]::Descendants,
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, '...')))
for ($i = 0; $i -lt $dots.Count; $i++) {
  if ($dots.Item($i).Current.IsEnabled) {
    $dots.Item($i).GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    break
  }
}
'@
  Start-Child $dotsBody
  $mgr = Wait-Title 'Manage Cash Register'
  L "MANAGE|$mgr"
  if ($mgr) {
    [Win]::Shot($mgr, (Join-Path $out '12_manage_cr.png'))
    [Win]::Focus($mgr); [Win]::Key($mgr, 0x1B); Start-Sleep 800
  }
  [Win]::Focus($dlg); [Win]::Key($dlg, 0x1B); Start-Sleep 800
}
L "AFTER_12|$(Titles)"

# 13 SIM
Invoke-HelpAsync 'Sales Invoice'
$sim = Wait-Title 'Sales Invoice Manager'
L "SIM|$sim|$(Titles)"
if ($sim) {
  [Win]::Shot($sim, (Join-Path $out '13_sim.png'))
  Invoke-BtnAsync 'Sales Invoice Manager' '!'
  $adv = Wait-Title 'Advanced Search' 8000
  L "ADV|$adv"
  if ($adv) {
    [Win]::Shot($adv, (Join-Path $out '13_advanced_search.png'))
    [Win]::Focus($adv); [Win]::Key($adv, 0x1B); Start-Sleep 800
  }
  [Win]::Focus($sim); [Win]::Key($sim, 0x1B); Start-Sleep 1000
}
L "AFTER_13|$(Titles)"

# 11 Transfer
Invoke-HelpAsync 'Cash Register Transfer Document'
$ct = Wait-Title 'Add New Cash Transfer'
L "CT|$ct|$(Titles)"
if ($ct) {
  [Win]::Shot($ct, (Join-Path $out '11_transfer.png'))
  $pickBody = $enumHelper + @'

$hwnd = [SpFind]::Find([uint32]$p.Id, 'Add New Cash Transfer')
$root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
$all = $root.FindAll([System.Windows.Automation.TreeScope]::Descendants,
  (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)))
for ($i = 0; $i -lt $all.Count; $i++) {
  if ($all.Item($i).Current.Name -match 'Pick') {
    $all.Item($i).GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    break
  }
}
'@
  Start-Child $pickBody
  $note = Wait-Title 'Manage Document Note' 8000
  L "NOTE|$note"
  if ($note) {
    [Win]::Shot($note, (Join-Path $out '11_manage_note.png'))
    [Win]::Focus($note); [Win]::Key($note, 0x1B); Start-Sleep 800
  }
  [Win]::Focus($ct); [Win]::Key($ct, 0x1B); Start-Sleep 800
}
L "AFTER_11|$(Titles)"

# 14 SRM
Invoke-HelpAsync 'Sales Return'
$sr = Wait-Title 'Sales Return Manager'
L "SR|$sr|$(Titles)"
if ($sr) {
  [Win]::Shot($sr, (Join-Path $out '14_srm.png'))
  Invoke-BtnAsync 'Sales Return Manager' '!'
  $adv = Wait-Title 'Advanced Search' 8000
  L "SR_ADV|$adv"
  if ($adv) {
    [Win]::Shot($adv, (Join-Path $out '14_advanced_search.png'))
    [Win]::Focus($adv); [Win]::Key($adv, 0x1B); Start-Sleep 800
  }
  [Win]::Focus($sr); [Win]::Key($sr, 0x1B); Start-Sleep 1000
}
L "FINAL|$(Titles)"
L 'QA_DONE'
