# Re-extract and render the 9 PDFs that failed on trailing-space folder names.
from __future__ import annotations

import json
from pathlib import Path

import fitz

from importlib.machinery import SourceFileLoader

mod = SourceFileLoader(
    "extract_render",
    str(Path(__file__).resolve().parent / "02_extract_render.py"),
).load_module()

ROOT = Path(__file__).resolve().parent
INV = json.loads((ROOT / "inventory.json").read_text(encoding="utf-8"))
EXT = json.loads((ROOT / "extract.json").read_text(encoding="utf-8"))
DOC2 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document2")

failed = [r for r in EXT["results"] if not r.get("ok")]
print("retry", len(failed))

# patch safe_stem to strip trailing spaces after truncation
_old = mod.safe_stem

def safe_stem(name: str) -> str:
    return _old(name).rstrip(" .") or "pdf"

mod.safe_stem = safe_stem

by_name = {r["name"]: r for r in EXT["results"]}
for rec in failed:
    src = Path(rec["path"])
    catalog_id = rec["id"]
    new = mod.process_one(src, catalog_id, skip_render=False)
    new["sha256"] = rec.get("sha256")
    new["sha256_short"] = rec.get("sha256_short")
    new["source"] = rec.get("source", "doc2")
    new["duplicate_of"] = rec.get("duplicate_of")
    new["in_old_203_name"] = rec.get("in_old_203_name")
    print(catalog_id, new.get("ok"), new.get("pages"), new.get("text_quality"), new.get("error"), new.get("page_dir"))
    # replace
    for i, old in enumerate(EXT["results"]):
        if old["id"] == catalog_id:
            EXT["results"][i] = new
            break

EXT["ok"] = sum(1 for r in EXT["results"] if r.get("ok"))
EXT["unreadable"] = [r["name"] for r in EXT["results"] if not r.get("ok")]
EXT["pages_doc2"] = sum(r.get("pages") or 0 for r in EXT["results"] if r.get("source") == "doc2")
EXT["images_doc2"] = sum(r.get("images") or 0 for r in EXT["results"] if r.get("source") == "doc2")
EXT["custom_font"] = [r["name"] for r in EXT["results"] if r.get("text_quality") == "CUSTOM_FONT"]
EXT["low_text"] = [r["name"] for r in EXT["results"] if r.get("text_quality") == "LOW_TEXT"]
(ROOT / "extract.json").write_text(json.dumps(EXT, indent=2), encoding="utf-8")
print("ok", EXT["ok"], "unreadable", EXT["unreadable"], "pages", EXT["pages_doc2"], "images", EXT["images_doc2"])
