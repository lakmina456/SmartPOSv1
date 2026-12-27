"""Builds the knowledge pack for an AI that has only this repository.

1. Copies the evidence about the original that lives outside the repo into docs/original-evidence/
   (skipped when the investigation folder is not there).
2. Writes docs/knowledge/SOURCES.csv: one row per guide with every file in the repo that is about it.

Run from anywhere:  python -I tools/knowledge_pack.py
"""
import csv
import os
import re
import shutil
from collections import defaultdict
from pathlib import Path

REPO = Path(__file__).resolve().parent.parent
INVESTIGATION = Path(r"F:\HDPOS_Files\HDPOS_Investigation")
EVIDENCE = REPO / "docs" / "original-evidence"
EXTRACT = REPO / "reports" / "reference-docs2-extract"

FOLDERS = ["screenshots", "behaviour_map", "button_audit", "live_parity", "logs", "report", "run2_billing",
           "ref_text", "tutorials_en_hdpos_smart"]
FILES = ["HDPOS Smart V2 workflow investigation report.md", "database_schema.xlsx"]
SKIP = {".zip", ".pdf", ".docx", ".exe", ".dll", ".bak", ".spart", ".spard"}
GUIDE = re.compile(r"(?<![A-Za-z0-9])(D\d{3}|OLD\d)(?!\d)")
PASSWORD = re.compile(rb"(Password:[ \t]*)@\w+")  # the vendor's default login, printed in one tutorial


def copy_evidence():
    if not INVESTIGATION.is_dir():
        print("investigation folder not found; evidence left as it is")
        return
    sources = [p for f in FOLDERS for p in (INVESTIGATION / f).rglob("*") if p.is_file()]
    sources += [INVESTIGATION / f for f in FILES]
    copied = 0
    for source in sources:
        if source.suffix.lower() in SKIP or not source.is_file():
            continue
        target = EVIDENCE / source.relative_to(INVESTIGATION)
        target.parent.mkdir(parents=True, exist_ok=True)
        if target.suffix.lower() in {".txt", ".md"}:
            target.write_bytes(PASSWORD.sub(rb"\1[removed]", source.read_bytes()))
        else:
            shutil.copy2(source, target)
        copied += 1
    print(f"evidence files copied: {copied}")
    schema_to_csv()


def schema_to_csv():
    try:
        import openpyxl
    except ImportError:
        print("openpyxl is not installed; database_schema.xlsx stays as it is")
        return
    book = openpyxl.load_workbook(EVIDENCE / "database_schema.xlsx", read_only=True)
    for number, sheet in enumerate(book.worksheets, 1):
        with open(EVIDENCE / f"database_schema_{number}.csv", "w", newline="", encoding="utf-8") as out:
            csv.writer(out).writerows(sheet.iter_rows(values_only=True))


def rel(path):
    return path.relative_to(REPO).as_posix()


def by_guide(folder, pattern):
    found = defaultdict(list)
    for path in sorted(folder.rglob("*")):
        match = pattern.match(path.name)
        if match:
            found[match.group(1).upper()].append(path)
    return found


def mentions(paths):
    found = defaultdict(set)
    for path in paths:
        for guide in set(GUIDE.findall(path.read_text(encoding="utf-8-sig", errors="replace"))):
            found[guide].add(rel(path))
    return found


def key(title):
    return re.sub(r"[^a-z0-9]", "", title.lower())


def topics():
    """Guide title -> topic code, from the union catalogue of the system map."""
    catalogue = REPO / "reports" / "original-system-map" / "09_PDF_UNION_CATALOGUE.md"
    row = re.compile(r"^\|\s*\d+\s*\|\s*`(.+?)\.pdf`\s*\|[^|]*\|[^|]*\|\s*(\w+)", re.I | re.M)
    return {key(title): topic for title, topic in row.findall(catalogue.read_text(encoding="utf-8-sig"))}


def build_index():
    own = re.compile(r"(D\d{3}|OLD\d)_", re.I)
    crop = re.compile(r"(d\d{3}|old\d)", re.I)
    text = by_guide(EXTRACT / "text", own)
    ocr = by_guide(EXTRACT / "ocr", own)
    pages = by_guide(EXTRACT / "pages", own)
    crops = by_guide(EXTRACT / "_view_tmp", crop)
    findings = mentions(sorted((EXTRACT / "findings").rglob("*.md")))
    topic = topics()
    ledger = defaultdict(list)
    with open(REPO / "reports" / "PARITY_LEDGER.csv", encoding="utf-8-sig", newline="") as source:
        for row in csv.DictReader(source):
            for guide in set(GUIDE.findall(" ".join(v for v in row.values() if v))):
                ledger[guide].append(row["id"])

    out_path = REPO / "docs" / "knowledge" / "SOURCES.csv"
    out_path.parent.mkdir(parents=True, exist_ok=True)
    guides = sorted(set(text) | set(pages))
    with open(out_path, "w", newline="", encoding="utf-8") as out:
        writer = csv.writer(out)
        writer.writerow(["guide", "title", "page_images", "page_folder", "crop_images", "crop_files", "text", "ocr",
                         "earlier_findings", "topic", "ledger_rows"])
        for guide in guides:
            names = text.get(guide) or pages.get(guide)
            folders = [p for p in pages.get(guide, []) if p.is_dir()]
            images = [p for f in folders for p in sorted(f.rglob("*")) if p.is_file()]
            cuts = [p for p in crops.get(guide, []) if p.is_file()]
            writer.writerow([
                guide,
                names[0].stem.split("_", 1)[-1],
                len(images),
                "; ".join(rel(f) for f in folders),
                len(cuts),
                "; ".join(rel(p) for p in cuts),
                "; ".join(rel(p) for p in text.get(guide, [])),
                "; ".join(rel(p) for p in ocr.get(guide, [])),
                "; ".join(sorted(findings.get(guide, []))),
                topic.get(key(names[0].stem.split("_", 1)[-1]), ""),
                " ".join(sorted(ledger.get(guide, []))),
            ])
    print(f"guides: {len(guides)}; with page images: {sum(1 for g in guides if pages.get(g))}; "
          f"with crops: {sum(1 for g in guides if crops.get(g))}; with a topic: {sum(1 for g in guides if key((text.get(g) or pages[g])[0].stem.split('_', 1)[-1]) in topic)}")


if __name__ == "__main__":
    copy_evidence()
    build_index()
