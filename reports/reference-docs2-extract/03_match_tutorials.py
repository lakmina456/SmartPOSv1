# Fast token-overlap match of tutorial titles to doc2 PDF names. Not app code.
from __future__ import annotations

import csv
import json
import re
from pathlib import Path
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parent
INV = json.loads((ROOT / "inventory.json").read_text(encoding="utf-8"))
LINKS = Path(r"F:\HDPOS_Files\HDPOS_Investigation\tutorials_en_hdpos_smart\logs\links.csv")

STOP = {
    "how", "to", "the", "a", "an", "in", "of", "for", "and", "or", "my",
    "your", "i", "do", "can", "with", "from", "on", "is", "what", "using",
    "smart", "lite", "pdf", "hdpos", "hdpossmart", "hdrestaurant",
}


def tokens(s: str) -> set[str]:
    s = unquote(s).lower().replace(".pdf", " ")
    s = re.sub(r"hdpos\s*smart|hdpossmart|hdrestaurant|hdpos", " ", s)
    s = re.sub(r"[^a-z0-9]+", " ", s)
    return {t for t in s.split() if t and t not in STOP and t != "1"}


def jaccard(a: set[str], b: set[str]) -> float:
    if not a or not b:
        return 0.0
    return len(a & b) / len(a | b)


def main() -> None:
    pdfs = [r["name"] for r in INV["doc2"]]
    extra = INV["only_doc1"]
    all_pdfs = pdfs + extra
    pdf_tok = [(name, tokens(name)) for name in all_pdfs]

    links = []
    seen = set()
    with LINKS.open(encoding="utf-8-sig", newline="") as f:
        for row in csv.DictReader(f):
            u = row.get("download_url") or ""
            if not u or u in seen:
                continue
            seen.add(u)
            links.append(row)

    matches = []
    missing = []
    used = set()
    for row in links:
        title = row.get("title") or ""
        slug = unquote((row.get("download_url") or "").rstrip("/").split("/")[-1]).replace("-", " ")
        ttok = tokens(title) | tokens(slug)
        best = None
        best_s = 0.0
        for name, ntok in pdf_tok:
            s = jaccard(ttok, ntok)
            # bonus if all distinctive title tokens appear in the pdf name
            if ttok and ttok <= ntok:
                s = max(s, 0.9)
            if s > best_s:
                best_s = s
                best = name
        rec = {
            "title": title,
            "download_url": row.get("download_url"),
            "best_pdf": best,
            "score": round(best_s, 4),
        }
        if best_s >= 0.45:
            matches.append(rec)
            used.add(best)
        else:
            missing.append(rec)

    unused_pdfs = [n for n in pdfs if n not in used and "(1)" not in n]
    out = {
        "unique_urls": len(links),
        "matched": len(matches),
        "missing_from_doc2": missing,
        "doc2_pdfs_unmatched_non_dup": unused_pdfs,
        "matches": matches,
    }
    (ROOT / "tutorial_match.json").write_text(json.dumps(out, indent=2), encoding="utf-8")
    lines = [
        "# Tutorial match",
        f"- unique URLs: {len(links)}",
        f"- matched: {len(matches)}",
        f"- unmatched tutorials: {len(missing)}",
        f"- unmatched doc2 PDFs (non (1)): {len(unused_pdfs)}",
        "",
        "## Unmatched tutorials",
    ]
    for m in missing:
        lines.append(f"- {m['title']} | best=`{m['best_pdf']}` score={m['score']}")
    lines.append("")
    lines.append("## Unmatched doc2 PDFs")
    for n in unused_pdfs:
        lines.append(f"- `{n}`")
    (ROOT / "tutorial_match.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"matched {len(matches)} / {len(links)}; missing {len(missing)}; unused pdfs {len(unused_pdfs)}")


if __name__ == "__main__":
    main()
