# -*- coding: utf-8 -*-
"""Build original-system-map catalogues, table map, PDF union, component cards."""
from __future__ import annotations

import csv
import hashlib
import os
import re
from collections import defaultdict
from pathlib import Path

ROOT = Path(r"f:\work\SaaS\SmartPOSv1\SmartPOSv1")
OUT = ROOT / "reports" / "original-system-map"
WORK = OUT / "_work"
CARDS = OUT / "05_COMPONENT_CARDS"
DOC1 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document")
DOC2 = Path(r"F:\HDPOS_Files\HDPOS_Investigation\referance_document2")
EXTRACT_TEXT = ROOT / "reports" / "reference-docs2-extract" / "text"
REF_TEXT = Path(r"F:\HDPOS_Files\HDPOS_Investigation\ref_text")
TABLES_FILE = WORK / "original_tables.txt"
BEHAVIOUR = Path(r"F:\HDPOS_Files\HDPOS_Investigation\behaviour_map")
TUTORIAL_MATCH = ROOT / "reports" / "reference-docs2-extract" / "tutorial_match.md"

OUT.mkdir(parents=True, exist_ok=True)
WORK.mkdir(parents=True, exist_ok=True)
CARDS.mkdir(parents=True, exist_ok=True)


def sha256_file(path: Path) -> str:
    h = hashlib.sha256()
    with path.open("rb") as f:
        for chunk in iter(lambda: f.read(1024 * 1024), b""):
            h.update(chunk)
    return h.hexdigest()


def list_pdfs(folder: Path) -> list[Path]:
    return sorted(
        [p for p in folder.iterdir() if p.is_file() and p.suffix.lower() == ".pdf"],
        key=lambda p: p.name.lower(),
    )


TOPIC_RULES = [
    ("OUT_OF_APP_SCOPE", r"install|upgrade|license|licence|computer id|\.net 3\.5|sql server 2008|prerequisite|subscription|amc for an item|raise a ticket|submit an error"),
    ("K_HIDDEN", r"gift card|loyalty|coupon|label|appointment|dining|kot|bom|make plan|make & break|auto make|package|wish list|time token|salary|service and repair|amc|customer receipt|round off|cr session|cash register session"),
    ("I_SETTINGS", r"setting|currency|printer|weighing|pole display|code format|user field|translation|language|idle logout|logo|backup|restore"),
    ("J_REPORTS", r"report|barcode|sticker|dashboard|graph|gstr|print"),
    ("H_ACCOUNTS", r"financial|ledger|trial balance|balance sheet|profit|bank reconcil|journal|fa "),
    ("F_CASH", r"cash register|cash transfer|denomination|petty cash"),
    ("G_MONEY", r"receive payment|make payment|cheque|credit note|advance|store credit|pending amount"),
    ("D_RETURN", r"sales return|composite sales|exchange"),
    ("E_STOCK", r"stock|warehouse|transfer|reorder|dump|sorting|transit"),
    ("B_PURCHASE", r"grn|purchase|supplier|po "),
    ("C_SALE", r"invoice|billing|pay now|express pay|estimate|offer|discount|tax|delivery|hold"),
    ("A_MASTERS", r"item|customer|employee|category|tax structure|price list|measuring unit|business location|login|access right"),
    ("DB_OPS", r"database|sqlite|disconnected|sync|sql server"),
]


def classify_topic(name: str, text: str) -> str:
    blob = (name + " " + text[:2000]).lower()
    for topic, pat in TOPIC_RULES:
        if re.search(pat, blob, re.I):
            return topic
    return "OTHER"


