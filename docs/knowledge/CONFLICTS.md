# Conflicts in the original's guides

Guides sometimes disagree with themselves (text vs picture, example arithmetic, step order) or with other guides.
None of these can be settled from the documents; each needs a check on the original program (see QUESTIONS_FOR_ORIGINAL.md).
Until checked, SmartPOS should follow the rule marked **Prefer** and log the point as untested.

How to read: guide id links to its card; S = stated in the guide, I = inferred.

## Conflicts that change behaviour (check first)

| # | Subject | What disagrees | Prefer until checked | Cards |
|---|---|---|---|---|
| C1 | Round off on invoice | Text says "not round off" but picture shows rounded totals | Follow the picture (rounded), configurable | D007 |
| C2 | Loyalty arithmetic | "10 + 1000 × 0.01 = 1010 points" (should be 20); band boundary at exactly 5000 | Points = conversion factor × amount + flat bonus; "exceeding" means strictly greater | D021, D103, D334, D335 |
| C3 | GRN edit rules | D394: cleared GRN fully editable, pending only supplier invoice no/date; D399: pending GRN with no payment fully editable ("Complete Edit GRN") | Pending + no payment document → full edit; paid → limited edit | D394, D399, D646 |
| C4 | Tax index char in example | D328 step 14c says base Y, step 16 says A | Calculation base is whatever the element stores; show both in tests | D328, D344-D346 |
| C5 | Reorder quantity formula | "Current stock − Item Maximum Quantity" (sign reversed) | Reorder qty = Maximum − current stock | D356, D606 |
| C6 | Return sides in FA settings | Purchase return "debited" to Purchase A/c, sales return "credited" to Sales A/c | Purchase return credits purchase, sales return debits sales (normal double entry) | D367 |
| C7 | Fiscal year in code format | Said to be default, example starts without it | Not in default template; user adds {FISCALYEAR} | D089, D564 |
| C8 | Supplier balance sides | Cr/Db wording vs picture | Follow the picture | D116 |
| C9 | FIFO examples | Worked examples disagree with stated FIFO rule | FIFO by receipt date | D197, D211 |
| C10 | Manual vs auto batch wording | Auto-batch guide speaks of manual batch; D548 and D549 identical | Auto = earliest expiry, manual = cashier picks (D700) | D228, D229, D548, D549, D700 |
| C11 | Cash Payment vs JV | Same example shown as both | Cash/bank account involved → Cash/Bank Payment; otherwise JV | D273, D497 |
| C12 | Penalty fractional setting place | Note says Invoice setting, steps show General Settings Penalty section | General Settings > Penalty | D342 |
| C13 | Commission example | Total 3975 but commission 577 × 2% | Commission % × base chosen by setting | D442 |
| C14 | Store credit by "Save Advance Amount" | Text says it returns cash | Saves advance; no cash out | D580 |

## All conflicts found, by guide

