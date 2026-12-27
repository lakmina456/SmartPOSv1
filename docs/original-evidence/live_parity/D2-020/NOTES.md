# D2-020 Start Cash Register: live parity (2026-12-25)

## Original observed (user approved each setting change; Save of the Start dialog was NOT clicked)
- Edit Cash Register shows "Is Master Cash Register" only while General Settings > Advance Functionalities > "Allow Cash
  Transfer to Only Master Cash Register" is on (`original_edit_register_no_master_box.png`,
  `original_edit_register_master_box.png`). Master is a flag of its own: 01 is the main register, 02 was made the master.
- With a master set, the tool-strip button Start Cash Register opens the dialog on register 01 (`original_start.png`,
  `original_start_controls.txt`): client 454 x 124, amount 0.00, "..." beside the link, Save and Cancel without keys.
- Select Denomination opens Currency Denominations (`original_denominations.png`, `_controls.txt`): notes 2000 to 1, coins
  10 to 1, small coins 0.50 to 0.01, a total per row, Clear / OK / Cancel. 2 x 100 and 1 x 50 give 250.00 and
  "100(2); 50(1); ". The link opens again with the counts kept.
- Amount entry: typing 300 then Tab gives 300.00 and leaves the counts text; the box shows 300 when it gets the focus;
  letters and minus are ignored ("-5" gives 5.00); 12.345 gives 12.35.
- Put back afterwards: button removed (same 14 tiles and gaps), master unticked on 02 (form reopened, equal to before),
  setting off (General Settings reopened: tabs 1 and 2 pixel-equal to before, tabs 3 to 8 equal by eye to the
  17 December captures).

## SmartPOS changes
`StartCashRegisterWindow` and `CurrencyDenominationsWindow` rebuilt at the original positions, `AmountEntry`, Theme
`GreenBevelButton` and `WinNumberBox`, `CashRegisterInfo.IsMaster` with migration 0018, master box in the register form,
register add / edit / delete / disable now written to the database.

## Compare
`side_by_side_start.png`, `side_by_side_denominations.png`. Text ink boxes: 0 to 1 px on every item measured. The window
frame and the focused-button outline differ (active window in one capture, inactive in the other).
Every entry case above gives the same result in SmartPOS.

## Not proven
What Save posts in the original (cash transfer from the master, started flag, limit check) was not run.

# Save in the original (2026-12-26, approved by the user; evidence save_01 to save_26)
- Before: 01 - Manager's Drawer 87,17,044.68; 02 - Cashier 12,56,101.96; one transfer, Hyp-TD00001.
- Save of 1.00 for register 01 (master 02): no message, back to billing. 01 became 87,17,045.68 and 02 became 12,56,100.96.
- New row on Transfer Cash: Hyp-TD00002, Approved, 26/12/2026 09:52 AM, HDAdmin, from 02 - Cashier, to 01 - Manager's Drawer,
  Is Deletable "No", Start /End Cash Register "Started CashRegister". Note and Reason To Reject are empty.
- View (save_17): "View Cash Transfer", Submitted Cash Amount 1.00, Total Amount 1.00.
- Financial Transactions: no entry for the transfer. Today's list is empty, also with Show Related Transactions, and the unfiltered
  list starts at 23/05/2017. FA Transaction Documents of today: also empty.
  The 2016 transfer Hyp-TD00001 (04:58 PM) has no entry either in FA-posting/transactions_all.txt.
- Delete Transfer Document: asks "Are you sure, you want to delete transfer document?" (title Information, Yes / No). After Yes an
  Error box: "You can not delete this document.This Document was created in older version." Nothing changed.
- Put back and checked: General setting off (screen identical to save_04), 02 not master, tool strip identical to the first list.
- STILL OPEN at the time of writing: Hyp-TD00002 stays, and 1.00 is in register 01 instead of 02.
- Later the same day (corrects "STILL OPEN" above): an ordinary transfer of 1.00 from 01 to 02, Hyp-TD00003, was saved with the user's
  approval. Both balances are the starting figures again. Hyp-TD00002 and Hyp-TD00003 stay in the list. Hyp-TD00003: Is Deletable "Yes",
  Start /End empty, no account entry (evidence save_30 to save_36). The original was closed.
- SmartPOS after the fix, on a copy: sp_40 to sp_44 and sp_posting_probe.txt.