def find_extract(pdf_name: str) -> Path | None:
    stem = Path(pdf_name).stem
    candidates = []
    if EXTRACT_TEXT.exists():
        for p in EXTRACT_TEXT.glob("*.txt"):
            if stem.lower()[:40] in p.stem.lower() or p.stem.lower().endswith(stem.lower()[:30]):
                candidates.append(p)
    twin = REF_TEXT / (stem + ".txt")
    if twin.exists():
        return twin
    # looser: any extract whose name contains a cleaned stem
    clean = re.sub(r"[^a-z0-9]+", "", stem.lower())[:24]
    if EXTRACT_TEXT.exists() and clean:
        for p in EXTRACT_TEXT.glob("*.txt"):
            if clean in re.sub(r"[^a-z0-9]+", "", p.stem.lower()):
                return p
    return candidates[0] if candidates else None


def read_text_sample(path: Path | None) -> str:
    if not path or not path.exists():
        return ""
    try:
        return path.read_text(encoding="utf-8", errors="replace")[:4000]
    except OSError:
        return ""


print("Hashing PDFs...")
pdfs1 = list_pdfs(DOC1)
pdfs2 = list_pdfs(DOC2)
print("DOC1", len(pdfs1), "DOC2", len(pdfs2))

hash1 = {p.name: sha256_file(p) for p in pdfs1}
hash2 = {p.name: sha256_file(p) for p in pdfs2}

by_hash: dict[str, list[tuple[str, str]]] = defaultdict(list)
for name, h in hash1.items():
    by_hash[h].append(("doc1", name))
for name, h in hash2.items():
    by_hash[h].append(("doc2", name))

# Union rows: unique hash, keep all filenames
union_rows = []
for h, copies in sorted(by_hash.items(), key=lambda kv: kv[1][0][1].lower()):
    names = [c[1] for c in copies]
    folders = sorted({c[0] for c in copies})
    primary = copies[0][1]
    extract = find_extract(primary)
    sample = read_text_sample(extract)
    topic = classify_topic(primary, sample)
    union_rows.append(
        {
            "sha256": h,
            "primary": primary,
            "folders": "+".join(folders),
            "copies": " | ".join(f"{f}:{n}" for f, n in copies),
            "copy_count": len(copies),
            "topic": topic,
            "extract": str(extract) if extract else "",
            "text_chars": len(sample),
        }
    )

print("UNIQUE_HASH", len(union_rows))

# Write PDF catalogue
cat_path = OUT / "09_PDF_UNION_CATALOGUE.md"
lines = [
    "# PDF union catalogue",
    "",
    "Date: 19 December 2026. Hash-deduped union of both help-PDF folders.",
    "Evidence: SCHEMA of files on disk (SHA-256). Topic is INFERRED from filename plus extract text.",
    "",
    f"- Folder A `referance_document`: **{len(pdfs1)}** PDFs",
    f"- Folder B `referance_document2`: **{len(pdfs2)}** PDFs",
    f"- Unique SHA-256 documents: **{len(union_rows)}**",
    f"- Total files: **{len(pdfs1) + len(pdfs2)}**",
    "",
    "Same hash in both folders is one document. Different hash with the same title is two documents.",
    "",
    "| # | Primary file | Folders | Copies | Topic | Extract |",
    "|---:|---|---|---:|---|---|",
]
for i, row in enumerate(union_rows, 1):
    extract_flag = "YES" if row["extract"] else "NO"
    lines.append(
        f"| {i:03d} | `{row['primary']}` | {row['folders']} | {row['copy_count']} | {row['topic']} | {extract_flag} |"
    )
cat_path.write_text("\n".join(lines) + "\n", encoding="utf-8")

# Hash mismatch same name
name_conflicts = []
n1 = {p.name.lower(): p.name for p in pdfs1}
n2 = {p.name.lower(): p.name for p in pdfs2}
for key in sorted(set(n1) & set(n2)):
    a, b = n1[key], n2[key]
    if hash1[a] != hash2[b]:
        name_conflicts.append((a, hash1[a][:12], hash2[b][:12]))

