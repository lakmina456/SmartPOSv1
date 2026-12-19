# cbatch_22 visual findings

Investigation only. Every page image for D458 through D460 was opened (full page JPG). Live original and SmartPOS were not opened.

## D458 How to install HDReports Website
- pages looked: 12/12
- contacts: 3
- topics: HDREPORTS, INSTALL, IIS, REPORTS
- OUT_OF_APP_SCOPE website installer. HDReports runs reports from anywhere on the internet including a smartphone. Customized reports can also be run. Works with client-server or cloud-based applications.
- https://www.hyperdrivesolutions.com/hdpos-smart-billing-software/reports-app/ . Download Now. HDReports CS. Reach out to your Business data from anywhere using your smartphone.
- Enable and configure IIS. If a client-server application is already installed, skip this because IIS would already be set up.
- Control Panel, Programs, Turn Windows features on or off. Internet Information Service, Web Management Tools, IIS Management Compatibility, check IIS Metabase and IIS 6 configuration compatibility.
- Collapse Web Management Tools. World Wide Web Services, Application Development Features. Check ASP.NET (windows 7) or ASP.NET 4.6 (Windows 10). Screenshot highlights ASP.NET 4.6. OK.
- Start, cmd. Right click cmd.exe or Command Prompt, Run as Administrator. Yes. cd/ and Enter. cd <space> <full path of downloads folder>. Example cd users\administrator\downloads. Enter filename HDReports-CS-Setup.msi.
- Sample Administrator Command Prompt: `c:\>cd\` then `c:\>cd Users\Mani\Downloads` then `HDReports-CS-Setup.msi`.
- Welcome to the HDReports for HD Server Setup Wizard. Next. Select Installation Address: Site Default Web Site, Virtual directory HDReports, Application Pool DefaultAppPool. Disk Cost. Next. Confirm Installation. Next. Please wait. Installation Complete: `HDReports for HD Server has been successfully installed.` Close.
- Installation directory `C:\inetpub\wwwroot\HDReports\`. Open bin. Open ServerName.Dat in notepad. Enter the servername, example `http://localhost:8080/HDPOSServer/`. Save.
- Browser `http://localhost/HDReports`. Registration. Your Computer Id sample KEVEBZ6M1. Fields Your Name, Business Name, Business Type, City, Country, Email, Phone Number, Referred by, How did you hear about us, Referred by phone. Register / I already have a key. Sample filled John, Hyper Drive Super Market, Super Market, HAWALLY, Kuwait.
- Licence page: `Your registration key was emailed to` the registered email. Enter The Licence Key. Submit. The screenshot contains a sample key; the caption fields are Enter The Licence Key and Submit.
- HDReports.CS Login. UserName, Password. `You have 10 days available in your trial period.` Login.
- unread: none

## D459 How to install Hindi Indic Input Tool in Windows 7 and Windows XP
- pages looked: 6/6
- contacts: 2
- topics: INDIC, LANGUAGE, WINDOWS
- OUT_OF_APP_SCOPE Windows language setup. Used so Indic text can be typed.
- Windows 7: download from http://bhashaindia.com/Downloads/Pages/newpage.aspx . Download link. Run the downloaded file.
- Microsoft Indic Language Input Tool (ILIT): open the application, change language on the language bar. Menu: EN English (United States), HI Hindi (India), TA Tamil (India), TE Telugu (India), BN Bengali (India), KD Kannada (India), MY Malayalam (India), Show the Language bar.
- Typing in English is transliterated after a space, comma or other word-breaking character. Setting is per application.
- If the language bar is missing: Start, Control Panel, Change keyboards or other input methods under Clock, Language and Region. Keyboards and Languages, Change Keyboards. Language Bar tab, Floating on Desktop. OK. Checks shown: Show the Language bar as transparent when inactive, Show additional Language bar icons in the taskbar, Show text labels on the Language bar.
- Windows XP: same download. Start, Control Panel, Regional and Language Options. Languages tab, Details. Check Install files for complex script and right-to-left languages (including Thai). Also shown: Install files for East Asian languages.
- Advanced tab: check Extend support of advanced text services to all programs. System Configuration Turn off advanced text services is shown unchecked, with the note that it is not recommended for East Asian users because this closes the language bar.
- XP language menu: HI Hindi, BN Bengali (India), TA Tamil, TE Telugu, KA Kannada, MY Malayalam (India), EN English (United States), Show the Language bar.
- XP language bar: Languages tab Details, Preferences Language Bar, check Show the Language bar on the desktop. Language Bar Settings also shows Show the Language bar as transparent when inactive, Show additional Language bar icons in the taskbar, Show text labels on the Language bar.
- unread: none

## D460 How to install Microsoft SQL Server and convert SQLite database into SQL Server
- pages looked: 8/8
- contacts: 2
- topics: DATABASE, SQL_SERVER, TECHNICAL_SETTINGS, SQLITE
- HDPOS smart supports SQLite and Microsoft SQL Server. SQLite is light and compact for a smaller database. As the database grows, performance degrades. The tutorial recommends SQL Server.
- Step 1 Install Microsoft SQL Server from HDPOS smart. Download https://www.microsoft.com/en-in/download/details.aspx?id=30438 . Microsoft SQL Server 2008 R2 SP2 - Express Edition. Download.
- 64 bit: SQLEXPR_x64_ENU.exe (122.4MB). 32 bit: SQLEXPR32_x86_ENU.exe (97.4 MB).
- After download, run HDPOS smart, Set-Up, 4th page Settings, Technical Settings. Technical Settings, Database tab, Install Sql Server.
- Technical Settings Database tab also shows Database Log: Keep Database Log, Keep Database Log For 30 days. Database Delete Action Log: Keep Delete Action Log, Keep Delete Action Log For 30 days. SQL Server Settings: CleanUp Logs, Reduce Database Size, Database File Folder, Apply Database Folder Change, Temporary Folder to use for Backup. Convert Database To SQL. Apply / Cancel.
- Note: if SQL Server is already installed, the Install Sql Server option is not shown.
- Sql Server Installer, Sql Installer Location sample `C:\Users\HyperDrive\Downloads\SQLEXPR_x64_ENU.exe`. Install / Cancel.
- Open File - Security Warning, Run. Extracting Files. SQL Server 2008 R2 Setup, Setup Support Files, In Progress. Installation Progress. Success: `SQL Server is installed succesfully.` OK. The PDF spells succesfully.
- Step 2 Convert SQLite database into SQL Server database. Convert Database To SQL. Convert to SQL Database with default credentials. SQL Server Name sample `localhost`, Database Name HDPOSsmart, Temporary file path sample `C:\ProgramData\HDPOSsmart.SA\Debug\Temp_2017-10-05 17-25-16-071.HDData`, SQL User Name sa, SQL Password masked, Use Windows Authentication unchecked. OK / Cancel.
- Note I: if SQL Server was installed with an instance name other than MSSQLServer, SQL Server name is `localhost\[InstanceName]`.
- Note II: use Windows Authentication if the sa password was changed or is not remembered.
- Sync Data File: `Generating sync data file, please wait... (100)`. Restart: `Application will restart now.` OK. Converted database then uses SQL Server.
- unread: none
