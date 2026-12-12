"""Draws the billing-screen toolbar tiles (modes: main, sim, flow), dialog tool bar tiles, gear button, round logo and the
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
if not os.path.exists(FONT_BOLD):  # Linux build boxes: Liberation Sans Bold has Arial's metrics
    FONT_BOLD = "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf"


def rgb(h):
    h = h.lstrip("#")
    return tuple(int(h[i:i + 2], 16) for i in (0, 2, 4)) + (255,)


def shade(c, f):
    return tuple(max(0, min(255, int(v * f))) for v in c[:3]) + (c[3],)


def P(x, y):
    """Unit coordinates (0..1) to canvas pixels."""
    return (x * S, y * S)


def tile(color):
    """Reference-style tile: nearly square (small corner radius), flat fill with a faint top
    lightening, a thin darker rim and a slightly darker bottom edge."""
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = rgb(color)
    m, r = S * 0.02, S * 0.10
    d.rounded_rectangle((m, m, S - m, S - m), radius=r, fill=shade(c, 0.80))
    d.rounded_rectangle((m + S * 0.018, m + S * 0.015, S - m - S * 0.018, S - m - S * 0.03),
                        radius=r * 0.8, fill=c)
    gloss = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    g = ImageDraw.Draw(gloss)
    g.rounded_rectangle((m + S * 0.03, m + S * 0.03, S - m - S * 0.03, S * 0.45), radius=r * 0.7,
                        fill=(255, 255, 255, 34))
    gloss = gloss.filter(ImageFilter.GaussianBlur(S * 0.03))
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


def coin_pile(d, stacks):
    """Pile of thick gold coins seen from the side, as in the reference money tiles.
    stacks = [(cx, bottom_y, count, half_width)] in unit coordinates, drawn back to front."""
    edge, face, shine, dark = rgb("#C99A3C"), rgb("#F2D27A"), rgb("#FFF1C0"), rgb("#7A5A1E")
    for (cx, by, n, hw) in stacks:
        th, eh = 0.085, hw * 0.55          # coin thickness and ellipse height
        for i in range(n):
            x = cx + (0.015 if i % 2 else -0.015)
            yb = by - i * th
            d.ellipse((*P(x - hw, yb - eh / 2), *P(x + hw, yb + eh / 2)), fill=dark)
            d.rectangle((*P(x - hw, yb - th), *P(x + hw, yb)), fill=edge)
            for k in range(1, 4):                       # milled edge
                yy = yb - th * k / 4
                d.line((*P(x - hw, yy), *P(x + hw, yy)), fill=shade(edge, 0.85), width=SS)
            d.ellipse((*P(x - hw, yb - th - eh / 2), *P(x + hw, yb - th + eh / 2)), fill=face,
                      outline=dark, width=SS * 2)
            d.ellipse((*P(x - hw * 0.55, yb - th - eh * 0.28), *P(x + hw * 0.2, yb - th + eh * 0.05)),
                      fill=shine)


def icon_sync():
    """Two arrows running round a rounded rectangle: top one points left, bottom one points right."""
    im = tile("#F7EBB4"); d = ImageDraw.Draw(im)
    blk, w = rgb("#111111"), int(S * 0.09)
    r = S * 0.13
    # top run: from the right side, round the top-right corner, left along the top
    d.arc((*P(0.58, 0.24), *P(0.84, 0.50)), 270, 360, fill=blk, width=w)
    d.line((*P(0.795, 0.36), *P(0.795, 0.56)), fill=blk, width=w)
    d.line((*P(0.71, 0.24 + 0.045), *P(0.30, 0.24 + 0.045)), fill=blk, width=w)
    d.polygon([P(0.13, 0.285), P(0.33, 0.14), P(0.33, 0.43)], fill=blk)
    # bottom run: from the left side, round the bottom-left corner, right along the bottom
    d.arc((*P(0.16, 0.50), *P(0.42, 0.76)), 90, 180, fill=blk, width=w)
    d.line((*P(0.205, 0.44), *P(0.205, 0.64)), fill=blk, width=w)
    d.line((*P(0.29, 0.76 - 0.045), *P(0.70, 0.76 - 0.045)), fill=blk, width=w)
    d.polygon([P(0.87, 0.715), P(0.67, 0.57), P(0.67, 0.86)], fill=blk)
    return im


def icon_register(bg, arrow=None):
    im = tile(bg); d = ImageDraw.Draw(im)
    register(d, scale=0.92)
    red = rgb("#E2231A")
    if arrow == "back":
        arrow_arc(d, S * 0.36, S * 0.66, S * 0.17, 330, 150, S * 0.085, red)
    elif arrow == "out":
        straight_arrow(d, S * 0.42, S * 0.73, S * 0.93, S * 0.73, S * 0.13, red)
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
    im = tile("#A8EEE4"); d = ImageDraw.Draw(im)
    coin_pile(d, [(0.36, 0.80, 5, 0.19), (0.64, 0.80, 5, 0.19), (0.50, 0.86, 3, 0.20)])
    straight_arrow(d, S * 0.52, S * 0.06, S * 0.52, S * 0.56, S * 0.09, rgb("#E2231A"))
    return im


def icon_change_price():
    im = tile("#5DA9E9"); d = ImageDraw.Draw(im)
    coin_pile(d, [(0.36, 0.42, 2, 0.22), (0.40, 0.62, 2, 0.24), (0.44, 0.80, 2, 0.24)])
    arrow_arc(d, S * 0.64, S * 0.66, S * 0.18, 330, 170, S * 0.08, rgb("#E2231A"))
    return im


def icon_location():
    im = tile("#FF7D31"); d = ImageDraw.Draw(im)
    blk = rgb("#1A1A1A")
    d.polygon([P(0.14, 0.52), P(0.50, 0.16), P(0.86, 0.52)], fill=blk)
    d.rectangle((*P(0.66, 0.18), *P(0.76, 0.40)), fill=blk)
    d.rectangle((*P(0.24, 0.50), *P(0.76, 0.86)), fill=blk)
    arrow_arc(d, S * 0.40, S * 0.68, S * 0.15, 20, 200, S * 0.075, rgb("#FFFFFF"))
    return im


def icon_purchase_price():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.20, 0.18), *P(0.80, 0.84)), fill=rgb("#FFFFFF"), outline=rgb("#4A4A4A"), width=SS * 3)
    for y in (0.36, 0.62):
        d.line((*P(0.26, y), *P(0.32, y + 0.07), *P(0.42, y - 0.08)), fill=rgb("#111111"), width=int(S * 0.045))
        for k in range(3):
            yy = y - 0.08 + k * 0.065
            d.rectangle((*P(0.48, yy), *P(0.73, yy + 0.04)), fill=rgb("#3A3A4A"))
    return im


def sticker(d, fill, outline, bumps=28, r0=0.37, r1=0.335):
    """Round sticker with a scalloped edge (Spot / Cancel Spot)."""
    pts = []
    for i in range(bumps * 4):
        a = 2 * math.pi * i / (bumps * 4)
        r = r1 + (r0 - r1) * abs(math.cos(a * bumps / 2))
        pts.append(P(0.5 + r * math.cos(a), 0.5 + r * math.sin(a)))
    d.polygon(pts, fill=fill, outline=outline)


def icon_spot():
    im = tile("#7A7A7A"); d = ImageDraw.Draw(im)
    sticker(d, rgb("#F5C518"), rgb("#B8860B"))
    font = ImageFont.truetype(FONT_BOLD, int(S * 0.2))
    txt = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    ImageDraw.Draw(txt).text((S * 0.5, S * 0.5), "Spot", font=font, fill=rgb("#6B4A00"), anchor="mm")
    return Image.alpha_composite(im, txt.rotate(18, resample=Image.BICUBIC))


def icon_cancel_spot():
    """Shown greyed in the reference: a pale sticker with a grey cross."""
    im = tile("#B9B9B9"); d = ImageDraw.Draw(im)
    sticker(d, rgb("#CFCFCF"), rgb("#A9A9A9"))
    w = int(S * 0.10)
    d.line((*P(0.36, 0.36), *P(0.64, 0.64)), fill=rgb("#8C8C8C"), width=w)
    d.line((*P(0.64, 0.36), *P(0.36, 0.64)), fill=rgb("#8C8C8C"), width=w)
    return im


def icon_pictorial():
    im = tile("#FDC50C"); d = ImageDraw.Draw(im)
    for (x, y, c) in ((0.20, 0.20, "#D7262E"), (0.52, 0.20, "#2D7FD8"), (0.20, 0.52, "#36A84A"), (0.52, 0.52, "#D7262E")):
        d.rectangle((*P(x, y), *P(x + 0.28, y + 0.28)), fill=rgb(c))
    return im


def icon_user():
    im = tile("#C8E102"); d = ImageDraw.Draw(im)
    d.pieslice((*P(0.22, 0.52), *P(0.78, 1.04)), 180, 360, fill=rgb("#1E78D2"), outline=rgb("#14549A"), width=SS * 2)
    d.polygon([P(0.44, 0.53), P(0.56, 0.53), P(0.50, 0.66)], fill=rgb("#1B3F6B"))   # collar
    d.ellipse((*P(0.35, 0.18), *P(0.65, 0.52)), fill=rgb("#D9A57E"), outline=rgb("#7A5A40"), width=SS * 2)
    d.chord((*P(0.34, 0.15), *P(0.66, 0.42)), 180, 360, fill=rgb("#4A4A4A"))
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



# ---------------------------------------------------------------------------------------------
# Sales Invoice Manager (sim_*) and Sales Invoice Details (sid_*) tool bar tiles.
# Drawn from shapes only (no symbol font), so they can be regenerated on any OS:
#     python3 make_icons.py sim
# Each tile also gets a greyed "_off" copy, shown when the button is disabled (as in the reference,
# where disabled tiles turn light grey with a white pictogram instead of fading).
# ---------------------------------------------------------------------------------------------
RED, BLACK, WHITE = "#E2231A", "#1A1A1A", "#FFFFFF"


def greyed(im):
    """Disabled look: desaturate and lift towards white (light grey tile, near-white pictogram)."""
    r, g, b, a = im.split()
    lum = Image.merge("RGB", (r, g, b)).convert("L").point(lambda v: int(178 + v * 0.29))
    return Image.merge("RGBA", (lum, lum, lum, a))


def printer(d, ink, paper):
    w = SS * 7
    d.rectangle((*P(0.32, 0.16), *P(0.62, 0.36)), outline=ink, width=w)            # paper in
    d.polygon([P(0.62, 0.16), P(0.70, 0.24), P(0.62, 0.24)], fill=ink)             # folded corner
    d.rounded_rectangle((*P(0.16, 0.36), *P(0.84, 0.66)), radius=S * 0.05, outline=ink, width=w)
    d.rectangle((*P(0.30, 0.56), *P(0.70, 0.84)), fill=paper, outline=ink, width=w)  # paper out
    d.line((*P(0.38, 0.68), *P(0.62, 0.68)), fill=ink, width=SS * 5)
    d.line((*P(0.38, 0.76), *P(0.62, 0.76)), fill=ink, width=SS * 5)


def truck(d, mark=None, box="#E2231A"):
    red = rgb(RED)
    d.rectangle((*P(0.14, 0.30), *P(0.60, 0.66)), fill=rgb(box))                     # cargo box
    d.polygon([P(0.60, 0.40), P(0.76, 0.40), P(0.88, 0.54), P(0.88, 0.66), P(0.60, 0.66)], fill=red)
    d.polygon([P(0.64, 0.44), P(0.75, 0.44), P(0.83, 0.54), P(0.64, 0.54)], fill=rgb("#FFFFFF"))
    d.rectangle((*P(0.12, 0.64), *P(0.90, 0.70)), fill=rgb("#8A1010"))
    for x in (0.28, 0.74):
        d.ellipse((*P(x - 0.09, 0.62), *P(x + 0.09, 0.80)), fill=rgb("#222222"))
        d.ellipse((*P(x - 0.04, 0.67), *P(x + 0.04, 0.75)), fill=rgb("#DDDDDD"))
    wh, w = rgb(WHITE), int(S * 0.06)
    if mark == "check":
        d.line((*P(0.24, 0.48), *P(0.33, 0.57), *P(0.50, 0.37)), fill=wh, width=w, joint="curve")
    elif mark == "cross":
        d.line((*P(0.28, 0.38), *P(0.46, 0.58)), fill=wh, width=w)
        d.line((*P(0.46, 0.38), *P(0.28, 0.58)), fill=wh, width=w)


def table_sheet(d, cells):
    """Spreadsheet with a black header band, used by the Export Items For GRN tiles."""
    ink = rgb("#3A3A3A")
    d.rectangle((*P(0.14, 0.18), *P(0.86, 0.82)), fill=rgb(cells), outline=ink, width=SS * 3)
    d.rectangle((*P(0.14, 0.18), *P(0.86, 0.33)), fill=rgb("#262626"))
    for x in (0.38, 0.62):
        d.line((*P(x, 0.33), *P(x, 0.82)), fill=ink, width=SS * 3)
    for y in (0.49, 0.65):
        d.line((*P(0.14, y), *P(0.86, y)), fill=ink, width=SS * 3)
    straight_arrow(d, S * 0.74, S * 0.36, S * 0.74, S * 0.90, S * 0.07, rgb(RED))


def cart(d, ink="#333333", fill=None, items=False):
    g, w = rgb(ink), int(S * 0.055)
    d.line((*P(0.12, 0.26), *P(0.24, 0.26), *P(0.34, 0.66), *P(0.80, 0.66)), fill=g, width=w, joint="curve")
    basket = [P(0.27, 0.34), P(0.88, 0.34), P(0.81, 0.56), P(0.32, 0.56)]
    if items:
        for i, c in enumerate(("#D7262E", "#2D7FD8", "#36A84A", "#9B2D96", "#F7A823", "#2D7FD8")):
            x = 0.33 + i * 0.085
            d.rectangle((*P(x, 0.20 + (i % 3) * 0.04), *P(x + 0.07, 0.50)), fill=rgb(c))
    d.polygon(basket, outline=g, fill=None if items else (rgb(fill) if fill else None), width=w)
    for x in (0.44, 0.57, 0.70):
        d.line((*P(x, 0.36), *P(x - 0.02, 0.54)), fill=g, width=int(S * 0.025))
    for x in (0.40, 0.74):
        d.ellipse((*P(x - 0.06, 0.70), *P(x + 0.06, 0.82)), fill=g)


def no_entry(d, cx, cy, r):
    d.ellipse((*P(cx - r, cy - r), *P(cx + r, cy + r)), fill=rgb(RED), outline=rgb(WHITE), width=SS * 3)
    d.rectangle((*P(cx - r * 0.6, cy - r * 0.18), *P(cx + r * 0.6, cy + r * 0.18)), fill=rgb(WHITE))


def people(d, ink):
    g = rgb(ink)
    for (x, y, s) in ((0.30, 0.30, 1.0), (0.48, 0.34, 0.9)):
        d.ellipse((*P(x - 0.08 * s, y - 0.08 * s), *P(x + 0.08 * s, y + 0.08 * s)), fill=g)
        d.pieslice((*P(x - 0.15 * s, y + 0.08), *P(x + 0.15 * s, y + 0.40)), 180, 360, fill=g)


def doc_lines(d, x0, y0, x1, y1, colours=("#E86A1A", "#2D7FD8", "#E86A1A", "#2D7FD8")):
    d.rectangle((*P(x0, y0), *P(x1, y1)), fill=rgb(WHITE), outline=rgb("#666666"), width=SS * 2)
    d.rectangle((*P(x0 + 0.04, y0 + 0.05), *P(x0 + (x1 - x0) * 0.45, y0 + 0.10)), fill=rgb("#222222"))
    step = (y1 - y0 - 0.18) / max(1, len(colours))
    for i, c in enumerate(colours):
        y = y0 + 0.15 + i * step
        d.rectangle((*P(x0 + 0.04, y), *P(x1 - 0.04, y + step * 0.55)), fill=rgb(c))


def text_mark(d, xy, text, size, fill, font_path=None):
    font = ImageFont.truetype(font_path or FONT_BOLD, int(S * size))
    d.text((S * xy[0], S * xy[1]), text, font=font, fill=rgb(fill), anchor="mm")


def t_view():
    im = tile("#F47A20"); d = ImageDraw.Draw(im)
    d.line((*P(0.56, 0.58), *P(0.84, 0.84)), fill=rgb("#2D7FD8"), width=int(S * 0.12))
    d.ellipse((*P(0.14, 0.16), *P(0.64, 0.66)), fill=rgb("#FFFFFF"))
    d.ellipse((*P(0.19, 0.21), *P(0.59, 0.61)), fill=rgb("#FBE9A6"))
    d.ellipse((*P(0.24, 0.24), *P(0.40, 0.38)), fill=rgb("#FFFDF0"))
    return im


def t_cancel():
    im = tile(RED); d = ImageDraw.Draw(im)
    w = int(S * 0.13)
    d.line((*P(0.28, 0.28), *P(0.72, 0.72)), fill=rgb(WHITE), width=w)
    d.line((*P(0.72, 0.28), *P(0.28, 0.72)), fill=rgb(WHITE), width=w)
    return im


def t_truck(bg, mark, box=RED):
    im = tile(bg); truck(ImageDraw.Draw(im), mark, box); return im


def t_print(bg, ink, paper):
    im = tile(bg); printer(ImageDraw.Draw(im), rgb(ink), rgb(paper)); return im


def t_clone():
    im = tile("#9FE0D4"); d = ImageDraw.Draw(im)
    doc_lines(d, 0.16, 0.14, 0.52, 0.56, ("#555555", "#555555"))
    doc_lines(d, 0.44, 0.40, 0.84, 0.86, ("#555555", "#555555", "#555555"))
    return im


def t_delete():
    im = tile(RED); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.20, 0.44), *P(0.80, 0.56)), fill=rgb(WHITE))
    return im


def t_edit():
    im = tile("#2D7FD8"); d = ImageDraw.Draw(im)
    d.line((*P(0.28, 0.72), *P(0.72, 0.28)), fill=rgb(WHITE), width=int(S * 0.16))
    d.polygon([P(0.20, 0.80), P(0.23, 0.64), P(0.36, 0.77)], fill=rgb(WHITE))
    d.line((*P(0.62, 0.26), *P(0.74, 0.38)), fill=rgb("#2D7FD8"), width=SS * 4)
    return im


def t_missing():
    im = tile("#F28CC0"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.22, 0.22), *P(0.30, 0.78)), fill=rgb(WHITE))
    d.rectangle((*P(0.70, 0.22), *P(0.78, 0.78)), fill=rgb(BLACK))
    text_mark(d, (0.50, 0.52), "?", 0.58, BLACK)
    return im


def t_export(bg, cells):
    im = tile(bg); table_sheet(ImageDraw.Draw(im), cells); return im


def t_receive(bg):
    im = tile(bg); d = ImageDraw.Draw(im)
    coin_pile(d, [(0.36, 0.82, 4, 0.19), (0.64, 0.82, 4, 0.19), (0.50, 0.88, 2, 0.20)])
    straight_arrow(d, S * 0.52, S * 0.06, S * 0.52, S * 0.56, S * 0.09, rgb(RED))
    return im


def t_delete_matching():
    im = tile("#9B2D96"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.20, 0.28), *P(0.62, 0.42)), fill=rgb(WHITE))
    d.rectangle((*P(0.28, 0.56), *P(0.82, 0.70)), fill=rgb(WHITE))
    return im


def t_cart(bg, badge=False, items=False):
    im = tile(bg); d = ImageDraw.Draw(im)
    cart(d, items=items)
    if badge:
        no_entry(d, 0.27, 0.24, 0.13)
    return im


def t_change_customer():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    people(d, "#1A1A1A")
    arrow_arc(d, S * 0.60, S * 0.56, S * 0.20, 250, 80, S * 0.07, rgb("#1A1A1A"))
    return im


def t_kots():
    im = tile("#9FE0D4"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.54, 0.12), *P(0.88, 0.40)), fill=rgb("#9FE0D4"), outline=rgb("#1A1A1A"), width=SS * 5)
    doc_lines(d, 0.14, 0.36, 0.52, 0.86)
    return im


def t_all_kots():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    d.rounded_rectangle((*P(0.22, 0.22), *P(0.78, 0.78)), radius=S * 0.04, outline=rgb(BLACK), width=SS * 7)
    for x in (0.40, 0.60):
        d.rectangle((*P(x - 0.05, 0.45), *P(x + 0.05, 0.55)), fill=rgb(BLACK))
    return im


def t_held():
    im = tile("#1F78D1"); d = ImageDraw.Draw(im)
    doc_lines(d, 0.24, 0.14, 0.76, 0.86, ("#E86A1A", "#2D7FD8", "#E2231A", "#2D7FD8", "#E86A1A"))
    return im


def t_pdf():
    im = tile("#B22222"); d = ImageDraw.Draw(im)
    d.polygon([P(0.22, 0.10), P(0.64, 0.10), P(0.80, 0.26), P(0.80, 0.90), P(0.22, 0.90)], fill=rgb("#F21E1E"))
    d.polygon([P(0.64, 0.10), P(0.80, 0.26), P(0.64, 0.26)], fill=rgb("#FFC9C9"))
    text_mark(d, (0.50, 0.52), "PDF", 0.24, WHITE)
    straight_arrow(d, S * 0.76, S * 0.62, S * 0.76, S * 0.94, S * 0.06, rgb("#2D7FD8"))
    return im


def t_ledger():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    w = SS * 8
    d.polygon([P(0.26, 0.16), P(0.60, 0.16), P(0.76, 0.32), P(0.76, 0.84), P(0.26, 0.84)], outline=rgb(BLACK), width=w)
    d.line((*P(0.60, 0.16), *P(0.60, 0.32), *P(0.76, 0.32)), fill=rgb(BLACK), width=w)
    return im


def t_label():
    im = tile("#F7A823"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.12, 0.34), *P(0.88, 0.66)), fill=rgb(WHITE), outline=rgb("#555555"), width=SS * 2)
    text_mark(d, (0.50, 0.50), "12121", 0.21, "#333333")
    return im


def t_scissors():
    im = tile("#F7A823"); d = ImageDraw.Draw(im)
    g, w = rgb("#555555"), int(S * 0.05)
    d.line((*P(0.30, 0.16), *P(0.62, 0.66)), fill=g, width=w)
    d.line((*P(0.70, 0.16), *P(0.38, 0.66)), fill=g, width=w)
    for x in (0.32, 0.68):
        d.ellipse((*P(x - 0.10, 0.64), *P(x + 0.10, 0.84)), outline=g, width=w)
    return im


def t_tax_detail():
    im = tile("#F5C518"); d = ImageDraw.Draw(im)
    g = rgb("#555555")
    d.line((*P(0.50, 0.30), *P(0.50, 0.52)), fill=g, width=SS * 4)
    d.line((*P(0.28, 0.52), *P(0.72, 0.52)), fill=g, width=SS * 4)
    for (x, y, c) in ((0.50, 0.24, "#7FD13B"), (0.27, 0.64, "#5BD3E8"), (0.73, 0.64, "#F0566B")):
        d.rectangle((*P(x - 0.11, y - 0.10), *P(x + 0.11, y + 0.10)), fill=rgb(c), outline=rgb("#666666"), width=SS * 2)
    return im


def t_composite_return():
    return icon_sync()


def t_set_square():
    im = tile("#9FE0D4"); d = ImageDraw.Draw(im)
    g = rgb("#555555")
    d.polygon([P(0.18, 0.16), P(0.18, 0.84), P(0.86, 0.84)], fill=g)
    d.polygon([P(0.28, 0.46), P(0.28, 0.76), P(0.58, 0.76)], fill=rgb("#9FE0D4"))
    d.rectangle((*P(0.56, 0.30), *P(0.80, 0.36)), fill=g)
    return im


def t_package():
    im = tile("#F5C518"); d = ImageDraw.Draw(im)
    g, w = rgb("#666666"), int(S * 0.06)
    d.arc((*P(0.34, 0.14), *P(0.66, 0.46)), 180, 360, fill=g, width=w)
    d.rounded_rectangle((*P(0.20, 0.30), *P(0.80, 0.84)), radius=S * 0.08, outline=g, width=w)
    text_mark(d, (0.50, 0.58), "W", 0.26, "#666666")
    return im


def t_time_token():
    im = tile("#E9F27A"); d = ImageDraw.Draw(im)
    red = rgb(RED)
    d.rectangle((*P(0.24, 0.20), *P(0.76, 0.27)), fill=red)
    d.rectangle((*P(0.24, 0.73), *P(0.76, 0.80)), fill=red)
    straight_arrow(d, S * 0.10, S * 0.50, S * 0.45, S * 0.50, S * 0.05, rgb(BLACK))
    straight_arrow(d, S * 0.90, S * 0.50, S * 0.55, S * 0.50, S * 0.05, rgb(BLACK))
    return im


def t_customer_item():
    im = tile("#1F78D1"); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.18, 0.18), *P(0.54, 0.52)), fill=rgb("#F7E36A"))
    d.polygon([P(0.22, 0.86), P(0.48, 0.40), P(0.74, 0.86)], fill=rgb("#36C24A"))
    d.ellipse((*P(0.54, 0.40), *P(0.86, 0.72)), fill=rgb("#E2231A"))
    return im


def help_tile():
    """Small navy "?" tile at the right end of the window tool bars."""
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle((0, 0, S - 1, S - 1), fill=rgb("#0F4F8A"))
    text_mark(d, (0.5, 0.52), "?", 0.78, WHITE)
    return im


def sales_invoice_tiles():
    return {
        # Sales Invoice Manager, in tool bar order
        "sim_view": t_view(),
        "sim_cancel": t_cancel(),
        "sim_delivered": t_truck("#9FE0D4", "check"),
        "sim_not_delivered": t_truck("#9FE0D4", "cross"),
        "sim_print": t_print("#6E6E6E", WHITE, "#6E6E6E"),
        "sim_print_estimate": t_print(RED, WHITE, RED),
        "sim_print_challan": t_print("#C8DE1A", BLACK, "#C8DE1A"),
        "sim_clone": t_clone(),
        "sim_delete": t_delete(),
        "sim_edit": t_edit(),
        "sim_missing": t_missing(),
        "sim_export_grn": t_export("#C8DE1A", "#F3E25B"),
        "sim_export_grn_full": t_export("#F5C518", "#F7E36A"),
        "sim_receive": t_receive("#9FE0D4"),
        "sim_delete_matching": t_delete_matching(),
        "sim_clear_cart": t_cart("#9FE0D4"),
        "sim_change_customer": t_change_customer(),
        "sim_invoice_kots": t_kots(),
        "sim_all_kots": t_all_kots(),
        "sim_mark_held": t_held(),
        "sim_pdf": t_pdf(),
        # Sales Invoice Details (shared pictures reuse the sim_ files)
        "sid_receive": t_receive("#707070"),
        "sid_ledger": t_ledger(),
        "sid_return_details": t_cart("#9FE0D4", badge=True),
        "sid_add_label": t_label(),
        "sid_measuring": t_scissors(),
        "sid_delivery_details": t_truck("#F5C518", None, "#9A9A9A"),
        "sid_tax_detail": t_tax_detail(),
        "sid_composite_return": t_composite_return(),
        "sid_batch_qty": t_set_square(),
        "sid_item_manager": t_cart("#F5C518", items=True),
        "sid_package": t_package(),
        "sid_time_token": t_time_token(),
        "sid_customer_item": t_customer_item(),
    }


def write_sales_invoice_tiles():
    tiles = sales_invoice_tiles()
    for name, img in tiles.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    finish(help_tile(), "help_tile.png", 64)
    return tiles


# ---------------------------------------------------------------------------------------------
# Sales return / Pay Now / Receive Payment / Customer Manager / batch picker tiles (03-05 screenshot folders).
# Shape-drawn only, so "python -I make_icons.py flow" works on any OS.
# ---------------------------------------------------------------------------------------------
def t_plus(bg, ink=WHITE, w=0.15):
    im = tile(bg); d = ImageDraw.Draw(im)
    d.rectangle((*P(0.5 - w / 2, 0.20), *P(0.5 + w / 2, 0.80)), fill=rgb(ink))
    d.rectangle((*P(0.20, 0.5 - w / 2), *P(0.80, 0.5 + w / 2)), fill=rgb(ink))
    return im


def check_mark(d, x0, y0, x1, y1, colour, w=0.07):
    d.line((*P(x0, (y0 + y1) / 2), *P((x0 + x1) / 2 - 0.04, y1), *P(x1, y0)), fill=rgb(colour), width=int(S * w), joint="curve")


def cross_mark(d, x0, y0, x1, y1, colour, w=0.07):
    d.line((*P(x0, y0), *P(x1, y1)), fill=rgb(colour), width=int(S * w))
    d.line((*P(x1, y0), *P(x0, y1)), fill=rgb(colour), width=int(S * w))


def plain_doc(d, x0, y0, x1, y1, paper="#FFFFFF", ink="#555555"):
    d.polygon([P(x0, y0), P(x1 - 0.12, y0), P(x1, y0 + 0.12), P(x1, y1), P(x0, y1)], fill=rgb(paper), outline=rgb(ink))
    d.line((*P(x1 - 0.12, y0), *P(x1 - 0.12, y0 + 0.12), *P(x1, y0 + 0.12)), fill=rgb(ink), width=SS * 3)


def t_calculator():
    im = tile("#7FE0D0"); d = ImageDraw.Draw(im)
    text_mark(d, (0.50, 0.15), "Rs", 0.17, BLACK)
    d.rounded_rectangle((*P(0.24, 0.26), *P(0.76, 0.88)), radius=S * 0.04, fill=rgb("#2E2E2E"))
    d.rectangle((*P(0.30, 0.31), *P(0.70, 0.43)), fill=rgb("#CFE8C8"))
    for r in range(3):
        for c in range(3):
            x, y = 0.31 + c * 0.14, 0.48 + r * 0.13
            d.rectangle((*P(x, y), *P(x + 0.10, y + 0.09)), fill=rgb("#E8E8E8"))
    return im


def t_alert():
    im = tile("#7FE0D0"); d = ImageDraw.Draw(im)
    d.polygon([P(0.50, 0.14), P(0.88, 0.82), P(0.12, 0.82)], fill=rgb("#F5C518"), outline=rgb("#3A3A3A"))
    d.rectangle((*P(0.46, 0.36), *P(0.54, 0.62)), fill=rgb(BLACK))
    d.ellipse((*P(0.455, 0.67), *P(0.545, 0.76)), fill=rgb(BLACK))
    return im


def t_doc_mark(bg, paper, marks):
    im = tile(bg); d = ImageDraw.Draw(im)
    plain_doc(d, 0.24, 0.14, 0.76, 0.86, paper)
    if "check" in marks:
        check_mark(d, 0.32, 0.36, 0.68, 0.62 if "cross" in marks else 0.70, RED)
    if "cross" in marks:
        cross_mark(d, 0.46, 0.58, 0.70, 0.80, BLACK, 0.06) if "check" in marks else cross_mark(d, 0.34, 0.36, 0.66, 0.70, RED)
    return im


def t_batch_add():
    im = tile("#BFE3F5"); d = ImageDraw.Draw(im)
    for i, c in enumerate(("#E2231A", "#36A84A", "#2D7FD8", "#F7A823")):
        d.rectangle((*P(0.16, 0.18 + i * 0.12), *P(0.62, 0.26 + i * 0.12)), fill=rgb(c))
    d.rectangle((*P(0.64, 0.52), *P(0.74, 0.86)), fill=rgb(BLACK))
    d.rectangle((*P(0.52, 0.64), *P(0.86, 0.74)), fill=rgb(BLACK))
    return im


def bust(d, cx, cy, s, skin="#F1C9A5", hair="#3A2A1E", suit="#2F3B4C"):
    d.pieslice((*P(cx - 0.30 * s, cy + 0.10 * s), *P(cx + 0.30 * s, cy + 0.70 * s)), 180, 360, fill=rgb(suit))
    d.ellipse((*P(cx - 0.15 * s, cy - 0.22 * s), *P(cx + 0.15 * s, cy + 0.14 * s)), fill=rgb(skin))
    d.chord((*P(cx - 0.16 * s, cy - 0.25 * s), *P(cx + 0.16 * s, cy + 0.02 * s)), 180, 360, fill=rgb(hair))


def t_person_edit():
    im = tile("#7FE0D0"); d = ImageDraw.Draw(im)
    bust(d, 0.40, 0.36, 1.0)
    d.line((*P(0.58, 0.82), *P(0.86, 0.50)), fill=rgb("#F7A823"), width=int(S * 0.08))
    d.polygon([P(0.53, 0.88), P(0.55, 0.78), P(0.62, 0.84)], fill=rgb(BLACK))
    return im


def card(d, x0, y0, x1, y1, fill="#FFFFFF", band="#3A3A3A"):
    d.rounded_rectangle((*P(x0, y0), *P(x1, y1)), radius=S * 0.03, fill=rgb(fill), outline=rgb("#555555"))
    d.rectangle((*P(x0, y0 + 0.07), *P(x1, y0 + 0.13)), fill=rgb(band))


def t_card_add():
    im = tile(RED); d = ImageDraw.Draw(im)
    card(d, 0.14, 0.26, 0.70, 0.64)
    d.rectangle((*P(0.66, 0.52), *P(0.76, 0.86)), fill=rgb(WHITE))
    d.rectangle((*P(0.54, 0.64), *P(0.88, 0.74)), fill=rgb(WHITE))
    return im


def t_card_view():
    im = tile("#F47A20"); d = ImageDraw.Draw(im)
    card(d, 0.12, 0.22, 0.68, 0.60)
    d.line((*P(0.66, 0.70), *P(0.86, 0.88)), fill=rgb("#2D7FD8"), width=int(S * 0.08))
    d.ellipse((*P(0.44, 0.46), *P(0.74, 0.76)), fill=rgb("#FFFFFF"), outline=rgb("#555555"))
    return im


def t_grey_doc():
    im = tile("#B8B8B8"); d = ImageDraw.Draw(im)
    plain_doc(d, 0.26, 0.14, 0.74, 0.86, "#F4F4F4", "#8A8A8A")
    return im


def t_people_s():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    people(d, "#2D7FD8")
    text_mark(d, (0.76, 0.30), "S", 0.30, RED)
    return im


def t_chart():
    im = tile("#9FE0D4"); d = ImageDraw.Draw(im)
    for i, h in enumerate((0.30, 0.50, 0.40, 0.62)):
        d.rectangle((*P(0.18 + i * 0.17, 0.82 - h), *P(0.30 + i * 0.17, 0.82)), fill=rgb("#2D7FD8"))
    return im


def t_copy():
    im = tile("#9FE0D4"); d = ImageDraw.Draw(im)
    plain_doc(d, 0.16, 0.14, 0.58, 0.62)
    plain_doc(d, 0.42, 0.38, 0.84, 0.86)
    return im


def t_check():
    im = tile("#9FE0D4"); d = ImageDraw.Draw(im)
    check_mark(d, 0.22, 0.28, 0.80, 0.76, "#2E8B2E", 0.10)
    return im


def t_card_rs():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    card(d, 0.12, 0.24, 0.88, 0.76, "#FFFFFF", "#2D7FD8")
    text_mark(d, (0.50, 0.58), "RS", 0.24, BLACK)
    return im


def t_list():
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    for i in range(4):
        y = 0.20 + i * 0.17
        d.rectangle((*P(0.16, y), *P(0.28, y + 0.10)), fill=rgb(BLACK))
        d.rectangle((*P(0.34, y), *P(0.84, y + 0.10)), fill=rgb(BLACK))
    return im


def funnel(d, x0, y0, x1, y1, colour):
    mx = (x0 + x1) / 2
    w = (x1 - x0) * 0.12
    d.polygon([P(x0, y0), P(x1, y0), P(mx + w, y0 + (y1 - y0) * 0.5), P(mx + w, y1), P(mx - w, y1 - (y1 - y0) * 0.1),
               P(mx - w, y0 + (y1 - y0) * 0.5)], fill=rgb(colour), outline=rgb("#2A2A2A"))


def t_funnel(bg, count=1):
    im = tile(bg); d = ImageDraw.Draw(im)
    if count == 1:
        funnel(d, 0.20, 0.20, 0.80, 0.84, "#FFFFFF")
    else:
        funnel(d, 0.10, 0.18, 0.56, 0.78, "#2D7FD8")
        funnel(d, 0.44, 0.30, 0.90, 0.88, "#F7A823")
    return im


def t_tree():
    im = tile("#F47A20"); d = ImageDraw.Draw(im)
    ink = rgb(BLACK)
    d.rectangle((*P(0.40, 0.14), *P(0.60, 0.30)), fill=rgb("#F5C518"), outline=ink)
    d.line((*P(0.50, 0.30), *P(0.50, 0.44)), fill=ink, width=SS * 5)
    d.line((*P(0.26, 0.44), *P(0.74, 0.44)), fill=ink, width=SS * 5)
    for x in (0.26, 0.74):
        d.line((*P(x, 0.44), *P(x, 0.58)), fill=ink, width=SS * 5)
        d.rectangle((*P(x - 0.10, 0.58), *P(x + 0.10, 0.74)), fill=rgb("#F5C518"), outline=ink)
    return im


def t_collapse():
    im = tile("#F3E8A0"); d = ImageDraw.Draw(im)
    blk = rgb("#333366")
    for (x0, y0, x1, y1) in ((0.14, 0.14, 0.42, 0.42), (0.86, 0.14, 0.58, 0.42), (0.14, 0.86, 0.42, 0.58), (0.86, 0.86, 0.58, 0.58)):
        straight_arrow(d, S * x0, S * y0, S * x1, S * y1, S * 0.06, blk)
    return im


def t_back():
    im = tile("#F47A20"); d = ImageDraw.Draw(im)
    c = rgb("#4FD1E6")
    d.polygon([P(0.14, 0.50), P(0.42, 0.24), P(0.42, 0.40), P(0.84, 0.40), P(0.84, 0.60), P(0.42, 0.60), P(0.42, 0.76)], fill=c)
    return im


def customer_picture():
    """Head-and-shoulders silhouette for the Customer Manager's Image column (original drawing)."""
    im = Image.new("RGBA", (S, S), (255, 255, 255, 0)); d = ImageDraw.Draw(im)
    bust(d, 0.5, 0.40, 1.45, hair="#2A2A2A", suit="#3D3D3D")
    d.polygon([P(0.46, 0.62), P(0.54, 0.62), P(0.52, 0.80), P(0.48, 0.80)], fill=rgb("#FFFFFF"))
    return im


