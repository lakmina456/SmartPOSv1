. "$PSScriptRoot\audit.ps1"

# Patch: allow probes to screenshot a dialog (not main) when nothing new opens.
function Invoke-HdProbe2 {
    param([string]$Screen, [string]$Name, [scriptblock]$Act, [int64]$Target, [int]$WaitMs = 2200)
    $main = Get-HdMain
    $before = @(Get-HdTop | ForEach-Object { $_.Hwnd })
    $how = & $Act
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
    $rec = [ordered]@{ screen = $Screen; n = $n; control = $Name; how = "$how"; newWindows = @(); mainShot = ''; texts = @() }
    foreach ($w in $new) {
        $f = "{0}_{1}__{2}.png" -f $n, (Safe $Name), (Safe ($(if ($w.Text) { $w.Text } else { 'window' })))
        Save-HdShot $w.Hwnd (Join-Path $dir $f)
        $rec.newWindows += [ordered]@{ title = $w.Text; class = $w.Class; rect = "$($w.L),$($w.T),$($w.R),$($w.B)"; hwnd = $w.Hwnd; shot = $f; controls = @(Get-HdTexts $w.Hwnd) }
    }
    if (-not $new) {
        Start-Sleep -Milliseconds 600
        $tg = $(if ($Target -and (Get-HdTop | Where-Object { $_.Hwnd -eq $Target })) { $Target } else { $main })
        $f = "{0}_{1}__after.png" -f $n, (Safe $Name); Save-HdShot $tg (Join-Path $dir $f); $rec.mainShot = $f
        $rec.texts = @(Get-HdTexts $tg)
    }
    $obj = [pscustomobject]$rec
    ($obj | ConvertTo-Json -Depth 6 -Compress) | Add-Content -Path (Join-Path $script:LogRoot ((Safe $Screen) + '.jsonl')) -Encoding utf8
    $obj
}

# Close every window above $Keep (by No/Cancel/Close/OK captions, else Esc). Returns $true when $Keep is on top.
function Close-HdAbove([int64]$Keep) {
    for ($i = 0; $i -lt 8; $i++) {
        $all = @(Get-HdTop | Where-Object { $_.Class -notmatch 'IME|MSCTF' })
        $top = $all | Select-Object -First 1
        if (-not $top -or $top.Hwnd -eq $Keep) { return $true }
        if (-not ($all | Where-Object { $_.Hwnd -eq $Keep })) { return $false }
        $h = $top.Hwnd
        $btns = @(Get-HdKids $h | Where-Object { $_.Kind -eq 'push' -and $_.En -eq 'en' })
        $pick = $null
        foreach ($rx in '^&?(No|Do Nothing)$', '^&?Cancel', '^&?Close', '^&?Exit', '^&?Go\s*Back', '^&?OK$', '^&?Ok') { $pick = $btns | Where-Object { $_.Text -match $rx } | Select-Object -First 1; if ($pick) { break } }
        if ($pick) { [HD]::Click($pick.Hwnd) | Out-Null } else { [HD]::Key($h, 0x1B) }
        Start-Sleep -Milliseconds 900
        $t2 = Get-HdTop | Where-Object { $_.Class -notmatch 'IME|MSCTF' } | Select-Object -First 1
        if ($t2 -and $t2.Hwnd -eq $h) { [HD]::Key($h, 0x1B); Start-Sleep -Milliseconds 700 }
    }
    return $false
}

# Controls that would change/destroy data when clicked blindly. They are listed, not clicked.
$script:Skip = '^&?(Delete|Remove|Yes|Backup|Restore|Load Sample|Clear All|Reset|Purge|Cancel Invoice)|Save|Estimate|Post|Approve|Finali[sz]e|Print|Email|Send|SMS'
# Accept-type buttons: clicked only with -Accept (used on empty forms to capture validation text)
$script:Accept = '^&?(OK|Change|Select|Add|Update|Apply|Set)\b|\(F8\)'
$script:Closers = '^&?(Cancel|Close|Exit|Go\s*Back|Do Nothing|No)\b'

function Get-HdWindowControls([int64]$h) {
    $out = @()
    foreach ($b in (Get-HdKids $h | Where-Object { $_.Kind -match '^(push|check|radio|tri)' })) {
        $out += [pscustomobject]@{ Type = 'button'; Name = ($b.Text -replace '\s+', ' ').Trim(); Hwnd = $b.Hwnd; Kind = $b.Kind; Dis = ($b.En -eq 'DIS'); Strip = 0; Cx = 0; Cy = 0; T = $b.T; L = $b.L }
    }
    foreach ($t in @(Get-HdTiles $h)) {
        $out += [pscustomobject]@{ Type = 'tile'; Name = $t.Name; Hwnd = 0; Kind = 'tile'; Dis = $t.Disabled; Strip = $t.Strip; Cx = $t.Cx; Cy = $t.Cy; T = 0; L = $t.Cx }
    }
    $out
}

