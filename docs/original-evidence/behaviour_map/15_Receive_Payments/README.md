# 15 Receive Payments

Status: **CLOSED** (parent / open-level)  
Toolbar MSAA tile: **Receive Payments**  
Primary window: **Receive Payment**  
Date: 2026-12-12  
Verified: live HDPOSsmartV2.SA.exe via tools/hdpos-audit/behaviour_one.ps1  
Screenshots / raw: `screenshots/` · probes: `probes.txt`

## Probes (verbatim log)

```
TILE_STATE|Disabled=False|Cx=332|Cy=23
OPENED|Receive Payment
CLICK|Pick Message|OPENS|Manage Document Note|MSG|Total Records : 0
CLICK|Save && Print (F5)|OPENS|Information|MSG|Please Select 'Customer'.
CLICK|Save (F8)|OPENS|Information|MSG|Please Select 'Customer'.
CLICK||STAY|Receive Payment
CLICK|...|OPENS|Customer Manager|MSG|Next Page || Showing "6" Records || Days || Total Records : 0 || Collections
CLICK|Send email to Customer|STAY|Receive Payment
TILE|Show Penalty Calculation|OPENS|Receive Payment|MSG|0.00 || Total Commision  Expense : || Remaining Amount After This Payment : || Remaining Amount After This Payment : || 0.00 || Total Selected Payable Amount  : || 0.00 || Note : || 0.00 || Total Received  Amount  :
TILE|View Sales Invoice|OPENS|Information|MSG|There is no Invoice in the grid.
TILE|Select All Invoice|OPENS|Information|MSG|There is no Invoice in the grid.
TILE|Unselect All Invoice|OPENS|Information|MSG|There is no Invoice in grid.
TILE|Invert Invoice Selection|OPENS|Information|MSG|There is no Invoice in the grid.
EXIT|Cancel|NOW|HDPOS Smart V2
FINAL|HDPOS Smart V2
```

## Open inventory (if captured)

