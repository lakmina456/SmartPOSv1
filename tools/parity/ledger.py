"""Parity ledger: one row per behaviour SmartPOS must match in the original POS.

Run from the SmartPOSv1 root (any OS, standard library only):

    python -I tools/parity/ledger.py build     # (re)build reports/PARITY_LEDGER.csv from every gap source
    python -I tools/parity/ledger.py status    # counts per status, per source and per wave
    python -I tools/parity/ledger.py next [N]  # the next N rows that are ready to work on (default 15)
    python -I tools/parity/ledger.py set ID STATUS [--proof PATH] [--note TEXT] [--depends ID,ID]
    python -I tools/parity/ledger.py add ID MODULE TITLE [--original ..] [--smartpos ..] [--note ..]  # a live finding

Sources (see tools/parity/README.md):
  D2-nnn   reports/reference-docs2-full-gap-list.md (help-PDF audit, the main backlog)
  DOC-nnn  reports/reference-docs-uiux-gap-list.md (older help-PDF audit; a DOC row that a D2 row re-reads is DUPLICATE)
  BM-n     reports/behaviour-map-gap-list.md tables
  TILE-*   Set-Up tile names from the behaviour-map deep pass, re-checked against today's source
  OLD-*    "Still different / guessed" bullets of the older reports/*-gap-list.md files
  CODE-*   every "not built" message, NotBuilt click handler and NotBuilt Set-Up tile in today's source
  KNOW-*   a rule or risk found by joining the knowledge pack with the ledger (added with `add`, see CROSSWALK.csv)

A rebuild keeps what `set` wrote (status, proof, depends_on, notes on rows marked manual = 1).
A CODE row whose message has left the source becomes BUILT_UNPROVEN; any other row whose source is gone
becomes SOURCE_GONE. Nothing here is proof: PARITY_OK needs the live evidence in the proof column.
"""
from __future__ import annotations

import csv
import hashlib
import os
import re
import sys
from collections import Counter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
REPORTS = os.path.join(ROOT, "reports")
LEDGER = os.path.join(REPORTS, "PARITY_LEDGER.csv")

COLUMNS = ["id", "source", "module", "wave", "title", "source_status", "status", "smartpos", "evidence",
           "related", "depends_on", "proof", "manual", "notes"]

STATUSES = ["OPEN", "VERIFY", "BUILT_UNPROVEN", "PARITY_OK", "POST_RELEASE", "OUT_OF_SCOPE", "DUPLICATE",
            "SOURCE_GONE"]

# Built in SmartPOS and logged in AGENT_LOG.md, but not yet compared side by side with the live original.
BUILT_D2 = {"D2-001", "D2-002", "D2-004", "D2-005", "D2-007", "D2-015", "D2-016", "D2-020", "D2-021",
            "D2-362", "D2-363", "D2-365"}

# User decision Q3 (AGENT_LOG E-092): retail first. Restaurant, salon / service, garments and payroll come after
# the release. Packages, BOM / make plans, CR sessions and employees stay in scope.
POST_RELEASE = re.compile(
    r"\bKOTs?\b|kitchen|restaurant|dining|reserve a table|\btokens?\b|appointment|salon|garment|size or color|"
    r"customer items?\b|repair|\bAMC\b|salary|payroll|employee commission|time in and time out",
    # Retail rows that only mention a restaurant word are kept in scope with `set ... OPEN` (manual wins).
    re.IGNORECASE)
POST_RELEASE_AREAS = {"Restaurant / KOT / dining"}


def read(path: str) -> str:
    with open(path, encoding="utf-8") as f:
        return f.read()


def short_hash(*parts: str) -> str:
    return hashlib.sha1("|".join(parts).encode("utf-8")).hexdigest()[:8]


def clean(text: str, limit: int = 300) -> str:
    text = re.sub(r"\s+", " ", text.replace("`", "")).strip()
    return text if len(text) <= limit else text[: limit - 1] + "…"


def row(**values: str) -> dict[str, str]:
    r = {c: "" for c in COLUMNS}
    r.update({k: v for k, v in values.items() if v is not None})
    return r


def in_scope(status: str, text: str, area: str = "") -> str:
    if status in ("OPEN", "VERIFY") and (area in POST_RELEASE_AREAS or POST_RELEASE.search(text)):
        return "POST_RELEASE"
    return status


# ---------------------------------------------------------------- D2 rows (reference-docs2-full-gap-list.md)