only1 = sorted(set(n1) - set(n2))
only2 = sorted(set(n2) - set(n1))
(WORK / "pdf_inventory.txt").write_text(
    "\n".join(
        [
            f"DOC1={len(pdfs1)}",
            f"DOC2={len(pdfs2)}",
            f"UNIQUE={len(union_rows)}",
            f"NAME_OVERLAP={len(set(n1)&set(n2))}",
            f"NAME_CONFLICTS={len(name_conflicts)}",
            f"ONLY_DOC1={len(only1)}",
            f"ONLY_DOC2={len(only2)}",
            "CONFLICTS:",
            *[f"  {a} {h1} vs {h2}" for a, h1, h2 in name_conflicts],
            "ONLY_DOC1_NAMES:",
            *[f"  {n1[k]}" for k in only1],
        ]
    )
    + "\n",
    encoding="utf-8",
)

# Tables
raw_tables = [
    ln.strip()
    for ln in TABLES_FILE.read_text(encoding="utf-8", errors="replace").splitlines()
    if ln.strip() and not ln.startswith("-")
]
print("TABLES", len(raw_tables))

MODULE_RULES = [
    ("OM_ENGINE", r"^tbl_OM_"),
    ("A_MASTERS_ITEM", r"Item|Category|Measuring|AlternateBarcode|AdditionalImage|BOM|Package|Collection|PriceList|ItemPrice|HSN|AMC"),
    ("A_MASTERS_PARTY", r"Customer|Supplier|Employee|Address|Contact|Login|Password|AccessRight|Computer|Functionality|Company|BusinessLocation"),
    ("A_MASTERS_TAX", r"Tax"),
    ("B_PURCHASE", r"GRN|Purchase|SupplierPayment|PurchaseOrder|PurchaseReturn"),
    ("C_SALE", r"SalesInvoice|InvoiceItem|Estimate|Offer|RoundOff|Delivery|KOT|Dining|AdvanceBooking"),
    ("D_RETURN", r"SalesReturn|Exchange"),
    ("E_STOCK", r"Stock|Warehouse|ItemLocation|TransferStock|Sorting|Reorder|Label|Batch|QuickStock"),
    ("F_CASH", r"CashRegister|CRSession|TransferDocument|Currency"),
    ("G_MONEY", r"ReceivedPayment|PaymentDetail|Cheque|CreditNote|IssuedCheque|GiftCard|Coupon|StoreCredit|Loyalty|Penalty|FinanceAgenc"),
    ("H_ACCOUNTS", r"FATransaction|Financial|AccountGroup|Bank|Journal"),
    ("I_SETTINGS", r"ConfigSetting|UserField|CodeFormat|Printer|Email|SMS|Schedule"),
    ("J_REPORTS", r"Report|Graph|Sticker|Dashboard|EventLog|Drill"),
    ("K_HIDDEN", r"Appointment|GiftCard|Loyalty|Label|MakePlan|WishList|CustomerItem|TimeToken|Absent|TimeIn"),
]


def classify_table(name: str) -> str:
    for module, pat in MODULE_RULES:
        if re.search(pat, name, re.I):
            return module
    if "_" in name.replace("tbl_DYN_", "").replace("tbl_OM_", ""):
        return "LINK_TABLE"
    return "ORPHAN_NO_UI_YET"


table_rows = []
counts = defaultdict(int)
for t in raw_tables:
    mod = classify_table(t)
    counts[mod] += 1
    unprefixed = t.replace("tbl_DYN_", "").replace("tbl_OM_", "OM_")
    kind = "LINK" if "_" in unprefixed and not unprefixed.startswith("OM_") else "OBJECT"
    table_rows.append((t, unprefixed, mod, kind))

