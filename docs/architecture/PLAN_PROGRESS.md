# Planning progress (reports/MASTER_PROMPT_PLAN.md)

## Pass 1: join. Done (2026-12-27)

- `CROSSWALK.csv`: 822 lines, written by `python -I tools/parity/crosswalk.py` (hand join in `tools/parity/crosswalk_map.txt`).
- Confidence: 364 cited, 385 matched by title only (guide pages not opened), 11 observed, 18 screen, 25 build notes,
  15 code only, 4 with no source: TILE-e4cf7133, TILE-c25429ce, TILE-9555884e, KNOW-01 (owner report).
- 73 lines have no guide, 101 no code file.
- Rules with no row, now added: KNOW-01..09 (second copy; two computers overwrite invoices and stock; service item stock;
  invoice as file; reprint route; register in use elsewhere; OTP; current warehouse labels), KNOW-V01..V18 (guides no
  other row covers), CODE-265a0954, CODE-bcce3cf0, CODE-04047c16, CODE-5fb0c707, CODE-c7e9f56c.
- Ledger corrections: 16 "Set-Up tile: none" rows set OUT_OF_SCOPE; 5 CODE rows whose message left the source set BUILT_UNPROVEN.
- Not checked: `ledger.py build` was not run (it would also mark the other gone CODE rows). KNOW-02..04 come from
  reading code; nothing was built or run.

## Pass 2: day stories. Done (2026-12-27)

- `DAY_STORIES.md`: five stories, holes H-01..H-13. SmartPOS behaviour read in code, not run.
- Two stale rows set BUILT_UNPROVEN (tax override and price lists are applied in billing).

## Pass 3: deepen. Started (2026-12-27)

- Page images opened and cards corrected to `read`: D408, D589, D622, D628.
- Left: 452 text-only cards that open rows depend on (CROSSWALK.csv `text_only_guides`). Do them slice by slice, just
  before building the slice, starting with P1 (D114, D117, D366 other pages, D565, D602, D603, D680) and S3 (D407).
- No VERIFY row was set to OPEN: no source opened here settles one.

## Pass 4: plan. Done (2026-12-27)

- `MASTER_PLAN.md`, written by `python -I tools/parity/plan.py`: 757 open rows in 25 slices, 146 listed outside.
- Ready: F2 (stored settings) and S3 (cash register day). Needs the owner: F1, S15, S18, S20. Others need the original.
- Dependencies set in the ledger: printer rows on D2-019, offline rows on KNOW-02/03, offer rows on CODE-6fa71857.
- `BUILD_PLAN.md` points to it. Questions Q21-Q23 added.

## Owner decisions (2026-12-27)

One computer; offline (no internet); SMS on hold; SQL Server installed by hand. Applied to the ledger and `plan.py`:
S15 removed, KNOW-10 and KNOW-11 added. Ready slices: F1, F2, S3. Open: is there a scale or display to test (S20)?
