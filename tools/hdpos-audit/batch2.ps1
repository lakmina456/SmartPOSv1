. "$PSScriptRoot\crawl.ps1"
$screens = @(
  @('09 Window - Composite Sales Return',        { Open-ByTile 'Composite Sales Return' }),
  @('10 Window - Cash Register Amount Details',  { Open-ByTile 'Current Cash Register Amount' }),
  @('11 Window - Add New Cash Transfer',         { Open-ByTile 'Cash Register Transfer Document' }),
  @('12 Window - Change Cash Register',          { Open-ByTile 'Change Cash Register' }),
  @('13 Window - Sales Invoice Manager',         { Open-ByTile 'Sales Invoice' }),
  @('14 Window - Sales Return Manager',          { Open-ByTile 'Sales Return' }),
  @('15 Window - Receive Payment',               { Open-ByTile 'Receive Payments' }),
  @('16 Window - Change Business Location',      { Open-ByTile 'Change Business Location' }),
  @('17 Window - Pictorial Billing',             { Open-ByTile 'Pictorial Billing' }),
  @('18 Window - Manage Tool Strip Button',      { $g=(Get-HdKids (Get-HdMain) | ? { $_.Kind -eq 'push' -and -not $_.Text -and $_.W -eq 29 } | select -First 1); $b4=@(Get-HdTop|%Hwnd); [HD]::Click($g.Hwnd)|Out-Null; Start-Sleep 2500; (Get-HdTop | ? { $_.Hwnd -notin $b4 } | select -First 1).Hwnd }),
  @('19 Window - Item Manager (Item Name lookup)', { $m=Get-HdMain; $k=Get-HdKids $m; $b=$k | ? { $_.Kind -eq 'push' -and $_.Text -eq '...' } | Sort-Object T,L | select -First 1; $b4=@(Get-HdTop|%Hwnd); [HD]::Click($b.Hwnd)|Out-Null; Start-Sleep 2500; (Get-HdTop | ? { $_.Hwnd -notin $b4 } | select -First 1).Hwnd }),
  @('20 Window - Hold and Pick Held (no held)',  { 0 })
)
foreach ($s in $screens) {
    $w = & $s[1]
    if (-not $w) { "-- could not open: $($s[0])"; continue }
    $re = $s[1]
    Invoke-HdCrawl -Screen $s[0] -Win $w -Reopen $re -Depth 2
    $null = Close-HdAbove (Get-HdMain)
}
"DONE. top windows: " + ((Get-HdTop | % Text) -join ' | ')
