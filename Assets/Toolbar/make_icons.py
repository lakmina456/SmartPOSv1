"""Draws the billing-screen toolbar tiles (modes: main, sim, flow, setup, app), dialog tool bar tiles,
gear button, round logo, Windows app icon (../app.ico + ../logo.png) and the Pictorial Billing
product pictures (written to ../Products).

Original artwork in the style of classic retail POS tool strips: a coloured, slightly glossy rounded
tile with a full-colour pictogram. Run with: python -I make_icons.py  (writes PNGs next to this file).
App / taskbar icons: python -I make_icons.py app
"""
import io
import math
import os
import struct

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
    """Header badge: the same outline cart as the app icon, inside the round metal ring.

    The billing header slot is a 62px circle, so the square app tile is not used here.
    The cart is drawn smaller so the handle and wheels stay inside the red disc.
    """
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for i, c in enumerate(("#5E5E5E", "#C9C9C9", "#8A8A8A")):
        m = S * (0.02 + i * 0.025)
        d.ellipse((m, m, S - m, S - m), fill=rgb(c))

    disc = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    shade = Image.linear_gradient("L").resize((S, S))
    face = Image.new("RGBA", (S, S))
    sp, fp = shade.load(), face.load()
    for y in range(S):
        colour = _mix((146, 5, 12), (212, 36, 43), sp[0, y] / 255.0)
        for x in range(S):
            fp[x, y] = colour
    mask = Image.new("L", (S, S), 0)
    m = S * 0.10
    ImageDraw.Draw(mask).ellipse((m, m, S - m, S - m), fill=255)
    disc.paste(face, mask=mask)
    im = Image.alpha_composite(im, disc)

    # 0.64 keeps the handle tip and both wheels inside the circle at 62px.
    cart_canvas = int(S * 0.64)
    cart = _draw_app_cart(cart_canvas, 3)
    x = (S - cart_canvas) // 2
    y = (S - cart_canvas) // 2 + int(S * 0.012)
    im.alpha_composite(cart, (x, y))
    return im


def _mix(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3)) + (255,)


def _app_detail(size):
    """How much cart detail a shell size can hold. 0 = 16px, 2 = full grid."""
    if size <= 16:
        return 0
    if size <= 20:
        return 1
    return 2


def _draw_app_plate(canvas):
    """Full-bleed red tile. Nearly square, dark at the top and brighter at the bottom."""
    top = (146, 5, 12)
    bot = (212, 36, 43)
    # A 24px shell has square corners. A large shell gets a hair of rounding so Explorer
    # does not show a raw bitmap edge, without turning the tile into a squircle.
    radius = 0 if canvas <= 24 * 8 else canvas * 0.045
    shade = Image.linear_gradient("L").resize((canvas, canvas))
    face = Image.new("RGBA", (canvas, canvas))
    sp, fp = shade.load(), face.load()
    for y in range(canvas):
        colour = _mix(top, bot, sp[0, y] / 255.0)
        for x in range(canvas):
            fp[x, y] = colour
    if radius <= 0:
        return face
    mask = Image.new("L", (canvas, canvas), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, canvas - 1, canvas - 1), radius=radius, fill=255)
    out = Image.new("RGBA", (canvas, canvas), (0, 0, 0, 0))
    out.paste(face, mask=mask)
    return out


def _stroke(canvas, detail):
    """Outline weight in canvas pixels. Small shells keep a stroke of about 1.6–2 px."""
    if detail == 0:
        return max(2, int(round(canvas * 0.105)))
    if detail == 1:
        return max(2, int(round(canvas * 0.078)))
    return max(2, int(round(canvas * 0.052)))


def _draw_app_cart(canvas, detail):
    """White outline cart: short handle on the right, grid basket, rail, two solid wheels.

    Drawn to the mark the user picked. The handle sits on the right, the basket opens
    to the left, and the right wall drops to the rail. Grid and stroke thin out only
    when a 16px shell cannot hold them.
    """
    layer = Image.new("RGBA", (canvas, canvas), (0, 0, 0, 0))
    d = ImageDraw.Draw(layer)
    white = (255, 255, 255, 255)
    pen = _stroke(canvas, detail)
    grid = max(2, int(round(pen * (0.72 if detail < 2 else 0.55))))

    def q(x, y):
        return (x * canvas, y * canvas)

    def cap(pt, radius=None):
        r = pen * 0.48 if radius is None else radius
        d.ellipse((pt[0] - r, pt[1] - r, pt[0] + r, pt[1] + r), fill=white)

    # Short handle, up and to the right of the basket.
    handle = [q(0.80, 0.30), q(0.80, 0.175), q(0.875, 0.145)]
    d.line(handle, fill=white, width=pen, joint="curve")
    cap(handle[-1])

    # Basket. Left wall leans in; right wall stays upright and continues to the rail.
    basket = [q(0.20, 0.30), q(0.76, 0.30), q(0.76, 0.56), q(0.25, 0.56)]
    d.line(basket + [basket[0]], fill=white, width=pen, joint="curve")

    if detail >= 1:
        d.line([q(0.22, 0.43), q(0.74, 0.43)], fill=white, width=grid)
    if detail >= 2:
        d.line([q(0.23, 0.365), q(0.74, 0.365)], fill=white, width=grid)
        d.line([q(0.23, 0.495), q(0.74, 0.495)], fill=white, width=grid)
        for x0, x1 in ((0.36, 0.355), (0.50, 0.495), (0.63, 0.635)):
            d.line([q(x0, 0.32), q(x1, 0.545)], fill=white, width=grid)

    # Right post and lower rail.
    d.line([q(0.76, 0.56), q(0.76, 0.68), q(0.28, 0.68)], fill=white, width=pen, joint="curve")

    wheel = canvas * (0.062 if detail == 0 else 0.052)
    for x in (0.34, 0.64):
        cx, cy = q(x, 0.80)
        d.rounded_rectangle((cx - wheel, cy - wheel, cx + wheel, cy + wheel),
                            radius=wheel * 0.35, fill=white)
    return layer


def _plate_row(size, y):
    """One plate colour. Top is the dark red of the chosen mark, bottom the bright red."""
    t = 0 if size <= 1 else y / (size - 1)
    return _mix((146, 5, 12), (212, 36, 43), t)


def _small_mark(size):
    """16–32px shell drawn on the pixel grid.

    A downscaled outline closes up at these sizes: the basket becomes a white slab.
    Each shell is drawn here with a 1px or 2px stroke so the grid, rail and wheels stay open.
    """
    im = Image.new("RGBA", (size, size), (0, 0, 0, 0))
    px = im.load()
    for y in range(size):
        colour = _plate_row(size, y)
        for x in range(size):
            px[x, y] = colour

    white = (255, 255, 255, 255)

    def plot(x, y):
        if 0 <= x < size and 0 <= y < size:
            px[x, y] = white

    def hline(x0, x1, y, thick=1):
        for t in range(thick):
            for x in range(min(x0, x1), max(x0, x1) + 1):
                plot(x, y + t)

    def vline(x, y0, y1, thick=1):
        for t in range(thick):
            for y in range(min(y0, y1), max(y0, y1) + 1):
                plot(x + t, y)

    if size <= 16:
        # Handle, open basket, one shelf, rail, two wheels.
        plot(12, 2); plot(13, 2); plot(12, 3)
        hline(3, 11, 4)
        vline(3, 4, 8)
        vline(11, 4, 10)
        hline(4, 11, 8)
        hline(4, 10, 6)
        plot(6, 5); plot(8, 5); plot(6, 7); plot(8, 7)
        hline(4, 11, 10)
        hline(5, 6, 12); hline(5, 6, 13)
        hline(9, 10, 12); hline(9, 10, 13)
        return im

    if size <= 20:
        plot(15, 2); plot(16, 2); plot(15, 3); plot(14, 4)
        hline(3, 14, 5)
        vline(3, 5, 11)
        vline(14, 5, 13)
        hline(4, 14, 11)
        hline(4, 13, 8)
        for x in (6, 9, 12):
            vline(x, 6, 10)
        hline(4, 14, 13)
        hline(6, 7, 15); hline(6, 7, 16)
        hline(11, 12, 15); hline(11, 12, 16)
        return im

    if size <= 24:
        plot(19, 3); plot(20, 3); plot(19, 4); plot(18, 5)
        hline(4, 18, 6)
        vline(4, 6, 10)
        plot(5, 11); plot(5, 12); plot(5, 13)
        vline(18, 6, 16)
        hline(5, 18, 13)
        hline(5, 17, 8)
        hline(5, 17, 11)
        for x in (8, 11, 14):
            vline(x, 7, 12)
        hline(6, 18, 16)
        for y in (18, 19, 20):
            hline(6, 8, y)
            hline(14, 16, y)
        return im

    # 32px taskbar shell: 2px outline, 1px grid.
    plot(25, 3); plot(26, 3); plot(27, 3)
    plot(25, 4); plot(26, 4)
    plot(24, 5); plot(25, 5)
    hline(5, 24, 7, 2)
    vline(5, 7, 13, 2)
    vline(6, 14, 18, 2)
    vline(23, 7, 22, 2)
    hline(7, 24, 17, 2)
    hline(7, 22, 11)
    hline(7, 22, 14)
    for x in (10, 14, 18):
        vline(x, 9, 16)
    hline(8, 24, 21, 2)
    for y in range(24, 28):
        hline(8, 11, y)
        hline(18, 21, y)
    return im


def app_mark(size, *, simple=False):
    """Full-bleed Windows app mark: red tile and the white outline cart.

    ``simple`` is kept for callers; detail is chosen from ``size``.
    Shells up to 32px are painted on the pixel grid. Larger shells use the smooth cart.
    """
    del simple
    if size <= 32:
        return _small_mark(size if size >= 16 else 16)
    detail = _app_detail(size)
    scale = 8 if size <= 64 else 4
    canvas = size * scale
    plate = _draw_app_plate(canvas)
    cart = _draw_app_cart(canvas, detail)
    im = Image.alpha_composite(plate, cart)
    return im.resize((size, size), Image.Resampling.LANCZOS)


def _write_ico(path, frames):
    """Write a Vista+ ICO with one PNG frame per size. Avoids Pillow's ICO packer."""
    blobs = []
    for im in frames:
        buf = io.BytesIO()
        im.save(buf, format="PNG")
        blobs.append((im.size[0], buf.getvalue()))
    count = len(blobs)
    offset = 6 + 16 * count
    entries = bytearray()
    data = bytearray()
    for sz, blob in blobs:
        w = 0 if sz >= 256 else sz
        entries += struct.pack("<BBBBHHII", w, w, 0, 0, 1, 32, len(blob), offset)
        data += blob
        offset += len(blob)
    with open(path, "wb") as f:
        f.write(struct.pack("<HHH", 0, 1, count))
        f.write(entries)
        f.write(data)


def write_app_icons():
    """Write Assets/logo.png (window / WPF Icon) and Assets/app.ico (EXE ApplicationIcon).

    WPF BitmapImage on an .ico often picks the 16x16 frame, which makes the taskbar icon tiny
    and blurry. Window.Icon must use the PNG; the multi-size ICO is for the compiled EXE and
    for NativeAppIcon, which asks Windows for the DPI-matched frame.
    """
    assets = os.path.normpath(os.path.join(OUT, ".."))
    os.makedirs(assets, exist_ok=True)
    logo = app_mark(256)
    logo_path = os.path.join(assets, "logo.png")
    logo.save(logo_path, format="PNG")

    # Windows shell sizes: title bar, taskbar at 100–200% DPI, Start, Alt+Tab, Explorer.
    ico_sizes = (16, 20, 24, 32, 40, 48, 64, 96, 128, 256)
    frames = [app_mark(sz) for sz in ico_sizes]
    ico_path = os.path.join(assets, "app.ico")
    _write_ico(ico_path, frames)
    return logo_path, ico_path, ico_sizes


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


def t_shift(bg, lines):
    """Stacked number rows with one red (the missing one) and an arrow each way."""
    im = tile(bg); d = ImageDraw.Draw(im)
    for i, y in enumerate((0.20, 0.35, 0.50, 0.65, 0.80)):
        d.line((*P(0.14, y), *P(0.62, y)), fill=rgb(RED if i in lines else "#1A1A1A"), width=SS * 6)
    d.line((*P(0.80, 0.22), *P(0.80, 0.78)), fill=rgb("#1A1A1A"), width=SS * 6)
    d.polygon([P(0.80, 0.90), P(0.70, 0.70), P(0.90, 0.70)], fill=rgb("#1A1A1A"))
    d.polygon([P(0.80, 0.10), P(0.70, 0.30), P(0.90, 0.30)], fill=rgb("#1A1A1A"))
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


def t_book_to_invoice():
    """Advance Booking to invoice: a document with a tick."""
    im = tile("#C8DE1A"); d = ImageDraw.Draw(im)
    _doc(d, 0.18, 0.14, 0.68, 0.84, 4, colours=("#555555", "#B8101C"))
    check_mark(d, 0.42, 0.44, 0.90, 0.84, "#111111", 0.09)
    return im


def t_book_cancel():
    im = tile("#E5B620"); d = ImageDraw.Draw(im)
    for x0, x1 in ((0.28, 0.72), (0.72, 0.28)):
        _L(d, [(x0, 0.28), (x1, 0.72)], WHITE, 0.14)
    return im


def sales_invoice_tiles():
    return {
        # Sales Invoice Manager, in tool bar order
        "sim_view": t_view(),
        "sim_cancel": t_cancel(),
        "sim_book_invoice": t_book_to_invoice(),
        "sim_book_cancel": t_book_cancel(),
        "sim_delivered": t_truck("#9FE0D4", "check"),
        "sim_not_delivered": t_truck("#9FE0D4", "cross"),
        "sim_print": t_print("#6E6E6E", WHITE, "#6E6E6E"),
        "sim_print_estimate": t_print(RED, WHITE, RED),
        "sim_print_challan": t_print("#C8DE1A", BLACK, "#C8DE1A"),
        "sim_clone": t_clone(),
        "sim_delete": t_delete(),
        "sim_edit": t_edit(),
        "sim_missing": t_missing(),
        "mn_previous_next": t_book_to_invoice(),
        "mn_shift_one": t_shift("#F5C518", (2,)),
        "mn_shift_all": t_shift("#9FE0D4", (1, 2, 3)),
        "mn_make_invoice": t_edit(),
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


def t_doc_invert(bg, paper):
    """Invert Invoice Selection (behaviour_map/15 tile 5): a ticked and a crossed line with a two-way arrow (original drawing)."""
    im = tile(bg); d = ImageDraw.Draw(im)
    plain_doc(d, 0.16, 0.14, 0.66, 0.86, paper)
    check_mark(d, 0.24, 0.24, 0.50, 0.44, RED, 0.06)
    cross_mark(d, 0.26, 0.56, 0.48, 0.76, BLACK, 0.06)
    c = rgb("#1F5FBF"); w = int(S * 0.06)
    d.line((*P(0.80, 0.28), *P(0.80, 0.72)), fill=c, width=w)
    d.polygon([P(0.70, 0.34), P(0.80, 0.18), P(0.90, 0.34)], fill=c)
    d.polygon([P(0.70, 0.66), P(0.80, 0.82), P(0.90, 0.66)], fill=c)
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
        "rp_invert": t_doc_invert("#F7C98B", "#FFFFFF"),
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
                     ("11_spot_discount.png", "pn_spot_off.png"), ("12_cancel_spot.png", "pn_cancel_spot_off.png"),
                     # Daily Sales Drill Down tiles (live_parity/D2-002): the billing invoice / return tiles, grey when off
                     ("05_sales_invoice.png", "05_sales_invoice_off.png"), ("06_sales_return.png", "06_sales_return_off.png")):
        if os.path.exists(os.path.join(OUT, src)):
            finish(greyed(load(src)), dst)
    customers = os.path.join(OUT, "..", "Customers")
    os.makedirs(customers, exist_ok=True)
    customer_picture().resize((128, 128), Image.LANCZOS).save(os.path.join(customers, "person.png"))
    return tiles


