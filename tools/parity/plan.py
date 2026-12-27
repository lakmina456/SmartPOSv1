"""Write docs/architecture/MASTER_PLAN.md: every open ledger row in exactly one slice.

Run from the SmartPOSv1 root, after crosswalk.py:

    python -I tools/parity/plan.py

The slices and their rules are written here by hand. A row goes to the slice that names its id; otherwise to the first
slice whose pattern matches its source, module, title and code files. Edit this file, never MASTER_PLAN.md.
"""
import csv
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "docs", "architecture", "MASTER_PLAN.md")
OPEN = ("OPEN", "VERIFY", "BUILT_UNPROVEN")

READY, ORIGINAL, OWNER = "ready", "needs the original", "needs the owner's decision"


def d2(numbers: str) -> set[str]:
    return {f"D2-{int(n):03d}" for n in numbers.split()}


# In build order: foundations, then by dependency and daily use. `match` is tried in MATCH_ORDER.
SLICES = [
    dict(key="F1", title="Money and data safety on one and two computers", label=OWNER,
         ids={"KNOW-01", "KNOW-02", "KNOW-03", "KNOW-07"}, match=None,
         rules=["Owner report: a second start must not open a second copy (**stated** by the owner, behaviour **unknown**, Q1).",
                "A register in use on another computer: warning Yes/No, then \"close the program on that computer\" (**stated**, D589 p2). Registers in use are red in Select Cash Register; taking one ends the other session (**stated**, D622 p1).",
                "Server data is shared and numbers stay unique (**inferred**)."],
         data="Invoice save must insert, not delete-then-insert, for a new number; take the number from `DocumentNumberSeries` inside the save transaction; change stock by a difference, not an absolute value; register table gains the holding computer. New migration after 0034.",
         accept=["Two PCs on one database each save 5 bills at the same time: 10 bills, 10 numbers, stock down by the sum.",
                 "PC B picks the register PC A uses: the warning appears; No keeps A working.",
                 "Start the program twice on one PC: one window."],
         ask=["Owner: how many computers must version 1 serve? If one, block a second computer instead and move KNOW-02/03 after release.",
              "Original: Q1 (second start)."]),
    dict(key="F2", title="Stored settings and flags that must change behaviour", label=READY,
         ids={"KNOW-04", "KNOW-09"} | d2("12 316 362"), match=None,
         rules=["A service item keeps no stock (**stated**, D072 p2).",
                "Scanning with Label: allow only the current warehouse (**stated**, D126 p4).",
                "Negative-stock selling and the employee spot-discount limit are restrictions (**stated**, D574, D573; card text only)."],
         data="None expected: the flags and settings are stored already.",
         accept=["Sell a service item: its stock does not change.",
                 "Turn the label setting on, scan a label of another warehouse: refused.",
                 "A login with a spot-discount limit cannot exceed it."],
         ask=["Original: exact refusal texts (not stated)."]),
    dict(key="P1", title="Printing: printer settings, formats, printers, files", label=ORIGINAL,
         ids={"KNOW-05", "KNOW-06", "OLD-reports-d16dc583", "OLD-reports-eb264b11"} | d2("18 19 134 146 147 297"),
         match=r"Printer Setting|Receipt Printer|Receipt Print Format|Report Format|second receipt|delivery note",
         rules=["Report format per document type comes from the location's Printer Setting; system settings are read-only and cloned (**stated**, D114, D565, D690).",
                "\"Ask For Print Format And Printer On Every Print\" shows Select Format / Select Printer rows with Do not print (**stated**, D017).",
                "Second receipt printer and additional (KOT) printers per location (**stated**, D117, D680).",
                "Save Invoice as File / Save Sales Return as File: report format and path template with [InvNumber] / [Number]; `.xml` for XML (**stated**, D366 p5).",
                "Printer of the main invoice: Windows default (**inferred**, Q2)."],
         data="Tables PrinterSetting, PrinterSettingFormat, AdditionalReceiptPrinter; BusinessLocation.PrinterSettingId and sales-return file fields. New migration.",
         accept=["Express Pay with a receipt printer as Windows default prints with no dialog.",
                 "A location with a cloned setting prints its own format.",
                 "With Save Invoice as File on, the file appears at the path."],
         ask=["Original: Q2, Q4, Q5."]),
    dict(key="S1", title="Billing screen: entering items and the bill lines", label=ORIGINAL, ids=set(),
         match=r"BillingViewModel|MainWindow|BatchPicker|MeasuringDenomination|keypad|numpad|Pictorial|Invoice Quantity|Search Code|barcode field|Change Price|QuantityDrill|main screen",
         rules=["Entry by barcode, name or search code; configured scan order; a scan adds 1 (**stated**, D581-D584, D613; LOGIC §3).",
                "Batch: automatic picks the earliest expiry unless prices differ, manual asks (**stated**, D700).",
                "Weighing items: scale, price-for-weight entry, EAN-13 labels, denominations (**stated**, D391, D491, D659).",
                "Selling price never above MRP; quantity above 0 (**observed**, AGENTS.md §6)."],
         data="Mostly none. Adding a batch from the picker writes ItemBatchs.",
         accept=["Each entry box adds the right item by keyboard only.", "A two-batch item with two prices asks which batch."],
         ask=["Original: Q16 (which batch), pictorial billing details."]),
    dict(key="S2", title="Taking payment: Pay Now, Express Pay, tenders, credit", label=ORIGINAL,
         ids=d2("26 119 120 130 162 163 164 205 364"),
         match=r"Pay Now|PayNow|PaymentDetail|tender|Returnable|test-sale-workflow|credit card",
         rules=["Modes: cash, card, cheque, store credit, advance, approved pending, gift card, bank, food coupon, exchange (**stated**, D004, D479-D484, D630).",
                "The unpaid part is pending and is checked against the credit limit (**stated**, D306, D607).",
                "Entries: sales, tax, discount and round off against the tender accounts and the customer (**inferred** from SmartPOS `Accounts.cs:193-236`, which follows E-108)."],
         data="Finance agency and food coupon commission if missing; otherwise none.",
         accept=["Split a bill over cash, card and credit; register, customer pending and ledger agree."],
         ask=["Original: Q7 (round off)."]),
    dict(key="S3", title="Cash register day", label=READY,
         ids=d2("3 76 98 115 126 127 133 350 353 354") | {"CODE-f06c347d", "CODE-ff31cb7e", "OLD-cash-registers-932d3f98"},
         match=r"Cash ?Register|CashTransfer|Cash Transfer|cash-registers|F_CASH|cr_sessions",
         rules=["Start: count, moved from the master register, listed in Cash Transfer (**observed**, E-112; D684).",
                "End: window \"End Cash Register\" with Cash Amount, Select Denomination, Note, Pick Message, Save / Cancel; success box \"Cash Register Closed Sucessfully.\"; a cash transfer to the location's master register (**stated**, D408 p1-p2).",
                "Empty register: the part not transferred is Missing Cash / Card and goes to the adjustment register (**stated**, D407).",
                "A transfer inside one shop posts no account entries (**observed**, E-112)."],
         data="Cash transfers gain an \"Ended CashRegister\" mark beside \"Started\".",
         accept=["Start, sell, end: the master register gets the counted cash and Transfer Cash lists both documents.",
                 "Empty with less cash than the drawer holds: the rest shows in the adjustment register."],
         ask=["Original: what End does when the counted cash differs from the drawer (Q21)."]),
    dict(key="S3b", title="Cash payout from the drawer (Open Cash Register)", label=ORIGINAL,
         ids=d2("348 71 121"), match=None,
         rules=["Window \"Open Cash Register\": Transaction Number (a CP number), Date, Paying To, Cash Amount, Note; only accounts with \"Allow Transactions from Billing Screen\"; register must be started (**stated**, D628 p1).",
                "D628 p2 says a Cash Transfer document is created although the number is a CP number: **unknown** which documents and entries result."],
         data="A flag on financial accounts if missing; the payout document.",
         accept=["Pay 250 to an expense account: drawer down 250, account debited, document listed."],
         ask=["Original: Q22."]),
    dict(key="S4", title="After the sale: hold, estimates, saved invoices, bookings, delivery", label=ORIGINAL,
         ids=d2("25 82 96 137 141 171 173 183 193 195 196 200 201 202 206 314 322 324 328") | {"LIVE-B01"},
         match=r"Invoice|Estimate|Advance Booking|Deliver|Held|C_SALE",
         rules=["Held bill has no stock effect (**stated**, D018, D661).",
                "Editing a saved invoice re-posts it; deleting reverses it; both need a right (**stated**, D028, D350, D351; SmartPOS `ReplaceInvoice`)."],
         data="Little: delivery notes and missing-number renumbering.",
         accept=["Edit and delete a saved bill: stock, register and ledger return to match."],
         ask=["Original: Q5 (reprint), renumbering behaviour."]),
    dict(key="S5", title="Returns and exchanges", label=ORIGINAL, ids=set(), match=r"SalesReturn|Sales Return|D_RETURN|exchange|composite",
         rules=["With or without invoice, partial; refund cash, store credit, cheque, bank, gift card or advance; stock to a chosen warehouse; exchange of old items (**stated**, D353, D416-D419, D485-D488, D509, D580)."],
         data="Exchange purchase lines if missing.",
         accept=["Each refund mode changes the right balance; the returned stock is in the chosen warehouse."],
         ask=["Original: Q12 (return sides), Q20."]),
    dict(key="S6", title="Offers, tax and price lists", label=ORIGINAL,
         ids={"CODE-6fa71857", "OLD-setup-page3-820f2005"} | d2("9 29 149 150 151 184 187 194 251 281 286 287 288 289 290 291 292 293 294 295 357"),
         match=r"offer|Tax|Price List|Coupon|cess|happy hour",
         rules=["Offer kinds: buy X get Y, category, invoice amount, category quantity, item, free item, collection; preference, repeat, coupons, locations, customer groups, happy hours (**stated**, D313, D316-D319, D324, D337-D340, D347).",
                "Tax structures with index characters and chained elements (**stated**, D326-D329, D344-D346).",
                "Which offer wins when several apply: **unknown**."],
         data="Offer rules are stored; applied offers must be saved on the invoice line.",
         accept=["One test bill per offer kind matches the guide's arithmetic."],
         ask=["Original: Q10 (tax index), offer preference order (Q23)."]),
    dict(key="S7", title="Customers, loyalty, store credit", label=ORIGINAL,
         ids={"KNOW-08"} | d2("17 34 92 93 94 135 136 139 140 143 160 161 168 175 179 280 282 283 336"),
         match=r"Customer|Loyalty|Collection",
         rules=["Points = conversion factor x amount + flat bonus; \"exceeding\" is strictly greater (**inferred**, CONFLICTS C2).",
                "Redeem N points = 1 store credit with a minimum (**stated**, D334, D605).",
                "OTP for redeeming points is optional (**stated**, D029)."],
         data="OTP needs no table; collections may need the query definition.",
         accept=["Earn and redeem points on a test customer; balances match by hand calculation."],
         ask=["Original: Q8. Owner: OTP needs SMS or email sending."]),
    dict(key="S8", title="Items, categories, bulk edit and import", label=ORIGINAL, ids=set(),
         match=r"Item|Categor|A_MASTERS|items|Measuring|Sorting|Label heading|Rate Card",
         rules=["Item attributes, user fields, name templates, alternate barcodes, images, bulk edit with apply to selected or all matching, Excel import and export with a backup first (**stated**, D302, D354, D495, D522, D652)."],
         data="Additional item images; category trees other than Default are partly built.",
         accept=["Export, edit and import 10 items; values round-trip."],
         ask=["Original: LIVE-G09, LIVE-G11 (a database write: ask first)."]),
    dict(key="S9", title="Purchasing and suppliers", label=ORIGINAL,
         ids=d2("27 28 53 72 78 208 211 212 214 215 216 217 218 221 222 223 225 226 259 317"),
         match=r"Grn|GRN|Purchase|Supplier|B_PURCHASE|Make Payment|MakePayments|suppliers-payments",
         rules=["GRN simple, advanced or by template; held GRN has no stock effect; PO status follows the GRN (**stated**, D409, D431, D467, D695).",
                "What a GRN owes is `Grn.Payable` (**observed**, E-150, E-155)."],
         data="Purchase order to GRN link; attachments.",
         accept=["PO, then GRN against it, then part payment, then return: stock and supplier balance agree."],
         ask=["Original: Q9 (GRN edit), Q14."]),
    dict(key="S10", title="Stock control", label=ORIGINAL, ids=set(),
         match=r"Stock|Warehouse|E_STOCK|Transfer|Reorder|Location",
         rules=["Transfers (warehouse, company, container, in transit, requests), corrections with a correction warehouse, dump stock, reorder levels, drill-downs (**stated**, D307, D358, D385-D388, D512, D606, D632).",
                "Reorder quantity = maximum - current stock (**inferred**, CONFLICTS C5)."],
         data="Transfer requests, containers, make plan.",
         accept=["Transfer out and receive from transit; correction and dump change the right warehouse."],
         ask=["Original: Q11; company-to-company entries."]),
    dict(key="S11", title="Receipts, payments, cheques", label=ORIGINAL, ids=set(),
         match=r"Receive ?Payment|ReceivePayment|Cheque|Credit Card Slip|Credit Note|G_MONEY|receive-payment|penalty",
         rules=["Cheques: received, deposited, cleared; issued, cleared or cancelled (**stated**, D556, D519, D516).",
                "Penalty for late payment by definition (**stated**, D342, D221, D222)."],
         data="Credit notes; cheque states.",
         accept=["A cheque through its life changes bank and customer only when cleared."],
         ask=["Original: Q18; penalty arithmetic."]),
    dict(key="S12", title="Accounts and statements", label=ORIGINAL, ids=set(),
         match=r"Financial|H_ACCOUNTS|Ledger|Bank|Balance Sheet|Profit|Trial|FA ",
         rules=["Double entry, groups, JV, cash and bank payments, statements with drill-down (**stated**, D001, D273, D284, D367).",
                "Statement rules and Select Company as measured (**observed**, E-129; company filter not run on the original)."],
         data="FA transaction documents; account import.",
         accept=["Trial balance stays balanced after each story in DAY_STORIES.md."],
         ask=["Original: Q12, Q17, FIFO Q15."]),
    dict(key="S13", title="Logins, rights and audit", label=ORIGINAL, ids=d2("21 22 37 38 40 75 304 305 308 311 312 365"),
         match=r"Access|Login|RIGHTS|Event|password|back date",
         rules=["Rights per functionality; store refuses the save (**observed**, E-137). Changes apply after restart (**stated**, D393).",
                "Login only with password (**stated**, D223); the original's wording is not seen (E-103)."],
         data="Super User and multiple-location flags on logins; event settings.",
         accept=["A login without a right cannot save from any path; each save writes an event."],
         ask=["Original: E-103 password texts (needs the owner: lock-out risk)."]),
    dict(key="S14", title="Reports, barcode printing, graphs", label=ORIGINAL, ids=d2("167 261 298 299 302 303 306 319 333 334"),
         match=r"Report|J_REPORTS|Barcode|Sticker|Graph|Drill|Dashboard|invoice-layout",
         rules=["Reports are editable definitions with layout designer, parameters, preview, PDF, Excel (**stated**, D311, D325, D392, D420, D578).",
                "SmartPOS runs a fixed query per report; the query parts in Modify Report change nothing (ledger OLD-reports-557dc741)."],
         data="Possibly none.",
         accept=["Each shipped report's totals equal the source documents of a test day."],
         ask=["Original: column sets of the grid reports."]),
    dict(key="S15", title="Email, SMS and schedules", label=OWNER, ids=d2("33 301 309 325 329 330 331 338 339 340 341"),
         match=r"SMS|e-?mail|Schedul",
         rules=["SMS and email templates per location and transaction; scheduler sends reports (**stated**, D362, D378, D598, D599, D609-D611).",
                "A mail that fails never undoes the save (AGENTS.md §5)."],
         data="Templates, gateway settings, schedule table.",
         accept=["A saved bill sends one mail; with the server off the bill is still saved."],
         ask=["Owner: which SMS gateway or dongle, and is a scheduler needed at release?"]),
    dict(key="S16", title="Companies, business locations, employees", label=ORIGINAL, ids=d2("73 83 95 100 105 209 210 232 270 285"),
         match=r"Business ?Location|BusinessLocation|Compan|Employee|business-location",
         rules=["Location carries prefix, printers, warehouse, registers, tax override, code format (**stated**, D114, D263-D266; ORIGINAL_SYSTEM §3)."],
         data="Company table if more than the location's company name is needed.",
         accept=["A second location numbers, prints and takes stock separately."],
         ask=["Original: Q6."]),
    dict(key="S17", title="Settings, numbering and screen behaviour", label=ORIGINAL,
         ids=d2("13 39 109 186 199 204 256 310 313 335 355"),
         match=r"Settings|settings|Code Format|I_SETTINGS|NUMBERING|Set-Up|SetUp|Tool Strip|ToolStrip|About|Theme|DatePicker|Date Format|Time Range|Tree|Radio|Grid|Windows buttons",
         rules=["Number from Code Format per location and document type, register prefix offline (**stated**, D564, D570; SETTINGS §6).",
                "Some settings need a restart (**stated**, SETTINGS §2)."],
         data="CodeFormat table.",
         accept=["Change the format of one document type: the next number follows it, the others do not."],
         ask=["Original: Q3, Q6, Q13."]),
    dict(key="S18", title="Database care, install and offline", label=OWNER,
         ids=d2("30 35 36 91 106 315 342 343 345 347"),
         match=r"Database|database|Backup|Restore|DB_OPS|disconnected|Export Data|Import Data|Send Data|Receive Data",
         rules=["Backup on close, reminder and before bulk changes (**stated**, D162, D302); restore with two warnings and restart (**stated**, D571).",
                "Offline: limited payment modes, no Set-Up, sync both ways (**stated**, D624, D691)."],
         data="Offline needs a local store and a sync design; close database needs opening balances.",
         accept=["Back up, change, restore: the earlier figures are back."],
         ask=["Owner: is offline mode in version 1? Is there an installer, and who installs SQL Server (H-06)?"]),
    dict(key="S19", title="Labels, packages, gift cards, BOM and time tokens", label=ORIGINAL,
         ids=d2("8 10 11 54 57 103 110 128 155 156 157 159 165 180 181 182 189 235 236 237 241 246 250 252 253 254 263 268 321 323 349 352"),
         match=r"K_HIDDEN|Gift|Package|Label|BOM|Time Token|HiddenModule|wish",
         rules=["These modules follow D320, D432-D436, D465, D502, D503, D592 (**stated**; most cards text only)."],
         data="Tables exist for most; see HiddenTables.",
         accept=["One start-to-end story per module."],
         ask=["Owner: which of these must be in the first release."]),
    dict(key="S20", title="Devices and online services", label=OWNER, ids=d2("31 169 307 326"),
         match=r"Weighing|Pole|Customer Display|customer display|Paytm|card terminal|Cloud|eShop|Online Shop|scale|CONNECTIONS|E-?Way|GST",
         rules=["Scale on COM port 9600/8/None/1 (**stated**, D462, D463, D595); pole display (**stated**, D379)."],
         data="Machine-level device settings.",
         accept=["With the device attached, the value reaches the bill or display."],
         ask=["Owner: which hardware and services, and is one available for testing?"]),
    dict(key="S21", title="Everything else", label=ORIGINAL, ids=set(), match=r".",
         rules=["Rows that fit no slice above. Read the row's guide before building."],
         data="Per row.", accept=["Per row, against its guide."], ask=["Per row."]),
]