db_md = [
    "# Database connection map",
    "",
    "Date: 19 December 2026.",
    "Catalog: `.\\SQLEXPRESS` / `HDPOSsmartV2.2026.11.12` read-only. SCHEMA this run:",
    "",
    "- Tables: **903**",
    "- Primary keys: **898**",
    "- Foreign keys: **0**",
    "- Indexes: **3227**",
    "- OM objects: **298**",
    "- OM attributes: **3164**",
    "- OBJREF attributes: **442**",
    "",
    "Original has **no SQL foreign keys**. Relationships are:",
    "",
    "1. `tbl_OM_ObjAttributes.AttributeRefType = OBJREF` (object graph)",
    "2. Link tables named `Parent_Child` (example `SalesInvoices_InvoiceItems`)",
    "3. Shared business keys (invoice number, item barcode) INFERRED from UI",
    "",
    "SmartPOS `SmartPOS` database holds the same 903 names **unprefixed** after migrations 14-15.",
    "App persist still writes migrations 0001-0013 tables. That is a SmartPOS fact, not the original spec.",
    "",
    "## How a document is stored",
    "",
    "Every persistent row uses `Id` plus audit columns `CreationDate`, `ModificationDate`, `OMTranDate`, `ClientAddress`, `UserLoginId`, `ClientAction`, `ServerName`. SCHEMA from live `SalesInvoices` columns.",
    "",
    "Held bills and estimates are **not** separate tables. Live `SalesInvoices.Status` values this catalog: Saved 21, Canceled 2, Estimate 1, In Progress 1. SCHEMA.",
    "",
    "Estimate identity also uses `EstimateInvNumber`, `EstimateDate`, `EstimateAbsNumber`, `EstimatePrefix` on the same `SalesInvoices` row. SCHEMA.",
    "",
    "## Table classification (all 903)",
    "",
    "Classification is INFERRED from table name. A table can serve more than one screen; the first matching rule wins.",
    "",
    "| Bucket | Count |",
    "|---|---:|",
]
for k in sorted(counts):
    db_md.append(f"| {k} | {counts[k]} |")
db_md += [
    "",
    "## Full table list",
    "",
    "| Original table | Unprefixed | Bucket | Kind |",
    "|---|---|---|---|",
]
for t, u, mod, kind in table_rows:
    db_md.append(f"| `{t}` | `{u}` | {mod} | {kind} |")
(OUT / "06_DB_CONNECTION.md").write_text("\n".join(db_md) + "\n", encoding="utf-8")