def purchase_return_tiles():
    """Purchase Return Details and Purchase Returns (live original, log E-109): each with its _off copy."""
    t = {}
    im, d = _tt("#7FE3D6"); _table(d, "#F47A20", "#FFF1E2", "up"); t["pr_upload"] = im
    im, d = _tt("#C9C9C9"); _table(d, "#9E1B1B", "#FFFFFF", "check"); t["pr_template"] = im
    im, d = _tt("#F79CC0"); text_mark(d, (0.36, 0.36), "%", 0.40, "#111111")
    arrow_arc(d, S * 0.60, S * 0.60, S * 0.20, 300, 120, S * 0.07, rgb("#111111")); t["pr_discount"] = im
    im, d = _tt("#8FF0E4"); _R(d, 0.26, 0.16, 0.76, 0.86, "#FFFFFF", "#111111", 5)
    check_mark(d, 0.36, 0.34, 0.68, 0.68, "#D7262E", 0.08); t["pr_to_draft"] = im
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    return t


# ---------------------------------------------------------------------------------------------
# Set-Up hub tiles (mode: setup). One tile per Set-Up function (su_{id}.png, ids from
# Models/SetUpModule.cs) plus the search and reorder tiles. Rounder than the tool strip tiles,
# in the background colours sampled from the reference screens, each with a simple redrawn
# pictogram. Shape-drawn only, so this mode runs on any OS: python -I make_icons.py setup
# ---------------------------------------------------------------------------------------------
def su_tile(color):
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    c = rgb(color)
    m, r = S * 0.03, S * 0.22
    d.rounded_rectangle((m, m + S * 0.012, S - m, S - m + S * 0.012), radius=r, fill=(0, 0, 0, 60))   # soft drop
    d.rounded_rectangle((m, m, S - m, S - m), radius=r, fill=shade(c, 0.86))
    d.rounded_rectangle((m + S * 0.012, m + S * 0.010, S - m - S * 0.012, S - m - S * 0.022), radius=r * 0.92, fill=c)
    gloss = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    g = ImageDraw.Draw(gloss)
    g.rounded_rectangle((m + S * 0.04, m + S * 0.03, S - m - S * 0.04, S * 0.48), radius=r * 0.8, fill=(255, 255, 255, 46))
    gloss = gloss.filter(ImageFilter.GaussianBlur(S * 0.025))
    return Image.alpha_composite(im, gloss)


def _R(d, x0, y0, x1, y1, fill, outline=None, w=2, r=0):
    box = (*P(x0, y0), *P(x1, y1))
    if r:
        d.rounded_rectangle(box, radius=S * r, fill=rgb(fill) if fill else None,
                            outline=rgb(outline) if outline else None, width=SS * w)
    else:
        d.rectangle(box, fill=rgb(fill) if fill else None, outline=rgb(outline) if outline else None, width=SS * w)


def _E(d, x0, y0, x1, y1, fill, outline=None, w=2):
    d.ellipse((*P(x0, y0), *P(x1, y1)), fill=rgb(fill) if fill else None,
              outline=rgb(outline) if outline else None, width=SS * w)


def _G(d, pts, fill, outline=None):
    d.polygon([P(x, y) for x, y in pts], fill=rgb(fill) if fill else None, outline=rgb(outline) if outline else None)


def _L(d, pts, colour, w=0.05):
    d.line([c for x, y in pts for c in P(x, y)], fill=rgb(colour), width=int(S * w), joint="curve")


def _A(d, x0, y0, x1, y1, colour, w=0.07):
    straight_arrow(d, S * x0, S * y0, S * x1, S * y1, S * w, rgb(colour))


def _factory(d, roof="#F09A1C", body="#F4B63A", fire="#E2231A"):
    _G(d, [(0.14, 0.78), (0.14, 0.46), (0.30, 0.56), (0.30, 0.46), (0.46, 0.56), (0.46, 0.46), (0.62, 0.56),
           (0.62, 0.30), (0.74, 0.30), (0.74, 0.56), (0.86, 0.56), (0.86, 0.78)], body, "#A0600E")
    for x in (0.20, 0.36, 0.52):
        _G(d, [(x, 0.72), (x + 0.04, 0.60), (x + 0.08, 0.72)], fire)
    _R(d, 0.12, 0.76, 0.88, 0.82, "#C05A10")


def _doc(d, x0, y0, x1, y1, lines=4, paper="#FFFFFF", ink="#333333", colours=None):
    _R(d, x0, y0, x1, y1, paper, "#555555", 2, 0.02)
    step = (y1 - y0 - 0.12) / lines
    for i in range(lines):
        y = y0 + 0.08 + i * step
        c = colours[i % len(colours)] if colours else ink
        _R(d, x0 + 0.06, y, x1 - 0.06 - (0.08 if i % 2 else 0), y + step * 0.42, c)


def _pencil(d, x0, y0, x1, y1, body="#2D7FD8", w=0.07):
    _L(d, [(x0, y0), (x1, y1)], body, w)
    ang = math.atan2(y1 - y0, x1 - x0)
    tx, ty = x0 - math.cos(ang) * 0.06, y0 - math.sin(ang) * 0.06
    nx, ny = -math.sin(ang) * w / 2, math.cos(ang) * w / 2
    _G(d, [(tx, ty), (x0 + nx, y0 + ny), (x0 - nx, y0 - ny)], "#222222")


def _clock(d, cx, cy, r, face="#FFFFFF", rim="#222222", hands="#222222"):
    _E(d, cx - r, cy - r, cx + r, cy + r, face, rim, 5)
    _L(d, [(cx, cy - r * 0.62), (cx, cy), (cx + r * 0.5, cy)], hands, 0.05)


def _person(d, cx, cy, s, shirt="#2D7FD8", skin="#F1C9A5", hair="#3A2A1E"):
    bust(d, cx, cy, s, skin, hair, shirt)


def _house(d, roof="#E2231A", wall="#F2E6C2", door="#2D7FD8"):
    _G(d, [(0.50, 0.16), (0.88, 0.46), (0.12, 0.46)], roof)
    _R(d, 0.20, 0.44, 0.80, 0.80, wall, "#555555")
    _R(d, 0.44, 0.58, 0.58, 0.80, door)


def _bars(d, x0, y1, colours, w=0.10, heights=(0.22, 0.34, 0.28, 0.44)):
    for i, c in enumerate(colours):
        x = x0 + i * (w + 0.03)
        _R(d, x, y1 - heights[i % len(heights)], x + w, y1, c)


def _cheque(d, x0, y0, x1, y1):
    _R(d, x0, y0, x1, y1, "#FFFFFF", "#444444", 3, 0.02)
    _R(d, x0 + 0.06, y0 + 0.08, x0 + 0.20, y0 + 0.11, "#222222")
    _R(d, x0 + 0.06, y0 + 0.15, x0 + 0.20, y0 + 0.18, "#222222")
    _R(d, x0 + 0.26, y0 + 0.07, x0 + 0.34, y0 + 0.19, None, "#222222", 3)


def _scroll(d, paper="#FFFFFF"):
    _R(d, 0.26, 0.20, 0.72, 0.76, paper, "#999999", 2)
    _E(d, 0.20, 0.66, 0.36, 0.84, paper, "#999999", 2)
    _E(d, 0.64, 0.14, 0.80, 0.30, paper, "#999999", 2)


