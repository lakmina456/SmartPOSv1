. "$PSScriptRoot\crawl.ps1"
$main = Get-HdMain
# ---- item-dependent dialogs (invoice has 1 item) ----
$S='03 Dialog - Change Item Quantity';        $w = Open-ByButton 'Change\s+Quantity';        if ($w) { Invoke-HdCrawl -Screen $S -Win $w -Accept -Reopen { Open-ByButton 'Change\s+Quantity' } }
$S='04 Dialog - Change Price (F3)';           $w = Open-ByTile 'Change Item Price';          if ($w) { Invoke-HdCrawl -Screen $S -Win $w -Reopen { Open-ByTile 'Change Item Price' } }
$S='05 Dialog - Invoice Item Price (Purchase Price)'; $w = Open-ByTile 'Show Purchase Price'; if ($w) { Invoke-HdCrawl -Screen $S -Win $w -Reopen { Open-ByTile 'Show Purchase Price' } }
$S='06 Dialog - Spot Discount Details';       $w = Open-ByTile 'Add Spot Discount';          if ($w) { Invoke-HdCrawl -Screen $S -Win $w -Reopen { Open-ByTile 'Add Spot Discount' } }
$S='07 Dialog - Item Stock Details (Show Stock)'; $w = Open-ByButton 'Show\s+Stock';        if ($w) { Invoke-HdCrawl -Screen $S -Win $w -Reopen { Open-ByButton 'Show\s+Stock' } }
$S='08 Dialog - Pay Now (F8)';                $w = Open-ByButton '^Pay\s+Now';               if ($w) { Invoke-HdCrawl -Screen $S -Win $w -Reopen { Open-ByButton '^Pay\s+Now' } }
"top windows: " + ((Get-HdTop | % Text) -join ' | ')