- **[D007](cards/D007.md)** D007 Auto round off invoice and GRN amount (6 pages): to the step, not kept [I p5: picture contradicts "not round off" wording; see CONFLICTS].
- **[D008](cards/D008.md)** D008 Balance Sheet Financial Statement (3 pages): Liabilities on the left in text but the picture shows Current Assets in the left grid [S p1 text vs picture; see CONFLICTS].
- **[D021](cards/D021.md)** D021 customer management HDPOS smart (23 pages, manual "Customer Management"): 10 + 1000x0.01 = "1010" points, an arithmetic slip (10 + 10 = 20) [S p16; see CONFLICTS].
- **[D026](cards/D026.md)** D026 Define loyalty program on item collection (7 pages): [S p6-p7 text vs picture; see CONFLICTS]. Note also 5000 x 0.1 = 500 uses the lower band at exactly 5000, so "exceeding"
- **[D089](cards/D089.md)** D089 How to add fiscal year in my code format (3 pages): Guide says fiscal year is in the code format by default [S p1] while the example starts without it [S p2; see CONFLICTS].
- **[D103](cards/D103.md)** D103 How to add Loyalty Points Settings (6 pages): Same "1010" arithmetic slip as D021 [S p6; see CONFLICTS].
- **[D132](cards/D132.md)** D132 Apply salary rule to an employee (6 pages): Example: CTC/Month 20,234.38 = 20,000 + 234.38 employer contribution, consistent; but Take Home 19,765.63 = 20,000 234.38 (employee PF) [I p5].
- **[D197](cards/D197.md)** D197 Balance sheet drill down (7 pages; text from OCR): Text says FIFO "(2*100)+(1*110)" vs non-FIFO "(3*110)" in one example, table uses other numbers; both consistent [S p2, p4].
- **[D211](cards/D211.md)** D211 Trial balance drill down (5 pages; text from OCR): FIFO example here: two units at 100 and 110 -> FIFO (1x110)? Text gives "(1*100)+(1*110)" in picture text vs OCR "(1*110)" [S p2]; non-FIFO 2x110. Example wording differs from D197 [I].
- **[D228](cards/D228.md)** D228 Convert simple item to manual batch item (3 pages): Intro says "auto batch item" in a manual-batch guide [S p1].
- **[D229](cards/D229.md)** D229 Convert simple item to auto batch item (3 pages): Text step 7 says "converted as a manual batch item ... Has Manual Batch value as 1" in the auto batch guide [S p2].
- **[D236](cards/D236.md)** D236 Create an auto batch item (2 pages): Intro sentence says "manual batch" in the auto batch guide [S p1].
- **[D273](cards/D273.md)** D273 Create and delete a journal voucher (4 pages): Picture shows a petty cash to employee transfer saved as "Cash Payment" with CP number though the guide calls it JV [S p3-p4].
- **[D287](cards/D287.md)** D287 GRN with GST purchase category (4 pages; text from OCR): Guide defines Capital Goods as "goods used exclusively for non-business (personal) activity" (likely wrong definition) [S p3].
- **[D309](cards/D309.md)** D309 Time token for incremental time (6 pages): Wording of the example walk-through is hard to follow; total of 3 units for 120 min is stated twice [S p4-p5].
- **[D328](cards/D328.md)** D328 GST within a state (intra-state) (8 pages): Step 14c says enter Index Char Y in Calculation Base, step 16 says A was entered [S p5].
- **[D330](cards/D330.md)** D330 In-state / out-state tax for sales and purchase at item level (5 pages): Setting is named "Use Invoice Level Tax" here, while D301 speaks of item level purchase tax ("Use Item Level Tax") [S; I].
- **[D342](cards/D342.md)** D342 Customer penalty (5 pages): Note calls it an Invoice setting, steps place it in General Settings Penalty section [S p4-p5].
- **[D343](cards/D343.md)** D343 Salary deductions (7 pages): "Maximum Amount" described as minimum contribution (copy error) [S p6].
- **[D344](cards/D344.md)** D344 Tax structure on MRP (13 pages): Text says "B = MRP + VAT amount" though B is defined as the tax amount itself [S p11].
- **[D356](cards/D356.md)** D356 Bulk upload of reorder quantities (7 pages): Formula written "Current stock – Item Maximum Quantity" (sign looks reversed) [S p3]. eShop example: set to 10 but "less than 5" hides the item [S p3].
- **[D359](cards/D359.md)** D359 Data entry in Hindi (9 pages): Hindi guide tells you to run "Marathi.exe" and shows Tamil keyboard (copy error) [S p3, p6].
- **[D361](cards/D361.md)** D361 Data entry in Tamil (9 pages): Tamil guide also says "Marathi.exe" [S p4].
- **[D365](cards/D365.md)** D365 Excel upload of suppliers (9 pages): Step 8 says "Click on No" after the backup already completed [S p4].
- **[D367](cards/D367.md)** D367 Financial account settings (6 pages): Purchase returns said to be "debited" to Purchase A/c and sales returns "credited" to Sales A/c (sides look reversed) [S p4].
- **[D378](cards/D378.md)** D378 SMS settings for transactions (7 pages): Cancel Appointment row labelled "New Appointment SMS format" [S p6].
- **[D382](cards/D382.md)** D382 Email and SMS for appointments (6 pages): Cancel Appointment SMS format described as "for Update Appointment SMS" [S p5].
- **[D394](cards/D394.md)** D394 Edit a GRN (8 pages): Rules look reversed compared with D399 (pending GRN can be fully edited) and step text says "select the cleared GRN" for the pending case [S p6].
- **[D403](cards/D403.md)** D403 Rename an offer type (4 pages): List omits Discount On Collection Item seen in D324/D338 [S; I].
- **[D442](cards/D442.md)** D442 Commission on total including additional charges (11 pages): Example total 3975 but commission shown as 577 × 2% = 11.54 [S p10].
- **[D470](cards/D470.md)** D470 Hold a stock transfer (5 pages): Number shown as HD-ST00012 then Hyp-ST00012 [S p2, p4].
- **[D471](cards/D471.md)** D471 Loyalty points of a customer (2 pages): Page title says "How apply offer coupon to sales invoice" (wrong title) [S p1].
- **[D483](cards/D483.md)** D483 Multiple food coupons (4 pages): Both Save and Save&Print given key F8 [S p4].
- **[D548](cards/D548.md)** D548 Receive stock for an auto batch item (5 pages): Text says "manual batch item" in the auto batch guide; D548 and D549 text identical [S p1].
- **[D557](cards/D557.md)** D557 Day-to-day expenses (5 pages): Table shows credit to "Telephone Expense Payable A/c", text selects Petty Cash as credit account [S p4].
- **[D580](cards/D580.md)** D580 Sales return amount as customer advance (3 pages): Text says Save Advance Amount "returns cash" (wrong) [S p2].
- **[D598](cards/D598.md)** D598 Send reports by email or SMS (4 pages): Text report by email said to arrive as PDF attachment despite "as Email body" [S p3].
- **[D633](cards/D633.md)** D633 Cash from register to bank (2 pages; OCR): Save & Print key F5 here; Save (F8) [S].


