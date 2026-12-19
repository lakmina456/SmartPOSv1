# SmartPOS gap (original → SmartPOS today)

Date: 19 December 2026.

**No row is PARITY_OK.** This run did not open SmartPOS or the live original. Older gap lists are a checklist, not proof.

SmartPOS facts from AGENT_LOG, not re-verified here:

- Main billing look is locked.
- Login / onboard / required SQL shipped in E-075.
- App persist is still migrations 0001–0013. Original-named tables exist unprefixed and mostly empty.
- E-072 help-PDF gap list DOC-001–DOC-073, no PARITY_OK.

## Highest original behaviours SmartPOS still has to prove or build

From E-072 and this map. Status is UNVERIFIED this run.

| Original | Why it matters to the system | SmartPOS note from older reports |
|---|---|---|
| Edit invoice loads Main Billing with the same number | Chain C document life cycle | DOC-001 WRONG_SCREEN |
| Offers apply on the bill | Chain C price rules | DOC-002 not applied |
| GRN against PO | Chain B | DOC-003 |
| CR Sessions and Start/Open/End register | Chain F | DOC-004 DOC-005 |
| Gift card sale and Pay Now gift card | Chain C/G/K | DOC-006 DOC-007 |
| Multiple cards / coupons | Pay Now tabs | DOC-008 DOC-009 |
| Labels | Chain E/K | DOC-010 |
| Make Plan / BOM | Chain K | DOC-011 |
| Invoice-level In/Out State tax | Chain C/I | DOC-015 |
| Auto FA posts on save | Chain H | DB persist still SmartPOS tables |

## Database gap

Original write path uses 903 tables and OM links.
SmartPOS still writes the smaller 0001–0013 schema.
Until persist switches, stock, cash, FA, and document managers cannot stay in lock-step the way the original does.

## What not to do from this file

Do not restyle MainWindow. Do not copy vendor branding. Do not implement from this gap list until the user asks.
