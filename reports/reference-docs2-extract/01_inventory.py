# Inventory referance_document2 vs referance_document vs tutorial links. Not app code.
from __future__ import annotations

import csv
import hashlib
import json
import re
from pathlib import Path

DOC2 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document2")
DOC1 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document")
LINKS = Path(r"F:\HDPOS_Files\HDPOS_Investigation\tutorials_en_hdpos_smart\logs\links.csv")
OUT = Path(__file__).resolve().parent


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def norm_name(name: str) -> str:
    s = name.lower().strip()
    if s.endswith(".pdf"):
        s = s[:-4]
    s = s.replace("&", " and ")
    s = re.sub(r"[^a-z0-9]+", " ", s)
    s = re.sub(r"\s+", " ", s).strip()
    # drop trailing duplicate marker " 1"
    s = re.sub(r"\s+1$", "", s)
    return s


def slug_from_url(url: str) -> str:
    url = url.rstrip("/")
    return url.split("/")[-1]


def main() -> None:
    doc2_files = sorted(
        [p for p in DOC2.iterdir() if p.is_file() and p.suffix.lower() == ".pdf"],
        key=lambda p: p.name.lower(),
    )
    doc1_files = sorted(
        [p for p in DOC1.iterdir() if p.is_file() and p.suffix.lower() == ".pdf"],
        key=lambda p: p.name.lower(),
    )
    print(f"doc2 pdfs: {len(doc2_files)} bytes={sum(p.stat().st_size for p in doc2_files)}")
    print(f"doc1 pdfs: {len(doc1_files)} bytes={sum(p.stat().st_size for p in doc1_files)}")

    doc2 = []
    hash_to_names: dict[str, list[str]] = {}
    for i, p in enumerate(doc2_files, 1):
        digest = sha256_file(p)
        rec = {
            "n": i,
            "name": p.name,
            "bytes": p.stat().st_size,
            "sha256": digest,
            "sha256_short": digest[:16],
        }
        doc2.append(rec)
        hash_to_names.setdefault(digest, []).append(p.name)
        if i % 50 == 0:
            print(f"  hashed doc2 {i}/{len(doc2_files)}")

    doc1 = []
    doc1_by_name = {}
    for p in doc1_files:
        digest = sha256_file(p)
        rec = {
            "name": p.name,
            "bytes": p.stat().st_size,
            "sha256": digest,
            "sha256_short": digest[:16],
        }
        doc1.append(rec)
        doc1_by_name[p.name.lower()] = rec

    unique_hashes = len(hash_to_names)
    dup_groups = {h: names for h, names in hash_to_names.items() if len(names) > 1}

    paren1 = [r for r in doc2 if "(1)" in r["name"]]
    exact_dups = []
    non_identical_paren1 = []
    for r in paren1:
        base = r["name"].replace(" (1)", "").replace("(1)", "")
        # common pattern: "file (1).pdf"
        m = re.search(r"^(.*) \(1\)\.pdf$", r["name"], re.I)
        base_name = m.group(1) + ".pdf" if m else None
        base_rec = next((x for x in doc2 if base_name and x["name"].lower() == base_name.lower()), None)
        if base_rec and base_rec["sha256"] == r["sha256"]:
            exact_dups.append({"copy": r["name"], "of": base_rec["name"], "sha256": r["sha256"]})
        else:
            non_identical_paren1.append(
                {
                    "name": r["name"],
                    "base": base_name,
                    "base_found": bool(base_rec),
                    "same_hash": bool(base_rec and base_rec["sha256"] == r["sha256"]),
                    "sha256": r["sha256"],
                }
            )

    overlap = []
    same_hash_overlap = 0
    diff_hash_overlap = []
    for r in doc2:
        old = doc1_by_name.get(r["name"].lower())
        if not old:
            continue
        same = old["sha256"] == r["sha256"]
        if same:
            same_hash_overlap += 1
        else:
            diff_hash_overlap.append(
                {
                    "name": r["name"],
                    "doc1_sha256": old["sha256"],
                    "doc2_sha256": r["sha256"],
                    "doc1_bytes": old["bytes"],
                    "doc2_bytes": r["bytes"],
                }
            )
        overlap.append({"name": r["name"], "same_hash": same})

    doc2_names_l = {r["name"].lower() for r in doc2}
    only_doc2 = [r["name"] for r in doc2 if r["name"].lower() not in doc1_by_name]
    only_doc1 = [r["name"] for r in doc1 if r["name"].lower() not in doc2_names_l]

    # tutorial links
    links = []
    with LINKS.open(encoding="utf-8-sig", newline="") as f:
        reader = csv.DictReader(f)
        for row in reader:
            links.append(row)
    unique_download = []
    seen_dl = set()
    for row in links:
        u = row.get("download_url") or ""
        if u and u not in seen_dl:
            seen_dl.add(u)
            unique_download.append(row)

    doc2_norm = {norm_name(r["name"]): r["name"] for r in doc2}
    missing_from_doc2 = []
    matched_links = 0
    for row in unique_download:
        title = (row.get("title") or "").strip()
        slug = slug_from_url(row.get("download_url") or "")
        candidates = [
            norm_name(title),
            norm_name(title.rstrip("?")),
            norm_name(slug.replace("-", " ")),
        ]
        hit = None
        for c in candidates:
            if c in doc2_norm:
                hit = doc2_norm[c]
                break
        if hit:
            matched_links += 1
        else:
            missing_from_doc2.append(
                {
                    "title": title,
                    "download_url": row.get("download_url"),
                    "slug": slug,
                    "norm": candidates[0],
                }
            )

    # also try unmatched against slug without punctuation
    still_missing = []
    for miss in missing_from_doc2:
        found = False
        slug_norm = norm_name(miss["slug"].replace("-", " "))
        for dn, original in doc2_norm.items():
            if slug_norm == dn or miss["norm"] == dn:
                found = True
                break
            # loose: one contains the other if long enough
            if len(miss["norm"]) > 20 and (miss["norm"] in dn or dn in miss["norm"]):
                found = True
                miss["loose_match"] = original
                break
        if found and not miss.get("loose_match"):
            matched_links += 1
        elif found and miss.get("loose_match"):
            # keep as possible match but report
            still_missing.append(miss)
        else:
            still_missing.append(miss)

    report = {
        "doc2_count": len(doc2),
        "doc2_bytes": sum(r["bytes"] for r in doc2),
        "doc2_unique_sha256": unique_hashes,
        "duplicate_hash_groups": len(dup_groups),
        "duplicate_groups": {h: names for h, names in dup_groups.items()},
        "paren1_count": len(paren1),
        "exact_duplicate_pairs": exact_dups,
        "non_identical_paren1": non_identical_paren1,
        "doc1_count": len(doc1),
        "overlap_filenames": len(overlap),
        "overlap_same_hash": same_hash_overlap,
        "overlap_diff_hash": diff_hash_overlap,
        "only_doc2_count": len(only_doc2),
        "only_doc1": only_doc1,
        "tutorial_card_rows": len(links),
        "tutorial_unique_download_urls": len(unique_download),
        "tutorial_matched_to_doc2": matched_links,
        "missing_from_doc2": still_missing,
        "doc2": doc2,
        "doc1": doc1,
    }
    (OUT / "inventory.json").write_text(json.dumps(report, indent=2), encoding="utf-8")

    lines = []
    lines.append("# referance_document2 inventory")
    lines.append("")
    lines.append(f"- doc2 PDFs: {len(doc2)}")
    lines.append(f"- doc2 bytes: {sum(r['bytes'] for r in doc2)}")
    lines.append(f"- unique SHA-256: {unique_hashes}")
    lines.append(f"- duplicate hash groups: {len(dup_groups)}")
    lines.append(f"- filenames containing (1): {len(paren1)}")
    lines.append(f"- exact (1) byte-identical pairs: {len(exact_dups)}")
    lines.append(f"- (1) files that are NOT byte-identical: {len(non_identical_paren1)}")
    lines.append(f"- doc1 PDFs: {len(doc1)}")
    lines.append(f"- overlapping filenames: {len(overlap)}")
    lines.append(f"- overlap same hash: {same_hash_overlap}")
    lines.append(f"- overlap different hash: {len(diff_hash_overlap)}")
    lines.append(f"- only in doc2: {len(only_doc2)}")
    lines.append(f"- only in doc1: {only_doc1}")
    lines.append(f"- tutorial unique download URLs: {len(unique_download)}")
    lines.append(f"- tutorials not clearly in doc2: {len(still_missing)}")
    lines.append("")
    lines.append("## Exact duplicate pairs")
    for d in exact_dups:
        lines.append(f"- `{d['copy']}` DUPLICATE_OF `{d['of']}`")
    lines.append("")
    lines.append("## (1) files that must be read")
    for d in non_identical_paren1:
        lines.append(f"- `{d['name']}` base=`{d['base']}` found={d['base_found']} same_hash={d['same_hash']}")
    lines.append("")
    lines.append("## Overlap with different bytes")
    for d in diff_hash_overlap:
        lines.append(f"- `{d['name']}` doc1={d['doc1_sha256'][:16]} doc2={d['doc2_sha256'][:16]}")
    lines.append("")
    lines.append("## Only in old folder")
    for n in only_doc1:
        lines.append(f"- `{n}`")
    lines.append("")
    lines.append("## Tutorials missing from doc2 (title/slug match)")
    for m in still_missing:
        extra = f" loose=`{m['loose_match']}`" if m.get("loose_match") else ""
        lines.append(f"- {m['title']} | {m['download_url']}{extra}")
    (OUT / "inventory.md").write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("wrote inventory.json and inventory.md")
    print(f"unique hashes {unique_hashes} exact dups {len(exact_dups)} paren1 non-id {len(non_identical_paren1)}")
    print(f"overlap {len(overlap)} same {same_hash_overlap} diff {len(diff_hash_overlap)}")
    print(f"only doc2 {len(only_doc2)} only doc1 {only_doc1}")
    print(f"missing tutorials {len(still_missing)}")


if __name__ == "__main__":
    main()
