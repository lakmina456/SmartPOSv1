# 19_Settings_Deep : System Settings hub of the original, all 27 tiles

Captured 2026-12-17 from the live original (`HDPOSsmartV2.SA.exe`) with window-targeted posted messages and PrintWindow (tools/hdpos-audit/settings_deep_capture.ps1, settings_children_capture.ps1, settings_dependencies.ps1, helper remote.cs.txt). Read-only: Apply / OK / Save / Delete were never clicked; every window was closed with Cancel / Close and a re-capture of Invoice and General afterwards showed zero differences.

Path: Set-Up > page 3 > Settings. Hub screenshot (27 tiles, 3 columns x 9 rows): see ../19_Settings/0168_System_Settings_Hub.jpg.

| # | Tile | Window title | Tabs | Controls | Screenshots | Child dialogs | Check / radio tested | Notes |
|---|---|---|---|---|---|---|---|---|
| 1 | Invoice | Invoice Settings | Page1, Page2, Page3, Customer Display Settings | 185 | 15 | 3 ([CHILD_DIALOGS.md](01_Invoice/CHILD_DIALOGS.md)) | 57 ([DEPENDENCIES.md](01_Invoice/DEPENDENCIES.md)) | [NOTES.md](01_Invoice/NOTES.md) |
| 2 | Printer | Printer Setting  |  | 30 | 2 | 1 ([CHILD_DIALOGS.md](02_Printer/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](02_Printer/DEPENDENCIES.md)) | [NOTES.md](02_Printer/NOTES.md) |
| 3 | Currency | Currency Setting |  | 45 | 2 | 1 ([CHILD_DIALOGS.md](03_Currency/CHILD_DIALOGS.md)) | 6 ([DEPENDENCIES.md](03_Currency/DEPENDENCIES.md)) | [NOTES.md](03_Currency/NOTES.md) |
| 4 | Technical | Technical Settings | Application, Database | 76 | 2 | 0 ([CHILD_DIALOGS.md](04_Technical/CHILD_DIALOGS.md)) | 15 ([DEPENDENCIES.md](04_Technical/DEPENDENCIES.md)) | [NOTES.md](04_Technical/NOTES.md) |
| 5 | General | General Settings | Application, Advance Functionalities, Item Definition, All Documents, Label, Stock Transfer, Customer Item, Employee | 251 | 25 | 2 ([CHILD_DIALOGS.md](05_General/CHILD_DIALOGS.md)) | 69 ([DEPENDENCIES.md](05_General/DEPENDENCIES.md)) | [NOTES.md](05_General/NOTES.md) |
| 6 | Date Settings | Date Format Setting |  | 12 | 3 | 0 ([CHILD_DIALOGS.md](06_Date_Settings/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](06_Date_Settings/DEPENDENCIES.md)) | [NOTES.md](06_Date_Settings/NOTES.md) |
| 7 | Backup | Backup Setting |  | 10 | 2 | 1 ([CHILD_DIALOGS.md](07_Backup/CHILD_DIALOGS.md)) | 1 ([DEPENDENCIES.md](07_Backup/DEPENDENCIES.md)) | [NOTES.md](07_Backup/NOTES.md) |
| 8 | Email | Email Setting Manager |  | 20 | 1 | 0 ([CHILD_DIALOGS.md](08_Email/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](08_Email/DEPENDENCIES.md)) | [NOTES.md](08_Email/NOTES.md) |
| 9 | Weighing Scale |  Weighing Scale Setting |  | 22 | 7 | 0 ([CHILD_DIALOGS.md](09_Weighing_Scale/CHILD_DIALOGS.md)) | 2 ([DEPENDENCIES.md](09_Weighing_Scale/DEPENDENCIES.md)) | [NOTES.md](09_Weighing_Scale/NOTES.md) |
| 10 | Code Format | Code Format |  | 34 | 5 | 2 ([CHILD_DIALOGS.md](10_Code_Format/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](10_Code_Format/DEPENDENCIES.md)) | [NOTES.md](10_Code_Format/NOTES.md) |
| 11 | FA Fields | Manage FA User Field |  | 21 | 3 | 2 ([CHILD_DIALOGS.md](11_FA_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](11_FA_Fields/DEPENDENCIES.md)) | [NOTES.md](11_FA_Fields/NOTES.md) |
| 12 | Item Fields | Manage Item User Field |  | 21 | 4 | 3 ([CHILD_DIALOGS.md](12_Item_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](12_Item_Fields/DEPENDENCIES.md)) | [NOTES.md](12_Item_Fields/NOTES.md) |
| 13 | Customer Fields | Manage Customer User Field |  | 21 | 3 | 2 ([CHILD_DIALOGS.md](13_Customer_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](13_Customer_Fields/DEPENDENCIES.md)) | [NOTES.md](13_Customer_Fields/NOTES.md) |
| 14 | Supplier Fields | Manage Supplier User Field |  | 21 | 3 | 2 ([CHILD_DIALOGS.md](14_Supplier_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](14_Supplier_Fields/DEPENDENCIES.md)) | [NOTES.md](14_Supplier_Fields/NOTES.md) |
| 15 | Customer Item Fields | Manage Customer Item User Field |  | 21 | 3 | 2 ([CHILD_DIALOGS.md](15_Customer_Item_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](15_Customer_Item_Fields/DEPENDENCIES.md)) | [NOTES.md](15_Customer_Item_Fields/NOTES.md) |
| 16 | Rearrange | Setup Button Reorder Manager |  | 335 | 1 | 0 ([CHILD_DIALOGS.md](16_Rearrange/CHILD_DIALOGS.md)) | 4 ([DEPENDENCIES.md](16_Rearrange/DEPENDENCIES.md)) | [NOTES.md](16_Rearrange/NOTES.md) |
| 17 | Cloud Settings | Synchronize data with online shop server |  | 19 | 2 | 1 ([CHILD_DIALOGS.md](17_Cloud_Settings/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](17_Cloud_Settings/DEPENDENCIES.md)) | [NOTES.md](17_Cloud_Settings/NOTES.md) |
| 18 | Pole Display | Pole Display Setting |  | 41 | 8 | 1 ([CHILD_DIALOGS.md](18_Pole_Display/CHILD_DIALOGS.md)) | 1 ([DEPENDENCIES.md](18_Pole_Display/DEPENDENCIES.md)) | [NOTES.md](18_Pole_Display/NOTES.md) |
| 19 | User Interface | User Interface Setting |  | 43 | 3 | 2 ([CHILD_DIALOGS.md](19_User_Interface/CHILD_DIALOGS.md)) | 2 ([DEPENDENCIES.md](19_User_Interface/DEPENDENCIES.md)) | [NOTES.md](19_User_Interface/NOTES.md) |
| 20 | Online Shop | Online Shop Settings | UI Setting, Payment Related, Delivery Setting | 128 | 14 | 8 ([CHILD_DIALOGS.md](20_Online_Shop/CHILD_DIALOGS.md)) | 6 ([DEPENDENCIES.md](20_Online_Shop/DEPENDENCIES.md)) | [NOTES.md](20_Online_Shop/NOTES.md) |
| 21 | FA Setting | Financial Account Settings |  | 18 | 2 | 1 ([CHILD_DIALOGS.md](21_FA_Setting/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](21_FA_Setting/DEPENDENCIES.md)) | [NOTES.md](21_FA_Setting/NOTES.md) |
| 22 | Category Tree | Category Tree Manager |  | 35 | 1 | 0 ([CHILD_DIALOGS.md](22_Category_Tree/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](22_Category_Tree/DEPENDENCIES.md)) | [NOTES.md](22_Category_Tree/NOTES.md) |
| 23 | SMS Settings | Send Sms Setting | Transactional Sms, Promotional Sms | 156 | 14 | 0 ([CHILD_DIALOGS.md](23_SMS_Settings/CHILD_DIALOGS.md)) | 4 ([DEPENDENCIES.md](23_SMS_Settings/DEPENDENCIES.md)) | [NOTES.md](23_SMS_Settings/NOTES.md) |
| 24 | Appointment Fields | Manage Appointment User Field |  | 21 | 3 | 2 ([CHILD_DIALOGS.md](24_Appointment_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](24_Appointment_Fields/DEPENDENCIES.md)) | [NOTES.md](24_Appointment_Fields/NOTES.md) |
| 25 | Additional Licenses | Additional Licenses |  | 10 | 1 | 0 ([CHILD_DIALOGS.md](25_Additional_Licenses/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](25_Additional_Licenses/DEPENDENCIES.md)) | [NOTES.md](25_Additional_Licenses/NOTES.md) |
| 26 | Employee Fields | Manage Employee User Field |  | 19 | 3 | 2 ([CHILD_DIALOGS.md](26_Employee_Fields/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](26_Employee_Fields/DEPENDENCIES.md)) | [NOTES.md](26_Employee_Fields/NOTES.md) |
| 27 | Time Token | Manage TimeToken User Field |  | 19 | 3 | 2 ([CHILD_DIALOGS.md](27_Time_Token/CHILD_DIALOGS.md)) | 0 ([DEPENDENCIES.md](27_Time_Token/DEPENDENCIES.md)) | [NOTES.md](27_Time_Token/NOTES.md) |

