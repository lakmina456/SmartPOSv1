"""Generates Views/SettingsLayouts.cs from the HDPOS 19_Settings_Deep capture.

Run from the SmartPOSv1 root:  python3 -I tools/settings-layout/settings_gen.py <path to 19_Settings_Deep>
Needs Pillow. Reads controls.json / CHILD_DIALOGS.md / dependencies.json and the PNGs (pixels only: colours and the
check / radio marks; no image is copied). Every control keeps the captured window coordinates, so a reviewer can check
a line of the output against the tile's NOTES.md table.

Hand data lives next to this script: combos.json (drop-down lists read from the combo PNGs) and overrides.json
(keys, actions, samples, texts that must not carry the reference product's name).
"""
import json
import os
import re
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
import capture  # noqa: E402
import classify  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))

TILES = [
    ("01_Invoice", "invoice", "inv"), ("02_Printer", "printer", "prn"), ("03_Currency", "currency", "cur"),
    ("04_Technical", "technical", "tech"), ("05_General", "general", "gen"), ("06_Date_Settings", "date", "date"),
    ("07_Backup", "backup", "bak"), ("09_Weighing_Scale", "scale", "ws"), ("10_Code_Format", "code_format", "code"),
    ("17_Cloud_Settings", "cloud", "cloud"), ("18_Pole_Display", "pole", "pd"), ("19_User_Interface", "ui", "ui"),
    ("20_Online_Shop", "online_shop", "shop"), ("21_FA_Setting", "fa_setting", "fa"), ("23_SMS_Settings", "sms", "sms"),
    ("25_Additional_Licenses", "licenses", "lic"),
    # managers: only their child dialogs are generated (the managers themselves are TablePageWindow lists)
    ("11_FA_Fields", "fa_fields", "uf"), ("12_Item_Fields", "item_fields", "uf"), ("13_Customer_Fields", "customer_fields", "uf"),
    ("14_Supplier_Fields", "supplier_fields", "uf"), ("15_Customer_Item_Fields", "customer_item_fields", "uf"),
    ("24_Appointment_Fields", "appointment_fields", "uf"), ("26_Employee_Fields", "employee_fields", "uf"),
    ("27_Time_Token", "time_token_fields", "uf"),
]
MANAGERS = {"fa_fields", "item_fields", "customer_fields", "supplier_fields", "customer_item_fields",
            "appointment_fields", "employee_fields", "time_token_fields"}
# Children drawn by Windows itself or already built in the app: not generated.
SKIP_CHILDREN = {"Font", "Browse For Folder"}


def norm(t):
    t = t.replace("&&", "&").replace("&", "")
    return re.sub(r"[^a-z0-9%]", "", t.lower())


def slug(t, n=40):
    t = t.replace("&&", "and").replace("&", "")
    s = re.sub(r"[^a-z0-9]+", "_", t.lower()).strip("_")
    return s[:n].strip("_") or "x"


def clean(t):
    """Caption as shown: '&' mnemonics dropped, runs of 3+ spaces are WinForms line breaks."""
    t = t.replace("&&", "\x00").replace("&", "").replace("\x00", "&")
    t = re.sub(r" {3,}(?=\S)", "\n", t)
    return t.rstrip()


# ------------------------------------------------------------------ existing keys

def existing_keys():
    src = open(os.path.join(ROOT, "Views", "SettingsDialogs.cs"), encoding="utf-8").read()
    texts, radios, gates = {}, {}, {}
    for m in re.finditer(r'new SCheck\("([^"]+)", "((?:[^"\\]|\\.)*)"\)(\s*\{[^}\n]*\})?', src):
        texts.setdefault(norm(m.group(2).replace("\\n", " ")), m.group(1))
        g = re.search(r'On = "([^"]+)"', m.group(3) or "")
        if g:
            gates[m.group(1)] = g.group(1)
    for m in re.finditer(r'new S(?:Box|Combo|Color)\("([^"]+)", "((?:[^"\\]|\\.)*)"[^\n]*?(\{[^}\n]*On = "([^"]+)"[^}\n]*\})?(?:,|\)\s*$|\)\s*\)|\)\s*\{)', src, re.M):
        if m.group(2):
            texts.setdefault(norm(m.group(2).replace("\\n", " ")), m.group(1))
    for m in re.finditer(r'new S(?:Box|Combo|Color)\("([^"]+)"[^\n]*On = "([^"]+)"', src):
        gates.setdefault(m.group(1), m.group(2))
    for m in re.finditer(r'new SRadios\("([^"]+)", \[(.*?)\]', src):
        for v, t in re.findall(r'\("([^"]*)", "([^"]*)"\)', m.group(2)):
            radios.setdefault(norm(t), (m.group(1), v))
    return texts, radios, gates


