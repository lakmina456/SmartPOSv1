# D2-007 GRN Excel template and Upload Item For GRN: live parity (2026-12-25)

## Original observed (no GRN saved)
Set-Up > GRN > Add GRN tile opens New GRN. Its tool strip has "Upload Item For GRN" (13) and
"Create EXCEL Template For GRN" (14).
- Template tile: "Item Template for Received Item Entry" (client 501x276, white): bold prompt, three radios
  Simple Item Template / ItemTemplate with Batch / Advanced Item Template with a column caption under each, green OK
  (no Cancel). `original_template.png`, `original_template_controls.txt`.
- OK writes Documents\HDPOS\ItemListForGRN.XLSX (sheet "ItemList", upper-case headers, not bold), shows Information
  "Your start up Import data file is created as "<path>"." and opens the file in Excel. Columns differ from the
  captions (`original_*.xlsx`): Simple = CATEGORY, ITEMNAME, HSN, BARCODE, SEARCHCODE, RECEIVEDPAIDQTYORWEIGHT,
  RECEIVEDFREEQTYORWEIGHT, ITEMUNITPRICEBEFORETAX, ITEMLEVELDISCOUNTPERCENT, SUBTOTALBEFORETAX, ITEMUNITPRICEAFTERTAX,
  SUBTOTALAFTERTAX, SALESPRICE, MRP; Batch adds BATCHNUMBER, EXPIRYDATE; Advanced has its own 20 columns.
- When the file exists: "File exists" box "You already have a data file "<path>". / Do you want to overwrite it?"
  Yes / No. Yes renames the old file ItemListForGRN_yyyy-MM-dd HH-mm-ss-fff.XLSX and reports "Your existing Import file
  was saved as "<old>"" then the created line. If the file is open in Excel: Error "Could not start up Import data
  file. Error was "<message>"".
- Upload tile: the plain "Open" dialog, filter "Excel Files (*.xls;*.xlsx;*.xlsm)". Cancelled.
- New GRN closed with no prompt (no lines). Test files deleted afterwards.

## SmartPOS changes
`GrnTemplateWindow` rebuilt (3 options, original positions, `GreenOkButton`), `ItemImport` GRN column sets and
`WriteGrnTemplate` (ItemList sheet, rename old file), File exists Yes/No flow and messages in `GrnWindow`,
Open dialog filter, tile captions "Create EXCEL Template For GRN" / "Upload Item For GRN".

## Compare
`side_by_side_template.png`, `side_by_side_file_exists.png`. Template dialog text ink boxes equal to the pixel
(title 1 px higher). SmartPOS file columns equal to the original's Simple file. Yes path (rename) and No path (nothing
written) run live in SmartPOS.

## Not compared
- Message boxes: the original's File exists / Information boxes have no icon; SmartPOS MessageWindow shows one.
- RECEIVEDFREEQTYORWEIGHT is read by nobody: SmartPOS GRN lines have no free quantity (ledger LIVE-G12).
- An upload run in the original (lines added and their log) was not compared.