def su_icon(mid):
    """Pictogram tile for one Set-Up function (redrawn, not copied)."""
    spec = SU_COLOURS[mid]
    im = su_tile(spec)
    d = ImageDraw.Draw(im)
    if mid == "items":
        cart(d, "#333333", items=True)
    elif mid == "grn":
        truck(d)
    elif mid == "manage_stock":
        _L(d, [(0.20, 0.18), (0.30, 0.18), (0.30, 0.78), (0.74, 0.78)], "#3A3A3A", 0.05)
        _E(d, 0.24, 0.74, 0.36, 0.86, "#3A3A3A")
        _R(d, 0.38, 0.30, 0.60, 0.52, "#E9A23B", "#8A5A12")
        _R(d, 0.38, 0.52, 0.70, 0.76, "#F0B24A", "#8A5A12")
        _R(d, 0.48, 0.60, 0.58, 0.64, "#E2231A")
    elif mid == "transfer_stock":
        _R(d, 0.30, 0.16, 0.66, 0.40, "#F0B24A", "#8A5A12")
        _R(d, 0.34, 0.40, 0.70, 0.62, "#E9A23B", "#8A5A12")
        _A(d, 0.50, 0.58, 0.50, 0.88, RED, 0.09)
    elif mid == "cash_registers":
        register(d)
    elif mid == "sales_invoices":
        _doc(d, 0.24, 0.16, 0.74, 0.84, 4, colours=("#E86A1A", "#2D7FD8"))
        _pencil(d, 0.56, 0.62, 0.86, 0.18, "#2D7FD8")
    elif mid == "customers":
        _person(d, 0.36, 0.36, 0.95, "#2D7FD8")
        _person(d, 0.62, 0.42, 0.95, "#E2231A")
    elif mid == "receive_payments":
        coin_pile(d, [(0.42, 0.78, 3, 0.20), (0.62, 0.84, 3, 0.18)])
        _A(d, 0.50, 0.12, 0.50, 0.48, RED, 0.10)
    elif mid == "suppliers":
        _factory(d)
    elif mid == "make_payments":
        _factory(d)
        _A(d, 0.38, 0.22, 0.86, 0.22, RED, 0.07)
    elif mid == "business_location":
        _house(d, "#E05A7A", "#F4F4F4", "#2D7FD8")
        _R(d, 0.26, 0.52, 0.40, 0.62, "#88C8F0")
    elif mid == "employees":
        _person(d, 0.50, 0.32, 1.25, "#2D7FD8")
    elif mid == "sales_returns":
        cart(d, "#333333", fill="#FFFFFF")
        no_entry(d, 0.24, 0.24, 0.12)
    elif mid == "access_rights":
        _L(d, [(0.32, 0.48), (0.32, 0.30), (0.52, 0.30), (0.52, 0.48)], "#DDDDDD", 0.06)
        _R(d, 0.22, 0.46, 0.62, 0.80, "#F2A93B", "#8A5A12", 2, 0.03)
        _E(d, 0.58, 0.28, 0.80, 0.50, "#F5C518", "#8A6408", 3)
        _L(d, [(0.64, 0.48), (0.56, 0.84)], "#F5C518", 0.07)
    elif mid == "reports":
        _scroll(d)
        _R(d, 0.34, 0.32, 0.62, 0.35, "#999999"); _R(d, 0.34, 0.42, 0.62, 0.45, "#999999")
    elif mid == "barcode_printing":
        _R(d, 0.18, 0.30, 0.70, 0.66, "#FFFFFF", "#333333", 2)
        for i, w in enumerate((3, 1, 2, 1, 3, 2, 1, 3, 1, 2)):
            x = 0.22 + i * 0.045
            _R(d, x, 0.36, x + 0.008 * w, 0.60, "#111111")
        _G(d, [(0.62, 0.40), (0.84, 0.30), (0.84, 0.66), (0.62, 0.56)], "#222222")
    elif mid == "warehouses":
        _G(d, [(0.12, 0.42), (0.50, 0.20), (0.88, 0.42)], "#E2231A")
        _R(d, 0.18, 0.42, 0.82, 0.78, "#F2D45C", "#555555")
        _R(d, 0.40, 0.56, 0.60, 0.78, "#5A5A5A")
    elif mid == "item_locations":
        _E(d, 0.30, 0.16, 0.70, 0.56, "#E2231A")
        _G(d, [(0.32, 0.44), (0.68, 0.44), (0.50, 0.86)], "#E2231A")
        _E(d, 0.44, 0.28, 0.56, 0.40, "#FFFFFF")
    elif mid == "cheques":
        _cheque(d, 0.14, 0.30, 0.80, 0.66)
        _pencil(d, 0.56, 0.70, 0.86, 0.30, "#333333", 0.05)
    elif mid == "transfer_cash":
        register(d, 0.0, 0.05, 0.78)
        _A(d, 0.70, 0.18, 0.30, 0.18, "#333333", 0.06)
        _A(d, 0.30, 0.86, 0.70, 0.86, "#333333", 0.06)
    elif mid == "financial_accounts":
        coin_pile(d, [(0.50, 0.80, 4, 0.26)])
    elif mid == "financial_transactions":
        coin_pile(d, [(0.44, 0.84, 5, 0.24)])
        arrow_arc(d, S * 0.62, S * 0.56, S * 0.18, 300, 80, S * 0.06, rgb(RED))
    elif mid == "sortings":
        _L(d, [(0.50, 0.30), (0.26, 0.62)], "#333333", 0.025); _L(d, [(0.50, 0.30), (0.50, 0.66)], "#333333", 0.025)
        _L(d, [(0.50, 0.30), (0.74, 0.62)], "#333333", 0.025)
        for (x, y, c) in ((0.50, 0.26, "#9B2D96"), (0.40, 0.26, "#E2231A"), (0.60, 0.26, "#2D7FD8"),
                          (0.24, 0.66, "#E2231A"), (0.34, 0.70, "#E2231A"), (0.50, 0.68, "#F5C518"),
                          (0.70, 0.68, "#FFFFFF"), (0.80, 0.68, "#FFFFFF")):
            _E(d, x - 0.06, y - 0.06, x + 0.06, y + 0.06, c, "#333333", 1)
    elif mid == "categories":
        _R(d, 0.30, 0.16, 0.46, 0.32, "#111111")
        _L(d, [(0.38, 0.32), (0.38, 0.72), (0.52, 0.72)], "#111111", 0.03)
        _L(d, [(0.38, 0.50), (0.52, 0.50)], "#111111", 0.03)
        _R(d, 0.52, 0.42, 0.66, 0.58, "#111111"); _R(d, 0.52, 0.64, 0.66, 0.80, "#111111")
    elif mid == "reorder_manager":
        arrow_arc(d, S * 0.5, S * 0.5, S * 0.26, 200, 340, S * 0.10, rgb("#3A9A1A"))
        arrow_arc(d, S * 0.5, S * 0.5, S * 0.26, 20, 160, S * 0.10, rgb("#3A9A1A"))
    elif mid == "stock_transactions":
        _R(d, 0.40, 0.28, 0.66, 0.52, "#F0B24A", "#8A5A12")
        _R(d, 0.44, 0.52, 0.74, 0.76, "#E9A23B", "#8A5A12")
        _L(d, [(0.30, 0.20), (0.30, 0.78)], "#333333", 0.04)
        arrow_arc(d, S * 0.34, S * 0.56, S * 0.16, 90, 250, S * 0.06, rgb(RED))
    elif mid == "stock_ledger":
        _R(d, 0.22, 0.18, 0.78, 0.82, "#FFFFFF", "#888888", 2)
        _bars(d, 0.28, 0.76, ("#E2231A", "#2D7FD8", "#2D7FD8", "#E2231A"), 0.10, (0.20, 0.34, 0.26, 0.30))
    elif mid == "purchase_orders":
        _R(d, 0.24, 0.16, 0.76, 0.84, "#FFFFFF", "#333333", 2)
        for i in range(4):
            y = 0.26 + i * 0.14
            check_mark(d, 0.30, y, 0.40, y + 0.07, "#222222", 0.025)
            _R(d, 0.46, y + 0.02, 0.70, y + 0.05, "#222222")
    elif mid == "purchase_returns":
        truck(d, box="#FFFFFF")
        no_entry(d, 0.80, 0.24, 0.10)
    elif mid == "credit_card_slips":
        card(d, 0.14, 0.26, 0.86, 0.72, "#FFFFFF", "#2D7FD8")
        text_mark(d, (0.50, 0.55), "VISA", 0.14, "#1A3A8A")
    elif mid == "measuring_units":
        d.polygon([P(0.30, 0.18), P(0.44, 0.12), P(0.72, 0.80), P(0.58, 0.86)], fill=rgb("#FFFFFF"), outline=rgb("#333333"))
        for i in range(6):
            t = 0.2 + i * 0.11
            x, y = 0.30 + (0.58 - 0.30) * t, 0.18 + (0.86 - 0.18) * t
            _L(d, [(x + 0.02, y - 0.01), (x + 0.08, y - 0.035)], "#333333", 0.015)
    elif mid == "customer_groups":
        _person(d, 0.34, 0.28, 0.75, "#2D7FD8"); _person(d, 0.62, 0.30, 0.75, "#2D7FD8")
        _person(d, 0.48, 0.52, 0.80, "#E2231A")
    elif mid == "offers":
        sticker(d, rgb("#F5C518"), rgb("#C8961A"), 24, 0.33, 0.29)
        text_mark(d, (0.50, 0.50), "OFFER", 0.14, "#8A1010")
    elif mid == "tax_management":
        text_mark(d, (0.50, 0.50), "%", 0.62, "#E2231A")
    elif mid == "banks":
        _G(d, [(0.50, 0.16), (0.84, 0.38), (0.16, 0.38)], "#111111")
        for x in (0.24, 0.42, 0.60):
            _R(d, x, 0.44, x + 0.12, 0.70, "#111111")
        _R(d, 0.16, 0.74, 0.84, 0.82, "#111111")
    elif mid == "bank_accounts":
        _R(d, 0.16, 0.24, 0.84, 0.50, "#BFEFE8", "#333333", 2, 0.06)
        text_mark(d, (0.50, 0.37), "123456", 0.12, "#111111")
        text_mark(d, (0.72, 0.68), "#", 0.26, "#444444")
    elif mid == "daily_sales":
        _R(d, 0.22, 0.14, 0.78, 0.86, "#FFFFFF", "#333333", 3)
        _R(d, 0.40, 0.24, 0.60, 0.30, "#E2231A")
        for i in range(4):
            _R(d, 0.32, 0.40 + i * 0.10, 0.68, 0.44 + i * 0.10, "#333333")
    elif mid == "profit_loss":
        _L(d, [(0.14, 0.72), (0.32, 0.50), (0.46, 0.62), (0.66, 0.36), (0.84, 0.22)], "#FFFFFF", 0.07)
        _L(d, [(0.14, 0.80), (0.30, 0.62), (0.46, 0.72), (0.62, 0.50), (0.82, 0.30)], "#E2231A", 0.06)
        _A(d, 0.70, 0.30, 0.86, 0.16, "#E2231A", 0.06)
    elif mid == "document_notes":
        _R(d, 0.18, 0.22, 0.82, 0.78, "#E8F6FF", "#3A7AA8", 3, 0.03)
        for i in range(4):
            _L(d, [(0.24, 0.32 + i * 0.12), (0.76, 0.32 + i * 0.12)], "#9FC7E2", 0.012)
        _pencil(d, 0.42, 0.66, 0.78, 0.22, "#FFFFFF", 0.09)
    elif mid == "settings":
        _L(d, [(0.36, 0.20), (0.36, 0.84)], "#E2231A", 0.10)
        _R(d, 0.32, 0.16, 0.40, 0.42, "#3A3A3A")
        _L(d, [(0.64, 0.36), (0.64, 0.84)], "#B8B8B8", 0.09)
        _E(d, 0.52, 0.14, 0.76, 0.38, "#B8B8B8"); _R(d, 0.60, 0.12, 0.68, 0.28, SU_COLOURS["settings"])
    elif mid == "estimates":
        _doc(d, 0.20, 0.16, 0.74, 0.80, 5, ink="#222222")
        _E(d, 0.56, 0.58, 0.84, 0.86, "#222222", "#FFFFFF", 3)
        check_mark(d, 0.62, 0.66, 0.78, 0.78, "#FFFFFF", 0.04)
    elif mid == "deliveries":
        truck(d, box="#2D7FD8")
        check_mark(d, 0.18, 0.18, 0.44, 0.38, "#36A84A", 0.07)
    elif mid == "sms":
        _R(d, 0.30, 0.36, 0.84, 0.74, "#FFFFFF", "#1A3A8A", 5)
        _L(d, [(0.30, 0.36), (0.57, 0.58), (0.84, 0.36)], "#1A3A8A", 0.04)
        _R(d, 0.16, 0.18, 0.36, 0.70, None, "#1A3A8A", 6, 0.04)
    elif mid == "databases":
        for i, c in enumerate(("#2D7FD8", "#5AA2EA", "#2D7FD8")):
            y = 0.20 + i * 0.16
            _R(d, 0.24, y + 0.04, 0.64, y + 0.18, c)
            _E(d, 0.24, y - 0.02, 0.64, y + 0.10, "#9CCBF5", "#1A5AA8", 1)
        arrow_arc(d, S * 0.62, S * 0.60, S * 0.16, 300, 100, S * 0.05, rgb("#FFFFFF"))
    elif mid == "access_requests":
        _person(d, 0.40, 0.30, 1.0, "#FFFFFF")
        _L(d, [(0.58, 0.58), (0.58, 0.48), (0.74, 0.48), (0.74, 0.58)], "#DDDDDD", 0.04)
        _R(d, 0.52, 0.56, 0.80, 0.82, "#F2A93B", "#8A5A12", 2, 0.02)
    elif mid == "schedules":
        _clock(d, 0.50, 0.54, 0.28, "#FFFFFF", "#5A2D9B", "#5A2D9B")
        _E(d, 0.20, 0.16, 0.36, 0.30, "#5A2D9B"); _E(d, 0.64, 0.16, 0.80, 0.30, "#5A2D9B")
    elif mid == "tax_structures":
        _R(d, 0.40, 0.16, 0.60, 0.34, "#5AB0F0", "#1A5AA8")
        _L(d, [(0.50, 0.34), (0.50, 0.50)], "#333333", 0.02); _L(d, [(0.26, 0.50), (0.74, 0.50)], "#333333", 0.02)
        for x, c in ((0.26, "#E2231A"), (0.50, "#36A84A"), (0.74, "#5AB0F0")):
            _L(d, [(x, 0.50), (x, 0.58)], "#333333", 0.02)
            _R(d, x - 0.10, 0.58, x + 0.10, 0.76, c, "#333333", 1)
    elif mid == "companies":
        _G(d, [(0.50, 0.16), (0.86, 0.50), (0.14, 0.50)], "#111111")
        _R(d, 0.24, 0.46, 0.76, 0.80, "#2E7D1E")
        _R(d, 0.44, 0.60, 0.56, 0.80, "#111111"); _R(d, 0.62, 0.22, 0.70, 0.36, "#111111")
    elif mid == "balance_sheet":
        _R(d, 0.22, 0.20, 0.78, 0.80, "#FFFFFF", "#1A3A8A", 2)
        _L(d, [(0.28, 0.24), (0.28, 0.74), (0.74, 0.74)], "#1A3A8A", 0.03)
        _bars(d, 0.34, 0.72, ("#1A3A8A",) * 4, 0.07, (0.14, 0.22, 0.30, 0.36))
        _A(d, 0.36, 0.48, 0.70, 0.28, "#1A3A8A", 0.03)
    elif mid == "collections":
        for (x0, y0, x1, y1) in ((0.18, 0.18, 0.42, 0.42), (0.82, 0.18, 0.58, 0.42), (0.18, 0.82, 0.42, 0.58), (0.82, 0.82, 0.58, 0.58)):
            _A(d, x0, y0, x1, y1, "#E2231A", 0.08)
    elif mid == "event_logs":
        _R(d, 0.20, 0.24, 0.80, 0.82, "#FFFFFF", "#222222", 5, 0.03)
        _R(d, 0.20, 0.24, 0.80, 0.36, "#222222")
        _L(d, [(0.32, 0.16), (0.32, 0.28)], "#222222", 0.04); _L(d, [(0.68, 0.16), (0.68, 0.28)], "#222222", 0.04)
        check_mark(d, 0.34, 0.46, 0.66, 0.72, "#222222", 0.06)
    elif mid == "price_lists":
        for i, c in enumerate(("#E2231A", "#2D7FD8", "#36A84A", "#9B2D96")):
            y = 0.22 + i * 0.13
            _R(d, 0.18, y, 0.28, y + 0.07, c); _R(d, 0.34, y, 0.82, y + 0.07, c)
        text_mark(d, (0.70, 0.80), "Rs.", 0.12, "#222222")
    elif mid == "time_token":
        _clock(d, 0.50, 0.50, 0.32, "#C9962A", "#5A3A0A", "#FFFFFF")
    elif mid == "credit_note":
        _factory(d)
        text_mark(d, (0.70, 0.22), "$$", 0.20, "#222222")
    elif mid == "supplier_cheque":
        _cheque(d, 0.14, 0.32, 0.80, 0.68)
        _pencil(d, 0.58, 0.58, 0.86, 0.18, "#333333", 0.05)
    elif mid == "graph":
        d.pieslice((*P(0.18, 0.18), *P(0.82, 0.82)), 270, 400, fill=rgb("#2D7FD8"))
        d.pieslice((*P(0.18, 0.18), *P(0.82, 0.82)), 40, 120, fill=rgb("#36A84A"))
        d.pieslice((*P(0.18, 0.18), *P(0.82, 0.82)), 120, 270, fill=rgb("#E2231A"))
        d.pieslice((*P(0.20, 0.14), *P(0.84, 0.78)), 250, 270, fill=rgb("#F5C518"))
    elif mid == "time_in_out":
        _E(d, 0.18, 0.18, 0.82, 0.82, "#111111")
        _L(d, [(0.50, 0.30), (0.50, 0.52), (0.66, 0.52)], "#FFFFFF", 0.06)
    elif mid == "drill_downs":
        _R(d, 0.16, 0.22, 0.84, 0.66, "#E8F6FF", "#1A3A8A", 5, 0.03)
        _R(d, 0.40, 0.66, 0.60, 0.74, "#1A3A8A"); _R(d, 0.30, 0.74, 0.70, 0.78, "#1A3A8A")
        _bars(d, 0.24, 0.58, ("#1A3A8A",) * 3, 0.05, (0.12, 0.18, 0.24))
        _E(d, 0.48, 0.30, 0.70, 0.52, None, "#1A3A8A", 5)
        _L(d, [(0.68, 0.50), (0.78, 0.60)], "#1A3A8A", 0.04)
    elif mid == "packages":
        _L(d, [(0.36, 0.34), (0.40, 0.18), (0.60, 0.18), (0.64, 0.34)], "#222222", 0.04)
        _R(d, 0.22, 0.32, 0.78, 0.82, "#E2231A", None, 2, 0.04)
        text_mark(d, (0.50, 0.58), "%", 0.30, "#FFFFFF")
    elif mid == "exchange_items":
        _G(d, [(0.18, 0.80), (0.36, 0.46), (0.54, 0.80)], "#2E7D1E")
        _R(d, 0.56, 0.18, 0.82, 0.44, "#E2231A")
        _A(d, 0.32, 0.40, 0.32, 0.18, "#222222", 0.04); _L(d, [(0.32, 0.20), (0.50, 0.20)], "#222222", 0.04)
        _A(d, 0.66, 0.52, 0.66, 0.74, "#222222", 0.04); _L(d, [(0.66, 0.72), (0.56, 0.72)], "#222222", 0.04)
    elif mid == "finance_agencies":
        for i in range(5):
            _R(d, 0.20, 0.30 + i * 0.10, 0.50, 0.37 + i * 0.10, "#2E6B1E", "#1A3A0A", 1)
        _E(d, 0.44, 0.44, 0.80, 0.80, "#3A9A2A", "#1A3A0A", 3)
        text_mark(d, (0.62, 0.62), "$", 0.24, "#FFFFFF")
    elif mid == "penalties":
        _G(d, [(0.50, 0.16), (0.86, 0.80), (0.14, 0.80)], "#F5C518", "#222222")
        _R(d, 0.46, 0.38, 0.54, 0.62, "#111111"); _E(d, 0.455, 0.67, 0.545, 0.76, "#111111")
    elif mid == "coupons":
        _R(d, 0.24, 0.20, 0.76, 0.80, None, "#B8202A", 4)
        cross_mark(d, 0.36, 0.38, 0.64, 0.66, "#B8202A", 0.04)
        _E(d, 0.34, 0.60, 0.44, 0.70, None, "#B8202A", 3); _E(d, 0.56, 0.60, 0.66, 0.70, None, "#B8202A", 3)
    elif mid == "appointments":
        _R(d, 0.20, 0.22, 0.80, 0.82, None, "#BFEFE8", 6, 0.05)
        _R(d, 0.20, 0.22, 0.80, 0.36, "#BFEFE8")
        text_mark(d, (0.50, 0.60), "25", 0.26, "#BFEFE8")
    elif mid == "dining_tables":
        _L(d, [(0.30, 0.40), (0.70, 0.40)], "#5A1A8A", 0.06)
        _L(d, [(0.40, 0.40), (0.36, 0.66)], "#5A1A8A", 0.05); _L(d, [(0.60, 0.40), (0.64, 0.66)], "#5A1A8A", 0.05)
        _L(d, [(0.16, 0.30), (0.20, 0.66), (0.30, 0.56), (0.30, 0.66)], "#5A1A8A", 0.05)
        _L(d, [(0.84, 0.30), (0.80, 0.66), (0.70, 0.56), (0.70, 0.66)], "#5A1A8A", 0.05)
    elif mid == "customer_receipts":
        _R(d, 0.28, 0.18, 0.72, 0.84, "#FFFFFF", "#333333", 2)
        for i in range(3):
            y = 0.30 + i * 0.16
            check_mark(d, 0.36, y, 0.50, y + 0.09, "#111111", 0.035)
            _R(d, 0.54, y + 0.03, 0.66, y + 0.06, "#111111")
    elif mid == "make_plans":
        _R(d, 0.22, 0.20, 0.70, 0.82, "#FFFFFF", "#333333", 3)
        _R(d, 0.36, 0.14, 0.56, 0.24, "#FFFFFF", "#333333", 3)
        for i in range(4):
            _R(d, 0.30, 0.34 + i * 0.10, 0.60, 0.37 + i * 0.10, "#333333")
        _R(d, 0.56, 0.60, 0.80, 0.84, "#FFFFFF", "#2E7D1E", 3)
        check_mark(d, 0.60, 0.64, 0.76, 0.80, "#2E7D1E", 0.04)
    elif mid == "customer_items":
        _R(d, 0.18, 0.24, 0.48, 0.52, "#F07A7A")
        _E(d, 0.50, 0.24, 0.80, 0.54, "#E2231A")
        _G(d, [(0.30, 0.82), (0.48, 0.46), (0.66, 0.82)], "#36A84A")
    elif mid == "data_movement":
        _R(d, 0.16, 0.36, 0.38, 0.62, "#FFFFFF", "#2D7FD8")
        text_mark(d, (0.27, 0.49), "A", 0.18, "#2D7FD8")
        _A(d, 0.40, 0.49, 0.56, 0.49, "#111111", 0.05)
        _R(d, 0.58, 0.16, 0.84, 0.84, "#FFFFFF", "#2D7FD8")
        text_mark(d, (0.71, 0.30), "A", 0.18, "#2D7FD8"); text_mark(d, (0.71, 0.50), "+", 0.18, "#2D7FD8")
        text_mark(d, (0.71, 0.70), "B", 0.18, "#2D7FD8")
    elif mid == "gift_cards":
        _R(d, 0.18, 0.30, 0.82, 0.70, "#D7262E", None, 2, 0.03)
        _R(d, 0.18, 0.46, 0.82, 0.52, "#F5C518"); _R(d, 0.50, 0.30, 0.56, 0.70, "#F5C518")
    elif mid == "make_break":
        for (x, y) in ((0.32, 0.36), (0.68, 0.36), (0.50, 0.58)):
            _G(d, [(x - 0.12, y), (x - 0.04, y - 0.10), (x + 0.04, y - 0.04), (x + 0.12, y - 0.10),
                   (x + 0.08, y + 0.08), (x, y + 0.12), (x - 0.08, y + 0.08)], "#FFFFFF")
        _A(d, 0.50, 0.74, 0.50, 0.86, "#FFFFFF", 0.04)
    elif mid == "loyalty_points":
        _G(d, [(0.36, 0.52), (0.26, 0.86), (0.40, 0.80), (0.48, 0.90), (0.50, 0.56)], "#C0202A")
        _G(d, [(0.64, 0.52), (0.74, 0.86), (0.60, 0.80), (0.52, 0.90), (0.50, 0.56)], "#C0202A")
        sticker(d, rgb("#F59A1C"), rgb("#C86A0A"), 20, 0.24, 0.21)
    elif mid == "notes":
        _R(d, 0.24, 0.20, 0.70, 0.82, "#FFFFFF", "#111111", 4, 0.02)
        for i in range(5):
            _E(d, 0.28 + i * 0.09, 0.15, 0.33 + i * 0.09, 0.24, "#111111")
        _pencil(d, 0.52, 0.72, 0.84, 0.36, "#111111", 0.08)
    elif mid == "labels":
        _R(d, 0.14, 0.36, 0.86, 0.62, "#FFFFFF", "#333333", 2)
        text_mark(d, (0.50, 0.49), "1212181", 0.13, "#111111")
    elif mid == "cr_sessions":
        register(d, -0.08, 0.06, 0.62)
        _E(d, 0.44, 0.14, 0.84, 0.54, None, "#9FD7E0", 5)
        _L(d, [(0.64, 0.22), (0.64, 0.34), (0.74, 0.34)], "#9FD7E0", 0.03)
    elif mid == "wish_lists":
        for i, c in enumerate(("#E040A0", "#2D7FD8", "#36A84A", "#E2231A")):
            y = 0.24 + i * 0.14
            check_mark(d, 0.18, y, 0.30, y + 0.08, c, 0.03)
            _R(d, 0.38, y + 0.02, 0.82, y + 0.07, c)
    elif mid == "transfer_data":
        _A(d, 0.80, 0.36, 0.20, 0.36, "#222222", 0.08)
        _A(d, 0.20, 0.64, 0.80, 0.64, "#222222", 0.08)
    elif mid == "advance_bookings":  # a calendar with a red arrow
        _R(d, 0.18, 0.24, 0.82, 0.82, WHITE, "#111111", 7, 0.05)
        _R(d, 0.18, 0.24, 0.82, 0.40, "#111111")
        for x in (0.34, 0.66):
            _L(d, [(x, 0.15), (x, 0.30)], "#111111", 0.07)
        _A(d, 0.32, 0.61, 0.72, 0.61, "#B8101C", 0.11)
    elif mid == "round_offs":
        for r, c in ((0.32, "#111111"), (0.24, SU_COLOURS["round_offs"]), (0.18, "#111111"), (0.11, SU_COLOURS["round_offs"]), (0.06, "#111111")):
            _E(d, 0.5 - r, 0.5 - r, 0.5 + r, 0.5 + r, c)
    return im


