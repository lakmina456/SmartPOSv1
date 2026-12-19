# SmartPOS database (SQL Server 2012)

## Overview

SmartPOS persists to **Microsoft SQL Server 2012** (compat level 110) using **ADO.NET** (`Microsoft.Data.SqlClient`). There is no Entity Framework or Dapper.

Phase 2 shipped the connection layer, migrator, `ConfigSettings`, and repository ports. Phase 3 slices 2–13 persist users through Set-Up misc. Migrations 14–15 add every original catalog table as empty schema, using the same unprefixed names as the SmartPOS tables (`Customers`, `Appointments`, `OM_Objects`).

**Never point SmartPOS at the original HDPOS catalog** (`HDPOSsmartV2.*`). Use a separate database (default name `SmartPOS`).

## Prerequisites

- SQL Server 2012 SP4 (or later) Express/Standard. This machine’s target is `.\SQLEXPRESS`.
- Windows account with rights to create databases (or a DBA-created empty `SmartPOS` database + login).
- `sqlcmd` optional for manual checks.

## First run

1. Start SmartPOS. If `%LocalAppData%\SmartPOSv1\connection.json` is missing or the saved connection cannot be opened, the **Database Connection** dialog opens.
2. Defaults: server `.\SQLEXPRESS`, database `SmartPOS`, Windows Integrated auth, Encrypt + Trust server certificate (typical for local 2012).
3. **Test Connection** → creates the database if needed and reports `@@VERSION`.
4. **OK (F8)** → runs migrations, saves `connection.json` (SQL passwords DPAPI-protected), enables the session.
5. **Cancel** closes SmartPOS. A working SQL Server database is required. There is no in-memory login.
6. After migrate, first run shows **Onboard** (company name, shop name, address, Admin password) and a one-time recovery code, then the **Login** window.

Re-open the dialog later via code (`DialogService.ConfigureDatabase()`); Settings Technical “SQL Server” UI wiring is Phase 3.

## Connection file

Path: `%LocalAppData%\SmartPOSv1\connection.json`

- No secrets in the repo.
- SQL password (if used) is DPAPI-encrypted for the current Windows user.
- Delete the file to see the first-run prompt again.

### Encrypt / TrustServerCertificate

`Microsoft.Data.SqlClient` defaults to `Encrypt=True`. SQL Server 2012 on a LAN often has no trusted certificate. SmartPOS defaults:

| Setting | Default | Note |
|---|---|---|
| Encrypt | true | Prefer encrypted traffic |
| TrustServerCertificate | true | Accept the instance cert (local/LAN) |

For production with a real cert, set TrustServerCertificate to false. For pure local lab without TLS, Encrypt can be turned off in the dialog.

## Migrations

Scripts live in `Infrastructure/Data/Migrations/` as embedded resources (`NNNN_name.sql`).

| Version | Script | Objects |
|---|---|---|
| 1 | `0001_schema_version.sql` | `SchemaVersion`, `ConfigSettings` |
| 2 | `0002_users.sql` | `LoginGroups`, `Employees`, `Logins`, `AccessRights` |
| 3 | `0003_locations.sql` | `BusinessLocations`, `CashRegisters`, `Warehouses`, `DocumentNumberSeries` |
| 4 | `0004_items.sql` | `Categories`, `MeasuringUnits`, `TaxDefinitions`, `TaxStructureElements`, `Items`, `ItemBatchs` |
| 5 | `0005_customers.sql` | `CustomerGroups`, `Customers` |
| 6 | `0006_sales.sql` | `SalesInvoices`, `InvoiceItems`, `InvoicePayments` (Held/Estimate via DocumentType) |
| 7 | `0007_cash.sql` | `CreditCardSlips`, `CashTransfers`, `CashTransferSlips` (balances on `CashRegisters`) |
| 8 | `0008_returns.sql` | `SalesReturns`, `SalesReturnItems` |
| 9 | `0009_grn.sql` | `Suppliers`, `Grns`, `GrnItems`, `SupplierPayments`, `SupplierPaymentAllocations` |
| 10 | `0010_stock.sql` | `StockDocuments`, `StockDocumentItems`, `StockTransactions` |
| 11 | `0011_receive.sql` | `ReceivedPayments`, `ReceivedPaymentTenders`, `ReceivedPaymentAllocations` |
| 12 | `0012_reports.sql` | `ReportGroups`, `ReportDefinitions`, `StickerSheetSettings`, `StickerSheetLines` |
| 13 | `0013_setup_misc.sql` | `Cheques`, `Graphs`, `SetUpTableRows`, `SetUpExtras`, `SetUpNumberSeries` |
| 14 | `0014_original_tables.sql` | Original catalog tables with `tbl_DYN_` removed (`tbl_OM_*` → `OM_*`). Skips a name that already exists as a SmartPOS app table. |
| 15 | `0015_original_tables_unprefixed.sql` | Drops leftover `tbl_DYN_*` / `tbl_OM_*` copies from the first 0014, then creates any missing unprefixed original tables. |

Regenerate with `powershell -File tools/original-schema/dump_original_tables.ps1 -StripPrefixes`. Do not copy original row data. The app still reads and writes the SmartPOS tables from 0001–0013. Where a SmartPOS table already used the unprefixed name (`Customers`, `Items`, …), that SmartPOS table is kept.

Rules:

- SQL Server **2012** only: no `DROP IF EXISTS`, `CREATE OR ALTER`, `STRING_AGG`, `JSON_*`.
- Use `IF OBJECT_ID(N'…', N'U') IS NULL` for idempotent creates.
- Batches separated by `GO`.
- `DbMigrator` takes `sp_getapplock`, runs each script in a transaction, records `SchemaVersion`.
- App refuses to run if the database version is **newer** than the embedded scripts.

### Manual migrate check

```bat
sqlcmd -S .\SQLEXPRESS -E -d SmartPOS -Q "SELECT * FROM dbo.SchemaVersion ORDER BY Version"
```

## Backup / restore

```bat
sqlcmd -S .\SQLEXPRESS -E -Q "BACKUP DATABASE [SmartPOS] TO DISK='C:\Temp\SmartPOS.bak' WITH INIT"
sqlcmd -S .\SQLEXPRESS -E -Q "RESTORE DATABASE [SmartPOS] FROM DISK='C:\Temp\SmartPOS.bak' WITH REPLACE"
```

The leftover empty `SmartPOSv1` database was dropped on 2026-12-19 after a backup (`SmartPOSv1_pre_drop.bak` in the SQL Server Backup folder). The live database is `SmartPOS`.

## Layout in code

| Piece | Location |
|---|---|
| Options / factory | `Infrastructure/Data/DbOptions.cs`, `SqlConnectionFactory.cs` |
| Config DPAPI store | `Infrastructure/Data/ConnectionConfigStore.cs` |
| Migrator | `Infrastructure/Data/DbMigrator.cs` |
| Session | `Infrastructure/Data/DatabaseSession.cs`, `DatabaseBootstrap.cs` |
| Settings repo | `Infrastructure/Data/Repositories/SettingsRepository.cs` |
| Future repos (ports) | `Infrastructure/Data/Repositories/RepositoryContracts.cs` |
| Password hashing | `Infrastructure/Data/PasswordHasher.cs` (PBKDF2) |
| Number allocator | `Infrastructure/Data/DocumentNumberAllocator.cs` (needs Series table in a later migration) |
| Connection UI | `Views/DatabaseConnectionWindow.cs` |

## Phase 3 slice order

See `reports/db-analysis.md` section 9: users → locations → items → customers → sales → cash → returns → GRN → stock → receive payment → reports → Set-Up misc.