# ------------------------------------------------------------------ structure

def collapse(win):
    """Folds WinForms composites into one control: [text][...] pickers and number spinners."""
    def visit(n):
        kids = n.kids
        if n.kind == "panel":
            texts = [k for k in n.walk() if k.kind == "text"]
            dots = [k for k in n.walk() if k.kind == "button" and k.text == "..."]
            spins = [k for k in n.walk() if k.kind == "updown"]
            others = [k for k in n.walk() if k is not n and k.kind not in ("text", "button", "panel", "updown")]
            if len(texts) == 1 and len(dots) == 1 and not others and not spins:
                n.kind = "pick"
                n.text = texts[0].text
                n.enabled = n.enabled and texts[0].enabled
                n.kids = []
                n.info["hwnd_text"] = texts[0]
                return
            if len(texts) == 1 and len(spins) == 1 and not others and not dots:
                n.kind = "num"
                n.text = texts[0].text
                n.enabled = n.enabled and texts[0].enabled
                n.kids = []
                return
        for k in kids:
            visit(k)
    for r in win.roots:
        visit(r)


def label_for(n, siblings):
    """The STATIC left of an input on the same row (its caption)."""
    best = None
    cy = n.y + n.h / 2
    for s in siblings:
        if s.kind != "label" or s is n or not s.text.strip():
            continue
        if s.x + s.w > n.x + 4 or s.x > n.x:
            continue
        if abs((s.y + s.h / 2) - cy) > max(9, s.h / 2 + 2):
            continue
        gap = n.x - (s.x + s.w)
        if gap > 140:
            continue
        if best is None or gap < best[0]:
            best = (gap, s)
    return best[1] if best else None


def parents_chain(n):
    out = []
    p = n.parent
    while p is not None:
        out.append(p)
        p = p.parent
    return out


# ------------------------------------------------------------------ keys

INPUTS = ("text", "memo", "pick", "num", "combo", "date")


def assign_keys(win, wid, prefix, known, ov):
    texts, radios, _ = known
    used = {}
    all_nodes = list(win.all())

    def uniq(key, n):
        if key in used and used[key] is not n:
            tab = slug(n.tab or "x", 12)
            k2 = f"{key}_{tab}"
            i = 2
            while k2 in used:
                k2 = f"{key}_{i}"
                i += 1
            key = k2
        used[key] = n
        return key

    tab_prefix = ov.get("_tab_prefix", {})
    for n in all_nodes:
        o = ov.get(f"{wid}@{n.x},{n.y}", {})
        n.info["ov"] = o
        if "key" in o:
            n.info["key"] = o["key"]
            used[o["key"]] = n
            if n.kind in INPUTS:
                lab = label_for(n, n.parent.kids if n.parent else win.roots)
                n.info["label"] = lab
                if lab is not None:
                    lab.info["for"] = n
            continue
        tp = tab_prefix.get(n.tab or "", "")
        if n.kind == "check" and not n.info.get("bare"):
            k = texts.get(norm(n.text)) if not tp else None
            n.info["key"] = uniq(k or f"{prefix}.{tp}{slug(n.text)}", n)
        elif n.kind in INPUTS:
            sib = n.parent.kids if n.parent else win.roots
            lab = label_for(n, sib)
            n.info["label"] = lab
            if lab is not None:
                lab.info["for"] = n
            cap = lab.text if lab is not None else ""
            k = texts.get(norm(cap)) if cap and not tp else None
            n.info["key"] = uniq(k or f"{prefix}.{tp}{slug(cap) if cap else 'field_%d_%d' % (n.x, n.y)}", n)
    # bare check boxes take the caption of the label right of them
    for n in all_nodes:
        if n.kind == "check" and n.info.get("bare") and "key" not in n.info:
            sib = n.parent.kids if n.parent else win.roots
            right = [s for s in sib if s.kind == "label" and abs(s.y - n.y) <= 3 and 0 <= s.x - (n.x + n.w) <= 6]
            cap = right[0].text if right else f"check_{n.x}_{n.y}"
            if right:
                right[0].info["for"] = n
                n.info["caption_label"] = right[0]
            k = texts.get(norm(cap))
            n.info["key"] = uniq(k or f"{prefix}.{slug(cap)}", n)
    # radios: one key per container
    groups = {}
    for n in all_nodes:
        if n.kind == "radio":
            groups.setdefault(id(n.parent), []).append(n)
    for members in groups.values():
        key, values = None, {}
        tp = tab_prefix.get(members[0].tab or "", "")
        for r in members:
            hit = radios.get(norm(r.text))
            if hit and not tp:
                key = key or hit[0]
                values[id(r)] = hit[1]
        o = members[0].info["ov"]
        if "radio_key" in o:
            key = o["radio_key"]
        if key is None:
            par = members[0].parent
            base = par.text if par is not None and par.kind == "group" and par.text.strip() else members[0].text
            key = f"{prefix}.{tp}{slug(base)}"
            key = uniq(key, members[0])
        for r in members:
            r.info["key"] = key
            r.info["val"] = r.info["ov"].get("val") or values.get(id(r)) or slug(r.text)
    return used


