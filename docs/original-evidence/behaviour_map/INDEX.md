# Behaviour map — progress

Live authority: `C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe`  
Master prompt: `../MASTER_INVESTIGATION_PROMPT.md`  
Related shallow click log: `../button_audit/INDEX.md`  
Probe helper: `SmartPOSv1/tools/hdpos-audit/behaviour_one.ps1`

| # | Entry | Status | Note |
|---|---|---|---|
| 09 | Composite Sales Return | **CLOSED** + **DEEP** | [09](09_Composite_Sales_Return/README.md) dirty-gated Cancel; Edit Doc#/Date; empty Accept msg |
| 10 | Current Cash Register Amount | **CLOSED** + **DEEP** | [10](10_Current_Cash_Register_Amount/README.md) Esc closes; Total=sum; Print skipped |
| 11 | Cash Register Transfer Document | **CLOSED** + **DEEP** | [11](11_Cash_Register_Transfer_Document/README.md) Bank/Note Phase-B parity 2026-12-13 |
| 12 | Change Cash Register | **CLOSED** + **DEEP** | [12](12_Change_Cash_Register/README.md) Esc; Manage CR; register picker fixed |
| 13 | Sales Invoice | **CLOSED** + **DEEP** | [13](13_Sales_Invoice/README.md) Advanced Search; empty-selection msgs |
| 14 | Sales Return | **CLOSED** + **DEEP** | [14](14_Sales_Return/README.md) Advanced Search; empty View/Delete |
| 15 | Receive Payments | **CLOSED** + **DEEP** | [15](15_Receive_Payments/README.md) Save no customer; Pick Message; empty-grid msgs |
| 16 | Change Item Price (F3) | **CLOSED** + **DEEP** | [16](16_Change_Item_Price/README.md) empty F3 Information |
| 17 | Change Business Location | **CLOSED** + **DEEP** | [17](17_Change_Business_Location/README.md) Esc; shared ChangeRegister |
| 18 | Show Purchase Price | **CLOSED** + **DEEP** | [18](18_Show_Purchase_Price/README.md) empty DIS |
| 19 | Add Spot Discount | **CLOSED** + **DEEP** | [19](19_Add_Spot_Discount/README.md) empty DIS; Information if invoked |
| 20 | Cancel Spot Discount | **CLOSED** + **DEEP** | [20](20_Cancel_Spot_Discount/README.md) DIS until spot |
| 21 | Pictorial Billing | **CLOSED** + **DEEP** | [21](21_Pictorial_Billing/README.md) Customer/Pay/Estimate wired |
| 22 | Switch User | **CLOSED** + **DEEP** | [22](22_Switch_User/README.md) Confirm; Yes → NotBuilt login |
| 23 | Main right / pay / header | **CLOSED** + **DEEP** | [23](23_Main_Right_Pay_Header/README.md) F8/F11 empty msgs |
| 24 | Express Pay (F5) | **CLOSED** + **DEEP** | [24](24_Express_Pay/README.md) empty + Returnable Amount → save |
| 25 | Set-Up | **CLOSED** + **DEEP** | [25](25_Set_Up/README.md) · [settings/](25_Set_Up/deep/settings/README.md) 27/27 Cancel |

Last session: 2026-12-13 — Wave 3: Settings children Cancel-only (27/27) + light built-module gap table.

## High-value findings (toolbar pass)

- Cash Register Amount Details: **Esc closes** (first note wrong); Total = cash+cheques+cards+coupons; Print (F5) untested.
- Add New Cash Transfer: Esc/Cancel no Confirm; Select Denomination → Currency Denominations; empty Save → `Please specify 'Adjustment Cash Register'.`; To Bank → Select Bank Branch; Empty mode extra `...` → Manage Cash Register.
- Change Cash Register: Location `...` DIS; Cash Register `...` → Manage Cash Register; OK skipped.
- Sales Invoice Manager: filter chips stay on window; `!` → Advanced Search; many tiles need selection; some tiles **NRE exception** with no row selected (Continue dismisses).
- Receive Payment: Save without customer → `Please Select 'Customer'.`; invoice tiles need grid rows.
- F3 empty → `There is no item to Change the Price.`; with item → Change Price.
- Purchase / Spot tiles DIS on empty invoice; enable with line; Cancel Spot stays DIS until spot applied.
- Switch User → Confirm? `Are you sure, you want to switch the user ?` (Yes not clicked).
- Pay Now empty → `Invoice Quantity is zero.`; Estimate empty → `There is no invoice in progress.`
- Express Pay: empty → `Invoice amount is zero.`; with item → Returnable Amount; Received &lt; Final → Error; equal → commits (no Confirm); may print.
- Set-Up: 4 icon pages (58 modules); title = module; Settings = 27 config tiles; Invoice Settings holds Express Pay toggles.
- Maximize before probing late toolbar tiles (Pictorial/Switch); bad MSAA coords if window not maxed.
- Set-Up icons need real double-click (`mouse_event` / Computer Use); TOPMOST @ 0,0 1008×734.