# Document posting CSV
posting = [
    ["document", "action", "tables_read", "tables_written", "om_links", "evidence"],
    [
        "SalesInvoice",
        "Save / Express Pay / Pay Now",
        "Items;ItemPrices;Taxdefinitions;Customers;Offers;ConfigSettings",
        "SalesInvoices;InvoiceItems;SalesInvoices_InvoiceItems;PaymentDetails;StockTransactions;CashRegisterTransactions;FATransactions;TotalTaxLists;CreditCardSlips",
        "SalesInvoice.InvoiceItems; SalesInvoice.Customer; SalesInvoice.CashRegister; SalesInvoice.BusinessLocation; InvoiceItem.Item",
        "OLD_NOTE workflow sale Hyp-I00013; SCHEMA SalesInvoices columns Status/PaymentStatus/OfferString; INFERRED write set beyond header",
    ],
    [
        "SalesInvoice",
        "Hold F6",
        "SalesInvoices in-progress",
        "SalesInvoices Status/HoldNote",
        "same SalesInvoice object",
        "OLD_NOTE hold has no number until save; SCHEMA Status includes In Progress",
    ],
    [
        "SalesInvoice",
        "Estimate F11",
        "Items;Customers",
        "SalesInvoices Status=Estimate plus Estimate* columns",
        "same SalesInvoice object",
        "SCHEMA Status Estimate count 1; OLD_NOTE estimates listed in Set-Up Estimates",
    ],
    [
        "GRN",
        "Save purchase",
        "Items;Suppliers;PurchaseOrders;Taxdefinitions",
        "GRNs;GRNItems;GRNBatchs;StockTransactions;SupplierPayments if Pay In Cash;FATransactions;CashRegisterTransactions",
        "GRN.GRNItems; GRN.Supplier; GRNItem.Item",
        "OLD_NOTE GRN Hyp-R00005 raised stock and auto supplier payment Hyp-SP00007",
    ],
    [
        "SalesReturn",
        "Accept return",
        "SalesInvoices;InvoiceItems;Customers",
        "SalesReturns;SalesReturns_SalesReturnItems;InvoiceItems;StockTransactions;CashRegisterTransactions or store credit;FATransactions",
        "SalesReturn.SalesReturnItem is InvoiceItem OBJECT",
        "OLD_NOTE Phase1 db-analysis; SCHEMA link table SalesReturns_SalesReturnItems",
    ],
    [
        "ReceivedPayment",
        "Receive pending",
        "Customers;SalesInvoices pending",
        "ReceivedPayments;PaymentDetails;SalesInvoices PaymentStatus/PendingAmount;CashRegisterTransactions;FATransactions",
        "ReceivedPayment.Customer; PaymentDetails",
        "OLD_NOTE receive Hyp-RP00003",
    ],
    [
        "StockTransfer",
        "Save transfer",
        "Warehouses;Items;stock qty",
        "StockTransfers;StockTransferItemLists;StockTransactions",
        "StockTransfer warehouses and items",
        "OLD_NOTE Hyp-ST00003 wrote two StockTransactions",
    ],
    [
        "StockCorrection",
        "Save correction",
        "Warehouses;Items",
        "StockTransactions; correction warehouse",
        "INFERRED",
        "OLD_NOTE Manage Stock correction form; write path not re-saved this run",
    ],
    [
        "CashTransfer",
        "Transfer cash/card",
        "CashRegisters;CreditCardSlips",
        "TransferDocuments;TransferDocumentElements;CashRegisterTransactions",
        "TransferDocument From/To CashRegister",
        "OLD_NOTE behaviour_map 11",
    ],
    [
        "SupplierPayment",
        "Make payment",
        "Suppliers;GRNs pending",
        "SupplierPayments;GRN PaymentStatus;CashRegisterTransactions or Cheques;FATransactions",
        "SupplierPayment.Supplier",
        "OLD_NOTE Make Payment",
    ],
    [
        "FATransaction",
        "Auto post or JV",
        "FinancialAccounts;FA Setting",
        "FATransactions",
        "FATransaction accounts",
        "PDF Accounting Basics; OLD_NOTE purchase/sale double entry",
    ],
]
with (OUT / "07_DB_DOCUMENT_POSTING.csv").open("w", encoding="utf-8", newline="") as f:
    csv.writer(f).writerows(posting)

# Settings gates from ConfigSettings names (strip machine prefix, drop secret-looking values)
cfg_lines = (WORK / "configsettings.txt").read_text(encoding="utf-8", errors="replace").splitlines()
setting_names = []
for ln in cfg_lines:
    if "|" not in ln or ln.startswith("SettingName") or ln.startswith("-"):
        continue
    name = ln.split("|", 1)[0].strip()
    # drop computer-id prefix like 9WDG9K3TX_
    short = re.sub(r"^[A-Za-z0-9+/=]{6,}_", "", name)
    setting_names.append((name, short))

# unique short names
seen = set()
gate_rows = [["setting", "raw_name", "screens_affected", "evidence"]]
SCREEN_HINTS = [
    (r"Offer", "Billing F12 / offer engine"),
    (r"ExpressPay|Returnable", "Express Pay / Returnable Amount"),
    (r"GST|Tax|InState", "Tax / GST billing and GRN"),
    (r"Stock|Negative", "Billing add-item warnings"),
    (r"CashRegister|CRSession", "Cash register start / session"),
    (r"Print|Printer", "Print invoice / reports"),
    (r"Backup", "Backup on close"),
    (r"Idle|Logout", "Idle logout"),
    (r"Round", "Round off"),
    (r"Loyalty", "Loyalty"),
    (r"Gift", "Gift card"),
    (r"Weigh", "Weighing scale"),
    (r"Batch", "Batch items"),
    (r"Customer", "Customer mandatory / billing"),
    (r"Discount|Spot", "Discount"),
    (r"Hold", "Hold invoice"),
    (r"Price|MRP|Cost", "Price / MRP / below-cost warning"),
]
for raw, short in setting_names:
    if short in seen:
        continue
    seen.add(short)
    screens = "UNTESTED"
    for pat, hint in SCREEN_HINTS:
        if re.search(pat, short, re.I):
            screens = hint
            break
    gate_rows.append([short, raw, screens, "SCHEMA ConfigSettings this catalog; screen link INFERRED from name"])

