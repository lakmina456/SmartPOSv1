"""Draws the billing-screen toolbar tiles, dialog tool bar tiles, gear button, round logo and the
Pictorial Billing product pictures (written to ../Products).

Original artwork in the style of classic retail POS tool strips: a coloured, slightly glossy rounded
tile with a full-colour pictogram. Run with: python -I make_icons.py  (writes PNGs next to this file).
"""
import math
import os

from PIL import Image, ImageDraw, ImageFilter, ImageFont

OUT = os.path.dirname(os.path.abspath(__file__))
SS = 4            # supersampling factor
S = 128 * SS      # working canvas size
FONT_BOLD = "C:/Windows/Fonts/arialbd.ttf"


def rgb(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


def shade(c, f):
    return tuple(max(0, min(255, int(v * f))) for v in c[:3]) + (c[3],)


def P(x, y):
    """Unit coordinates (0..1) to canvas pixels."""
    return (x * S, y * S)


def tile(color):
    """Rounded tile: flat fill, lighter top gloss, darker rim."""
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = rgb(color)
    m, r = S * 0.03, S * 0.17
    d.rounded_rectangle((m, m, S - m, S - m), radius=r, fill=shade(c, 0.78))
    d.rounded_rectangle((m + S * 0.025, m + S * 0.02, S - m - S * 0.025, S - m - S * 0.035), radius=r * 0.85, fill=c)
    gloss = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    g = ImageDraw.Draw(gloss)
    g.rounded_rectangle((m + S * 0.04, m + S * 0.035, S - m - S * 0.04, S * 0.5), radius=r * 0.75,
                        fill=(255, 255, 255, 70))
    gloss = gloss.filter(ImageFilter.GaussianBlur(S * 0.02))
    return Image.alpha_composite(im, gloss)


def finish(im, name, size=128):
    im.resize((size, size), Image.LANCZOS).save(os.path.join(OUT, name))


def arrow_arc(d, cx, cy, r, start, end, width, color, head=True):
    """Arc from start to end degrees (clockwise, PIL convention) with an arrowhead at the end."""
    box = (cx - r, cy - r, cx + r, cy + r)
    d.arc(box, start, end, fill=color, width=int(width))
    if head:
        a = math.radians(end)
        tip = (cx + r * math.cos(a), cy + r * math.sin(a))
        tang = (-math.sin(a), math.cos(a))          # clockwise tangent
        norm = (math.cos(a), math.sin(a))
        L, W = width * 1.9, width * 1.5
        p1 = (tip[0] + tang[0] * L, tip[1] + tang[1] * L)
        p2 = (tip[0] + norm[0] * W, tip[1] + norm[1] * W)
        p3 = (tip[0] - norm[0] * W, tip[1] - norm[1] * W)
        d.polygon([p1, p2, p3], fill=color)


def straight_arrow(d, x0, y0, x1, y1, width, color):
    ang = math.atan2(y1 - y0, x1 - x0)
    L = width * 1.8
    bx, by = x1 - math.cos(ang) * L, y1 - math.sin(ang) * L
    d.line((x0, y0, bx, by), fill=color, width=int(width))
    nx, ny = -math.sin(ang) * width * 1.4, math.cos(ang) * width * 1.4
    d.polygon([(x1, y1), (bx + nx, by + ny), (bx - nx, by - ny)], fill=color)


def register(d, ox=0.0, oy=0.0, scale=1.0):
    """Cash register: light body, display window with four coloured keys, dark drawer."""
    def q(x, y):
        return P(0.5 + (x - 0.5) * scale + ox, 0.5 + (y - 0.5) * scale + oy)
    edge = rgb("#5A5A5A")
    d.rectangle((*q(0.30, 0.14), *q(0.70, 0.24)), fill=rgb("#E8E8E8"), outline=edge, width=SS * 2)
    d.rectangle((*q(0.22, 0.22), *q(0.78, 0.66)), fill=rgb("#F4F4F4"), outline=edge, width=SS * 2)
    keys = ["#E8412C", "#43A73C", "#2D7FD8", "#F5A11C"]
    for i, k in enumerate(keys):
        col, row = i % 2, i // 2
        x0, y0 = 0.33 + col * 0.18, 0.29 + row * 0.16
        d.rectangle((*q(x0, y0), *q(x0 + 0.15, y0 + 0.13)), fill=rgb(k))
    d.rectangle((*q(0.16, 0.66), *q(0.84, 0.80)), fill=rgb("#D9D9D9"), outline=edge, width=SS * 2)
    d.rectangle((*q(0.40, 0.70), *q(0.60, 0.74)), fill=edge)


def coins(d, cx, cy, n=4):
    gold, light, rim, dark = rgb("#F1C232"), rgb("#FBE38A"), rgb("#C8961A"), rgb("#8A6408")
    w, h, step = 0.25 * S, 0.15 * S, 0.06 * S
    for i in range(n):
        x = cx + (0.02 * S if i % 2 else -0.02 * S)   # slightly uneven stack
        y = cy - i * step
        d.ellipse((x - w, y - h / 2 + step, x + w, y + h / 2 + step), fill=dark)
        d.rectangle((x - w, y, x + w, y + step), fill=rim)
        d.ellipse((x - w, y - h / 2, x + w, y + h / 2), fill=gold, outline=dark, width=SS * 2)
        d.ellipse((x - w * 0.6, y - h * 0.3, x + w * 0.6, y + h * 0.3), outline=light, width=SS * 3)


def icon_sync():
    im = tile("#F4E8AE"); d = ImageDraw.Draw(im)
    blk = rgb("#111111")
    arrow_arc(d, S * 0.5, S * 0.5, S * 0.27, 200, 340, S * 0.085, blk)
    arrow_arc(d, S * 0.5, S * 0.5, S * 0.27, 20, 160, S * 0.085, blk)
    return im


def icon_register(bg, arrow=None):
    im = tile(bg); d = ImageDraw.Draw(im)
    register(d, scale=0.92)
    red = rgb("#E2231A")
    if arrow == "back":
        arrow_arc(d, S * 0.36, S * 0.70, S * 0.15, 330, 150, S * 0.07, red)
    elif arrow == "out":
        straight_arrow(d, S * 0.46, S * 0.72, S * 0.92, S * 0.72, S * 0.09, red)
    return im


def icon_invoice():
    im = tile("#EE7D2F"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.20, 0.17), *P(0.72, 0.84)), fill=rgb("#FFFFFF"), outline=rgb("#6A6A6A"), width=SS * 2)
    d.rectangle((*P(0.27, 0.26), *P(0.48, 0.36)), fill=rgb("#222222"))
    d.rectangle((*P(0.27, 0.42), *P(0.65, 0.47)), fill=rgb("#E2231A"))
    for y in (0.54, 0.63, 0.72):
        d.rectangle((*P(0.27, y), *P(0.58, y + 0.04)), fill=rgb("#555555"))
    # pencil
    d.line((*P(0.56, 0.80), *P(0.88, 0.40)), fill=rgb("#2D7FD8"), width=int(S * 0.10))
    d.polygon([P(0.50, 0.88), P(0.52, 0.77), P(0.60, 0.83)], fill=rgb("#333333"))
    return im