```
WINDOW=Receive Payment
CTRL|Window.8||en=en|L=496|T=193|W=928|H=686|
CTRL|Window.8||en=en|L=496|T=357|W=928|H=154|
CTRL|Window.8||en=en|L=496|T=357|W=928|H=154|
CTRL|Window.8||en=en|L=496|T=357|W=928|H=154|
CTRL|Window.8||en=en|L=496|T=357|W=928|H=154|Invoice Info
CTRL|Window.8||en=en|L=499|T=420|W=922|H=88|
CTRL|SCROLLBAR||en=en|L=500|T=490|W=920|H=17|
CTRL|Window.8||en=en|L=499|T=373|W=922|H=47|
CTRL|Window.8||en=en|L=496|T=511|W=928|H=338|
CTRL|Window.8||en=en|L=496|T=511|W=928|H=338|Payment Detail
CTRL|Window.8||en=en|L=999|T=783|W=79|H=24|
CTRL|STATIC||en=en|L=1000|T=784|W=77|H=22|0.00
CTRL|Window.8||en=en|L=1073|T=784|W=0|H=22|
CTRL|STATIC||en=en|L=1073|T=791|W=0|H=17|
CTRL|STATIC||en=en|L=914|T=784|W=84|H=26|Total Commision  Expense :
CTRL|STATIC||en=en|L=599|T=960|W=194|H=13|Remaining Amount After This Payment :
CTRL|STATIC||en=en|L=718|T=751|W=194|H=13|Remaining Amount After This Payment :
CTRL|Window.8||en=en|L=917|T=742|W=160|H=33|
CTRL|STATIC||en=en|L=918|T=743|W=158|H=31|0.00
CTRL|Window.8||en=en|L=1072|T=743|W=0|H=31|
CTRL|STATIC||en=en|L=1072|T=750|W=0|H=17|
CTRL|STATIC||en=en|L=757|T=531|W=165|H=13|Total Selected Payable Amount  :
CTRL|Window.8||en=en|L=928|T=522|W=149|H=33|
CTRL|STATIC||en=en|L=929|T=523|W=147|H=31|0.00
CTRL|Window.8||en=en|L=1072|T=523|W=0|H=31|
CTRL|STATIC||en=en|L=1072|T=530|W=0|H=17|
CTRL|Window.8||en=en|L=502|T=789|W=392|H=46|
CTRL|EDIT||en=en|L=502|T=789|W=318|H=46|
CTRL|BUTTON|push|en=en|L=820|T=789|W=74|H=46|Pick Message
CTRL|STATIC||en=en|L=504|T=770|W=36|H=13|Note :
CTRL|Window.8||en=en|L=1087|T=527|W=334|H=319|
CTRL|Window.8||en=en|L=1090|T=753|W=325|H=76|
CTRL|Window.8||en=en|L=1261|T=783|W=146|H=24|
CTRL|STATIC||en=en|L=1262|T=784|W=144|H=22|0.00
CTRL|Window.8||en=en|L=1402|T=784|W=0|H=22|
CTRL|STATIC||en=en|L=1402|T=791|W=0|H=17|
CTRL|STATIC||en=en|L=1127|T=761|W=131|H=13|Total Received  Amount  :
CTRL|BUTTON|push|en=DIS|L=1389|T=811|W=15|H=14|
CTRL|STATIC||en=en|L=1151|T=786|W=107|H=13|Returnable Balance :
CTRL|Window.8||en=en|L=1261|T=756|W=146|H=24|
CTRL|STATIC||en=en|L=1262|T=757|W=144|H=22|0.00
CTRL|Window.8||en=en|L=1402|T=757|W=0|H=22|
CTRL|STATIC||en=en|L=1402|T=764|W=0|H=17|
CTRL|STATIC||en=en|L=1122|T=811|W=263|H=13|Save Returnable Amount as Customer Advance (F4)  :
CTRL|Window.8||en=en|L=1089|T=577|W=326|H=172|
CTRL|Window.8||en=en|L=1090|T=529|W=328|H=46|
CTRL|Window.8||en=en|L=1223|T=533|W=186|H=36|
CTRL|STATIC||en=en|L=1224|T=534|W=184|H=34|0.00
CTRL|Window.8||en=en|L=1404|T=534|W=0|H=34|
CTRL|STATIC||en=en|L=1404|T=541|W=0|H=17|
CTRL|STATIC||en=en|L=1104|T=542|W=111|H=16|Pending Amount :
CTRL|Window.8||en=en|L=502|T=562|W=579|H=178|
CTRL|SysTabControl32||en=DIS|L=502|T=562|W=579|H=178|
CTRL|Window.8||en=DIS|L=506|T=584|W=571|H=152|Cash
CTRL|Window.8||en=DIS|L=515|T=588|W=522|H=120|
CTRL|STATIC||en=DIS|L=837|T=671|W=35|H=13|Ctrl+P
CTRL|BUTTON|push|en=DIS|L=837|T=637|W=32|H=32|
CTRL|STATIC||en=DIS|L=800|T=646|W=32|H=13|Alt+A
CTRL|STATIC||en=DIS|L=532|T=641|W=98|H=13|&Amount Received :
CTRL|Window.8||en=DIS|L=634|T=641|W=160|H=20|
CTRL|EDIT||en=DIS|L=634|T=641|W=160|H=20|0.00
CTRL|Window.8||en=DIS|L=791|T=641|W=0|H=20|
CTRL|STATIC||en=DIS|L=791|T=646|W=0|H=13|
CTRL|msctls_updown32||en=en|L=1047|T=563|W=34|H=17|
CTRL|Window.8||en=en|L=496|T=849|W=928|H=30|
CTRL|BUTTON|push|en=en|L=1127|T=850|W=119|H=24|Save && Print (F5)
CTRL|BUTTON|push|en=en|L=1254|T=851|W=73|H=24|Save (F8)
CTRL|BUTTON|push|en=en|L=1335|T=852|W=81|H=23|Cancel
CTRL|Window.8||en=en|L=496|T=193|W=928|H=164|
CTRL|Window.8||en=en|L=502|T=196|W=919|H=61|Receive Payment Number
CTRL|Window.8||en=en|L=1389|T=205|W=29|H=30|
CTRL|BUTTON|push|en=en|L=1392|T=208|W=22|H=22|
CTRL|Window.8||en=en|L=508|T=212|W=724|H=17|
CTRL|STATIC||en=en|L=1059|T=212|W=36|H=13|Date :
CTRL|STATIC||en=en|L=1095|T=212|W=137|H=17|12/12/2026
CTRL|STATIC||en=en|L=651|T=212|W=286|H=17|Hyp-RP00005
CTRL|STATIC||en=en|L=508|T=212|W=143|H=13|Received Payment Number :
CTRL|STATIC||en=en|L=652|T=235|W=326|H=13|Hyper Drive Grocery Store
CTRL|STATIC||en=en|L=549|T=236|W=102|H=13| Business Location :
CTRL|Window.8||en=DIS|L=1102|T=233|W=183|H=23|
CTRL|EDIT||en=DIS|L=1102|T=233|W=157|H=20|01 - Manager's Drawer
CTRL|Window.8||en=DIS|L=1259|T=233|W=26|H=23|
CTRL|BUTTON|push|en=DIS|L=1259|T=233|W=26|H=20|...
CTRL|STATIC||en=en|L=984|T=234|W=112|H=13|Select Cash Register :
CTRL|Window.8||en=en|L=502|T=255|W=919|H=77|Customer Info
CTRL|STATIC||en=en|L=684|T=312|W=127|H=13|Current Payable Amount :
CTRL|Window.8||en=DIS|L=809|T=308|W=81|H=20|
CTRL|EDIT||en=DIS|L=809|T=308|W=81|H=20|0.00
CTRL|Window.8||en=DIS|L=887|T=308|W=0|H=20|
CTRL|STATIC||en=DIS|L=887|T=313|W=0|H=13|
CTRL|BUTTON|push|en=DIS|L=1185|T=312|W=182|H=17|Show Customer Pending Cheque
CTRL|STATIC||en=en|L=937|T=294|W=111|H=13|Customer Mobile No  :
CTRL|BUTTON|push|en=DIS|L=1185|T=291|W=136|H=17|Send SMS to Customer
CTRL|EDIT||en=en|L=1052|T=291|W=123|H=20|
CTRL|Window.8||en=en|L=663|T=293|W=125|H=13|
CTRL|STATIC||en=en|L=663|T=293|W=125|H=13|0.00
CTRL|Window.8||en=en|L=784|T=293|W=0|H=13|
CTRL|STATIC||en=en|L=784|T=298|W=0|H=13|
CTRL|STATIC||en=en|L=538|T=292|W=123|H=13|Other Pending Amount : 
CTRL|BUTTON|push|en=DIS|L=663|T=312|W=15|H=14|
CTRL|STATIC||en=en|L=511|T=313|W=150|H=13|Clear Other Pending Amount : 
CTRL|STATIC||en=en|L=858|T=271|W=32|H=13|Alt+C
CTRL|STATIC||en=en|L=600|T=269|W=57|H=13|&Customer :
CTRL|Window.8||en=en|L=659|T=267|W=186|H=22|
CTRL|EDIT||en=en|L=659|T=267|W=160|H=20|
CTRL|Window.8||en=en|L=819|T=267|W=26|H=22|
CTRL|BUTTON|push|en=en|L=819|T=267|W=26|H=20|...
CTRL|STATIC||en=en|L=962|T=270|W=85|H=13|Customer Email :
CTRL|BUTTON|push|en=en|L=1185|T=269|W=137|H=17|Send email to Customer
CTRL|EDIT||en=en|L=1052|T=267|W=123|H=20|
TILE|Idx=1|Dis=False|Cx=22|Cy=23|Show Penalty Calculation
TILE|Idx=2|Dis=False|Cx=66|Cy=23|View Sales Invoice
TILE|Idx=3|Dis=False|Cx=110|Cy=23|Select All Invoice
TILE|Idx=4|Dis=False|Cx=154|Cy=23|Unselect All Invoice
TILE|Idx=5|Dis=False|Cx=198|Cy=23|Invert Invoice Selection
```

## Notes

- Generated from live probe pass. Prefer this over shallow button_audit when they conflict.
- Destructive Save/Print/Delete/OK-on-change skipped unless noted as validation-only Information.
- Child windows documented at open-level only unless listed in probes.

## DEEP (2026-12-13 Wave 1)

Status upgraded: **CLOSED** + **DEEP** (empty-customer Save path).  
`deep_probes.txt` · shot `202_save_no_customer.png`.

| Probe | Result |
|---|---|
| Save (F8) no customer | Information `Please Select 'Customer'.` |

### Gap table

| Original | SmartPOS before | Change |
|---|---|---|
| Save no customer → Information modal | status Error line | **Fixed:** Information `Please Select 'Customer'.` |
| Pick Message → Manage Document Note | NotBuilt | **Fixed:** PickName Manage Document Note |
| Empty-grid View/Select All msgs | commands disabled | **Fixed:** Information exact strings |
| Invert Invoice Selection | no tile | Still deferred (no icon asset) |
| Save & Print printing | stub suffix | Still stub |