D2_HEAD = re.compile(r"^\*\*(D2-\d+)\*\* `([A-Z0-9_]+)` · ([^·]*) · `([A-Z0-9_]+)`(?: · Wave (\d+))?")
FIELD = re.compile(r"^- ([A-Za-z ]+): (.*)$")


def parse_blocks(text: str, head: re.Pattern[str]):
    """Yields (match, fields, area) for each bold-id block; area is the last ### heading above it."""
    area = ""
    lines = text.splitlines()
    i = 0
    while i < len(lines):
        line = lines[i]
        if line.startswith("### "):
            area = line[4:].strip()
        m = head.match(line)
        if not m:
            i += 1
            continue
        fields: dict[str, str] = {}
        i += 1
        while i < len(lines) and lines[i].strip() and not head.match(lines[i]):
            f = FIELD.match(lines[i])
            if f:
                key = f.group(1).strip().lower()
                fields[key] = (fields[key] + " | " + f.group(2)) if key in fields else f.group(2)
            i += 1
        yield m, fields, area


def d2_rows() -> list[dict[str, str]]:
    text = read(os.path.join(REPORTS, "reference-docs2-full-gap-list.md"))
    rows: dict[str, dict[str, str]] = {}
    for m, f, area in parse_blocks(text, D2_HEAD):
        rid, src_status, pdfs, tag, wave = m.groups()
        today = f.get("smartpos today", "")
        if rid in rows:  # "Deep pass: more detail for existing rows" repeats an id: keep the first, add the detail
            rows[rid]["notes"] = clean(rows[rid]["notes"] + " | detail: " + (f.get("original") or today), 600)
            continue
        title = f.get("title") or f.get("original", "")
        title = re.sub(r" — screens and captions in .*$", "", title)
        pdf_line = f.get("pdf", "")
        smartpos = pdf_line.split("SmartPOS:", 1)[1] if "SmartPOS:" in pdf_line else ""
        status = {"OUT_OF_APP_SCOPE": "OUT_OF_SCOPE", "UNVERIFIED": "VERIFY"}.get(src_status, "OPEN")
        if rid in BUILT_D2:
            status = "BUILT_UNPROVEN"
        status = in_scope(status, title + " " + f.get("original", ""), area)
        related = sorted(set(re.findall(r"DOC-\d{3}", today)))
        rows[rid] = row(id=rid, source="docs2", module=area or "Curated", wave=wave or "", title=clean(title, 200),
                        source_status=src_status, status=status, smartpos=clean(smartpos, 200),
                        evidence=clean(f"{pdfs.strip()} ({tag}) " + pdf_line.split("·")[0].replace("PDF:", "").strip(), 200),
                        related=",".join(related),
                        notes=clean("change: " + f.get("change needed", ""), 400) if f.get("change needed") else "")
    return list(rows.values())


# ---------------------------------------------------------------- DOC rows (reference-docs-uiux-gap-list.md)

# Headers vary: "`MISSING` · PDF 134 · `ALREADY_KNOWN`", "`WRONG_SCREEN` / `MISSING` · PDFs ... · mixed". The first
# status counts; the third part is a tag only when it is in backticks.
DOC_HEAD = re.compile(r"^\*\*(DOC-\d+)\*\* `([A-Z0-9_]+)`[^·]*· ([^·]*?)(?: · (?:`([A-Z0-9_]+)`)?.*)?$")


def doc_rows(d2: list[dict[str, str]]) -> list[dict[str, str]]:
    text = read(os.path.join(REPORTS, "reference-docs-uiux-gap-list.md"))
    reread: dict[str, list[str]] = {}
    for r in d2:
        for doc in filter(None, r["related"].split(",")):
            reread.setdefault(doc, []).append(r["id"])
    rows = []
    seen = set()
    for m, f, area in parse_blocks(text, DOC_HEAD):
        rid, src_status, pdfs, tag = m.groups()
        if rid in seen:
            continue
        seen.add(rid)
        title = f.get("original", "")
        status = "VERIFY" if src_status == "UNVERIFIED" else "OPEN"
        status = in_scope(status, title, area)
        dup = reread.get(rid, [])
        if dup:
            status = "DUPLICATE"
        rows.append(row(id=rid, source="docs1", module=area, title=clean(title, 200), source_status=src_status,
                        status=status, smartpos=clean(f.get("smartpos today", ""), 200),
                        evidence=clean(f"PDF {pdfs.strip()} ({tag or ''})", 120), related=",".join(dup),
                        notes=clean("change: " + f.get("change needed", ""), 400) if f.get("change needed") else ""))
    return rows