## Settled on the live original (2026-12-28)

Evidence: `QUESTIONS_FOR_ORIGINAL.md` (answers section) and `F:\HDPOS_Files\HDPOS_Investigation\live_parity\STEP0\`.
"Observed" means seen on screen; "read" means read from the original's own database with SELECT only.

| # | Result | How |
|---|---|---|
| C1 | **Settled: rounded.** Round off 1: 101.40 becomes 101.00 (Roundoff Amount -0.40), receipt Grand Total 101.00. The main screen still shows 101.40; the rounding shows in Returnable Amount / Pay Now. | observed (Q7) |
| C2 | **Partly settled.** Points = conversion factor × invoice grand total, whole points, only from the "Minimum Amount For Loyalty" up (live: minimum 100, factor 1; 11775 gave 11775 points). A sales return takes back the same number of points (839 return gave -839). Bonus and the exact band limit were not tested. | read (Q8) |
| C3 | **Partly settled.** A paid (Cleared) GRN in Edit GRN: only Supplier Invoice Number and Supplier Invoice Date can be changed; everything else is greyed. "Complete Edit GRN" is a separate tile. The pending case was not tested (no pending GRN in the data). | observed (Q9) |
| C4 | **Settled.** Each tax structure stores its own letters: A = Basic Price After Discount, Y = Basic Price Before Discount, Z = MRP, and each tax names its base. The live GST@5 / GST@18 structures tax on **A**. Check: 40.00 at GST 18% gives basic 33.898, CGST 3.05 and SGST 3.05. | read (Q10) |
| C5 | **Settled (fields).** Assign ReOrder Quantity has "Reorder when stock is less than" (minimum), "Maintain Maximum Stock" (on: "Maximum stock to keep" is used and "Item reorder stock" is greyed; off: the other way round), "Item reorder stock" and "Minimum stock required for eShop". Manage Stock > "Show only items to be reordered" lists only items below the minimum (live: 0 items). So reorder quantity = maximum − current stock when Maintain Maximum Stock is on, else the fixed reorder stock. | observed + read (Q11) |
| C6 | **Settled: normal double entry.** Sales return: Sales A/c Dr, sales tax Dr, Cash Cr. Purchase return: Purchase A/c Cr, purchase tax Cr, Supplier Dr. | read (Q12) |
| C7 | **Settled.** A new database has no Prefix Template: the number is location prefix + document prefix + number padded to "Minimum Code Length" (Hyp + -I + 00013 gives Hyp-I00013). No fiscal year. Template tokens offered: dd, ddd, MM, MMM, yyyy, CASHREGISTER, FISCAL YEAR; "Change" opens "Change Fiscal Year" (Current / New Fiscal Year). | observed + read (Q13) |
| C8 | **Settled: credit means we owe.** A GRN credits the supplier ("Credited based on Received Item Entry ..."), a payment or purchase return debits it. | read (Q14) |
| C9 | **Settled for the invoice: not FIFO.** The cost stored on an invoice line is the item's purchase price at the time of sale, with tax (Hawkins Kadai: 853.08 + 5.5% = 900 in 2016; 853.08 + 18% = 1006.63 after the tax change). The opening-stock layer (cost 0) was never used. FIFO, if any, is only in reports (not checked). | read (Q15) |
| C10 | **Partly settled.** A manual-batch item opens "Select Item With Batch" for the cashier to pick (observed with one batch). The live data has no auto-batch item, so the auto rule was not tested. | observed (Q16) |
| C12 | **Settled.** "Consider Fractional Days In Penalty Calculation" is in **General Settings, Penalty group**, beside "Consider Penalty in Credit Limit". | observed (Q18, `19_Settings_Deep/05_General`) |
| C13 | **Settled (base).** Invoice Settings has "Calculate Sales Executive Commission on Grand Total with Additional Charges", ON in the live data. So the base is the grand total, with additional charges when the box is ticked. | observed + read (Q19) |
| C14 | **Settled by data shape (inferred).** A sales return stores separate flags: IsReturnMadeByCash, IsAdvanceAmount, IsIssueStoreCredit, IsIssueGiftCard, IsIssueCheque, IsBankTransfer. Save Advance Amount is its own way to refund: it keeps the money as advance and pays no cash. Not run live. | read (Q20) |
| C11 | **Settled.** The number shows JV while the form is empty and turns into CP once Petty Cash (credit) and an expense (debit) are picked. The saved document type is "Cash Payment". Open Cash Register on the billing screen makes the same Cash Payment (CP), not a Cash Transfer (D628 note wrong). | observed + read (Q17, Q22) |
| new | **Two item offers on one line are impossible.** A second "Discount On Item" offer for the same item and quantity is refused at save ("... already exist in offer ..."), so preference weightage never has to add two item offers. | observed (Q23) |
