# D2-001 Sales Invoice Quantity Drill Down: parity proof (2026-12-21)

- Original: `original_with_item.png` (live, E-085: one invoice line, Quantity Total link). Observe only.
- SmartPOS: `smartpos_with_item.png` (Organic Corn Flakes 500g, batch picker OK, Quantity Total link).
- Side by side: `side_by_side.png`.

Measured on the captures (window 1008 x 715 in both; y from the window top):

| Item | Original | SmartPOS |
| --- | --- | --- |
| Tree right edge / grid left | 233 / 236 | 233 / 236 |
| Grid top / first row / grid bottom | 150 / 193 / 637 | 150 / 193 / 637 |
| Column lines | 397, 505, 667, 998 | 397, 505, 667, 998 |
| Close (green) | x 924-988, y 680-702 | x 925-988, y 680-700 |
| Total Quantity colour | #006400 | #006400 |
| Header "Total Sales Price" | wraps | wraps |

Same: title, Category Tree / ... / Apply row, Total Quantity, radios and search on one row, columns and figures,
Total Records, Close.

Different, recorded as global ledger rows (not this window): LIVE-G01 plain buttons are white in the original,
grey in SmartPOS; LIVE-G02 tree lines with +/- boxes and blue folders; LIVE-G03 Windows 11 radio buttons.
Data differs (the original's category is "Breakfast & Cereals", ours "Breakfast"), so the two-line row is not
compared.

Not checked in the original: Show Items Under Selected Group, search, ->, the ... button, Enter / Backspace.