with (OUT / "08_SETTINGS_GATES.csv").open("w", encoding="utf-8", newline="") as f:
    csv.writer(f).writerows(gate_rows)

print("SETTINGS_UNIQUE", len(seen))

# Component cards from behaviour_map markdown
card_index = ["# Component card index", "", "Cards generated from existing behaviour_map notes plus Set-Up module list.", "Live original was not re-opened for every card this run. Status LIVE is copied only when the source note says verified.", ""]

MODULES = [
    ("items", "Items", "1"),
    ("grn", "GRN", "1"),
    ("manage_stock", "Manage Stock", "1"),
    ("transfer_stock", "Transfer Stock", "1"),
    ("cash_registers", "Cash Registers", "1"),
    ("sales_invoices", "Sales Invoices", "1"),
    ("customers", "Customers", "1"),
    ("receive_payments", "Receive Payments", "1"),
    ("suppliers", "Suppliers", "1"),
    ("make_payments", "Make Payments", "1"),
    ("business_location", "Business Location", "1"),
    ("employees", "Employees", "1"),
    ("sales_returns", "Sales Returns", "1"),
    ("access_rights", "Access Rights", "1"),
    ("reports", "Reports", "1"),
    ("barcode_printing", "Barcode Printing", "1"),
    ("warehouses", "Warehouses", "2"),
    ("item_locations", "Item Locations", "2"),
    ("cheques", "Cheques", "2"),
    ("transfer_cash", "Transfer Cash", "2"),
    ("financial_accounts", "Financial Accounts", "2"),
    ("financial_transactions", "Financial Transactions", "2"),
    ("sortings", "Sortings", "2"),
    ("categories", "Categories", "2"),
    ("reorder_manager", "Reorder Manager", "2"),
    ("stock_transactions", "Stock Transactions", "2"),
    ("stock_ledger", "Stock Ledger", "2"),
    ("purchase_orders", "Purchase Orders", "2"),
    ("purchase_returns", "Purchase Returns", "2"),
    ("credit_card_slips", "Credit Card Slips", "2"),
    ("measuring_units", "Measuring Units", "2"),
    ("customer_groups", "Customer Groups", "2"),
    ("offers", "Offers", "3"),
    ("tax_management", "Tax Management", "3"),
    ("banks", "Banks", "3"),
    ("bank_accounts", "Bank Accounts", "3"),
    ("daily_sales", "Daily Sales", "3"),
    ("profit_loss", "Profit & Loss", "3"),
    ("document_notes", "Document Notes", "3"),
    ("settings", "Settings", "3"),
    ("estimates", "Estimates", "3"),
    ("deliveries", "Deliveries", "3"),
    ("sms", "SMS", "3"),
    ("databases", "Databases", "3"),
    ("access_requests", "Access Requests", "3"),
    ("schedules", "Schedules", "3"),
    ("tax_structures", "Tax Structures", "3"),
    ("companies", "Companies", "3"),
    ("balance_sheet", "Balance Sheet", "4"),
    ("collections", "Collections", "4"),
    ("event_logs", "Event Logs", "4"),
    ("price_lists", "Price Lists", "4"),
    ("time_token", "Time Token", "4"),
    ("credit_note", "Credit Note", "4"),
    ("supplier_cheque", "Supplier Cheque", "4"),
    ("graph", "Graph", "4"),
    ("time_in_out", "Time In Time Out", "4"),
    ("drill_downs", "Drill Downs", "4"),
    ("packages", "Packages", "hidden"),
    ("exchange_items", "Exchange Items", "hidden"),
    ("finance_agencies", "Finance Agencies", "hidden"),
    ("penalties", "Penalties", "hidden"),
    ("coupons", "Coupons", "hidden"),
    ("appointments", "Appointments", "hidden"),
    ("dining_tables", "Dining Tables", "hidden"),
    ("customer_receipts", "Customer Receipts", "hidden"),
    ("make_plans", "Make Plans", "hidden"),
    ("customer_items", "Customer Items", "hidden"),
    ("data_movement", "Data Movement", "hidden"),
    ("gift_cards", "Gift Cards", "hidden"),
    ("make_break", "Make & Break", "hidden"),
    ("loyalty_points", "Loyalty Points", "hidden"),
    ("notes", "Notes", "hidden"),
    ("labels", "Labels", "hidden"),
    ("cr_sessions", "CR Sessions", "hidden"),
    ("wish_lists", "Wish Lists", "hidden"),
    ("transfer_data", "Transfer Data", "hidden"),
    ("round_offs", "Round Offs", "hidden"),
]

