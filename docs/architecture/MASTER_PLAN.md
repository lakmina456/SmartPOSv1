# Master plan

Written by `python -I tools/parity/plan.py`. Do not edit by hand. The one plan for parity work;
`BUILD_PLAN.md` gives more detail for printing.

## How far to trust this

- Rules are **observed**, **stated** (a guide), **inferred** or **unknown**. Page numbers are given only where the
  page was checked for this plan. Other rules come from the guide cards, which were not re-opened: confirm a
  rule against its page before building it.
- Rows are placed by their title, code file and guide module. Move a misplaced row by naming its id in `plan.py`.
- SmartPOS behaviour was read in code, not built or run.
- **ready**: the rules needed to start are observed or stated (open points are only texts or edge cases).
  It does not mean every row in the slice has had its guide read.

## Order

| Slice | What | State | Open rows |
|---|---|---|---|
| F1 | Money and data safety on one and two computers | needs the owner's decision | 4 |
| F2 | Stored settings and flags that must change behaviour | ready | 5 |
| P1 | Printing: printer settings, formats, printers, files | needs the original | 19 |
| S1 | Billing screen: entering items and the bill lines | needs the original | 13 |
| S2 | Taking payment: Pay Now, Express Pay, tenders, credit | needs the original | 22 |
| S3 | Cash register day | ready | 34 |
| S3b | Cash payout from the drawer (Open Cash Register) | needs the original | 3 |
| S4 | After the sale: hold, estimates, saved invoices, bookings, delivery | needs the original | 37 |
| S5 | Returns and exchanges | needs the original | 13 |
| S6 | Offers, tax and price lists | needs the original | 51 |
| S7 | Customers, loyalty, store credit | needs the original | 45 |
| S8 | Items, categories, bulk edit and import | needs the original | 32 |
| S9 | Purchasing and suppliers | needs the original | 67 |
| S10 | Stock control | needs the original | 47 |
| S11 | Receipts, payments, cheques | needs the original | 34 |
| S12 | Accounts and statements | needs the original | 40 |
| S13 | Logins, rights and audit | needs the original | 23 |
| S14 | Reports, barcode printing, graphs | needs the original | 62 |
| S15 | Email, SMS and schedules | needs the owner's decision | 37 |
| S16 | Companies, business locations, employees | needs the original | 14 |
| S17 | Settings, numbering and screen behaviour | needs the original | 38 |
| S18 | Database care, install and offline | needs the owner's decision | 20 |
| S19 | Labels, packages, gift cards, BOM and time tokens | needs the original | 82 |
| S20 | Devices and online services | needs the owner's decision | 15 |
| S21 | Everything else | needs the original | 0 |

## F1. Money and data safety on one and two computers

**needs the owner's decision**

Rules:

- Owner report: a second start must not open a second copy (**stated** by the owner, behaviour **unknown**, Q1).
- A register in use on another computer: warning Yes/No, then "close the program on that computer" (**stated**, D589 p2). Registers in use are red in Select Cash Register; taking one ends the other session (**stated**, D622 p1).
- Server data is shared and numbers stay unique (**inferred**).

Data and migrations: Invoice save must insert, not delete-then-insert, for a new number; take the number from `DocumentNumberSeries` inside the save transaction; change stock by a difference, not an absolute value; register table gains the holding computer. New migration after 0034.

Code to extend: `.claude/worktrees/friendly-volhard-bbbb07/Services/ProductCatalog.cs`, `.claude/worktrees/friendly-volhard-bbbb07/Services/StoreData.cs`, `App.xaml.cs`, `Infrastructure/Data/Repositories/InvoiceRepository.cs`, `Infrastructure/Data/Repositories/ItemRepository.cs`

Guides (cards in `docs/knowledge/cards/`): D015, D370, D589, D622, D624

Acceptance:

1. Two PCs on one database each save 5 bills at the same time: 10 bills, 10 numbers, stock down by the sum.
2. PC B picks the register PC A uses: the warning appears; No keeps A working.
3. Start the program twice on one PC: one window.

Answer first:

- Owner: how many computers must version 1 serve? If one, block a second computer instead and move KNOW-02/03 after release.
- Original: Q1 (second start).

Ledger rows (4): KNOW-01, KNOW-02, KNOW-03, KNOW-07

## F2. Stored settings and flags that must change behaviour

**ready**

Rules:

- A service item keeps no stock (**stated**, D072 p2).
- Scanning with Label: allow only the current warehouse (**stated**, D126 p4).
- Negative-stock selling and the employee spot-discount limit are restrictions (**stated**, D574, D573; card text only).

Data and migrations: None expected: the flags and settings are stored already.

Code to extend: `.claude/worktrees/friendly-volhard-bbbb07/Services/StoreData.Inventory.cs`, `Models/AppSettings.cs`, `Services/StoreData.Inventory.cs`, `ViewModels/BillingViewModel.cs`, `Views/AccessRightsView.cs`, `Views/EmployeeManagerView.cs`, `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`

Guides (cards in `docs/knowledge/cards/`): D072, D126, D573, D574, D692

Acceptance:

1. Sell a service item: its stock does not change.
2. Turn the label setting on, scan a label of another warehouse: refused.
3. A login with a spot-discount limit cannot exceed it.

Answer first:

- Original: exact refusal texts (not stated).

Ledger rows (5): D2-012, D2-316, D2-362, KNOW-04, KNOW-09

## P1. Printing: printer settings, formats, printers, files

**needs the original**

Rules:

- Report format per document type comes from the location's Printer Setting; system settings are read-only and cloned (**stated**, D114, D565, D690).
- "Ask For Print Format And Printer On Every Print" shows Select Format / Select Printer rows with Do not print (**stated**, D017).
- Second receipt printer and additional (KOT) printers per location (**stated**, D117, D680).
- Save Invoice as File / Save Sales Return as File: report format and path template with [InvNumber] / [Number]; `.xml` for XML (**stated**, D366 p5).
- Printer of the main invoice: Windows default (**inferred**, Q2).

Data and migrations: Tables PrinterSetting, PrinterSettingFormat, AdditionalReceiptPrinter; BusinessLocation.PrinterSettingId and sales-return file fields. New migration.

Code to extend: `Views/BusinessLocationManagerView.cs`, `Services/ReportQueries.cs`, `Views/ReportManagerView.cs`, `Views/EmployeeManagerView.cs`, `Views/SettingsDialogs.cs`, `Models/SalesReturnRecord.cs`, `Models/SetUpModule.cs`, `Models/StoreSetup.cs`

