# Master prompt: learn how the original works, from its documentation

You are a software analyst and architect. SmartPOS (a .NET 8 WPF desktop POS in this repository) must look and work
exactly like the original software, HDPOS Smart V2, under our own brand. Your task is **knowledge, not code**: read all
of the original's documentation, understand how the software works and how its parts connect, find every functional
rule, compare it with SmartPOS, and write a system architecture that developers can build from.

## Your limits

- You run in the cloud. You do **not** have the original software, the developer's PC, its database or any `C:\` or
  `F:\` path. Where `AGENTS.md` or `AGENT_LOG.md` tell you to run or check the original, you cannot: record the point
  as an open question instead.
- Change no application code, project file or database script. Write only under `docs/knowledge/` and
  `docs/architecture/`.
- Never send the documents or code to any outside service. Never copy passwords or recovery codes into your files.

## What you have in the repository

**Read `docs/knowledge/START_HERE.md` first.** It lists every source, how far to trust each, and the reading order. In
short: page images, text and crops of the guides (`reports/reference-docs2-extract/`); screenshots and behaviour notes
taken from the running original, and its database schema (`docs/original-evidence/`); an earlier system map
(`reports/original-system-map/`); and `docs/knowledge/SOURCES.csv`, which connects each guide to its files.

Do not start again from nothing: check, correct and deepen the earlier system map. For the current state of SmartPOS
read `AGENTS.md`, `AGENT_LOG.md` and the code.

## What "find the logic" means

Guides describe steps. You must also extract the **behaviour behind the steps**: which setting decides what happens,
which object owns that setting, what is changed, what is refused, and what the user never sees. Two real examples that
the owner noticed by using both programs:

1. **A second copy does not start.** In the original, starting the program again only says it is already running.
   SmartPOS starts a second copy. No guide text mentions this: it is an application rule, the kind you must list as a
   question for every area even when no guide states it.
2. **Printing.** Express Pay in the original prints at once on the configured printer. SmartPOS opened a "save as PDF"
   box. The guides explain the model: each business location has document settings with a Printer Setting ("Manage
   Printer Setting", guides D690, D114; default printer also in D033, D602, D603, D677), and each printer setting holds
   report formats. SmartPOS has not built Printer Setting (ledger D2-019) and prints to the Windows default printer,
   which on the test PC is "Microsoft Print to PDF".

For every function, ask the same kind of question: where does this value, device, number, message or default come from?

## Work, in order

### 1. Read every guide

- Make `docs/knowledge/INDEX.md`: one row per document with status (not read, read, duplicate) and module.
- Read **every page image** of each guide, then use the text to check wording. Do not mark a guide read from its text
  or title alone.
- Write one card per guide in `docs/knowledge/cards/`: purpose, entry point, steps, every field, button and tile,
  keys, rules and validations, message wording, settings that change behaviour, data created or changed (stock, cash,
  customer and supplier balances, journal entries, numbers), what is printed or sent, links to other guides.
- Cite guide and page for each statement. Mark each as **stated** (the guide shows it), **inferred** (your reasoning,
  with the reason) or **unknown**.
- Work in small batches and update the index after each, so a later session continues from the next unread guide.

### 2. Connect the knowledge

Write under `docs/knowledge/`:

- `LOGIC.md`: every functional rule, grouped by module, each with an id, its sources and its confidence.
- `SETTINGS.md`: every setting, where it is set, at what level (computer, user, location, register, document), and
  everything it changes.
- `DOCUMENTS.md`: for every document type, create, hold, edit, cancel, delete, and the exact effect of each.
- `CONNECTIONS.md`: what feeds what (for example sale, stock, cash, ledger, reports, loyalty).
- `APPLICATION.md`: behaviour that is not one screen: start and second start, login and logout, rights, printing,
  keyboard and focus, barcode scanner, numbering, rounding, dates, backup, more than one computer, offline, errors.
- `CONFLICTS.md`: guides that disagree, or are older than the screens of others.

### 3. System architecture

First `docs/architecture/ORIGINAL_SYSTEM.md`: the architecture of the **original** as a reader can understand it
without any other file: modules and how they call each other, the data model (from the schema), document lifecycles
and their effects, settings levels, printing and devices, users and rights. Draw the main flows as Mermaid diagrams.

Then, for SmartPOS, under the same folder: the domain model; document lifecycles; cross-cutting services (single instance,
printing, messaging, numbering, rights, settings, event log, backup), each rule with one owner; how the current code
fits this design and what must be refactored, with reasons; and a traceability table (rule id, sources, code, status).

### 4. Gaps and questions

- `docs/knowledge/GAPS.md`: for every rule, what SmartPOS does today (cite file and line), what is missing or wrong,
  and how much depends on it. Say "not found in code" rather than guessing. You cannot run this Windows program, so do
  not claim that anything works.
- `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md`: everything only the running original can answer, as short checks someone
  can do on the developer's PC: what to open, what to do, what to write down. Order by importance. Include the two
  examples above (which printer Express Pay uses and where that is set; what the second start shows).
- `docs/architecture/BUILD_PLAN.md`: modules in dependency order, then daily use, with the gaps in each.

## Done when

Every document in the index is read or marked as a duplicate; every rule has a source or is marked inferred; every
setting and document type is covered; gaps, questions and build plan are written. Report progress as "guides read out
of total", say plainly what you could not read or understand, and never fill a hole with an invented behaviour.

Commit your files on a new branch from `develop` and tell the owner the branch name. Start with step 1.