def su_search():
    im = su_tile("#BFE8F5"); d = ImageDraw.Draw(im)
    _L(d, [(0.56, 0.56), (0.82, 0.82)], "#1A3A8A", 0.12)
    _E(d, 0.16, 0.16, 0.64, 0.64, "#9CCBF5", "#1A5AA8", 12)
    return im


def su_reorder():
    im = su_tile("#D4E83A"); d = ImageDraw.Draw(im)
    _R(d, 0.16, 0.20, 0.64, 0.58, "#F7A823", "#B8202A", 6)
    _R(d, 0.36, 0.42, 0.84, 0.80, "#F07A5A", "#B8202A", 6)
    return im


SU_COLOURS = {
    "items": "#FCC506", "grn": "#FFC607", "manage_stock": "#A8F5EB", "transfer_stock": "#A8F5EB",
    "cash_registers": "#E3C394", "sales_invoices": "#F0CA8B", "customers": "#FFD3D9", "receive_payments": "#878785",
    "suppliers": "#BCBCBE", "make_payments": "#E3D3DD", "business_location": "#7AB4F4", "employees": "#CEF15F",
    "sales_returns": "#A7E2F0", "access_rights": "#757678", "reports": "#CB0D0F", "barcode_printing": "#DB1917",
    "warehouses": "#78F29B", "item_locations": "#CDF058", "cheques": "#E16BB9", "transfer_cash": "#D9F5AB",
    "financial_accounts": "#FFC50A", "financial_transactions": "#FFD63C", "sortings": "#54D441", "categories": "#ECD2F5",
    "reorder_manager": "#FCC700", "stock_transactions": "#A6F6ED", "stock_ledger": "#9EF6E6", "purchase_orders": "#C1DC01",
    "purchase_returns": "#77BAE7", "credit_card_slips": "#99E6F8", "measuring_units": "#FFD0D8", "customer_groups": "#F7F3A9",
    "offers": "#7FE003", "tax_management": "#C7C1C3", "banks": "#FFD0D8", "bank_accounts": "#ECD2F5",
    "daily_sales": "#7BBBF8", "profit_loss": "#6FFCA0", "document_notes": "#BCF0FE", "settings": "#FFC304",
    "estimates": "#F1B497", "deliveries": "#C6C0C2", "sms": "#A0E0EA", "databases": "#F79BA0",
    "access_requests": "#51D446", "schedules": "#A5CEE0", "tax_structures": "#FFC50A", "companies": "#ABF3EF",
    "balance_sheet": "#A8F5EB", "collections": "#A6F6ED", "event_logs": "#FEC6B9", "price_lists": "#A6F6ED",
    "time_token": "#FFDA13", "credit_note": "#A6F6ED", "supplier_cheque": "#EF9D85", "graph": "#D9F5AB",
    "time_in_out": "#D9F9BA", "drill_downs": "#66EDF0",
    "packages": "#6EECDE", "exchange_items": "#F8EBA8", "finance_agencies": "#62F0DC", "penalties": "#6EF0E0",
    "coupons": "#D6EE50", "appointments": "#404442", "dining_tables": "#FFC608", "customer_receipts": "#CFF052",
    "make_plans": "#A8F0E8", "customer_items": "#94F0FC", "data_movement": "#C6EC48", "gift_cards": "#A2F6E4",
    "make_break": "#64A806", "loyalty_points": "#D8D4D0", "notes": "#FCC40C", "labels": "#CB0D0F",
    "cr_sessions": "#3C403E", "wish_lists": "#A6F2E0", "transfer_data": "#B0EEE8", "round_offs": "#B0E0FA",
    "advance_bookings": "#BFE8F5",
}


def setup_tiles():
    written = {}
    for mid in SU_COLOURS:
        written[f"su_{mid}.png"] = su_icon(mid)
    written["su_search.png"] = su_search()
    written["su_reorder.png"] = su_reorder()
    for name, img in written.items():
        finish(img, name)
    products = os.path.join(OUT, "..", "Products")
    os.makedirs(products, exist_ok=True)
    no_image_picture().resize((128, 128), Image.LANCZOS).save(os.path.join(products, "no_image.png"))
    return written


def no_image_picture():
    """Stand-in product picture for items saved without one (Product.PicturePath)."""
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    _R(d, 0.10, 0.18, 0.90, 0.82, "#F2F2F2", "#B0B0B0", 4, 0.04)
    _G(d, [(0.18, 0.72), (0.40, 0.44), (0.56, 0.62), (0.66, 0.52), (0.82, 0.72)], "#C8C8C8")
    _E(d, 0.62, 0.26, 0.74, 0.38, "#C8C8C8")
    text_mark(d, (0.50, 0.90), "No Image", 0.10, "#9A9A9A")
    return im


# ---- Item Manager (im_), GRN Manager / New GRN (gr_) and picker (pk_) tool tiles: tool-strip style, each with _off ----
def _tt(bg):
    im = tile(bg); return im, ImageDraw.Draw(im)


def _tree_nodes(d, colours=("#7ED957", "#5AB0F0", "#F05A5A"), ink="#333333"):
    _R(d, 0.40, 0.14, 0.60, 0.32, colours[0], ink, 2)
    _L(d, [(0.50, 0.32), (0.50, 0.46)], ink, 0.025); _L(d, [(0.26, 0.46), (0.74, 0.46)], ink, 0.025)
    for x, c in ((0.26, colours[1]), (0.74, colours[2])):
        _L(d, [(x, 0.46), (x, 0.58)], ink, 0.025)
        _R(d, x - 0.10, 0.58, x + 0.10, 0.76, c, ink, 2)


def _table(d, header, cells, arrow=None):
    _R(d, 0.14, 0.18, 0.80, 0.82, cells, "#3A3A3A", 3)
    _R(d, 0.14, 0.18, 0.80, 0.34, header)
    for x in (0.36, 0.58):
        _L(d, [(x, 0.34), (x, 0.82)], "#3A3A3A", 0.012)
    for y in (0.50, 0.66):
        _L(d, [(0.14, y), (0.80, y)], "#3A3A3A", 0.012)
    if arrow == "up":
        _A(d, 0.72, 0.90, 0.72, 0.30, RED, 0.07)
    elif arrow == "down":
        _A(d, 0.72, 0.30, 0.72, 0.90, RED, 0.07)
    elif arrow == "check":
        check_mark(d, 0.50, 0.62, 0.74, 0.86, "#111111", 0.06)


def _boxes(d, x, y, s=1.0):
    for i, c in enumerate(("#D7262E", "#36A84A", "#2D7FD8")):
        _R(d, x + i * 0.09 * s, y - (0.10 + (i % 2) * 0.06) * s, x + (i * 0.09 + 0.08) * s, y, c)


