# LIVE-G12 GRN free quantity (2026-12-25)

Original (live, `../D2-007/original_new_grn.png`): New GRN grid has Received Paid Qty/Weight, Received Free Qty/Weight
and Total Qty/Weight; the GRN template has RECEIVEDFREEQTYORWEIGHT. Original DB: tbl_DYN_GRNItems.FreeItemsQuantity.

SmartPOS: `GrnLine.FreeQuantity` / `TotalQuantity`, the two grid columns, upload reads RECEIVEDFREEQTYORWEIGHT,
migration 0017 adds dbo.GrnItems.FreeQuantity, stock receives paid + free, amounts use the paid quantity only.

Proof (SmartPOS run live, test GRN then fully reverted): upload of paid 2 + free 1 (T00071) and free 3 only (T00072):
grid `smartpos_grn_free.png` shows Total 3 / 3 and amounts on paid units only. After Save: GrnItems rows 2/1 and 0/3,
stock +3 and +3. Test GRN SP-R00007 and its stock moves, batch row and item changes were deleted; series back to 7.

Not compared: the original's free-quantity amounts / stock posting (needs a saved GRN in the original).
