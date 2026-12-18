# -*- coding: utf-8 -*-
"""Phase 1 database analysis builder. Read-only; writes reports/*.md and reports/*.csv only."""
from __future__ import annotations

import csv
import re
from collections import Counter, defaultdict
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
META = ROOT / "reports" / "db-metadata"
OUT = ROOT / "reports"


def read_pipe_csv(path: Path) -> list[list[str]]:
    rows: list[list[str]] = []
    with path.open(encoding="utf-8", errors="replace") as f:
        for r in csv.reader(f, delimiter="|"):
            if not r:
                continue
            if r[0].startswith("-") or r[0].strip() in ("", "rows affected)"):
                continue
            # skip sqlcmd "(N rows affected)" lines
            if r[0].strip().endswith("rows affected)"):
                continue
            rows.append([c.strip() for c in r])
    return rows


def load_tables() -> list[str]:
    rows = read_pipe_csv(META / "tables.csv")
    # SchemaName|TableName|object_id
    header = rows[0]
    data = rows[1:]
    return [r[1] for r in data if len(r) >= 2 and r[1].startswith("tbl_")]


def load_columns() -> dict[str, list[tuple]]:
    rows = read_pipe_csv(META / "columns.csv")
    data = rows[1:]
    by: dict[str, list[tuple]] = defaultdict(list)
    for r in data:
        if len(r) < 10:
            continue
        # SchemaName|TableName|column_id|ColumnName|DataType|max_length|precision|scale|is_nullable|is_identity
        by[r[1]].append((r[3], r[4], r[5], r[6], r[7], r[8]))
    return by


def inventory_storedata() -> dict:
    collections = []
    for p in sorted((ROOT / "Services").glob("StoreData*.cs")) + [ROOT / "Services" / "ProductCatalog.cs"]:
        text = p.read_text(encoding="utf-8")
        for m in re.finditer(
            r"public\s+(?:static\s+)?(?:readonly\s+)?"
            r"(List|Dictionary|IReadOnlyList|ObservableCollection)<([^>]+)>\s+(\w+)",
            text,
        ):
            collections.append({"file": p.name, "name": m.group(3), "type": f"{m.group(1)}<{m.group(2)}>"})

    setup_tables = set()
    for p in (ROOT / "Services").glob("StoreData*.cs"):
        text = p.read_text(encoding="utf-8")
        setup_tables.update(re.findall(r'Table\(\s*"([^"]+)"', text))

    settings_keys = []
    text = (ROOT / "Models" / "AppSettings.cs").read_text(encoding="utf-8")
    settings_keys = re.findall(r'\("([a-z0-9_.]+)",', text)

    models = []
    for p in sorted((ROOT / "Models").glob("*.cs")):
        text = p.read_text(encoding="utf-8")
        for m in re.finditer(
            r"public\s+sealed\s+(?:partial\s+)?(?:class|record)\s+(\w+)",
            text,
        ):
            models.append({"file": p.name, "name": m.group(1)})

    return {
        "collections": collections,
        "setup_tables": sorted(setup_tables),
        "settings_keys": settings_keys,
        "settings_prefixes": sorted({k.split(".")[0] for k in settings_keys}),
        "models": models,
    }