def manager_tiles():
    t = {}
    t["im_add"] = t_plus("#4DAA2C")
    im, d = _tt("#9A9A9A"); check_mark(d, 0.24, 0.30, 0.78, 0.74, WHITE, 0.10); t["im_bom"] = im
    im, d = _tt("#2A2A2A"); _R(d, 0.14, 0.32, 0.86, 0.66, "#FFFFFF", "#888888", 2); text_mark(d, (0.50, 0.49), "3.50", 0.22, "#222222"); t["im_scale"] = im
    im, d = _tt("#C9C9C9")
    for (x, y) in ((0.50, 0.24), (0.26, 0.66), (0.50, 0.70), (0.74, 0.66)):
        if y > 0.3: _L(d, [(0.50, 0.24), (x, y)], "#777777", 0.025)
    for (x, y) in ((0.50, 0.24), (0.26, 0.66), (0.50, 0.70), (0.74, 0.66)):
        _E(d, x - 0.08, y - 0.08, x + 0.08, y + 0.08, "#E8E8E8", "#777777", 3)
    t["im_sort_def"] = im
    im, d = _tt("#D7262E")
    arrow_arc(d, S * 0.5, S * 0.5, S * 0.24, 200, 340, S * 0.09, rgb(WHITE)); arrow_arc(d, S * 0.5, S * 0.5, S * 0.24, 20, 160, S * 0.09, rgb(WHITE))
    t["im_assign_price"] = im
    for name, bg in (("im_purchase_price_history", "#3F9A1E"), ("im_sales_price_history", "#D7262E")):
        im, d = _tt(bg); _bars(d, 0.20, 0.82, ("#F5C518", "#2D7FD8", "#E2231A", "#2D7FD8"), 0.12, (0.42, 0.56, 0.48, 0.62))
        t[name] = im
    im, d = _tt("#9FE0D4"); _table(d, "#F47A20", "#FFFFFF", "up"); t["im_upload"] = im
    im, d = _tt("#C8DE1A"); _table(d, "#262626", "#F3E8A0", "down"); t["im_export"] = im
    im, d = _tt("#9FE0D4")
    _L(d, [(0.22, 0.16), (0.32, 0.16), (0.32, 0.76), (0.76, 0.76)], "#3A3A3A", 0.045); _E(d, 0.26, 0.74, 0.38, 0.86, "#3A3A3A")
    _R(d, 0.40, 0.32, 0.60, 0.52, "#F0B24A", "#8A5A12"); _R(d, 0.40, 0.52, 0.72, 0.74, "#E9A23B", "#8A5A12")
    t["im_show_stock"] = im
    im, d = _tt("#EEF07A")
    _boxes(d, 0.18, 0.40, 0.8); _boxes(d, 0.52, 0.82, 0.8)
    d.ellipse((*P(0.18, 0.34), *P(0.82, 0.70)), outline=rgb("#2E7D1E"), width=SS * 5)
    t["im_batch_detail"] = im
    im, d = _tt("#F5B21E"); _boxes(d, 0.14, 0.46, 1.0); _boxes(d, 0.50, 0.78, 1.0); t["im_item_group"] = im
    im, d = _tt("#5AA2EA"); coin_pile(d, [(0.44, 0.80, 4, 0.22)]); arrow_arc(d, S * 0.62, S * 0.62, S * 0.18, 300, 90, S * 0.06, rgb(RED)); t["im_change_price"] = im
    t["im_sales_history"] = t_cart("#C9C9C9", items=True)
    im, d = _tt("#EEF07A"); cart(d); arrow_arc(d, S * 0.56, S * 0.22, S * 0.10, 180, 20, S * 0.04, rgb("#333333")); t["im_sales_return_history"] = im
    t["im_purchase_history"] = t_truck("#9FE0D4", None, "#C9C9C9")
    im, d = _tt("#9FE0D4"); truck(d); no_entry(d, 0.26, 0.24, 0.11); t["im_purchase_return_history"] = im
    im, d = _tt("#C8DE1A"); _R(d, 0.24, 0.16, 0.76, 0.84, "#FFFFFF", "#333333", 2)
    for i in range(3):
        y = 0.28 + i * 0.18; check_mark(d, 0.30, y, 0.42, y + 0.08, "#222222", 0.03); _R(d, 0.48, y + 0.02, 0.70, y + 0.06, "#222222")
    t["im_po_history"] = im
    im, d = _tt("#7FB8F0"); _R(d, 0.20, 0.16, 0.80, 0.84, "#FFFFFF", "#333333", 3); _pencil(d, 0.40, 0.66, 0.74, 0.22, "#222222", 0.06); t["im_bulk_update"] = im
    im, d = _tt("#D7262E"); _R(d, 0.12, 0.36, 0.88, 0.64, "#FFFFFF", "#555555", 2); text_mark(d, (0.50, 0.50), "12121", 0.20, "#333333"); t["im_label"] = im
    im, d = _tt("#BFF3EE"); _R(d, 0.20, 0.16, 0.80, 0.84, "#FFFFFF", "#AAAAAA", 2)
    _bars(d, 0.28, 0.76, ("#2D7FD8", "#2D7FD8", "#7A6AD8"), 0.11, (0.24, 0.40, 0.32)); t["im_graph"] = im
    im, d = _tt("#C9C9C9")
    for (x0, y0, x1, y1) in ((0.14, 0.14, 0.40, 0.40), (0.86, 0.14, 0.60, 0.40), (0.14, 0.86, 0.40, 0.60), (0.86, 0.86, 0.60, 0.60)):
        _A(d, x0, y0, x1, y1, "#5A1A6A", 0.06)
    _E(d, 0.42, 0.42, 0.58, 0.58, "#5A1A6A"); t["im_merge"] = im
    im, d = _tt("#F8C8A8"); _tree_nodes(d); t["im_variants"] = im
    im, d = _tt("#D6EE50"); _tree_nodes(d); t["im_variant_groups"] = im
    im, d = _tt("#C9C9C9"); people(d, "#333333"); _bars(d, 0.56, 0.42, ("#E2231A", "#2D7FD8", "#2D7FD8"), 0.07, (0.10, 0.22, 0.16)); t["im_customer_prices"] = im
    im, d = _tt("#C9C9C9"); _table(d, "#8A1A1A", "#FFFFFF", "check"); t["im_expiry"] = im
    # Item Batch Manager > Update Batch details (live original, live_parity/D2-004): bars with a clock, aqua tile.
    im, d = _tt("#9FE0D4"); _bars(d, 0.16, 0.56, ("#C0392B", "#2D7FD8", "#2E9E3A"), 0.10, (0.24, 0.38, 0.30))
    _clock(d, 0.62, 0.62, 0.22, "#FFFFFF", "#222222", "#222222"); t["bm_update"] = im
    im, d = _tt("#7FE0D0"); _table(d, "#F47A20", "#FFFFFF", "up"); t["im_upload_pictures"] = im
    im, d = _tt("#9FE0D4")
    for (x, y, c) in ((0.18, 0.18, "#D7262E"), (0.52, 0.18, "#E040C0"), (0.18, 0.52, "#36A84A"), (0.52, 0.52, "#F47A20")):
        _R(d, x, y, x + 0.30, y + 0.30, c)
    t["im_tiles_view"] = im
    # Show List (picture view back to the grid): orange tile with a white table (live original, D668 p7).
    im, d = _tt("#F47A20"); _table(d, "#2D7FD8", "#FFFFFF"); t["im_list_view"] = im
    # GRN Manager
    im, d = _tt("#4DAA2C")
    for (cx, cy, s) in ((0.36, 0.38, 0.22), (0.66, 0.64, 0.20)):
        _R(d, cx - s * 0.28, cy - s, cx + s * 0.28, cy + s, WHITE); _R(d, cx - s, cy - s * 0.28, cx + s, cy + s * 0.28, WHITE)
    t["gr_add_advanced"] = im
    im, d = _tt("#F5C518"); _boxes(d, 0.16, 0.46, 0.8); _boxes(d, 0.16, 0.86, 0.8); check_mark(d, 0.50, 0.40, 0.86, 0.66, "#111111", 0.07); t["gr_template"] = im
    im, d = _tt("#9FE0D4"); truck(d, "check", "#BBBBBB"); t["gr_held"] = im
    im, d = _tt("#9FE0D4"); _factory(d); t["gr_pay_supplier"] = im
    im, d = _tt("#9B2D96"); _R(d, 0.22, 0.30, 0.78, 0.44, WHITE); _R(d, 0.22, 0.56, 0.78, 0.70, WHITE); t["gr_columns"] = im
    im, d = _tt("#F5A04A"); _pencil(d, 0.30, 0.74, 0.76, 0.26, "#FFFFFF", 0.13); t["gr_note"] = im
    # New GRN form
    t["gr_remove_item"] = t_cart("#9FE0D4", badge=True)
    im, d = _tt("#C9C9C9"); coin_pile(d, [(0.50, 0.80, 4, 0.24)]); t["gr_pick_held"] = im
    t["gr_from_invoice"] = t_cart("#C9C9C9")
    im, d = _tt("#C9C9C9"); _tree_nodes(d, ("#FFFFFF", "#FFFFFF", "#FFFFFF")); t["gr_variants_grey"] = im
    im, d = _tt("#D7262E"); _R(d, 0.16, 0.30, 0.66, 0.70, WHITE, "#333333", 2)
    for i, w in enumerate((3, 1, 2, 1, 3, 1, 2)):
        _R(d, 0.20 + i * 0.06, 0.36, 0.20 + i * 0.06 + 0.01 * w, 0.62, "#111111")
    _G(d, [(0.62, 0.40), (0.84, 0.30), (0.84, 0.70), (0.62, 0.60)], "#111111"); t["gr_barcode"] = im
    im, d = _tt("#F47A20"); _R(d, 0.40, 0.14, 0.86, 0.60, "#111111")
    text_mark(d, (0.63, 0.37), "123", 0.20, WHITE); arrow_arc(d, S * 0.34, S * 0.62, S * 0.16, 90, 300, S * 0.06, rgb(WHITE)); t["gr_renumber"] = im
    im, d = _tt("#C8DE1A"); _R(d, 0.26, 0.14, 0.74, 0.86, "#111111", None, 2, 0.04); _R(d, 0.32, 0.20, 0.68, 0.34, "#C8DE1A")
    for r in range(4):
        for c in range(3):
            _R(d, 0.33 + c * 0.12, 0.40 + r * 0.11, 0.41 + c * 0.12, 0.47 + r * 0.11, "#C8DE1A")
    t["gr_calculator"] = im
    # Create Excel Template for GRN (yellow table) and Upload Items for GRN (table with an up arrow), D651.
    im, d = _tt("#F5C518"); _table(d, "#2E8B3E", "#FFFFFF"); t["gr_excel_template"] = im
    im, d = _tt("#F5C518"); _table(d, "#2E8B3E", "#E6F4E8", "up"); t["gr_excel_upload"] = im
    t["gr_add_item"] = t_plus("#4DAA2C")
    im, d = _tt("#F5C518"); _tree_nodes(d); t["gr_variants"] = im
    im, d = _tt("#C9C9C9"); _G(d, [(0.18, 0.18), (0.18, 0.82), (0.82, 0.82)], "#F2F2F2", "#666666")
    _L(d, [(0.50, 0.20), (0.82, 0.20)], "#666666", 0.04); _L(d, [(0.24, 0.66), (0.40, 0.66)], "#666666", 0.04); _L(d, [(0.32, 0.58), (0.32, 0.74)], "#666666", 0.04)
    t["gr_unit_conversion"] = im
    im, d = _tt("#FBE6A0"); _bars(d, 0.22, 0.82, ("#E2231A", "#2D7FD8", "#9B2D96"), 0.08, (0.20, 0.30, 0.24))
    sticker(d, rgb("#E2231A"), rgb("#E2231A"), 14, 0.15, 0.11); t["gr_markup"] = im
    im, d = _tt("#F8B6D2"); text_mark(d, (0.36, 0.34), "%", 0.36, "#111111"); arrow_arc(d, S * 0.54, S * 0.56, S * 0.22, 300, 120, S * 0.06, rgb("#111111")); t["gr_discount_all"] = im
    im, d = _tt("#EEF07A"); text_mark(d, (0.28, 0.50), "$", 0.40, "#111111"); text_mark(d, (0.72, 0.50), "$", 0.40, "#111111"); _R(d, 0.47, 0.18, 0.53, 0.82, "#E2231A"); t["gr_sales_price_all"] = im
    t["gr_change_tax"] = percent_tile("#F2A3C9", "return")
    # Pickers (Tax Manager, Supplier Management, Manage Cash Register)
    t["pk_add_more"] = t["gr_add_advanced"]
    im, d = _tt("#F5B21E"); text_mark(d, (0.40, 0.56), "%", 0.44, "#111111"); _A(d, 0.76, 0.18, 0.76, 0.60, "#2D7FD8", 0.06); t["pk_tax_down"] = im
    im, d = _tt("#F5B21E"); text_mark(d, (0.40, 0.56), "%", 0.44, "#111111"); _A(d, 0.76, 0.60, 0.76, 0.18, "#E2231A", 0.06); t["pk_tax_up"] = im
    im, d = _tt("#7FE0D0"); text_mark(d, (0.44, 0.56), "%", 0.44, "#2D3A8A"); sticker(d, rgb("#E040A0"), rgb("#E040A0"), 10, 0.10, 0.07); t["pk_tax_structure"] = im
    im, d = _tt("#EEF07A"); _R(d, 0.24, 0.16, 0.72, 0.84, "#FFFFFF", "#333333", 4); t["pk_doc"] = im
    im, d = _tt("#C8DE1A"); _table(d, "#262626", "#F3E8A0", "down"); t["pk_export"] = im
    im, d = _tt("#7FB8F0"); _R(d, 0.16, 0.20, 0.84, 0.70, "#E0F0FF", "#1A3A8A", 3); check_mark(d, 0.30, 0.34, 0.54, 0.58, "#36A84A", 0.05)
    _R(d, 0.60, 0.48, 0.84, 0.80, "#F5C518", "#8A6408", 2); t["pk_ledger"] = im
    im, d = _tt("#F5B21E"); _R(d, 0.18, 0.28, 0.82, 0.74, "#E8D9A8", "#8A6408", 3); _L(d, [(0.18, 0.28), (0.50, 0.54), (0.82, 0.28)], "#8A6408", 0.03); t["pk_mail"] = im
    im, d = _tt("#9FE0D4"); truck(d); t["pk_supplier_grn"] = im
    im, d = _tt("#F5A04A"); truck(d, box="#F5C518"); t["pk_supplier_po"] = im
    im, d = _tt("#EEF07A"); _factory(d); text_mark(d, (0.70, 0.20), "$$", 0.16, "#111111"); t["pk_supplier_pay"] = im
    im, d = _tt("#C040C0"); _R(d, 0.30, 0.16, 0.38, 0.84, "#5A1A6A"); _A(d, 0.40, 0.50, 0.84, 0.50, "#FFFFFF", 0.09); t["pk_supplier_merge"] = im
    im, d = _tt("#7A7A7A"); register(d, 0, 0.02, 0.8); t["pk_register"] = im
    im, d = _tt("#7A7A7A"); _A(d, 0.18, 0.36, 0.82, 0.36, WHITE, 0.08); _A(d, 0.82, 0.64, 0.18, 0.64, WHITE, 0.08); t["pk_transfer"] = im
    im, d = _tt("#7A7A7A"); _G(d, [(0.30, 0.16), (0.70, 0.16), (0.70, 0.54), (0.50, 0.70), (0.30, 0.54)], "#F5C518", "#333333")
    t["pk_shift"] = im
    im, d = _tt("#7A7A7A"); _E(d, 0.18, 0.18, 0.82, 0.82, None, WHITE, 12); _L(d, [(0.30, 0.70), (0.70, 0.30)], WHITE, 0.08); t["pk_disable"] = im
    im, d = _tt("#F47A20"); _doc(d, 0.24, 0.14, 0.72, 0.86, 4, colours=("#2D7FD8", "#E2231A")); t["pk_register_txn"] = im
    t["pk_cart"] = t_cart("#9FE0D4", items=True)
    im, d = _tt("#F5C518"); _doc(d, 0.20, 0.16, 0.66, 0.84, 4, ink="#333333"); coin_pile(d, [(0.68, 0.84, 2, 0.14)]); t["pk_register_cash"] = im
    im, d = _tt("#F5C518"); _R(d, 0.18, 0.24, 0.82, 0.84, "#FFFFFF", "#111111", 4); _R(d, 0.18, 0.24, 0.82, 0.38, "#E2231A"); text_mark(d, (0.50, 0.62), "▲", 0.24, "#E2231A"); t["pk_register_open"] = im
    im, d = _tt("#C9C9C9"); _R(d, 0.24, 0.40, 0.76, 0.80, "#E9A23B", "#8A5A12"); _A(d, 0.50, 0.12, 0.50, 0.48, RED, 0.09); t["pk_register_in"] = im
    im, d = _tt("#9FE0D4"); truck(d); t["pk_register_truck"] = im
    im, d = _tt("#9FE0D4"); cart(d, "#333333", "#FFFFFF"); t["pk_register_cart"] = im
    im, d = _tt("#C8DE1A"); coin_pile(d, [(0.50, 0.80, 3, 0.24)]); t["pk_register_coins"] = im
    im, d = _tt("#F5C518"); _R(d, 0.16, 0.24, 0.84, 0.76, "#FFFFFF", "#333333", 2); _R(d, 0.22, 0.32, 0.38, 0.44, "#333333")
    _L(d, [(0.44, 0.38), (0.76, 0.38)], "#333333", 0.03); _L(d, [(0.22, 0.56), (0.76, 0.56)], "#333333", 0.03); t["pk_business"] = im
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    # 12-pixel filter-panel buttons (Item Manager): refresh the lists, clear every tick
    for name, img in (("im_small_refresh", _small("#E2231A", "refresh")), ("im_small_clear", _small("#F5E81E", "clear"))):
        finish(img, f"{name}.png", 32)
    return t


def _small(bg, kind):
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    _R(d, 0.04, 0.04, 0.96, 0.96, bg, "#7A7A7A", 6)
    if kind == "refresh":
        arrow_arc(d, S * 0.5, S * 0.5, S * 0.26, 200, 340, S * 0.12, rgb(WHITE)); arrow_arc(d, S * 0.5, S * 0.5, S * 0.26, 20, 160, S * 0.12, rgb(WHITE))
    else:
        cross_mark(d, 0.26, 0.26, 0.74, 0.74, "#111111", 0.16)
    return im


# ---- Stock (st_, sd_, ts_), Customers (cu_) and Access Rights (ar_) tool tiles: same style, each with _off ----
def _trolley(d, ink="#333333", boxes=True):
    """A hand truck: an L-shaped frame with a wheel and two cartons on its foot."""
    _L(d, [(0.24, 0.14), (0.32, 0.14), (0.32, 0.76), (0.80, 0.76)], ink, 0.045)
    _E(d, 0.24, 0.72, 0.38, 0.86, ink)
    if boxes:
        _R(d, 0.38, 0.30, 0.62, 0.52, "#F0B24A", "#8A5A12"); _R(d, 0.38, 0.52, 0.74, 0.74, "#E9A23B", "#8A5A12")


def _magnifier(d, cx=0.44, cy=0.42, r=0.20, ink="#2D3A8A"):
    _E(d, cx - r, cy - r, cx + r, cy + r, "#DDEEFF", ink, 7)
    _L(d, [(cx + r * 0.7, cy + r * 0.7), (cx + r * 1.9, cy + r * 1.9)], ink, 0.09)


def _calendar(d, text=None):
    _R(d, 0.18, 0.18, 0.82, 0.84, "#FFFFFF", "#333333", 3)
    _R(d, 0.18, 0.18, 0.82, 0.34, "#8A1A1A")
    if text: text_mark(d, (0.50, 0.60), text, 0.30, "#222222")


def _envelope(d, paper="#F2E3B0", ink="#8A6408"):
    _R(d, 0.16, 0.30, 0.84, 0.76, paper, ink, 3); _L(d, [(0.16, 0.30), (0.50, 0.56), (0.84, 0.30)], ink, 0.03)