def icon_sales_return():
    im = tile("#A2EADC"); d = ImageDraw.Draw(im)
    g, w = rgb("#3B3B3B"), int(S * 0.055)
    d.line((*P(0.14, 0.30), *P(0.26, 0.30), *P(0.36, 0.66), *P(0.78, 0.66)), fill=g, width=w, joint="curve")
    d.polygon([P(0.29, 0.38), P(0.86, 0.38), P(0.79, 0.58), P(0.34, 0.58)], outline=g, fill=rgb("#FFFFFF"), width=w)
    for x in (0.45, 0.58, 0.71):
        d.line((*P(x, 0.40), *P(x - 0.02, 0.56)), fill=g, width=int(S * 0.025))
    for x in (0.42, 0.72):
        d.ellipse((*P(x - 0.06, 0.72), *P(x + 0.06, 0.84)), fill=g)
    d.ellipse((*P(0.10, 0.10), *P(0.36, 0.36)), fill=rgb("#E2231A"), outline=rgb("#FFFFFF"), width=SS * 3)
    d.rectangle((*P(0.15, 0.21), *P(0.31, 0.25)), fill=rgb("#FFFFFF"))
    return im


def icon_receive_payment():
    im = tile("#AAF2E6"); d = ImageDraw.Draw(im)
    coins(d, S * 0.5, S * 0.68, n=4)
    straight_arrow(d, S * 0.5, S * 0.10, S * 0.5, S * 0.50, S * 0.09, rgb("#E2231A"))
    return im


