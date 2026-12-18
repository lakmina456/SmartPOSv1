# Database Phase 2 — design layer (implemented)

**Date:** 2026-12-18  
**Status:** Code landed; `dotnet build` 0/0. Migration `0001` applied to `SmartPOS` on `.\SQLEXPRESS` via sqlcmd (**verified**). C# `DbMigrator` path compiles; full UI attach round-trip left for interactive first-run.

## What shipped

| Area | Location |
|---|---|
| NuGet | `Microsoft.Data.SqlClient` 5.2.2, `System.Security.Cryptography.ProtectedData` 8.0.0 |
| Options / factory | `Infrastructure/Data/DbOptions.cs`, `IDbConnectionFactory.cs`, `SqlConnectionFactory.cs` |
| DPAPI config | `Infrastructure/Data/ConnectionConfigStore.cs` → `%LocalAppData%\SmartPOSv1\connection.json` |
| Migrator | `Infrastructure/Data/DbMigrator.cs` + embedded `Migrations/0001_schema_version.sql` |
| UoW | `Infrastructure/Data/UnitOfWork.cs` |
| Settings repo | `Repositories/SettingsRepository.cs` |
| Future ports | `Repositories/RepositoryContracts.cs` (invoice/item/customer/…) |
| Password hash | `PasswordHasher.cs` (PBKDF2) |
| Doc numbers | `DocumentNumberAllocator.cs` (needs Series table in Phase 3) |
| Session / bootstrap | `DatabaseSession.cs`, `DatabaseBootstrap.cs` |
| UI | `Views/DatabaseConnectionWindow.cs`; `DialogService.ConfigureDatabase()` |
| Startup | `MainWindow` loads session when `Enabled`; prompts only if no `connection.json` |
| Docs | `docs/database.md` |

## Decisions carried from Phase 1

- Database name **SmartPOS** (not the leftover `SmartPOSv1`, not HDPOS).
- Tables without `tbl_DYN_` prefix (`ConfigSettings`).
- `uniqueidentifier` + `rowversion` + slim audit columns.
- In-memory `StoreData` remains authoritative until Phase 3 wires writes.

## Not in Phase 2

- Dropping leftover `SmartPOSv1` DB.
- Item/invoice/customer tables and StoreData write path.
- Settings Technical screen button for SQL (use `ConfigureDatabase()` / first-run dialog).