Guides (cards in `docs/knowledge/cards/`): D017, D114, D117, D177, D246, D275, D299, D362, D366, D377, D378, D532, D565, D577, D587, D602, D603, D680, D690

Acceptance:

1. Express Pay with a receipt printer as Windows default prints with no dialog.
2. A location with a cloned setting prints its own format.
3. With Save Invoice as File on, the file appears at the path.

Answer first:

- Original: Q2, Q4, Q5.

Depends on rows: D2-019

Ledger rows (19): CODE-1fbdf349, CODE-2583d08a, CODE-6a5c6992, CODE-b59a83ae, CODE-f7e12824, CODE-f8381115, D2-018, D2-019, D2-134, D2-146, D2-147, D2-297, KNOW-05, KNOW-06, OLD-business-location-employees-c050488e, OLD-business-location-employees-fcd0c76c, OLD-reports-54d31b73, OLD-reports-d16dc583, OLD-reports-eb264b11

## S1. Billing screen: entering items and the bill lines

**needs the original**

Rules:

- Entry by barcode, name or search code; configured scan order; a scan adds 1 (**stated**, D581-D584, D613; LOGIC §3).
- Batch: automatic picks the earliest expiry unless prices differ, manual asks (**stated**, D700).
- Weighing items: scale, price-for-weight entry, EAN-13 labels, denominations (**stated**, D391, D491, D659).
- Selling price never above MRP; quantity above 0 (**observed**, AGENTS.md §6).

Data and migrations: Mostly none. Adding a batch from the picker writes ItemBatchs.

Code to extend: `MainWindow.xaml`, `ViewModels/BillingViewModel.cs`, `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`, `Themes/Theme.xaml`, `Views/BatchPickerWindow.xaml.cs`, `Views/ChangePriceWindow.xaml.cs`, `Views/SalesInvoiceManagerWindow.xaml`

Guides (cards in `docs/knowledge/cards/`): D004, D141, D179, D373, D380, D430, D590, D591, D645

Acceptance:

1. Each entry box adds the right item by keyboard only.
2. A two-batch item with two prices asks which batch.

Answer first:

- Original: Q16 (which batch), pictorial billing details.

Ledger rows (13): BM-1, BM-11, BM-12, CODE-c179a0af, CODE-c7e9f56c, D2-191, D2-192, D2-197, D2-359, OLD-main-billing-417a7f9c, OLD-main-billing-698f7153, OLD-main-billing-777a59b4, OLD-main-billing-b1193696

## S2. Taking payment: Pay Now, Express Pay, tenders, credit

**needs the original**

Rules:

- Modes: cash, card, cheque, store credit, advance, approved pending, gift card, bank, food coupon, exchange (**stated**, D004, D479-D484, D630).
- The unpaid part is pending and is checked against the credit limit (**stated**, D306, D607).
- Entries: sales, tax, discount and round off against the tender accounts and the customer (**inferred** from SmartPOS `Accounts.cs:193-236`, which follows E-108).

Data and migrations: Finance agency and food coupon commission if missing; otherwise none.

Code to extend: `Views/SettingsDialogs.cs`, `ViewModels/PayNowViewModel.cs`, `ViewModels/BillingViewModel.cs`, `Views/SettingsLayouts.cs`, `Themes/Theme.xaml`, `Views/SetUpPages2.cs`, `Models/SetUpModule.cs`, `Models/Customer.cs`

Guides (cards in `docs/knowledge/cards/`): D007, D088, D216, D217, D268, D275, D303, D304, D354, D442, D479, D481, D482, D483, D537, D542, D543, D546, D612, D657

Acceptance:

1. Split a bill over cash, card and credit; register, customer pending and ledger agree.

Answer first:

- Original: Q7 (round off).

Ledger rows (22): CODE-7a992ba2, D2-026, D2-119, D2-120, D2-130, D2-144, D2-145, D2-148, D2-152, D2-158, D2-162, D2-163, D2-164, D2-205, D2-364, OLD-test-sale-workflow-4d863708, OLD-test-sale-workflow-547e9108, OLD-test-sale-workflow-81ba486f, OLD-test-sale-workflow-e41de1db, TILE-742ccd55, TILE-b2f9c1fa, TILE-e0dab7ce

## S3. Cash register day

**ready**

Rules:

- Start: count, moved from the master register, listed in Cash Transfer (**observed**, E-112; D684).
- End: window "End Cash Register" with Cash Amount, Select Denomination, Note, Pick Message, Save / Cancel; success box "Cash Register Closed Sucessfully."; a cash transfer to the location's master register (**stated**, D408 p1-p2).
- Empty register: the part not transferred is Missing Cash / Card and goes to the adjustment register (**stated**, D407).
- A transfer inside one shop posts no account entries (**observed**, E-112).

Data and migrations: Cash transfers gain an "Ended CashRegister" mark beside "Started".

Code to extend: `Views/CashRegisterManagerView.cs`, `Themes/Theme.xaml`, `Views/CashTransferWindow.xaml`, `Models/SetUpModule.cs`, `MainWindow.xaml`, `Views/CashTransferWindow.xaml.cs`, `Views/SetUpPages2.cs`, `Models/ToolStripCatalogue.cs`

Guides (cards in `docs/knowledge/cards/`): D009, D010, D034, D110, D112, D136, D174, D212, D232, D251, D277, D353, D407, D408, D487, D514, D544, D558, D631, D633, D636, D637, D659, OLD2

Acceptance:

1. Start, sell, end: the master register gets the counted cash and Transfer Cash lists both documents.
2. Empty with less cash than the drawer holds: the rest shows in the adjustment register.

Answer first:

- Original: what End does when the counted cash differs from the drawer (Q21).

Ledger rows (34): BM-6, BM-7, CODE-27784394, CODE-dc046916, CODE-f06c347d, CODE-ff31cb7e, D2-003, D2-067, D2-076, D2-088, D2-098, D2-115, D2-123, D2-124, D2-125, D2-126, D2-127, D2-129, D2-131, D2-132, D2-133, D2-350, D2-353, D2-354, KNOW-V09, OLD-cash-registers-1a83f517, OLD-cash-registers-50d4da02, OLD-cash-registers-869d38ed, OLD-cash-registers-932d3f98, OLD-cash-registers-b410d86c, OLD-cash-registers-c0bfa2e1, OLD-grn-purchase-3dc15810, OLD-grn-purchase-7984ac32, TILE-1df0ddcb

