# SmartPOSv1 GRN / Purchase (Set-Up > GRN): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/08_GRN_Purchase/` (0061-0067).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0061, 0067 | GRN Manager (open; after the test GRN is saved) | `Views/GrnManagerView.xaml(.cs)` (new, page inside Set-Up) |
| 0062, 0063, 0065 | New GRN (empty; item added by barcode; ready to save) | `Views/GrnWindow.xaml(.cs)` (new; also continue held / draft, edit and view) |
| 0064 | Supplier Management picker | `Views/SupplierManagerView.cs` (`SupplierManagerWindow` host; the XAML window was replaced in the folder 12 pass) |
| 0066 | Manage Cash Register picker (Pay In Cash) | `Views/CashRegisterManagerView.cs` (`CashRegisterManagerWindow` host; the XAML window was replaced in the folder 10 pass) |
| data | suppliers, GRNs, supplier payments | `Models/Purchase.cs`, `Services/StoreData.Purchases.cs`, `Models/StoreSetup.cs` (`CashRegisterInfo` columns) |

Not built or run, so **untested** until built on Windows. 0061-0065 are 1456 px wide (1 px ≈ 1.32 WPF units); 0066 and 0067 are 1019 px wide (1 px ≈ 1.88).

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| GRN Manager tool strip | n/a | 40 px tiles in groups 4 / 4 / 2 and the help tile |
| GRN Manager filters | n/a | From Date / To Date (today), Show In Date Range, Show Only Pending, Show Only Held, search / ! / -> |
| GRN Manager list | n/a | 22 px bold rows of four wrapped lines, Business Location, GRN Number, Date (newest first), GRN Age, Is Payment By Cash, Item Received Date, Status, Warehouse Name, Supplier Name, Payment Status, Grand Total, Total Tax Amount and more; "Total Records : n" |
| Saved GRN (0067) | n/a | lists at the top with Status Saved and, when paid in cash, Is Payment By Cash Yes and Payment Status Cleared |
| New GRN header | n/a | Select Business Location, GRN Number link, Filter Hierarchy (grey), Barcode, Item Name, Search Code, By Template (grey), Supplier Invoice Number / Date, Date link, Received Items On Date, Receive Items with existing Purchase Order, PO Number (grey), Add All Items (grey), Supplier, Payment Terms days, Warehouse, and the option row |
| New GRN tool bar | n/a | 40 px tiles in groups 2 / 5 / 1 / 7 / 1 / 2 with the greyed ones of 0062 |
| Item entry (0063) | n/a | barcode + Enter adds the item with quantity 1; Item Name and Search Code find one item or open a picker; focus goes to the quantity (Keep Focus on Last Added Item) |
| Item grid | n/a | the 19 columns of 0065 with 20 px grey headers on four lines and 24 px bold rows; the line maths match 0065 (20 x 40.00 incl. GST 5% = 38.10 / 762.00 / 38.10 / 40.01 / 800.10, markup 24.98, margin 19.99) |
| Bottom panel | n/a | Number of Packages, Receiving Employee, Note + Pick Message; Discount On Total Before Tax, Discount Percent / Flat, Apply Discount, Invoice Discount Amount, Current Advance With Supplier, Additional Charges + Apply For Effective Price; SubTotal Before Tax, Total Tax Amount link, SubTotal, Round Off, Total Amount, Use Supplier Advance Amount, Pay In Cash, Grand Total |
| Buttons | n/a | Clone (grey on a new GRN), Hold, Save In Draft (Ctrl+S), Save & Print (F5), Save (F8), Cancel |
| Supplier picker (0064) | n/a | 712x499, two tile rows, Show Images, pending-payment filter, Active / Inactive / All, Image / Supplier Code / Name / Search Code / VATNo / CSTNo...; Add / Edit / View / Delete, statement, ledger, GRN history, payment history and CSV export work |
| Cash register picker (0066) | n/a | 887x497, tiles, Show General / Adjusted / All, Location Name / Register Number / Register Name / Is Main Cash Register / Current Cash Amount / Is In Use, plain OK / Cancel |
| Saving a GRN | n/a | stock goes up, the item's purchase price, sales price and MRP change, the supplier is recorded; Pay In Cash pays the grand total from the register picked in 0066 and records a supplier payment |
| Held and draft GRNs | n/a | keep the entry and its number without touching stock; Continue / Pick Held carries them on |
| Pay Supplier | n/a | pays what is pending on a saved GRN from a picked register |
| Edit / Delete GRN | n/a | delete takes the stock back out and returns cash payments to their registers (refused if the stock is sold); edit does that, then saves again with the same number |

## Rechecked in the folders 08-13 pass
| Area | Was | Now |
|---|---|---|
| Supplier picker (0064) | became 1000 x 560 with the Upload tile when the manager moved to a Set-Up page | 712 x 499 when picking, and Upload Suppliers shows only on the Set-Up page |
| Cash register picker (0066) | became 1000 x 560 with two-line rows | 887 x 497 when picking, four-line rows, column widths Location 123, Register Number 166, Register Name 119, Is Main 202, Current Cash 204, Is In Use 72 |
| GRN Manager (0067) | | column widths and tile groups 4 / 4 / 2 checked again: no change needed |

## Still different / guessed
- Only "Add GRN" shows a tooltip in the reference. The other GRN Manager tile names are guesses: Add GRN From Purchase Order and Add GRN By Template (not built), View, Continue Held / Draft GRN, Delete, Edit, Pay Supplier, Show / Hide Columns, GRN Note.
- New GRN tool bar names are guesses: Remove Selected Item, Pick Held GRN, Add Items From Purchase Invoice (grey), Add Item Variants (grey), Purchase Price History, Print Barcode Labels (13 Dec: opens the sticker sheet form with the GRN's items), Sort Items By Name And Renumber, Show Stock, Calculator (not built), Import Items From Excel (not built), Set Expiry Dates (not built), Create New Item, Item Variants (not built), Measuring Unit Conversion (grey), Label Manager (grey), Set Sales Price By Markup Percent, Apply Item Discount To All Items, Set Sales Price Equal To MRP For All Items.
- Show Only Pending is taken to mean draft GRNs; Show Only Held means held GRNs.
- The GRN Manager's columns after Total Tax Amount are cut off in the reference; Supplier Invoice Number, Pending Amount, Due Date and Receiving Employee are guesses.
- Scanning an item already on the GRN adds 1 to its quantity instead of a second line (not visible in the reference).
- In 0065 some cells stay white on the selected row (S No, Barcode, Item Name, Invoice Level Discount, Tax Name, Effective Rate); SmartPOS copies the look, and the editable cells are Qty, Unit Price Before Tax, Item Level Discount, Effective Rate, Sales Price and MRP (Tax Name is changed by double-click).
- Purchase orders, templates, printing, expiry dates, Excel import and variants are not built; their controls are grey or say so.
- Supplier tiles after Delete are guesses (Supplier Statement, Export Suppliers to Excel, Supplier Ledger, Mail (not built), GRN History, Purchase Order History (not built), Supplier Payment History, Merge Suppliers (not built)).
- Cash register tiles after Delete are guesses; Edit Cash Register is not built; Show Adjusted lists none.
- The small Add / Edit / View forms of suppliers and cash registers do not appear in the screenshots.

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Save & Print on a GRN prints a GOODS RECEIVED NOTE slip (F120). GRN Manager, Purchase Orders and Purchase Returns can also be put on the billing tool strip (F123).
