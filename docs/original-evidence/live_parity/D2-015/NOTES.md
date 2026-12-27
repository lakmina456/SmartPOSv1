# D2-015 Item Manager filter strip: live parity (2026-12-25)

## Original observed (read-only, no save)
Set-Up > Items opened with one real mouse double-click (user approved). Window 1008x734. Captures: `original_*.png`.

- **Show Categories List:** heading "Categories", Show All tick, search box 121 + Search + `!` + `->`, a grid with one
  column "Category Name" (Verdana 11 px, 15 px header, 30 px striped rows, picked row light salmon #FFA07A with white
  text), "Total Records : 7" under it. Show All ticked lists every item; unticked filters to the picked category.
- **Show Categories Tree:** "Select Category Tree :" on its own line, then Default box 99 + `...` + Apply. A classic
  Windows tree: 16 px rows, 19 px indent, 9 px grey +/- box, grey dotted lines on every other pixel, blue folders.
  Clicking a node filters the items at once.
- **Show Categories by level:** the tree selector, then Refresh Filters / Unselect All mini tiles and a ticked
  "Category" list. Ticking a category adds a ticked "Brand" list with only that category's brands and filters.
- **Show Collection List:** heading, search row, grid Collection Name / Description / Display Index.
- **Show Filter:** ticked Category / Brand / Type lists with 15 px rows; ticks AND together; Unselect All resets.
- Picture view tile and Show/Hide Filters tile: see `original_picture_view.png`, `original_filters_*.png`.

## SmartPOS changes
- Categories List: grid (`CategoryPickGrid`) with `SmallGridHeader` / `PickGridCell` theme keys, `!` (clear search),
  `->` (next category), "Total Records : N".
- Categories by Level: tree selector row, Refresh / Unselect tiles, ticked Category list, Brand list that appears
  with the brands of the ticked categories.
- Filter lists: 15 px rows.
- Trees: new shared `WinTree` style (Theme.xaml, `TreeLineConverter`, `tree_folder.png`) used by this tree and by
  the Daily Sales Drill Down tree (D2-002).

## Compare
- `side_by_side_modes2.png` (top original, bottom SmartPOS): List, Tree, Level (Breakfast ticked), Filter.
- `side_by_side_tree.png`: Item Manager tree and Daily Sales tree, original then SmartPOS.
- Measured equal: Category grid header height 15, header text x/y and width (98 px), row height 30, cell text
  offset 4 px; tree box / folder / highlight offsets (box at row+4, folder at box+15, highlight at folder+19,
  16 px rows, 19 px indent).

## Not compared / caveats
- The panes start about 60 px lower in SmartPOS, because SmartPOS draws the Set-Up toolbar with 40 px tiles. At
  1008x734 the original showed small tiles; maximized (main references) it shows 40 px tiles. A maximized capture
  of the original Items page was not taken (the original was closed). Ledger LIVE-G09.
- Sample data differ (SmartPOS has 8 categories, the original 7), so list heights and scroll bars differ.
- Picture view and Collection List were not changed in this pass.
