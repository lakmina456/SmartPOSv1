# Empty-invoice + Set-Up parity (2026-12-12)

## Empty F-keys (verified live)

| Key | HDPOS | SmartPOS | Match |
|---|---|---|---|
| F3 Change Price | Information: There is no item to Change the Price. | Information: There is no item to Change the Price. | OK |
| F5 Express Pay | Information: Invoice amount is zero. | Information: Invoice amount is zero. | OK |
| F8 Pay Now | Information: Invoice Quantity is zero. | Information: Invoice Quantity is zero. | OK |
| F11 Estimate | Information: There is no invoice in progress. | Information: There is no invoice in progress. | OK |

## Set-Up

| App | Result |
|---|---|
| HDPOS | Opens Set-Up; Go Back To Main Screen returns to billing (verified) |
| SmartPOS | `SetUpCommand` opens Set-Up (Welcome to Set-Up + side modules). Screenshot: `sp_Set_Up.png` |

## Not checked this pass

- Set-Up module deep walk in SmartPOS vs HDPOS
- Item add / GRN save flows
- Pay Now / Express Pay with lines
- Visual pixel compare of Set-Up icons
- REVIEW.md F33-F60

## Notes

- First HDPOS empty probe run was invalid (invoice had lines). Re-run on empty bill (qty 0, total 0.00).
- Stale SmartPOS process can show Set-Up as not built; clean rebuild + restart required after merge.
- Script: `tools/hdpos-audit/parity_empty_qa.ps1`