# ---------------------------------------------------------------- behaviour map tables and Set-Up tiles

CODE_GLOBS = (".cs", ".xaml")


def source_files() -> list[str]:
    out = []
    for top in ("Views", "ViewModels", "Services", "Models", "Infrastructure"):
        for base, _, files in os.walk(os.path.join(ROOT, top)):
            out += [os.path.join(base, n) for n in files if n.endswith(CODE_GLOBS)]
    return out


def norm(name: str) -> str:
    return re.sub(r"[^a-z0-9]", "", name.lower().replace("&", "").rstrip(":"))


def behaviour_rows(source_text: str) -> list[dict[str, str]]:
    path = os.path.join(REPORTS, "behaviour-map-gap-list.md")
    rows = []
    section = ""
    for line in read(path).splitlines():
        if line.startswith("## "):
            section = line[3:].strip()
        cells = [c.strip() for c in line.strip().strip("|").split("|")]
        if line.startswith("| BM-") and len(cells) >= 4:
            rid, entry, original, now = cells[0], cells[1], cells[2], cells[3]
            status = in_scope("VERIFY", entry + " " + original)
            rows.append(row(id=rid, source="behaviour_map", module=clean(entry, 60), title=clean(original, 200),
                            source_status="OPEN_IN_MAP", status=status, smartpos=clean(now, 200),
                            evidence="reports/behaviour-map-gap-list.md · " + section))
        elif section.startswith("25 Set-Up deep pass") and len(cells) == 3 and "/" in cells[1] and cells[1][0].isdigit():
            module = cells[0]
            for name in [n.strip() for n in cells[2].split(";") if n.strip()]:
                found = norm(name) in source_text
                status = in_scope("VERIFY" if found else "OPEN", module + " " + name)
                rows.append(row(id=f"TILE-{short_hash(module, name)}", source="setup_tiles", module=module,
                                title=f"Set-Up tile: {clean(name, 120)}", source_status="NOT_IN_SOURCE_13DEC",
                                status=status,
                                smartpos="name now in source (check behaviour)" if found else "name not in source",
                                evidence="behaviour_map/25_Set_Up/deep (tile inventory)"))
    return rows


# ---------------------------------------------------------------- older screen gap lists

OPEN_SECTIONS = re.compile(r"^## (Still different|Still differs)", re.IGNORECASE)


def old_list_rows() -> list[dict[str, str]]:
    rows = []
    for name in sorted(os.listdir(REPORTS)):
        if not name.endswith("-gap-list.md") or name.startswith("reference-docs") or name.startswith("behaviour-map"):
            continue
        module = name[: -len("-gap-list.md")]
        inside = False
        bullet = ""
        bullets: list[str] = []
        for line in read(os.path.join(REPORTS, name)).splitlines() + ["## end"]:
            if line.startswith("## ") or line.startswith("### "):
                if bullet:
                    bullets.append(bullet)
                    bullet = ""
                inside = bool(OPEN_SECTIONS.match(line))
                continue
            if not inside:
                continue
            if line.startswith("- "):
                if bullet:
                    bullets.append(bullet)
                bullet = line[2:]
            elif line.startswith("  ") and bullet:
                bullet += " " + line.strip()
        if bullet:
            bullets.append(bullet)
        for text in bullets:
            rows.append(row(id=f"OLD-{module}-{short_hash(text)}", source="screen_lists", module=module,
                            title=clean(text, 300), source_status="STILL_DIFFERENT", status=in_scope("VERIFY", text),
                            evidence=f"reports/{name}"))
    return rows


# ---------------------------------------------------------------- today's source: what still says "not built"

MSG = re.compile(r'"([^"\n]{0,160}not built yet[^"\n]{0,60})"')
CALL = re.compile(r'NotBuilt\w*\(\s*(?:\w+\s*,\s*)?"([^"\n]+)"\s*\)')
SPEC_TILE = re.compile(r'\.Tile\(\s*"([^"]+)"\s*,\s*"([^"]+)"\s*(?:\)|,\s*TileAction\.NotBuilt\b)')
XAML_CLICK = re.compile(r'<[^>]*Click="[A-Za-z_]*NotBuilt[A-Za-z_]*"[^>]*>', re.S)
XAML_ATTR = re.compile(r'\b(ToolTip|Tag|Content)="([^"{]+)"')
SPEC_TITLE = re.compile(r'new TablePageSpec\(\s*"[^"]*"\s*,\s*"([^"]+)"')