def icon_change_price():
    im = tile("#5DA9E9"); d = ImageDraw.Draw(im)
    coins(d, S * 0.46, S * 0.56, n=4)
    arrow_arc(d, S * 0.58, S * 0.62, S * 0.22, 20, 150, S * 0.075, rgb("#E2231A"))
    return im


def icon_location():
    im = tile("#FF7D31"); d = ImageDraw.Draw(im)
    blk = rgb("#1A1A1A")
    d.polygon([P(0.14, 0.52), P(0.50, 0.16), P(0.86, 0.52)], fill=blk)
    d.rectangle((*P(0.66, 0.18), *P(0.76, 0.40)), fill=blk)
    d.rectangle((*P(0.24, 0.50), *P(0.76, 0.86)), fill=blk)
    arrow_arc(d, S * 0.48, S * 0.66, S * 0.15, 200, 20, S * 0.07, rgb("#FFFFFF"))
    return im


def icon_purchase_price():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.20, 0.16), *P(0.80, 0.86)), fill=rgb("#FFFFFF"), outline=rgb("#4A4A4A"), width=SS * 3)
    for y in (0.30, 0.52, 0.72):
        d.line((*P(0.27, y), *P(0.33, y + 0.06), *P(0.43, y - 0.06)), fill=rgb("#111111"), width=int(S * 0.04))
        d.rectangle((*P(0.50, y - 0.02), *P(0.72, y + 0.04)), fill=rgb("#333333"))
    return im


def icon_spot():
    im = tile("#797979"); d = ImageDraw.Draw(im)
    pts = []
    for i in range(36):
        a = math.radians(i * 10)
        r = 0.36 if i % 2 == 0 else 0.31
        pts.append(P(0.5 + r * math.cos(a), 0.5 + r * math.sin(a)))
    d.polygon(pts, fill=rgb("#F5C518"), outline=rgb("#B8860B"))
    font = ImageFont.truetype(FONT_BOLD, int(S * 0.2))
    txt = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    ImageDraw.Draw(txt).text((S * 0.5, S * 0.5), "Spot", font=font, fill=rgb("#6B4A00"), anchor="mm")
    return Image.alpha_composite(im, txt.rotate(18, resample=Image.BICUBIC))


def icon_cancel_spot():
    im = tile("#BABABA"); d = ImageDraw.Draw(im)
    d.ellipse((*P(0.18, 0.18), *P(0.82, 0.82)), fill=rgb("#D4D4D4"), outline=rgb("#9A9A9A"), width=SS * 3)
    w = int(S * 0.09)
    d.line((*P(0.36, 0.36), *P(0.64, 0.64)), fill=rgb("#FFFFFF"), width=w)
    d.line((*P(0.64, 0.36), *P(0.36, 0.64)), fill=rgb("#FFFFFF"), width=w)
    return im


def icon_pictorial():
    im = tile("#FDC50C"); d = ImageDraw.Draw(im)
    for (x, y, c) in ((0.20, 0.20, "#D7262E"), (0.52, 0.20, "#2D7FD8"), (0.20, 0.52, "#36A84A"), (0.52, 0.52, "#D7262E")):
        d.rectangle((*P(x, y), *P(x + 0.28, y + 0.28)), fill=rgb(c))
    return im


