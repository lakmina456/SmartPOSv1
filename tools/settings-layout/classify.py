"""Gives every captured control a kind and its colours, from its class, size and the pixels of its capture."""
import os
from capture import Pix, dist, hexc

_pix_cache = {}


def pix(folder, png):
    key = os.path.join(folder, png)
    if key not in _pix_cache:
        _pix_cache[key] = Pix(key)
    return _pix_cache[key]


def is_blueish(p):
    return p is not None and p[2] > 150 and p[2] - p[0] > 80 and p[2] - p[1] > 30


def is_greenish(p):
    return p is not None and p[1] > p[0] + 40 and p[1] > p[2] + 20


def box_kind(px, c, bg):
    """Check box / radio: look for the 13x13 mark at the left (or the right) of the control."""
    top = c.y + max(0, (c.h - 13) // 2) if c.h > 17 else c.y + 1
    if c.h == 17:
        top = c.y + 1
    best = None
    for side, x0 in (("left", c.x), ("right", c.x + c.w - 14)):
        ink = 0
        for yy in range(top, top + 13):
            for xx in range(x0, x0 + 14):
                p = px.get(xx, yy)
                if p and dist(p, bg) > 40:
                    ink += 1
        if best is None or ink > best[1]:
            best = (side, ink, x0)
    side, ink, x0 = best
    if ink < 20:
        return None, side
    # corners: a radio's corners are background, a check box's are drawn (rounded 1px only)
    corner = 0
    for (dx, dy) in ((1, 1), (12, 1), (1, 11), (12, 11)):
        p = px.get(x0 + dx, top + dy)
        if p and dist(p, bg) > 60:
            corner += 1
    return ("check" if corner >= 3 else "radio"), side


def ticked_mark(px, c, side, bg):
    x0 = c.x if side == "left" else c.x + c.w - 14
    top = c.y + 1 if c.h <= 19 else c.y + (c.h - 13) // 2
    p = px.get(x0 + 6, top + 6)
    return p is not None and is_blueish(p)


def classify(win):
    for c in win.all():
        png = win.pngs.get(c.tab) or next(iter(win.pngs.values()))
        px = pix(win.folder, png)
        par_bg = c.parent.info.get("bg") if c.parent else None
        bg = par_bg or px.mode((3, 26, win.w - 3, win.h - 3)) or (240, 240, 240)
        cls = c.cls.upper()
        k = None
        if cls == "SYSTABCONTROL32":
            k = "tabs"
        elif cls == "WINDOW.8":
            if c.parent is not None and c.parent.cls.upper() == "SYSTABCONTROL32":
                k = "page"
            elif c.text.strip():
                k = "group"
            else:
                k = "panel"
            # background of the panel itself (most common colour inside, children left out)
            kid_rects = [k2.rect for k2 in c.kids]
            inner = (c.x + 2, c.y + (14 if k == "group" else 2), c.x + c.w - 2, c.y + c.h - 2)
            c.info["bg"] = px.mode(inner, kid_rects) or bg
            c.info["fill"] = dist(c.info["bg"], bg) > 12
        elif cls == "STATIC":
            k = "label"
        elif cls in ("EDIT", "RICHEDIT20W"):
            k = "memo" if (c.h > 26 or cls == "RICHEDIT20W") else "text"
        elif cls == "COMBOBOX":
            k = "combo"
        elif cls == "SYSDATETIMEPICK32":
            k = "date"
        elif cls == "MSCTLS_UPDOWN32":
            k = "updown"
        elif cls in ("LISTBOX", "SYSTREEVIEW32"):
            k = "list"
        elif cls == "SCROLLBAR":
            k = "scroll"
        elif cls == "BUTTON":
            if c.ticked == "" and c.w <= 16 and c.h <= 16 and not c.text:
                k = "check"
                c.info["side"] = "left"
                c.info["on"] = False
                c.info["bare"] = True
            elif c.ticked == "":
                k = "help" if (c.w == 22 and c.h == 22 and not c.text) else "tile"
            elif c.h <= 19 or (c.h in (30, 31, 32, 34) and c.text.strip()):
                bk, side = box_kind(px, c, bg)
                if bk is None:
                    bk, side = ("check", "left")
                k = bk
                c.info["side"] = side
                c.info["on"] = c.ticked == "ON"
            else:
                mid = px.get(c.x + c.w // 2, c.y + 3)
                k = "green" if is_greenish(mid) else "button"
        else:
            k = "other"
        c.kind = k
        c.info["parent_bg"] = bg
        # text colour
        if k in ("label", "check", "radio", "group", "button", "green") and c.text.strip():
            if k == "group":
                r = (c.x + 4, c.y, c.x + min(c.w, 8 + 7 * len(c.text)), c.y + 14)
                b = c.info.get("bg", bg)
            elif k in ("check", "radio"):
                r = (c.x + 16, c.y, c.x + c.w, c.y + c.h) if c.info.get("side") == "left" else (c.x, c.y, c.x + c.w - 16, c.y + c.h)
                b = bg
            elif k in ("button", "green"):
                r = (c.x + 3, c.y + 3, c.x + c.w - 3, c.y + c.h - 3)
                b = px.mode(r) or bg
            else:
                r = c.rect
                b = bg
            ink, n = px.ink(r, b)
            c.info["fg"] = ink
            if k == "label" and ink is not None and is_blueish(ink) and ink[0] < 60:
                # blue text: a link when underlined (a row of ink under the text)
                c.info["blue"] = True
    return win


def color(c, key="fg"):
    return hexc(c.info.get(key))