def _key(d, ink="#2A2A2A", head="#F5C518"):
    _E(d, 0.30, 0.12, 0.54, 0.36, head, ink, 4)
    _R(d, 0.39, 0.34, 0.45, 0.84, ink); _R(d, 0.45, 0.66, 0.54, 0.71, ink); _R(d, 0.45, 0.76, 0.54, 0.81, ink)


def _database(d, fill="#F2F2F2", ink="#666666"):
    _R(d, 0.18, 0.28, 0.66, 0.78, fill, ink, 3)
    for y in (0.20, 0.44, 0.62):
        _E(d, 0.18, y, 0.66, y + 0.16, fill, ink, 3)


def stock_customer_tiles():
    t = {}
    # Manage Stock (09/0068)
    im, d = _tt("#C8DE1A"); _table(d, "#262626", "#F3E8A0", "down"); t["st_export"] = im
    im, d = _tt("#3FA9E0"); _doc(d, 0.16, 0.18, 0.62, 0.82, 4, colours=("#2D7FD8", "#E2231A")); _A(d, 0.76, 0.20, 0.76, 0.80, RED, 0.08); t["st_import"] = im
    im, d = _tt("#9FE0D4"); _trolley(d); check_mark(d, 0.56, 0.62, 0.86, 0.86, "#1A3A8A", 0.06); t["st_correction"] = im
    im, d = _tt("#EEF07A"); _trolley(d); _R(d, 0.56, 0.58, 0.82, 0.74, "#E2231A", "#8A1A1A"); t["st_drill_down"] = im
    im, d = _tt("#C8DE1A"); _trolley(d); text_mark(d, (0.74, 0.24), "!!", 0.26, RED); t["st_dump"] = im
    im, d = _tt("#C9C9C9"); arrow_arc(d, S * 0.5, S * 0.52, S * 0.24, 200, 120, S * 0.07, rgb("#888888")); t["st_undo"] = im
    im, d = _tt("#C9C9C9"); arrow_arc(d, S * 0.5, S * 0.52, S * 0.24, 60, 340, S * 0.07, rgb("#888888")); t["st_redo"] = im
    im, d = _tt("#C8DE1A"); arrow_arc(d, S * 0.5, S * 0.5, S * 0.30, 200, 340, S * 0.06, rgb("#2D7FD8")); arrow_arc(d, S * 0.5, S * 0.5, S * 0.30, 20, 160, S * 0.06, rgb("#2D7FD8"))
    _boxes(d, 0.30, 0.66, 1.0); t["st_transfer"] = im
    im, d = _tt("#FBE6A0"); _trolley(d); _A(d, 0.82, 0.14, 0.82, 0.58, "#111111", 0.07); t["st_stock_in"] = im
    im, d = _tt("#F5C518"); _R(d, 0.48, 0.40, 0.78, 0.62, "#F0B24A", "#8A5A12"); _R(d, 0.48, 0.62, 0.84, 0.82, "#E9A23B", "#8A5A12")
    arrow_arc(d, S * 0.40, S * 0.50, S * 0.24, 300, 150, S * 0.07, rgb(RED)); t["st_purchase_return"] = im
    im, d = _tt("#C9C9C9"); _trolley(d); _A(d, 0.50, 0.90, 0.90, 0.90, "#1A3A8A", 0.07); t["st_stock_out"] = im
    im, d = _tt("#BFF3EE"); _bars(d, 0.24, 0.80, ("#2D7FD8", "#7A6AD8", "#2D7FD8"), 0.12, (0.30, 0.44, 0.22)); t["st_report"] = im
    im, d = _tt("#9FE0D4"); _trolley(d); text_mark(d, (0.72, 0.22), "$$", 0.20, "#111111"); t["st_value"] = im
    im, d = _tt("#F5B21E"); cart(d, "#333333", "#FFFFFF", items=True); t["st_reorder"] = im
    im, d = _tt("#3FA9E0"); _R(d, 0.12, 0.40, 0.88, 0.66, "#FFFFFF", "#555555", 2); text_mark(d, (0.50, 0.53), "12121", 0.18, "#333333")
    _pencil(d, 0.66, 0.36, 0.86, 0.12, RED, 0.06); t["st_label_edit"] = im
    im, d = _tt("#C8DE1A"); _R(d, 0.24, 0.14, 0.76, 0.86, "#FFFFFF", "#333333", 2)
    for i in range(3):
        y = 0.26 + i * 0.18; check_mark(d, 0.30, y, 0.42, y + 0.08, "#222222", 0.03); _R(d, 0.48, y + 0.02, 0.70, y + 0.06, "#222222")
    t["st_ledger"] = im
    im, d = _tt("#F5B21E")
    for x in (0.22, 0.44, 0.66): _R(d, x, 0.20, x + 0.14, 0.80, "#222222")
    t["st_columns"] = im
    # Stock Correction / Transfer form (09/0073, 0075)
    im, d = _tt("#C9C9C9"); coin_pile(d, [(0.50, 0.80, 4, 0.24)]); t["st_pick_held"] = im
    im, d = _tt("#C8DE1A"); _table(d, "#262626", "#FFFFFF", "up"); t["st_import_items"] = im
    im, d = _tt("#F5B21E"); cart(d, "#333333", "#FFFFFF"); text_mark(d, (0.76, 0.22), "+", 0.30, "#111111"); t["st_add_reorder"] = im
    im, d = _tt("#F5C518"); _table(d, "#262626", "#F3E8A0", "down"); t["st_export_items"] = im
    im, d = _tt("#7FB8F0"); _R(d, 0.32, 0.12, 0.68, 0.88, "#222222", None, 2, 0.05); _R(d, 0.36, 0.20, 0.64, 0.74, "#E0F0FF"); _L(d, [(0.38, 0.47), (0.62, 0.47)], RED, 0.03); t["st_scan"] = im
    im, d = _tt("#3FA9E0"); _E(d, 0.22, 0.22, 0.78, 0.78, "#FFFFFF", "#1A3A8A", 4); text_mark(d, (0.50, 0.52), "i", 0.40, "#1A3A8A"); t["st_info"] = im
    # Stock Drill Down (09/0069)
    im, d = _tt("#F5C518"); _doc(d, 0.22, 0.14, 0.70, 0.86, 4); _boxes(d, 0.52, 0.86, 0.8); t["sd_item"] = im
    im, d = _tt("#C8DE1A"); _doc(d, 0.22, 0.14, 0.70, 0.86, 5, colours=("#2D7FD8", "#E2231A")); t["sd_ledger"] = im
    t["sd_sales"] = t_cart("#9FE0D4", items=True)
    im, d = _tt("#9FE0D4"); truck(d); t["sd_cart"] = im
    im, d = _tt("#F5A04A"); _pencil(d, 0.30, 0.74, 0.76, 0.26, "#FFFFFF", 0.13); t["sd_edit"] = im
    im, d = _tt("#3FA9E0"); _magnifier(d, ink="#FFFFFF"); t["sd_find"] = im
    # Transfer Stock manager (09/0074)
    im, d = _tt("#9FE0D4"); _table(d, "#F47A20", "#FFFFFF", "down"); t["ts_export_list"] = im
    im, d = _tt("#C8DE1A"); _trolley(d); _A(d, 0.56, 0.24, 0.88, 0.24, "#111111", 0.07); t["ts_request"] = im
    im, d = _tt("#C9C9C9"); _trolley(d, "#555555", boxes=False); check_mark(d, 0.48, 0.46, 0.84, 0.74, "#555555", 0.07); t["ts_receive"] = im
    im, d = _tt("#C8DE1A"); _trolley(d); text_mark(d, (0.74, 0.24), "!", 0.28, RED); t["ts_dump"] = im
    im, d = _tt("#F2F2F2"); _calendar(d); check_mark(d, 0.42, 0.52, 0.76, 0.78, "#222222", 0.06); t["ts_held"] = im
    im, d = _tt("#C8DE1A"); _table(d, "#262626", "#F3E8A0", "down"); t["ts_import"] = im
    im, d = _tt("#F5C518"); _table(d, "#262626", "#F3E8A0", "down"); t["ts_export_items"] = im
    im, d = _tt("#F5B21E"); truck(d, box="#E2231A"); t["ts_container"] = im
    # Customers (11/0084)
    im, d = _tt("#C9C9C9"); _R(d, 0.18, 0.26, 0.82, 0.74, "#E6E6E6", "#888888", 3, 0.04); _E(d, 0.40, 0.38, 0.60, 0.58, "#AAAAAA"); t["cu_loyalty"] = im
    im, d = _tt("#C9C9C9"); _R(d, 0.24, 0.18, 0.76, 0.82, "#E6E6E6", "#888888", 3); _R(d, 0.36, 0.28, 0.44, 0.72, "#AAAAAA"); _R(d, 0.56, 0.28, 0.64, 0.72, "#AAAAAA"); t["cu_redeem"] = im
    im, d = _tt("#C9C9C9"); _R(d, 0.18, 0.26, 0.82, 0.74, "#E6E6E6", "#888888", 3, 0.04); check_mark(d, 0.34, 0.36, 0.70, 0.66, "#888888", 0.07); t["cu_loyalty_check"] = im
    im, d = _tt("#C8DE1A"); _table(d, "#262626", "#F3E8A0", "down"); t["cu_import"] = im
    im, d = _tt("#9FE0D4"); _envelope(d, "#E0F0FF", "#1A3A8A"); check_mark(d, 0.52, 0.12, 0.82, 0.36, "#1A3A8A", 0.06); t["cu_mail_check"] = im
    im, d = _tt("#8A8A1A"); _envelope(d); t["cu_mail"] = im
    im, d = _tt("#E2231A"); _envelope(d, "#FFFFFF", "#8A1A1A"); t["cu_mail_red"] = im
    im, d = _tt("#C8DE1A"); _envelope(d, "#E0F0FF", "#1A3A8A"); t["cu_mail_blue"] = im
    im, d = _tt("#9FE0D4"); _calendar(d, "10"); t["cu_birthday"] = im
    im, d = _tt("#9FE0D4"); people(d, "#333333"); _bars(d, 0.60, 0.40, ("#E2231A", "#2D7FD8"), 0.08, (0.14, 0.24)); t["cu_sales_chart"] = im
    im, d = _tt("#9FE0D4"); cart(d, "#333333", "#FFFFFF"); no_entry(d, 0.30, 0.24, 0.11); t["cu_cart"] = im
    im, d = _tt("#C9C9C9"); people(d, "#333333"); _bars(d, 0.58, 0.40, ("#E2231A", "#2D7FD8", "#2D7FD8"), 0.07, (0.10, 0.22, 0.16)); t["cu_ledger"] = im
    im, d = _tt("#F5B21E"); _G(d, [(0.18, 0.40), (0.48, 0.16), (0.84, 0.16), (0.84, 0.52), (0.54, 0.80)], "#222222")
    text_mark(d, (0.60, 0.40), "%", 0.24, "#F5B21E"); check_mark(d, 0.58, 0.62, 0.86, 0.86, "#111111", 0.06); t["cu_offer"] = im
    # Access Rights (13/0096)
    for name, bg, mark in (("ar_key_export", "#FBE6A0", "down"), ("ar_key_template", "#E6E6E6", "dots"), ("ar_key_import", "#E6E6E6", "up")):
        im, d = _tt(bg); _key(d, "#2A2A2A", "#9FB020" if bg == "#FBE6A0" else "#1A3A8A")
        if mark == "down": _A(d, 0.74, 0.30, 0.74, 0.84, RED, 0.07)
        elif mark == "up": _A(d, 0.74, 0.84, 0.74, 0.30, RED, 0.07)
        else:
            for y in (0.40, 0.58, 0.76): _E(d, 0.68, y, 0.78, y + 0.10, "#222222")
        t[name] = im
    for name, bg, mark in (("ar_db_import", "#9FE0D4", "down"), ("ar_db_template", "#F8C8A8", "dots"), ("ar_db_export", "#EEF07A", "up")):
        im, d = _tt(bg); _database(d)
        if mark == "down": _A(d, 0.80, 0.24, 0.80, 0.84, "#111111", 0.07)
        elif mark == "up": _A(d, 0.80, 0.84, 0.80, 0.24, "#111111", 0.07)
        else:
            for x in (0.24, 0.40, 0.56): _E(d, x, 0.82, x + 0.08, 0.90, "#222222")
        t[name] = im
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    # The person in front of each login (Access Rights > Logins), 16 px in the tree.
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    _E(d, 0.32, 0.08, 0.68, 0.44, "#F1C9A5", "#8A5A3A", 4); _G(d, [(0.14, 0.92), (0.20, 0.56), (0.80, 0.56), (0.86, 0.92)], "#2D7FD8", "#1A3A8A")
    finish(im, "ar_login.png", 32)
    # The pictures in front of the other names there: login group, computer, computer group, functionality.
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    for dx, coat, edge in ((-0.18, "#D83A3A", "#7A1A1A"), (0.18, "#2D7FD8", "#1A3A8A")):
        _E(d, 0.34 + dx, 0.14, 0.66 + dx, 0.46, "#F1C9A5", "#8A5A3A", 4)
        _G(d, [(0.20 + dx, 0.92), (0.26 + dx, 0.56), (0.74 + dx, 0.56), (0.80 + dx, 0.92)], coat, edge)
    finish(im, "ar_login_group.png", 32)
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    _R(d, 0.10, 0.14, 0.90, 0.68, "#4AA3E8", "#33506E", 6, 0.04); _R(d, 0.42, 0.68, 0.58, 0.80, "#8C9AA8"); _R(d, 0.26, 0.80, 0.74, 0.90, "#8C9AA8")
    finish(im, "ar_computer.png", 32)
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    _R(d, 0.47, 0.34, 0.53, 0.60, "#55708C"); _R(d, 0.18, 0.54, 0.82, 0.60, "#55708C")
    for x, y in ((0.34, 0.08), (0.04, 0.62), (0.64, 0.62)): _R(d, x, y, x + 0.32, y + 0.28, "#4AA3E8", "#33506E", 5, 0.03)
    finish(im, "ar_computer_group.png", 32)
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    _R(d, 0.10, 0.08, 0.92, 0.92, "#2F62B4", "#1A3A8A", 5, 0.04)
    _R(d, 0.36, 0.26, 0.46, 0.78, "#FFFFFF"); _R(d, 0.36, 0.26, 0.68, 0.36, "#FFFFFF"); _R(d, 0.36, 0.48, 0.62, 0.57, "#FFFFFF")
    finish(im, "ar_functionality.png", 32)
    tree_folder()
    tree_object()
    return t


def tree_folder():
    """Blue folder of the classic category trees (Daily Sales Drill Down, Item Manager), drawn pixel by pixel at 16 px."""
    im = Image.new("RGBA", (16, 16), (0, 0, 0, 0)); px = im.load()
    def fill(x0, y0, x1, y1, c):
        for x in range(x0, x1 + 1):
            for y in range(y0, y1 + 1):
                px[x, y] = c
    edge, light, mid, body, base = "#346799", "#99CCCC", "#9999CC", "#6799CC", "#0101CC"
    rgb = lambda h: tuple(int(h[i:i + 2], 16) for i in (1, 3, 5)) + (255,)
    fill(2, 2, 6, 2, rgb("#3434CC"))                    # tab top
    fill(1, 3, 7, 3, rgb(body)); px[1, 3] = px[7, 3] = rgb("#3467CC")
    fill(1, 4, 14, 14, rgb(body))                       # body
    fill(2, 4, 6, 5, rgb(light)); fill(7, 4, 13, 4, rgb("#679999")); px[14, 4] = rgb("#3434CC")
    fill(2, 5, 13, 5, rgb(light)); fill(2, 6, 13, 6, rgb(mid)); fill(2, 8, 13, 8, rgb(light))
    for y in range(5, 15):                              # side edges
        px[1, y] = px[14, y] = rgb(edge if y in (6, 10, 11, 12, 13) or y > 9 else "#679999")
    fill(1, 14, 14, 14, rgb(edge)); px[1, 14] = px[14, 14] = rgb("#343499")
    fill(2, 15, 13, 15, rgb(base))                      # shadow line
    im.save(os.path.join(OUT, "tree_folder.png"))


