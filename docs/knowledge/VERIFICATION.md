# What was checked in the guide knowledge pack

The pack was written by another AI agent and merged on 2026-12-27. This file records a sample check, not a full review.
Treat any statement not listed under "Checked" as a claim to confirm.

## Checked and agreed

- `cards/D004.md` against page 3 of guide D004 (Invoice Settings): matches.
- `cards/D690.md` against pages 3 and 4 of guide D690: the rules match. The card omits dialog captions, the grid
  columns and the button order that the pictures show.
- `GAPS.md` G1: a second copy of SmartPOS starts (`App.xaml.cs`).
- No test login or recovery code of SmartPOS is in these files.

## Corrected during the merge

| Claim | Fact in the code |
| --- | --- |
| Every guide was "read", every page image opened (`INDEX.md`, `cards/README.md`) | 218 cards count as read; 475 came from text or OCR. Now marked `text only` |
| No setting key for "Ask For Print Format And Printer" (G4) | `inv.ask_print_format` is stored and shown; nothing reads it |
| `DocumentNumberAllocator` has no caller (G8) | The repositories call `SetNextAsync` to store the next number |
| "CardTerminal" not found | `gen.card_terminals` is stored; nothing reads it |

`SMARTPOS_ARCHITECTURE.md` and `BUILD_PLAN.md` lean on these gaps. Read them with this table.

## Not checked

- Gaps G3, G5 to G7 and G9 to G13, and the other rows of the "not found" table.
- The rules in `LOGIC.md`, `SETTINGS.md`, `DOCUMENTS.md`, `CONNECTIONS.md`, `APPLICATION.md` and `CONFLICTS.md`.
- The Mermaid diagrams (not rendered).
- The other cards.

## Known limits

- A card is a summary. To build a screen, open the guide's page images (`SOURCES.csv`).
- For a `text only` card, captions, field order and layout can be missing or wrong.
- The pack was built from the guides. `docs/original-evidence/` (observed from the running original) wins over it.
- The pack's gaps are not rows in `reports/PARITY_LEDGER.csv` yet. The ledger stays the list of work.
