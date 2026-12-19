# -*- coding: utf-8 -*-
"""Repair table buckets, PDF topics, and settings CSV. Drop secret-looking setting names."""
from __future__ import annotations

import csv
import re
from collections import defaultdict
from pathlib import Path

ROOT = Path(r"f:\work\SaaS\SmartPOSv1\SmartPOSv1")
OUT = ROOT / "reports" / "original-system-map"
WORK = OUT / "_work"
TABLES_FILE = WORK / "original_tables.txt"
CFG = WORK / "configsettings.txt"

raw_tables = [
    ln.strip()
    for ln in TABLES_FILE.read_text(encoding="utf-8", errors="replace").splitlines()
    if ln.strip() and not ln.startswith("-")
]

# Order matters: first match wins. More specific rules first.
RULES = [
    ("OM_ENGINE", r"^tbl_OM_"),
    ("H_ACCOUNTS", r"FATransaction|^tbl_DYN_FAs$|FASetting|FATrace|AccountGroup|Financial|Bank|Journal|Tally"),
    ("G_MONEY", r"ReceivedPayment|PaymentDetail|Cheque|CreditNote|IssuedCheque|GiftCard|Coupon|StoreCredit|Loyalty|Penalty|FinanceAgenc|CreditCard|Paytm|PineLab|JIO|Gateway|Bolt"),
    ("B_PURCHASE", r"GRN|^tbl_DYN_POs$|POs_|Purchase|SupplierPayment"),
    ("D_RETURN", r"SalesReturn|Exchange"),
    ("C_SALE", r"SalesInvoice|InvoiceItem|InvoiceDeliver|Estimate|Offer|RoundOff|Delivery|KOT|Dining|AdvanceBooking|EInvoice|ZATCA|ChangePrice|SplitCommission"),
    ("E_STOCK", r"Stock|Warehouse|ItemLocation|TransferStock|SortDoc|SortDocument|Sorting|Reorder|Label|Batch|QuickStock|Container|LoadingDocument"),
    ("F_CASH", r"CashRegister|CRSession|TransferDocument|Currency|QuickCurrenc"),
    ("K_HIDDEN", r"Appointment|GiftCard|Loyalty|Label|MakePlan|MakeAndBreak|WishList|CustomerItem|TimeToken|Absent|TimeIn|CINote|CIWorkflow|CustomerReceipt|Note"),
    ("A_MASTERS_TAX", r"Tax|State"),
    ("A_MASTERS_ITEM", r"Item|Categor|Measuring|AlternateBarcode|Barcode|AdditionalImage|BOM|Package|Collection|PriceList|ItemPrice|HSN|AMC|Attachment"),
    ("A_MASTERS_PARTY", r"Customer|Supplier|Employee|Address|Contact|Login|Password|AccessRight|AccessRequest|Functionalit|Computer|Company|BusinessLocation|SimpleUser|LoggedIn"),
    ("I_SETTINGS", r"ConfigSetting|UserField|CodeFormat|Printer|Email|SMS|Schedule|Lookup|Code$|tbl_DYN_Codes|FilterHeirarch|OverrideResource|PrintNote|HelperNote|WhatsApp"),
    ("J_REPORTS", r"Report|Graph|Sticker|Dashboard|EventLog|Drill|SysEvent"),
    ("PAYROLL_HR", r"Salary|PaySlip|Leave|Holiday|Holida|Attendance|WorkShift|WorkBreak|CheckInOut|DailyAttendance"),
    ("SYNC_OFFLINE", r"Offline|DBConnection|ClosedDatabase|DataMovement|DataFile|LowWaterMark|SessionData|OTP|Captcha"),
    ("CRM_EXTRA", r"CRM|Lead|Enquir|Visit|Ticket|Channel|Entity|PFLocation|Recurring"),
]


