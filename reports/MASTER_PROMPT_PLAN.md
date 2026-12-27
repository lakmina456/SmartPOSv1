# Master prompt: one plan from the ledger and the knowledge

You are the planning architect for SmartPOS v1 (this repository, branch `develop`). It must look and work like the
original software, HDPOS Smart V2, under our own brand. Join two things that are still separate:

- **The ledger**, `reports/PARITY_LEDGER.csv`: the list of work, one row per behaviour.
- **The knowledge**, `docs/knowledge/` and `docs/architecture/`: how the original works.

The result is knowledge strong enough to build from, and one plan in which every open row has a place.
Write documents and update the ledger. Change no application code, project file or database script.

## Read first

1. `AGENTS.md` and `AGENT_LOG.md` (current state, open work, gotchas).
2. `docs/knowledge/START_HERE.md`, then `docs/knowledge/VERIFICATION.md`.
3. `tools/parity/README.md` (statuses, and how rows are changed).
4. `docs/architecture/` and `docs/knowledge/GAPS.md`.

## Rules

- Trust in this order: the running original and `docs/original-evidence/`; guide page images; database structure;
  guide cards and summaries; inference. Mark every statement **observed**, **stated**, **inferred** or **unknown**, and
  name its source. Never fill an unknown with a guess.
- The knowledge pack was only sample-checked. Confirm a claim before you plan work on it: read the guide page, and for a
  statement about SmartPOS read the code and cite file and line.
- Change the ledger only with `python -I tools/parity/ledger.py set` and `add`. Never edit the CSV by hand. Never set a
  row to `PARITY_OK`: that needs a comparison with the running original.
- Do not start or drive the original without the owner's approval. Put what only it can answer in
  `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md`.
- No passwords, store data, or HDPOS or Hyper Drive branding in anything you write for SmartPOS.
- Keep reading in your own context; do not report a file as read unless you opened it.

## Work in passes

The job is larger than one session. After each pass, save your files, record where you stopped in
`docs/architecture/PLAN_PROGRESS.md`, add an `AGENT_LOG.md` entry and commit on `develop`. Do not push. A later session
starts from that file.

**Pass 1: join.** Make `docs/architecture/CROSSWALK.csv`: ledger id, module, guides, evidence files, knowledge section,
code files, confidence. Every ledger row that is not `DUPLICATE` or `OUT_OF_SCOPE` gets a line. Then look the other
way: a rule or gap with no ledger row is added with `ledger.py add` (the single-instance rule is one). Report the rows
with no source and the rules with no row.

**Pass 2: prove the pieces fit.** In `docs/architecture/DAY_STORIES.md`, follow whole working days across modules, for
example: open the register; receive stock (GRN); sell with discount, tax and an offer; take mixed and credit payment;
print; hold and pick a bill; return goods; transfer cash; close the register; read the reports and accounts. Add stories
for first install, a second computer, back-up and restore, and lost connection. At each step write which documents,
stock, cash, ledger entries, numbers, settings and rights change, and which module reads them next. A step you cannot
explain is a knowledge hole: list it.

**Pass 3: deepen where it matters.** Module by module, in the order of the day stories: open the page images for every
`text only` card that an open row depends on, correct the card, and set it to `read` in `index_status.csv` (then run
`python -I docs/knowledge/tools/make_index.py`). Set doubtful `VERIFY` rows to `OPEN` only when a source settles them.

**Pass 4: plan.** Write `docs/architecture/MASTER_PLAN.md`:

- The shared foundations first (those in `SMARTPOS_ARCHITECTURE.md` that survive your checks), then slices a user
  can try from start to end. Order by dependency, then by daily use in a shop.
- For each slice: ledger ids, guides and page numbers, the rules with their labels, data changes and migrations, code
  files to extend, acceptance steps a tester can follow, and what must first be answered by the original.
- Mark each slice **ready** (all rules observed or stated), **needs the original**, or **needs the owner's decision**.
- Record dependencies in the ledger with `set ID STATUS --depends ...`.

## Done when

- Every row in scope is in exactly one slice, or listed with the reason it is not.
- Every day story runs from start to end, or names its holes.
- `docs/architecture/BUILD_PLAN.md` points to `MASTER_PLAN.md`, so there is one plan.

## Report back

Answer first, in plain words: rows planned, slices ready, questions for the original, decisions for the owner, and what
you did not check.