# ------------------------------------------------------------------ gates

def find_ref(win, ref, used_targets, tab=None, combos=None):
    m = re.match(r"\[(\w+(?:\.\d+)?)@(-?\d+),(-?\d+)\]", ref)
    nodes = list(win.all())
    if m:
        cls, x, y = m.group(1).upper(), int(m.group(2)) - win.sx, int(m.group(3)) - win.sy
        for n in nodes:
            if n.cls.upper() == cls and n.x == x and n.y == y:
                return n
            if n.kind in ("pick", "num") and n.x <= x < n.x + n.w and n.y <= y < n.y + n.h:
                return n
        return None
    if tab and tab != "(no tabs)":
        nodes = [n for n in nodes if n.tab == tab] or nodes
    ref2 = ref.strip()
    cands = [n for n in nodes if clean(n.text).replace("\n", " ") == clean(ref2).replace("\n", " ") or n.text.strip() == ref2]
    if not cands:
        cands = [n for n in nodes if norm(n.text) == norm(ref2) and norm(ref2)]
    cands = [c for c in cands if id(c) not in used_targets]
    # prefer controls that were disabled at capture time
    cands.sort(key=lambda c: (c.enabled, c.y, c.x))
    if cands:
        return cands[0]
    # the capture read a disabled box as empty: the value it shows once enabled names it
    free = [n for n in nodes if id(n) not in used_targets and not n.enabled]
    for n in sorted(free, key=lambda c: (c.y, c.x)):
        if n.kind == "combo" and ref2 in (n.info.get("items") or []):
            n.info["def_seen"] = ref2
            return n
    for n in sorted(free, key=lambda c: (c.y, c.x)):
        if n.kind in ("text", "memo", "num") and not n.text.strip():
            return n
    return None


