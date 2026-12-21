# Parity ledger

`reports/PARITY_LEDGER.csv` has one row for each behaviour SmartPOS must match in the original POS. It merges
every gap source in the repo, so no agent needs to read six reports to find the next job.
`tools/parity/ledger.py` builds it. The script uses only the standard library and runs on any OS.

```
python -I tools/parity/ledger.py build        # rebuild from the sources (keeps manual rows)
python -I tools/parity/ledger.py status       # counts per status / source / wave
python -I tools/parity/ledger.py next 20      # what to work on next
python -I tools/parity/ledger.py set D2-170 PARITY_OK --proof F:/HDPOS_Files/HDPOS_Investigation/live_parity/D2-170
python -I tools/parity/ledger.py set D2-176 OPEN --depends D2-280
```

## Sources

| id | source | what it is |
| --- | --- | --- |
| `D2-nnn` | `reports/reference-docs2-full-gap-list.md` | help-PDF audit 2 (704 PDFs). The main backlog. Wave = build order |
| `DOC-nnn` | `reports/reference-docs-uiux-gap-list.md` | help-PDF audit 1. `DUPLICATE` when a D2 row re-reads it (the `related` column) |
| `BM-n` | `reports/behaviour-map-gap-list.md` | open rows of the live behaviour map (12–13 Dec) |
| `TILE-*` | same file, "25 Set-Up deep pass" | Set-Up tile names seen in the original. `OPEN` = the name is still not in the source |
| `OLD-*` | "Still different" sections of the older `reports/*-gap-list.md` | screen-by-screen leftovers |
| `CODE-*` | today's `.cs` / `.xaml` | every "not built yet" message, `NotBuilt` click and `NotBuilt` Set-Up tile |

## Statuses

- `OPEN`: not built, or built wrong.
- `VERIFY`: the source is not sure. Check it in the live original first, then set it to `OPEN` or `PARITY_OK`.
- `BUILT_UNPROVEN`: built in SmartPOS, but not yet compared side by side with the live original. A `CODE` row also
  becomes `BUILT_UNPROVEN` by itself when its message leaves the source.
- `PARITY_OK`: closed by the parity gate (see below). The `--proof` path is required.
- `POST_RELEASE`: restaurant / KOT / tokens, salon / appointments, garments, customer items / repair / AMC, salary
  and payroll (user decision Q3, AGENT_LOG E-092). The filter is a regex, so if a retail row is caught by mistake,
  set it back to `OPEN`.
- `OUT_OF_SCOPE`, `DUPLICATE`, `SOURCE_GONE`: the source row was removed. Read the note before you trust it.

A row that `set` changed is marked `manual = 1`, and a rebuild keeps its status and note. So fix wrong automatic
statuses with `set`, never by hand in the CSV.

## Parity gate (closing a row)

1. Observe the flow in the live original with `tools/hdpos-audit` (posted messages only). Ask the user before any
   Save, Delete or Post there, because it is a live database.
2. Build the change in its own layer.
3. Run `dotnet build` and get 0 errors and 0 warnings.
4. Run the same steps in SmartPOS.
5. Compare the captures side by side. For a document save, also compare its database effects. Put the evidence in
   `F:\HDPOS_Files\HDPOS_Investigation\live_parity\<id>\`.
6. Write the AGENT_LOG entry, commit, then run `set <id> PARITY_OK --proof <folder>`.