def classify_table(name: str) -> str:
    for module, pat in RULES:
        if re.search(pat, name, re.I):
            return module
    unprefixed = name.replace("tbl_DYN_", "").replace("tbl_OM_", "")
    if "_" in unprefixed:
        return "LINK_TABLE"
    return "ORPHAN_NO_UI_YET"


counts = defaultdict(int)
rows = []
for t in raw_tables:
    mod = classify_table(t)
    counts[mod] += 1
    unprefixed = t.replace("tbl_DYN_", "").replace("tbl_OM_", "OM_")
    kind = "LINK" if "_" in t.replace("tbl_DYN_", "").replace("tbl_OM_", "") else "OBJECT"
    rows.append((t, unprefixed, mod, kind))

orphans = [t for t, u, m, k in rows if m == "ORPHAN_NO_UI_YET"]
print("ORPHANS", len(orphans))
for t in orphans:
    print(" ", t)

# rewrite 06 keeping header facts and replacing classification + list
old = (OUT / "06_DB_CONNECTION.md").read_text(encoding="utf-8")
head = old.split("## Table classification")[0]
parts = [
    head.rstrip(),
    "",
    "## Table classification (all 903)",
    "",
    "Classification is INFERRED from table name. A table can serve more than one screen; the first matching rule wins.",
    "`ORPHAN_NO_UI_YET` means no UI module was matched by name. It is listed, not dropped.",
    "",
    "| Bucket | Count |",
    "|---|---:|",
]
for k in sorted(counts):
    parts.append(f"| {k} | {counts[k]} |")
parts += [
    "",
    "## Full table list",
    "",
    "| Original table | Unprefixed | Bucket | Kind |",
    "|---|---|---|---|",
]
for t, u, mod, kind in rows:
    parts.append(f"| `{t}` | `{u}` | {mod} | {kind} |")
(OUT / "06_DB_CONNECTION.md").write_text("\n".join(parts) + "\n", encoding="utf-8")
print("BUCKETS", dict(counts))

# PDF topics from filename only
TOPIC_RULES = [
    ("OUT_OF_APP_SCOPE", r"install|upgrade|license key|licence|computer id|\.net 3\.5|sql server 2008|prerequisite|subscription|raise a ticket|submit an error|unable to validate license|registration window|system requirement"),
    ("DB_OPS", r"database|sqlite|disconnected|synchron|sql server|backup|restore|rebuild index|auto close"),
    ("K_HIDDEN", r"gift card|loyalty|coupon|label number|labels |appointment|dining|kot|bom|make plan|make & break|auto make|package|wish list|time token|salary|service and repair|customer receipt|round off|cash register session|cr session|amc"),
    ("H_ACCOUNTS", r"financial|ledger|trial balance|balance sheet|profit|bank reconcil|accounting|journal|expense"),
    ("F_CASH", r"cash register|cash transfer|denomination|petty cash|mismatch amount"),
    ("G_MONEY", r"receive payment|make payment|cheque|credit note|advance amount|store credit|pending amount|pending payment"),
    ("D_RETURN", r"sales return|composite sales|exchange old|exchange an item"),
    ("E_STOCK", r"stock|warehouse|stock transfer|reorder|dump stock|sorting|transit|opening stock"),
    ("B_PURCHASE", r"\bgrn\b|purchase|supplier|purchase order|\bpo\b|received item"),
    ("J_REPORTS", r"report|barcode sticker|sticker|dashboard|graph|gstr"),
    ("I_SETTINGS", r"setting|currency|printer|weighing|pole display|code format|user field|translation|language|idle logout|logo|india gst|gst compliant"),
    ("C_SALE", r"invoice|billing|pay now|express pay|estimate|offer|discount|delivery|hold invoice|pictorial|tax on invoice|spot discount"),
    ("A_MASTERS", r"item|customer|employee|category|tax structure|price list|measuring unit|business location|login|password|access right|company"),
]


def topic_from_name(name: str) -> str:
    blob = name.lower()
    for topic, pat in TOPIC_RULES:
        if re.search(pat, blob, re.I):
            return topic
    return "OTHER"


