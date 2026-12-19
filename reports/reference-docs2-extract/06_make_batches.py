# Split unique PDFs into visual-read batches. Not app code.
from __future__ import annotations

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parent
d = json.loads((ROOT / "extract.json").read_text(encoding="utf-8"))
items = [r for r in d["results"] if not r.get("duplicate_of")]
print("unique to read", len(items), "pages", sum(r.get("pages") or 0 for r in items))
N = 12
batches = [[] for _ in range(N)]
loads = [0] * N
for r in sorted(items, key=lambda x: -(x.get("pages") or 0)):
    i = min(range(N), key=lambda k: loads[k])
    batches[i].append(r)
    loads[i] += r.get("pages") or 0
out = ROOT / "batches"
out.mkdir(exist_ok=True)
for i, b in enumerate(batches, 1):
    lines = []
    for r in sorted(b, key=lambda x: x["id"]):
        page_dir = r.get("page_dir") or ""
        text_file = r.get("text_file") or ""
        lines.append(
            "|".join(
                [
                    r["id"],
                    str(r.get("pages") or 0),
                    r.get("text_quality") or "",
                    r["name"],
                    page_dir,
                    text_file,
                ]
            )
        )
    (out / f"batch_{i:02d}.txt").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print(f"batch {i:02d} pdfs={len(b)} pages={loads[i-1]}")
