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
CTRL|BUTTON|push|en=en|L=1100|T=232|W=75|H=22|Search
CTRL|EDIT||en=en|L=973|T=232|W=124|H=20|
CTRL|Window.8||en=en|L=661|T=178|W=518|H=47|
CTRL|Window.8||en=en|L=661|T=178|W=222|H=47|toolStrip1
CTRL|Window.8||en=en|L=883|T=178|W=296|H=47|
CTRL|BUTTON|push|en=en|L=1125|T=185|W=48|H=22|Apply
CTRL|STATIC||en=en|L=886|T=188|W=113|H=13|Select Category Tree :
CTRL|Window.8||en=en|L=999|T=185|W=125|H=23|
CTRL|EDIT||en=en|L=999|T=185|W=99|H=20|Default
CTRL|Window.8||en=en|L=1098|T=185|W=26|H=23|
CTRL|BUTTON|push|en=en|L=1098|T=185|W=26|H=20|...
CTRL|Window.8||en=en|L=460|T=177|W=200|H=700|
CTRL|Window.8||en=en|L=460|T=177|W=200|H=700|
CTRL|Window.8||en=en|L=461|T=203|W=198|H=673|
CTRL|Window.8||en=en|L=467|T=209|W=172|H=122|
CTRL|LISTBOX||en=en|L=467|T=222|W=172|H=109|
CTRL|STATIC||en=en|L=467|T=209|W=49|H=13|Category
CTRL|Window.8||en=en|L=461|T=178|W=198|H=25|
CTRL|Window.8||en=en|L=1180|T=177|W=280|H=700|
CTRL|Window.8||en=en|L=1180|T=275|W=280|H=194|
CTRL|Window.8||en=en|L=1180|T=247|W=280|H=28|
CTRL|Window.8||en=en|L=1248|T=250|W=210|H=21|
CTRL|EDIT||en=en|L=1248|T=250|W=184|H=20|
CTRL|Window.8||en=en|L=1432|T=250|W=26|H=21|
CTRL|BUTTON|push|en=en|L=1432|T=250|W=26|H=20|...
CTRL|STATIC||en=en|L=1183|T=254|W=64|H=13|&Item Name :
CTRL|Window.8||en=en|L=1180|T=469|W=280|H=339|
CTRL|Window.8||en=en|L=1180|T=584|W=280|H=162|
CTRL|Window.8||en=en|L=1180|T=584|W=280|H=162|
CTRL|Window.8||en=en|L=1305|T=689|W=146|H=24|
CTRL|STATIC||en=en|L=1306|T=690|W=144|H=22|0.00
CTRL|Window.8||en=en|L=1446|T=690|W=0|H=22|
CTRL|STATIC||en=en|L=1446|T=695|W=0|H=13|
CTRL|STATIC||en=en|L=1204|T=721|W=79|H=13|Quantity Total :
CTRL|Window.8||en=en|L=1288|T=715|W=164|H=24|
CTRL|STATIC||en=en|L=1289|T=716|W=162|H=22|0
CTRL|Window.8||en=en|L=1451|T=716|W=0|H=22|
CTRL|STATIC||en=en|L=1192|T=644|W=74|H=31|Total :
CTRL|STATIC||en=en|L=1198|T=694|W=97|H=13|Discount Amount  :
CTRL|Window.8||en=en|L=1266|T=644|W=186|H=37|
CTRL|STATIC||en=en|L=1267|T=645|W=184|H=35|0.00
CTRL|Window.8||en=en|L=1445|T=645|W=0|H=35|
CTRL|STATIC||en=en|L=1445|T=654|W=0|H=24|
CTRL|Window.8||en=en|L=1180|T=746|W=280|H=62|
CTRL|Window.8||en=en|L=1288|T=757|W=167|H=22|
CTRL|EDIT||en=en|L=1288|T=757|W=141|H=20|
CTRL|Window.8||en=en|L=1429|T=757|W=26|H=22|
CTRL|BUTTON|push|en=en|L=1429|T=757|W=26|H=20|...
CTRL|STATIC||en=en|L=1226|T=761|W=57|H=13|&Customer :
CTRL|Window.8||en=en|L=1288|T=783|W=167|H=21|
CTRL|EDIT||en=en|L=1288|T=783|W=141|H=20|
CTRL|Window.8||en=en|L=1429|T=783|W=26|H=21|
CTRL|BUTTON|push|en=en|L=1429|T=783|W=26|H=20|...
CTRL|STATIC||en=en|L=1191|T=787|W=92|H=13| &Sales Executive :
CTRL|Window.8||en=en|L=1180|T=469|W=280|H=115|
CTRL|BUTTON|push|en=en|L=1366|T=525|W=86|H=53|Cancel Invoice   F10
CTRL|BUTTON|push|en=en|L=1277|T=471|W=86|H=53|Change Price   F3
CTRL|BUTTON|push|en=en|L=1277|T=526|W=86|H=53|Pick   Held Invoice F7
CTRL|BUTTON|push|en=en|L=1188|T=526|W=86|H=53|Hold   Invoice   F6
CTRL|BUTTON|push|en=en|L=1366|T=471|W=86|H=53|Remove Item    F4
CTRL|BUTTON|push|en=en|L=1188|T=471|W=86|H=53|Change Quantity   F2  
CTRL|Window.8||en=en|L=1180|T=224|W=280|H=23|
CTRL|BUTTON|push|en=en|L=1191|T=227|W=189|H=17|Keep this window open for next bill
CTRL|Window.8||en=en|L=1180|T=177|W=280|H=47|
CTRL|Window.8||en=en|L=1180|T=177|W=179|H=47|toolStrip1
CTRL|Window.8||en=en|L=1423|T=177|W=37|H=47|
CTRL|BUTTON|push|en=en|L=1431|T=179|W=22|H=22|
CTRL|Window.8||en=en|L=1180|T=808|W=280|H=69|
CTRL|BUTTON|push|en=en|L=1390|T=813|W=63|H=59|Save && Print Estimate   (Alt F11)
CTRL|BUTTON|push|en=en|L=1322|T=813|W=63|H=59|Estimate  (F11)
CTRL|BUTTON|push|en=en|L=1255|T=814|W=63|H=58|Pay  Now  (F8)
CTRL|BUTTON|push|en=en|L=1188|T=814|W=63|H=58|Express  Pay  (F5)
TILE|Idx=2|Dis=False|Cx=66|Cy=23|tsbShowHierarchyFilter
TILE|Idx=3|Dis=False|Cx=110|Cy=23|Show Categories by level
TILE|Idx=1|Dis=False|Cx=12|Cy=12|Refresh Filters
TILE|Idx=2|Dis=False|Cx=35|Cy=12|Unselect All
TILE|Idx=1|Dis=False|Cx=22|Cy=23|Sales Invoice
TILE|Idx=2|Dis=False|Cx=66|Cy=23|Invoice Estimate
TILE|Idx=3|Dis=False|Cx=110|Cy=23|Print Invoice As Token
TILE|Idx=4|Dis=False|Cx=154|Cy=23|Sales Return
```

## Notes

- Generated from live probe pass. Prefer this over shallow button_audit when they conflict.
- Destructive Save/Print/Delete/OK-on-change skipped unless noted as validation-only Information.
- Child windows documented at open-level only unless listed in probes.

## DEEP (2026-12-13 Wave 2)

Status: **CLOSED** + **DEEP** (button wiring parity). Parent open-level inventory already captured.

### Gap table

| Original | SmartPOS before | Change |
|---|---|---|
| Customer link / `...` → Customer Manager | NotBuilt on Pictorial | **Fixed:** `PickCustomerCommand` |
| Pay Now (F8) button | NotBuilt | **Fixed:** `PayNowCommand` |
| Estimate / Save&Print Estimate | NotBuilt | **Fixed:** `EstimateCommand` (still NotBuilt after empty check, same as main) |
| Sales Executive `...` | Employee picker | Still NotBuilt (main also has no SE lookup on billing) |
| Sub categories | info | Still "not built yet" Information |
| Print Invoice As Token | skip | Deferred |
