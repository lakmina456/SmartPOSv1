# 21 Pictorial Billing

- **Id:** T21
- **Parent:** Main billing
- **Source note:** `behaviour_map/21_Pictorial_Billing/` OLD_NOTE
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run

## Behaviour map README (copied, not re-verified)

# 21 Pictorial Billing

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Pictorial Billing**  
Primary window: **Pictorial Billing**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=False|Cx=665|Cy=23
OPENED|Pictorial Billing
CLICK|Search|STAY|Pictorial Billing
CLICK|Apply|STAY|Pictorial Billing
CLICK|...|OPENS|Category Tree Manager|MSG|Total Records : 1 || Available Fields : || Selected Order :
CLICK|...|OPENS|Item Manager|MSG|Next Page || Showing "20" Records || Category || Select Category Tree :
CLICK|...|OPENS|Customer Manager|MSG|Next Page || Showing "6" Records || Days || Total Records : 0 || Collections
CLICK|...|OPENS|Employee Manager|MSG|Total Records : 2
CLICK|Cancel Invoice   F10|STAY|Pictorial Billing
CLICK|Change Price   F3|OPENS|Information|MSG|There is no item to Change the Price.
CLICK|Pick   Held Invoice F7|OPENS|Error|MSG|There are no held invoices.
CLICK|Hold   Invoice   F6|OPENS|Information|MSG|There is no invoice in progress.
CLICK|Remove Item    F4|OPENS|Information|MSG|There is no item to remove.
CLICK|Change Quantity   F2|OPENS|Information|MSG|There is no item to Change the Quantity.
CLICK|Keep this window open for next bill|STAY|Pictorial Billing
CLICK||STAY|Pictorial Billing
TILE|tsbShowHierarchyFilter|OPENS|Pictorial Billing|MSG|TEST_Demo Biscuit 100g || TEST_Gift Card 500 || TEST_Loose Rice 1kg || TEST_Service Charge || 24 Letter Mantra Organic Corn Flakes || 24 Letter Mantra Organic Multigrain Flakes || 24 Letter Mantra Organic Mustard Big || 24 Letter Mantra Rice Flour 1 Kg || Aashirvad Aata with Multigrains || Aashirvad Whole Wheat Atta 5Kg
TILE|Show Categories by level|OPENS|Pictorial Billing|MSG|TEST_Demo Biscuit 100g || TEST_Gift Card 500 || TEST_Loose Rice 1kg || TEST_Service Charge || 24 Letter Mantra Organic Corn Flakes || 24 Letter Mantra Organic Multigrain Flakes || 24 Letter Mantra Organic Mustard Big || 24 Letter Mantra Rice Flour 1 Kg || Aashirvad Aata with Multigrains || Aashirvad Whole Wheat Atta 5Kg
TILE|Refresh Filters|OPENS|Pictorial Billing|MSG|TEST_Demo Biscuit 100g || TEST_Gift Card 500 || TEST_Loose Rice 1kg || TEST_Service Charge || 24 Letter Mantra Organic Corn Flakes || 24 Letter Mantra Organic Multigrain Flakes || 24 Letter Mantra Organic Mustard Big || 24 Letter Mantra Rice Flour 1 Kg || Aashirvad Aata with Multigrains || Aashirvad Whole Wheat Atta 5Kg
TILE|Unselect All|OPENS|Pictorial Billing|MSG|TEST_Demo Biscuit 100g || TEST_Gift Card 500 || TEST_Loose Rice 1kg || TEST_Service Charge || 24 Letter Mantra Organic Corn Flakes || 24 Letter Mantra Organic Multigrain Flakes || 24 Letter Mantra Organic Mustard Big || 24 Letter Mantra Rice Flour 1 Kg || Aashirvad Aata with Multigrains || Aashirvad Whole Wheat Atta 5Kg
TILE|Sales Invoice|OPENS|Sales Invoice Manager|MSG|Next Page || Showing "12" Records || Show Invoices Only : || To Date : || From Date :
TILE|Invoice Estimate|OPENS|Invoice Estimate Manager|MSG|Total Records : 0 || To Date : || From Date :
SKIP_TILE|Print Invoice As Token
TILE|Sales Return|OPENS|Sales Return Manager|MSG|Total Records : 4 || To Date : || From Date :
FINAL|HDPOS Smart V2
```

## Open inventory (if captured)

```
WINDOW=Pictorial Billing
CTRL|Window.8||en=en|L=460|T=177|W=720|H=700|
CTRL|Window.8||en=en|L=460|T=177|W=720|H=700|
CTRL|Window.8||en=en|L=660|T=177|W=3|H=700|
CTRL|Window.8||en=en|L=660|T=177|W=520|H=700|
CTRL|Window.8||en=en|L=661|T=225|W=518|H=651|
CTRL|Window.8||en=en|L=661|T=225|W=518|H=651|
CTRL|Window.8||en=en|L=661|T=262|W=518|H=1|
CTRL|Window.8||en=en|L=661|T=262|W=518|H=577|
CTRL|Window.8||en=en|L=665|T=266|W=106|H=156|
CTRL|Window.8||en=en|L=670|T=271|W=96|H=146|
CTRL|Window.8||en=en|L=673|T=274|W=90|H=111|
CTRL|STATIC||en=en|L=673|T=385|W=90|H=29| TEST_Demo Biscuit 100g
CTRL|Window.8||en=en|L=777|T=266|W=106|H=156|
CTRL|Window.8||en=en|L=782|T=271|W=96|H=146|
CTRL|Window.8||en=en|L=785|T=274|W=90|H=111|
CTRL|STATIC||en=en|L=785|T=385|W=90|H=29| TEST_Gift Card 500
CTRL|Window.8||en=en|L=889|T=266|W=106|H=156|
CTRL|Window.8||en=en|L=894|T=271|W=96|H=146|
CTRL|Window.8||en=en|L=897|T=274|W=90|H=111|
CTRL|STATIC||en=en|L=897|T=385|W=90|H=29| TEST_Loose Rice 1kg
CTRL|Window.8||en=en|L=1001|T=266|W=106|H=156|
CTRL|Window.8||en=en|L=1006|T=271|W=96|H=146|
CTRL|Window.8||en=en|L=1009|T=274|W=90|H=111|
CTRL|STATIC||en=en|L=1009|T=385|W=90|H=29| TEST_Service Charge
CTRL|Window.8||en=en|L=665|T=428|W=106|H=156|
CTRL|Window.8||en=en|L=670|T=433|W=96|H=146|
CTRL|Window.8||en=en|L=673|T=436|W=90|H=111|
CTRL|STATIC||en=en|L=673|T=547|W=90|H=29|24 Letter Mantra Organic Corn Flakes
CTRL|Window.8||en=en|L=777|T=428|W=106|H=156|
CTRL|Window.8||en=en|L=782|T=433|W=96|H=146|
CTRL|Window.8||en=en|L=785|T=436|W=90|H=111|
CTRL|STATIC||en=en|L=785|T=547|W=90|H=29|24 Letter Mantra Organic Multigrain Flakes
CTRL|Window.8||en=en|L=889|T=428|W=106|H=156|
CTRL|Window.8||en=en|L=894|T=433|W=96|H=146|
CTRL|Window.8||en=en|L=897|T=436|W=90|H=111|
CTRL|STATIC||en=en|L=897|T=547|W=90|H=29|24 Letter Mantra Organic Mustard Big
CTRL|Window.8||en=en|L=1001|T=428|W=106|H=156|
CTRL|Window.8||en=en|L=1006|T=433|W=96|H=146|
CTRL|Window.8||en=en|L=1009|T=436|W=90|H=111|
CTRL|STATIC||en=en|L=1009|T=547|W=90|H=29|24 Letter Mantra Rice Flour 1 Kg
CTRL|Window.8||en=en|L=661|T=839|W=518|H=37|
CTRL|Window.8||en=en|L=661|T=839|W=518|H=37|
CTRL|STATIC||en=en|L=889|T=844|W=66|H=13|Next Page
CTRL|STATIC||en=en|L=865|T=861|W=110|H=15|Showing "8" Records
CTRL|Window.8||en=en|L=661|T=225|W=518|H=37|
CTRL|Window.8||en=en|L=661|T=225|W=184|H=37|
CTRL|Window.8||en=en|L=661|T=227|W=180|H=32|
CTRL|STATIC||en=en|L=667|T=236|W=62|H=13|Display By :
CTRL|COMBOBOX||en=en|L=731|T=232|W=105|H=21|Default
CTRL|Window.8||en=en|L=845|T=225|W=334|H=37|
CTRL|STATIC||en=en|L=854|T=236|W=33|H=13|Size :
CTRL|COMBOBOX||en=en|L=892|T=232|W=77|H=21|Default
CTRL|BUTTON|push|en=en|L=1100|T=232|W=75|H=
