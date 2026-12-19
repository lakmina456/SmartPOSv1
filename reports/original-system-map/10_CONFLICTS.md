# Conflicts

Date: 19 December 2026.

| Id | Sources | Conflict | This run |
|---|---|---|---|
| C-01 | PDF Mastering vs V2 screens | Mastering says Set-Up icons in 5 sets. V2 has 4 pages, Settings on page 3. | OLD_NOTE. Live not rechecked. |
| C-02 | Folder A vs B | `How to know how many loyalty points a customer has.pdf` same name, different SHA-256. | SCHEMA hash. Both must be read. |
| C-03 | Folder A only | loyalty `_v2` PDF and cash-register lock PDF are not in folder B. | SCHEMA file list. |
| C-04 | Tutorials site vs local PDFs | 22 tutorial titles did not clearly match a local PDF. See `reference-docs2-extract/tutorial_match.md`. | OLD_NOTE match file. |
| C-05 | Help F1 | PDF says Help opens tutorials. Investigation click on `?` showed no window. SmartPOS F1 opens Keyboard Shortcuts. | E-072 / OLD_NOTE. Live not rechecked. |
| C-06 | GST PDFs vs 10 Dec sample | PDFs describe India GST In/Out State. Sample had Use India GST OFF. Columns still exist on SalesInvoices. | SCHEMA columns. UI UNTESTED this run. |
| C-07 | CR Sessions PDF vs later notes | PDF: Login Pending / Close Cash Register Session. Other notes: Start/End, Open/Closed. | UNTESTED live. |
| C-08 | Database engine | 10 Dec report: sample was SQLite. This PC also has SQL catalog `HDPOSsmartV2.2026.11.12` with 903 tables. | SCHEMA SQL. Which file the EXE opens today is UNTESTED. |
| C-09 | E-072 PDF count | E-072 catalogued 203 PDFs in folder A. Folder A now has 206 PDFs. | SCHEMA count 206. |
| C-10 | Express Pay empty message | behaviour_map 23 Pay Now empty: `Invoice Quantity is zero.` Entry 24 Express Pay empty: `Invoice amount is zero.` | OLD_NOTE. Different actions, different text. Not a contradiction unless live shows otherwise. |

Folder B inventory earlier listed 10 exact `(1)` duplicate pairs and 8 `(1)` files that are not byte-identical. Those 8 must be read as separate documents. SCHEMA inventory.md.
