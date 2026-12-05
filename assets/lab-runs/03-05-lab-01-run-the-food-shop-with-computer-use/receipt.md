# Receipt: 03-tools/05-computer-use lab-01 (run 2026-12-05, owner's Chrome, Default env, hosted browser)

Verdict: verified with deviations (all 8 exercises executed; evidence = key screenshots shot-01..07, not one per step).

Created: agent CS-Food Shop Assistant (bots/94909789-f1f0-f111-84e9-7c1e528616d5) with tools CS-Read food stock, CS-Update food stock, CS-Place food order; one order submitted (mara.huber@example.com, simulated by the shop, no mail sent). Shared catalog now: Hand pulled Noodles 20, Pad Kra Pao 12, Wiener Schnitzel 13, Falafel Plate 20, Pizza Tartufo 25 (was 9, 9, 12, 4 -> 20 -> 25, 13).

| Step | Result |
| --- | --- |
| Ex1 agent + instructions | Verified. Deviation: Home has no "Other ways to build"; /bots/new opens the same name dialog. Tools section empty. |
| Ex2 read stock | Verified. Output JSON had price strings "12.00 €" and inStock 9, 9, 12, 4, 13 for Falafel Plate, Hand pulled Noodles, Pad Kra Pao, Pizza Tartufo, Wiener Schnitzel, as the Expected line says. Deviations: (1) text pasted into the "New computer use" dialog was NOT carried to the Instructions card, paste it again on the tool page; (2) Model list offers only "GPT-6 Sol" (no Claude Sonnet 4.5); Machine Hosted browser with green check as written; header already read the new name after Save. Run took about 2 minutes (setup of the machine about 1 minute). |
| Ex3 fence | Verified. Allow list shows the domain as Website plus Microsoft Edge as Desktop app; rerun returned the same array. |
| Ex4 update | Verified. Pizza Tartufo: 20 and catalog API shows 20. Inputs are created by "Add input" dialog (Name, Description, Done); the Test dialog lists inputs alphabetically (NewStock before DishName). |
| Ex5 order | Verified. Checkout form is prefilled with another person's values; the run replaced name and email; result "Your order was submitted", order number GUID. |
| Ex6 three messages | Verified. Q1 named Falafel Plate 9 and Hand pulled Noodles 9; Q2 "Pizza Tartufo: 25"; Q3 order number e806d961-39fb-4a43-b7c3-895bd3d3b1e5. New-session icon is the first icon in the test pane header. |
| Ex7 restock | Verified. One read plus two updates; reply lists Falafel Plate 9 -> 20 and Hand pulled Noodles 9 -> 20; catalog API shows 20, 20. About 6 minutes. |
| Ex8 map view | Verified with deviation: View menu offers "Transcript + map view" and "Map view"; the node details (Session replay, Activity, Summary with Model, Machine details, Number of actions) appear inline per ExecuteCUA node, not as a separate node click. Read node: 9 actions (45 credits); one update node showed 15 actions (75 credits). Model shown is gpt-6-sol. |

Credits: not shown in the portal during the run; computed from Number of actions x 5 for the nodes read in Ex8 only. Seven test runs plus the restock chain were executed.
