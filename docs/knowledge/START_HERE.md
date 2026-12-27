# Knowledge pack: the original software

Everything known about the original POS (HDPOS Smart V2) that is in this repository, for an AI or developer who cannot
run it. SmartPOS, our program, must work like it. SmartPOS is **not** evidence of how the original works.

## Trust order

When two sources disagree, the higher one wins. Record the disagreement.

1. **Observed in the running original**: `docs/original-evidence/`, and notes in `AGENT_LOG.md` that say "verified
   live" or "Seen".
2. **Guides**, page images first: `reports/reference-docs2-extract/pages/`.
3. **Database schema** of the original: `docs/original-evidence/database_schema_*.csv`. It shows what is stored and
   linked, not what the program does with it.
4. **Earlier analysis**: `reports/original-system-map/`, `reports/reference-docs2-*.md`, `findings/`. Useful and often
   unconfirmed.

## Read in this order

| Step | Read | Gives |
|---|---|---|
| 1 | `reports/original-system-map/00_INDEX.md`, `02_SYSTEM_SPINE.md`, `04_WORKFLOW_CHAINS.md` | the whole program on a few pages |
| 2 | `reports/original-system-map/03_MODULE_CATALOG.md`, `05_COMPONENT_CARDS/` | each screen |
| 3 | `docs/original-evidence/behaviour_map/INDEX.md`, `button_audit/INDEX.md` | every control and what it did |
| 4 | `reports/original-system-map/06_DB_CONNECTION.md` | 903 tables, sorted by area |
| 5 | the guides, one by one, through `SOURCES.csv` | the workflows and rules |
| 6 | `reports/original-system-map/10_CONFLICTS.md`, `12_UNTESTED.md` | what is disputed or never opened |

## Folders of `docs/original-evidence/`

| Folder | Content |
|---|---|
| `screenshots/` | screens and dialogs of the original, one folder per screen; `19_Settings_Deep` has every control, its position and what enables it |
| `behaviour_map/` | notes per button and screen: what opened, what was refused |
| `button_audit/` | every button clicked, with pictures |
| `live_parity/` | before/after pictures per ledger row; files named `smartpos*` show **our** program |
| `logs/`, `run2_billing/` | event and ledger records of test sales in the original |
| `ref_text/`, `tutorials_en_hdpos_smart/` | text of the older guides and tutorials |

## `SOURCES.csv`

One row per guide: its page images, cropped details (only 55 guides have crops), text, OCR text, earlier findings,
topic and ledger rows. Open the page images; use a crop to read a small detail; `reports/reference-docs2-extract/contacts/`
holds thumbnail sheets for a quick look, too small to read rules from.

Rebuild on the developer's PC with `python tools/knowledge_pack.py`.

## Known gaps

- The system map was written without opening the original, and its cards were copied from earlier notes.
- About a quarter of the guides were marked `UNVERIFIED` and have no ledger row.
- Behaviour no guide states (for example what a second start does, or which printer Express Pay uses) is found only in
  the evidence, or not at all. List it in `QUESTIONS_FOR_ORIGINAL.md`.

## Guide knowledge pack

One card for each of the 693 unique guides (in `cards/`, listed in `INDEX.md`). Read next:
`LOGIC.md` (rules and where each value comes from), `SETTINGS.md`, `DOCUMENTS.md`, `CONNECTIONS.md`, `APPLICATION.md`,
`CONFLICTS.md`, then `GAPS.md` (SmartPOS against the original, with file:line), `QUESTIONS_FOR_ORIGINAL.md`, and
`../architecture/ORIGINAL_SYSTEM.md`, `../architecture/SMARTPOS_ARCHITECTURE.md`, `../architecture/BUILD_PLAN.md`.
Cards from D315 page 2 onward come from the guides' text layer; their pictures were not viewed (D565 excepted).
Read `VERIFICATION.md` for what was checked and what is still unproven.