function Invoke-HdCrawl {
    param([string]$Screen, [int64]$Win, [scriptblock]$Reopen, [switch]$Accept, [string]$ExtraSkip = '', [switch]$NoCloseLast, [int]$Depth = 2)
    $skip = if ($ExtraSkip) { "$script:Skip|$ExtraSkip" } else { $script:Skip }
    $inv = @(Get-HdWindowControls $Win)
    "== $Screen : $($inv.Count) controls"
    # window-level shot + inventory
    $dir = Join-Path $script:ShotRoot (Safe $Screen); New-Item -ItemType Directory -Force $dir | Out-Null
    Save-HdShot $Win (Join-Path $dir '000_window_open.png')
    $inv | ForEach-Object { "{0}{1}|{2}|{3}" -f $_.Type, $(if ($_.Dis) { '[DISABLED]' } else { '' }), $_.Kind, $_.Name } | Set-Content (Join-Path $script:LogRoot ((Safe $Screen) + '.inventory.txt')) -Encoding utf8
    $closers = @(); $normal = @()
    foreach ($c in $inv) { if ($c.Name -match $script:Closers) { $closers += $c } else { $normal += $c } }
    foreach ($c in ($normal + $closers)) {
        $label = "$($c.Type): $($c.Name)"; if (-not $c.Name) { $label = "$($c.Type) @" + $(if ($c.Type -eq 'tile') { "$($c.Cx),$($c.Cy)" } else { "$($c.L),$($c.T)" }) }
        if ($c.Dis) { $null = Invoke-HdProbe2 -Screen $Screen -Name "$label (disabled)" -Target $Win -Act { 'disabled: not clickable' }; "  [disabled] $label"; continue }
        if ($c.Name -match $skip -or (-not $Accept -and $c.Name -match $script:Accept -and $c.Type -eq 'button' -and $c.Name -notmatch $script:Closers)) {
            $null = Invoke-HdProbe2 -Screen $Screen -Name "$label (NOT CLICKED: persists/destructive)" -Target $Win -Act { 'listed only' } -WaitMs 100; "  [skipped ] $label"; continue
        }
        if (-not (Get-HdTop | Where-Object { $_.Hwnd -eq $Win })) { if ($Reopen) { $Win = & $Reopen; if (-not $Win) { "  !! window lost; stop"; return } } else { "  !! window gone; stop"; return } }
        $cc = $c
        $act = if ($cc.Type -eq 'tile') { { [HD]::Mouse($cc.Strip, $cc.Cx, $cc.Cy, $false, $false) }.GetNewClosure() } else { { [HD]::Click($cc.Hwnd) }.GetNewClosure() }
        $r = Invoke-HdProbe2 -Screen $Screen -Name $label -Act $act -Target $Win
        $line = "  [{0}] {1}" -f $r.n, $label
        if ($r.newWindows.Count) { foreach ($w in $r.newWindows) { $line += " -> '$($w.title)'"; $w.controls | Where-Object { $_ -match "^STATIC:'.{6,}" } | Select-Object -First 3 | ForEach-Object { $line += " {$_}" } } } else { $line += " -> (no new window)" }
        $line
        if ($Depth -gt 1 -and $r.newWindows.Count) {
            $nw = $r.newWindows[0]
            if ($nw.title -notmatch 'Information|Error|Confirm|Warning|Message|Save As|Open' -and $nw.controls.Count -ge 4 -and (Get-HdTop | Where-Object { $_.Hwnd -eq $nw.hwnd })) {
                $actC = $act
                $reopenChild = { $b4 = @(Get-HdTop | % Hwnd); & $actC | Out-Null; Start-Sleep -Milliseconds 1800; $x = Get-HdTop | Where-Object { $_.Hwnd -notin $b4 -and $_.Class -notmatch 'IME|MSCTF' } | Select-Object -First 1; if ($x) { $x.Hwnd } else { 0 } }.GetNewClosure()
                Invoke-HdCrawl -Screen ("$Screen > " + $nw.title) -Win ([int64]$nw.hwnd) -Reopen $reopenChild -NoCloseLast -Depth ($Depth - 1)
            }
        }
        $alive = Close-HdAbove $Win
        if (-not $alive) { "  .. window closed by '$($c.Name)'"; if ($Reopen) { $Win = & $Reopen; if (-not $Win) { "  !! cannot reopen; stop"; return } } else { return } }
    }
    $null = Close-HdAbove $Win
    if (-not $NoCloseLast) { $null = Close-HdAbove (Get-HdMain) }
}

function Open-ByTile([string]$name) {
    $m = Get-HdMain; $t = Get-HdTiles $m | Where-Object { $_.Name -like "$name*" } | Select-Object -First 1
    if (-not $t) { return 0 }
    $before = @(Get-HdTop | % Hwnd); [HD]::Mouse($t.Strip, $t.Cx, $t.Cy, $false, $false) | Out-Null
    Start-Sleep -Milliseconds 1500
    for ($i = 0; $i -lt 10; $i++) { $n = Get-HdTop | Where-Object { $_.Hwnd -notin $before -and $_.Class -notmatch 'IME|MSCTF' } | Select-Object -First 1; if ($n -and $n.Text -notmatch 'Initializing|Loading') { Start-Sleep -Milliseconds 700; return $n.Hwnd }; Start-Sleep -Milliseconds 700 }
    return 0
}
function Open-ByButton([string]$rx) {
    $m = Get-HdMain; $b = Get-HdKids $m | Where-Object { $_.Kind -eq 'push' -and $_.Text -match $rx } | Select-Object -First 1
    if (-not $b) { return 0 }
    $before = @(Get-HdTop | % Hwnd); [HD]::Click($b.Hwnd) | Out-Null
    for ($i = 0; $i -lt 12; $i++) { Start-Sleep -Milliseconds 700; $n = Get-HdTop | Where-Object { $_.Hwnd -notin $before -and $_.Class -notmatch 'IME|MSCTF' } | Select-Object -First 1; if ($n -and $n.Text -notmatch 'Initializing|Loading') { Start-Sleep -Milliseconds 700; return $n.Hwnd } }
    return 0
}
