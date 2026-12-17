# Pending: the 20 hidden Set-Up functions (15 Dec 2026)

**Merged on 17 Dec 2026:** Fa to Fj are REVIEW.md F97 to F106, the gap notes are in reports/setup-hub-gap-list.md and the
hidden-modules table in reports/hdpos-coverage.md is updated. This file is kept as the record.

Written by the Set-Up modules task for whoever merges REVIEW.md, the gap lists and hdpos-coverage.md.
Merge the "F" entries below into REVIEW.md (continue its numbering after the last F entry), add the gap
notes to reports/setup-hub-gap-list.md, and update the 20 rows of the hidden-modules table in
reports/hdpos-coverage.md (status "Built, layout inferred, no HDPOS screenshot").

**Everything here is untested.** This environment cannot build .NET for Windows (no WindowsDesktop SDK).
What was checked here: all four touched files parse with Roslyn (C# 12, 0 syntax errors), and a Roslyn type
check of the whole project against the .NET 8 reference assemblies (without WPF) shows no errors in the new
code other than the missing WPF types themselves. That type check found and fixed one real error (a second
`StoreData.FindRegister`). XAML is not touched. Build on Windows and run the "How to test" steps.

## Reference used

- No screenshot, behaviour map or button audit of any of the 20 exists in HDPOS_Investigation: the V2 layout
  hides them (06_SetUp_Hub/0052, report line 71). So every screen below is **layout inferred, no HDPOS
  screenshot**.
- Fields come from the reference database (`database_schema.xlsx`, tbl_DYN_GiftCardDetails, Coupons,
  CouponUsageHistories, LoyaltySettings, LoyaltyPointsInvoiceRanges / FlatRanges,
  LoyaltyExpirationAndRedemptionSettings, RoundOffs, PackageDefinitions, ExchangePurchases, FinanceAgencies,
  PenaltyDefinations, Appointments, DiningTables, CustomerReceipts, MakePlans, CustomerItems,
  DataMovementRecords, MakeAndBreaks, Notes, Labels, CRSessions, Wishlists). Transfer Data has no table, so
  its columns are a guess.
- Issue Gift Card, Recharge Gift Card, Loyalty Redemption Setting and Add New Loyalty Settings follow the field
  lists in the vendor's own tutorials (`ref_text/`), in the same order and wording.
- All pages use the existing Set-Up list frame (TablePageView / RecordManagerView): same tool strip, tile size,
  fonts, colours, filter rows, search and "Total Records" line as Banks, Offers or Purchase Orders. Item-line
  documents use one shared window laid out like New General PO (0153).
- Icons: only the app's own drawings already in Assets/Toolbar (no new icons, make_icons.py not run). Tiles
  that must grey out without a selected row use icons that have an `_off` drawing.

## Billing API (for the billing side: Pay Now, Receive Payment, sales returns)

All in `Services/StoreData.HiddenModules.cs` (partial `StoreData`), in memory like the rest of this build.
Table names are in `StoreData.HiddenTables`. Sample rows are made the first time any hidden table is read
(`HiddenTable(name)` / `EnsureHiddenModuleData()`), so StoreData's own seed is unchanged.

- **Gift cards:** `CheckGiftCard(number, on)` returns `GiftCardCheck(Ok, Message, Balance, Card)` (not found,
  locked, inactive, expired, no balance). `UseGiftCard(number, amount, documentNumber, at)` takes a payment off
  (throws with the message if it cannot). `RefundToGiftCard(...)` puts money back. `IssueGiftCard(number,
  value, itemName, location, at, expiryDays, invoiceNumber)` for a gift card item sold on an invoice;
  `NewGiftCardCode()` is the Get Code button. `RechargeGiftCard(card, amount, paymentType, register, at, ref)`:
  Cash adds to the drawer, Card adds a card slip, Bank Transfer / Discount move no drawer money.
- **Coupons:** `CheckCoupon(number, customer)` returns `CouponCheck(Ok, Message, OfferName, Coupon)` (status,
  use count, customer-only coupons). Offers keep no discount value, so billing works out the discount from the
  coupon's offer, then calls `RecordCouponUse(number, invoiceNumber, discount, at)`.
- **Loyalty:** `LoyaltyRedemption` (points per 1 store credit, minimum to redeem, expiry) or null when never
  set. `ActiveLoyaltySetting(at, customerGroup)`; `LoyaltyPointsFor(invoiceAmount, at, customerGroup)`: amount
  x the conversion factor of the highest invoice range the amount is over, plus the flat points of the
  highest flat range it reaches (the tutorial's worked example). `CannotRedeemLoyalty(customer, points)`,
  `StoreCreditForPoints(points)`. The sample default setting gives 1 point per 100, matching
  `LoyaltyAmountPerPoint = 100` already used by the Customer Manager.
- **Round off:** `RoundOffFor(total, settingKey = "inv.round_off")` returns rounded total minus total (nearest
  multiple of the setting; 0.01 in the sample, so 0). `RecordRoundOff(at, amount, narration, partyType,
  partyName, documentNumber)` keeps one. `RoundOffRows()` lists kept ones plus those on saved GRNs and sales
  returns.
- **Exchange:** `PendingExchanges(customer)`, `UseExchange(number, amount)`.
- **CR sessions:** `OpenCrSession(register)`, `StartCrSession(...)`, `EndCrSession(...)`.
- **Penalties:** `PenaltyFor(customerGroup, daysDue, pending)` (simple or compound interest per period after
  the payment term).
- **Make & Break:** `RecordMakeBreak(type, item, qty, warehouse, madeBy, note, at, invoiceNumber)` moves stock
  (Break Invoice Item can use it with type "Break"), `CancelMakeBreak(row, at)` puts it back.

Nothing in billing calls these yet; that wiring belongs to the billing work.

## REVIEW entries (merge as F-numbers)

### Fa. Hidden Set-Up functions: data, sample rows and billing API
- What changed: new `Services/StoreData.HiddenModules.cs` (partial StoreData): table names, lazy sample rows
  (two gift cards, two coupons, loyalty redemption setting and a default loyalty setting, a package, an
  exchange, a finance agency, a penalty, an appointment, six dining tables, a customer item and receipt, a make
  plan, a make record, a note, three labels, a closed CR session, a wish list), the billing API above, and
  `DocLine` (one item line of these documents). Sample-row creation writes no event log entries.
- How to test: open Set-Up, show the hidden functions, open Gift Cards: GC24110001 (5,000.00, balance 3,750.00)
  and GC24120002 (2,000.00, expires in 180 days) are listed. Event Log has no entries from opening it.

### Fb. Set-Up routes the 20 hidden functions to their pages
- What changed: `Views/SetUpWindow.xaml.cs` `CreatePage`: one line before the placeholder sends the 20 ids to
  `HiddenModuleSpecs.Get(id, store)`; the placeholder page is now only for ids nothing builds.
- How to test: each of the 20 tiles opens a list page with a tool strip, not "This Set-Up function is not built
  yet in SmartPOS."

### Fc. Gift Cards page
- What changed: `HiddenModuleSpecs.GiftCards` + `HiddenModuleForms.GiftCard / RechargeGiftCard /
  GiftCardTransactions`. Tiles: Issue Gift Card (Insert), View (Enter), Delete, Recharge Gift Card,
  Lock / Unlock, Gift Card Transactions, Print (not built). Filters All / Active / Expired / Locked / Used Up
  and Show In Date Range on issue date. Footer shows total balance.
- How to test: Insert: Issue Gift Card shows Item Name, Gift Card Price (read-only), Gift Card Value, Gift
  Card Number with Get code, Has Expiry / Expiry Days (greyed until ticked), Print Gift Card, OK. Get code fills
  GC<yyMM><nnnn>; OK with an empty value or a used number shows the error. Recharge: pick a card, Amount
  Received 500, Cash, Save, Yes: balance goes up by 500 and the register's cash goes up by 500 (check Manage
  Cash Register). Card needs an approval number and adds a card slip. Lock the card: Recharge then refuses it.
  Delete GC24110001: refused (used). Delete a new unused card: asks, then removes it.

### Fd. Coupons page
- What changed: `HiddenModuleSpecs.Coupons` + `GenerateCoupons`, `CouponUsage`. Columns Coupon Number (CPN
  series), Coupon Name, Description, Created On, Status, Allowed Use Count, Used Count, Offer, For Customer.
  Tiles: Add / Edit / View / Delete, Generate Coupons, Coupon Usage History, Activate, Deactivate, Print (not
  built). Filters All / Active / Inactive / Used, date range.
- How to test: Add a coupon (number is filled, read-only), Generate 5 coupons: five new CPN numbers appear.
  Deactivate one: Status Inactive. A used coupon (none in the sample until billing records one) cannot be
  deleted.

### Fe. Loyalty Points page
- What changed: `HiddenModuleSpecs.LoyaltyPoints` + `LoyaltyRedemption`, `LoyaltySetting`,
  `CheckLoyaltyPoints`, new `LoyaltySettingWindow`. List of loyalty settings with their ranges; footer shows
  the redemption setting. Tiles: Add / Edit / View / Delete, Set Loyalty Redemption Setting, Check Loyalty
  Points, Activate, Deactivate. Adding a setting when no redemption setting exists first asks Yes / No and
  opens Loyalty Redemption Setting (Create), as the tutorial.
- How to test: Set Loyalty Redemption Setting: 100 / 1000, "Loyalty Points Expire After" greyed until "Have
  Expiration Date" is ticked. Add: Add New Loyalty Settings with name, Is Default, Is Active, dates, referral
  points, preference weightage, customer groups, the two range grids with Add Row / Remove Row. Make a setting
  with invoice ranges 0 -> 0.01 and 1000 -> 0.02 and flat range 1000 -> 10, tick Is Default, Save: Check
  Loyalty Points for 1,000 gives 20 (1,000 x 0.01 + 10), for 1,500 gives 40. Deleting the default setting is
  refused.

### Ff. Round Offs page
- What changed: `HiddenModuleSpecs.RoundOffs`: kept round offs plus those on saved GRNs and sales returns
  (Source column), Add / Edit / View / Delete for manual ones only, Round Off Settings tile shows the two
  settings, filters All / Manual / GRN / Sales Return, date range, footer total.
- How to test: Add a round off of -0.25 with a narration: listed as Manual. Edit or delete a GRN row: refused
  with "This round off belongs to GRN ...".

### Fg. Item-line documents: Packages, Exchange Items, Customer Receipts, Make Plans, Wish Lists
- What changed: new `DocumentWindow` (header fields in two columns, Barcode / Item Name entry with "...", item
  grid, Remove Selected Item, totals, Save (F8) / Cancel) with a `DocSpec` per page. Packages: paid / free
  qty, discount, effective unit price, Activate / Deactivate, Sold Packages list (empty until billing sells
  one), Sell Package (not built). Exchange Items: items at cost, total and pending amount, cannot delete once
  used. Customer Receipts: lines are the chosen customer's Customer Items. Make Plans: status Planned / In
  Progress / Done, Mark Done tile. Wish Lists: price, qty, note, added on.
- How to test: Packages > Add: type part of an item name, Enter: the item is added (picker when several
  match); edit Paid Qty 4, Free Qty 1: Total Qty 5, Effective Unit Price = Total / 5. Save with no item:
  "Please add at least one item." Cancel after editing a saved package leaves its lines unchanged.

### Fh. Finance Agencies, Penalties, Customer Items, Notes
- What changed: plain list pages (Add / Edit / View / Delete). Finance agency names must be unique; Penalties
  have a Check Penalty tile; customer items get a CI number and cannot be deleted once on a receipt.
- How to test: Penalties > select the sample (Wholesale, 30 days term, 2% a month, simple) > Check Penalty:
  10,000 pending, 75 days gives 200.00 (45 days late = 1 full month); 95 days gives 400.00. Notes > Add: date
  and login fill themselves.

### Fi. Appointments, Dining Tables, CR Sessions
- What changed: Appointments form with date, start and end time (clash check per employee), Mark Completed,
  Mark No Show and Cancel (each asks a reason), filters by status, Today Only, date range. Dining Tables:
  Reserve Table (customer, date, time), Mark Occupied / Free, Release, filters Free / Occupied / Reserved,
  unique table number per location. CR Sessions: Start Session (register, employee, opening amount, add to
  drawer), End Session (keeps the drawer total), View, Open / Closed filter.
- How to test: add two appointments for one employee at overlapping times: the second is refused. Start a
  session on 02 - Counter One with 1,000 and "Add ... To Cash Register" ticked: the register's cash goes up by
  1,000; starting a second one on the same register is refused; End Session closes it.

### Fj. Make & Break, Labels, Data Movement, Transfer Data
- What changed: Make & Break: Manual Make (item, qty, warehouse, made by) adds stock and keeps the record;
  Cancel puts the stock back; filters Make / Break / Cancelled. Labels: Add Labels (prefix, start, count;
  refuses used numbers), Edit status / warehouse, Find Missing Label Numbers, Print (not built), sold labels
  cannot be deleted. Data Movement and Transfer Data: list, filters and View; Export / Import and Send / Receive
  tiles say "not built yet" (there is no database to move).
- How to test: Manual Make 3 of an item: Item Manager stock goes up by 3; Cancel: back down by 3. Add 5 labels
  SN...001-005, delete 003, Find Missing: lists 003.

## Gap notes (for reports/setup-hub-gap-list.md)

- All 20 hidden functions: built on the shared list frame; **layout inferred, no HDPOS screenshot** for every
  one. If HDPOS screenshots of these screens are captured later, compare and adjust.
- Not built yet (tiles say so): Print Gift Card, Print Coupon, Print Exchange Item, Print Customer Receipt,
  Print Make Plan, Print Label, Sell Package (billing), Data Movement Export / Import, Transfer Data Send /
  Receive.
- Billing does not use gift cards, coupons, loyalty points, round off, exchange or penalties yet; the API
  above is ready for it.
- Exchange Items do not add the exchanged items to stock (the reference keeps them as an exchange purchase;
  how stock moves was not in the reference).
- Gift card items: the sample catalog has no item flagged Is Gift Card, so Issue Gift Card offers a plain
  "Gift Card" item with no price; flag an item Is Gift Card to see its price.
- Loyalty settings limited to item collections (IsUseItemCollection) and time difference (TimeDiff) from the
  reference table are not built.

## AGENT_LOG

An entry for this work is added to AGENT_LOG.md (Set-Up hidden functions).