def code_rows() -> tuple[list[dict[str, str]], str]:
    rows = []
    corpus = []
    for path in source_files():
        rel = os.path.relpath(path, ROOT).replace("\\", "/")
        text = read(path)
        corpus.append(norm(text))
        found: list[tuple[str, int]] = []
        for m in MSG.finditer(text):
            msg = m.group(1)
            if "{" in msg and msg.lstrip("{").startswith(("(", "what", "tip", "text", "name", "action", "screen", "l.", "btn", "toolTip")):
                continue  # a generic handler; the callers below name the feature
            found.append((msg, m.start()))
        for m in CALL.finditer(text):
            found.append((f"{m.group(1)} is not built yet.", m.start()))
        if rel.endswith(".xaml"):
            for m in XAML_CLICK.finditer(text):
                attrs = dict(XAML_ATTR.findall(m.group(0)))
                what = attrs.get("ToolTip") or attrs.get("Tag") or attrs.get("Content") or "(unnamed button)"
                found.append((f"{what} is not built yet.", m.start()))
        else:
            titles = [(t.start(), t.group(1)) for t in SPEC_TITLE.finditer(text)]
            for m in SPEC_TILE.finditer(text):
                owner = next((t for s, t in reversed(titles) if s < m.start()), "")
                found.append((f"{(owner + ' > ') if owner else ''}{m.group(2)} (tile) is not built yet.", m.start()))
        seen: Counter[str] = Counter()
        for msg, pos in found:
            seen[msg] += 1
            line = text.count("\n", 0, pos) + 1
            rid = f"CODE-{short_hash(rel, msg, str(seen[msg]))}"
            rows.append(row(id=rid, source="code", module=os.path.basename(rel).split(".")[0],
                            title=clean(msg, 200), source_status="NOT_BUILT_IN_SOURCE",
                            status=in_scope("OPEN", msg), smartpos=f"{rel}:{line}", evidence="today's source"))
    return rows, "\n".join(corpus)


# ---------------------------------------------------------------- build / merge

def load() -> dict[str, dict[str, str]]:
    if not os.path.exists(LEDGER):
        return {}
    with open(LEDGER, encoding="utf-8-sig", newline="") as f:
        return {r["id"]: {c: r.get(c, "") for c in COLUMNS} for r in csv.DictReader(f)}


def save(rows: list[dict[str, str]]) -> None:
    order = {"docs2": 0, "docs1": 1, "behaviour_map": 2, "setup_tiles": 3, "screen_lists": 4, "code": 5}

    def key(r: dict[str, str]):
        num = re.search(r"\d+", r["id"])
        return order.get(r["source"], 9), r["module"] if r["source"] in ("code", "setup_tiles", "screen_lists") else "", \
            int(num.group()) if num and r["source"] in ("docs2", "docs1", "behaviour_map") else 0, r["id"]

    with open(LEDGER, "w", encoding="utf-8-sig", newline="") as f:
        w = csv.DictWriter(f, fieldnames=COLUMNS)
        w.writeheader()
        w.writerows(sorted(rows, key=key))


def build() -> None:
    old = load()
    code, corpus = code_rows()
    d2 = d2_rows()
    fresh = d2 + doc_rows(d2) + behaviour_rows(corpus) + old_list_rows() + code
    ids = Counter(r["id"] for r in fresh)
    clashes = [i for i, n in ids.items() if n > 1]
    if clashes:
        sys.exit(f"duplicate ids from the sources: {clashes[:10]}")
    merged = []
    for r in fresh:
        prev = old.get(r["id"])
        if prev:
            for c in ("depends_on", "proof"):
                r[c] = prev[c] or r[c]
            if prev["manual"] == "1":
                r["status"], r["manual"] = prev["status"], "1"
                r["notes"] = prev["notes"] or r["notes"]
        merged.append(r)
    fresh_ids = set(ids)
    for rid, prev in old.items():
        if rid in fresh_ids:
            continue
        if prev["manual"] != "1":
            prev["status"] = "BUILT_UNPROVEN" if prev["source"] == "code" else "SOURCE_GONE"
        merged.append(prev)
    save(merged)
    print(f"wrote {os.path.relpath(LEDGER, ROOT)}: {len(merged)} rows")
    status(merged)