def tree_object():
    """Ring in front of the objects of Modify Report (14_Reports/0104), 16 px."""
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    _E(d, 0.18, 0.12, 0.82, 0.88, "#7F7FF8"); _E(d, 0.34, 0.30, 0.66, 0.70, "#FFFFFF")
    finish(im, "tree_object.png", 16)


# ---- Reports (rp_) and Barcode Printing (bp_) tiles, 14_Reports / 16_Barcode_Printing; each with _off ----
def _folder(d, x0=0.10, y0=0.22, x1=0.78, y1=0.78):
    _G(d, [(x0, y0), (x0 + 0.24, y0), (x0 + 0.30, y0 + 0.08), (x1, y0 + 0.08), (x1, y1), (x0, y1)], "#D9A520", "#8A6408")
    _R(d, x0, y0 + 0.16, x1, y1, "#F2C744", "#8A6408", 2)


def _sticker_sheet(d, x0, y0, x1, y1):
    _R(d, x0, y0, x1, y1, "#FFFFFF", "#555555", 2)
    w, h = (x1 - x0) / 2, (y1 - y0) / 3
    for i in range(2):
        for j in range(3):
            cx, cy = x0 + w * i, y0 + h * j
            _R(d, cx + 0.02, cy + 0.02, cx + w - 0.02, cy + h - 0.02, "#EAF2FB", "#8AA0B8", 1)
            for k in range(5):
                xx = cx + 0.04 + k * (w - 0.08) / 5
                _R(d, xx, cy + 0.04, xx + (0.012 if k % 2 else 0.022), cy + h - 0.05, "#111111")


def report_tiles():
    t = {}
    im, d = _tt("#A8C63A"); _doc(d, 0.16, 0.14, 0.58, 0.66, 3); _doc(d, 0.38, 0.34, 0.82, 0.86, 3); t["rp_clone"] = im
    im, d = _tt("#F59A23"); _E(d, 0.16, 0.16, 0.84, 0.84, "#FFFFFF", "#B5650C", 4)
    _G(d, [(0.42, 0.32), (0.68, 0.50), (0.42, 0.68)], "#E2731A"); t["rp_run"] = im
    im, d = _tt("#E8E8E8"); _doc(d, 0.16, 0.12, 0.62, 0.84, 4); _A(d, 0.74, 0.18, 0.74, 0.86, RED, 0.08); t["rp_export"] = im
    im, d = _tt("#E8E8E8"); _doc(d, 0.16, 0.12, 0.62, 0.84, 4); _A(d, 0.74, 0.86, 0.74, 0.18, RED, 0.08); t["rp_import"] = im
    im, d = _tt("#E8E8E8"); _folder(d); _R(d, 0.62, 0.50, 0.70, 0.90, "#36A84A"); _R(d, 0.46, 0.66, 0.86, 0.74, "#36A84A"); t["rp_group_new"] = im
    im, d = _tt("#E8E8E8"); _folder(d); _pencil(d, 0.56, 0.86, 0.88, 0.50, "#2D7FD8", 0.08); t["rp_group_edit"] = im
    im, d = _tt("#E8E8E8"); _folder(d); _R(d, 0.48, 0.64, 0.90, 0.76, "#D7262E"); t["rp_group_remove"] = im
    im, d = _tt("#F5C518"); cross_mark(d, 0.26, 0.26, 0.74, 0.74, "#6A4A00", 0.13); t["rp_remove_from_group"] = im
    im, d = _tt("#3A3A3A"); check_mark(d, 0.22, 0.28, 0.80, 0.76, WHITE, 0.11); t["rp_activate"] = im
    im, d = _tt("#7A3FA8"); _E(d, 0.20, 0.20, 0.80, 0.80, None, "#FFFFFF", 9); _L(d, [(0.30, 0.70), (0.70, 0.30)], WHITE, 0.08); t["rp_deactivate"] = im
    im, d = _tt("#4DAA2C"); _doc(d, 0.20, 0.12, 0.80, 0.88, 5, colours=("#2D7FD8", "#36A84A", "#E86A1A")); t["rp_script"] = im
    im, d = _tt("#F59A23")
    arrow_arc(d, S * 0.5, S * 0.5, S * 0.25, 200, 340, S * 0.09, rgb(WHITE)); arrow_arc(d, S * 0.5, S * 0.5, S * 0.25, 20, 160, S * 0.09, rgb(WHITE)); t["rp_reload"] = im
    im, d = _tt("#9FD3F2")
    for y in (0.26, 0.42, 0.58, 0.74):
        _L(d, [(0.20, y), (0.80, y)], "#2A6EA8", 0.05)
    t["rp_linked"] = im
    # The five small tiles of Set Parameter Values (14_Reports/0101).
    im, d = _tt("#FFFFFF"); plain_doc(d, 0.20, 0.10, 0.80, 0.90); _R(d, 0.14, 0.52, 0.74, 0.76, "#D7262E"); text_mark(d, (0.44, 0.64), "PDF", 0.17, WHITE); t["rp_pdf"] = im
    im, d = _tt("#FFFFFF"); _table(d, "#2E8B3E", "#E6F4E8", "down"); t["rp_excel"] = im
    im, d = _tt("#FFFFFF"); _envelope(d); _R(d, 0.50, 0.56, 0.90, 0.78, "#D7262E"); text_mark(d, (0.70, 0.67), "PDF", 0.12, WHITE); t["rp_mail_pdf"] = im
    im, d = _tt("#FFFFFF"); plain_doc(d, 0.20, 0.10, 0.80, 0.90); text_mark(d, (0.48, 0.62), "TXT", 0.17, "#2D3A8A"); t["rp_txt"] = im
    im, d = _tt("#FFFFFF"); _R(d, 0.30, 0.10, 0.70, 0.90, "#3A3A3A", None, 2, 0.06); _R(d, 0.34, 0.18, 0.66, 0.70, "#9FD3F2"); text_mark(d, (0.50, 0.44), "SMS", 0.11, "#1A3A8A"); t["rp_sms"] = im
    # Barcode Printing (16_Barcode_Printing/0134, 0135).
    # Eight tiles in the colours of 0135: red, teal, orange, yellow, yellow, grey, teal, grey.
    im, d = _tt("#C9C9C9"); _R(d, 0.18, 0.14, 0.82, 0.86, "#FFFFFF", "#666666", 3); text_mark(d, (0.50, 0.50), "$$", 0.34, "#C8202A"); t["bp_designer"] = im
    im, d = _tt("#D7262E"); _R(d, 0.18, 0.42, 0.82, 0.58, "#FFFFFF"); t["bp_remove_item"] = im
    im, d = _tt("#86DDD3"); truck(d); t["bp_grn_import"] = im
    im, d = _tt("#F07A22"); _R(d, 0.40, 0.14, 0.86, 0.66, "#1E1E1E"); _sticker_sheet(d, 0.48, 0.20, 0.80, 0.60); _A(d, 0.12, 0.74, 0.52, 0.74, "#FFFFFF", 0.09); t["bp_transfer_import"] = im
    im, d = _tt("#F2C21B"); _R(d, 0.16, 0.20, 0.84, 0.80, "#E7D24A", "#3A3A3A", 3); _R(d, 0.16, 0.20, 0.84, 0.34, "#6A8A1A")
    for y in (0.46, 0.58, 0.70):
        _L(d, [(0.24, y), (0.76, y)], "#3A3A3A", 0.02)
    t["bp_po_import"] = im
    im, d = _tt("#F2C21B"); _R(d, 0.34, 0.12, 0.86, 0.74, "#E048A8", "#8A2A6A", 2); _A(d, 0.12, 0.70, 0.54, 0.70, "#FFFFFF", 0.09); t["bp_invoice_import"] = im
    im, d = _tt("#DCDCDC"); _calendar(d); check_mark(d, 0.46, 0.52, 0.80, 0.86, "#111111", 0.08); t["bp_set_dates"] = im
    im, d = _tt("#86DDD3"); _table(d, "#F0882A", "#E6F4E8", "up"); t["bp_excel_import"] = im
    im, d = _tt("#86DDD3"); _table(d, "#F0882A", "#FFFFFF"); t["bp_excel_template"] = im
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    # Print preview tool bar (14_Reports/0102): the printer, 32 px.
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    printer(d, rgb("#333333"), rgb("#FFFFFF")); finish(im, "rp_preview_print.png", 32); finish(greyed(im), "rp_preview_print_off.png", 32)
    return t