# Feature → original tables (curated from schema + OM + SmartPOS models)
FEATURE_MAP: list[dict] = [
    {
        "area": "connection_settings",
        "smartpos": "AppSettings (key/value), connection options (Phase 2)",
        "tables": [
            "tbl_DYN_ConfigSettings",
        ],
        "notes": "Key/value settings. SmartPOS uses AppSettings keys; map to ConfigSettings.SettingName/SettingValue. Do not recreate tbl_OM_Settings.",
    },
    {
        "area": "users_logins",
        "smartpos": "LoginAccount, Employee (UserName/PasswordHash), Switch User",
        "tables": [
            "tbl_DYN_Logins",
            "tbl_DYN_LoginGroups",
            "tbl_DYN_LoginSettings",
            "tbl_DYN_ActiveLogins",
            "tbl_DYN_Employees",
            "tbl_DYN_Employees_BusinessLocations",
            "tbl_DYN_Employees_Addresses",
            "tbl_DYN_AccessRights",
            "tbl_DYN_AccessRights_Logins",
            "tbl_DYN_AccessRights_LoginGroups",
            "tbl_DYN_AccessRights_Computers",
            "tbl_DYN_AccessRights_ComputerGroups",
            "tbl_DYN_AccessRights_Functionalities",
            "tbl_DYN_AccessRights_FunctionalityGroups",
            "tbl_DYN_Computers",
            "tbl_DYN_ComputerGroups",
            "tbl_DYN_Functionalities",
            "tbl_DYN_FunctionalityGroups",
            "tbl_DYN_Passwords",
        ],
        "notes": "Do not copy plain Password column; store salted hash. AccessRight model is a flat allow-list.",
    },
    {
        "area": "business_locations_registers",
        "smartpos": "BusinessLocation, CashRegisterInfo, CardSlip",
        "tables": [
            "tbl_DYN_BusinessLocations",
            "tbl_DYN_CashRegisters",
            "tbl_DYN_CashRegisterTraces",
            "tbl_DYN_CashRegisterTransactions",
            "tbl_DYN_CreditCardSlips",
            "tbl_DYN_Addresses",
            "tbl_DYN_Warehouses",
        ],
        "notes": "Card slips live with registers. Addresses may be linked via OM OBJECT collections.",
    },
    {
        "area": "catalogue_items",
        "smartpos": "Product, ProductBatch, ItemCategory, MeasuringUnit, TaxDefinition, StockMove",
        "tables": [
            "tbl_DYN_Items",
            "tbl_DYN_ItemBatchs",
            "tbl_DYN_ItemPrices",
            "tbl_DYN_ItemPriceDetails",
            "tbl_DYN_ItemPriceHistories",
            "tbl_DYN_ItemLocations",
            "tbl_DYN_AlternateBarcodes",
            "tbl_DYN_Categories",
            "tbl_DYN_Items_Categories",
            "tbl_DYN_Collections",
            "tbl_DYN_MeasuringUnits",
            "tbl_DYN_Taxdefinitions",
            "tbl_DYN_TaxStructures",
            "tbl_DYN_TaxStructureElements",
            "tbl_DYN_TaxOverrides",
            "tbl_DYN_TotalTaxLists",
            "tbl_DYN_StockTransactions",
            "tbl_DYN_StockTraces",
            "tbl_DYN_QuickStocks",
        ],
        "notes": "Item categories: Categories + Items_Categories link; Collections is the item-group tree used elsewhere. Taxdefinition spelling matches original.",
    },
    {
        "area": "customers",
        "smartpos": "Customer, CustomerGroup, LedgerEntry, LoyaltyTransaction, InvoicePayment (receive)",
        "tables": [
            "tbl_DYN_Customers",
            "tbl_DYN_CustomerGroups",
            "tbl_DYN_CustomerUserFieldDefinitions",
            "tbl_DYN_CustomerUserFieldDatas",
            "tbl_DYN_Addresses",
            "tbl_DYN_Addresses_Contacts",
            "tbl_DYN_ReceivedPayments",
            "tbl_DYN_PaymentDetails",
            "tbl_DYN_LoyaltySettings",
            "tbl_DYN_LoyaltyPointsInvoiceRanges",
        ],
        "notes": "Ledger is derived from invoices/payments/returns; may not need a dedicated ledger table. Loyalty depth deferred beyond enrollment fields.",
    },
    {
        "area": "billing_invoices",
        "smartpos": "SavedInvoice, InvoiceLine, HeldInvoice, SpotDiscount, BillingViewModel",
        "tables": [
            "tbl_DYN_SalesInvoices",
            "tbl_DYN_InvoiceItems",
            "tbl_DYN_InvoiceItemBatchs",
            "tbl_DYN_InvoiceItemBatchs_ItemBatchs",
            "tbl_DYN_InvoiceItems_InvoiceItemBatchs",
            "tbl_DYN_InvoiceItems_Items",
            "tbl_DYN_PaymentDetails",
            "tbl_DYN_TotalTaxLists",
            "tbl_DYN_SalesInvoiceUserFieldDefinitions",
            "tbl_DYN_SalesInvoiceUserFieldDatas",
            "tbl_DYN_CreditCardSlips",
            "tbl_DYN_CreditCardSlips_SalesInvoices",
            "tbl_DYN_SalesInvoices_InvoiceItems",
            "tbl_DYN_SalesInvoices_Customers",
            "tbl_DYN_SalesInvoices_CashRegisters",
            "tbl_DYN_SalesInvoices_BusinessLocations",
            "tbl_DYN_SalesInvoices_PaymentDetails",
            "tbl_DYN_SalesInvoices_SalesExecutives",
            "tbl_DYN_SalesInvoices_RoundOffs",
            "tbl_DYN_InvoiceItems_SalesExecutives",
            "tbl_DYN_InvoiceItems_SalesTaxApplieds",
            "tbl_DYN_InvoiceItems_SalesTaxStructureApplieds",
        ],
        "notes": "Held + Estimate are Status/Estimate* columns on SalesInvoices, not separate tables. Original uses link tables (no FK columns). Invoice number: Prefix+AbsNumber indexes exist. Phase 2 may collapse some links into FK columns for simplicity — document if so.",
    },
    {
        "area": "estimates",
        "smartpos": "SavedEstimate, Estimate Manager, Convert",
        "tables": [
            "tbl_DYN_SalesInvoices",
            "tbl_DYN_InvoiceItems",
        ],
        "notes": "Same tables; Status/InvoiceType/Estimate* columns. No separate Estimates table in original.",
    },
    {
        "area": "sales_returns",
        "smartpos": "SalesReturnRecord, ReturnedItem, Composite Sales Return",
        "tables": [
            "tbl_DYN_SalesReturns",
            "tbl_DYN_SalesReturns_SalesReturnItems",
            "tbl_DYN_SalesReturns_SalesInvoices",
            "tbl_DYN_SalesReturns_Customers",
            "tbl_DYN_SalesReturns_BusinessLocations",
            "tbl_DYN_SalesReturns_SalesExecutives",
            "tbl_DYN_SalesReturns_TotalTaxLists",
            "tbl_DYN_SalesReturns_RoundOffs",
            "tbl_DYN_SalesInvoices_SalesReturns",
            "tbl_DYN_InvoiceItems",
            "tbl_DYN_SalesInvoices",
            "tbl_DYN_PaymentDetails",
            "tbl_DYN_StockTransactions",
            "tbl_DYN_CashRegisterTransactions",
        ],
        "notes": "OM: SalesReturn.SalesReturnItem is OBJECT of type InvoiceItem (no separate SalesReturnItems table). Link table SalesReturns_SalesReturnItems joins returns to InvoiceItems rows.",
    },
    {
        "area": "receive_payment",
        "smartpos": "ReceivePaymentWindow, PaymentTabs, PaymentDetailViewModel",
        "tables": [
            "tbl_DYN_ReceivedPayments",
            "tbl_DYN_ReceivedPayments_Customers",
            "tbl_DYN_ReceivedPayments_CashRegisters",
            "tbl_DYN_ReceivedPayments_BusinessLocations",
            "tbl_DYN_PaymentDetails",
            "tbl_DYN_PaymentDetails_ReceivedPayments",
            "tbl_DYN_Customers",
            "tbl_DYN_SalesInvoices",
            "tbl_DYN_CashRegisterTransactions",
            "tbl_DYN_CreditCardSlips",
            "tbl_DYN_CreditCardSlips_ReceivedPayments",
            "tbl_DYN_CreditCardSlips_PaymentDetails",
        ],
        "notes": "Shared payment tabs with Pay Now.",
    },
    {
        "area": "cash_transfers",
        "smartpos": "CashTransferRecord, Cash Register Amount, Find slip",
        "tables": [
            "tbl_DYN_CashRegisterTransactions",
            "tbl_DYN_CashRegisterTraces",
            "tbl_DYN_CreditCardSlips",
            "tbl_DYN_CashRegisters",
            "tbl_DYN_TransferDocuments",
            "tbl_DYN_TransferDocumentElements",
            "tbl_DYN_TransferDocuments_FromCashRegisters",
            "tbl_DYN_TransferDocuments_ToCashRegisters",
            "tbl_DYN_TransferDocuments_CreditCardSlips",
            "tbl_DYN_TransferDocuments_TransferDocumentElements",
            "tbl_DYN_CRSessions",
        ],
        "notes": "Cash transfers map to TransferDocuments (+ elements/link tables). CRSessions for register open/close if needed.",
    },
    {
        "area": "purchasing_grn",
        "smartpos": "Supplier, Grn, GrnLine, SupplierPayment",
        "tables": [
            "tbl_DYN_Suppliers",
            "tbl_DYN_SupplierUserFieldDefinitions",
            "tbl_DYN_SupplierUserFieldDatas",
            "tbl_DYN_GRNs",
            "tbl_DYN_GRNItems",
            "tbl_DYN_GRNBatchs",
            "tbl_DYN_GRNPaymentDetails",
            "tbl_DYN_SupplierPayments",
            "tbl_DYN_PurchaseReturns",
            "tbl_DYN_PurchaseReturnItems",
            "tbl_DYN_StockTransactions",
            "tbl_DYN_ItemBatchs",
            "tbl_DYN_ItemPrices",
        ],
        "notes": "PO tables deferred until Purchase Order UI is deep; GRN is live in SmartPOS.",
    },
    {
        "area": "stock_documents",
        "smartpos": "Warehouse, StockDocument, StockDocumentLine, StockMove",
        "tables": [
            "tbl_DYN_Warehouses",
            "tbl_DYN_StockTransfers",
            "tbl_DYN_StockTransferItemLists",
            "tbl_DYN_StockTransferItemBatchs",
            "tbl_DYN_StockTransitInfos",
            "tbl_DYN_StockTransactions",
            "tbl_DYN_StockTraces",
            "tbl_DYN_CIStockTransactions",
        ],
        "notes": "Stock correction / dump / transfer request share transfer-style docs in original.",
    },
    {
        "area": "offers_spot",
        "smartpos": "SpotDiscount, Show Offer Details panel (mostly empty)",
        "tables": [
            "tbl_DYN_Offers",
            "tbl_DYN_OfferItems",
            "tbl_DYN_OfferExecutions",
        ],
        "notes": "Full offer engine tables deferred; spot discount fields live on invoice/items. Keep Offers stub tables only if Set-Up Offers page needs rows.",
    },
    {
        "area": "cheques",
        "smartpos": "ChequeRecord",
        "tables": [
            "tbl_DYN_Cheques",
            "tbl_DYN_ChequeInvoices",
            "tbl_DYN_ChequeInvoices_SalesInvoices",
            "tbl_DYN_Cheques_Customers",
            "tbl_DYN_Cheques_CashRegisters",
            "tbl_DYN_Cheques_BusinessLocations",
            "tbl_DYN_Cheques_ChequeStatuses",
            "tbl_DYN_ChequeHistories",
        ],
        "notes": "Cheque manager Set-Up page; status/history for ChequeRecord fields.",
    },
    {
        "area": "reports_barcode",
        "smartpos": "ReportDefinition, ReportGroup, StickerSheetSetting, layouts XML",
        "tables": [
            "tbl_DYN_ReportDefs",
            "tbl_DYN_ReportGroups",
            "tbl_DYN_ReportGroups_ReportDefs",
            "tbl_DYN_ReportGroups_ChildReportGroups",
            "tbl_DYN_LabelPrintlayoutItems",
            "tbl_DYN_CouponPrintlayoutItems",
            "tbl_DYN_AdditionalImages",
        ],
        "notes": "SmartPOS currently keeps layouts in code/memory; persist ReportDefs + groups + layout/image blobs. No separate ReportDef user-field tables in original.",
    },
    {
        "area": "setup_lists_misc",
        "smartpos": "SetUpRecord generic tables, GraphDefinition, FaPosting, HiddenModules",
        "tables": [
            "tbl_DYN_LookUpValues",
            "tbl_DYN_EventQueueItems",
        ],
        "notes": "Many Set-Up list pages are generic; start with LookUpValues + dedicated tables as pages deepen. Hidden modules stay sample until built.",
    },
]


