# Implementation order (later, not this run)

Do not implement until the user asks. This is the order that keeps the original connections intact.

1. **Masters that billing reads:** items, tax, units, customers, price lists, location, register, login, access rights.
2. **ConfigSettings + FA Setting:** warnings, GST flags, numbering, posting accounts.
3. **Sale save path:** SalesInvoices + lines + payments + StockTransactions + CashRegisterTransactions + FATransactions in one save.
4. **Hold / estimate / cancel** as Status on the same invoice object.
5. **Pay Now tabs** that write PaymentDetails, card slips, cheques, gift card, store credit.
6. **GRN save path** with the same stock, supplier pending, optional cash pay, FA posts.
7. **Returns and receive/make payment** against those documents.
8. **Stock transfer / correction** writing StockTransactions only through the same ledger.
9. **Cash session and transfer documents.**
10. **Offers, loyalty, labels, gift cards, BOM** after the save path exists.
11. **Reports** reading the same tables, not sample stand-ins.
12. **Hidden modules and payroll/CRM tables** last.

SmartPOS persist should move onto the original table names only when the user asks. Until then, map columns; do not pretend 0001–0013 is the original schema.