# ---- Set-Up pages 2-4, Settings hub, DashBoard (17_SetUp_Page2 .. 21_Dashboard_About): same style, each with _off ----
def _gear_shape(d, cx, cy, r_out, r_in, hole, fill, bg):
    pts = []
    for i in range(48):
        a = math.radians(i * 7.5)
        r = r_out if (i // 3) % 2 == 0 else r_in
        pts.append(P(cx + r * math.cos(a), cy + r * math.sin(a)))
    d.polygon(pts, fill=rgb(fill))
    _E(d, cx - hole, cy - hole, cx + hole, cy + hole, bg)


def _refresh(d, colour, r=0.26, w=0.10):
    arrow_arc(d, S * 0.5, S * 0.5, S * r, 200, 340, S * w, rgb(colour)); arrow_arc(d, S * 0.5, S * 0.5, S * r, 20, 160, S * w, rgb(colour))


def _sg(draw):
    """A Settings hub icon (19_Settings/0168): a blue square with a white or coloured mark."""
    im, d = _tt("#1E64C8"); draw(d); return im


def setup2_tiles():
    t = {}
    # Cheques (0142): deposit, return, clear, receive, bounced, lost.
    im, d = _tt("#BFE6F7"); _cheque(d, 0.10, 0.20, 0.62, 0.50); _house(d, "#2D3A8A", "#FFFFFF", "#2D3A8A"); t["chq_deposit"] = im
    im, d = _tt("#8E6CC0"); _cheque(d, 0.24, 0.20, 0.86, 0.50); _A(d, 0.80, 0.70, 0.18, 0.70, "#FFFFFF", 0.09); t["chq_return"] = im
    im, d = _tt("#9EE0D8"); _cheque(d, 0.12, 0.18, 0.74, 0.48); check_mark(d, 0.40, 0.50, 0.84, 0.86, "#1E7A2E", 0.09); t["chq_clear"] = im
    im, d = _tt("#C6D63A"); _cheque(d, 0.12, 0.18, 0.74, 0.48); _A(d, 0.16, 0.70, 0.80, 0.70, "#1E6A1E", 0.09); t["chq_receive"] = im
    im, d = _tt("#F2A3C9"); _cheque(d, 0.12, 0.18, 0.74, 0.48); cross_mark(d, 0.48, 0.52, 0.84, 0.88, "#C8202A", 0.09); t["chq_bounced"] = im
    im, d = _tt("#F5C518"); _cheque(d, 0.12, 0.18, 0.74, 0.48); text_mark(d, (0.66, 0.70), "?", 0.40, "#8A1A1A"); t["chq_lost"] = im
    # Bank Accounts (bank reconciliation) and Financial Accounts (0144) tiles.
    im, d = _tt("#E8E8E8"); _doc(d, 0.12, 0.12, 0.52, 0.80, 4); _doc(d, 0.48, 0.20, 0.88, 0.88, 4); check_mark(d, 0.30, 0.50, 0.70, 0.86, "#1E7A2E", 0.08); t["bk_reconcile"] = im
    im, d = _tt("#F2C744"); _doc(d, 0.16, 0.12, 0.62, 0.84, 4); _A(d, 0.76, 0.86, 0.76, 0.18, "#1E7A2E", 0.08); t["fa_import"] = im
    im, d = _tt("#F2C744"); _doc(d, 0.16, 0.12, 0.62, 0.84, 4); _A(d, 0.76, 0.18, 0.76, 0.86, RED, 0.08); t["fa_export"] = im
    im, d = _tt("#F59A23"); _R(d, 0.20, 0.12, 0.80, 0.88, "#8A1A1A", "#4A0A0A", 3, 0.03); _R(d, 0.30, 0.20, 0.74, 0.80, "#FFFFFF")
    for y in (0.32, 0.44, 0.56, 0.68):
        _L(d, [(0.36, y), (0.68, y)], "#555555", 0.025)
    t["fa_ledger"] = im
    im, d = _tt("#86DDD3"); _A(d, 0.14, 0.22, 0.48, 0.50, "#2D3A8A", 0.07); _A(d, 0.14, 0.78, 0.48, 0.50, "#2D3A8A", 0.07); _A(d, 0.46, 0.50, 0.88, 0.50, RED, 0.09); t["fa_merge"] = im
    # Tax Management (18_SetUp_Page3/0159): copy the overrides to every location, clear all overrides.
    im, d = _tt("#FFFFFF"); _refresh(d, RED, 0.27, 0.11); t["tx_sync"] = im
    im, d = _tt("#F5C518"); text_mark(d, (0.50, 0.50), "%", 0.62, "#B11F24"); t["tx_percent"] = im
    # DashBoard (21_Dashboard_About/0228): panel graphs, period, refresh; per panel zoom, copy, layout.
    im, d = _tt("#E8E8E8"); plain_doc(d, 0.20, 0.10, 0.80, 0.90); _bars(d, 0.28, 0.80, ("#2D7FD8", "#36A84A", "#E86A1A", "#D7262E"), 0.09); t["db_report"] = im
    im, d = _tt("#A8D21A"); _gear_shape(d, 0.5, 0.5, 0.38, 0.29, 0.12, "#3D6B08", "#A8D21A"); t["db_gear"] = im
    im, d = _tt("#36A84A"); _refresh(d, WHITE); t["db_refresh"] = im
    im, d = _tt("#FFFFFF"); _magnifier(d, 0.42, 0.40, 0.22, "#2D3A8A"); _R(d, 0.32, 0.37, 0.52, 0.43, "#2D3A8A"); _R(d, 0.39, 0.30, 0.45, 0.50, "#2D3A8A"); t["db_zoom"] = im
    im, d = _tt("#FFFFFF"); _doc(d, 0.14, 0.12, 0.58, 0.68, 3); _doc(d, 0.40, 0.32, 0.86, 0.88, 3); t["db_copy"] = im
    im, d = _tt("#FFFFFF"); _R(d, 0.14, 0.14, 0.86, 0.86, "#FFFFFF", "#3A3A3A", 3)
    _R(d, 0.18, 0.18, 0.48, 0.48, "#2D7FD8"); _R(d, 0.52, 0.18, 0.82, 0.48, "#36A84A"); _R(d, 0.18, 0.52, 0.48, 0.82, "#F59A23"); _R(d, 0.52, 0.52, 0.82, 0.82, "#D7262E"); t["db_layout"] = im

    # Manage Item User Field: export / import definitions, name template, suggested fields.
    def squares(d, x, y, colours):
        for i, c in enumerate(colours):
            _R(d, x + i * 0.23, y, x + i * 0.23 + 0.19, y + 0.19, c)
    im, d = _tt("#A8F0E6"); _A(d, 0.24, 0.18, 0.24, 0.84, "#E07A1E", 0.11); squares(d, 0.46, 0.42, ("#8E24AA", "#B83A26")); t["uf_export"] = im
    im, d = _tt("#EFC318"); _A(d, 0.24, 0.82, 0.24, 0.16, "#2F8A1E", 0.11); squares(d, 0.46, 0.42, ("#8E24AA", "#B83A26")); t["uf_import"] = im
    im, d = _tt("#EFC318"); squares(d, 0.17, 0.40, ("#36C81E", "#8E24AA", "#B83A26")); t["uf_template"] = im
    im, d = _tt("#6FA008")
    for x, y in ((0.36, 0.40), (0.64, 0.60)):
        _R(d, x - 0.17, y - 0.045, x + 0.17, y + 0.045, WHITE); _R(d, x - 0.045, y - 0.17, x + 0.045, y + 0.17, WHITE)
    t["uf_suggested"] = im

    # Settings hub (0168): 27 blue squares.
    def invoice(d): _doc(d, 0.24, 0.14, 0.76, 0.86, 5, "#FFFFFF", "#1E64C8")
    def printer_(d): printer(d, rgb("#FFFFFF"), rgb("#1E64C8"))
    def currency(d): _E(d, 0.16, 0.16, 0.84, 0.84, "#D7262E", "#FFFFFF", 5); text_mark(d, (0.50, 0.50), "$", 0.46, WHITE)
    def technical(d):
        _L(d, [(0.22, 0.22), (0.78, 0.78)], WHITE, 0.10); _L(d, [(0.78, 0.22), (0.22, 0.78)], WHITE, 0.08)
        _E(d, 0.12, 0.12, 0.34, 0.34, WHITE); _E(d, 0.18, 0.18, 0.28, 0.28, "#1E64C8")
    def general(d): _gear_shape(d, 0.5, 0.5, 0.36, 0.27, 0.11, "#FFFFFF", "#1E64C8")
    def date(d): _calendar(d); _clock(d, 0.70, 0.70, 0.16, "#FFFFFF", "#1E64C8", "#1E64C8")
    def backup(d): _R(d, 0.14, 0.14, 0.86, 0.86, "#FFFFFF"); arrow_arc(d, S * 0.52, S * 0.54, S * 0.22, 300, 160, S * 0.09, rgb("#C8202A"))
    def email(d): _envelope(d, "#F2E3B0", "#8A6408")
    def scale(d): _R(d, 0.12, 0.28, 0.88, 0.72, "#FFFFFF", "#555555", 2); _R(d, 0.20, 0.36, 0.80, 0.64, "#3A3A3A"); text_mark(d, (0.50, 0.50), "3.50", 0.18, "#7ED957")
    def code(d):
        _R(d, 0.12, 0.22, 0.88, 0.78, "#FFFFFF")
        for i, w in enumerate((0.02, 0.04, 0.02, 0.03, 0.05, 0.02, 0.03, 0.02, 0.04, 0.02, 0.03)):
            x = 0.18 + i * 0.058
            _R(d, x, 0.28, x + w, 0.72, "#111111")
    def fa_fields(d): _R(d, 0.14, 0.24, 0.86, 0.78, "#F2C744", "#8A6408", 3); _R(d, 0.24, 0.36, 0.50, 0.50, "#FFFFFF"); _R(d, 0.24, 0.56, 0.76, 0.66, "#FFFFFF")
    def item_fields(d): _bars(d, 0.20, 0.82, ("#D7262E", "#36A84A", "#D7262E"), 0.12, (0.36, 0.56, 0.24)); _R(d, 0.66, 0.44, 0.86, 0.50, WHITE)
    def customer_fields(d): _person(d, 0.34, 0.30, 0.80, "#F2C744"); _person(d, 0.64, 0.44, 0.80, "#7ED957")
    def supplier_fields(d): truck(d)
    def ci_fields(d): _G(d, [(0.20, 0.70), (0.40, 0.30), (0.60, 0.70)], "#F2C744"); _E(d, 0.44, 0.44, 0.80, 0.80, "#D7262E"); _R(d, 0.56, 0.16, 0.82, 0.42, "#36A84A")
    def rearrange(d):
        for i, c in enumerate(("#D7262E", "#36A84A", "#F2C744", "#2D7FD8")):
            _R(d, 0.18, 0.14 + i * 0.18, 0.44, 0.28 + i * 0.18, c)
        _A(d, 0.66, 0.16, 0.66, 0.86, WHITE, 0.09)
    def cloud(d):
        _E(d, 0.18, 0.40, 0.48, 0.70, WHITE); _E(d, 0.34, 0.28, 0.70, 0.64, WHITE); _E(d, 0.54, 0.40, 0.84, 0.70, WHITE); _R(d, 0.34, 0.50, 0.70, 0.70, WHITE)
        _A(d, 0.06, 0.56, 0.42, 0.56, "#D7262E", 0.10)
    def pole(d): _R(d, 0.20, 0.20, 0.80, 0.80, "#1E64C8", WHITE, 7)
    def ui(d):
        for (x, y), c in zip(((0.18, 0.18), (0.52, 0.18), (0.18, 0.52), (0.52, 0.52)), ("#F2C744", "#E048A8", "#36A84A", "#9FD3F2")):
            _R(d, x, y, x + 0.30, y + 0.30, c)
    def shop(d):
        _E(d, 0.16, 0.16, 0.84, 0.84, "#F2C744", "#8A6408", 4); _E(d, 0.34, 0.16, 0.66, 0.84, None, "#8A6408", 3)
        _L(d, [(0.16, 0.50), (0.84, 0.50)], "#8A6408", 0.025); _L(d, [(0.22, 0.32), (0.78, 0.32)], "#8A6408", 0.02); _L(d, [(0.22, 0.68), (0.78, 0.68)], "#8A6408", 0.02)
    def fa_setting(d): _R(d, 0.16, 0.30, 0.84, 0.80, "#C8902A", "#6A4A0A", 3); _R(d, 0.16, 0.22, 0.84, 0.38, "#E0B04A", "#6A4A0A", 3); _R(d, 0.42, 0.42, 0.58, 0.56, "#6A4A0A")
    def category_tree(d): _tree_nodes(d, ("#D7262E", "#36A84A", "#F2C744"), "#FFFFFF")
    def sms(d): _R(d, 0.30, 0.10, 0.70, 0.90, "#3A3A3A", None, 2, 0.06); _R(d, 0.34, 0.18, 0.66, 0.70, "#9FD3F2"); _envelope(d, "#FFFFFF", "#1E64C8")
    def appointment(d): _calendar(d, "2")
    def licenses(d): _key(d, WHITE, "#FFFFFF")
    def employee(d): _person(d, 0.50, 0.34, 1.10, "#FFFFFF")
    def time_token(d): _clock(d, 0.50, 0.50, 0.32, "#F5C518", "#8A6408", "#3A3A3A")
    for name, draw in (("invoice", invoice), ("printer", printer_), ("currency", currency), ("technical", technical), ("general", general),
                       ("date", date), ("backup", backup), ("email", email), ("scale", scale), ("code", code), ("fa_fields", fa_fields),
                       ("item_fields", item_fields), ("customer_fields", customer_fields), ("supplier_fields", supplier_fields),
                       ("ci_fields", ci_fields), ("rearrange", rearrange), ("cloud", cloud), ("pole", pole), ("ui", ui), ("shop", shop),
                       ("fa_setting", fa_setting), ("category_tree", category_tree), ("sms", sms), ("appointment", appointment),
                       ("licenses", licenses), ("employee_fields", employee), ("time_token", time_token)):
        t[f"sg_{name}"] = _sg(draw)
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    return t


# ---- Item Manager picker (ip_) and other picker / dialog tiles added with the missing dialogs (any OS) ----
def picker_tiles():
    t = {}
    im, d = _tt("#D6EE50"); _tree_nodes(d, colours=("#E2231A", "#7FE0D0", "#F5A04A")); t["ip_tree"] = im
    im, d = _tt("#D6EE50"); _R(d, 0.20, 0.18, 0.30, 0.82, "#8A1A9A"); _A(d, 0.32, 0.50, 0.84, 0.50, "#8A1A9A", 0.10); t["ip_panel"] = im
    # Pictorial Billing right tiles: Invoice Estimate (yellow, sheet with a question mark), Print Invoice As Token (teal, ticket)
    im, d = _tt("#F5C518"); _doc(d, 0.22, 0.14, 0.70, 0.86, 4); _E(d, 0.52, 0.52, 0.86, 0.86, "#2D7FD8", "#1A4A80"); text_mark(d, (0.69, 0.69), "?", 0.22, "#FFFFFF"); t["pb_estimate"] = im
    im, d = _tt("#7FE0D0"); _R(d, 0.14, 0.30, 0.86, 0.70, "#F5A04A", "#8A5A12", 3, 0.04)
    _E(d, 0.08, 0.42, 0.20, 0.58, "#7FE0D0"); _E(d, 0.80, 0.42, 0.92, 0.58, "#7FE0D0"); text_mark(d, (0.50, 0.50), "12", 0.22, "#333333"); t["pb_token"] = im
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    return t


# ---- Manage Printer Setting right-pane tiles (ps_, live original STEP0 bl_printer_setting_picker.png; any OS) ----
def printer_setting_tiles():
    t = {}
    im, d = _tt("#7FE0D0"); _doc(d, 0.22, 0.14, 0.72, 0.86, 3); _L(d, [(0.50, 0.70), (0.80, 0.30)], "#1A4A80", 0.07); t["ps_edit_format"] = im
    im, d = _tt("#C5DF00"); _doc(d, 0.18, 0.14, 0.62, 0.74, 3); _doc(d, 0.34, 0.28, 0.78, 0.88, 3); _L(d, [(0.50, 0.66), (0.58, 0.76), (0.72, 0.58)], "#1B7A2A", 0.06); t["ps_copy_selected"] = im
    im, d = _tt("#F5C518"); _doc(d, 0.18, 0.14, 0.62, 0.74, 3); _doc(d, 0.34, 0.28, 0.78, 0.88, 3); t["ps_copy_all"] = im
    im, d = _tt("#D9D9D9"); _doc(d, 0.24, 0.14, 0.76, 0.86, 3); _L(d, [(0.30, 0.22), (0.70, 0.78)], "#D7262E", 0.07); _L(d, [(0.70, 0.22), (0.30, 0.78)], "#D7262E", 0.07); t["ps_clear"] = im
    im, d = _tt("#F5C518"); _refresh(d, "#333333", 0.24, 0.08); _R(d, 0.30, 0.78, 0.70, 0.84, "#333333"); t["ps_reset_selected"] = im
    im, d = _tt("#F5A04A"); _refresh(d, "#333333", 0.28, 0.09); t["ps_reset_all"] = im
    im, d = _tt("#F5C518"); _G(d, [(0.50, 0.14), (0.88, 0.48), (0.12, 0.48)], "#333333"); _R(d, 0.22, 0.48, 0.78, 0.86, "#333333"); _R(d, 0.42, 0.62, 0.58, 0.86, "#F5C518"); t["ps_locations"] = im
    for name, img in t.items():
        finish(img, f"{name}.png")
        finish(greyed(img), f"{name}_off.png")
    return t


def upload_tiles():
    """Import Data for Items (Set-Up > Items > Upload Items): plain sheet icons on no tile, as in the original window."""
    t = {}

    def sheet(older):
        im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
        x0, x1 = (0.26, 0.82) if not older else (0.30, 0.80)
        plain_doc(d, x0, 0.08, x1, 0.92, "#FFFFFF", "#6A6A6A")
        for y in (0.30, 0.42, 0.54, 0.66, 0.78):
            _L(d, [(x0 + 0.08, y), (x1 - 0.06, y)], "#9AC6A0", 0.012)
        for x in ((x0 + x1) / 2 - 0.08, (x0 + x1) / 2 + 0.08):
            _L(d, [(x, 0.30), (x, 0.84)], "#9AC6A0", 0.012)
        _R(d, 0.10, 0.12, 0.46, 0.46, "#1E7A3C" if not older else "#2E8B3E", "#145A2A", 2)
        text_mark(d, (0.28, 0.29), "X", 0.26, "#FFFFFF")
        return im

    t["up_xlsx"] = sheet(False)
    t["up_xls"] = sheet(True)
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    plain_doc(d, 0.24, 0.14, 0.78, 0.92, "#FFFFFF", "#6A6A6A")
    for x in (0.32, 0.44, 0.56, 0.68):
        _E(d, x - 0.03, 0.08, x + 0.03, 0.20, None, "#444444", 3)
    for y in (0.34, 0.46, 0.58, 0.70, 0.82):
        _L(d, [(0.32, y), (0.70, y)], "#555555", 0.02)
    t["up_txt"] = im
    for name, img in t.items():
        finish(img, f"{name}.png", 64)
    return t


if __name__ == "__main__":
    import sys
    if "printersetting" in sys.argv[1:]:  # Manage Printer Setting tiles (any OS)
        print("wrote", len(printer_setting_tiles()) * 2, "printer setting tiles")
        sys.exit(0)
    if "upload" in sys.argv[1:]:  # Import Data for Items file icons (any OS)
        written = upload_tiles()
        print("wrote", len(written), "upload icons")
        sys.exit(0)
    if "app" in sys.argv[1:]:  # EXE + window icon (any OS): Assets/app.ico + Assets/logo.png
        logo_path, ico_path, sizes = write_app_icons()
        print("wrote", logo_path, "and", ico_path, "sizes", ",".join(str(s) for s in sizes))
        sys.exit(0)
    if "setup" in sys.argv[1:]:  # Set-Up hub function tiles and Products/no_image.png (any OS)
        written = setup_tiles()
        managers = manager_tiles()
        more = stock_customer_tiles()
        print("wrote", len(written), "set-up tiles,", len(managers) * 2 + 2, "manager tiles,", len(more) * 2 + 1,
              "stock / customer / access rights tiles and Products/no_image.png")
        sys.exit(0)
    if "setup2" in sys.argv[1:]:  # Set-Up pages 2-4, Settings hub and DashBoard tiles (any OS)
        written = setup2_tiles()
        print("wrote", len(written) * 2, "set-up page 2-4 / settings / dashboard tiles")
        sys.exit(0)
    if "reports" in sys.argv[1:]:  # Reports and Barcode Printing tiles (any OS)
        written = report_tiles()
        print("wrote", len(written) * 2 + 2, "report / barcode tiles")
        sys.exit(0)
    if "flow" in sys.argv[1:]:  # sales return / Pay Now / Receive Payment / Customer Manager tiles (any OS)
        written = flow_tiles()
        print("wrote", len(written) * 2, "flow tiles, disabled copies and Customers/person.png")
        sys.exit(0)
    if "purchase_return" in sys.argv[1:]:  # Purchase Return Details / Purchase Returns tiles (any OS)
        print("wrote", len(purchase_return_tiles()) * 2, "purchase return tiles")
        sys.exit(0)
    if "pickers" in sys.argv[1:]:  # Item Manager picker and the other added dialog tiles (any OS)
        written = picker_tiles()
        print("wrote", len(written) * 2, "picker tiles")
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
    tiles["ts_edit_sales_tax.png"] = percent_tile("#9FE0D4", "pencil")
    tiles["ts_change_sales_tax.png"] = percent_tile("#F2A3C9", "return")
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
