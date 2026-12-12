# Audit engine for the ORIGINAL HDPOS app. Window-targeted only (posted messages + PrintWindow).
. "$PSScriptRoot\hd.ps1"
$script:ShotRoot = "$script:Audit\screenshots"
$script:LogRoot  = "$script:Audit\_log"
New-Item -ItemType Directory -Force $script:ShotRoot, $script:LogRoot | Out-Null
$script:Counter = @{}

function Safe([string]$s) { ($s -replace '[^A-Za-z0-9]+', '_').Trim('_') }

function Get-HdTexts([int64]$h) {
    $k = Get-HdKids $h
    $lines = foreach ($c in ($k | Sort-Object T, L)) {
        if ($c.Class -match 'Window\.8$' -and -not $c.Text) { continue }
        $t = ($c.Text -replace '\s+', ' ').Trim()
        if ($c.Class -match 'STATIC|BUTTON|EDIT|COMBO|CHECK|LISTBOX|SysTab|SysListView|SCROLLBAR|Window') {
            "{0}{1}{2}" -f $c.Class, $(if ($t) { ":'$t'" } else { '' }), $(if ($c.En -eq 'DIS') { '[disabled]' } else { '' })
        }
    }
    $lines
}

# Returns the list of NEW top-level windows after running $act.
function Invoke-HdProbe {
    param([string]$Screen, [string]$Name, [scriptblock]$Act, [string]$How = '', [int]$WaitMs = 2500, [switch]$NoMainShot)
    $main = Get-HdMain
    $before = @(Get-HdTop | ForEach-Object { $_.Hwnd })
    $mainTitleBefore = (Get-HdTop | Where-Object { $_.Hwnd -eq $main }).Text
    $how = & $Act
    if (-not $How) { $How = "$how" }
    $deadline = (Get-Date).AddMilliseconds($WaitMs); $new = @()
    do { Start-Sleep -Milliseconds 250; $new = @(Get-HdTop | Where-Object { $_.Hwnd -notin $before -and $_.Class -notmatch 'IME|MSCTF' }) } while (-not $new -and (Get-Date) -lt $deadline)
    if ($new) {
        $prev = ''
        for ($i = 0; $i -lt 14; $i++) {
            Start-Sleep -Milliseconds 700
            $new = @(Get-HdTop | Where-Object { $_.Hwnd -notin $before -and $_.Class -notmatch 'IME|MSCTF' })
            $sig = ($new | ForEach-Object { $_.Hwnd }) -join ','
            $busy = @($new | Where-Object { $_.Text -match 'Initializing|Loading|Please Wait|Processing' }).Count
            if (-not $busy -and $sig -eq $prev -and $new) { break }
            $prev = $sig
        }
    }
    if (-not $script:Counter.ContainsKey($Screen)) { $lf = Join-Path $script:LogRoot ((Safe $Screen) + '.jsonl'); $script:Counter[$Screen] = $(if (Test-Path $lf) { @(Get-Content $lf).Count } else { 0 }) }
    $script:Counter[$Screen]++; $n = '{0:D3}' -f $script:Counter[$Screen]
    $dir = Join-Path $script:ShotRoot (Safe $Screen)
    $rec = [ordered]@{ screen = $Screen; n = $n; control = $Name; how = $How; newWindows = @(); mainChanged = $false; mainShot = ''; texts = @() }
    foreach ($w in $new) {
        $f = "{0}_{1}__{2}.png" -f $n, (Safe $Name), (Safe ($(if ($w.Text) { $w.Text } else { 'window' })))
        Save-HdShot $w.Hwnd (Join-Path $dir $f)
        $rec.newWindows += [ordered]@{ title = $w.Text; class = $w.Class; rect = "$($w.L),$($w.T),$($w.R),$($w.B)"; hwnd = $w.Hwnd; shot = $f; controls = @(Get-HdTexts $w.Hwnd) }
    }
    if (-not $new -and -not $NoMainShot) {
        Start-Sleep -Milliseconds 900; $f = "{0}_{1}__main.png" -f $n, (Safe $Name); Save-HdShot $main (Join-Path $dir $f); $rec.mainShot = $f
    }
    $obj = [pscustomobject]$rec
    ($obj | ConvertTo-Json -Depth 6 -Compress) | Add-Content -Path (Join-Path $script:LogRoot ((Safe $Screen) + '.jsonl')) -Encoding utf8
    $obj
}

# Close the front dialog safely. NEVER presses Enter blindly: picks a button by caption (No / Cancel / Close / OK) else Esc.
function Close-HdFront {
    $main = Get-HdMain
    for ($i = 0; $i -lt 8; $i++) {
        $d = @(Get-HdTop | Where-Object { $_.Hwnd -ne $main -and $_.Class -notmatch 'IME|MSCTF' })
        if (-not $d) { return $true }
        $h = $d[0].Hwnd
        $btns = @(Get-HdKids $h | Where-Object { $_.Kind -eq 'push' -and $_.En -eq 'en' })
        $pick = $null
        foreach ($rx in '^&?(No|Do Nothing)$', '^&?Cancel', '^&?Close', '^&?Exit', '^&?Go\s*Back', '^&?OK$', '^&?Ok') { $pick = $btns | Where-Object { $_.Text -match $rx } | Select-Object -First 1; if ($pick) { break } }
        if ($pick) { [HD]::Click($pick.Hwnd) | Out-Null } else { [HD]::Key($h, 0x1B) }
        Start-Sleep -Milliseconds 900
        $d2 = @(Get-HdTop | Where-Object { $_.Hwnd -ne $main -and $_.Class -notmatch 'IME|MSCTF' })
        if ($d2 -and $d2[0].Hwnd -eq $h) { [HD]::Key($h, 0x1B); Start-Sleep -Milliseconds 700 }
    }
    return $false
}
function Show-HdRec($r) {
    "[{0}] {1} :: {2}" -f $r.n, $r.control, $r.how
    if ($r.newWindows.Count) { foreach ($w in $r.newWindows) { "   -> window '{0}' {1} ({2} controls)" -f $w.title, $w.rect, $w.controls.Count } }
    else { "   -> no new window (main shot: $($r.mainShot))" }
}
