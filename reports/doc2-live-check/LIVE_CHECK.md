# Doc2 live check — Top 20 and D2-362 to D2-365

Date: 2026-12-21. Original app and SmartPOS on this PC. No Save, Delete, Post, Apply, or import. Wave 1 was not started.

Evidence labels:

- **Live today**: seen on the running app in this check.
- **Prior live**: earlier live inventory or screenshot on this PC (mostly 2026-12-12 / 2026-12-13), used only where today's reopen did not succeed.
- **SQL today**: read-only query.
- **Untested**: not opened, or the condition needed to exercise the rule was not present.

Shots are in this folder. Original shots can show the installed original's own store text; that text is not copied here.

Access Rights was stopped on request. The decision for D2-022 is in that row. It was not probed again.

## Live config today

| Setting | Original | SmartPOS |
|---|---|---|
| Warn when item not found | `WarnWhenItemNotFoundOnPosMain=True` | Invoice Settings checkbox On; `inv.warn_not_found=True` |
| Additional charges / tax | both False | both checkboxes Off |
| Warn to change admin password | False | checkbox present and off; `gen.warn_admin_password` row absent |
| On-screen numpad | `NoKeyboard` | General radios present; stored `gen.numpad=none`; Application tab shows **Show When Keyboard is Not Connected** |
| Phone number length | 10 | All Documents field value 10 (read from the open General Settings tree; tab itself stayed on Application) |
| Measuring denomination items | 0 items with the flag | flag is on the item form; viewed item had it off |
| Alternate barcodes | 0 rows | picker not exercised |
| Spot-discount limit | both employees limit off | all three employees `HasLimitedSpotDiscount=0` |
| Logins | one login; Super User on; Allow Multiple Login off | Admin login works |

## Rows

### D2-001 Quantity Total drill-down
- Original, live today: empty invoice shows Information `There is no item in invoice.` With one line, Quantity Total opens **Sales Invoice Quantity Drill Down** (Category Tree Default / … / Apply, Total Quantity, tree, Show Next level / Show Items Under Selected Group, grid Category / Quantity / Total Sales Price / Total Purchase Price, Close).
- SmartPOS, live today: empty invoice matches `There is no item in invoice.` With one line, Information title `Quantity Total`, text `Qty : 1  (1 line)`, OK.
- Result: gap confirmed. Shots: `orig_d001_empty.png`, `orig_d001_with_item.png`, `sp_d001_empty.png`, `sp_d001_with_item.png`.

### D2-002 Daily Sales Drill Down
- Original: Daily Sales is on Set-Up page 3 (live today, page inventory). The Daily Sales window itself was not reopened later today after posted tile open stopped working. Prior live 2026-12-12 lists toolbar **Daily Sales Drill Down**, plus View Sales Invoices and View Sales Returns. The drill-down tile was listed and not clicked.
- SmartPOS, live today: Daily Sales opens. Toolbar Export To Excel, Print, Refresh, View Details. No Daily Sales Drill Down.
- Result: gap confirmed on SmartPOS. Original drill-down window layout was not re-opened today.

### D2-003 Measuring denomination
- Original, SQL today: no item has the denomination flag. Live today, a measured item opened **Get Weight**, not Measuring Denomination. Get Weight was closed without adding a line.
- SmartPOS, live today: View/Edit Item shows **Use Measuring denomination** beside **Is Measured at the time of sale**. Billing popup untested (no denomination item used).
- Result: original billing popup untested. SmartPOS flag is visible and unused at sale was not re-driven.

### D2-004 Batch Detail
- Original, live today: non-batch item shows Information `Selected Item is not a batch item...`. A batch item opens **Item Batch Manager** (barcode, dates, batch grid, Close). History tiles were visible; they were not all clicked.
- SmartPOS, live today: **Batch Detail** opens a report window. On the viewed non-batch item it says the item is not sold by batch and lists one stock line, columns Batch No / Expiry / Sales / MRP / Purchase / Stock, Close.
- Result: gap confirmed. Shot: `orig_batch_manager.png`, `sp_batch_detail.png`.

### D2-005 Upload Items
- Original: Items manager opened live today, including the toolbar overflow arrow. The Upload Items wizard was not opened (tile open later failed; import was not started).
- SmartPOS, live today: **Upload Items** opens a file dialog titled Upload Items, filter Excel / CSV. Dialog cancelled; no file chosen. Source then shows a deferred-import message; that message was not reached because no file was selected.
- Result: SmartPOS is still a file picker, not the import wizard. Original wizard not re-opened today.