def load(name):
    return Image.open(os.path.join(OUT, name)).convert("RGBA").resize((S, S), Image.LANCZOS)


def flow_tiles():
    tiles = {
        "srm_add": t_plus("#5BB431"),
        "pn_calculator": t_calculator(),
        "rp_alert": t_alert(),
        "rp_select_all": t_doc_mark("#F3E8A0", "#FFFFFF", ("check",)),
        "rp_unselect_all": t_doc_mark("#7FE0D0", "#FFFFFF", ("cross",)),
        "rp_adjust": t_doc_mark("#C8DE1A", "#FFFFFF", ("check", "cross")),
        "bp_add_batch": t_batch_add(),
        "cm_person_edit": t_person_edit(),
        "cm_card_add": t_card_add(),
        "cm_card_view": t_card_view(),
        "cm_doc": t_grey_doc(),
        "cm_people_s": t_people_s(),
        "cm_chart": t_chart(),
        "cm_copy": t_copy(),
        "cm_check": t_check(),
        "cm_card_rs": t_card_rs(),
        "cm_list": t_list(),
        "cm_filter": t_funnel("#7FE0D0"),
        "cm_tree": t_tree(),
        "cm_filters": t_funnel("#C8DE1A", 2),
        "cm_collapse": t_collapse(),
        "cm_back": t_back(),
    }
    for name, img in tiles.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    # Disabled copies of tiles drawn by the full (Windows) run or the main run
    for src, dst in (("rt_item_discount.png", "rt_item_discount_off.png"), ("rt_return_discount.png", "rt_return_discount_off.png"),
                     ("11_spot_discount.png", "pn_spot_off.png"), ("12_cancel_spot.png", "pn_cancel_spot_off.png")):
        if os.path.exists(os.path.join(OUT, src)):
            finish(greyed(load(src)), dst)
    customers = os.path.join(OUT, "..", "Customers")
    os.makedirs(customers, exist_ok=True)
    customer_picture().resize((128, 128), Image.LANCZOS).save(os.path.join(customers, "person.png"))
    return tiles


if __name__ == "__main__":
    import sys
    if "flow" in sys.argv[1:]:  # sales return / Pay Now / Receive Payment / Customer Manager tiles (any OS)
        written = flow_tiles()
        print("wrote", len(written) * 2, "flow tiles, disabled copies and Customers/person.png")
        sys.exit(0)
    if "sim" in sys.argv[1:]:  # Sales Invoice Manager / Details tiles only (shape-drawn, any OS)
        written = write_sales_invoice_tiles()
        print("wrote", len(written) * 2 + 1, "sales invoice tiles")
        sys.exit(0)
    MAIN_ONLY = "main" in sys.argv[1:] or not os.path.exists(GLYPH_FONT)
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
    if MAIN_ONLY:  # main billing tool strip + gear only (glyph tiles need Windows' Segoe MDL2 Assets)
        for name, img in tiles.items():
            finish(img, name)
        print("wrote", len(tiles), "main billing tiles")
        sys.exit(0)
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
