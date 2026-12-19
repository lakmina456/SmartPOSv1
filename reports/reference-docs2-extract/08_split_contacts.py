"""Split unique PDF contact-sheet folders into small visual-read batches."""
from pathlib import Path
import json

root = Path(__file__).resolve().parent
contacts = root / "contacts"
out = root / "contact_batches"
out.mkdir(exist_ok=True)

folders = sorted(p.name for p in contacts.iterdir() if p.is_dir())
# Keep parent-read manuals out of agent batches; parent covers them.
manuals = {
    "D001_Accounting Basics HDPOS smart",
    "D021_customer management HDPOS smart",
    "D033_Getting Started with HDPOS smart(Super Market)",
    "D034_HDPOS App Tutorial",
    "D035_HDPOS smart For Gaments",
    "D437_How to get started with HDPOS smart",
    "D677_Mastering HDPOSsmart",
}
work = [f for f in folders if f not in manuals]
size = 28
n = 0
manifest = []
for i in range(0, len(work), size):
    n += 1
    chunk = work[i:i + size]
    path = out / f"cbatch_{n:02d}.txt"
    lines = []
    for name in chunk:
        sheets = sorted((contacts / name).glob("c*.jpg"))
        lines.append(f"{name}|{len(sheets)}|{sheets[0].parent if sheets else ''}")
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")
    manifest.append({"batch": n, "pdfs": len(chunk), "file": str(path)})

(out / "manifest.json").write_text(json.dumps({
    "contact_folders": len(folders),
    "manual_folders_parent": sorted(manuals),
    "agent_pdfs": len(work),
    "batches": manifest,
}, indent=2), encoding="utf-8")
print("folders", len(folders), "agent", len(work), "batches", n)
