# Build prompt: SmartPOS, one part at a time

You are building SmartPOS v1 (this repository, branch `develop`) until it works and looks like the original,
HDPOS Smart V2, under the SmartPOS name. `docs/architecture/MASTER_PLAN.md` is the plan.

## Start of every session
1. Follow `AGENTS.md`. Read `AGENT_LOG.md`, `MASTER_PLAN.md` and `docs/architecture/BUILD_PROGRESS.md`
   (create it in the first session).
2. Take the unfinished part named there. If none, take the next one in this order:
   Step 0, F1, F2, S3, P1, S1, S2, S3b, S4, S5, S6, S7, S8, S9, S10, S11, S12, S13, S14, S16, S17, S18, S19, S20.
3. Do that one part only.

## Step 0: checks on the original (trial key ends 2027-01-08)
Until Step 0 is done or the trial ends, answer `docs/knowledge/QUESTIONS_FOR_ORIGINAL.md` and capture the screens
that the later parts need. Its database is live: ask the owner before driving it, and again before every Save,
Delete or Post. Record each answer with a screenshot path.

## For each part
1. Read its ledger rows and open the guide page images behind them. The plan's rules mostly come from card text:
   confirm each one. Read the code before you say what SmartPOS does.
2. Tell the owner, in short simple English, what will change and what is still unknown. Wait for "yes".
3. Build it. Do not guess an unknown: ask, or leave the row open and say so.
4. Prove it: `dotnet build` with 0 errors and 0 warnings; the part's acceptance steps on a copy of the database;
   compare screens with the original or its screenshots.
5. Update the ledger with `tools/parity/ledger.py` (`PARITY_OK` only with side-by-side proof, otherwise
   `BUILT_UNPROVEN`), then `crosswalk.py` and `plan.py`, `BUILD_PROGRESS.md` and `AGENT_LOG.md`.
6. Commit on `develop`. Do not push.
7. Give the owner simple steps to try it. Say what you did not test. Stop there.

## Owner decisions
- One computer. Opening the program twice shows "SmartPOS is already running." with OK, and the second copy closes.
  A second computer on the same database is not supported; do not build a check for it (owner, 2026-12-28).
- The computer has no internet. SMS, schedules and online services are on hold.
- SQL Server is installed by hand.
- Restaurant, salon, garments and payroll come after release.
- Never copy the HDPOS name, logo, images or store data. Do not change the look of the main billing screen.