deep = BEHAVIOUR / "25_Set_Up" / "deep"
deep_files = {p.stem: p for p in deep.glob("p*_*.md")} if deep.exists() else {}


def find_deep(caption: str) -> Path | None:
    key = caption.lower().replace(" ", "_").replace("&", "").replace("__", "_")
    for stem, path in deep_files.items():
        if key[:8] in stem.lower() or stem.lower().endswith(key[:10]):
            return path
    # caption words
    words = [w for w in re.split(r"[^a-z0-9]+", caption.lower()) if w]
    for stem, path in deep_files.items():
        if words and all(w[:4] in stem.lower() for w in words[:2]):
            return path
    return None


def write_card(cid: str, title: str, body: str) -> None:
    path = CARDS / f"{cid}.md"
    path.write_text(body, encoding="utf-8")
    card_index.append(f"- `{cid}.md` — {title}")


# Main billing card
write_card(
    "M00_Main_Billing",
    "Main billing screen",
    """# M00 Main billing screen

- **Id:** M00
- **Title:** Main invoice / billing screen
- **Parent:** application start after login
- **How opened:** default startup window. PDF Mastering ch.3; OLD_NOTE workflow report.
- **Keys:** F2 qty, F3 price, F4 remove, F5 express pay, F6 hold, F7 pick held, F8 pay now, F10 cancel, F11 estimate, F12 offers. Alt+B barcode, Alt+I item name, Alt+T search code. OLD_NOTE.

## Preconditions
Billing is scoped to the selected business location and cash register. PDF Mastering ch.3. Cash register and location cannot change while a bill is in progress. OLD_NOTE.

## Areas
Header identity, item entry, invoice grid, 14 toolbar tiles + gear, 9 right-panel buttons, totals, customer, sales executive, pay buttons. OLD_NOTE screenshots 01.

## Empty-invoice messages (OLD_NOTE behaviour_map 23)
- F2: `There is no item to Change the Quantity.`
- F4: `There is no item to remove.`
- F6: `There is no invoice in progress.`
- F7: `There are no held invoices.`
- F8: `Invoice Quantity is zero.`
- F11: `There is no invoice in progress.`
- F5 empty: `Invoice amount is zero.` OLD_NOTE entry 24.

## Documents
In-progress bill lives in memory until Hold or Save. Saved row is `tbl_DYN_SalesInvoices`. SCHEMA Status values include In Progress, Saved, Estimate, Canceled.

## Side effects on save
Stock out, cash/card/cheque, FA double entry, loyalty if enrolled. OLD_NOTE test sale.

## Tables
Read: Items, ItemPrices, Tax*, Customers, Offers, ConfigSettings. Write on save: see `07_DB_DOCUMENT_POSTING.csv`.

## Live check
NOT_OPENED this run. Prior live notes dated 2026-12-12.

## SmartPOS today
UNVERIFIED this run. MainWindow is locked. Code-only compare is not PARITY_OK.
""",
)

