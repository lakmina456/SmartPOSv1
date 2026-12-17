# SmartPOSv1 Customers (Set-Up > Customers, billing customer picker): gap list

Compared on 12 Dec 2026 against `HDPOS_Investigation/screenshots/11_Customers/` (0084-0086).
Not built or run, so **untested** until built on Windows. Screenshots are 1019 px wide (1 px ≈ 1.89 WPF units).

| Ref | Screen | SmartPOSv1 file |
|---|---|---|
| 0084, 0086 (and 05/0032 as picker) | Customers with the Customer Group pane | `Views/CustomerManagerView.cs` (new; `CustomerManagerWindow` host; old XAML window deleted) |
| 0085 | Customer form | form in `Views/CustomerManagerView.cs` (`DetailFormWindow`) |
| groups | Customer Group Manager | `CustomerGroupManagerView` / `CustomerGroupManagerWindow` in `Views/CustomerManagerView.cs` |
| loyalty | Loyalty Transaction Details | `Views/LoyaltyTransactionWindow.xaml(.cs)` |
| data | customers, groups, loyalty | `Models/Customer.cs`, `Services/StoreData.Customers.cs` |

## Fixed
| Area | Was | Now (matches reference) |
|---|---|---|
| Manager | picker only | Set-Up page; tile groups 5 / 2 / 3 / 3 / 8 / 4 / 1 as 0084; group pane (Show All, search, Name / Description) that narrows the list; orange arrow hides the pane |
| Filters | n/a | Show Images, pending payment within n days, Show Active / Show Inactive / Also Show InActive; list sorted by Name |
| Loyalty tiles | n/a | follow the selected customer: greyed when not enrolled (0084), live when enrolled (0086) |
| Reports | n/a | Birthdays And Anniversaries (next 30 days), Customer Sales Summary, Customer Sales Invoices, Customer Ledger, Customer Price List, CSV export |
| Groups | n/a | Add / Edit / View / Delete customer groups; new groups appear in the customer form and the pane |
| Icons | n/a | the cu_ tiles are redrawn in `Assets/Toolbar/make_icons.py` with `_off` copies |

## Still different / guessed
- The reference shows no tooltips for this screen; all tile names are guesses from their icons.
- Not built: Customer Documents, Sales Executive, Redeem / Adjust Loyalty Points, Import Customers, Print Customer Labels, the four email / SMS tiles, Customer Offers, Customer Group Tree, Advanced Filter.
- Columns after Telephone Number are past the right edge of 0084 (guesses).

### Billing, dialogs and printing pass (17 Dec 2026, compiled 0 errors / 0 warnings, not run)
- Closed: Redeem Loyalty Points (points to store credit at Set-Up > Loyalty Points' rate) and Adjust Loyalty Points (plus or minus with a reason), both shown in Loyalty Transaction Details (F121). Their small forms are our own; the reference does not open them.
- Changed: points earned come from the active loyalty setting (F116).