def status(rows: list[dict[str, str]] | None = None) -> None:
    rows = rows if rows is not None else list(load().values())
    by_status = Counter(r["status"] for r in rows)
    print("\nstatus:", ", ".join(f"{s} {by_status[s]}" for s in STATUSES if by_status[s]))
    unknown = [s for s in by_status if s not in STATUSES]
    if unknown:
        print("UNKNOWN STATUS:", unknown)
    print("\nper source (OPEN / VERIFY / BUILT_UNPROVEN / PARITY_OK / other):")
    for src in sorted({r["source"] for r in rows}):
        c = Counter(r["status"] for r in rows if r["source"] == src)
        other = sum(n for s, n in c.items() if s not in ("OPEN", "VERIFY", "BUILT_UNPROVEN", "PARITY_OK"))
        print(f"  {src:14} {c['OPEN']:4} {c['VERIFY']:4} {c['BUILT_UNPROVEN']:4} {c['PARITY_OK']:4} {other:4}")
    waves = Counter(r["wave"] for r in rows if r["source"] == "docs2" and r["status"] == "OPEN")
    print("\nopen docs2 rows per wave:", ", ".join(f"W{w} {waves[w]}" for w in sorted(waves, key=lambda x: int(x or 99))))


def ready(rows: dict[str, dict[str, str]]) -> list[dict[str, str]]:
    done = {"PARITY_OK", "BUILT_UNPROVEN", "OUT_OF_SCOPE", "DUPLICATE"}

    def ok(r: dict[str, str]) -> bool:
        deps = [d for d in r["depends_on"].split(",") if d]
        return all(rows.get(d, {}).get("status") in done for d in deps)

    open_rows = [r for r in rows.values() if r["status"] in ("OPEN", "BUILT_UNPROVEN") and ok(r)]
    # Built-but-unproven first (cheapest to close), then docs2 by wave, then the rest.
    return sorted(open_rows, key=lambda r: (r["status"] != "BUILT_UNPROVEN", r["source"] != "docs2",
                                             int(r["wave"] or 99), r["id"]))


def main(argv: list[str]) -> None:
    cmd = argv[1] if len(argv) > 1 else "status"
    if cmd == "build":
        build()
    elif cmd == "status":
        status()
    elif cmd == "next":
        n = int(argv[2]) if len(argv) > 2 else 15
        for r in ready(load())[:n]:
            print(f"{r['id']:10} {r['status']:15} W{r['wave'] or '-':2} {r['module'][:24]:24} {r['title'][:90]}")
    elif cmd == "set" and len(argv) >= 4:
        rows = load()
        rid, new = argv[2], argv[3]
        if rid not in rows:
            sys.exit(f"no row {rid}")
        if new not in STATUSES:
            sys.exit(f"status must be one of {STATUSES}")
        if new == "PARITY_OK" and "--proof" not in argv and not rows[rid]["proof"]:
            sys.exit("PARITY_OK needs --proof <path to the side-by-side evidence>")
        r = rows[rid]
        r["status"], r["manual"] = new, "1"
        args = argv[4:]
        for flag, col in (("--proof", "proof"), ("--note", "notes"), ("--depends", "depends_on")):
            if flag in args:
                r[col] = args[args.index(flag) + 1]
        save(list(rows.values()))
        print(f"{rid} -> {new}")
    elif cmd == "add" and len(argv) >= 5:
        # A gap found during a live check (no source list has it): kept across rebuilds because manual = 1.
        rows = load()
        rid, module, title = argv[2], argv[3], argv[4]
        if rid in rows:
            sys.exit(f"row {rid} exists; use set")
        r = row(id=rid, source="knowledge" if rid.startswith("KNOW-") else "live", module=module, title=clean(title), status="OPEN")
        r["manual"] = "1"
        args = argv[5:]
        for flag, col in (("--original", "evidence"), ("--smartpos", "smartpos"), ("--note", "notes"),
                          ("--depends", "depends_on"), ("--wave", "wave")):
            if flag in args:
                r[col] = args[args.index(flag) + 1]
        rows[rid] = r
        save(list(rows.values()))
        print(f"added {rid}")
    else:
        print(__doc__)


if __name__ == "__main__":
    main(sys.argv)