# Pattern matching goes from the most specific slice to the most general one, not in build order.
MATCH_ORDER = ["P1", "S3", "S19", "S20", "S15", "S18", "S13", "S5", "S2", "S11", "S9", "S6", "S7", "S14", "S12",
               "S1", "S4", "S10", "S16", "S8", "S17", "S21"]


def rows(path: str) -> list[dict[str, str]]:
    with open(os.path.join(ROOT, path), encoding="utf-8-sig", newline="") as f:
        return list(csv.DictReader(f))


def main() -> None:
    ledger = rows("reports/PARITY_LEDGER.csv")
    cross = {r["id"]: r for r in rows("docs/architecture/CROSSWALK.csv")}
    by_key = {s["key"]: s for s in SLICES}
    known = {r["id"] for r in ledger}
    named = [i for s in SLICES for i in s["ids"]]
    bad = sorted(set(i for i in named if i not in known)) + sorted({i for i in named if named.count(i) > 1})
    if bad:
        sys.exit(f"slice ids missing from the ledger or named twice: {bad}")

    placed: dict[str, list[dict[str, str]]] = {s["key"]: [] for s in SLICES}
    for r in ledger:
        if r["status"] not in OPEN:
            continue
        key = next((s["key"] for s in SLICES if r["id"] in s["ids"]), None)
        if key is None:
            c = cross[r["id"]]
            # The title and code file say what the row is; the guide module is only the fallback.
            for text in (f"{r['title']} {r['module']} {c['code_files']}", c["module"]):
                key = next((k for k in MATCH_ORDER if by_key[k]["match"] and k != "S21"
                            and re.search(by_key[k]["match"], text, re.IGNORECASE)), None)
                if key:
                    break
        placed[key or "S21"].append(r)

    out = ["# Master plan", "",
           "Written by `python -I tools/parity/plan.py`. Do not edit by hand. The one plan for parity work;",
           "`BUILD_PLAN.md` gives more detail for printing.", "",
           "## How far to trust this", "",
           "- Rules are **observed**, **stated** (a guide), **inferred** or **unknown**. Page numbers are given only where the",
           "  page was checked for this plan. Other rules come from the guide cards, which were not re-opened: confirm a",
           "  rule against its page before building it.",
           "- Rows are placed by their title, code file and guide module. Move a misplaced row by naming its id in `plan.py`.",
           "- SmartPOS behaviour was read in code, not built or run.",
           "- **ready**: the rules needed to start are observed or stated (open points are only texts or edge cases).",
           "  It does not mean every row in the slice has had its guide read.", "",
           "## Order", "", "| Slice | What | State | Open rows |", "|---|---|---|---|"]
    out += [f"| {s['key']} | {s['title']} | {s['label']} | {len(placed[s['key']])} |" for s in SLICES]
    for s in SLICES:
        members = sorted(placed[s["key"]], key=lambda r: r["id"])
        guides, files = {}, {}
        for r in members:
            for g in filter(None, cross[r["id"]]["guides"].split(";")):
                guides[g] = guides.get(g, 0) + 1
            for f in filter(None, cross[r["id"]]["code_files"].split(";")):
                files[f] = files.get(f, 0) + 1
        depends = sorted({d for r in members for d in r["depends_on"].split(",") if d})
        out += ["", f"## {s['key']}. {s['title']}", "", f"**{s['label']}**", "", "Rules:", ""]
        out += [f"- {x}" for x in s["rules"]]
        out += ["", f"Data and migrations: {s['data']}", ""]
        out += ["Code to extend: " + (", ".join(f"`{f}`" for f, _ in sorted(files.items(), key=lambda x: (-x[1], x[0]))[:8]) or "none named"), ""]
        out += ["Guides (cards in `docs/knowledge/cards/`): " + (", ".join(sorted(guides)) or "none"), ""]
        out += ["Acceptance:", ""] + [f"{n}. {x}" for n, x in enumerate(s["accept"], 1)]
        out += ["", "Answer first:", ""] + [f"- {x}" for x in s["ask"]]
        if depends:
            out += ["", "Depends on rows: " + ", ".join(depends)]
        out += ["", f"Ledger rows ({len(members)}): " + ", ".join(r["id"] for r in members)]

    done = {"PARITY_OK": "proven against the original", "POST_RELEASE": "after release (owner, E-092: retail first)",
            "OUT_OF_SCOPE": "not application behaviour", "DUPLICATE": "another row covers it"}
    out += ["", "## Rows in no slice", ""]
    for status, why in done.items():
        ids = sorted(r["id"] for r in ledger if r["status"] == status)
        out += [f"**{status}** ({len(ids)}), {why}: " + ", ".join(ids), ""]
    total = sum(len(v) for v in placed.values())
    left = sum(r["status"] in done for r in ledger)
    assert total + left == len(ledger), f"{total} + {left} != {len(ledger)}"
    with open(OUT, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(out).rstrip() + "\n")
    print(f"{total} rows in {len(SLICES)} slices, {left} listed outside, {len(ledger)} in the ledger")
    for s in SLICES:
        print(f"  {s['key']:4} {len(placed[s['key']]):4} {s['label']}")


if __name__ == "__main__":
    main()
