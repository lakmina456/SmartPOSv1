"""Reads the 19_Settings_Deep capture (controls.json / CHILD_DIALOGS.md tables + PNGs) into control trees.

Shared by settings_gen.py. Coordinates stay as captured: window-relative, frame included (PNG pixels).
"""
import json, os, re
from collections import Counter
from PIL import Image


class Ctl:
    def __init__(self, cls, text, x, y, w, h, enabled, ticked, hwnd=None, parent=None):
        self.cls, self.text, self.x, self.y, self.w, self.h = cls, text, x, y, w, h
        self.enabled, self.ticked, self.hwnd, self.parent_hwnd = enabled, ticked, hwnd, parent
        self.kids, self.parent = [], None
        self.kind = None          # filled by classify
        self.tab = None           # capture tab name the control was seen on first
        self.info = {}

    @property
    def rect(self):
        return (self.x, self.y, self.x + self.w, self.y + self.h)

    def contains(self, o):
        return self.x <= o.x and self.y <= o.y and o.x + o.w <= self.x + self.w and o.y + o.h <= self.y + self.h

    def walk(self):
        yield self
        for k in self.kids:
            yield from k.walk()

    def __repr__(self):
        return f"{self.cls}:{self.kind} '{self.text[:30]}' {self.x},{self.y} {self.w}x{self.h}"


class Window:
    """One captured window: title, size, screen position, root controls, one PNG per tab."""
    def __init__(self, folder, title, w, h, sx, sy):
        self.folder, self.title, self.w, self.h, self.sx, self.sy = folder, title, w, h, sx, sy
        self.roots, self.pngs, self.tabs = [], {}, []
        self.deps = []

    def all(self):
        for r in self.roots:
            yield from r.walk()


def _tree_by_parent(ctls):
    by = {c.hwnd: c for c in ctls}
    roots = []
    for c in ctls:
        p = by.get(c.parent_hwnd)
        if p is None or p is c:
            roots.append(c)
        else:
            c.parent = p
            p.kids.append(c)
    return roots


def _tree_by_containment(ctls):
    # parent = smallest Window.8 / tab control that contains the control (WinForms nesting)
    ctls = list(ctls)
    roots = []
    for c in ctls:
        best = None
        for p in ctls:
            if p is c or p.cls not in ("Window.8", "SysTabControl32"):
                continue
            if p.contains(c) and (p.w * p.h > c.w * c.h or (p.w * p.h == c.w * c.h and ctls.index(p) < ctls.index(c))):
                if best is None or p.w * p.h < best.w * best.h or (p.w * p.h == best.w * best.h and ctls.index(p) > ctls.index(best)):
                    best = p
        if best is None:
            roots.append(c)
        else:
            c.parent = best
            best.kids.append(c)
    # break accidental cycles of equal rects
    return roots


def _sort(nodes):
    nodes.sort(key=lambda c: (c.y, c.x))
    for n in nodes:
        _sort(n.kids)


def load_main(folder):
    notes = open(os.path.join(folder, "NOTES.md"), encoding="utf-8").read()
    title = re.search(r"Window title: \*\*(.*?)\*\*", notes).group(1)
    m = re.search(r"Window size \(incl\. frame\): (\d+) x (\d+), screen position (-?\d+),(-?\d+)", notes)
    w, h, sx, sy = map(int, m.groups())
    win = Window(folder, title, w, h, sx, sy)
    data = json.load(open(os.path.join(folder, "controls.json"), encoding="utf-8-sig"))
    if isinstance(data, dict):
        data = [data]
    seen = {}
    for tab in data:
        win.tabs.append(tab["Tab"])
        win.pngs[tab["Tab"]] = tab["Png"]
        for c in tab["Controls"]:
            if c["Hwnd"] in seen:
                continue
            ctl = Ctl(c["Class"], c["Text"], c["X"], c["Y"], c["W"], c["H"], c["Enabled"], c["Ticked"], c["Hwnd"], c["Parent"])
            ctl.tab = tab["Tab"]
            seen[c["Hwnd"]] = ctl
    win.roots = _tree_by_parent(list(seen.values()))
    _sort(win.roots)
    dp = os.path.join(folder, "dependencies.json")
    if os.path.exists(dp) and os.path.getsize(dp) > 0:
        d = json.load(open(dp, encoding="utf-8-sig"))
        win.deps = d if isinstance(d, list) else [d]
    return win


def load_children(folder):
    """CHILD_DIALOGS.md -> list of (button caption, Window). Children have no Parent ids, so nesting is by containment."""
    path = os.path.join(folder, "CHILD_DIALOGS.md")
    if not os.path.exists(path):
        return []
    text = open(path, encoding="utf-8").read()
    out = []
    for block in re.split(r"\n## ", text)[1:]:
        head = block.split("\n", 1)[0]
        m = re.match(r"(.*?)\s+->\s+window \*\*(.*?)\*\*", head)
        caption, title = (m.group(1), m.group(2)) if m else (head.strip(), "")
        sm = re.search(r"Size (\d+) x (\d+)", block)
        png = re.search(r"!\[.*?\]\((.*?)\)", block)
        if not sm or not png:
            continue
        win = Window(folder, title, int(sm.group(1)), int(sm.group(2)), 0, 0)
        win.pngs[""] = png.group(1)
        win.tabs = [""]
        ctls = []
        for line in block.split("\n"):
            cells = [c.strip() for c in line.strip().strip("|").split("|")]
            if len(cells) == 9 and cells[0].isdigit():
                _, cls, txt, x, y, w, h, en, tick = cells
                ctl = Ctl(cls, txt, int(x), int(y), int(w), int(h), en == "True", tick)
                ctl.tab = ""
                ctls.append(ctl)
        win.roots = _tree_by_containment(ctls)
        _sort(win.roots)
        out.append((caption, win))
    return out


# ------------------------------------------------------------------ pixels

class Pix:
    def __init__(self, path):
        self.im = Image.open(path).convert("RGB")
        self.W, self.H = self.im.size
        self.px = self.im.load()

    def get(self, x, y):
        if 0 <= x < self.W and 0 <= y < self.H:
            return self.px[x, y]
        return None

    def mode(self, rect, exclude=()):
        x0, y0, x1, y1 = rect
        cnt = Counter()
        for y in range(max(0, y0), min(self.H, y1)):
            for x in range(max(0, x0), min(self.W, x1)):
                if any(a <= x < c and b <= y < d for (a, b, c, d) in exclude):
                    continue
                cnt[self.px[x, y]] += 1
        return cnt.most_common(1)[0][0] if cnt else None

    def ink(self, rect, bg, min_dist=90):
        """The text colour: the strongest quarter of the pixels far from the background (ClearType fringes left out)."""
        x0, y0, x1, y1 = rect
        pts = []
        for y in range(max(0, y0), min(self.H, y1)):
            for x in range(max(0, x0), min(self.W, x1)):
                p = self.px[x, y]
                d = dist(p, bg)
                if d >= min_dist:
                    pts.append((d, p))
        if len(pts) < 4:
            return None, 0
        pts.sort(key=lambda t: -t[0])
        top = [p for _, p in pts[:max(3, len(pts) // 16)]]
        med = tuple(sorted(c[i] for c in top)[len(top) // 2] for i in range(3))
        return med, len(pts)


def dist(a, b):
    return abs(a[0] - b[0]) + abs(a[1] - b[1]) + abs(a[2] - b[2])


def hexc(p):
    return "#%02X%02X%02X" % p if p else ""
