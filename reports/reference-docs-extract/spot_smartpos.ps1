# Window-targeted SmartPOS spot check. Does not drive the original app.
$ErrorActionPreference = "Stop"
$root = "F:\work\SaaS\SmartPOSv1\SmartPOSv1"
$out = Join-Path $root "reports\reference-docs-extract\spot"
New-Item -ItemType Directory -Force -Path $out | Out-Null
Add-Type -TypeDefinition (Get-Content (Join-Path $root "tools\hdpos-audit\win.cs.txt") -Raw) -ReferencedAssemblies System.Drawing
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes

$exe = Join-Path $root "bin\Debug\net8.0-windows\SmartPOSv1.exe"
$wd = Split-Path $exe
$p = Start-Process -FilePath $exe -WorkingDirectory $wd -PassThru
$deadline = (Get-Date).AddSeconds(25)
$hwnd = [IntPtr]::Zero
do {
    Start-Sleep -Milliseconds 400
    $p.Refresh()
    $hwnd = $p.MainWindowHandle
} while ($hwnd -eq [IntPtr]::Zero -and (Get-Date) -lt $deadline -and -not $p.HasExited)

if ($hwnd -eq [IntPtr]::Zero) {
    "FAIL no main window pid=$($p.Id) exited=$($p.HasExited)"
    if (-not $p.HasExited) { $p.Kill() }
    exit 1
}

function Windows-Now { [Win]::Windows([uint32]$p.Id) }
function Shot([long]$h, [string]$name) { [Win]::Shot($h, (Join-Path $out $name)) }

$h = $hwnd.ToInt64()
[Win]::Focus($h)
Start-Sleep -Milliseconds 800
Shot $h "01_main.png"
"MAIN|$($p.MainWindowTitle)|$h"
Windows-Now | ForEach-Object { "WIN|$_" }

# F1 shortcuts
[Win]::Key($h, 0x70)
Start-Sleep -Milliseconds 700
Windows-Now | ForEach-Object { "AFTER_F1|$_" }
$dlg = Windows-Now | Where-Object { $_ -notmatch "\|$" -and $_ -notmatch [regex]::Escape("$h|") }
foreach ($row in (Windows-Now)) {
    $parts = $row.Split("|", 2)
    if ([int64]$parts[0] -ne $h) { Shot ([int64]$parts[0]) "02_after_f1.png"; "SHOT_F1|$row" }
}

# dismiss dialog with posted Esc
$target = $h
foreach ($row in (Windows-Now)) {
    $parts = $row.Split("|", 2)
    if ($parts[1] -match "Keyboard") { $target = [int64]$parts[0] }
}
[Win]::Key($target, 0x1B)
Start-Sleep -Milliseconds 400
# OK if still open
foreach ($row in (Windows-Now)) {
    $parts = $row.Split("|", 2)
    if ($parts[1] -match "Keyboard") { [Win]::Key([int64]$parts[0], 0x0D); Start-Sleep -Milliseconds 300 }
}

# F12 offer panel
[Win]::Focus($h)
[Win]::Key($h, 0x7B)
Start-Sleep -Milliseconds 500
Shot $h "03_after_f12.png"
Windows-Now | ForEach-Object { "AFTER_F12|$_" }

# F8 empty bill
[Win]::Key($h, 0x77)
Start-Sleep -Milliseconds 600
Windows-Now | ForEach-Object { "AFTER_F8|$_" }
foreach ($row in (Windows-Now)) {
    $parts = $row.Split("|", 2)
    if ([int64]$parts[0] -ne $h) { Shot ([int64]$parts[0]) "04_after_f8.png"; "SHOT_F8|$row" }
}
foreach ($row in (Windows-Now)) {
    $parts = $row.Split("|", 2)
    if ([int64]$parts[0] -ne $h) { [Win]::Key([int64]$parts[0], 0x0D) }
}
Start-Sleep -Milliseconds 300

# UIA names on main
$rootEl = [System.Windows.Automation.AutomationElement]::FromHandle($hwnd)
$walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker
function Dump($el, $depth) {
    if ($null -eq $el -or $depth -gt 4) { return }
    $n = $el.Current.Name
    $ct = $el.Current.ControlType.ProgrammaticName
    if ($n) { "UIA|$depth|$ct|$n" }
    $c = $walker.GetFirstChild($el)
    while ($c) { Dump $c ($depth+1); $c = $walker.GetNextSibling($c) }
}
Dump $rootEl 0 | Select-Object -First 80

# close SmartPOS
[Win]::PostMessage($hwnd, 0x10, [IntPtr]::Zero, [IntPtr]::Zero) | Out-Null
Start-Sleep -Seconds 2
if (-not $p.HasExited) { $p.CloseMainWindow() | Out-Null; Start-Sleep -Seconds 2 }
if (-not $p.HasExited) { $p.Kill(); "KILLED" } else { "CLOSED" }
Get-ChildItem $out | Select-Object Name, Length
