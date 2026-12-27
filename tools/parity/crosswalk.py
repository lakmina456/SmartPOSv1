"""Crosswalk: one line per ledger row in scope, joining it to guides, evidence, knowledge and code.

Run from the SmartPOSv1 root (standard library only):

    python -I tools/parity/crosswalk.py     # rewrite docs/architecture/CROSSWALK.csv and print what has no source

Sources: the ledger, docs/knowledge/SOURCES.csv (docs2 rows name their guides), docs/knowledge/index_status.csv,
and crosswalk_map.txt (the hand-made join for every other row).

confidence: cited   the ledger's own source names the guide
            matched joined by title only (crosswalk_map.txt), guide pages not opened
            observed a live finding, original evidence in the repository or the investigation folder
            screen  layout only, the reference screenshot is the source
            code    only today's source says it is missing; no guide found
            note    a build or drawing note, not a behaviour
            none    no source found
"""
from __future__ import annotations

import csv
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
MAP = os.path.join(os.path.dirname(__file__), "crosswalk_map.txt")
OUT = os.path.join(ROOT, "docs", "architecture", "CROSSWALK.csv")
EVIDENCE = "docs/original-evidence"

COLUMNS = ["id", "status", "module", "guides", "text_only_guides", "evidence_files", "knowledge_section",
           "code_files", "confidence"]

SECTION = {
    "C_SALE": "LOGIC.md §3", "D_RETURN": "LOGIC.md §4", "B_PURCHASE": "LOGIC.md §5", "E_STOCK": "LOGIC.md §6",
    "F_CASH": "LOGIC.md §7", "G_MONEY": "LOGIC.md §7-8", "H_ACCOUNTS": "LOGIC.md §8", "A_MASTERS": "LOGIC.md §9",
    "J_REPORTS": "LOGIC.md §10", "I_SETTINGS": "SETTINGS.md", "NUMBERING": "SETTINGS.md §6",
    "PRINTING": "LOGIC.md §2; DOCUMENTS.md §3", "RIGHTS": "APPLICATION.md §4", "APPLICATION": "APPLICATION.md",
    "DB_OPS": "APPLICATION.md §5", "CONNECTIONS": "CONNECTIONS.md",
}

SCREENSHOTS = {
    "barcode-printing": "16_Barcode_Printing", "business-location-employees": "13_Business_Location_Employees",
    "cash-registers": "10_Cash_Registers", "customers": "11_Customers", "dashboard-about": "21_Dashboard_About",
    "grn-purchase": "08_GRN_Purchase", "invoice-layout": "15_XML4_Invoice_Format_Test", "items": "07_Items",
    "main-billing": "01_Main_Billing_Screen", "receive-payment": "04_Receive_Payment", "reports": "14_Reports",
    "settings": "19_Settings_Deep", "setup-hub": "06_SetUp_Hub", "setup-page2": "17_SetUp_Page2",
    "setup-page3": "18_SetUp_Page3", "setup-page4": "20_SetUp_Page4", "stock": "09_Stock",
    "suppliers-payments": "12_Suppliers_Payments", "test-sale-workflow": "05_Test_Sale_Workflow",
}

PATH = re.compile(r"[A-Za-z0-9_][A-Za-z0-9_./\\-]*\.(?:xaml\.cs|cs|xaml)\b")


def rows_of(path: str) -> list[dict[str, str]]:
    with open(os.path.join(ROOT, path), encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f))


def guide_id(token: str) -> str:
    return token if not token.isdigit() else f"D{int(token):03d}"


