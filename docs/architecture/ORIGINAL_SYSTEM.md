# The original system (HDPOS Smart V2) as the guides describe it

Built only from the 693 guide cards in `docs/knowledge/cards/` (see `docs/knowledge/INDEX.md`). Nothing here was checked
against the running program, which this work had no access to. **S** stated in a guide, **I** inferred, **U** unknown.

## 1. Deployment shapes

```mermaid
flowchart LR
  subgraph SA["Stand-alone (SA)"]
    A1[HDPOS client] --> DB1[(Database.db3 SQLite\nor SQL Server)]
    CFG1[HD.Settings.config + .Enc] -.connection.-> A1
  end
  subgraph CS["Client-server (CS)"]
    C1[Client PC 1] --> SRV[IIS HDPOSServer]
    C2[Client PC 2] --> SRV
    SRV --> DB2[(SQL Server)]
    C1 -. disconnected mode .-> LDB[(local DB + sync service\nregister prefix numbers)]
  end
```
- SA keeps data under ProgramData (SQLite by default, SQL Server optional, warning to move off SQLite) (S: D032, D033, D460, D677).
- CS clients ask for the server address at first start; disconnected mode keeps selling with register prefixes and syncs later; some functions are blocked offline (S: D015, D370, D615, D624, D625, D687; limits list in APPLICATION.md).

## 2. Start-up

```mermaid
flowchart TD
  S0[Start program] --> S1{Second copy already running?}
  S1 -- U: no guide --> Q1[[QUESTIONS Q1]]
  S1 --> S2[Read connection config]
  S2 --> S3{Database reachable?}
  S3 -- no --> S4[Database connection window / restore / create]
  S3 -- yes --> S5{Company exists?}
  S5 -- no --> S6[Welcome + Add New Company:\nname, location, prefix, start number]
  S5 -- yes --> S7[Login: user, password, cash register]
  S6 --> S7
  S7 --> S8{Register in use elsewhere?}
  S8 -- yes --> S9[Ask to take over / choose another]
  S8 -- no --> S10[Start-of-day cash count if enabled]
  S9 --> S10
  S10 --> S11[Main window: billing + tool strip\nor login's start-up window]
```
Sources: D033 p16-p17, D589, D622, D227, D684 (S); second start U.

## 3. Configuration chain (where every value comes from)

```mermaid
flowchart LR
  CO[Company] --> BL[Business location]
  BL --> PS[Printer Setting profile\nDocument Type -> Report Format]
  BL --> SMS[SMS setting]
  BL --> EM[Email + Email Template settings]
  BL --> SRP[Second receipt printer\nnamed printer, format, copies, ask]
  BL --> ARP[Additional receipt printers / KOT\nnamed printer, format, copies, with invoice/estimate/ABO]
  BL --> FS[File setting: save invoice PDF/XML]
  BL --> WH[Default warehouse, registers, tax override]
  BL --> CF[Code Format per document type]
  GS[General / Invoice / other Settings pages\nsome need restart] --> FN[Every function]
  AR[Access rights per role\n1/0, restart] --> FN
  PS --> FN
  CF --> FN
```
Sources: D114, D117, D366, D377, D565, D602, D603, D680, D690 (S); SETTINGS.md.

## 4. Sale flow

```mermaid
flowchart TD
  B0[Scan / type item] --> B1{Found?}
  B1 -- no --> B2[Warning if enabled / add item]
  B1 -- yes --> B3[Batch / label / weight / quantity rules]
  B3 --> B4[Price: item, group, price list, batch, manual]
  B4 --> B5[Tax: structure, place of supply, location override]
  B5 --> B6[Offers + spot discounts]
  B6 --> B7{Customer needed?}
  B7 --> B8[Hold F6 / Pick Held F7 / Cancel F10]
  B7 --> B9[Pay Now F8: payment tabs]
  B7 --> B10[Express Pay F5: default mode]
  B9 --> B11[Save]
  B10 --> B11
  B11 --> B12[Number from Code Format]
  B12 --> B13[Stock out, FA posting, register amount, loyalty, commission]
  B13 --> B14{Print?}
  B14 -- Save & Print / Express Pay print on --> B15[Print route]
  B13 --> B16[Email / SMS / save file]
```

## 5. Print route (the Express Pay question)

```mermaid
flowchart TD
  P0[Document saved with print] --> P1{Ask For Print Format And Printer On Every Print?}
  P1 -- yes --> P2[Format And Printer Setting window:\nrows of Select Format + Select Printer, or Do not print]
  P1 -- no --> P3[Location Printer Setting:\nreport format of this document type]
  P3 --> P4[Printer: Windows default\nI: D033 p16, D677 p17]
  P2 --> P5[Print N copies\nNumber of invoices to print]
  P4 --> P5
  P5 --> P6{Second receipt printer on?}
  P6 -- yes --> P7[Ask if set, then print on named printer]
  P5 --> P8{Additional receipt printers active\nfor this document?}
  P8 -- yes --> P9[Print KOT / tokens on named printers]
```
- No Save-As dialog appears in any guide for an invoice print (S by absence across D004, D017, D437, D532, D677).
- Which physical printer the main invoice uses when the location's profile names only report formats is **U**; best reading is the Windows default (I). QUESTIONS Q2.

## 6. Document lifecycle

```mermaid
stateDiagram-v2
  [*] --> Draft: lines on screen
  Draft --> Held: Hold (no stock effect)
  Held --> Draft: Pick Held
  Draft --> Estimate: Save as estimate
  Estimate --> Draft: Convert
  Draft --> Saved: Save / Express Pay
  Saved --> Pending: unpaid part (credit limit checked)
  Pending --> Paid: Receive payment
  Saved --> Paid
  Saved --> Edited: Edit (right needed, re-posts)
  Saved --> Returned: Sales return (full/partial)
  Saved --> Deleted: Delete (right needed, reverses)
  Paid --> Returned
```
Sources: D004, D005, D018, D028, D509, DOCUMENTS.md.

## 7. Cash register day

```mermaid
stateDiagram-v2
  [*] --> Closed
  Closed --> Open: Start of day, count denominations\n(from master register)
  Open --> Open: Sales, refunds, payouts,\ntransfers, cheques
  Open --> Closed: End of day: count, difference,\nmove to master register, print session
```
Sources: D684, D407, D408, D628, D631, D633-D637.

## 8. Stock and money flows

```mermaid
flowchart LR
  PO[Purchase order] --> GRN[GRN: stock in, batches, labels]
  GRN --> SUP[Supplier pending] --> PAY[Pay supplier]
  GRN --> STK[(Stock per warehouse / batch / label)]
  STK --> INV[Sales invoice] --> CUS[Customer pending] --> RCV[Receive payment]
  STK <--> TR[Transfers / corrections / dump]
  INV --> RET[Sales return] --> STK
  GRN --> PRET[Purchase return]
  INV & GRN & PAY & RCV & RET --> FA[(Financial accounts: double entry)]
  FA --> TALLY[Tally export]
```

## 9. What could not be learned from the guides
- Second start behaviour (Q1). Main printer source (Q2). Whether settings live in the database or the machine (SETTINGS "not stated"). Exact rounding and loyalty arithmetic where guides disagree (CONFLICTS C1-C14). Pictures were not viewed for most guides after D315 p2 (text layer only), so screen layouts from those guides need the screenshots folders.