def icon_user():
    im = tile("#C8E102"); d = ImageDraw.Draw(im)
    d.pieslice((*P(0.20, 0.50), *P(0.80, 1.06)), 180, 360, fill=rgb("#1E78D2"))
    d.ellipse((*P(0.33, 0.16), *P(0.67, 0.52)), fill=rgb("#F1C9A5"), outline=rgb("#8A6A50"), width=SS * 2)
    d.chord((*P(0.33, 0.14), *P(0.67, 0.44)), 180, 360, fill=rgb("#555555"))
    return im


def icon_gear():
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle((0, 0, S - 1, S - 1), fill=rgb("#A8D21A"), outline=rgb("#5E7A12"), width=SS * 4)
    g = rgb("#3D6B08")
    pts = []
    for i in range(48):
        a = math.radians(i * 7.5)
        r = 0.38 if (i // 3) % 2 == 0 else 0.29
        pts.append(P(0.5 + r * math.cos(a), 0.5 + r * math.sin(a)))
    d.polygon(pts, fill=g)
    d.ellipse((*P(0.38, 0.38), *P(0.62, 0.62)), fill=rgb("#A8D21A"))
    return im


def logo_round():
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for i, c in enumerate(("#5E5E5E", "#C9C9C9", "#8A8A8A")):
        m = S * (0.02 + i * 0.025)
        d.ellipse((m, m, S - m, S - m), fill=rgb(c))
    m = S * 0.10
    d.ellipse((m, m, S - m, S - m), fill=rgb("#B11F24"))
    d.ellipse((m + S * 0.04, m + S * 0.04, S - m - S * 0.04, S - m - S * 0.10), fill=rgb("#C4363A"))
    w, wh = int(S * 0.035), rgb("#FFFFFF")
    d.line((*P(0.24, 0.32), *P(0.33, 0.32), *P(0.40, 0.62), *P(0.72, 0.62)), fill=wh, width=w, joint="curve")
    basket = [P(0.35, 0.38), P(0.78, 0.38), P(0.72, 0.56), P(0.39, 0.56)]
    d.polygon(basket, outline=wh, width=w)
    for x in (0.46, 0.56, 0.66):
        d.line((*P(x, 0.38), *P(x - 0.015, 0.56)), fill=wh, width=int(w * 0.6))
    d.line((*P(0.37, 0.47), *P(0.75, 0.47)), fill=wh, width=int(w * 0.6))
    for x in (0.45, 0.67):
        d.ellipse((*P(x - 0.045, 0.66), *P(x + 0.045, 0.75)), fill=wh)
    return im


# ---------------------------------------------------------------------------------------------
# Small glyph tiles: dialog tool bars and the Manage Tool Strip catalogue. Same glossy tile, with a
# pictogram from the Windows "Segoe MDL2 Assets" symbol font drawn in a dark or white ink.
# ---------------------------------------------------------------------------------------------
GLYPH_FONT = "C:/Windows/Fonts/segmdl2.ttf"


def glyph_tile(bg, glyph, ink="#1A1A1A", scale=0.56, badge=None):
    im = tile(bg)
    # Dense glyphs (keyboard, calculator, calendar) fill in when stroked, so they get a thinner pen.
    pen = SS if glyph in (0xE765, 0xE8EF, 0xE787, 0xE80A) else SS * 3
    layer = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    font = ImageFont.truetype(GLYPH_FONT, int(S * scale))
    ImageDraw.Draw(layer).text((S * 0.5, S * 0.52), chr(glyph), font=font, fill=rgb(ink), anchor="mm",
                               stroke_width=pen, stroke_fill=rgb(ink))
    im = Image.alpha_composite(im, layer)
    if badge:  # small coloured disc with a white mark, bottom-right
        d = ImageDraw.Draw(im)
        colour, mark = badge
        d.ellipse((*P(0.56, 0.56), *P(0.90, 0.90)), fill=rgb(colour), outline=rgb("#FFFFFF"), width=SS * 3)
        f2 = ImageFont.truetype(GLYPH_FONT, int(S * 0.20))
        d.text((S * 0.73, S * 0.74), chr(mark), font=f2, fill=rgb("#FFFFFF"), anchor="mm")
    return im


def percent_tile(bg, mark):
    """Composite Sales Return tool bar: a big % with a red pencil (item discount) or a return arrow."""
    im = tile(bg); d = ImageDraw.Draw(im)
    font = ImageFont.truetype(FONT_BOLD, int(S * 0.52))
    d.text((S * 0.44, S * 0.50), "%", font=font, fill=rgb("#1A1A1A"), anchor="mm")
    red = rgb("#E2231A")
    if mark == "pencil":
        d.line((*P(0.50, 0.86), *P(0.88, 0.36)), fill=red, width=int(S * 0.09))
        d.polygon([P(0.44, 0.92), P(0.46, 0.80), P(0.55, 0.87)], fill=rgb("#333333"))
    else:
        arrow_arc(d, S * 0.62, S * 0.66, S * 0.17, 300, 140, S * 0.07, red)
    return im


def pictorial_tool(kind):
    """Pictorial Billing tool bar tiles (left: filter, category, sub-category)."""
    if kind == "filter":
        im = tile("#8FD3C8"); d = ImageDraw.Draw(im)
        d.polygon([P(0.18, 0.22), P(0.82, 0.22), P(0.56, 0.52), P(0.56, 0.82), P(0.44, 0.74), P(0.44, 0.52)],
                  fill=rgb("#FFFFFF"), outline=rgb("#2F6F66"), width=SS * 4)
        return im
    if kind == "category":
        im = tile("#F7A823"); d = ImageDraw.Draw(im)
        e = rgb("#1A1A1A")
        for (x, y, c) in ((0.38, 0.14, "#E2231A"), (0.16, 0.58, "#36A84A"), (0.60, 0.58, "#2D7FD8")):
            d.rectangle((*P(x, y), *P(x + 0.24, y + 0.24)), fill=rgb(c), outline=e, width=SS * 2)
        d.line((*P(0.50, 0.38), *P(0.50, 0.48), *P(0.28, 0.48), *P(0.28, 0.58)), fill=e, width=SS * 3)
        d.line((*P(0.50, 0.48), *P(0.72, 0.48), *P(0.72, 0.58)), fill=e, width=SS * 3)
        return im
    im = tile("#FDC50C"); d = ImageDraw.Draw(im)   # sub-category: stepped blocks
    for (x, y) in ((0.18, 0.18), (0.42, 0.42), (0.18, 0.66), (0.42, 0.66), (0.66, 0.66)):
        d.rectangle((*P(x, y), *P(x + 0.18, y + 0.18)), fill=rgb("#1A1A1A"))
    return im


# ---------------------------------------------------------------------------------------------
# Product pictures for Pictorial Billing: simple package drawings, one per catalogue item.
# ---------------------------------------------------------------------------------------------
PRODUCTS = {
    # code: (shape, main colour, accent colour, label)
    "T00071": ("box", "#F4C542", "#3C8D2F", "CORN\nFLAKES"),
    "T00072": ("loaf", "#C98B4B", "#FFFFFF", "WHEAT"),
    "T00073": ("bag", "#F2F2E6", "#B8312F", "BASMATI"),
    "T00074": ("bag", "#F7E6A4", "#E07B00", "TOOR\nDAL"),
    "T00075": ("bottle", "#F6D24A", "#1F6FB2", "SUN\nOIL"),
    "T00076": ("box", "#5BAA4A", "#FFFFFF", "GREEN\nTEA"),
    "T00077": ("jar", "#5A3A22", "#E8C07A", "COFFEE"),
    "T00078": ("bar", "#4A2C1E", "#D9A441", "DARK"),
    "T00079": ("bar", "#9FD3F0", "#1E5FA8", "SOAP"),
    "T00080": ("bar", "#F7D34A", "#D7262E", "BUTTER"),
    "T00081": ("bottle", "#FFFFFF", "#2D7FD8", "MILK"),
    "T00082": ("bag", "#B87A44", "#FFFFFF", "BROWN\nSUGAR"),
    "T00083": ("box", "#2D7FD8", "#F5C518", "WASH"),
    "T00084": ("bottle", "#D7262E", "#2E8B3A", "SAUCE"),
}


def product_picture(shape, main, accent, label):
    im = Image.new("RGBA", (S, S), (255, 255, 255, 255)); d = ImageDraw.Draw(im)
    edge, m, a = rgb("#3A3A3A"), rgb(main), rgb(accent)
    if shape == "box":
        d.polygon([P(0.28, 0.12), P(0.68, 0.12), P(0.78, 0.20), P(0.78, 0.90), P(0.38, 0.90), P(0.28, 0.82)],
                  fill=shade(m, 0.8), outline=edge)
        d.rectangle((*P(0.28, 0.20), *P(0.70, 0.90)), fill=m, outline=edge, width=SS * 2)
        d.rectangle((*P(0.28, 0.62), *P(0.70, 0.74)), fill=a)
        area = (0.49, 0.42)
    elif shape == "bag":
        d.rounded_rectangle((*P(0.22, 0.18), *P(0.78, 0.90)), radius=S * 0.06, fill=m, outline=edge, width=SS * 2)
        d.polygon([P(0.22, 0.18), P(0.30, 0.10), P(0.70, 0.10), P(0.78, 0.18)], fill=shade(m, 0.85), outline=edge)
        d.ellipse((*P(0.32, 0.62), *P(0.68, 0.84)), fill=a)
        area = (0.50, 0.42)
    elif shape == "bottle":
        d.rectangle((*P(0.43, 0.06), *P(0.57, 0.16)), fill=a, outline=edge, width=SS * 2)
        d.polygon([P(0.43, 0.16), P(0.57, 0.16), P(0.70, 0.32), P(0.30, 0.32)], fill=m, outline=edge)
        d.rounded_rectangle((*P(0.30, 0.30), *P(0.70, 0.92)), radius=S * 0.05, fill=m, outline=edge, width=SS * 2)
        d.rectangle((*P(0.30, 0.46), *P(0.70, 0.74)), fill=a)
        area = (0.50, 0.60)
    elif shape == "jar":
        d.rectangle((*P(0.30, 0.14), *P(0.70, 0.26)), fill=rgb("#C8102E"), outline=edge, width=SS * 2)
        d.rounded_rectangle((*P(0.26, 0.24), *P(0.74, 0.90)), radius=S * 0.07, fill=m, outline=edge, width=SS * 2)
        d.rectangle((*P(0.26, 0.42), *P(0.74, 0.72)), fill=a)
        area = (0.50, 0.57)
    elif shape == "loaf":
        d.rounded_rectangle((*P(0.12, 0.30), *P(0.88, 0.84)), radius=S * 0.16, fill=m, outline=edge, width=SS * 2)
        d.rectangle((*P(0.30, 0.44), *P(0.70, 0.70)), fill=a)
        area = (0.50, 0.57)
    else:  # bar / pack
        d.rounded_rectangle((*P(0.10, 0.30), *P(0.90, 0.76)), radius=S * 0.04, fill=m, outline=edge, width=SS * 2)
        d.rectangle((*P(0.10, 0.40), *P(0.90, 0.48)), fill=a)
        area = (0.50, 0.60)
    font = ImageFont.truetype(FONT_BOLD, int(S * (0.085 if "\n" in label or len(label) > 6 else 0.11)))
    ink = rgb("#FFFFFF") if sum(m[:3]) < 300 else rgb("#1A1A1A")
    if shape in ("bottle", "jar", "loaf"):
        ink = rgb("#FFFFFF") if sum(a[:3]) < 300 else rgb("#1A1A1A")
    d.multiline_text(P(*area), label, font=font, fill=ink, anchor="mm", align="center", spacing=SS * 2)
    return im


# Manage Tool Strip catalogue: (file id, caption, tile colour, glyph). Captions follow the reference list.
CATALOGUE = [
    ("add_item_note", "Add Invoice Item Note", "#F26A3D", 0xE70B),
    ("invoice_estimate", "Invoice Estimate", "#F5C518", 0xE8A5),
    ("add_money", "Add Money To Cash Register", "#7FC157", 0xE710),
    ("dining_table", "Dining Table Manager", "#F7E39B", 0xE80A),
    ("invoice_from_excel", "Create Invoice From Excel", "#7FD6EA", 0xE9F9),
    ("daily_sales", "Daily Sales Manager", "#5DA9E9", 0xE9D2),
    ("gift_card", "Gift Card Manager", "#C8DE1A", 0xE8C7),
    ("purchase_return", "Purchase Return Manager", "#7FD6EA", 0xE7BF),
    ("purchase_order", "Purchase Order Manager", "#C8DE1A", 0xE8FD),
    ("grn", "GRN Manager", "#7FD6EA", 0xE7B8),
    ("receive_payment_mgr", "Receive Payment Manager", "#B0B0B0", 0xE825),
    ("customer_receipt", "New Customer Receipt", "#E74FB0", 0xE8FB),
    ("customer_item", "Add Customer Item", "#5DA9E9", 0xE77B),
    ("fa_transaction", "Add New FA Transaction", "#C8DE1A", 0xE710),
    ("cheque_fa", "Issue Cheque FA Transaction", "#E89BB5", 0xE8C7),
    ("simple_price", "Simple Change Price", "#9FE0D4", 0xE8EC),
    ("tax_structure", "Show Tax Structure Detail", "#F5C518", 0xE8FD),
    ("purchase_history", "View Purchase Price History", "#7FC157", 0xE81C),
    ("appointments", "Appointment Calendar", "#9FE0D4", 0xE787),
    ("licenses", "Additional Licenses", "#F2B8D8", 0xE8D7),
    ("apply_coupon", "Apply Coupon To Invoice", "#F7E39B", 0xE8EC),
    ("invoice_token", "Print Invoice As Token", "#9FE0D4", 0xE749),
    ("sell_package", "Sell Package", "#F5C518", 0xE7B8),
    ("package_history", "Sales History For Package", "#F5C518", 0xE81C),
    ("break_item", "Break Invoice Item", "#7FC157", 0xE8C6),
    ("time_token", "Time Token", "#F7A823", 0xE916),
    ("time_in_out", "Time In Time Out", "#C8DE1A", 0xE823),
    ("stock_transfer", "Add Stock Transfer", "#C8DE1A", 0xE8AB),
    ("start_register", "Start Cash Register", "#D9D9D9", 0xE768),
    ("end_register", "End Cash Register", "#F2B8D8", 0xE71A),
    ("open_register", "Open Cash Register", "#9FE0D4", 0xE8E5),
    ("add_notes", "Add Notes", "#F5C518", 0xE70F),
    ("calculator", "Calculator", "#C8DE1A", 0xE8EF),
    ("on_screen_keyboard", "On Screen Keyboard", "#D7262E", 0xE765),
    ("currency_calculator", "Currency Calculator", "#9FE0D4", 0xE8EF),
    ("add_label", "Add Label ( Ctrl+L or Alt +L )", "#E8412C", 0xE8EC),
    ("apply_offer", "Apply Offer on Complete Sales Invoice", "#9FE0D4", 0xE73E),
]

# Glyph tiles used inside dialogs: (file, colour, glyph, ink).
DIALOG_TILES = [
    ("dlg_add", "#7FC157", 0xE710, "#FFFFFF"),
    ("dlg_edit", "#2D7FD8", 0xE70F, "#FFFFFF"),
    ("dlg_find", "#F7A823", 0xE721, "#1A1A1A"),
    ("dlg_delete", "#E2231A", 0xE738, "#FFFFFF"),
    ("dlg_view", "#F7A823", 0xE721, "#1A1A1A"),
    ("dlg_cancel", "#BABABA", 0xE711, "#FFFFFF"),
    ("dlg_delivered", "#BABABA", 0xE8FB, "#FFFFFF"),
    ("dlg_not_delivered", "#BABABA", 0xE7BA, "#FFFFFF"),
    ("dlg_print", "#7A7A7A", 0xE749, "#FFFFFF"),
    ("dlg_print_estimate", "#E2231A", 0xE749, "#FFFFFF"),
    ("dlg_print_challan", "#C8DE1A", 0xE749, "#1A1A1A"),
    ("dlg_clone", "#D9D9D9", 0xE8C8, "#1A1A1A"),
    ("dlg_remove", "#BABABA", 0xE738, "#FFFFFF"),
    ("dlg_edit_grey", "#D9D9D9", 0xE70F, "#1A1A1A"),
    ("dlg_missing", "#E89BB5", 0xE897, "#1A1A1A"),
    ("dlg_export_grn", "#F5C518", 0xE896, "#1A1A1A"),
    ("dlg_receive", "#F5C518", 0xE825, "#1A1A1A"),
    ("dlg_clear_cart", "#F2B8D8", 0xE7BF, "#1A1A1A"),
    ("dlg_menu", "#9B2D96", 0xE700, "#FFFFFF"),
    ("dlg_select_all", "#E5F3A8", 0xE73E, "#1A1A1A"),
    ("dlg_unselect_all", "#E5F3A8", 0xE711, "#E2231A"),
    ("dlg_select_invert", "#E5F3A8", 0xE8C8, "#1A1A1A"),
    ("dlg_up", "#1F5FA8", 0xE70E, "#FFFFFF"),
    ("dlg_down", "#1F5FA8", 0xE70D, "#FFFFFF"),
    ("dlg_left", "#1F5FA8", 0xE76B, "#FFFFFF"),
    ("dlg_right", "#1F5FA8", 0xE76C, "#FFFFFF"),
    ("dlg_cart", "#9FE0D4", 0xE7BF, "#1A1A1A"),
]


if __name__ == "__main__":
    tiles = {
        "01_composite_return.png": icon_sync(),
        "02_register_amount.png": icon_register("#9A4622"),
        "03_register_transfer.png": icon_register("#7FC157", "back"),
        "04_change_register.png": icon_register("#F7A823", "out"),
        "05_sales_invoice.png": icon_invoice(),
        "06_sales_return.png": icon_sales_return(),
        "07_receive_payment.png": icon_receive_payment(),
        "08_change_price.png": icon_change_price(),
        "09_business_location.png": icon_location(),
        "10_purchase_price.png": icon_purchase_price(),
        "11_spot_discount.png": icon_spot(),
        "12_cancel_spot.png": icon_cancel_spot(),
        "13_pictorial_billing.png": icon_pictorial(),
        "14_switch_user.png": icon_user(),
        "gear.png": icon_gear(),
    }
    tiles["rt_item_discount.png"] = percent_tile("#9FE0D4", "pencil")
    tiles["rt_return_discount.png"] = percent_tile("#F2A3C9", "return")
    tiles["pb_filter.png"] = pictorial_tool("filter")
    tiles["pb_category.png"] = pictorial_tool("category")
    tiles["pb_subcategory.png"] = pictorial_tool("sub")
    for fid, colour, glyph, ink in DIALOG_TILES:
        tiles[f"{fid}.png"] = glyph_tile(colour, glyph, ink)
    for fid, _, colour, glyph in CATALOGUE:
        tiles[f"ts_{fid}.png"] = glyph_tile(colour, glyph)
    for name, img in tiles.items():
        finish(img, name)
    products = os.path.join(OUT, "..", "Products")
    os.makedirs(products, exist_ok=True)
    for code, spec in PRODUCTS.items():
        product_picture(*spec).resize((128, 128), Image.LANCZOS).save(os.path.join(products, f"{code}.png"))
    finish(logo_round(), "logo_round.png", 160)
    names = list(tiles) + ["logo_round.png"]
    cols = 16
    sheet = Image.new("RGBA", (cols * 70, ((len(names) + cols - 1) // cols) * 70), (255, 255, 255, 255))
    for i, name in enumerate(names):
        small = Image.open(os.path.join(OUT, name)).resize((64, 64), Image.LANCZOS)
        sheet.paste(small, ((i % cols) * 70 + 3, (i // cols) * 70 + 3), small)
    sheet.save(os.path.join(OUT, "..", "..", "obj", "icon_sheet.png"))
