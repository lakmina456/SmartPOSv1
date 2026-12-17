# SmartPOSv1 Set-Up page 4: gap list

Compared on 13 Dec 2026 against `HDPOS_Investigation/screenshots/20_SetUp_Page4/` (0213-0226).

Not built or run, so **untested** until built on Windows. Shots are 1456 px wide (1 px ≈ 1.32 WPF units).

| Ref | Screen | SmartPOSv1 file | State |
|---|---|---|---|
| 0213, 0214 | Balance Sheet / Profit And Loss / Trial Balance | `Views/SetUpPages34.cs` `StatementView` | new |
| 0215 | Collections | `Views/SetUpPages34.cs` `CollectionsView` | new |
| 0216 | Event Logs | `SetUpListSpecs.EventLogs()` | new |
| 0217 | Price Lists | `Views/SetUpPages34.cs` `PriceListsView` | new |
| 0218 | Time Token | `SetUpListSpecs.TimeTokens()` | new |
| 0219 | Credit Note | `SetUpListSpecs.CreditNotes()` | new |
| 0220 | Supplier Cheque | `SetUpListSpecs.SupplierCheques()` | new |
| 0221 | Graph Manager | `Views/SetUpPages34.cs` `GraphManagerView` | new |
| 0222 | Time In Time Out | `SetUpListSpecs.TimeInOut()` | new |
| 0223 | Drill Downs | `SetUpListSpecs.DrillDowns()` | new |
| 0224, 0225 | Set Parameter Values, Select Cash Register | `Views/ChartControl.cs` `GraphParameterWindow` | new |
| 0226 | Graph View Setting (pie) | `Views/ChartControl.cs` `GraphViewWindow`, `ChartControl` | new |

## Fixed
| Area | Was | Now |
|---|---|---|
| Page 4 functions | "not built yet" page | each opens its page inside Set-Up |
| Statements (0213, 0214) | n/a | radios Profit And Loss / Balance Sheet / Trial Balance, Select Company, Time Range, From / To, View Details; two grids side by side with Total Records and Net Profit / Net Loss / Total lines, worked out from the store's invoices, GRNs, stock value and account balances |
| Collections (0215) | n/a | Object Type (Item / Customer) on the left; collections with add / edit / view / delete / copy, add objects, list objects, renumber |
| Price Lists (0217) | n/a | price lists on the left; a fixed-margin list covers every item at default price less the margin; others hold their own item prices; the Wholesale list follows the Wholesale customer group's discount |
| Graph Manager (0221) | n/a | Graph Def Group tree, Show Inactive / Show All under group checks, add / edit / delete / copy / run (F5), group add / rename / delete, remove from group, activate / deactivate; Run asks the parameters and draws the graph |
| Graphs (0224-0226) | n/a | six graphs from the store's own data: brand sales, brand stock, cash register amounts (cash / card), category stock per warehouse, date profit; bar, column, stacked column, area, pie (3D) and funnel drawn in WPF |
| Event Logs (0216) | n/a | the store's event log, which Settings now also writes to |

## Still different / guessed
- Charts are drawn by SmartPOS, so fonts, gradients and the 3D pie side differ from the reference's chart control.
- Graph View Setting's print, PDF, mail and export tiles say "not built yet"; Transparency and Rotate X / Y are shown but change nothing.
- "Use FIFO To Get Stock Value" is shown but the stock value is always worked out the one way.
- Collections' last three tiles and Price Lists' two left-pane tiles are guesses at what the reference tiles do.
- Price lists are not applied by billing except through the Wholesale customer group discount.
- Time Token, Credit Note, Supplier Cheque, Time In Time Out and Drill Downs are lists with seeded rows; their own actions say "not built yet" where the app has no matching behaviour.

### From the behaviour map (13 Dec 2026, unverified)
- Set-Up deep pass, page 4: tile names not found for Time Token (7), Supplier Cheque (6), Time In Time Out (4), Price Lists (4), Collections (4), Graph (4), Drill Downs (3), Credit Note (2), Event Logs (Event Setting). Full table in `behaviour-map-gap-list.md`.
