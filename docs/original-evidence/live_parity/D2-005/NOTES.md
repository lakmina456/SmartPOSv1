# D2-005 Upload Items (Import Data for Items): live parity (2026-12-25)

## Original observed (no data written)
Set-Up > Items, main tool strip. Tiles have no tooltip names in MSAA; positions were found by clicking.
- Tile 14 = Upload Items. It shows the Warning box "This functionality makes bulk changes to your data. / We suggest
  that you backup your database before making bulk changes to your data. Do you want to backup your database now?"
  with Yes / No / Cancel. No opens "Import Data for Items" (777x668, client 761x629): `original_upload.png`, control
  positions in `original_controls.txt`. The window is drawn in Verdana 8 pt, the banner in Verdana 9 pt, on white.
- Tile 15 = export the item list: Save As "Item List.xlsx" (Excel Workbook), then a "Success" box "'Item List' was
  saved successfully as "<path>"." and the file opens in Excel. Sheet "ItemList", 67 upper-case columns
  (`original_item_list_export_columns.txt`). Saved to the scratchpad only, then deleted.
- No import was run: it writes the live database (ask first).

## SmartPOS changes
`Views/ImportItemsWindow.cs` laid out on the original's coordinates (Canvas, 295 px top, 461 px + rest log panes,
42 px strip), Verdana, white panes, `WhiteButton` theme style (Windows 11 white button) for `...` / Start Import.

## Compare
`side_by_side_upload.png`, `side_by_side_warning.png`. Ink boxes equal to the pixel for both banner lines, the four
link captions, Select File; checkboxes and Start Import within 1-2 px.

## Not compared
- Checkbox glyph (original: Windows 11 blue tick; SmartPOS: classic box, app-wide).
- Template icons look different (our own drawings; branding rule).
- An import run and its log / error texts against the original (needs a live DB write). Ledger LIVE-G11.
- The item list export: SmartPOS writes Items.csv, the original Item List.xlsx with 67 columns. Ledger LIVE-G10.
