# Build 2x2 contact sheets so every page can be viewed. Not app code.
from __future__ import annotations

from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent
PAGES = ROOT / "pages"
OUT = ROOT / "contacts"
OUT.mkdir(parents=True, exist_ok=True)

CELL_W = 700
CELL_H = 900
COLS = 2
ROWS = 2


def fit(im: Image.Image, w: int, h: int) -> Image.Image:
    im = im.convert("RGB")
    scale = min(w / im.width, h / im.height)
    nw, nh = max(1, int(im.width * scale)), max(1, int(im.height * scale))
    return im.resize((nw, nh), Image.Resampling.LANCZOS)


def main() -> None:
    folders = sorted([p for p in PAGES.iterdir() if p.is_dir()], key=lambda p: p.name.lower())
    made = 0
    for folder in folders:
        dest_dir = OUT / folder.name
        dest_dir.mkdir(parents=True, exist_ok=True)
        pages = sorted(folder.glob("p*.jpg"))
        if not pages:
            print("NO PAGES", folder.name)
            continue
        for i in range(0, len(pages), COLS * ROWS):
            chunk = pages[i : i + COLS * ROWS]
            sheet_path = dest_dir / f"c{i // (COLS * ROWS) + 1:02d}.jpg"
            if sheet_path.exists() and sheet_path.stat().st_size > 1000:
                made += 1
                continue
            canvas = Image.new("RGB", (COLS * CELL_W, ROWS * CELL_H), (240, 240, 240))
            draw = ImageDraw.Draw(canvas)
            for j, page in enumerate(chunk):
                r, c = divmod(j, COLS)
                im = fit(Image.open(page), CELL_W - 8, CELL_H - 28)
                x = c * CELL_W + (CELL_W - im.width) // 2
                y = r * CELL_H + 22
                canvas.paste(im, (x, y))
                draw.text((c * CELL_W + 6, r * CELL_H + 4), page.stem, fill=(0, 0, 0))
            canvas.save(sheet_path, quality=70)
            made += 1
        if made and made % 50 == 0:
            print("sheets", made, flush=True)
    print("done sheets", made, "folders", len(folders))


if __name__ == "__main__":
    main()
