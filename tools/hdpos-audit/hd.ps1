# Helper loader for the original HDPOS app. Dot-source: . hd.ps1
$script:Tools = Split-Path -Parent $MyInvocation.MyCommand.Path
if (-not ('HD' -as [type])) { Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition ([IO.File]::ReadAllText("$script:Tools\hd.cs.txt")) }
[void][System.Reflection.Assembly]::LoadWithPartialName('Accessibility')
if (-not ('Msaa' -as [type])) { Add-Type -ReferencedAssemblies Accessibility -TypeDefinition ([IO.File]::ReadAllText("$script:Tools\msaa.cs.txt")) }
$script:Audit = 'F:\HDPOS_Files\HDPOS_Investigation\button_audit'

function Get-HdProc { Get-Process HDPOSsmartV2.SA -ErrorAction Stop | Select-Object -First 1 }
function Get-HdMain { [int64](Get-HdProc).MainWindowHandle }

# Parse the pipe lines into objects
function ConvertFrom-Top($lines) { foreach ($l in $lines) { $p = $l.Split('|'); $r = $p[3].Split(','); [pscustomobject]@{ Hwnd = [int64]$p[0]; Class = $p[1]; Text = $p[2]; L = [int]$r[0]; T = [int]$r[1]; R = [int]$r[2]; B = [int]$r[3]; En = $p[4] } } }
function ConvertFrom-Kids($lines) { foreach ($l in $lines) { $p = $l.Split('|'); $r = $p[4].Split(','); [pscustomobject]@{ Hwnd = [int64]$p[0]; Parent = [int64]$p[1]; Class = ($p[2] -replace 'WindowsForms10\.', '' -replace '\.app\.0\.[0-9a-f_a-z]+$', ''); Text = $p[3]; L = [int]$r[0]; T = [int]$r[1]; R = [int]$r[2]; B = [int]$r[3]; W = [int]$r[2] - [int]$r[0]; H = [int]$r[3] - [int]$r[1]; En = $p[5]; Vis = $p[6]; Kind = $p[7] } } }

function Get-HdTop { ConvertFrom-Top ([HD]::Top([uint32](Get-HdProc).Id)) }
function Get-HdKids([int64]$h) { ConvertFrom-Kids ([HD]::Kids($h)) | Where-Object { $_.Vis -eq 'vis' } }

# Active top-most window of the app = the last dialog if any, else main
function Get-HdFront { $t = @(Get-HdTop | Where-Object { $_.Class -notmatch 'IME|MSCTF|tooltip' }); $main = Get-HdMain; $d = $t | Where-Object { $_.Hwnd -ne $main } | Select-Object -First 1; if ($d) { $d } else { $t | Where-Object { $_.Hwnd -eq $main } } }

function Save-HdShot([int64]$h, [string]$path) { New-Item -ItemType Directory -Force (Split-Path $path) | Out-Null; [HD]::Shot($h, $path) }
function Invoke-HdClick([int64]$h, [switch]$Mouse) { [HD]::Click($h, [bool]$Mouse) }
function Send-HdKey([int64]$h, [int]$vk, [switch]$Alt, [switch]$Ctrl) { [HD]::Key($h, $vk, [bool]$Alt, [bool]$Ctrl) }
function Send-HdText([int64]$h, [string]$t) { [HD]::Chr($h, $t) }

# Close every dialog above main with Esc then (if still there) a posted WM_CLOSE-like Alt+F4 is NOT used; Esc only.
function Close-HdDialogs { for ($i = 0; $i -lt 6; $i++) { $main = Get-HdMain; $d = @(Get-HdTop | Where-Object { $_.Hwnd -ne $main -and $_.Class -notmatch 'IME|MSCTF|tooltip' }); if (-not $d) { return }; [HD]::Key($d[0].Hwnd, 0x1B); Start-Sleep -Milliseconds 700 } }

# ToolStrip tiles in a window: scan Window.8 children for MSAA push-button items
function Get-HdTiles([int64]$win) {
    foreach ($pane in (Get-HdKids $win | Where-Object { $_.Class -match 'Window\.8' })) {
        $items = @([Msaa]::Items($pane.Hwnd) | ForEach-Object { $q = $_.Split('|'); [pscustomobject]@{ Strip = $pane.Hwnd; Idx = [int]$q[0]; Name = $q[1]; Role = [int]$q[2]; State = [int]$q[3]; Rect = $q[4]; PL = $pane.L; PT = $pane.T } })
        $tiles = @($items | Where-Object { $_.Role -eq 43 -and $_.Name })
        if ($tiles.Count -ge 1) { foreach ($t in $tiles) { $r = $t.Rect.Split(',') | ForEach-Object { [int]$_ }; $t | Add-Member Cx ($r[0] + [int]($r[2] / 2) - $pane.L) -PassThru | Add-Member Cy ($r[1] + [int]($r[3] / 2) - $pane.T) -PassThru | Add-Member Disabled ([bool]($t.State -band 1)) -PassThru } }
    }
}
function Invoke-HdTile($tile) { [HD]::Mouse($tile.Strip, $tile.Cx, $tile.Cy, $false, $false) }