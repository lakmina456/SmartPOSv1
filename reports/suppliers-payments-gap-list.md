# SmartPOSv1 Suppliers and Payments (Set-Up > Suppliers / Make Payments): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/12_Suppliers_Payments/` (0087-0090).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.89 WPF units).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0087 (and 08/0064 as picker) | Suppliers | `Views/SupplierManagerView.cs` (new; `SupplierManagerWindow` host; old XAML window deleted) |
| 0088 | Supplier Information | form in `Views/SupplierManagerView.cs` |
| 0089 | Make Payments | `Views/MakePaymentsView.cs` (new Set-Up page) |
| 0090 | Make Payment To Supplier | `MakePaymentWindow` in `Views/MakePaymentsView.cs` |
| data | supplier payments, advances, other pending | `Models/Purchase.cs`, `Services/StoreData.Purchases.cs` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Suppliers | picker only | Set-Up page; tiles Add / Edit / View / Delete, ledger / upload / export, two mail tiles, GRN / PO / payment history, Merge alone on row 2; Show Images, pending within n days, Active / Inactive / All; sorted on Is Preferred Supplier |
| Supplier Information (0088) | small form | code, name, search code; General (VAT / CST / TIN / PAN / GST), Address, Financial Account; Preferred, Is Active, Payment Terms, Contact Info; picture; Display Name |
| Make Payments (0089) | n/a | payments newest first, From / To only while Show In Date Range is ticked, rows grow to fit the Note; View; Delete puts the GRNs back to pending, takes back the advance and returns cash to the register |
| Make Payment To Supplier (0090) | n/a | 1000 x 735; current advance, GRN pending, other pending, Clear Other Pending Amount, payable; GRN Info with select all / adjust / unselect all; coloured totals; payment tabs; Note; Save & Print (F5), Save (F8), Cancel |
| Payment maths | n/a | the payment clears the selected GRNs by due date, then other pending when ticked; the rest becomes an advance; cash comes out of the picked register |

## Still different / guessed
- The reference shows no tooltips; the names after Delete are guesses.
- Not built: Upload Suppliers, both mail tiles, Purchase Order History, Merge Suppliers, Pick Message, printing the payment voucher, the Cheque / BankTransfer / Discount / Credit Notes tabs' own actions.
- Only the Cash tab shows in 0090; the Financial Account tab's content is a guess.
- Columns after Address 1 are past the right edge of 0087 (guesses).

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Pick Message in Make Payment (F111) and printing the payment voucher (F120).
