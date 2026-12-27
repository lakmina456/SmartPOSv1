# Documents of the original: what is created, numbered, printed and sent

Built from the guide cards. "S" = a guide states it, "I" = inferred, "U" = unknown.

## 1. Document types

| Document | Created from | Key states | Printed / sent | Cards |
|---|---|---|---|---|
| Sales Invoice | Main screen: Express Pay (F5), Pay Now (F8) > Save Invoice (F8) / Save & Print Invoice (F5) | Held (Hold F6, Pick Held F7), saved; payment Pending/Cleared; delivery Delivered/Not Delivered | Printed on save (Express Pay prints if "Print Invoice In Express Pay"); copies = Number of invoices to print; second receipt + additional receipts / KOT; email and SMS to customer; optional file (PDF/XML) | D004, D012, D410, D437, D532, D593, D677, D680 |
| Estimate | Pay Now > Save Estimate (F12) / Save & Print Estimate (F11) | Saved; can become invoice | Print, email, SMS | D004, D597 |
| Advance Booking | Pay Now > Save Booking (F7) / Save & Print Booking (F6); delivery date, exact date, mode | Is Closed No/Yes (edit creates new doc and closes old) | Print, SMS | D004, D265, D397, D490, D493 |
| Sales Return (cash, store credit, cheque, bank transfer, gift card, advance; with or without invoice; composite) | Set-Up > Sales Return; main screen Composite Sales Return | Saved; return mode | Accept / Accept & Print | D353, D371, D375, D376, D416, D485-D488, D509, D580 |
| Receive Payment / Advance Receive Payment / payment from finance agency | Set-Up > Receive Payment, toolbar | Saved; adjusts pending invoices (Adjust Balance) | Save / Save & Print; SMS | D536, D541-D544, D543, D626 |
| GRN (simple, advanced, by template), Receive Item Entry | Set-Up > GRN / Receive Item | Held (no stock effect), In progress, Pending (unpaid), Cleared (paid), SavedInDraft from Excel | Save / Save & Print | D302, D394, D399, D409, D467, D525, D586, D646, D695 |
| Purchase Order | Set-Up > Purchase order; auto from reorder | Held when its GRN is held | Save / Save and Print | D431, D451, D695 |
| Purchase Return | Set-Up > Purchase Return | Draft (edit only as draft; convert to draft deletes original and its credit note) | Save / Save & Print | D374, D395, D401, D575 |
| Make Payment to Supplier | Set-Up > Make Payments; from GRN Manager | GRN cleared; cheque issued/cleared/cancelled | Save / Save & Print; cheque print | D504-D506, D516, D529, D558, D658 |
| Stock Transfer, Stock Correction, Dump stock, Transfer request, company-to-company, container transfer | Transfer Stock, Manage Stock | Held; In Transit / Transit Completed; Stock Transfer Request completed | Save / Save & Print; sequence slip | D307, D358, D385-D388, D469, D470, D512, D523, D552, D632 |
| Cash Transfer (incl. empty register, start/end register, open register payout) | Transfer Cash, toolbar | Missing amounts to adjustment register; cheques marked Lost | Save (F8) / Save & Print (F5) | D407, D408, D628, D633-D637, D684 |
| FA Transaction Document (Cash/Bank Payment, Cash/Bank Receipt, Money Transfer, JV), Issue Cheque | Financial Transactions | Cheque Issued/Cleared/Cancelled | Print (format in printer setting) | D284, D464, D497, D557 |
| Customer Receipt / Customer Item | Customer Receipt | Workflow statuses: Received → custom → Delivered | Save & Print; email/SMS on status | D518, D539, D594 |
| Make / Break (BOM), Make Plan | Make and Break | Saved | Print format exists (Make Plan) | D475, D510, D565 |
| Sold Package | Packages > Sell Package | Issued / Cancelled | Email/SMS | D349, D478, D592 |
| Gift card issue / recharge / cash-out | Gift Card | Balance, expiry | Print Gift Card on issue | D415, D465, D555, D660 |
| Change Price document | Change Price Manager | Saved | Format in printer setting | D565, D645 |
| Salary statement | Salary Statement Sheet | FA effect confirm | Payslip | D435 |
| Loading Document | Material Loading | — | Sequence barcode printer | D368 |
| Delivery Challan | Pay Now "Print Delivery Challan"; Sales Invoice Details | — | Print | D004, D130 |
| Time token, appointment | Items with time token; Appointment | New/updated/cancelled | Email/SMS | D308, D398, D494, D601 |

## 2. Numbering
See SETTINGS.md §6. Each document type has a Code Format per business location; number shows on the screen before saving and can be edited (with warnings); held documents keep blank numbers until saved (GRN held shows blank number, D467); numbers must be unique (D469, D470).

## 3. Save versus Save & Print, and what prints
- Most documents offer **Save** and **Save & Print** (key pairs F8/F5 on Pay Now and cash transfer; F7/F6 booking; F12/F11 estimate) (D004, D633).
- **Express Pay (F5)** saves with the default payment mode and prints immediately when "Print Invoice In Express Pay" is on (default on in the screenshot) (D004, D437, D677).
- The report used comes from the business location's Printer Setting profile: Document Type → Report Format (D565, D602, D690). The printer: second/additional receipts name their printer (D377, D680); the main print uses the configured route with no dialog unless "Ask For Print Format And Printer On Every Print" is on (D004); D677 p17 implies the Windows default printer is used for the main invoice. **U**: whether the profile also stores a printer per document.
- Reprint: Sales Invoice Details "Print as Original Invoice (F8)" and reports with a printer picker (D130, D587).
- Files: "Save Invoice as File" writes PDF (default) or XML at save time to a path template (D366). Reports have a separate Save as PDF button that needs a PDF creator (D577).

## 4. Editing and deleting
- Sales invoice: Edit keeps the number (D496); delete removes its FA transactions and any sales return (D351); bulk delete by search (D350); missing numbers can be shifted (D520).
- GRN: edit rules depend on payment (D394/D399 conflict); RIE not paid in cash: clone then delete old (D396).
- Purchase return: only as draft (D395, D401). Advance booking: edit creates a new document (D397).
- Backups are suggested before bulk changes (Excel uploads, bulk deletes, renumbering) (D302, D350, D520).

## 5. Accounting effects (stated examples)
- Cheque cleared: customer credited, bank debited (D519). Supplier credit note payment: SCN account credited, supplier debited (D658). Card commission: collected from customer or absorbed (D479). Food coupon commission in cash register and FA (D484). Default sales/purchase/return/exchange accounts in FA Settings (D367). Company-to-company stock transfer makes no FA entries (D523).