## S3b. Cash payout from the drawer (Open Cash Register)

**needs the original**

Rules:

- Window "Open Cash Register": Transaction Number (a CP number), Date, Paying To, Cash Amount, Note; only accounts with "Allow Transactions from Billing Screen"; register must be started (**stated**, D628 p1).
- D628 p2 says a Cash Transfer document is created although the number is a CP number: **unknown** which documents and entries result.

Data and migrations: A flag on financial accounts if missing; the payout document.

Code to extend: `Views/SetUpListSpecs.cs`, `MainWindow.xaml.cs`, `Models/AppSettings.cs`, `Views/GrnWindow.xaml.cs`, `Views/SetUpPages2.cs`

Guides (cards in `docs/knowledge/cards/`): D057, D557, D628

Acceptance:

1. Pay 250 to an expense account: drawer down 250, account debited, document listed.

Answer first:

- Original: Q22.

Ledger rows (3): D2-071, D2-121, D2-348

## S4. After the sale: hold, estimates, saved invoices, bookings, delivery

**needs the original**

Rules:

- Held bill has no stock effect (**stated**, D018, D661).
- Editing a saved invoice re-posts it; deleting reverses it; both need a right (**stated**, D028, D350, D351; SmartPOS `ReplaceInvoice`).

Data and migrations: Little: delivery notes and missing-number renumbering.

Code to extend: `Views/InvoiceDetailsWindow.xaml`, `Views/SalesInvoiceManagerWindow.xaml`, `Themes/Theme.xaml`, `Views/SettingsDialogs.cs`, `MainWindow.xaml`, `Views/SetUpListSpecs.cs`, `Views/SettingsLayouts.cs`, `Models/InvoiceLine.cs`

Guides (cards in `docs/knowledge/cards/`): D014, D023, D028, D045, D143, D155, D161, D168, D245, D265, D268, D275, D295, D303, D353, D375, D397, D410, D411, D421, D469, D470, D490, D492, D496, D520, D524, D570, D587, D593, D597, D639, D674

Acceptance:

1. Edit and delete a saved bill: stock, register and ledger return to match.

Answer first:

- Original: Q5 (reprint), renumbering behaviour.

Ledger rows (37): BM-4, BM-5, CODE-0c10b639, CODE-1d0c89f4, CODE-64737bc9, CODE-7f78218e, CODE-85f9dae9, CODE-a0750a6b, CODE-c036f4e4, CODE-f8cf8a2b, D2-025, D2-082, D2-096, D2-137, D2-141, D2-171, D2-173, D2-183, D2-188, D2-193, D2-195, D2-196, D2-200, D2-201, D2-202, D2-206, D2-314, D2-322, D2-324, D2-328, OLD-settings-4eb8fbf2, OLD-stock-1a57c621, TILE-285300fa, TILE-6646f547, TILE-77680bf7, TILE-b3b7e853, TILE-c9ecad15

## S5. Returns and exchanges

**needs the original**

Rules:

- With or without invoice, partial; refund cash, store credit, cheque, bank, gift card or advance; stock to a chosen warehouse; exchange of old items (**stated**, D353, D416-D419, D485-D488, D509, D580).

Data and migrations: Exchange purchase lines if missing.

Code to extend: `Themes/Theme.xaml`, `Models/SalesReturnRecord.cs`, `Models/SetUpModule.cs`, `ViewModels/BillingViewModel.cs`, `ViewModels/SalesReturnViewModel.cs`, `Models/ToolStripCatalogue.cs`, `ViewModels/PayNowViewModel.cs`, `ViewModels/ReceivePaymentViewModel.cs`

Guides (cards in `docs/knowledge/cards/`): D023, D124, D172, D193, D194, D303, D353, D376, D416, D417, D418, D485, D488, D509, D543, D558

Acceptance:

1. Each refund mode changes the right balance; the returned stock is in the chosen warehouse.

Answer first:

- Original: Q12 (return sides), Q20.

Ledger rows (13): BM-2, CODE-4eb4ddac, CODE-a2ab2e1a, D2-111, D2-114, D2-153, D2-166, D2-185, KNOW-V07, OLD-receive-payment-501941a0, OLD-test-sale-workflow-0edbf321, TILE-264d0306, TILE-62c961a9

## S6. Offers, tax and price lists

**needs the original**

Rules:

- Offer kinds: buy X get Y, category, invoice amount, category quantity, item, free item, collection; preference, repeat, coupons, locations, customer groups, happy hours (**stated**, D313, D316-D319, D324, D337-D340, D347).
- Tax structures with index characters and chained elements (**stated**, D326-D329, D344-D346).
- Which offer wins when several apply: **unknown**.

Data and migrations: Offer rules are stored; applied offers must be saved on the invoice line.

Code to extend: `Views/SetUpListSpecs.cs`, `Views/SetUpPages34.cs`, `MainWindow.xaml`, `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`, `Services/StoreData.SetUp.cs`, `Views/ItemManagerView.xaml.cs`, `Views/SetUpForms.cs`

Guides (cards in `docs/knowledge/cards/`): D006, D052, D127, D171, D181, D188, D219, D255, D281, D316, D318, D319, D324, D326, D330, D337, D338, D344, D345, D346, D347, D364, D403, D406, D446, D508, D515, D521, D602, D642, D643, D644, D656, D672, D676, D696

Acceptance:

1. One test bill per offer kind matches the guide's arithmetic.

Answer first:

- Original: Q10 (tax index), offer preference order (Q23).

Depends on rows: CODE-6fa71857

Ledger rows (51): CODE-14268c2e, CODE-2c0b60f5, CODE-6fa71857, CODE-7e0637bb, CODE-9b3916a1, CODE-a93f10f1, CODE-a9c3ae10, CODE-faf9612d, D2-009, D2-029, D2-149, D2-150, D2-151, D2-174, D2-176, D2-184, D2-187, D2-194, D2-203, D2-251, D2-281, D2-286, D2-287, D2-288, D2-289, D2-290, D2-291, D2-292, D2-293, D2-294, D2-295, D2-357, D2-358, DOC-058, OLD-items-008ba69f, OLD-items-8cc5369f, OLD-reports-aa57bc10, OLD-setup-page3-1b33cc4b, OLD-setup-page3-47c29646, OLD-setup-page3-820f2005, OLD-setup-page4-22540c1e, OLD-setup-page4-ded6d83c, TILE-07e9c931, TILE-12952e3f, TILE-1911bdd1, TILE-36a4bd91, TILE-396a4195, TILE-68fddf9e, TILE-7fae9687, TILE-c64ee5d5, TILE-f4c6cb11