def assign_gates(win, known):
    _, _, old_gates = known
    used_targets = set()
    conds = {}
    for e in win.deps:
        src = None
        for n in win.all():
            if n.kind in ("check", "radio") and (n.text.strip() == e["Control"].strip() or clean(n.text) == clean(e["Control"])) and (not e.get("Tab") or n.tab == e["Tab"] or e["Tab"] == "(no tabs)"):
                src = n
                break
        if src is None:
            continue
        if e.get("Popup"):
            src.info["popup"] = e["Popup"]
            src.info["popup_keeps"] = e["After"] != e["Before"]
        key = src.info.get("key")
        if not key:
            continue
        if src.kind == "radio":
            on_val, off_val = f"{key}=={src.info['val']}", f"{key}!={src.info['val']}"
        else:
            turned_on = e["After"] == "ON" or (e["Before"] == "off" and e["After"] == "off")
            on_val, off_val = (key, "!" + key) if turned_on else ("!" + key, key)
        for lst, cond in ((e.get("Enables") or [], on_val), (e.get("Disables") or [], off_val)):
            for ref in lst:
                if ref.startswith("("):
                    continue
                t = find_ref(win, ref, used_targets, e.get("Tab"))
                if t is None:
                    UNRESOLVED.append(f"{win.title}: {e['Control']} -> {ref}")
                if t is None or t is src:
                    continue
                used_targets.add(id(t))
                # a label gates with its input; a pick's inner pieces gate with the pick
                conds.setdefault(id(t), (t, set()))[1].add(cond)
    for _, (t, cs) in conds.items():
        eq = {c.split("==")[0] for c in cs if "==" in c}
        cs = {c for c in cs if not ("!=" in c and c.split("!=")[0] in eq)}
        t.info["gate"] = " & ".join(sorted(cs))
    # gates the capture could not see (a chain behind a disabled box) come from the app's earlier settings data
    by_key = {n.info["key"]: n for n in win.all() if n.info.get("key")}
    for n in win.all():
        k = n.info.get("key")
        if k and "gate" not in n.info and k in old_gates and old_gates[k].lstrip("!") in by_key and not n.enabled:
            n.info["gate"] = old_gates[k]
            n.info["on_from_app"] = True
    # labels follow their input
    for n in win.all():
        f = n.info.get("for")
        if n.kind == "label" and f is not None and "gate" in f.info and "gate" not in n.info:
            n.info["gate"] = f.info["gate"]
    # what stays disabled with no rule
    for n in win.all():
        if not n.enabled and "gate" not in n.info and not any("gate" in p.info or not p.enabled for p in parents_chain(n)):
            n.info["off"] = True


# ------------------------------------------------------------------ emit

KIND = {"help": "Help", "tabs": "Tabs", "page": "Page", "group": "Group", "panel": "Panel", "label": "Label", "check": "Check",
        "radio": "Radio", "button": "Button", "green": "Green", "tile": "Tile", "text": "Text", "memo": "Memo", "pick": "Pick",
        "num": "Num", "combo": "Combo", "date": "Date", "list": "List", "updown": "Panel", "scroll": "Scroll", "other": "Panel",
        "link": "Link", "grid": "Grid"}


def cs(s):
    return '"' + s.replace("\\", "\\\\").replace('"', '\\"').replace("\n", "\\n") + '"'


def combo_items(n, tile_no, combos):
    k = f"{tile_no}@{n.x},{n.y}"
    if k in combos:
        return combos[k]
    lab = n.info.get("label")
    cap = norm(lab.text) if lab is not None else ""
    port = {"handshake": "PORT_HANDSHAKE", "stopbits": "PORT_STOP", "parity": "PORT_PARITY", "databits": "PORT_DATA",
            "bitspersecond": "PORT_BAUD", "serialport": "PORT_COM", "port": "PORT_COM"}
    for p, name in port.items():
        if cap.startswith(p):
            return combos[name]
    return [n.text] if n.text else []


