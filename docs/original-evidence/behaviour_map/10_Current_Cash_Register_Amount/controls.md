# 10 Current Cash Register Amount — controls

Legend: **V** = verified live · **S** = skipped safety · deep = 2026-12-12 night

| ID | Region | Caption | Type | Shortcut | Enabled on open | Action | Risk | Evidence |
|---|---|---|---|---|---|---|---|---|
| L1 | Body | Business Location: + value | static | — | — | display | V | `101` |
| L2 | Body | Cash Register Number : + value | static | — | — | display (note space before `:`) | V | `101` |
| L3 | Body | Current Cash : + amount | static | — | — | display | V | `101` |
| L4 | Body | Number of Cheques : + count + with amount: + amt | static | — | — | display | V | `101` |
| L5 | Body | Number of credit card slips : + count + with amount: + amt | static | — | — | display | V | `101` |
| L6 | Body | Current Food Coupon Amount : + amount | static | — | — | display | V | `101` |
| L7 | Footer | Total : + amount | static | — | — | = cash+chq+card+coupon (**V** arith) | V | `101` |
| B1 | Footer | Close | button | Esc also | en | closes modal → main | V | `105` / Esc `103` |
| B2 | Footer | Print (F5) | button | F5 | en | **NOT CLICKED** | S | — |