### D2-006 Additional item images
- Original: not re-opened today.
- SmartPOS, live today: Items toolbar has **Upload Item Pictures**. The picture file dialog was not completed.
- Result: SmartPOS tile exists. Original template/import windows untested today.

### D2-007 GRN Excel
- Original: GRN manager opened live today (Add Simple GRN / GRN By Template on the manager). New/Edit GRN Excel actions were not opened today. Prior live 2026-12-12 Edit GRN toolbar lists **Upload Item For GRN** and **Create EXCEL Template For GRN**.
- SmartPOS, live today: New GRN opened and cancelled unsaved. Toolbar has **Import Items From Excel**. No **Create Excel Template for GRN**. Source says Excel parse is deferred; the file dialog was not completed.
- Result: SmartPOS has an import tile and lacks the template action. Original New GRN Excel dialogs not re-opened today.

### D2-009 Price lists
- Original: Price Lists is on Set-Up page 4 (live today). Window not reopened later today. Prior live 2026-12-12 lists **Export Item Price List** and **Upload Item Price List**.
- SmartPOS, live today: Price Lists shows Add / Remove / Export To Excel / Refresh. No Upload Item Price List or Export Item Price List captions. Add form not opened.
- Result: SmartPOS gap confirmed for those two actions.

### D2-010 Gift card histories
- Original, live today: full Set-Up module list (pages 1–4) has no Gift Cards tile. History windows untested.
- SmartPOS: Gift Cards is not on the default four Set-Up pages (page inventories live today). Manager not opened.
- Result: module is hidden on both installs' default pages. History actions untested.

### D2-012 Phone number length
- Original, SQL today: length 10. General All Documents UI not re-opened today. Prior live screenshot 2026-12-13 shows Phone Number Length 10 and Update Existing Customer Database.
- SmartPOS, live today: General Settings opened. Phone Number Length value 10 and **Update Existing Customer Database** are in the form. Customer save was not tested, so enforcement was not exercised.
- Result: setting is stored and shown. Enforcement untested on both.

### D2-013 On-screen numpad
- Original, SQL today: numpad `NoKeyboard`. General Application UI not re-opened today. Prior live 2026-12-13 shows the three radios, with Show When Keyboard is Not Connected selected.
- SmartPOS, live today: same three radios on General Application. Keypad did not appear on billing or Pay Now during this check.
- Result: setting UI exists on SmartPOS. Keypad popup was not seen. Original keypad untested today.

### D2-014 Alternate barcode picker
- Original, SQL today: alternate barcode tables are empty. Invoice setting Accept Alternative Barcode was not re-opened today. Prior live Invoice Settings shows that checkbox on.
- SmartPOS, live today: Invoice Settings **Accept Alternative Barcode in Item Name** is on. Multi-match picker not exercised (no alternate barcode scanned).
- Result: picker untested. SmartPOS setting checkbox is present.

### D2-015 Item filter strip
- Original, live today: Show Filters reveals the five modes, including Collections. Shot `orig_items_filters.png`.
- SmartPOS, live today: filter panel shows Category / Brand / user-field lists. Tooltips are Show Items Of Ticked Filters, Filter Items Like The Selected Item, Show All Filter Lists, Collapse Filter Lists. Not the original five mode buttons.
- Result: gap confirmed.

### D2-016 Item name template
- Original: item form not re-opened today.
- SmartPOS, live today: Item Name Template is on View/Edit Item. Clicking it shows `Item Name Template is not built yet.` Edit was cancelled; nothing saved.
- Result: SmartPOS bulk template is not built. Original dialog untested today.

### D2-017 Collections query builder
- Original: Collections is on page 4 (live today). Window not reopened later today. Prior live 2026-12-12 lists Add / Edit / View / Delete / Clone / Export / Import. Query builder was not opened then either.
- SmartPOS, live today: Collection List opens. Add Collection has Object Type, Collection Name, Display Index, Show On Website, Is Quick Collection, Description, Save / Cancel. No Define Collection. Add was cancelled unsaved.
- Result: SmartPOS add form lacks the definition builder. Original builder untested.

### D2-018 Second receipt printer
- Original: Business Locations list opened live today. View/Edit location was not reopened later today. Prior live screenshot shows Additional Receipt Settings, Second Receipt Printer, and Additional Receipt Printers.
- SmartPOS, live today: Edit Business Location shows the same captions. **Additional Receipt Printers** stays disabled until **Print second receipt on different printer** is ticked. After ticking it, the button opens `Additional Receipt Printers is not built yet.` Edit was cancelled; the tick was not saved.
- Result: SmartPOS placeholder confirmed.

