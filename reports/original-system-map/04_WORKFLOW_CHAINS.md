# Workflow chains A–K

Date: 19 December 2026. Live original NOT_OPENED this run. Chains use PDF, OLD_NOTE, and SCHEMA.

## A. Masters

Company → Business Location (prefix, warehouse, printer profile) → Warehouse → Cash Register → Employee/Login → Access Rights.

Item needs Category, sales tax, purchase tax, measuring unit, optional batch/label/BOM flags. Customer may have group and price list. Choosing a Wholesale customer on a bill re-priced lines. OLD_NOTE test sale.

Handoff: billing reads Items, ItemPrices, Tax, Customers, Price Lists. GRN writes last purchase price back onto the item. INFERRED from GRN form showing last purchase price.

Tables: Items, Categories, Items_Categories, MeasuringUnits, Taxdefinitions, TaxStructures, Customers, CustomerGroups, PriceLists, BusinessLocations, CashRegisters, Employees, Logins, AccessRights. SCHEMA names.

## B. Purchase

```mermaid
flowchart LR
  PO[Purchase Order] --> GRN[GRN]
  GRN --> StockIn[StockTransactions PURCHASE]
  GRN --> Price[Item last purchase / sales / MRP]
  GRN --> Pending[Supplier pending]
  Pending --> Pay[Make Payment]
  GRN -->|Pay In Cash| AutoPay[Supplier payment created]
  AutoPay --> Drawer[CashRegisterTransactions]
  GRN --> FA[FATransactions]
```

OLD_NOTE: GRN Hyp-R00005, Pay In Cash, stock +20, payment Hyp-SP00007, drawer down 800.10, FA purchase and tax debit, supplier credit, then petty cash credit.

Held GRN uses hold, not a second table family. PDF: pick held GRN. UNTESTED this run.

## C. Sale

```mermaid
flowchart LR
  Lookup[Barcode / name / search / batch picker] --> Grid[Invoice grid]
  Grid --> PriceRules[Price list / offer / spot / tax]
  PriceRules --> Pay[Express Pay or Pay Now]
  Pay --> SI[(SalesInvoices Saved)]
  SI --> StockOut[StockTransactions SALES]
  SI --> Drawer[Cash / card slip / cheque]
  SI --> FA[Sales + tax + cash FA]
  SI --> Loyalty[Loyalty if enrolled]
```

Hold F6 keeps the bill without a saved number. OLD_NOTE. Estimate F11 writes Status=Estimate on SalesInvoices. SCHEMA.

Pay Now tabs named in the workflow report: Cash, Card, Cheque, Store Credit, Advance, Approved Pending, Gift Card, Bank Transfer, Food Coupon, Sales Return, Exchange.

Empty F8: `Invoice Quantity is zero.` OLD_NOTE.

## D. Return

Composite Sales Return on the main toolbar can return without an invoice and defaults to Store Credit. Set-Up Sales Returns defaults to Return Cash. OLD_NOTE.

SCHEMA: return lines are InvoiceItem objects linked by `SalesReturns_SalesReturnItems`. Stock comes back. Refund mode writes cash, gift card, cheque, bank, or advance. INFERRED from UI tabs plus tables.

## E. Stock

Warehouses include a correction warehouse and transit flags. OLD_NOTE.

Manage Stock → correction / dump / drill down / ledger.
Transfer Stock → request, hold, transit, receive.
StockTransactions is the movement log. Test transfer Hyp-ST00003 wrote -5 and +5. OLD_NOTE.

Labels, if the item Has Label, sit on this chain. Hidden module. PDF folder A/B label tutorials.

## F. Cash

Start / session → bill and GRN cash posts → Current Amount → Transfer Document → bank or another register → mismatch on adjustment drawer → End / close count.

This catalog has CashRegisterTransactions 31 rows and CRSessions tables. SCHEMA.

PDF CR session tutorials describe Login Pending / Active / Logged Out. E-072 recorded a wording conflict with a later SmartPOS list. Live original not rechecked this run.

Setting `MakeInvoiceAfterStartCashRegister` exists. SCHEMA name.

## G. Money documents

Receive Payment clears customer pending invoices and can keep extra as advance.
Make Payment clears supplier GRNs and can use credit notes.
Cheques move Received → Deposited → Cleared / Bounced.
Gift cards and coupons are payment modes and hidden managers.

Tables: ReceivedPayments, SupplierPayments, Cheques, CreditNotes, GiftCardDetails, Coupons, PaymentDetails. SCHEMA.

## H. Accounts

PDF Accounting Basics: system creates Sales, Purchase, Cash-in-hand, Credit Card accounts. Groups roll into Balance Sheet or P&L.

Every posted sale, purchase, payment, and return writes FATransactions. Manual JV is the exception. OLD_NOTE purchase/sale postings matched the test documents.

FA Setting chooses default posting accounts. OLD_NOTE.

## I. Settings gates

Invoice settings gate warnings, express pay, copies, customer display, cash-register start.
General gates India GST, round off, idle logout.
Code Format gates document numbers.
Tax structures gate GST vs simple tax.
FA Setting gates which accounts receive posts.

India GST tutorials describe In State / Out State. The 10 Dec investigation found Use India GST = OFF on that sample. OLD_NOTE. This SQL catalog still has `InvoiceLevelTax`, `InState`, `UseItemLevelTax` columns. SCHEMA. Whether GST UI is visible on the current EXE is UNTESTED this run.

## J. Reports and print

Every printout is a report: query + XML layout. Reports manager clones, modifies, designs, runs. Barcode stickers need a Stickers layout. OLD_NOTE.

Sales invoice print reads SalesInvoices + InvoiceItems. Layout fields must exist on the report query. OLD_NOTE XML4 review.

## K. Hidden and extra

Offers, gift cards, loyalty, labels, BOM/make, KOT/dining, appointments, salary/payroll tables, WooCommerce, Paytm/Pine Labs, disconnected sync.

Payroll has 53 tables by name (Salary*, Leave*, Attendance*). SCHEMA classification. Those screens were not in the 58 visible Set-Up pages.

## Cross-chain rule

If a later screen shows a number, find the document that wrote it:

| Later screen | Reads rows written by |
|---|---|
| Stock Ledger | GRN, sale, return, transfer, correction |
| Cash Register Transaction | sale, return, GRN cash pay, receive payment, transfer, payout |
| Customer Ledger | invoice pending, receive payment, return, loyalty/store credit |
| Supplier Ledger | GRN, make payment, purchase return, credit note |
| Daily Sales / P&L | saved invoices and FA posts |
| F12 offer panel | Offers applied onto the in-progress invoice |
