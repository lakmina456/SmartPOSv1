# System spine

The original POS is two areas. PDF Mastering chapter 3:

1. **Billing counter** — main invoice screen. Work stays inside the selected business location and cash register.
2. **Set-Up** — every other master, document manager, report, and setting. Access Rights can hide Set-Up from a cashier.

```mermaid
flowchart TB
  Login[Login / company / location / register] --> Main[Main billing]
  Main --> SetUp[Set-Up hub 4 pages + 20 hidden]
  Main --> Pay[Pay Now / Express Pay / Estimate]
  Pay --> SI[(SalesInvoices + InvoiceItems)]
  SI --> Stock[(StockTransactions)]
  SI --> Cash[(CashRegisterTransactions)]
  SI --> FA[(FATransactions)]
  SetUp --> Masters[Items Customers Suppliers Tax]
  SetUp --> GRN[GRN / PO]
  GRN --> Stock
  GRN --> FA
  SetUp --> Reports[Reports / stickers / layouts]
  SI --> Reports
  Settings[ConfigSettings + FA Setting] --> Main
  Settings --> GRN
  Settings --> FA
```

## What connects the modules

A saved document is not finished when the header row exists. The old workflow test proved a cash sale and a cash GRN moved:

- item stock
- the cash drawer balance
- financial transactions
- daily sales and P&L

to the same amounts, with no extra journal typed by the user. OLD_NOTE workflow report. PDF Accounting Basics: core modules post double-entry accounts automatically.

## Document identity

Numbers come from business-location prefix + type code + running number. Sample prefix in the investigation report was `Hyp`. Code Format settings own prefix, type, length, start. OLD_NOTE.

Held and estimate bills are rows on `tbl_DYN_SalesInvoices`, not separate tables. SCHEMA: Status values in this catalog are Saved, Canceled, Estimate, In Progress.

## Database shape

903 tables, 0 foreign keys. SCHEMA. The app stores an object graph in `tbl_OM_Objects` / `tbl_OM_ObjAttributes` (442 OBJREF links) and `Parent_Child` link tables.

## Settings that change the spine

`tbl_DYN_ConfigSettings` has 352 rows on this install. SCHEMA. Names that gate billing include offer apply, express-pay returnable popup, negative-stock warning, cash-register start before invoice, GST out-of-state tax, label scan rules, weighing-scale barcode slices. See `08_SETTINGS_GATES.csv`. Values were not published.

## Hidden features

20 Set-Up modules are hidden in this V2 layout, including Gift Cards, Loyalty Points, Labels, CR Sessions, Make Plans. Tutorials still describe them. Set-Up search does not find a hidden module until Rearrange unhides it. OLD_NOTE workflow report.