### D2-019 Manage Printer Setting
- Original: location edit not reopened today. Prior live screenshot shows **Invoice Printer Settings**.
- SmartPOS, live today: Edit Business Location **Invoice Printer Settings** opens `Invoice Printer Settings is not built yet.` Cancelled.
- Result: SmartPOS placeholder confirmed.

### D2-020 Start Cash Register
- Original, live today: not on the default billing toolbar. Manage Tool Strip was opened and cancelled with no Apply. The visible available list did not show Start Cash Register without scrolling; the Start dialog was not opened.
- SmartPOS: Start Cash Register Session form was not opened in this check. Source still describes a different session form.
- Result: original start dialog untested. Do not treat the gap-list dialog layout as re-verified today.

### D2-021 Login wording
- Original, live today: opens on billing with no Login window, so wrong-password wording cannot be exercised on this install.
- SmartPOS, live today: Switch User asks `Are you sure, you want to switch the user ?` Login window title SmartPOS v1. One wrong password shows Error `The password is not correct.` with OK. One failure did not offer recovery. Login was cancelled; password was not changed.
- Result: SmartPOS wording differs from the PDF text. Original live wording untested here because there is no login screen.

### D2-022 Edit Login flags — decision after stop
- Stopped before Edit Login opened. Posted double-click on the login raised an unhandled `Index was out of range` box; Continue was used; Quit was not used. A mis-aimed toolbar click opened an import backup Warning and then a file dialog; both were cancelled. No file was imported.
- What live + SQL already show: Access Rights opens; the only login is the built-in admin; SQL columns `IsSuperUser` and `AllowMultipleLogin` exist; that login has Super User on and Allow Multiple Login off.
- Not decided from a live Edit Login form: checkbox layout, greyed Super User, red Allow Multiple Logins caption. Those stay PDF/prior claims.
- SmartPOS: Access Rights was not reopened in this continuation. Source search still finds no Super User or Allow Multiple Logins captions.
- Result: D2-022 remains open. Do not resume Access Rights unless asked.

### D2-362 Spot-discount limit
- Original, live today: Spot Discount Details opened and cancelled. Limit message not exercised (admin login; employee limits off).
- SmartPOS, live today: Spot Discount Details opened and cancelled. OK with a discount was not pressed. Employee limits are off.
- Result: dialogs exist. Limit enforcement untested on both.

### D2-363 Item not found
- Original, live today, with the warn setting on: unknown barcode opens Information  
  `Item not found with barcode "ZZNOPE99". Do you want to add this item ?`  
  buttons Yes / No. The gap-list text `Item Not Found.` / `OK (F8)` does not match this installed original.
- SmartPOS, live today, warn setting on: Information `Item with barcode "ZZNOPE99" not found.` OK. No Yes/No add prompt.
- Result: both differ from the old gap-list sentence. SmartPOS also differs from the live original. Gap list corrected to the live original wording.
- Shots: `orig_d363_unknown.png`, `sp_d363_unknown.png`.

### D2-364 Pay Now additional charges / tax
- Original, live today: Pay Now opened and cancelled, not saved. With Additional Charges and Additional Tax off, Pay Now has no Freight, Packing, Additional Tax, or Final Total block. The on-setting layout was not confirmed, because turning the settings on would change the original.
- SmartPOS, live today: same. Invoice Settings shows both boxes off. Pay Now has no Freight / Packing / Additional Tax / Final Total.
- Result: current off-state matches. On-state layout untested. Shots: `orig_d364_paynow.png`, `sp_d364_paynow.png`.

### D2-365 Admin password prompt
- Original, live today: no login window; warn flag False. Prompt not shown.
- SmartPOS, live today: Admin login at start showed no change-password prompt. Warn checkbox is off. Source still has an OK-only notice for when the warn flag is on; that path was not turned on.
- Result: prompt not shown on either app today. SmartPOS Yes/No flow untested with the flag on.

## Not done
- Wave 1 implementation.
- Original Cancel Invoice on the leftover unsaved test line (still on the original billing screen). SmartPOS test invoice was cancelled.
- Real mouse on either app. Original Set-Up tiles opened earlier today, then posted double-click stopped opening them.
- Turning original settings on to see Pay Now additional charges, numpad Always Show, or the admin password prompt.

## Leftover state
- Original is back on billing with the unsaved test line still present.
- SmartPOS is on billing, invoice cancelled, still signed in.
- Both apps left running.
