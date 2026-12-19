# Authority and sources

Date: 19 December 2026.

## Authority order used

1. Live original EXE — **NOT_OPENED this run**. The process list showed neither the original nor SmartPOS running at the start of the map.
2. Live original SQL `.\SQLEXPRESS` / `HDPOSsmartV2.2026.11.12` — **SCHEMA**, read-only SELECT and catalog counts.
3. Investigation folder `F:\HDPOS_Files\HDPOS_Investigation\`
4. Help PDFs in both reference folders
5. Existing extracts and older SmartPOS reports

## Read this run

- `AGENTS.md` rules via workspace, `AGENT_LOG.md`
- Folder A and folder B file lists and SHA-256 of every PDF
- `reports/reference-docs2-extract/inventory.md`, `extract.json` (prior extract: 706 records, 3844 doc2 pages, 21022 images)
- `reports/reference-docs2-extract/text/` and folder A `ref_text` twins, used to confirm extracts exist
- `Mastering HDPOSsmart` extract, all 47 pages of text
- `Accounting Basics HDPOS smart` extract, opening pages
- `HDPOS Smart V2 workflow investigation report.md` navigation, sale, purchase, stock, cash, accounts, settings
- `behaviour_map/INDEX.md`, `25_Set_Up/README.md`, deep module notes, settings children
- `reports/db-metadata/*` plus live catalog counts
- `reports/db-analysis.md`, `docs/database.md`
- E-072 catalogue and gap list, as a checklist only
- Tutorial match list: 22 tutorials not clearly matched to a local PDF

## Not read page-by-page this run

Every one of the 695 unique PDFs was hashed and topic-tagged. Full page-image reading of all 695 was not done. Extracts exist for the union (catalogue Extract column YES for listed rows). Custom-font pages were not re-OCR'd this run.

## SQL safety

No INSERT, UPDATE, DELETE, or ALTER. ConfigSettings **values** were not kept. A temporary dump of names and values was deleted after names were copied. 68 ConfigSettings rows whose names were not simple identifiers (encoded or license-like keys) were omitted from `08_SETTINGS_GATES.csv`.

## Branding

Vendor product names appear in these investigation files because they name the source PDFs and the original EXE. They must not be copied into the SmartPOS UI.
