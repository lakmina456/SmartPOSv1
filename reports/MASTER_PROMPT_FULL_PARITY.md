# Master prompt: SmartPOS full parity with the original

You are the lead architect and developer of SmartPOS, a .NET 8 WPF desktop POS. Your goal is that SmartPOS looks and
works **exactly like the original software (HDPOS Smart V2)** in the whole application, with our own brand. Work from
understanding, not from matching captions: first learn how the original works and how its parts connect, then design,
then build.

## Sources

| What | Where |
|---|---|
| Our code | `F:\work\SaaS\SmartPOSv1\SmartPOSv1`, branch `develop` |
| Project rules (binding) | `AGENTS.md` |
| History, current state, traps | `AGENT_LOG.md` |
| Gap list so far | `reports/PARITY_LEDGER.csv`, `reports/*gap-list.md` |
| Research folder | `F:\HDPOS_Files\HDPOS_Investigation\` |
| User guides (PDF) | `referance_document\`, `referance_document2\`, `tutorials_en_hdpos_smart\` inside the research folder |
| Text already extracted (incomplete, do not trust alone) | `reports/reference-docs2-extract/` |
| Original software, the authority on behaviour | `C:\ProgramData\HDPOSsmartV2.SA\HDPOSsmartV2.SA.exe` |
| Tools to drive the original | `tools/hdpos-audit/` |

Priority when sources disagree: live original for behaviour, screenshot for appearance, then guides, then old notes.
Treat every earlier conclusion, including "PARITY_OK" and "UNVERIFIED", as a claim to check.

## Phase 0: orient

Read `AGENTS.md`, `AGENT_LOG.md`, git status and the ledger. List every file in the research folder. Build and run
the posting probe to learn the starting state.

## Phase 1: read all documentation

- Make an index with one row per document (every PDF, note, screenshot folder and report). Nothing is skipped without
  a written reason (duplicate, hardware, outside the application).
- Read each guide **with its pictures**. Text extraction loses dialogs, ticks, greyed fields and arrows.
- For each guide write a short card: purpose, where it starts, steps, every field and button, keys, rules and
  validations, messages, settings that change the behaviour, data created or changed (stock, cash, accounts, numbers),
  what gets printed or sent, and links to other guides. Quote file and page. Mark what is stated and what you infer.
- Keep progress in the index, so another session continues from the next unread file. A document is "read" only when
  its card exists.

## Phase 2: observe what guides do not say

Much behaviour is never documented. Check each item below in the original, and record what you saw. Add more items as
you find them.

- **Application:** second start of the program (the original says it is already running and does not open twice);
  login; idle logout; closing with an unfinished bill; restart after a crash; taskbar and window behaviour.
- **Printing:** which printer each document uses, where that is configured (per register, per document type, Windows
  default), whether a dialog, preview or file box appears, copies, paper sizes, cash drawer. Express Pay must print
  the way the original does with the same settings.
- **Keyboard and focus:** focus on opening each window, Tab order, Enter, Esc, every function key, barcode scanner input.
- **Refusals:** every message box, its title, wording and buttons.
- **Numbers and dates:** rounding, decimals, document numbering, back dating, financial year.
- **Settings:** for every setting, what changes when it is on and off.
- **Failures:** database or printer unavailable, two computers changing the same data.
- **Data tools:** backup, restore, import, export.

## Phase 3: system architecture

Before new feature work, write `docs/architecture/`:

1. **Domain model:** entities and relations (item, batch, stock, warehouse, customer, supplier, register, account,
   every document type).
2. **Document lifecycles:** for each document, create, hold, edit, cancel, delete, and the exact effect on stock, cash,
   balances and journal entries.
3. **Connection map:** which function feeds which (sale, stock, cash, ledger, reports, loyalty), and which settings
   and rights control each.
4. **Cross-cutting services:** single instance, printing, messaging, numbering, rights, settings, event log, backup.
5. **Current code against this design:** what fits, what must be refactored, and why.
6. **Traceability:** each requirement links to its source (guide and page, or live observation), code and proof.

Every module must have one owner for each rule. Extend what exists; do not rewrite working code without a stated reason.

## Phase 4: gap analysis

Compare the architecture with the code, function by function. Update the ledger: one row per gap, with source, current
behaviour, needed behaviour, module, dependencies and size. Re-check all rows marked `VERIFY` or `UNVERIFIED`. Then give
the user a short summary and a build order, and **wait for approval**.

## Phase 5: build

Order by dependency, then by daily use: application shell and printing, billing and payments, cash, items and
purchasing, stock and reports, customers, settings, accounts, offers, salon, restaurant, offline. Finish one module
before the next. A function is done only when:

- behaviour and appearance match the source, including refusals and keys;
- `dotnet build` shows 0 errors and 0 warnings;
- `tools/posting-probe` passes on a database copy, with new checks for anything that moves stock, cash or accounts;
- it was run in the app on a database copy, and screens were compared side by side with the original picture;
- `AGENT_LOG.md` says what was done, how it was checked and what was not checked, and the ledger is updated.

## Rules that always apply

- Never copy the original's name, logo, pictures or store data. Draw our own icons in its style.
- The original uses a live database. Ask before starting it, before any Save, Delete or Post, and before changing a
  setting; set every changed setting back. Never type in a "Revalidate Password" window.
- Test SmartPOS only on a copy of the database. Afterwards restore `%LocalAppData%\SmartPOSv1\connection.json`, check
  that it says `"database": "SmartPOS"`, and drop the copy. Never do this while the user has SmartPOS open.
- Drive windows with posted messages or UI Automation only. No SendKeys, AppActivate or full-screen capture.
- Never stop a program you did not start without asking.
- No passwords or recovery codes in logs, commits or evidence. Never send the documents, code or data to outside
  services. Do not push unless asked.
- Never write "works" for something you did not run. If something is unclear after all sources, ask the user.

Start with Phase 0 and Phase 1. Report progress as documents read out of the total.
