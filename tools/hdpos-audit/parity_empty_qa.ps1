# Empty-invoice parity: HDPOS (posted keys) vs SmartPOS (UIA + posted keys).
# Safe: only empty-state probes; dismiss with OK / No / Esc. No Save / Yes.
$ErrorActionPreference = 'Continue'
. "$PSScriptRoot\hd.ps1"
if (-not ('Win' -as [type])) {
  Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$PSScriptRoot\win.cs.txt"))
}
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

$outDir = 'F:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\parity_empty_qa'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$log = Join-Path $outDir 'probes.txt'
function Log([string]$s) { Add-Content $log $s; Write-Output $s }
"" | Set-Content $log

function Get-SpMain {
  $p = Get-Process -Name SmartPOSv1 -ErrorAction SilentlyContinue | Select-Object -First 1
  if (-not $p) { throw 'SmartPOS not running' }
  $wins = [Win]::Windows([uint32]$p.Id)
  foreach ($w in $wins) {
    $parts = $w.Split('|', 2)
    if ($parts[1] -match 'SmartPOS') { return [long]$parts[0] }
  }
  return [long]$p.MainWindowHandle
}

function Get-SpFrontText {
  $p = Get-Process -Name SmartPOSv1 -ErrorAction SilentlyContinue | Select-Object -First 1
  $wins = [Win]::Windows([uint32]$p.Id)
  $rows = @()
  foreach ($w in $wins) {
    $parts = $w.Split('|', 2)
    $rows += [pscustomobject]@{ Hwnd = [long]$parts[0]; Title = $parts[1] }
  }
  return $rows
}

function Get-SpDialogBody([long]$hwnd) {
  $root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$hwnd)
  $cond = New-Object System.Windows.Automation.PropertyCondition(
    [System.Windows.Automation.AutomationElement]::ControlTypeProperty,
    [System.Windows.Automation.ControlType]::Text)
  $texts = $root.FindAll([System.Windows.Automation.TreeScope]::Descendants, $cond)
  $bits = @()
  foreach ($t in $texts) {
    $n = $t.Current.Name
    if ($n) { $bits += $n }
  }
  return ($bits -join ' || ')
}

function Invoke-SpOkOrEsc([long]$main) {
  $fronts = @(Get-SpFrontText | Where-Object { $_.Hwnd -ne $main -and $_.Title })
  foreach ($f in $fronts) {
    try {
      $root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$f.Hwnd)
      $btnCond = New-Object System.Windows.Automation.AndCondition(
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, 'OK (F8)')))
      $ok = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $btnCond)
      if (-not $ok) {
        $btnCond2 = New-Object System.Windows.Automation.AndCondition(
          (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
          (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, 'OK')))
        $ok = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $btnCond2)
      }
      if ($ok) {
        $inv = $ok.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
        $inv.Invoke()
        Start-Sleep -Milliseconds 400
        return
      }
      # Confirm: prefer No
      $noCond = New-Object System.Windows.Automation.AndCondition(
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
        (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, 'No')))
      $no = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $noCond)
      if ($no) {
        $inv = $no.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
        $inv.Invoke()
        Start-Sleep -Milliseconds 400
        return
      }
    } catch {}
    [Win]::Key($f.Hwnd, 0x1B)
    Start-Sleep -Milliseconds 400
  }
}

function Probe-Hd([string]$name, [int]$vk) {
  Ensure-HdMainQuiet
  $main = Get-HdMain
  [HD]::Key($main, $vk)
  Start-Sleep -Milliseconds 700
  $f = Get-HdFront
  $kids = @(Get-HdKids $f.Hwnd)
  $msg = ($kids | Where-Object { $_.Class -match 'Static|Label|Edit' } | ForEach-Object { $_.Text }) -join ' || '
  Log "HDPOS|$name|TITLE|$($f.Text)|MSG|$msg"
  # dismiss
  $ok = $kids | Where-Object { ($_.Text -replace '&','') -match '^(OK|No)$' } | Select-Object -First 1
  if ($ok) { Invoke-HdClick $ok.Hwnd } else { [HD]::Key($f.Hwnd, 0x1B) }
  Start-Sleep -Milliseconds 500
  Ensure-HdMainQuiet
}