# Module keywords → skip reason for tables not in the keep set
SKIP_RULES: list[tuple[str, str]] = [
    (r"Absent|Holiday|Attendance|Leave|Salary|Payroll|EmployeeLoan", "HR / payroll / attendance — not in SmartPOS UI"),
    (r"Appointment|BookingSlot|TimeSlot", "Appointments — not built"),
    (r"\bAMC\b|AMCHistor", "AMC — not built"),
    (r"ZATCA|EInvoice|E-?Invoice", "E-invoice / ZATCA — not built"),
    (r"SMS|EmailSetting|EmailTemplate|Email", "SMS / email — settings UI only, no send pipeline"),
    (r"\bKOT\b|Kitchen", "KOT — not built"),
    (r"LoyaltyExpiration|LoyaltyRedemption|LoyaltyPoint(?!sInvoice)", "Loyalty engine depth — enrollment fields only for now"),
    (r"OfferBuy|OfferBXG|OfferDisc|OfferFree|CategoryOffer|CollectionOffer", "Full offer engine — deferred; spot discount only"),
    (r"MakeAndBreak|MakePlan|BOM|PackageDefinition|SortDocument|SortItem", "Manufacturing / BOM / sort — not built"),
    (r"PineLab|Gateway|FinanceAgency|ScriptCommis", "Payment gateway / finance agency — deferred"),
    (r"OnlineShop|Portal|Eshop|WebShop", "Online shop — settings stubs only"),
    (r"PoleDisplay|WeighingScaleDevice|Camera", "Hardware device tables — settings only"),
    (r"AdvanceBooking|\bABD\b", "Advance booking — not built"),
    (r"GiftCard(?!Value)", "Gift card ledger depth deferred (refund mode exists)"),
    (r"LoadingDocument|StockTransit", "Advanced logistics — basic stock transfer only"),
    (r"POItem|PurchaseOrder|\bPOs\b|tbl_DYN_POs", "Purchase orders — GRN without full PO depth"),
    (r"ExchangePurchase", "Exchange purchase — deferred"),
    (r"CustomerItem|CustomerReceipt", "Customer-owned items / receipts — deferred"),
    (r"AccessRequest|Password", "Access-request / password-approval SMS flow — deferred"),
    (r"BankAccount|BankBranch|FA\b|tbl_DYN_FAs|FASetting|SalaryFA", "Full FA / bank ledger — dashboard stubs only"),
    (r"Denomination|CurrencyNote", "Cash denomination counting — deferred"),
    (r"Token|TokenPrint", "Token printing — not built"),
    (r"tbl_OM_", "Original OM metadata — not required in SmartPOS DB"),
]