## S7. Customers, loyalty, store credit

**needs the original**

Rules:

- Points = conversion factor x amount + flat bonus; "exceeding" is strictly greater (**inferred**, CONFLICTS C2).
- Redeem N points = 1 store credit with a minimum (**stated**, D334, D605).
- OTP for redeeming points is optional (**stated**, D029).

Data and migrations: OTP needs no table; collections may need the query definition.

Code to extend: `Views/CustomerManagerView.cs`, `Views/SetUpPages34.cs`, `Themes/Theme.xaml`, `Views/HiddenModuleForms.cs`, `Views/HiddenModuleSpecs.cs`, `Views/ItemManagerView.xaml.cs`, `Models/Customer.cs`, `Models/SetUpModule.cs`

Guides (cards in `docs/knowledge/cards/`): D021, D026, D029, D050, D063, D086, D103, D113, D131, D139, D161, D193, D194, D198, D201, D233, D235, D237, D239, D240, D244, D280, D294, D322, D471, D472, D536, D585, D605, D668, D671, D696, OLD1

Acceptance:

1. Earn and redeem points on a test customer; balances match by hand calculation.

Answer first:

- Original: Q8. Owner: OTP needs SMS or email sending.

Ledger rows (45): CODE-24476fbd, CODE-70b928f2, CODE-834d5ade, CODE-c1d37518, CODE-df5338db, D2-017, D2-034, D2-070, D2-085, D2-092, D2-093, D2-094, D2-135, D2-136, D2-139, D2-140, D2-143, D2-160, D2-161, D2-168, D2-175, D2-179, D2-279, D2-280, D2-282, D2-283, D2-336, KNOW-08, OLD-customers-4089e1fb, OLD-customers-97c7d58a, TILE-10e20c1e, TILE-2a2ab1db, TILE-317c5850, TILE-51d3d500, TILE-52ec383d, TILE-5839bc7b, TILE-65aaf10c, TILE-6a93edff, TILE-72f8ab1a, TILE-9d2952f7, TILE-ab52518c, TILE-b0c4cf69, TILE-bc205e7e, TILE-d25def77, TILE-eea03f54

## S8. Items, categories, bulk edit and import

**needs the original**

Rules:

- Item attributes, user fields, name templates, alternate barcodes, images, bulk edit with apply to selected or all matching, Excel import and export with a backup first (**stated**, D302, D354, D495, D522, D652).

Data and migrations: Additional item images; category trees other than Default are partly built.

Code to extend: `Views/ItemManagerView.xaml.cs`, `Views/ItemFormWindow.xaml`, `Views/ItemManagerView.xaml`, `Views/SetUpPages2.cs`, `Views/SetUpForms.cs`, `Views/SetUpListSpecs.cs`, `Views/SpotDiscountWindow.xaml`, `Models/AppSettings.cs`

Guides (cards in `docs/knowledge/cards/`): D005, D027, D058, D069, D075, D097, D131, D165, D195, D237, D271, D310, D376, D428, D446, D553, D641, D647, D650, D652, D662, D666, D668, D675

Acceptance:

1. Export, edit and import 10 items; values round-trip.

Answer first:

- Original: LIVE-G09, LIVE-G11 (a database write: ask first).

Ledger rows (32): BM-3, CODE-04b2e985, CODE-798f9c98, CODE-7d2e3aad, CODE-886d3bf8, CODE-9cf9341a, CODE-a384cf8f, CODE-bcce3cf0, D2-006, D2-016, D2-170, D2-177, D2-198, D2-356, D2-360, LIVE-G09, LIVE-G11, LIVE-G14, OLD-items-065233bf, OLD-items-67d76246, OLD-settings-48b4c9e5, TILE-20fae753, TILE-25463c9c, TILE-3a92fff1, TILE-3a93abc0, TILE-3ca0a30f, TILE-4c6f7973, TILE-6cc686d9, TILE-6fcfb7e1, TILE-9c219f06, TILE-9d00e646, TILE-d0b10589

## S9. Purchasing and suppliers

**needs the original**

Rules:

- GRN simple, advanced or by template; held GRN has no stock effect; PO status follows the GRN (**stated**, D409, D431, D467, D695).
- What a GRN owes is `Grn.Payable` (**observed**, E-150, E-155).

Data and migrations: Purchase order to GRN link; attachments.

Code to extend: `Views/GrnWindow.xaml.cs`, `Views/GrnManagerView.xaml.cs`, `Views/SetUpListSpecs.cs`, `Views/SupplierManagerView.cs`, `Views/MakePaymentsView.cs`, `Themes/Theme.xaml`, `ViewModels/BillingViewModel.cs`, `Views/GrnManagerView.xaml`

Guides (cards in `docs/knowledge/cards/`): D022, D053, D058, D066, D068, D074, D076, D077, D091, D094, D100, D130, D134, D193, D194, D202, D218, D244, D247, D249, D256, D258, D259, D260, D267, D286, D289, D301, D302, D355, D365, D394, D399, D402, D431, D451, D453, D476, D505, D507, D525, D548, D549, D558, D575, D586, D588, D651, D658, D672, D681, D695

Acceptance:

1. PO, then GRN against it, then part payment, then return: stock and supplier balance agree.

Answer first:

- Original: Q9 (GRN edit), Q14.

Ledger rows (67): CODE-04047c16, CODE-069b1ab7, CODE-27a20f35, CODE-3be6fdd2, CODE-6246ccce, CODE-6c12b63e, CODE-94fb1302, CODE-9de479ef, CODE-b83fb9ad, CODE-e99f0469, CODE-fe96a58c, D2-027, D2-028, D2-053, D2-069, D2-072, D2-074, D2-078, D2-086, D2-090, D2-178, D2-208, D2-211, D2-212, D2-213, D2-214, D2-215, D2-216, D2-217, D2-218, D2-220, D2-221, D2-222, D2-223, D2-225, D2-226, D2-227, D2-228, D2-259, D2-317, OLD-barcode-printing-398abce4, OLD-barcode-printing-cb7f614b, OLD-business-location-employees-2525854c, OLD-grn-purchase-072de888, OLD-grn-purchase-15efbc78, OLD-grn-purchase-2ab79cf5, OLD-grn-purchase-38cf9c93, OLD-grn-purchase-424165d3, OLD-grn-purchase-7cdcfa98, OLD-grn-purchase-8c0b25ff, OLD-items-73c25b25, OLD-setup-page2-b2f7964a, OLD-setup-page2-bfcb4e2a, OLD-suppliers-payments-055fddaa, OLD-suppliers-payments-334e0505, OLD-suppliers-payments-9d1219bb, TILE-0b714cee, TILE-2362fe86, TILE-30839396, TILE-5054259b, TILE-5dd1000a, TILE-6308d332, TILE-698330f2, TILE-69f48f78, TILE-9555884e, TILE-95698b84, TILE-9fd8f453