## Extra captures (controls disabled until a check box is ticked)
- `01_Invoice/child_Invoice_CustomerDisplay_ChangeFont.png` : standard Windows Font dialog (437 x 348).
- `05_General/child_General_ManageTranslations.png` : Manage Translations (946 x 559): two panes, Translation Words and Phrases / Controls Specific Translations, each with Search, Close at the bottom.
- `20_Online_Shop/child_OnlineShop_DeliveryPincode.png` : Delivery Pincode Manager (792 x 512), Applicable Business Location list, Delivery Area grid, Cancel.

## Gaps / not covered
- Child dialogs of child dialogs (Select Tax Definition rows, Report Navigator rows, Banner Settings sub-forms) were opened one level only. Export / Import tiles (file dialogs), Add Suggested Item User Fields, sync buttons, Factory Reset / Reset to Factory Defaults, Copy, Backup / Restore, Apply were deliberately not clicked.
- The Rearrange window is wider than its 900 px frame (right panel and 4th column clipped); the horizontal scroll state was not captured.
- Grids hold no rows on this store (Total Records : 0) except where a screenshot shows rows; Edit / View with no row selected give a No Selection box (captured).
- Tab-key order, tooltips, fonts / colours (read them from the PNGs) and the result of Apply were not exercised.
- Computer Id in Additional Licenses and the store data in some forms belong to this installation. Do not copy it into SmartPOS.
