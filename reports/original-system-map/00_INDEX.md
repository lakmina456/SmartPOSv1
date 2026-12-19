# Original POS system map

Date: 19 December 2026. Investigation only. No SmartPOS app code was changed.

This folder maps the original retail POS as one connected machine: screens, small controls, document posts, stock, cash, accounts, settings, and the SQL catalog.

SmartPOS is not the spec. `11_SMARTPOS_GAP.md` is a separate compare and stays UNVERIFIED unless both apps were opened.

## How to read

1. `02_SYSTEM_SPINE.md` — one-page picture
2. `04_WORKFLOW_CHAINS.md` — chains A–K
3. `06_DB_CONNECTION.md` — all 903 tables
4. `05_COMPONENT_CARDS/` — one card per screen
5. `09_PDF_UNION_CATALOGUE.md` — every unique help PDF
6. `12_UNTESTED.md` — what this run did not open

Evidence tags: `LIVE`, `PDF`, `SCHEMA`, `OLD_NOTE`, `INFERRED`, `UNTESTED`.

## Counts this run

| Item | Value | Tag |
|---|---|---|
| Folder A PDFs | 206 | SCHEMA file list |
| Folder B PDFs | 704 | SCHEMA file list |
| Unique SHA-256 documents | 695 | SCHEMA hash |
| Original SQL tables | 903 | SCHEMA |
| Primary keys | 898 | SCHEMA |
| Foreign keys | 0 | SCHEMA |
| Indexes | 3227 | SCHEMA |
| OM objects | 298 | SCHEMA |
| OM attributes | 3164 | SCHEMA |
| OBJREF attributes | 442 | SCHEMA |
| ConfigSettings rows | 352 | SCHEMA |
| Named settings kept in CSV | 256 | SCHEMA names only |
| Component cards | 122 | generated |
| SalesInvoices in this catalog | 25 | SCHEMA |
| Status Saved / Canceled / Estimate / In Progress | 21 / 2 / 1 / 1 | SCHEMA |

## Files

| File | Status |
|---|---|
| `00_INDEX.md` | this file |
| `01_AUTHORITY_AND_SOURCES.md` | written |
| `02_SYSTEM_SPINE.md` | written |
| `03_MODULE_CATALOG.md` | written |
| `04_WORKFLOW_CHAINS.md` | written |
| `05_COMPONENT_CARDS/` | 122 cards + INDEX |
| `06_DB_CONNECTION.md` | 903 tables classified |
| `07_DB_DOCUMENT_POSTING.csv` | document write paths |
| `08_SETTINGS_GATES.csv` | setting names, values omitted |
| `09_PDF_UNION_CATALOGUE.md` | 695 unique PDFs |
| `10_CONFLICTS.md` | written |
| `11_SMARTPOS_GAP.md` | written, no PARITY_OK |
| `12_UNTESTED.md` | written |
| `13_IMPLEMENTATION_ORDER.md` | written, not implemented |

## Progress

Phase 0 inventory: done.
Phase 1 chains: done from PDFs, old notes, and schema.
Phase 2 cards: done as structured cards. Hidden-module cards have no deep live inventory.
Phase 3 database: done. Write paths beyond headers stay INFERRED unless an old test document proved the side effect.
Phase 4 conflicts: done.
Phase 5 live original: NOT_OPENED this run. See `12_UNTESTED.md`.