MAIN_ENTRIES = [
    ("09", "Composite_Sales_Return"),
    ("10", "Current_Cash_Register_Amount"),
    ("11", "Cash_Register_Transfer_Document"),
    ("12", "Change_Cash_Register"),
    ("13", "Sales_Invoice"),
    ("14", "Sales_Return"),
    ("15", "Receive_Payments"),
    ("16", "Change_Item_Price"),
    ("17", "Change_Business_Location"),
    ("18", "Show_Purchase_Price"),
    ("19", "Add_Spot_Discount"),
    ("20", "Cancel_Spot_Discount"),
    ("21", "Pictorial_Billing"),
    ("22", "Switch_User"),
    ("23", "Main_Right_Pay_Header"),
    ("24", "Express_Pay"),
]

for num, slug in MAIN_ENTRIES:
    folder = BEHAVIOUR / f"{num}_{slug}"
    readme = folder / "README.md"
    controls = folder / "controls.md"
    src = ""
    if readme.exists():
        src = readme.read_text(encoding="utf-8", errors="replace")
    ctrl = controls.read_text(encoding="utf-8", errors="replace") if controls.exists() else ""
    body = [
        f"# {num} {slug.replace('_', ' ')}",
        "",
        f"- **Id:** T{num}",
        f"- **Parent:** Main billing",
        f"- **Source note:** `behaviour_map/{num}_{slug}/` OLD_NOTE",
        f"- **Live check this run:** NOT_OPENED",
        f"- **SmartPOS today:** UNVERIFIED this run",
        "",
        "## Behaviour map README (copied, not re-verified)",
        "",
        src[:6000] if src else "README missing.",
        "",
    ]
    if ctrl:
        body += ["## Controls note", "", ctrl[:4000], ""]
    write_card(f"T{num}_{slug}", slug.replace("_", " "), "\n".join(body))

for i, (mid, caption, page) in enumerate(MODULES, 1):
    deep_path = find_deep(caption)
    excerpt = ""
    if deep_path and deep_path.exists():
        excerpt = deep_path.read_text(encoding="utf-8", errors="replace")[:5000]
    hidden = page == "hidden"
    body = f"""# S{i:02d} {caption}

- **Id:** S{i:02d}
- **Caption:** {caption}
- **Set-Up page:** {page}
- **Parent:** Set-Up hub
- **How opened:** Set-Up icon double-click. Hidden modules must be unhidden in Rearrange first. OLD_NOTE workflow report.
- **Live check this run:** NOT_OPENED
- **SmartPOS today:** UNVERIFIED this run
- **Hidden by default:** {"YES" if hidden else "NO"}

## Tables (INFERRED from name)
See `06_DB_CONNECTION.md` buckets. Confirm against OM object of the same business name.

## Deep inventory excerpt
{excerpt if excerpt else "No deep markdown found for this caption. Hidden modules were not in the 58-page deep pass."}

## PDF
Search `09_PDF_UNION_CATALOGUE.md` for `{caption}`.
"""
    write_card(f"S{i:02d}_{mid}", caption, body)

# Settings children
settings_dir = deep / "settings"
if settings_dir.exists():
    for p in sorted(settings_dir.glob("s*.md")):
        txt = p.read_text(encoding="utf-8", errors="replace")
        write_card(
            f"SET_{p.stem}",
            p.stem,
            f"# Settings {p.stem}\n\n- **Parent:** Set-Up > Settings\n- **Live check this run:** NOT_OPENED\n- **Source:** OLD_NOTE `{p.name}`\n\n{txt[:5000]}\n",
        )

(CARDS / "INDEX.md").write_text("\n".join(card_index) + "\n", encoding="utf-8")
print("CARDS", len(list(CARDS.glob('*.md'))) - 1)

# topic counts
topic_counts = defaultdict(int)
for row in union_rows:
    topic_counts[row["topic"]] += 1
(WORK / "topic_counts.txt").write_text(
    "\n".join(f"{k}={v}" for k, v in sorted(topic_counts.items())) + "\n", encoding="utf-8"
)
print("DONE")
print("ONLY_DOC1", len(only1), "ONLY_DOC2", len(only2), "CONFLICTS", len(name_conflicts))