def emit_node(n, ind, tile_no, combos, out, replace):
    o = n.info.get("ov", {})
    if o.get("drop"):
        return
    kind = o.get("kind") or KIND.get(n.kind, "Panel")
    if n.kind == "label" and n.info.get("blue") and kind == "Label":
        kind = "Link"
    text = o.get("text", replace.get(n.text, n.text))
    if kind == "Group" and re.fullmatch(r"toolStrip\d*", text):
        kind, text = "Panel", ""  # a WinForms ToolStrip's control name, not a caption
    if kind not in ("Text", "Memo", "Pick", "Num", "Combo", "Date"):
        text = clean(text)
    else:
        text = text.rstrip()
    args = [f"K.{kind}", cs(text), str(n.x), str(n.y), str(n.w), str(n.h)]
    named = []
    key = n.info.get("key")
    if key and o.get("key") and kind in ("Button", "Label", "Panel"):
        named.append(f"key: {cs(key)}")
    if key and kind not in ("Label", "Link", "Button", "Green", "Group", "Panel", "Page", "Tabs", "Help", "Tile"):
        named.append(f"key: {cs(key)}")
        if n.kind == "radio":
            named.append(f"val: {cs(n.info['val'])}")
            if o.get("checked", n.info.get("on_state") or n.ticked == "ON"):
                named.append("def: \"True\"")
        elif n.kind == "check":
            named.append(f"def: {cs(o.get('def', 'True' if n.ticked == 'ON' else 'False'))}")
        else:
            d = o.get("def", n.info.get("def_seen", text))
            named.append(f"def: {cs(d)}")
    if kind == "Combo":
        items = o.get("items") or combo_items(n, tile_no, combos)
        named.append("items: [" + ", ".join(cs(i) for i in items) + "]")
    fg = o.get("fg") or (classify.color(n) if n.kind in ("label", "check", "radio", "group") else "")
    if fg and fg.upper() not in ("#000000",) and n.enabled:
        named.append(f"fg: {cs(fg)}")
    elif fg and not n.enabled and o.get("fg"):
        named.append(f"fg: {cs(fg)}")
    if n.kind in ("panel", "group", "page") and n.info.get("fill") or o.get("bg"):
        named.append(f"bg: {cs(o.get('bg') or classify.color(n, 'bg'))}")
    if n.info.get("side") == "right":
        named.append("right: true")
    if o.get("on") or n.info.get("gate"):
        named.append(f"on: {cs(o.get('on') or n.info['gate'])}")
    if n.info.get("off") and not o.get("enabled"):
        named.append("off: true")
    act = o.get("act", n.info.get("auto_act", ""))
    if act:
        named.append(f"act: {cs(act)}")
    if o.get("sample"):
        named.append(f"sample: {cs(o['sample'])}")
    if o.get("bold"):
        named.append("bold: true")
    if o.get("size"):
        named.append(f"size: {o['size']}")
    if o.get("font"):
        named.append(f"font: {cs(o['font'])}")
    if o.get("num") or (key and key in NUMBER_KEYS):
        named.append("num: true")
    if o.get("ro"):
        named.append("ro: true")
    if n.info.get("popup"):
        named.append(f"pop: {cs(n.info['popup'])}")
        if n.info.get("popup_keeps"):
            named.append("popKeeps: true")
    if o.get("cols"):
        named.append("cols: [" + ", ".join(cs(c) for c in o["cols"]) + "]")
    kids = [k for k in n.kids if k.kind not in ("scroll",)]
    extra = o.get("pages") or []
    line = "    " * ind + "F(" + ", ".join(args + named)
    if kids or extra:
        out.append(line + ", kids:")
        out.append("    " * ind + "[")
        for k in kids:
            emit_node(k, ind + 1, tile_no, combos, out, replace)
        for p in extra:
            out.append("    " * (ind + 1) + f"F(K.Page, {cs(p)}, {n.x + 4}, {n.y + 22}, {n.w - 8}, {n.h - 26}),")
        out.append("    " * ind + "]),")
    else:
        out.append(line + "),")


NUMBER_KEYS = set()
UNRESOLVED = []


def number_keys():
    src = open(os.path.join(ROOT, "Views", "SettingsDialogs.cs"), encoding="utf-8").read()
    m = re.search(r"NumberKeys = new\(StringComparer.OrdinalIgnoreCase\)\s*\{(.*?)\};", src, re.S)
    return set(re.findall(r'"([^"]+)"', m.group(1))) if m else set()


# what a pick box's "..." opens: key prefix -> (list, captured picker child or None)
PICKS = [
    ("inv.default_additional_tax", "taxes", "invoice.select_tax_definition"),
    ("gen.default_sales_tax", "taxes", "invoice.select_tax_definition"),
    ("gen.default_purchase_tax", "taxes", "invoice.select_tax_definition"),
    ("gen.default_", "units", None),
    ("gen.secondary_", "units", None),
    ("prn.", "reports", "printer.report_navigator"),
    ("code.location", "locations", "code_format.business_location_manager"),
    ("shop.location", "locations", "code_format.business_location_manager"),
    ("shop.register", "registers", None),
    ("cd.copy_from", "registers", None),
]


def auto_acts(win, children):
    """Buttons, links and tiles whose caption opens a captured child; pick boxes get their list."""
    for n in win.all():
        cap = clean(n.text)
        if n.kind in ("button", "label", "tile", "link") and cap and cap != "..." and cap in children:
            n.info["auto_act"] = "open:" + children[cap]
        if n.kind == "pick" and n.info.get("key"):
            for prefix, source, child in PICKS:
                if n.info["key"].startswith(prefix):
                    n.info["auto_act"] = f"pick:{source}:{n.info['key']}" + (f":{child}" if child else "")
                    break


def method_name(wid):
    return "".join(p.capitalize() for p in re.split(r"[^a-z0-9]+", wid) if p)