def resolve_table_names(all_tables: list[str]) -> dict[str, str]:
    """Map short/feature names to actual table names present in DB."""
    by_lower = {t.lower(): t for t in all_tables}
    # also map without tbl_DYN_
    short = {}
    for t in all_tables:
        short[t.lower()] = t
        if t.startswith("tbl_DYN_"):
            short[t[8:].lower()] = t
        if t.startswith("tbl_OM_"):
            short[t[7:].lower()] = t
    return short


def expand_feature_tables(all_tables: list[str]) -> tuple[set[str], list[dict]]:
    short = resolve_table_names(all_tables)
    keep: set[str] = set()
    resolved_map = []
    for feat in FEATURE_MAP:
        resolved = []
        missing = []
        for t in feat["tables"]:
            key = t.lower()
            if key in short:
                real = short[key]
                resolved.append(real)
                keep.add(real)
            else:
                # fuzzy: contains
                hits = [x for x in all_tables if t.replace("tbl_DYN_", "").lower() in x.lower()]
                if hits:
                    resolved.append(hits[0])
                    keep.add(hits[0])
                    if len(hits) > 1:
                        # add close siblings for report defs etc.
                        for h in hits[:3]:
                            keep.add(h)
                else:
                    missing.append(t)
        resolved_map.append({**feat, "resolved_tables": resolved, "missing_tables": missing})

    # Always keep SchemaVersion (ours) conceptually; and core numbering helpers if any
    # Add document number / sequence style tables if present
    for t in all_tables:
        low = t.lower()
        if any(
            x in low
            for x in (
                "documentnumber",
                "docnumber",
                "numberingseries",
                "invoicenumber",
            )
        ):
            keep.add(t)

    return keep, resolved_map


def classify_skips(all_tables: list[str], keep: set[str]) -> list[tuple[str, str]]:
    skipped = []
    for t in all_tables:
        if t in keep:
            continue
        reason = "Not required by current SmartPOS screens (outside feature subset)"
        for pattern, why in SKIP_RULES:
            if re.search(pattern, t, re.I):
                reason = why
                break
        skipped.append((t, reason))
    return skipped


