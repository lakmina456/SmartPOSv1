# M00 Main billing screen

- **Id:** M00
- **Title:** Main invoice / billing screen
- **Parent:** application start after login
- **How opened:** default startup window. PDF Mastering ch.3; OLD_NOTE workflow report.
- **Keys:** F2 qty, F3 price, F4 remove, F5 express pay, F6 hold, F7 pick held, F8 pay now, F10 cancel, F11 estimate, F12 offers. Alt+B barcode, Alt+I item name, Alt+T search code. OLD_NOTE.

## Preconditions
Billing is scoped to the selected business location and cash register. PDF Mastering ch.3. Cash register and location cannot change while a bill is in progress. OLD_NOTE.

## Areas
Header identity, item entry, invoice grid, 14 toolbar tiles + gear, 9 right-panel buttons, totals, customer, sales executive, pay buttons. OLD_NOTE screenshots 01.

## Empty-invoice messages (OLD_NOTE behaviour_map 23)
- F2: `There is no item to Change the Quantity.`
- F4: `There is no item to remove.`
- F6: `There is no invoice in progress.`
- F7: `There are no held invoices.`
- F8: `Invoice Quantity is zero.`
- F11: `There is no invoice in progress.`
- F5 empty: `Invoice amount is zero.` OLD_NOTE entry 24.

## Documents
In-progress bill lives in memory until Hold or Save. Saved row is `tbl_DYN_SalesInvoices`. SCHEMA Status values include In Progress, Saved, Estimate, Canceled.

## Side effects on save
Stock out, cash/card/cheque, FA double entry, loyalty if enrolled. OLD_NOTE test sale.

## Tables
Read: Items, ItemPrices, Tax*, Customers, Offers, ConfigSettings. Write on save: see `07_DB_DOCUMENT_POSTING.csv`.

## Live check
NOT_OPENED this run. Prior live notes dated 2026-12-12.

## SmartPOS today
UNVERIFIED this run. MainWindow is locked. Code-only compare is not PARITY_OK.
