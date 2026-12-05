# Deck Audit: 02-cs-basics

Deck: `E:\Onedrive\OneDrive - Integrations IT Solutions\Classes\dreso\02-cs-basics.pptx` (29 slides, read only). Module: [demos/02-cs-basics](../../demos/02-standard-agents/readme.md), [labs/02-cs-basics](../../labs/02-standard-agents/readme.md), Schedule in [demos/readme.md](../../demos/readme.md#schedule).

Owner's rules (2026-12-05): "we present the theory not our labs ... Titles should be about the technical terms not marketing. Content should be presented general and not related to our labs. You can present the lab on one lab slide each. Otherwise you don't mention labs". Also: "timeing is no correct".

## 1. Slides tied to labs or demos

17 of 29 slides. Not tied: 1, 2, 3, 4, 6, 10, 14, 18, 21, 25, 26, 28.

| Slide | Title | Finding (exact words) | Proposed fix |
|-------|-------|-----------------------|--------------|
| 5 | Overview | Subtitle "Six topics, four agents rebuilt in the demos"; bullets "Create CS-Employee Onboarding Assistant and ground it in two SharePoint sites", "Build CS-HR Buddy topics", "Turn a travel claim into values", "Collect a canteen demand on one Adaptive Card", "Publish CS-HR Buddy"; notes "every demo rebuilds one agent of the class environment with the CS- prefix" | Delete; slide 3 already lists the topics |
| 7 | Parts of an agent | Subtitle "The HR Agent built in labs 01 to 03"; notes "This diagram shows the HR Agent the labs build", "The HR Agent's instructions keep it on HR policies"; diagram `01-01-agent-parts.svg` says "Each part is tagged with the lab that adds it", topics "Collect user's role, Register a new candidate", "Microsoft Careers site" | Keep the concept; redraw the diagram with generic parts (environment, instructions, model, knowledge, topics, orchestration, channel), no lab tags; subtitle and notes generic |
| 8 | Creating a Standard agent | Subtitle "Create blank agent for CS-Employee Onboarding Assistant"; bullet "the demo keeps the defaults"; notes "Name your agent dialog from the live run of CS-Employee Onboarding Assistant", "the CS- prefix marks the agent as part of the class environment" | Generic: three ways to start, what a blank agent needs, agent settings, environment choice; neutral screenshot of the dialog |
| 9 | Instructions, model and answer settings | Body "keep CS-Employee Onboarding Assistant on onboarding questions"; notes "This diagram is the whole demo", "capital of Australia question gets Canberra and a limerick", "The rebuild uses GPT Chat Latest", "The demo keeps web search off" | Generic: structured instruction sections, model picker and retirement, generative vs classic orchestration, answer settings |
| 11 | Knowledge source types | Notes "The demo adds HR Documents and Sightseeing, each with its own description" | Delete that sentence |
| 12 | Answers with citations | Subtitle "The sightseeing question answered from SharePoint"; bullets "The Sightseeing source and one instruction section steer it to the Sightseeing site", "Five suggestions"; notes "Bellevue Wiese, a Heuriger evening in Grinzing", "Vienna Sightseeing.docx", "in the first demo now cites Employee Onboarding.docx" | Rewrite as generic "Citations, references and the activity map" (query rewriting, one search per source, read the citation) |
| 13 | Grounded and ungrounded answers | Notes "In the demo the capital of Australia question got Canberra and a limerick", "bringing a dog to the office ... cited Employee Onboarding.docx" | Keep the setting and the Fallback behavior; replace the demo examples with generic ones |
| 15 | Topics and generative answers | Notes "The diagram follows two prompts from the labs", "The role feedback prompt lands in the Collect user's role topic", "The hiring question draws on HR Documents and the Microsoft Careers site"; diagram `03-01-topics-or-knowledge.svg` says "Two prompts from the labs" | Redraw the diagram with generic prompts; notes generic |
| 16 | Sharing state between topics | Subtitle "CS-HR Buddy identifies an employee once"; body "Collect Employee Data sets Global.EmployeeIdentified, so the rewards topic detours"; notes "CS-HR Buddy keeps its behavior in two topics", "a free dinner or a visit to theatre" | Rewrite as generic variable scopes (topic, global, system) with a neutral redirect example |
| 17 | The rewards detour in the test chat | Whole slide is a demo run: "The first reward request runs the employee questions", notes "live test of CS-HR Buddy", "the department Marketing and the cost center 4711" | Delete; the demo shows it live |
| 19 | Power Fx in a topic | Subtitle "Three formulas turn the expense card into a claim ready to save"; bullet "gives every claim its own claimID"; notes "CS-Travel Expense Refund collects a claim on a six-field Adaptive Card" | Generic: where formulas run, scope prefixes, GUID, Text, date functions |
| 20 | The claim recap | Whole slide is a demo run: "The values an agent flow receives next", "A second test run gets a different claimID"; notes "live test of CS-Travel Expense Refund", "the cloned agent passed the raw dates to its flow" | Delete, or rewrite as generic "Data types and ISO 8601 dates" |
| 22 | Canteen demand on one card | Subtitle "CS-Food Stock Buddy collects nine dishes in one submit"; body "the canteen manager types a number per dish"; notes "The running example is the canteen", "from Wiener Schnitzel to Green Curry" | Rewrite as generic "Adaptive Card or Question node"; keep the schema 1.6 vs Teams 1.5 note |
| 23 | From card inputs to variables | Body "Global.orderDemand keeps all nine numbers for the order calculation"; code `qty.WienerSchnitzel`, `qty.PizzaNapoli`, `qty.GreenCurry`; notes "the order topic of the next module can read it" | Keep the three-part contract (input id, binding, type); neutral field names in the excerpt |
| 24 | Submitting the demand | Whole slide is a demo run: "40 schnitzel, 30 pizza and 25 curry in one submit"; notes "live test of CS-Food Stock Buddy" | Delete; the demo shows it live |
| 27 | CS-HR Buddy in Teams | Demo agent in the title; notes "live Teams chat with CS-HR Buddy after the change of the last exercise", "The demo appends Ask me to collect your employee reward next." | Delete; move the generic facts (session reset, Force newest version, six suggested actions) into slide 28 |
| 29 | Takeaways | Notes "The photo shows where CS-HR Buddy's conversation ends", "kept the onboarding assistant on onboarding questions", "HR Documents and Sightseeing", "the canteen's demand for nine dishes", "the canteen order prompt and the expense claims table in Dataverse" | Keep the five bullets (already generic); rewrite the notes generic; neutral photo |

## 2. Marketing or story-line titles

15 slides (title or subtitle).

| Slide | Title | Finding | Proposed fix |
|-------|-------|---------|--------------|
| 2 | Copilot Studio Basics | Subtitle "A working, grounded agent in Teams, built without code" is a tagline | "Standard agents: instructions, knowledge, topics, Power Fx, Adaptive Cards, publishing" |
| 4 | Copilot Studio Basics | Same tagline subtitle | Same as slide 2 |
| 5 | Overview | Bare noun; subtitle "Six topics, four agents rebuilt in the demos" | Delete (see check 1) |
| 7 | Parts of an agent | Subtitle "The HR Agent built in labs 01 to 03" | "Environment, instructions, knowledge, topics, orchestration" |
| 8 | Creating a Standard agent | Subtitle "Create blank agent for CS-Employee Onboarding Assistant" | "Describe, Create blank agent or template" |
| 9 | Instructions, model and answer settings | Subtitle "The same off-topic question before and after" | "Structured instructions, model, orchestration, answer settings" |
| 12 | Answers with citations | Subtitle "The sightseeing question answered from SharePoint" | "Citations, references and the activity map" |
| 16 | Sharing state between topics | Story subtitle "CS-HR Buddy identifies an employee once" | "Variable scopes: topic, global and system variables" |
| 17 | The rewards detour in the test chat | Story title | Delete, or "Redirect and Condition nodes" |
| 19 | Power Fx in a topic | Subtitle "Three formulas turn the expense card into a claim ready to save" | "Formula locations, scope prefixes, GUID and date functions" |
| 20 | The claim recap | Story title; subtitle "The values an agent flow receives next" | Delete, or "Data types and ISO 8601 dates" |
| 22 | Canteen demand on one card | Story title and subtitle | "Adaptive Card or Question node" |
| 24 | Submitting the demand | Story title; subtitle "40 schnitzel, 30 pizza and 25 curry in one submit" | Delete, or "Card submit: defaults, validation, output filter" |
| 27 | CS-HR Buddy in Teams | Demo agent as title; subtitle "The republished message after start over" | Delete, or "Published agent in Teams: sessions and republish" |
| 29 | Takeaways | Bare noun; subtitle "What the tools module builds on" | "Key concepts: instructions, grounding, topics, publishing" |

## 3. Lab slides

0 lab slides; the module has 5 labs, so 5 are missing. 2 other slides mention labs.

| Slide | Title | Finding | Proposed fix |
|-------|-------|---------|--------------|
| - | Lab: Create Your First Copilot Studio Agent | No lab slide (20 min) | Add one lab slide after topic 01 |
| - | Lab: Ground the HR Agent with SharePoint Knowledge | No lab slide (10 min) | Add one lab slide after topic 02 |
| - | Lab: Define Topics, Entities, and Variables | No lab slide (30 min) | Add one lab slide after topic 03 |
| - | Lab: Collect Input with Adaptive Cards | No lab slide (10 min) | Add one lab slide after topic 05 |
| - | Lab: Publish the HR Agent to Teams and Microsoft 365 Copilot | No lab slide (30 min) | Add one lab slide after topic 06 |
| 7 | Parts of an agent | Subtitle "The HR Agent built in labs 01 to 03"; notes "the HR Agent the labs build"; diagram "tagged with the lab that adds it" | Remove every lab reference (see check 1) |
| 15 | Topics and generative answers | Notes and diagram "two prompts from the labs" | Remove the lab reference (see check 1) |

Topic 04 Power Fx has no lab, so it gets no lab slide.

## 4. Topics

All 6 current topics are in the deck, in order, with their current titles (agenda slide 3 and dividers 6, 10, 14, 18, 21, 25 match the topic H1s). No extra topic. Content slides per topic: 01: 3 (7-9), 02: 3 (11-13), 03: 3 (15-17), 04: 2 (19-20), 05: 3 (22-24), 06: 3 (26-28); frame slides 1-5 and 29.

| Slide | Title | Finding | Proposed fix |
|-------|-------|---------|--------------|
| 2 | Copilot Studio Basics | "MODULE 3"; the module is Module 2 | "MODULE 2" |
| 2, 3, 6, 10, 14, 18, 21, 25 | Title, agenda, dividers | Footer "Automate Business Processes with Copilot Studio and Copilot Cowork" is the old class title | "Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio" |
| 4 | Copilot Studio Basics | Notes "Everything here carries over to GitHub Copilot agents"; the module readme says Microsoft Copilot harness agents | "Microsoft Copilot harness agents" |
| 20 | The claim recap | Notes "module 04 maps these values to the inputs of an agent flow"; agent flows are in Module 3 (03-cs-tools) | Remove with the slide, or "Module 3" |
| 6-9 | 01 Standard Agents | Readme sections "Three harnesses, one Copilot Studio" and "Testing while you build" have no slide; the agenda line promises "the test panel" | Add "Standard and Microsoft Copilot harness agents"; add test panel and activity map to slide 9 or a new slide |
| 10-13 | 02 Knowledge Sources & Suggested Prompts | "Suggested prompts" is in the topic title but has no slide; "Public websites, web search, and Bing Custom Search" has no slide | Add "Suggested prompts" and "Web search and Bing Custom Search" |
| 14-17 | 03 Topics, Entities & Variables | "Entities and slot filling", "The nodes you build with" and system vs custom topics only appear in notes | Add "Entities and slot filling" (prebuilt, closed list, regex) |
| 18-20 | 04 Power Fx | "Literals and data types", "Records, tables, and JSON" have no slide | Fold into the rewritten slide 20 |
| 21-24 | 05 Adaptive Cards | "Dynamic cards with Power Fx" (formula cards, which the lab uses) and "Card behavior in a conversation" have no slide | Add "Formula cards" |
| 25-28 | 06 Publishing | "SharePoint", "The demo website and a custom website" and "Agents for Microsoft Copilot" (which the publishing lab builds) have no slide | Add "Channels: SharePoint and custom website" and "Agents for Microsoft Copilot" |
| 7, 11, 19, 20, 26, 29 | Dataverse ("dataverse should be max 1-2 slides") | 0 slides are about Dataverse; 6 slides mention it: bullets of 7 ("its Dataverse database and solutions", "websites, SharePoint, files or Dataverse") and 11 ("SharePoint and Dataverse answer within the signed-in user's permissions"), notes of 19 ("a Dataverse text column", "a Dataverse Date and time column"), 20 ("saves the claim to a Dataverse table"), 26 ("SharePoint and Dataverse knowledge") and 29 ("the expense claims table in Dataverse"). None beyond two | None needed; the notes of 19, 20 and 29 go with their rewrite or deletion |

## 5. Timing

Schedule rows of the module (Day 1): 09:25 to 10:10 (45m, topics 01-02, "4 demos"), 10:10 to 10:30 lab 01 (20m), 10:45 to 10:55 lab 02 (10m), 10:55 to 12:15 (80m, topics 03-06, "8 demos"), 13:15 to 13:45 topics lab (30m), 13:45 to 14:15 publishing lab (30m). Scheduled: 125m theory and demos, 90m labs, 215m in total.

Measured from the repo: topic readmes 21, 18, 24, 14, 15, 17 min (109 min, `class-time-budget.py`, 80 words per minute); presenter budgets of the 6 main CS- demos 5, 5, 5, 5, 6, 4 (30 min), of the 6 optional Help Desk demos 4, 4, 5, 5, 5, 4 (27 min); labs 20, 10, 30, 10, 30 (100 min, labs readme).

| Slide | Title | Finding | Proposed fix |
|-------|-------|---------|--------------|
| 1-13 | 09:25 to 10:10, 45m | Topics 01-02 need 39 min of theory plus 10 min main demos (49), or 57 with all 4 demos; the deck adds 5 frame slides on top | Either 55m for this slot, or count only the 2 main demos and cut theory to fit |
| 14-29 | 10:55 to 12:15, 80m | Topics 03-06 need 70 min of theory plus 20 min main demos (90), or 109 with all 8 demos | Either 90m, or count only the 4 main demos and cut theory to fit |
| - | Demo count | The Schedule counts 12 demos ("4 demos", "8 demos"), but each topic has 1 main and 1 optional demo; the module readme's Hands-On Demos table lists the 6 optional Help Desk demos, the topic readmes and the deck use the 6 CS- demos | Count 6 demos (the main ones) and make the module readme's demo table list the same 6 |
| - | Demo guide length | Every demo guide says "Duration: about 40 minutes" (food demand card 50), while presenter budgets are 4 to 6 min | State which figure the Schedule uses; 6 demos at 40 min do not fit 125m |
| - | Lab: Collect Input with Adaptive Cards | The 10 min lab is not in the Schedule; labs total 100 min, Schedule has 90 | Add a 10m row after the topics lab |
| - | 13:15 Topics lab | Topic 03 theory ends before 11:30; its lab starts at 13:15, after Power Fx, Adaptive Cards and Publishing | Put the topics lab directly after topic 03, or accept the gap |
| - | 13:45 Publishing lab | The lab builds an agent for Microsoft 365 Copilot Chat with an Excel tool; the deck has no slide on agents for Microsoft Copilot, and tools are taught in Module 3 from 14:30 | Add the "Agents for Microsoft Copilot" slide; note that the Excel tool is taught later |
| - | Module total | Measured 139 min theory and main demos plus 100 min labs (239) against 215 scheduled; 266 with all 12 demos | Re-time the module rows from the measured figures |

## Plan for this module's deck

1. Frame: slide 2 to "MODULE 2"; class footer to "Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio" on slides 2, 3 and every divider; technical subtitle on slides 2 and 4; "Microsoft Copilot harness agents" in the slide 4 notes.
2. Delete the demo-run slides 5, 17, 20, 24 and 27 (the demos run live); move the generic Teams facts of slide 27 into slide 28.
3. Rewrite slides 7, 8, 9, 12, 16, 19, 22 and 23 with technical titles and generic examples; strip demo and lab names from the notes of 11, 13, 15 and 29; redraw `01-01-agent-parts.svg` and `03-01-topics-or-knowledge.svg` without lab tags and lab prompts.
4. Add the missing theory slides: harnesses (01), suggested prompts and web search (02), entities and slot filling (03), formula cards (05), SharePoint and custom website channels plus agents for Microsoft Copilot (06).
5. Add 5 lab slides, one per lab, each after its topic: 01, 02, 03, 05, 06.
6. Result: about 3 to 4 theory slides per topic plus one lab slide where a lab exists, about 30 slides.
7. Dataverse: no slide is about Dataverse (check 4), within the 1 to 2 slide limit.
8. Timing: the Schedule rows are re-timed from the figures in check 5 (6 demos, the Adaptive Cards lab added); the slide changes go into `demos/02-cs-basics/pptx-delta-index.md` for the deck run through `/class-authoring-plugin:create-repo-pptx`.