def column_map_rows(columns: dict[str, list[tuple]], keep: set[str]) -> list[list[str]]:
    """Produce original → SmartPOS column mapping with type conversion."""
    money_names = re.compile(
        r"(Amount|Price|Total|Cash|Cost|MRP|Mrp|Discount|Freight|Packing|Charge|Balance|Commission|Credit|Debit|Grand|Pending|Received|Paid|RoundOff|TaxAmount|UnitPurchase|GiftCardValue)",
        re.I,
    )
    qty_names = re.compile(r"(Quantity|Qty|Stock|Weight|Conversion|LowWater|Reorder|MaxQty)", re.I)
    pct_names = re.compile(r"(Percent|Percentage|Rate)$|TaxPercent|TaxRate|CommissionPercent|SpotDiscountPercent", re.I)
    audit_drop = {
        "OMTranDate",
        "ClientAddress",
        "ClientAction",
        "ServerName",
    }
    rows = [
        [
            "original_table",
            "original_column",
            "original_type",
            "smartpos_table",
            "smartpos_column",
            "smartpos_type",
            "action",
            "reason",
        ]
    ]

    for table in sorted(keep):
        if not table.startswith("tbl_DYN_"):
            # OM tables we accidentally kept — skip in map or mark drop
            if table.startswith("tbl_OM_"):
                continue
        sp_table = table.replace("tbl_DYN_", "")
        for col, dtype, maxlen, prec, scale, nullable in columns.get(table, []):
            if col in audit_drop:
                rows.append(
                    [
                        table,
                        col,
                        dtype,
                        sp_table,
                        col,
                        "",
                        "DROP",
                        "Slim audit: not shown in SmartPOS UI",
                    ]
                )
                continue

            action = "KEEP"
            reason = "Used or likely needed for parity"
            sp_type = dtype
            sp_col = col

            if col == "Id" and dtype == "char":
                sp_type = "uniqueidentifier"
                reason = "GUID key: char(36) → uniqueidentifier"
            elif dtype == "float":
                if pct_names.search(col):
                    sp_type = "decimal(9,4)"
                    reason = "Percent/rate float → decimal(9,4)"
                elif money_names.search(col) or qty_names.search(col):
                    sp_type = "decimal(18,4)"
                    reason = "Money/qty float → decimal(18,4)"
                else:
                    sp_type = "decimal(18,4)"
                    reason = "float → decimal(18,4) default"
            elif dtype in ("ntext", "text"):
                sp_type = "nvarchar(max)"
                reason = "Deprecated LOB → nvarchar(max)"
            elif dtype == "varchar":
                # user-visible text → nvarchar
                try:
                    n = int(maxlen)
                except ValueError:
                    n = 0
                # sql nvarchar length is bytes/2 in sys; varchar max_length is bytes
                if n == -1 or n >= 8000:
                    sp_type = "nvarchar(max)"
                else:
                    sp_type = f"nvarchar({n})"
                reason = "User text varchar → nvarchar"
            elif dtype == "char" and col != "Id":
                try:
                    n = int(maxlen)
                except ValueError:
                    n = 36
                sp_type = f"char({n})" if n <= 10 else f"nvarchar({n})"
                if n > 10:
                    reason = "Wide char → nvarchar"
            elif dtype == "nvarchar":
                try:
                    n = int(maxlen)
                except ValueError:
                    n = 0
                # sys.max_length for nvarchar is bytes
                if n == -1:
                    sp_type = "nvarchar(max)"
                else:
                    chars = max(1, n // 2) if n else 100
                    sp_type = f"nvarchar({chars})"
            elif dtype == "datetime":
                sp_type = "datetime2(3)"
                reason = "datetime → datetime2(3) (2012 OK)"

            if col in ("CreationDate", "ModificationDate", "UserLoginId"):
                reason = "Slim audit column kept"
            if col == "Password" and "Login" in table:
                action = "TRANSFORM"
                sp_col = "PasswordHash"
                sp_type = "nvarchar(500)"
                reason = "Never store plain password; PBKDF2/Identity-style hash"

            rows.append([table, col, dtype, sp_table, sp_col, sp_type, action, reason])

        # Add RowVersion
        rows.append(
            [
                table,
                "(none)",
                "",
                sp_table,
                "RowVersion",
                "rowversion",
                "ADD",
                "Optimistic concurrency",
            ]
        )

    return rows


def write_skipped(skipped: list[tuple[str, str]]) -> None:
    path = OUT / "db-skipped-tables.csv"
    with path.open("w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["original_table", "skip_reason"])
        w.writerows(skipped)


def write_keep(keep: set[str], columns: dict[str, list[tuple]]) -> None:
    path = OUT / "db-keep-tables.csv"
    with path.open("w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["original_table", "column_count", "smartpos_table"])
        for t in sorted(keep):
            sp = t.replace("tbl_DYN_", "").replace("tbl_OM_", "OM_")
            w.writerow([t, len(columns.get(t, [])), sp])


def write_table_map(rows: list[list[str]]) -> None:
    path = OUT / "db-table-map.csv"
    with path.open("w", encoding="utf-8", newline="") as f:
        csv.writer(f).writerows(rows)


def write_feature_csv(resolved_map: list[dict]) -> None:
    path = OUT / "db-feature-map.csv"
    with path.open("w", encoding="utf-8", newline="") as f:
        w = csv.writer(f)
        w.writerow(["area", "smartpos_types", "resolved_tables", "missing_or_fuzzy", "notes"])
        for feat in resolved_map:
            w.writerow(
                [
                    feat["area"],
                    feat["smartpos"],
                    "; ".join(feat["resolved_tables"]),
                    "; ".join(feat.get("missing_tables") or []),
                    feat["notes"],
                ]
            )


def core_indexes_summary() -> str:
    path = META / "core_indexes_sample.csv"
    if not path.exists():
        return "_No core index sample extracted._\n"
    rows = read_pipe_csv(path)
    if len(rows) < 2:
        return "_Empty._\n"
    lines = ["| Table | Index | Type | Unique | Columns |", "|---|---|---|---|---|"]
    by = defaultdict(lambda: {"type": "", "unique": "", "cols": []})
    for r in rows[1:]:
        if len(r) < 6:
            continue
        key = (r[0], r[1])
        by[key]["type"] = r[2]
        by[key]["unique"] = r[3]
        by[key]["cols"].append(r[4])
    for (t, ix), info in sorted(by.items()):
        lines.append(
            f"| `{t}` | `{ix}` | {info['type']} | {info['unique']} | {', '.join(info['cols'])} |"
        )
    return "\n".join(lines) + "\n"


def write_analysis(
    inv: dict,
    all_tables: list[str],
    keep: set[str],
    skipped: list[tuple[str, str]],
    resolved_map: list[dict],
    columns: dict[str, list[tuple]],
) -> None:
    type_counts = Counter()
    for t in keep:
        for _, dtype, *_ in columns.get(t, []):
            type_counts[dtype] += 1

    skip_reasons = Counter(r for _, r in skipped)

    lines: list[str] = []
    lines.append("# SmartPOS v1 — Database Phase 1 analysis")
    lines.append("")
    lines.append("**Date:** 2026-12-18  ")
    lines.append("**Scope:** Analysis only. No application code changes. No writes to any database.  ")
    lines.append("**Target:** SQL Server 2012 SP4 Express (`localhost\\SQLEXPRESS`, compat 110).  ")
    lines.append("**Original catalog (read-only):** `HDPOSsmartV2.2026.11.12`.  ")
    lines.append("**Workbook:** `F:\\HDPOS_Files\\HDPOS_Investigation\\database_schema.xlsx` (903 tables).")
    lines.append("")
    lines.append("## 1. Executive decisions (recommended)")
    lines.append("")
    lines.append("| Decision | Recommendation | Why |")
    lines.append("|---|---|---|")
    lines.append(
        "| Provider | `Microsoft.Data.SqlClient` (ADO.NET) | Native for .NET 8; no EF/Dapper |"
    )
    lines.append(
        "| Database name | `SmartPOS` (recreate; drop empty leftover `SmartPOSv1`) | User chose drop-and-rebuild; avoid partial 0001 |"
    )
    lines.append(
        "| Table naming | Drop `tbl_DYN_` prefix (`dbo.SalesInvoices`); keep original column names | Readable; 1:1 column semantics with investigation docs |"
    )
    lines.append(
        "| Keys | `uniqueidentifier` PK (from `char(36)`); add real FKs (original has **0** FKs) | Integrity; OM `OBJREF` is the relationship source |"
    )
    lines.append(
        "| Money/qty | `decimal(18,4)`; percent `decimal(9,4)` | Original uses `float`; SmartPOS models already use `decimal` |"
    )
    lines.append(
        "| Held / Estimate | Same `SalesInvoices` table, different Status / Estimate* columns | Matches original — no separate tables |"
    )
    lines.append(
        "| Subset size | **%d keep** / **%d skip** of %d | Current SmartPOS features + original link tables (many-to-many). Expect Phase 2 to collapse some links into FK columns. |"
        % (len(keep), len(skipped), len(all_tables))
    )
    lines.append(
        "| Auth for connection | Windows Integrated (same as original config) | Already works on this machine |"
    )
    lines.append("")
    lines.append("## 2. Environment verified")
    lines.append("")
    lines.append(r"- SQL Server 2012 (SP4) 11.0.7001 Express on `.\SQLEXPRESS` — **verified**.")
    lines.append("- Original DB online, 903 tables, 898 PKs, 0 FKs, 2206+ non-PK indexes, 856 defaults — **verified** (catalog only).")
    lines.append("- `tbl_OM_Objects` 298 / `tbl_OM_ObjAttributes` 3164; OBJREF relationships 442 — **verified**.")
    lines.append("- Empty leftover DB `SmartPOSv1` (11 tables, migration 0001_master_data.sql, created 2026-12-16) — **verified**; script not in repo; **to be dropped in Phase 3** after backup.")
    lines.append("- Original connection string host matches Express; **do not write** to original catalog.")
    lines.append("- SmartPOS app still 100% in-memory (`StoreData*`, `ProductCatalog`) — **verified** from source.")
    lines.append("")
    lines.append("## 3. SmartPOS in-memory inventory")
    lines.append("")
    lines.append(f"- Model types (sealed class/record): **{len(inv['models'])}**")
    lines.append(f"- Public collections on StoreData/ProductCatalog: **{len(inv['collections'])}**")
    lines.append(f"- AppSettings keys: **{len(inv['settings_keys'])}** (prefixes: {', '.join(inv['settings_prefixes'])})")
    lines.append(f"- Generic SetUp `Table(\"...\")` names: {', '.join(inv['setup_tables']) or '(none found)'}")
    lines.append("")
    lines.append("### Collections")
    lines.append("")
    lines.append("| File | Name | Type |")
    lines.append("|---|---|---|")
    for c in inv["collections"]:
        lines.append(f"| `{c['file']}` | `{c['name']}` | `{c['type']}` |")
    lines.append("")
    lines.append("### Model types")
    lines.append("")
    lines.append("| File | Type |")
    lines.append("|---|---|")
    for m in inv["models"]:
        lines.append(f"| `{m['file']}` | `{m['name']}` |")
    lines.append("")
    lines.append("## 4. Feature → table map")
    lines.append("")
    lines.append("Full CSV: [`db-feature-map.csv`](db-feature-map.csv). Summary:")
    lines.append("")
    for feat in resolved_map:
        lines.append(f"### {feat['area']}")
        lines.append("")
        lines.append(f"- **SmartPOS:** {feat['smartpos']}")
        lines.append(f"- **Tables ({len(feat['resolved_tables'])}):** " + ", ".join(f"`{t}`" for t in feat["resolved_tables"]))
        if feat.get("missing_tables"):
            lines.append(
                "- **Named but not found / needs Phase 2 verify:** "
                + ", ".join(f"`{t}`" for t in feat["missing_tables"])
            )
        lines.append(f"- **Notes:** {feat['notes']}")
        lines.append("")
    lines.append("## 5. Subset and skipped tables")
    lines.append("")
    lines.append(f"- Keep: **{len(keep)}** tables — [`db-keep-tables.csv`](db-keep-tables.csv) and list below.")
    lines.append(f"- Skip: **{len(skipped)}** — [`db-skipped-tables.csv`](db-skipped-tables.csv).")
    lines.append("")
    lines.append("### Skip reasons (counts)")
    lines.append("")
    lines.append("| Reason | Count |")
    lines.append("|---|---|")
    for reason, n in skip_reasons.most_common():
        lines.append(f"| {reason} | {n} |")
    lines.append("")
    lines.append("### Keep list")
    lines.append("")
    for t in sorted(keep):
        ncol = len(columns.get(t, []))
        lines.append(f"- `{t}` ({ncol} columns)")
    lines.append("")
    lines.append("## 6. Type and key decisions")
    lines.append("")
    lines.append("Column-level map: [`db-table-map.csv`](db-table-map.csv).")
    lines.append("")
    lines.append("| Original | SmartPOS | Rule |")
    lines.append("|---|---|---|")
    lines.append("| `Id char(36)` | `uniqueidentifier` | PK; prefer `NEWSEQUENTIALID()` default to reduce fragmentation |")
    lines.append("| `float` money/qty | `decimal(18,4)` | Match C# `decimal` models |")
    lines.append("| `float` percent | `decimal(9,4)` | Tax/commission/discount % |")
    lines.append("| `ntext` / `text` | `nvarchar(max)` | Deprecated on 2012+ |")
    lines.append("| `varchar` (user text) | `nvarchar(n)` | Unicode names/notes |")
    lines.append("| `datetime` | `datetime2(3)` | Allowed on 2012 |")
    lines.append("| Link tables (`AId`,`BId`) | composite PK + **FK** + reverse index | Original had no FKs |")
    lines.append("| Audit 7 columns | keep `CreationDate`, `ModificationDate`, `UserLoginId`; drop `OMTranDate`, `ClientAddress`, `ClientAction`, `ServerName`; add `RowVersion` | Slim audit |")
    lines.append("| `Logins.Password` | `PasswordHash nvarchar(500)` | Never store plaintext |")
    lines.append("")
    lines.append(f"Type frequency in **keep** set: {dict(type_counts.most_common())}")
    lines.append("")
    lines.append("### Naming")
    lines.append("")
    lines.append("- **Tables:** `tbl_DYN_SalesInvoices` → `dbo.SalesInvoices` (drop prefix).")
    lines.append("- **Columns:** keep original names where kept (e.g. `InvNumber`, `AbsNumber`, `GrandTotal`).")
    lines.append("- **Schema:** `dbo` only for v1.")
    lines.append("- **Do not** recreate `tbl_OM_*` in SmartPOS.")
    lines.append("")
    lines.append("### Indexes to port (sample from original)")
    lines.append("")
    lines.append(core_indexes_summary())
    lines.append("Full index dump: [`db-metadata/indexes.csv`](db-metadata/indexes.csv).")
    lines.append("")
    lines.append("### FK derivation")
    lines.append("")
    lines.append(
        "Original has **zero** foreign keys. Relationships are in `tbl_OM_ObjAttributes` where "
        "`AttributeRefType = OBJREF` (442 rows → [`db-metadata/om_objrefs.csv`](db-metadata/om_objrefs.csv)). "
        "Phase 2 DDL must add FKs for every kept OBJREF that points at a kept table "
        "(e.g. InvoiceItem→Item, SalesInvoice→Customer/CashRegister/BusinessLocation)."
    )
    lines.append("")
    lines.append("## 7. SQL Server 2012 compatibility matrix")
    lines.append("")
    lines.append("Compat level: **110**. Every migration and repository SQL must run on 2012 SP4 Express.")
    lines.append("")
    lines.append("### Allowed (use freely)")
    lines.append("")
    lines.append("- `SEQUENCE` / `NEXT VALUE FOR` (invoice numbers)")
    lines.append("- `OFFSET … FETCH` (paging)")
    lines.append("- `THROW`, `TRY/CATCH`, `TRY_CONVERT`, `IIF`, `CONCAT`, `FORMAT`, `EOMONTH`")
    lines.append("- `MERGE`, window functions (`ROW_NUMBER`, `SUM() OVER`, ROWS frames)")
    lines.append("- Filtered indexes, `datetime2`, `time`, `date`")
    lines.append("- `sp_getapplock` for migration mutual exclusion")
    lines.append("")
    lines.append("### Banned (2016+ or later)")
    lines.append("")
    lines.append("- `STRING_AGG`, `STRING_SPLIT`, `TRIM`, `TRANSLATE`, `CONCAT_WS`, `STRING_ESCAPE`")
    lines.append("- `JSON_*`, `OPENJSON`, `FOR JSON`")
    lines.append("- `DROP IF EXISTS`, `CREATE OR ALTER`")
    lines.append("- `SESSION_CONTEXT`, temporal tables, graph, UTF-8 collations as requirement")
    lines.append("- Always use `IF OBJECT_ID(N'…', N'U') IS NULL` instead of `DROP IF EXISTS`")
    lines.append("")
    lines.append("### Client / connection notes (`Microsoft.Data.SqlClient`)")
    lines.append("")
    lines.append("- Prefer Windows Integrated auth (matches original `HD.Settings.Config`).")
    lines.append("- Driver defaults `Encrypt=True`; SQL 2012 often lacks a trusted cert → make `Encrypt` and `TrustServerCertificate` configurable (LAN default: encrypt on + trust server cert, or encrypt off for pure local). Document trade-off in `docs/database.md` (Phase 2/3).")
    lines.append("- Pooling on; command timeout configurable; no secrets in source.")
    lines.append("")
    lines.append("## 8. Integrity hot spots")
    lines.append("")
    lines.append("| Hot spot | Protection |")
    lines.append("|---|---|")
    lines.append("| Invoice / estimate number per prefix | `SEQUENCE` per prefix **or** counter row with `UPDLOCK, HOLDLOCK`; unique index on `(Prefix, AbsNumber)` (original has `IX_…_Prefix_AbsNumber_Id`) |")
    lines.append("| Stock decrement / batch allocation | Single transaction with invoice+items+batches+`StockTransactions`; optional CHECK or app rule for negative stock per `AppSettings.WarnNegativeStock` |")
    lines.append("| Cash register balance | Update register + insert `CashRegisterTransactions` in same UoW; `RowVersion` on register |")
    lines.append("| Customer credit / store credit / advance | Update customer balances in same payment/return transaction; unique customer code |")
    lines.append("| GRN → stock increase | GRN + GRNItems + batches + stock + optional supplier payment — one transaction |")
    lines.append("| Sales return effects | Return header + lines + reverse stock + refund mode side-effects + invoice returned qty — one transaction |")
    lines.append("| Concurrent terminals | App lock on migrate; optimistic concurrency on masters; no `MAX()+1` |")
    lines.append("")
    lines.append("## 9. Slice plan (Phase 2 design → Phase 3 implement)")
    lines.append("")
    lines.append("| Slice | Migration (indicative) | Tables (indicative) | Repository / wiring |")
    lines.append("|---|---|---|---|")
    lines.append("| 1 Connection + migrator | `0001_schema_version.sql` | `SchemaVersion`, `ConfigSettings` | `IDbConnectionFactory`, `DbMigrator`, settings load into `AppSettings` |")
    lines.append("| 2 Users | `0002_users.sql` | Logins, LoginGroups, Employees, AccessRights* | Switch User; `LoginAccount` |")
    lines.append("| 3 Locations / registers | `0003_locations.sql` | BusinessLocations, CashRegisters, Warehouses, Addresses | `StoreData.Locations` |")
    lines.append("| 4 Catalogue | `0004_items.sql` | Items, Categories, MeasuringUnits, Tax*, ItemBatchs, ItemPrices, AlternateBarcodes | `ProductCatalog` load/save |")
    lines.append("| 5 Customers | `0005_customers.sql` | Customers, CustomerGroups | `StoreData.Customers` |")
    lines.append("| 6 Billing | `0006_sales.sql` | SalesInvoices, InvoiceItems, InvoiceItemBatchs, PaymentDetails, sequences | Save/Hold/Pick/Cancel/Estimate/Express Pay |")
    lines.append("| 7 Cash / card | `0007_cash.sql` | CashRegisterTransactions, Traces, CreditCardSlips | Register amount, transfers, find-slip |")
    lines.append("| 8 Returns | `0008_returns.sql` | SalesReturns (+ line strategy) | Sales Return Manager |")
    lines.append("| 9 Purchasing | `0009_grn.sql` | Suppliers, GRNs, GRNItems, GRNBatchs, SupplierPayments | GRN window, supplier manager |")
    lines.append("| 10 Stock docs | `0010_stock.sql` | StockTransfers*, StockTransactions | Stock pages |")
    lines.append("| 11 Receive payment | `0011_receive.sql` | ReceivedPayments | Receive Payment + ledger queries |")
    lines.append("| 12 Reports | `0012_reports.sql` | ReportDefs, sticker settings, images | Replace sample `ReportQueries` |")
    lines.append("| 13 Remainder Set-Up | `0013_setup_misc.sql` | LookUpValues, Cheques, sparse stubs | TablePageSpec pages |")
    lines.append("")
    lines.append("## 10. Risks and open questions")
    lines.append("")
    lines.append("1. **Wide tables:** `SalesInvoices` (121 cols) / `InvoiceItems` (116) / `Items` (87). Phase 2 should keep columns SmartPOS reads/writes and stub the rest as NULL-able only if a screen might need them soon; avoid inventing UI for unused cols.")
    lines.append("2. **Categories vs Collections:** confirm exact master table for item category tree against OM `Category` / screenshot Item Manager.")
    lines.append("3. **Sales return line storage:** confirm whether returns use dedicated line table or InvoiceItems linkage — Phase 2 must read OM SalesReturn attributes (metadata already extracted).")
    lines.append("4. **ReportDefs table name:** fuzzy match may be needed; verify before slice 12.")
    lines.append("5. **Leftover `SmartPOSv1` DB:** drop only after user OK in Phase 3; take `.bak` first.")
    lines.append("6. **Not verified in Phase 1:** live write round-trips, UI regression with DB, actual FK DDL compile on 2012, password hashing choice finalization.")
    lines.append("")
    lines.append("## 11. Metadata artifacts")
    lines.append("")
    lines.append("All under `reports/db-metadata/` (catalog / OM definition only — **no business row data**):")
    lines.append("")
    for p in sorted(META.glob("*.csv")):
        lines.append(f"- `{p.name}` ({p.stat().st_size} bytes)")
    lines.append("")
    lines.append("## 12. What Phase 1 did NOT do")
    lines.append("")
    lines.append("- No changes under `Infrastructure/`, `Services/`, or views.")
    lines.append("- No INSERT/UPDATE/DELETE/DROP against any database.")
    lines.append("- No reading of business rows from the original DB.")
    lines.append("- No connection dialog, no NuGet package add yet (Phase 2/3).")
    lines.append("")

    path = OUT / "db-analysis.md"
    path.write_text("\n".join(lines) + "\n", encoding="utf-8")
    print("Wrote", path)


def main() -> None:
    print("Inventory…")
    inv = inventory_storedata()
    print("Load tables/columns…")
    all_tables = load_tables()
    columns = load_columns()
    print(f"  tables={len(all_tables)} column-tables={len(columns)}")
    keep, resolved_map = expand_feature_tables(all_tables)
    skipped = classify_skips(all_tables, keep)
    print(f"  keep={len(keep)} skip={len(skipped)}")
    write_feature_csv(resolved_map)
    write_skipped(skipped)
    write_keep(keep, columns)
    map_rows = column_map_rows(columns, keep)
    write_table_map(map_rows)
    write_analysis(inv, all_tables, keep, skipped, resolved_map, columns)
    print("Phase 1 artifacts complete.")


if __name__ == "__main__":
    main()
