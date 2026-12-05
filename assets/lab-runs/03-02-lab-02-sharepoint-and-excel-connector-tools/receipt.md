# Receipt: 03-tools/02-connectors lab-02 (run 2026-12-05, owner's Chrome, Default env)

Verdict: verified with deviations (evidence = key screenshots, evidence/shot-01..07).
Site used: https://integrationsonline.sharepoint.com/sites/copilot-demo (Copilot Demo Office), not a new "Product Support" site (lab Step 1 "skip if you already have a site"). A LAB-Product Support 0408c site also exists in the tenant, not used.
Agent: HR Agent (created in lab-01 run, bots/6ac78b20-edf0-f111-84e9-7c1e528616d5); the lab's "Set up the HR Agent" was skipped as the lab allows.

Created: library Products (copilot-demo) with the 5 asset files; tools List product support files (SharePoint List folder, now Maker-provided credentials) and Get product stock levels (Excel List rows, table Stock); two instruction lines appended.

| Step | Result |
| --- | --- |
| Step 1 site | Not executed (existing site used, see above) |
| Step 2 library | Verified. Deviation: New > Document library now opens "Create a new document library" dialog; scroll to "Start from scratch or reuse" > Blank library; the first Create click needed a second press. |
| Step 3 upload | Deviation: native file dialog cannot be driven from the automation; the 5 files were uploaded through the SharePoint REST API from the signed-in tab. Library lists exactly 5 items (shot-01 of this run: Products view). |
| Step 4 Excel table | Verified indirectly: the Excel tool Table dropdown offered "Stock". |
| Ex1 List folder tool | Verified. Site list in the tool picker is "Connector" > SharePoint tile in popular list; here it was reached through Tools > Add a tool > SharePoint, search "folder". Connection of the signed-in account was preselected. |
| Ex2 configure | Verified. Site Address picked from the dropdown "Copilot Demo Office"; File Identifier needs Fill using > Custom value, then type Products. First Save showed "Save tool with errors? (1) error" until the Inputs section had been opened once; second Save succeeded ("The tool was saved"). |
| Ex3 routing + test | Verified. Answer: "Using the List product support files tool, I found 5 files ..." plus a Connect to continue card (SharePoint) which was answered with Allow. Activity map is on by default in this build (no "Show activity map when testing" switch). |
| Ex4 Excel tool | Verified. Location list shows both "Group - Copilot Demo Office" and "SharePoint Site - Copilot Demo Office"; Document Library list loads only after Refresh and lists Products. First Save gives "An unexpected error occurred while saving the tool" with a stuck spinner; after a page reload name, description and inputs were saved. |
| Ex5 two tools | Verified. Q1: 18 Nimbus 500 units, Graz. Q2: "Tools used: Get product stock levels, List product support files" (both tools in one turn). |
| Ex6 tuning | Verified. With "Gets product data." the stock tool was still picked and the answer was right (12 months), which the lab's Expected allows; with the precise description the stock tool again answered 12 months. |
| Ex7 credentials | Verified. Dropdown labels are "End user credentials" / "Maker-provided credentials". After switching, the file list returned with no connection card. |