## S10. Stock control

**needs the original**

Rules:

- Transfers (warehouse, company, container, in transit, requests), corrections with a correction warehouse, dump stock, reorder levels, drill-downs (**stated**, D307, D358, D385-D388, D512, D606, D632).
- Reorder quantity = maximum - current stock (**inferred**, CONFLICTS C5).

Data and migrations: Transfer requests, containers, make plan.

Code to extend: `Views/SetUpPages2.cs`, `Views/TransferStockView.cs`, `Models/Inventory.cs`, `Views/BusinessLocationManagerView.cs`, `Views/ManageStockView.xaml`, `Models/SetUpModule.cs`, `Views/EmployeeManagerView.cs`, `Views/SettingsDialogs.cs`

Guides (cards in `docs/knowledge/cards/`): D059, D073, D098, D114, D121, D191, D197, D249, D253, D256, D267, D279, D283, D307, D356, D385, D386, D388, D469, D470, D475, D512, D523, D552, D554, D567, D606, D621, D632, D634, D637, D638, D666, D671

Acceptance:

1. Transfer out and receive from transit; correction and dump change the right warehouse.

Answer first:

- Original: Q11; company-to-company entries.

Ledger rows (47): CODE-0dc852ee, CODE-419cb0d7, CODE-44dec36e, CODE-50df8402, CODE-7c85002d, CODE-8f6727e9, CODE-afe3c24f, CODE-bd01c246, CODE-c52a37a4, CODE-faa8484d, D2-271, D2-272, D2-273, D2-274, D2-275, D2-276, D2-277, D2-278, D2-337, D2-351, DOC-052, OLD-business-location-employees-63aa981b, OLD-business-location-employees-b1932841, OLD-business-location-employees-f759e707, OLD-setup-page2-89c663f3, OLD-setup-page4-b0b99282, OLD-stock-c30de3fc, OLD-stock-cb3fa64a, TILE-015af0fa, TILE-06bf52eb, TILE-07294c95, TILE-07afd510, TILE-19b82ac3, TILE-2ca6c8ee, TILE-506c7d14, TILE-7b946ee1, TILE-8a8934af, TILE-9cb467b6, TILE-9ce61028, TILE-aaea3368, TILE-b5e8ef1e, TILE-be133314, TILE-c07fbc7a, TILE-c3181f0a, TILE-d0d35ecb, TILE-d177b768, TILE-d75304dc

## S11. Receipts, payments, cheques

**needs the original**

Rules:

- Cheques: received, deposited, cleared; issued, cleared or cancelled (**stated**, D556, D519, D516).
- Penalty for late payment by definition (**stated**, D342, D221, D222).

Data and migrations: Credit notes; cheque states.

Code to extend: `Views/SetUpListSpecs.cs`, `Views/SetUpPages2.cs`, `ViewModels/ReceivePaymentViewModel.cs`, `Views/MakePaymentsView.cs`, `Models/SetUpModule.cs`, `Views/ReceivePaymentWindow.xaml.cs`, `Themes/Theme.xaml`, `Views/ReceivePaymentManagerView.cs`

Guides (cards in `docs/knowledge/cards/`): D083, D084, D125, D192, D214, D215, D221, D222, D306, D341, D342, D365, D371, D464, D466, D497, D506, D516, D519, D529, D538, D541, D542, D544, D556, D580, D626, D658, D673

Acceptance:

1. A cheque through its life changes bank and customer only when cleared.

Answer first:

- Original: Q18; penalty arithmetic.

Ledger rows (34): BM-10, BM-9, CODE-3d4cb32d, CODE-65eb0105, D2-024, D2-089, D2-112, D2-113, D2-116, D2-117, D2-118, KNOW-V10, OLD-receive-payment-1b2beada, OLD-receive-payment-31d2502f, OLD-receive-payment-3e5dfab3, OLD-setup-page2-c7398d97, OLD-suppliers-payments-51482033, TILE-076f997c, TILE-0c640331, TILE-1f3efc6f, TILE-23a78d3d, TILE-26eaa238, TILE-3d19773d, TILE-5fee3601, TILE-69f485a2, TILE-84eda39f, TILE-90996da8, TILE-9a004f6a, TILE-a97850a2, TILE-c2e56694, TILE-cbc5b894, TILE-df80e7bc, TILE-e3697d4c, TILE-eb85c80f

## S12. Accounts and statements

**needs the original**

Rules:

- Double entry, groups, JV, cash and bank payments, statements with drill-down (**stated**, D001, D273, D284, D367).
- Statement rules and Select Company as measured (**observed**, E-129; company filter not run on the original).

Data and migrations: FA transaction documents; account import.

Code to extend: `Views/SetUpListSpecs.cs`, `Views/SetUpPages2.cs`, `Views/SettingsLayouts.cs`, `Views/ViewLedgerWindow.xaml`, `Services/StoreData.SetUp.cs`, `Themes/Theme.xaml`, `Views/ViewLedgerWindow.xaml.cs`, `MainWindow.xaml`

Guides (cards in `docs/knowledge/cards/`): D001, D008, D009, D011, D016, D024, D025, D030, D031, D032, D033, D035, D041, D043, D046, D047, D049, D050, D051, D054, D055, D056, D065, D067, D080, D081, D087, D089, D090, D092, D104, D106, D107, D115, D116, D119, D122, D123, D128, D129, D133, D135, D138, D142, D145, D149, D158, D159, D162, D164, D169, D170, D173, D175, D182, D185, D186, D187, D189, D190, D199, D200, D203, D207, D208, D213, D227, D228, D229, D230, D234, D242, D248, D254, D257, D262, D263, D266, D269, D270, D272, D273, D274, D278, D284, D287, D288, D292, D293, D297, D298, D300, D305, D313, D315, D317, D323, D327, D328, D329, D336, D339, D340, D348, D350, D351, D358, D360, D361, D367, D384, D396, D423, D433, D437, D440, D441, D450, D463, D467, D480, D489, D491, D493, D498, D504, D517, D535, D550, D551, D564, D568, D596, D613, D646, D661, D677, D700, D701

