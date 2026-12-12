# Turns the raw crawl logs (button_audit\_log\*.jsonl) into one markdown note per screen plus INDEX.md.
# Output goes next to the screenshots, in F:\HDPOS_Files\HDPOS_Investigation\button_audit\.
# Run any time; it is safe to re-run (it overwrites the generated .md files only).
param([string]$Root = 'F:\HDPOS_Files\HDPOS_Investigation\button_audit')

$enc = New-Object System.Text.UTF8Encoding($false)
$logDir = Join-Path $Root '_log'
$index = New-Object System.Collections.Generic.List[string]
$index.Add('# Original HDPOS Smart V2: button-by-button audit')
$index.Add('')
$index.Add('Generated from live runs of `C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe` by `tools/hdpos-audit/` in the SmartPOS repo.')
$index.Add('Each row is one control that was clicked (or listed only, when clicking would write to the original database).')
$index.Add('')
$index.Add('| Screen note | Controls recorded |')
$index.Add('|---|---|')

function Clean([string]$s) { ($s -replace '\|', '/' -replace "`r?`n", ' ').Trim() }
function Pretty($c) {
    # "STATIC:'text'" -> text ; "BUTTON:'&OK'" -> [OK]
    if ($c -match "^STATIC:'(.*)'$") { return $Matches[1] }
    if ($c -match "^BUTTON:'(.*)'$") { return '[' + ($Matches[1] -replace '&', '') + ']' }
    if ($c -match "^EDIT:'(.*)'(\[disabled\])?$") { return 'field=' + $Matches[1] + $Matches[2] }
    return $c
}

foreach ($log in Get-ChildItem $logDir -Filter *.jsonl | Sort-Object Name) {
    $base = $log.BaseName
    $recs = @(Get-Content $log.FullName -Encoding utf8 | Where-Object { $_.Trim() } | ForEach-Object { $_ | ConvertFrom-Json })
    if (-not $recs.Count) { continue }
    $title = $recs[0].screen
    $md = New-Object System.Collections.Generic.List[string]
    $md.Add("# $title")
    $md.Add('')
    $md.Add("Records: $($recs.Count). Screenshots: ``screenshots/$base/``.")
    $inv = Join-Path $logDir "$base.inventory.txt"
    if (Test-Path $inv) {
        $md.Add('')
        $md.Add('## Control inventory (what the window contains)')
        $md.Add('')
        $md.Add('```')
        foreach ($l in Get-Content $inv -Encoding utf8) { $md.Add($l) }
        $md.Add('```')
    }
    $md.Add('')
    $md.Add('## What happens when each control is clicked')
    $md.Add('')
    $md.Add('| # | Control | Result | Screenshot |')
    $md.Add('|---|---|---|---|')
    foreach ($r in $recs) {
        $res = New-Object System.Collections.Generic.List[string]
        $shots = New-Object System.Collections.Generic.List[string]
        foreach ($w in @($r.newWindows)) {
            $body = (@($w.controls) | ForEach-Object { Pretty $_ } | Where-Object { $_ } | Select-Object -First 14) -join '; '
            $res.Add("Opens **$(Clean $w.title)**: $(Clean $body)")
            if ($w.shot) { $shots.Add("![]($base/$($w.shot))") }
        }
        if (-not @($r.newWindows).Count) {
            if ($r.how -eq 'listed only') { $res.Add('Not clicked (it saves or deletes data in the original). See the notes in the investigation report.') }
            elseif ($r.mainChanged) { $res.Add('Main window changed (see screenshot).') }
            else { $res.Add('No window opened, nothing visible changed.') }
        }
        if ($r.mainShot) { $shots.Add("![]($base/$($r.mainShot))") }
        $md.Add("| $($r.n) | $(Clean $r.control) | $(Clean ($res -join ' / ')) | $($shots -join ' ') |")
    }
    $out = Join-Path $Root "screenshots\$base.md"
    [IO.File]::WriteAllText($out, ($md -join "`r`n"), $enc)
    $index.Add("| [$title](screenshots/$base.md) | $($recs.Count) |")
}
[IO.File]::WriteAllText((Join-Path $Root 'INDEX.md'), ($index -join "`r`n"), $enc)
"wrote $($index.Count - 7) screen notes + INDEX.md in $Root"