def main():
    deep = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "..", "..", "HDPOS_Investigation", "screenshots", "19_Settings_Deep")
    combos = json.load(open(os.path.join(HERE, "combos.json"), encoding="utf-8"))
    ov_all = json.load(open(os.path.join(HERE, "overrides.json"), encoding="utf-8"))
    replace = ov_all.get("_replace_text", {})
    known = existing_keys()
    NUMBER_KEYS.update(number_keys())
    out = ["// <auto-generated>",
           "// Made by tools/settings-layout/settings_gen.py from HDPOS_Investigation/screenshots/19_Settings_Deep.",
           "// Coordinates are the captured window coordinates (frame included), as in each tile's NOTES.md table.",
           "// Do not edit by hand: change overrides.json / combos.json and run the generator again.",
           "// </auto-generated>",
           "namespace SmartPOSv1.Views;", "",
           "internal static partial class SettingsLayouts", "{"]
    index = []
    report = []
    for folder, wid, prefix in TILES:
        path = os.path.join(deep, folder)
        tile_no = folder[:2]
        wins = []
        if wid not in MANAGERS:
            wins.append((wid, capture.load_main(path)))
        for caption, child in capture.load_children(path):
            if child.title in SKIP_CHILDREN:
                continue
            cid = f"{wid}.{slug(child.title, 30)}"
            if any(c == cid for c, _ in wins):
                cid += "_" + slug(caption, 20)
            child.info_caption = caption
            wins.append((cid, child))
        children = {clean(getattr(w, "info_caption", "")): c for c, w in wins if c != wid and clean(getattr(w, "info_caption", "")) not in ("", "...")}
        for cid, win in wins:
            classify.classify(win)
            collapse(win)
            ov = dict(ov_all.get(cid, {}))
            pre = ov.get("_prefix", prefix if "." not in cid else f"{prefix}.{slug(cid.split('.', 1)[1], 12)}")
            assign_keys(win, cid, pre, known, ov)
            for n in win.all():
                if n.kind == "combo":
                    n.info["items"] = n.info.get("ov", {}).get("items") or combo_items(n, tile_no, combos)
            assign_gates(win, known)
            auto_acts(win, children)
            seen = {f"{cid}@{n.x},{n.y}" for n in win.all()}
            for k in ov:
                if not k.startswith("_") and k not in seen:
                    print(f"WARNING unused override {k}")
            name = method_name(cid)
            index.append((cid, name, win.title))
            out.append(f"    /// <summary>{win.title.strip()} ({folder}{'' if cid == wid else ', child'}).</summary>")
            out.append(f"    public static LayoutSpec {name}() => new({cs(cid)}, {cs(win.title.strip())}, {win.w}, {win.h},")
            out.append("    [")
            for r in win.roots:
                if r.kind == "scroll":
                    continue
                emit_node(r, 2, tile_no, combos, out, replace)
            for extra in ov.get("_extra", []):
                out.append("        " + extra + ",")
            out.append("    ]);")
            out.append("")
            for n in win.all():
                if n.info.get("key") and n.kind in INPUTS + ("check", "radio"):
                    report.append(f"{cid}\t{n.info['key']}\t{n.kind}\t{n.text[:60]!r}\t{n.info.get('gate', '')}")
    out.append("    /// <summary>Every generated layout by id.</summary>")
    out.append("    public static readonly IReadOnlyDictionary<string, Func<LayoutSpec>> All = new Dictionary<string, Func<LayoutSpec>>")
    out.append("    {")
    for cid, name, _ in index:
        out.append(f"        [{cs(cid)}] = {name},")
    out.append("    };")
    out.append("}")
    text = "\n".join(out) + "\n"
    dst = os.path.join(ROOT, "Views", "SettingsLayouts.cs")
    with open(dst, "w", encoding="utf-8", newline="\r\n") as f:
        f.write(text)
    with open(os.path.join(HERE, "keys.tsv"), "w", encoding="utf-8") as f:
        f.write("layout\tkey\tkind\tcaptured text\tenabled when\n" + "\n".join(report) + "\n")
    for u in UNRESOLVED:
        print("enable rule target not found:", u)
    print(f"wrote {dst}: {len(index)} layouts, {len(report)} keyed controls")


if __name__ == "__main__":
    main()