Acceptance:

1. Trial balance stays balanced after each story in DAY_STORIES.md.

Answer first:

- Original: Q12, Q17, FIFO Q15.

Ledger rows (40): CODE-4b08f8fd, CODE-51ae7c5e, CODE-67b70543, CODE-bd0845aa, CODE-d1c45b64, CODE-f42f46bd, CODE-fa8aa0c3, CODE-fc46094b, D2-065, D2-066, D2-068, D2-077, D2-087, D2-097, D2-099, D2-101, D2-327, DOC-065, KNOW-V01, KNOW-V02, KNOW-V03, KNOW-V05, KNOW-V08, KNOW-V11, KNOW-V12, KNOW-V15, KNOW-V16, KNOW-V17, OLD-setup-page2-9f39aab7, OLD-stock-e6af16e4, TILE-1fe603eb, TILE-5d636f8b, TILE-5e6f15a6, TILE-7c08516f, TILE-7e124026, TILE-c7ddd89c, TILE-cb04578c, TILE-d6c86c5e, TILE-ebb21e12, TILE-f128d7ab

## S13. Logins, rights and audit

**needs the original**

Rules:

- Rights per functionality; store refuses the save (**observed**, E-137). Changes apply after restart (**stated**, D393).
- Login only with password (**stated**, D223); the original's wording is not seen (E-103).

Data and migrations: Super User and multiple-location flags on logins; event settings.

Code to extend: `Views/SetUpListSpecs.cs`, `Views/AccessRightsView.cs`, `Services/LoginService.cs`, `Themes/Theme.xaml`, `Views/BusinessLocationManagerView.cs`, `Views/EmployeeManagerView.cs`, `Views/LoginWindow.cs`, `Models/SetUpModule.cs`

Guides (cards in `docs/knowledge/cards/`): D048, D082, D105, D108, D109, D137, D183, D223, D264, D282, D285, D296, D393, D422, D425, D426, D438, D439, D473, D474, D513, D534, D698, D699, D702

Acceptance:

1. A login without a right cannot save from any path; each save writes an event.

Answer first:

- Original: E-103 password texts (needs the owner: lock-out risk).

Ledger rows (23): CODE-5ffcbb0e, CODE-6715bfb2, CODE-ab601a94, D2-021, D2-022, D2-037, D2-038, D2-040, D2-075, D2-304, D2-305, D2-308, D2-311, D2-312, D2-365, DOC-072, KNOW-V18, OLD-business-location-employees-913da347, OLD-business-location-employees-ced45a8f, TILE-63ab3da7, TILE-ad283473, TILE-b4858001, TILE-e50f0b6e

## S14. Reports, barcode printing, graphs

**needs the original**

Rules:

- Reports are editable definitions with layout designer, parameters, preview, PDF, Excel (**stated**, D311, D325, D392, D420, D578).
- SmartPOS runs a fixed query per report; the query parts in Modify Report change nothing (ledger OLD-reports-557dc741).

Data and migrations: Possibly none.

Code to extend: `Views/ReportManagerView.cs`, `Views/SetUpListSpecs.cs`, `Services/ReportQueries.cs`, `Views/SetUpPages34.cs`, `Views/BarcodePrintingView.cs`, `Services/ReportEngine.cs`, `Services/ReportLayouts.cs`, `Views/DashboardAboutWindows.cs`

Guides (cards in `docs/knowledge/cards/`): D036, D037, D039, D040, D044, D120, D178, D197, D210, D211, D231, D237, D311, D312, D325, D392, D421, D424, D452, D531, D576, D578, D579, D582, D602, D603, D665, D667, D671, D681, D685, D697

Acceptance:

1. Each shipped report's totals equal the source documents of a test day.

Answer first:

- Original: column sets of the grid reports.

Ledger rows (62): CODE-2cd5870d, CODE-306dfdc7, CODE-35f25285, CODE-55c07e74, CODE-6031c796, CODE-699ef57b, CODE-69fbfcc9, CODE-75e55709, CODE-ba308746, CODE-d1b453f1, CODE-ffd4c99d, D2-014, D2-023, D2-084, D2-167, D2-172, D2-261, D2-296, D2-298, D2-299, D2-300, D2-302, D2-303, D2-306, D2-318, D2-319, D2-320, D2-333, D2-334, D2-361, KNOW-V13, OLD-barcode-printing-13bd2de1, OLD-barcode-printing-58ff3b9e, OLD-barcode-printing-92539197, OLD-barcode-printing-c57f927f, OLD-dashboard-about-77c32281, OLD-dashboard-about-89971412, OLD-dashboard-about-a823a4f3, OLD-invoice-layout-5a9aed41, OLD-invoice-layout-93efea32, OLD-invoice-layout-d999a32e, OLD-invoice-layout-ed1ca1e9, OLD-reports-0188773c, OLD-reports-0f47f051, OLD-reports-28ec033a, OLD-reports-2da956c2, OLD-reports-557dc741, OLD-reports-d51fa28e, OLD-reports-ed725f06, OLD-reports-fa1ee9d7, OLD-setup-page4-897f6902, OLD-stock-301604fc, TILE-23d97960, TILE-4fd0f308, TILE-59fd3bab, TILE-81e4827d, TILE-944687ab, TILE-be1678de, TILE-e4cf7133, TILE-f1a95300, TILE-f4468fe8, TILE-ff00c086

## S15. Email, SMS and schedules

**needs the owner's decision**

Rules:

- SMS and email templates per location and transaction; scheduler sends reports (**stated**, D362, D378, D598, D599, D609-D611).
- A mail that fails never undoes the save (AGENTS.md §5).

Data and migrations: Templates, gateway settings, schedule table.

Code to extend: `Views/SetUpListSpecs.cs`, `Views/CustomerManagerView.cs`, `Views/SettingsDialogs.cs`, `Views/SettingsLayouts.cs`, `Views/BusinessLocationManagerView.cs`, `Views/ReportParameterWindow.cs`, `Views/SetUpPages34.cs`, `Views/SupplierManagerView.cs`

Guides (cards in `docs/knowledge/cards/`): D018, D121, D245, D256, D268, D353, D362, D372, D378, D390, D420, D449, D549, D566, D577, D593, D594, D598, D599, D600, D608, D609, D610, D611, D694