function Ensure-HdMainQuiet {
  for ($i = 0; $i -lt 20; $i++) {
    $tops = @(Get-HdTop | Where-Object { $_.Class -notmatch 'IME|MSCTF|tooltip' })
    $main = Get-HdMain
    $extra = @($tops | Where-Object { $_.Hwnd -ne $main })
    if ($extra.Count -eq 0) { return }
    foreach ($w in $extra) {
      $kids = @(Get-HdKids $w.Hwnd)
      $btn = $kids | Where-Object { ($_.Text -replace '&','') -match '^(OK|No|Cancel|Close|Continue)$' } | Select-Object -First 1
      if ($btn) { Invoke-HdClick $btn.Hwnd; Start-Sleep -Milliseconds 400; break }
      else { [HD]::Key($w.Hwnd, 0x1B); Start-Sleep -Milliseconds 400; break }
    }
  }
}

function Probe-Sp([string]$name, [int]$vk) {
  $main = Get-SpMain
  Invoke-SpOkOrEsc $main
  [Win]::Focus($main)
  Start-Sleep -Milliseconds 200
  [Win]::Key($main, $vk)
  Start-Sleep -Milliseconds 800
  $fronts = @(Get-SpFrontText | Where-Object { $_.Hwnd -ne $main -and $_.Title })
  if ($fronts.Count -eq 0) {
    Log "SMARTPOS|$name|TITLE|(none)|MSG|(no dialog)"
  } else {
    $f = $fronts[0]
    $body = Get-SpDialogBody $f.Hwnd
    Log "SMARTPOS|$name|TITLE|$($f.Title)|MSG|$body"
  }
  Invoke-SpOkOrEsc $main
}

Log "=== parity empty QA $(Get-Date -Format o) ==="

# VK: F3=0x72 F5=0x74 F8=0x77 F11=0x7A
Log '--- HDPOS empty invoice ---'
Probe-Hd 'F3_ChangePrice' 0x72
Probe-Hd 'F5_ExpressPay' 0x74
Probe-Hd 'F8_PayNow' 0x77
Probe-Hd 'F11_Estimate' 0x7A

Log '--- SmartPOS empty invoice ---'
Probe-Sp 'F3_ChangePrice' 0x72
Probe-Sp 'F5_ExpressPay' 0x74
Probe-Sp 'F8_PayNow' 0x77
Probe-Sp 'F11_Estimate' 0x7A

# Set-Up: SmartPOS only via UIA button name
Log '--- SmartPOS Set-Up open ---'
$main = Get-SpMain
[Win]::Focus($main)
$root = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$main)
$setupCond = New-Object System.Windows.Automation.PropertyCondition(
  [System.Windows.Automation.AutomationElement]::NameProperty, 'Set-Up')
$setup = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $setupCond)
if ($setup) {
  try {
    $inv = $setup.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern)
    $inv.Invoke()
    Start-Sleep -Milliseconds 1200
    $fronts = @(Get-SpFrontText | Where-Object { $_.Hwnd -ne $main -and $_.Title })
    $titles = ($fronts | ForEach-Object { $_.Title }) -join ' | '
    Log "SMARTPOS|SetUp|OPENS|$titles"
    # close Set-Up
    foreach ($f in $fronts) {
      [Win]::Key($f.Hwnd, 0x1B)
      Start-Sleep -Milliseconds 400
    }
    # try Close / Go Back
    $fronts2 = @(Get-SpFrontText | Where-Object { $_.Hwnd -ne $main -and $_.Title })
    foreach ($f in $fronts2) {
      try {
        $el = [System.Windows.Automation.AutomationElement]::FromHandle([IntPtr]$f.Hwnd)
        foreach ($name in @('Go Back To Main Screen','Close','Cancel')) {
          $c = New-Object System.Windows.Automation.AndCondition(
            (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::ControlTypeProperty, [System.Windows.Automation.ControlType]::Button)),
            (New-Object System.Windows.Automation.PropertyCondition([System.Windows.Automation.AutomationElement]::NameProperty, $name)))
          $b = $el.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $c)
          if ($b) { $b.GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke(); break }
        }
      } catch {}
      [Win]::Key($f.Hwnd, 0x1B)
    }
  } catch {
    Log "SMARTPOS|SetUp|ERROR|$($_.Exception.Message)"
  }
} else {
  Log 'SMARTPOS|SetUp|ERROR|button not found by Name=Set-Up'
}

Log '=== done ==='
