# D2-002 Daily Sales Drill Down — live parity proof (21 Dec 2026)

## Original (observed live)
- Opened Set-Up > page 3 > Daily Sales with ONE real mouse double-click (user approved; cursor restored; the
  window under the point was checked to be the original's Set-Up first). Posted clicks do not open Set-Up icons.
  Everything else by posted messages (BM_CLICK, posted mouse to the grid / tree / date box, posted arrow keys).
- Read-only: View Details, drilling, radios, Time Range, the two item tiles. Nothing saved. Window closed,
  Go Back To Main Screen, original minimized.
- Window 1008 x 715. Controls (client): tiles 40 px at 1,4 (grey `_off` look when no item row); Select Business
  Location label / box 253 / `...` 26; Time Range, From : and To : (Verdana 8.25), date boxes 150 wide, View Details
  90 x 23; Total Amount (green); Select Category Tree / Default 125 / `...` / Apply; tree 229 wide; path label;
  radios Show Next level / Show Items Under Selected Group; search 121 / Search / ! / ->; grid; Total Records;
  Close 67 x 24.
- Grid: WinForms DataGridView, Verdana 18 pt bold cells, 12 pt bold headers, wrap on, AutoSizeColumnsMode and
  AutoSizeRowsMode AllCells, header 42. Frame: 2 px black top, grey and white line, 1 px black sides/bottom.
  Columns: [Category | ufBrand | ufType], Sales Quantity, Sales Amount, Return Quantity, Return Amount, Total Amount
  (sales - returns), Total Quantity. Amounts right-aligned, quantities left.
  Item mode: Barcode, Item Name (header-sized, wraps down), Search Code, Category, then the six numbers.
- Behaviour:
  - Levels: All > Category > ufBrand > ufType (the Default tree). Double-click a group row: the tree picks that node
    and the grid shows the next level; the path label reads `Breakfast  Cereals > 24 Letter Mantra > Corn`
    (WinForms label eats the `&`).
  - Under a type there is no next level: the grid empties, Total Amount 0.00, Total Records keeps the last count.
  - Total Amount = total of the rows shown (4,547.89 at All, 1,119.69 under Breakfast & Cereals).
  - Show Items Under Selected Group lists items under the node; only then View Sales Invoices / View Sales Returns
    are on. Category column keeps its earlier width (232).
  - View Sales Invoices opens "Sales Invoices For  Item" (two spaces) 659 x 440: Inv Number, Advance Booking Number,
    Date (fixed 140, text cut), Item, Quantity, Amount, Customer; one row per invoice line in the period.
    View Sales Returns opens "Sales Returns For Item": Number, Date, Item, Quantity, Amount, Customer.
  - Time Range shows the time inside the date boxes (`10/12/2026 12:00 AM`, `21/12/2026 11:59 PM`).
  - Clicking All in the tree goes back to the category list.
- Files: original*.png, original_controls.json, original_grid_msaa.txt (MSAA cells and header rectangles).

## Sizing rule found
A real hidden DataGridView with the same fonts and AllCells modes gives the original's widths exactly
(232/145/139/159/152/138/144, ufBrand 216, ufType 95, Barcode 115, Item 324, Inv Number 177, Advance Booking 234,
Quantity 108, Amount 108). SmartPOS now runs that grid (`Services/GridAutoSize.cs`) and applies the sizes to the WPF
grid (`Views/AutoGrid.cs`); auto-sized headers are 1 px taller in the original (24 / 42 against 23 / 41).

## SmartPOS (run live, UIA only)
Same steps on SmartPOS data (01/05/2026 to 21/12/2026): 7 categories, Beverages > Highland Leaf > Coffee, items,
both tiles. Files: smartpos*.png, side_by_side_1..5.png, side_by_side_docs.png.

## Measured (1 px rule)
- Within 1 px: tiles, location label and box, From / To labels and boxes, Total Amount label and value, Select
  Category Tree, Default box, search box, Total Records, Close; grid frame (black 228-229, grey 230, white 231,
  header 232-269, line 270, rows from 271, bottom 637, left 240/241) and the same in both For Item windows (68..93);
  column lines (Sales Quantity 145, Sales Amount 139); cell text left gap 8/9 and amount right gap 11/11; the For
  Item search row exact.
- Not within 1 px, global look rows (not this window): button chrome (+1..2 px ink, LIVE-G01), checkbox and radio
  glyphs (LIVE-G03), date picker look (LIVE-G05), WinForms tree look (LIVE-G02), thin scroll bar and sort glyph
  (LIVE-G06).
- Not checked: Time Range in SmartPOS shows the time in a separate box beside a 90 px date box (the original puts the
  time inside the date box); the `...` category tree picker of the original (it has one tree, Default); Search / ! / ->
  in the original.