def read_map():
    groups: dict[tuple[str, str], tuple[str, list[str]]] = {}
    rows: dict[str, str] = {}
    with open(MAP, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line or line.startswith("#"):
                continue
            if line.startswith("@"):
                source, rest = line[1:].split(":", 1)
                # the group name may hold spaces; it ends where the capital module code starts
                m = re.match(r"(.*?)(?:^|\s+)([A-Z]_?[A-Z_]{2,})(?:\s+(\S+))?$", rest)
                if not m:
                    sys.exit(f"bad group line: {line}")
                groups[(source, m.group(1).strip())] = (m.group(2), m.group(3).split(",") if m.group(3) else [])
            else:
                rid, value = line.split(None, 1)
                rows[rid] = value.strip()
    return groups, rows


def group_of(groups, source: str, module: str):
    """The longest group name that the ledger module starts with."""
    best = max((g for s, g in groups if s == source and module.startswith(g)), key=len, default=None)
    return groups.get((source, best), ("", [])) if best is not None else ("", [])


def code_index() -> dict[str, str]:
    index: dict[str, str] = {}
    for base, dirs, files in os.walk(ROOT):
        dirs[:] = [d for d in dirs if d not in ("bin", "obj", ".git", "docs", "reports", "tools", "publish")]
        for name in files:
            if name.endswith((".cs", ".xaml")):
                rel = os.path.relpath(os.path.join(base, name), ROOT).replace("\\", "/")
                index[rel] = rel
                index.setdefault(name, rel)
    return index


def main() -> None:
    ledger = rows_of("reports/PARITY_LEDGER.csv")
    sources = {r["guide"]: r for r in rows_of("docs/knowledge/SOURCES.csv")}
    status = {r["guide"]: r for r in rows_of("docs/knowledge/index_status.csv")}
    cited: dict[str, list[str]] = {}
    for guide, r in sources.items():
        for rid in filter(None, re.split(r"[ ,;|]+", r["ledger_rows"])):
            cited.setdefault(rid, []).append(guide)
    groups, manual = read_map()
    code = code_index()

    out, unused, bad = [], set(manual), []
    for r in ledger:
        rid, source = r["id"], r["source"]
        short = "O:" + rid.rsplit("-", 1)[1] if source == "screen_lists" else rid
        unused.discard(short)
        if r["status"] in ("DUPLICATE", "OUT_OF_SCOPE"):
            continue
        module, group_code = group_of(groups, source, r["module"])
        value = manual.get(short, "")
        guides = list(cited.get(rid, []))
        confidence = "cited" if guides else ""
        if source == "docs2":
            guides += [g for g in re.findall(r"\b(?:D\d{3}|OLD\d)\b", r["evidence"]) if g not in guides]
            confidence = "cited" if guides else "none"
            module = next((status[g]["module"] for g in guides if g in status), "")
        elif value in ("note", "screen"):
            confidence = value
        elif value and value != "-":
            guides = [guide_id(t) for t in value.split(",")]
            confidence = "matched"
        bad += [f"{rid}: {g}" for g in guides if g not in status]

        evidence = []
        if source == "screen_lists":
            evidence = [r["evidence"], f"{EVIDENCE}/screenshots/{SCREENSHOTS.get(r['module'], '?')}"]
        elif source == "setup_tiles":
            evidence = [f"{EVIDENCE}/behaviour_map/25_Set_Up"]
        elif source == "behaviour_map":
            evidence = ["reports/behaviour-map-gap-list.md"]
        elif source == "docs1":
            evidence = ["reports/reference-docs-uiux-gap-list.md"]
        elif source == "docs2":
            evidence = sorted({x.strip() for g in guides for x in sources.get(g, {}).get("earlier_findings", "").split(";")
                               if x.strip()})
        for folder in (f"{EVIDENCE}/live_parity/{rid}", r["proof"].replace("\\", "/"),
                       f"{EVIDENCE}/{r['evidence']}" if source == "live" else ""):
            if folder and os.path.exists(os.path.join(ROOT, folder)) and folder not in evidence:
                evidence.append(folder)
        missing = [e for e in evidence if not os.path.exists(os.path.join(ROOT, e))
                   and not e.upper().startswith("F:/")]
        bad += [f"{rid}: no file {e}" for e in missing]

        files = []
        for token in PATH.findall(r["smartpos"] + " " + r["notes"]) + group_code:
            found = code.get(token.replace("\\", "/")) or code.get(os.path.basename(token))
            if found and found not in files:
                files.append(found)
        if not confidence:
            confidence = "observed" if source == "live" else "code" if source == "code" else "screen" \
                if source == "screen_lists" else "none"

        out.append({
            "id": rid, "status": r["status"], "module": module or "OTHER", "guides": ";".join(guides),
            "text_only_guides": ";".join(g for g in guides if status.get(g, {}).get("status") == "text only"),
            "evidence_files": ";".join(evidence), "knowledge_section": SECTION.get(module, "cards only"),
            "code_files": ";".join(files[:6]), "confidence": confidence,
        })

    with open(OUT, "w", encoding="utf-8-sig", newline="") as f:
        w = csv.DictWriter(f, fieldnames=COLUMNS)
        w.writeheader()
        w.writerows(out)

    from collections import Counter
    print(f"wrote {os.path.relpath(OUT, ROOT)}: {len(out)} rows")
    print("confidence:", dict(Counter(r["confidence"] for r in out)))
    print("no guide:", sum(not r["guides"] for r in out), "| no code file:", sum(not r["code_files"] for r in out))
    print("rows that depend on a text-only card:", sum(bool(r["text_only_guides"]) for r in out),
          "| text-only cards:", len({g for r in out for g in r["text_only_guides"].split(";") if g}))
    print("map keys with no ledger row:", sorted(unused)[:20], len(unused))
    print("problems:", len(bad))
    for b in bad[:30]:
        print("  ", b)


if __name__ == "__main__":
    main()