Acceptance:

1. A saved bill sends one mail; with the server off the bill is still saved.

Answer first:

- Owner: which SMS gateway or dongle, and is a scheduler needed at release?

Ledger rows (37): BM-8, CODE-046d20c7, CODE-07969401, CODE-188af886, CODE-3ab7e058, CODE-4afe7316, CODE-54dfdc41, CODE-6b3eb1d3, CODE-852be91d, CODE-9722b2bb, CODE-b676357d, CODE-c3e6da92, CODE-c4baf926, CODE-e0f67b1a, CODE-e29f5efa, D2-033, D2-301, D2-309, D2-325, D2-329, D2-330, D2-331, D2-338, D2-339, D2-340, D2-341, DOC-060, OLD-dashboard-about-1c58f2b7, OLD-reports-f0dd33af, OLD-setup-page3-27cba32e, OLD-setup-page3-86031dca, OLD-stock-aaa1f117, TILE-50652da7, TILE-9f2c928f, TILE-c237cfc6, TILE-cecd0c7b, TILE-db3a6876

## S16. Companies, business locations, employees

**needs the original**

Rules:

- Location carries prefix, printers, warehouse, registers, tax override, code format (**stated**, D114, D263-D266; ORIGINAL_SYSTEM §3).

Data and migrations: Company table if more than the location's company name is needed.

Code to extend: `Views/EmployeeManagerView.cs`, `Views/SetUpListSpecs.cs`, `Models/InvoiceLine.cs`, `Themes/Theme.xaml`, `Views/CategoryManagerWindow.xaml.cs`, `Views/DashboardAboutWindows.cs`, `Views/DetailFormWindow.cs`, `Views/SettingsDialogs.cs`

Guides (cards in `docs/knowledge/cards/`): D070, D078, D079, D085, D095, D178, D190, D264, D267, D283, D355

Acceptance:

1. A second location numbers, prints and takes stock separately.

Answer first:

- Original: Q6.

Ledger rows (14): CODE-4f122598, CODE-e11dd036, CODE-fe480f2b, D2-073, D2-083, D2-095, D2-100, D2-105, D2-209, D2-210, D2-232, D2-270, D2-285, TILE-a2486520

## S17. Settings, numbering and screen behaviour

**needs the original**

Rules:

- Number from Code Format per location and document type, register prefix offline (**stated**, D564, D570; SETTINGS §6).
- Some settings need a restart (**stated**, SETTINGS §2).

Data and migrations: CodeFormat table.

Code to extend: `Views/SettingsDialogs.cs`, `Views/SetUpListSpecs.cs`, `Views/SetUpWindow.xaml.cs`, `Views/SettingsForms.cs`, `Views/SettingsLayouts.cs`, `Models/AppSettings.cs`, `Views/SetUpPages34.cs`, `Models/ToolStripCatalogue.cs`

Guides (cards in `docs/knowledge/cards/`): D023, D102, D160, D180, D244, D245, D268, D325, D359, D368, D379, D391, D439, D443, D445, D447, D448, D455, D468, D534, D559, D561, D569, D604, D607, D620, D623, D640, D664

Acceptance:

1. Change the format of one document type: the next number follows it, the others do not.

Answer first:

- Original: Q3, Q6, Q13.

Ledger rows (38): CODE-14a01292, CODE-4c9bf456, CODE-6380d51d, CODE-9623c141, CODE-a10791f2, CODE-b1811a47, CODE-b9d7c95c, CODE-ea4c4911, CODE-ec89938a, D2-013, D2-039, D2-109, D2-186, D2-190, D2-199, D2-204, D2-256, D2-310, D2-313, D2-335, D2-344, D2-346, D2-355, DOC-061, DOC-070, LIVE-G07, OLD-settings-1af69eef, OLD-settings-6524f8ae, OLD-setup-hub-2e8fa2ad, OLD-setup-hub-e4e72c46, OLD-setup-hub-f0355154, OLD-setup-page2-bd07a11c, OLD-setup-page3-67bd9c30, OLD-setup-page4-387de42e, TILE-497f72b2, TILE-526b9146, TILE-952e64c5, TILE-dc1f2819

## S18. Database care, install and offline

**needs the owner's decision**

Rules:

- Backup on close, reminder and before bulk changes (**stated**, D162, D302); restore with two warnings and restart (**stated**, D571).
- Offline: limited payment modes, no Set-Up, sync both ways (**stated**, D624, D691).

Data and migrations: Offline needs a local store and a sync design; close database needs opening balances.

Code to extend: `Views/SetUpListSpecs.cs`, `Views/SetUpWindow.xaml.cs`, `Models/SetUpModule.cs`, `Views/SettingsDialogs.cs`, `Themes/Theme.xaml`, `Views/DashboardAboutWindows.cs`, `Views/ItemManagerView.xaml.cs`, `Views/SettingsLayouts.cs`

Guides (cards in `docs/knowledge/cards/`): D013, D015, D019, D148, D150, D184, D220, D357, D381, D389, D444, D460, D571, D572, D615, D616, D617, D618, D619, D621, D625, D627, D629, D682, D683, D686, D687, D688, D691, D703, D704

Acceptance:

1. Back up, change, restore: the earlier figures are back.

Answer first:

- Owner: is offline mode in version 1? Is there an installer, and who installs SQL Server (H-06)?

Depends on rows: KNOW-02, KNOW-03

Ledger rows (20): CODE-22bd8c2c, CODE-81b5a830, CODE-9ad8bce6, CODE-cd955091, CODE-fc10ccd4, D2-030, D2-035, D2-036, D2-091, D2-106, D2-315, D2-342, D2-343, D2-345, D2-347, KNOW-V06, OLD-setup-hub-e442af90, TILE-9783d3aa, TILE-b843d5b9, TILE-c25429ce

## S19. Labels, packages, gift cards, BOM and time tokens

**needs the original**

Rules:

- These modules follow D320, D432-D436, D465, D502, D503, D592 (**stated**; most cards text only).

Data and migrations: Tables exist for most; see HiddenTables.

Code to extend: `Views/HiddenModuleSpecs.cs`, `Models/SetUpModule.cs`, `Views/HiddenModuleForms.cs`, `Models/Product.cs`, `Models/ToolStripCatalogue.cs`, `Themes/Theme.xaml`, `Views/ItemManagerView.xaml.cs`, `MainWindow.xaml`

