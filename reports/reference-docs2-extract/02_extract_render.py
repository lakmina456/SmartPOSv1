# Extract text, classify fonts, render every unique PDF page. Not app code.
from __future__ import annotations

import json
import re
import sys
from pathlib import Path

import fitz

ROOT = Path(__file__).resolve().parent
INV = json.loads((ROOT / "inventory.json").read_text(encoding="utf-8"))
DOC2 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document2")
DOC1 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document")
PAGES = ROOT / "pages"
TEXT = ROOT / "text"
PAGES.mkdir(parents=True, exist_ok=True)
TEXT.mkdir(parents=True, exist_ok=True)

ZOOM = 1.45
JPEG_QUALITY = 72


def safe_stem(name: str) -> str:
    stem = Path(name).stem
    stem = re.sub(r"[^\w.\- ()]+", "_", stem, flags=re.UNICODE)
    stem = stem.strip(" .")
    if len(stem) > 80:
        stem = stem[:80]
    return stem or "pdf"


def letter_ratio(text: str) -> tuple[int, int, float]:
    letters = sum(1 for c in text if c.isalpha())
    controls = sum(1 for c in text if ord(c) < 32 and c not in "\t\n\r")
    total = max(len(text), 1)
    return letters, controls, letters / total


def classify(text: str, pages: int) -> str:
    letters, controls, ratio = letter_ratio(text)
    stripped = text.strip()
    if not stripped:
        return "LOW_TEXT"
    # custom fonts often extract as control chars or private-use glyphs
    pua = sum(1 for c in text if 0xE000 <= ord(c) <= 0xF8FF)
    if letters < 20 and (controls > 10 or pua > 10 or ratio < 0.08):
        return "CUSTOM_FONT"
    if letters < 40 and pages <= 2 and ratio < 0.15:
        return "CUSTOM_FONT"
    if letters < 30 * max(pages, 1) and ratio < 0.12:
        return "LOW_TEXT"
    if ratio < 0.18 and letters < 80:
        return "CUSTOM_FONT"
    return "TEXT_OK"


def image_count(doc: fitz.Document) -> int:
    n = 0
    for i in range(doc.page_count):
        n += len(doc.get_page_images(i, full=True))
    return n


def extract_text(doc: fitz.Document) -> str:
    parts = []
    for i, page in enumerate(doc, 1):
        t = page.get_text("text") or ""
        parts.append(f"--- page {i} ---\n{t}")
    return "\n".join(parts)


def render_pages(doc: fitz.Document, folder: Path) -> int:
    folder.mkdir(parents=True, exist_ok=True)
    mat = fitz.Matrix(ZOOM, ZOOM)
    written = 0
    for i, page in enumerate(doc, 1):
        out = folder / f"p{i:02d}.jpg"
        if out.exists() and out.stat().st_size > 1000:
            written += 1
            continue
        pix = page.get_pixmap(matrix=mat, alpha=False)
        pix.save(str(out), jpg_quality=JPEG_QUALITY)
        written += 1
    return written


def process_one(src: Path, catalog_id: str, skip_render: bool) -> dict:
    rec = {
        "id": catalog_id,
        "name": src.name,
        "path": str(src),
        "bytes": src.stat().st_size,
        "ok": False,
        "error": None,
    }
    try:
        doc = fitz.open(src)
    except Exception as e:
        rec["error"] = f"open failed: {e}"
        rec["read_status"] = "UNREADABLE"
        return rec
    try:
        pages = doc.page_count
        images = image_count(doc)
        text = extract_text(doc)
        quality = classify(text, pages)
        letters, controls, ratio = letter_ratio(text)
        stem = f"{catalog_id}_{safe_stem(src.name)}"
        (TEXT / f"{stem}.txt").write_text(text, encoding="utf-8", errors="replace")
        rendered = 0
        folder = PAGES / stem
        if not skip_render:
            rendered = render_pages(doc, folder)
        rec.update(
            {
                "ok": True,
                "pages": pages,
                "images": images,
                "text_quality": quality,
                "letters": letters,
                "controls": controls,
                "letter_ratio": round(ratio, 4),
                "text_chars": len(text),
                "text_file": str(TEXT / f"{stem}.txt"),
                "page_dir": str(folder) if not skip_render else None,
                "rendered": rendered,
                "read_status": "RENDERED" if not skip_render else "DUPLICATE_SKIP_RENDER",
            }
        )
        return rec
    except Exception as e:
        rec["error"] = str(e)
        rec["read_status"] = "UNREADABLE"
        return rec
    finally:
        doc.close()


def main() -> None:
    dup_of = {d["copy"]: d["of"] for d in INV["exact_duplicate_pairs"]}
    name_to_hash = {r["name"]: r["sha256"] for r in INV["doc2"]}
    results = []
    # doc2
    for i, meta in enumerate(INV["doc2"], 1):
        src = DOC2 / meta["name"]
        catalog_id = f"D{i:03d}"
        skip = meta["name"] in dup_of
        rec = process_one(src, catalog_id, skip_render=skip)
        rec["sha256"] = meta["sha256"]
        rec["sha256_short"] = meta["sha256_short"]
        rec["source"] = "doc2"
        rec["duplicate_of"] = dup_of.get(meta["name"])
        rec["in_old_203_name"] = any(
            meta["name"].lower() == x["name"].lower() for x in INV["doc1"]
        )
        results.append(rec)
        if i % 25 == 0 or i == 1:
            print(f"doc2 {i}/{len(INV['doc2'])} {meta['name'][:60]} pages={rec.get('pages')} q={rec.get('text_quality')}", flush=True)

    # old-folder-only
    for j, name in enumerate(INV["only_doc1"], 1):
        src = DOC1 / name
        catalog_id = f"OLD{j}"
        rec = process_one(src, catalog_id, skip_render=False)
        rec["source"] = "doc1_only"
        rec["duplicate_of"] = None
        rec["in_old_203_name"] = True
        # hash from inventory doc1
        old = next(x for x in INV["doc1"] if x["name"] == name)
        rec["sha256"] = old["sha256"]
        rec["sha256_short"] = old["sha256_short"]
        rec["bytes"] = old["bytes"]
        results.append(rec)
        print(f"old-only {name} pages={rec.get('pages')} q={rec.get('text_quality')}", flush=True)

    summary = {
        "count": len(results),
        "ok": sum(1 for r in results if r.get("ok")),
        "unreadable": [r["name"] for r in results if not r.get("ok")],
        "pages_doc2": sum(r.get("pages") or 0 for r in results if r.get("source") == "doc2"),
        "images_doc2": sum(r.get("images") or 0 for r in results if r.get("source") == "doc2"),
        "custom_font": [r["name"] for r in results if r.get("text_quality") == "CUSTOM_FONT"],
        "low_text": [r["name"] for r in results if r.get("text_quality") == "LOW_TEXT"],
        "results": results,
    }
    (ROOT / "extract.json").write_text(json.dumps(summary, indent=2), encoding="utf-8")
    print(
        f"done ok={summary['ok']} unreadable={len(summary['unreadable'])} "
        f"pages={summary['pages_doc2']} images={summary['images_doc2']} "
        f"custom={len(summary['custom_font'])} low={len(summary['low_text'])}"
    )


if __name__ == "__main__":
    main()