cat = (OUT / "09_PDF_UNION_CATALOGUE.md").read_text(encoding="utf-8")
new_lines = []
topic_counts = defaultdict(int)
for ln in cat.splitlines():
    m = re.match(r"\| (\d+) \| `([^`]+)` \| ([^|]+) \| (\d+) \| ([^|]+) \| ([^|]+) \|", ln)
    if m:
        num, name, folders, copies, _old, extract = m.groups()
        topic = topic_from_name(name)
        topic_counts[topic] += 1
        new_lines.append(f"| {num} | `{name}` | {folders.strip()} | {copies} | {topic} | {extract.strip()} |")
    else:
        new_lines.append(ln)
# insert topic count block after intro if missing
text = "\n".join(new_lines)
if "## Topic counts" not in text:
    block = ["", "## Topic counts (filename rules, INFERRED)", "", "| Topic | Unique PDFs |", "|---|---:|"]
    for k in sorted(topic_counts):
        block.append(f"| {k} | {topic_counts[k]} |")
    block.append("")
    text = text.replace("| # | Primary file |", "\n".join(block) + "\n| # | Primary file |")
(OUT / "09_PDF_UNION_CATALOGUE.md").write_text(text + "\n", encoding="utf-8")
print("TOPICS", dict(topic_counts))

# Settings: names only, no values
SCREEN_HINTS = [
    (r"Offer", "Billing F12 / offer engine"),
    (r"ExpressPay|Returnable", "Express Pay / Returnable Amount"),
    (r"GST|Tax|InState|OutOfState", "Tax / GST billing and GRN"),
    (r"NegativeStock|ZeroStock", "Billing add-item warnings / stock views"),
    (r"CashRegister|CRSession|Denomination", "Cash register / denomination"),
    (r"Print|Printer", "Print invoice / reports"),
    (r"Backup", "Backup"),
    (r"Idle|Logout", "Idle logout"),
    (r"Round", "Round off"),
    (r"Loyalty", "Loyalty"),
    (r"Gift", "Gift card"),
    (r"Weigh", "Weighing scale"),
    (r"Batch", "Batch items"),
    (r"Customer", "Customer / billing"),
    (r"Discount|Spot", "Discount"),
    (r"Hold", "Hold invoice"),
    (r"Price|MRP|Cost", "Price / MRP / below-cost warning"),
    (r"Label", "Labels"),
    (r"Commission|Commision", "Sales executive commission"),
    (r"EInvoice|EInvoic", "E-invoice"),
    (r"Advance", "Advance booking / advance amount"),
]

gate_rows = [["setting", "raw_name", "screens_affected", "evidence"]]
seen = set()
skipped_secret = 0
for ln in CFG.read_text(encoding="utf-8", errors="replace").splitlines():
    if "|" not in ln or ln.startswith("SettingName") or ln.startswith("-"):
        continue
    raw = ln.split("|", 1)[0].strip()
    short = re.sub(r"^[A-Za-z0-9]{6,12}_", "", raw)
    short = re.sub(r"^HDAdmin_", "", short)
    if not re.match(r"^[A-Za-z][A-Za-z0-9_]*$", short):
        skipped_secret += 1
        continue
    if short in seen:
        continue
    seen.add(short)
    screens = "UNTESTED"
    for pat, hint in SCREEN_HINTS:
        if re.search(pat, short, re.I):
            screens = hint
            break
    gate_rows.append([short, raw if re.match(r"^[A-Za-z0-9_]+$", raw) else short, screens, "SCHEMA ConfigSettings name only; value omitted; screen link INFERRED"])

with (OUT / "08_SETTINGS_GATES.csv").open("w", encoding="utf-8", newline="") as f:
    csv.writer(f).writerows(gate_rows)
print("SETTINGS", len(seen), "SKIPPED_NON_NAME", skipped_secret)

# do not keep the value dump
if CFG.exists():
    CFG.unlink()
    print("REMOVED configsettings value dump")