Guides (cards in `docs/knowledge/cards/`): D002, D004, D027, D049, D069, D071, D086, D096, D097, D099, D101, D111, D120, D121, D140, D144, D147, D152, D153, D154, D156, D157, D166, D167, D176, D195, D205, D233, D236, D237, D250, D259, D261, D271, D294, D307, D308, D320, D321, D331, D332, D333, D334, D335, D349, D352, D356, D363, D387, D398, D400, D404, D405, D415, D419, D432, D434, D436, D454, D465, D475, D477, D478, D484, D486, D494, D495, D501, D502, D503, D512, D516, D522, D525, D528, D547, D555, D559, D567, D583, D584, D592, D595, D630, D635, D652, D655, D660, D670

Acceptance:

1. One start-to-end story per module.

Answer first:

- Owner: which of these must be in the first release.

Ledger rows (82): CODE-132ed659, CODE-587b7d48, CODE-5fb0c707, CODE-609c3155, CODE-61d55b95, CODE-769a8c84, CODE-a0fe4ab6, CODE-baaea150, CODE-ef2ed998, D2-008, D2-010, D2-011, D2-050, D2-054, D2-057, D2-063, D2-103, D2-110, D2-128, D2-142, D2-154, D2-155, D2-156, D2-157, D2-159, D2-165, D2-180, D2-181, D2-182, D2-189, D2-229, D2-230, D2-231, D2-233, D2-234, D2-235, D2-236, D2-237, D2-238, D2-239, D2-240, D2-241, D2-242, D2-243, D2-244, D2-245, D2-246, D2-247, D2-248, D2-249, D2-250, D2-252, D2-253, D2-254, D2-255, D2-257, D2-258, D2-260, D2-262, D2-263, D2-264, D2-265, D2-266, D2-267, D2-268, D2-269, D2-321, D2-323, D2-349, D2-352, DOC-044, DOC-057, KNOW-V14, OLD-customers-52198b13, OLD-grn-purchase-cf213a08, OLD-items-1bac4593, OLD-items-3acc6ae0, OLD-settings-a23d123b, OLD-setup-page4-7e6432b8, OLD-stock-f1d2e230, TILE-3e2b0569, TILE-b95cea54

## S20. Devices and online services

**needs the owner's decision**

Rules:

- Scale on COM port 9600/8/None/1 (**stated**, D462, D463, D595); pole display (**stated**, D379).

Data and migrations: Machine-level device settings.

Code to extend: `Views/SettingsDialogs.cs`, `Models/AppSettings.cs`, `Views/SettingsForms.cs`, `Views/SettingsLayouts.cs`, `MainWindow.xaml`, `Views/ItemManagerView.xaml.cs`, `MainWindow.xaml.cs`, `Models/InvoiceLine.cs`

Guides (cards in `docs/knowledge/cards/`): D020, D038, D093, D180, D225, D226, D281, D379, D460, D462, D499, D595, D608, D663, D678

Acceptance:

1. With the device attached, the value reaches the bill or display.

Answer first:

- Owner: which hardware and services, and is one available for testing?

Ledger rows (15): CODE-201ade3f, D2-031, D2-138, D2-169, D2-224, D2-284, D2-307, D2-326, KNOW-V04, OLD-items-ce87cf65, OLD-main-billing-5523700e, OLD-settings-8ce783df, OLD-settings-ba601c83, OLD-settings-c174053a, TILE-39cf01fc

## S21. Everything else

**needs the original**

Rules:

- Rows that fit no slice above. Read the row's guide before building.

Data and migrations: Per row.

Code to extend: none named

Guides (cards in `docs/knowledge/cards/`): none

Acceptance:

1. Per row, against its guide.

Answer first:

- Per row.

Ledger rows (0): 

## Rows in no slice

**PARITY_OK** (26), proven against the original: D2-001, D2-002, D2-004, D2-005, D2-007, D2-015, D2-020, D2-107, D2-207, D2-219, D2-363, LIVE-B01, LIVE-G01, LIVE-G02, LIVE-G03, LIVE-G04, LIVE-G05, LIVE-G06, LIVE-G08, LIVE-G10, LIVE-G12, LIVE-G13, LIVE-G15, TILE-1009dcb8, TILE-1e8d6480, TILE-4901a605

**POST_RELEASE** (39), after release (owner, E-092: retail first): BM-13, BM-14, CODE-24c39d62, CODE-265a0954, CODE-9960a7cb, CODE-da69c9b9, D2-041, D2-042, D2-043, D2-044, D2-045, D2-046, D2-047, D2-048, D2-049, D2-051, D2-052, D2-055, D2-056, D2-058, D2-059, D2-060, D2-061, D2-062, D2-064, D2-079, D2-080, D2-081, D2-102, D2-104, D2-108, D2-122, D2-332, TILE-06d4708e, TILE-08bff19d, TILE-37d93d5a, TILE-6ce48ec6, TILE-71f5249c, TILE-b8cf93f7

**OUT_OF_SCOPE** (17), not application behaviour: D2-032, TILE-0a0e2c95, TILE-0ee95386, TILE-28aef09f, TILE-2c9ef8a6, TILE-3998dac2, TILE-4c225c65, TILE-4ce3ce56, TILE-51be96e1, TILE-71c7e87e, TILE-93a1eb53, TILE-9d3f10ad, TILE-b6e76f24, TILE-b750a3cc, TILE-d668c33b, TILE-d6993740, TILE-f8508e9d

**DUPLICATE** (64), another row covers it: DOC-001, DOC-002, DOC-003, DOC-004, DOC-005, DOC-006, DOC-007, DOC-008, DOC-009, DOC-010, DOC-011, DOC-012, DOC-013, DOC-014, DOC-015, DOC-016, DOC-017, DOC-018, DOC-019, DOC-020, DOC-021, DOC-022, DOC-023, DOC-024, DOC-025, DOC-026, DOC-027, DOC-028, DOC-029, DOC-030, DOC-031, DOC-032, DOC-033, DOC-034, DOC-035, DOC-036, DOC-037, DOC-038, DOC-039, DOC-040, DOC-041, DOC-042, DOC-043, DOC-045, DOC-046, DOC-047, DOC-048, DOC-049, DOC-050, DOC-051, DOC-053, DOC-054, DOC-055, DOC-056, DOC-059, DOC-062, DOC-063, DOC-064, DOC-066, DOC-067, DOC-068, DOC-069, DOC-071, DOC-073
