# Deck audit: 06-cowork

Decks: `Classes\dreso\07-cowork.pptx` (41 slides) and `Classes\dreso\08-autopilot.pptx` (45 slides) on OneDrive, read only. Module in the repo: [demos/06-cowork](../../demos/06-cowork/readme.md) (7 topics, 9 demos), [labs/06-cowork](../../labs/06-cowork/readme.md) (4 labs), Schedule in [demos/readme.md](../../demos/readme.md#schedule). Rules applied (owner, 2026-12-05): theory not labs, technical titles, general content, one lab slide per lab, timing must fit.

Deck structure 07-cowork: 1 trainer intro, 2 module title, 3 agenda, 4 module intro, 5 overview, dividers 6, 14, 20, 24, 27, 34 (topics 01 to 06), 41 takeaways. Deck structure 08-autopilot: 1 trainer intro, 2 module title, 3 agenda, 4 module intro, 5 overview, dividers 6, 11, 17, 21, 25, 29, 33, 36, 39, 42 (topics 01 to 10), 45 takeaways. Diagrams checked as images: 07 slides 9, 23, 25, 26, 32, 33, 36, 40; 08 slides 9, 12, 20, 23. Dataverse: 0 slides in both decks.

## 1. Slides tied to our labs, demos or sample data

### 07-cowork.pptx

| Slide | Title | Finding (exact words) | Proposed fix |
|---|---|---|---|
| 4 | Microsoft 365 Copilot Cowork | Notes: "Most demos share one scenario: you are the Regional Manager for Northern Europe at Aurora Outdoor, a Nordic outdoor-gear retailer, closing out Q3." | Delete the sentence |
| 5 | Overview | Notes: "Its two demos build a Q3 business review deck and book a meeting from live calendar data." | Delete the sentence |
| 9 | A typical Cowork interaction | Subtitle "The Q3 review deck from brief to approved send"; body "the Q3 review demo walks them from brief to approved send"; notes "Elena Varga", "q2-review.pptx, q3-sales-by-region.xlsx and q3-regional-notes.docx", "the fleece returns", "the six open roles", "In the demo the mail goes to your own address" | Keep the diagram (it is generic); rewrite subtitle, body and notes as the five-step loop Describe, Watch, Steer, Approve, Review |
| 12 | Choosing a model and reasoning effort | Notes: "in the class tenant on 22 October 2026 it offered ..."; "Each Hands-On Demo states the effort it needs, and none of them needs High or Max." | Name the model families without the class tenant; delete the demo sentence |
| 15 | Built-in skills and the Workspace panel | Notes: "In the market-brief demo, Deep Research and Web Search appear while Cowork researches, and Word joins them when it writes the brief." | Delete the sentence |
| 18 | The built-in skills | Notes: "as the market-brief demo shows" | Delete the clause |
| 19 | Producing a market brief | Whole slide is the demo: body "Deep Research surveys the European outdoor market", "internal-positioning.docx", "AW26 Market Brief - Aurora Outdoor"; notes "This slide shows the topic's demo", "Aurora Outdoor's AW26 brand planning", "In the class run the top pick was ..." | Replace with a generic Deep Research slide (background task, cited sources, Word and PDF output) |
| 22 | The SKILL.md frontmatter | Notes: "The diagram shows the weekly-report skill from the topic readme." | "an example skill" |
| 23 | Running and tuning a skill | Body "Done when it fires without being named and saves Aurora Trail Capsule AW26.pptx"; notes "the product-pitch demo", "aw26-market-brief.docx", "The shift, The gap and Why Aurora", "the AW26 trail-running capsule", "in the class run" | Generic loop: run by name, find trigger misses, Edit file? approval, Skill Report |
| 25 | What a project holds | Diagram: project "Q3 Close" with "Q3 review deck" and "Q3 close summary" | Neutral project name in the diagram |
| 26 | Project instructions take precedence | Diagram: target box "Q3 Close" | Neutral project name |
| 28 | Good candidates for automation | Body "When you are @mentioned in the Aurora Outdoor Operations channel"; notes "The topic's demo builds exactly this" | "a Teams channel"; delete the demo sentence |
| 31 | How approvals work in a run | Notes: "in the topic's demo the Word report and the saved email needed no approval" | Delete the clause |
| 32 | Approvals in automated tasks | Subtitle "The weekly status report runs every Friday; the send waits for you"; body "a Hi Elena email in your Drafts folder"; screenshot "Weekly Regional Status Report - Northern Europe", "Elena Varga (VP Sales EMEA)"; notes "from the topic's demo", "because Elena Varga has no mailbox there", "After the demo, pause the task" | Move the card fields (recurrence, Run in, Description, Run once now) into slide 30 and delete this slide |
| 33 | The approval model | Notes: "the card from the Work IQ scheduling demo", "the review deck sent to your own address showed Medium", "The follow-up package demo of this topic relies on that" | Describe card and risk levels without demos |
| 36 | Where plugins fit | Subtitle "The dietitian plugin's skills beside the built-in Word skill"; body "Upload the dietitian package", "clinical-nutrition and dietary-communication", "Client Nutrition Packet - NUT-2041"; screenshot of that packet; notes "This demo steps out of the Aurora Outdoor scenario" | Generic: plugin skills load beside built-in skills, the `plugin (skill)` entry under Plugins, sharing scopes |
| 37 | Reviewing plugin output | Subtitle "The plugin drafts; the dietitian decides"; body "A registered dietitian reviews and approves every packet"; notes "This slide stays with the dietitian demo" | Generic: a domain plugin drafts, a qualified person approves; draft-only disclaimer |
| 38 | Import a Claude plugin | Notes: "Exercise 7 of the lab runs the import step by step." | Delete the sentence |
| 40 | Your Cowork folder in OneDrive | Diagram "dietitian.zip"; notes "for the dietitian plugin the latest release of the community repository" | "my-plugin.zip"; delete the clause |
| 41 | Takeaways | Notes: "most of them on the Aurora Outdoor Q3 close", "as in the Q3 review deck", "A custom SKILL.md like product-pitch", "Plugins such as dietitian" | Delete the sample names |

Count: 20 slides.

### 08-autopilot.pptx

| Slide | Title | Finding (exact words) | Proposed fix |
|---|---|---|---|
| 4 | AI Teammates: Autopilot & Agent Accounts | Notes: "so the admin steps come before the class" | Delete the clause |
| 9 | Autopilot or an agent account | Notes: "Lab 1 asks you to pick one of the two paths for your own process." No lab in labs/06-cowork does this (Lab 1 is Cowork setup) | Delete the sentence |
| 12 | Brief it like a colleague | Diagram "Canteen brief", "supplier-tracker.xlsx"; notes "The canteen brief drafts supplier replies, asks before sending and reports in the team chat." (the class canteen scenario) | Neutral example brief |
| 18 | Publishing an agent with an account | Notes: "The planned demo looks it up in the Teams people picker and the organization directory." | Delete the sentence |
| 20 | Tool authentication | Diagram "CS-When a new email arrives in a shared mailbox"; notes "what the Module 5 run showed: CS-Returns Agent answered a returns mail through a shared-mailbox trigger" (class demo agent of demos/04-cs-autonomous-agentic) | "an event trigger"; describe the author-credentials warning without the run |
| 27 | Admin activation | Notes: "Run these steps before the class starts." | Delete the sentence |
| 28 | Licensing for agent accounts | Notes: "in a class that pool is the scarce resource" | Delete the clause |
| 45 | Takeaways | Body "Frontier, licenses and a spending policy come before the class"; notes "a forward look you run in a prepared tenant", "Check the pool before participants publish" | "come before the first agent is built" |

Count: 8 slides.

## 2. Marketing or story titles

### 07-cowork.pptx

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 5 | Overview / The path through seven topics | Bare noun, story subtitle | "Module Topics: Cowork, Skills, Projects, Automation, Plugins, Approvals" |
| 7 | Cowork and Copilot Chat / Who plans the work | Story subtitle | "Cowork vs. Copilot Chat: Delegated Tasks vs. Single Prompts" |
| 9 | A typical Cowork interaction / The Q3 review deck from brief to approved send | Demo story | "Cowork Task Lifecycle: Describe, Watch, Steer, Approve, Review" |
| 19 | Producing a market brief | Demo task | "Deep Research Skill: Background Research with Cited Sources" |
| 23 | Running and tuning a skill / From the first run to a skill that triggers on its own | Story subtitle | "Skill Testing: Trigger Matching, Edit File Approval, Skill Report" |
| 28 | Good candidates for automation | Generic phrase | "Automation Use Cases: Scheduled Prompts vs. Event Triggers" |
| 32 | Approvals in automated tasks / The weekly status report runs every Friday; the send waits for you | Demo story | Slide merged into 30 (see check 1); else "Create Recurring Task Card: Recurrence, Description, Run Once Now" |
| 36 | Where plugins fit / The dietitian plugin's skills beside the built-in Word skill | Demo story | "Plugin Skills and Built-in Skills: Loading and Sharing Scopes" |
| 37 | Reviewing plugin output / The plugin drafts; the dietitian decides | Demo story | "Human Review of Plugin Output: Draft-Only Disclaimers" |
| 40 | Your Cowork folder in OneDrive / Your skills and work live there, uploaded plugins do not | Story line | "OneDrive Documents/Cowork vs. Tenant Plugin Registry" |

Count: 10 slides.

### 08-autopilot.pptx

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 2 | AI Teammates: Autopilot & Agent Accounts | "AI Teammates" is marketing | "Microsoft 365 Copilot Autopilot and Copilot Studio Agent Accounts" |
| 3, 6 | Meet Autopilot | Story | "Autopilot: Concepts and Prerequisites" |
| 3, 11 | Autopilot at Work | Story | "Autopilot Briefs, Routines and Crosscheck" |
| 3, 17 | Agent Accounts: Give a Copilot Studio Agent Its Own Identity | Story clause | "Agent Accounts in Copilot Studio" |
| 3, 21 | Proactive Teammates: Triggers, Email & Teams Mentions | "Proactive Teammates" is marketing | "Microsoft Copilot Harness Triggers: Recurrence, Email, Mentions" |
| 3, 25 | Shared Memory, Licensing & Teammate Governance | "Teammate" is marketing | "Shared Memory and Licensing for Agent Accounts" |
| 3, 29 | Run Autopilot: Activation, Guardrails and Credits | Imperative story | "Autopilot Activation and Spending Policies" |
| 3, 33 | Place Autopilot in the Agent Landscape | Story | "Autopilot vs. Chat, Cowork, Agent Accounts and Foundry Autopilots" |
| 3, 36 | Read Approval Cards: How Autopilot Asks First | Story clause | "Crosscheck and Approval Cards" |
| 3, 39 | Extend Autopilot with Skills, Plugins & Edge | Imperative | "Autopilot Skills, Plugins and Edge Browser Use" |
| 3, 42 | Govern Autopilot Like an Employee: Identity & Security | Story simile | "Autopilot Identity, Audit and Compliance" |
| 7 | What makes Autopilot a teammate | Story | "Autopilot Properties: Agent ID, Memory, Cloud Computer, Workspace" |
| 8 | Four ways to work with Copilot | Story | "Copilot Modes: Chat, Cowork, Code, Autopilot" |
| 12 | Brief it like a colleague | Story | "Autopilot Brief: Outcome, Sources, Boundaries, Delivery" |
| 16 | Working with others | Vague | "Autopilot in Teams and Announced Features" |
| 23 | The Cadence pattern | Example name, not the term | "Scheduled Review Agent Pattern" |
| 24 | How people hand it work | Story | "Agent Account Channels: Teams, Outlook, Office Comments" |
| 32 | Identity, guardrails and audit / Govern each Autopilot like a member of staff | Story subtitle | Subtitle "Owner, Sponsor, Access Packages, Audit Log" |
| 35 | Identity makes an autopilot | Story | "Foundry Agent Types: Assistive, Background, Autopilot" |
| 38 | Read the approval card | Imperative | "Approval Card Fields" |
| 41 | Autopilot in your Edge | Story | "Edge Browser Use: Scope and Safeguards" |
| 43 | Two ways it reaches content | Story | "Agent Identity vs. Owner Access in the Audit Log" |
| 45 | Takeaways / What to settle before a teammate joins the team | Story subtitle | Subtitle "Prerequisites, Identity, Memory, Triggers" |

Count: 14 slides plus the 10 divider slides that repeat the topic titles.

## 3. Lab slides

### 07-cowork.pptx

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| none | Lab 1: Cowork Setup and Extensibility (30 min) | 0 lab slides | Add one lab slide |
| none | Lab 2: Build Your First Cowork Skill (35 min) | 0 lab slides | Add one lab slide |
| none | Lab 3: Organize Work with Cowork Projects (30 min) | 0 lab slides; the lab is also missing from the Schedule | Add one lab slide |
| none | Lab 4: Build Your First Cowork Plugin (75 min) | 0 lab slides | Add one lab slide |
| 38 | Import a Claude plugin | Notes mention a lab: "Exercise 7 of the lab runs the import step by step." | Delete the sentence |

Count: 0 lab slides for 4 labs; 1 other slide mentions a lab. Source conflict: `demos/06-cowork/readme.md` "Hands-On Learning" names "Lab 1: Get more done with Copilot Cowork" (Microsoft Learn) and "Lab 2: Copilot Cowork on Copilot Developer Camp", not the four labs of `labs/06-cowork/readme.md`; the lab slides follow labs/06-cowork and the Schedule.

### 08-autopilot.pptx

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| none | none | No lab in labs/06-cowork covers Autopilot or agent accounts, and the deck has no lab slide | None |
| 9 | Autopilot or an agent account | Notes mention a lab that does not exist: "Lab 1 asks you to pick one of the two paths for your own process." | Delete the sentence |

Count: 0 lab slides; 1 slide mentions a lab.

## 4. Topics

### 07-cowork.pptx against demos/06-cowork

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 2 | MODULE 2 / Microsoft 365 Copilot Cowork | Old number: the module is Module 6 (the file is 07) | "MODULE 6" |
| 2, 3, all dividers | Footer "Automate Business Processes with Copilot Studio and Copilot Cowork" | Old class title; the class is "Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio" | Current class title |
| 3 | Agenda | Lists topics 01 to 06; topic 07 "Human-in-the-Loop: Approving Actions & Staying in Control" missing | Add 07 |
| 5 | Overview / The path through seven topics | Six bullets for seven topics | Seven bullets or cut the slide (repeats the agenda) |
| 6 to 13 | Topic 01 Getting Started with Cowork | Title matches; 7 content slides; slide 10 "Steering an active task" is topic 07 content (07-02-steering-tasks.svg); "Where to Access Cowork" has no slide | Move 10 to topic 07 |
| 13 | Core capabilities | Notes: "topic 4 covers it in depth and topic 5 adds plugins": automation is topic 5, plugins topic 6 | "topic 5 ... topic 6" |
| 14 to 19 | Topic 02 Understanding Skills: Built-in Skills & the Side Panel | Title matches; 5 content slides; 15 and 18 both list the built-in skills; 17 says "Microsoft does not document a fixed user-visible folder path" while 16, 21, 40 and 03-custom-skills/readme.md name Documents/Cowork/Skills | Merge 15 and 18; delete 17 |
| 20 to 23 | Topic 03 Creating Custom Skills with SKILL.md | Title matches; 3 content slides; Companion Files, Custom Instructions vs. Skills, Custom Skills vs. Plugins have no slide | None needed for the slot size (see check 5) |
| 24 to 26 | Topic 04 Organizing Work with Projects | Title matches; 2 content slides | None |
| 27 to 33 | Topic 05 Scheduled Prompts & Event-Driven Tasks | Title matches; 5 content slides plus 33; 29 and 30 both explain schedules and triggers; 31, 32, 33 are three approval slides | Merge 29 and 30; merge 32 into 30; move 33 to topic 07 |
| 34 to 40 | Topic 06 Extending Cowork with Plugins | Title matches; 6 content slides; 39 and 40 both explain where plugins are stored | Merge 39 and 40 |
| none | Topic 07 Human-in-the-Loop: Approving Actions & Staying in Control | No divider, no own slide; its content sits on 10 and 33; "Governance for Admins" (07-03-admin-governance.svg) has no slide | Divider 07 with 33, 10 and one admin governance slide |

Slides per topic: frame 5 (1 to 5) plus takeaways 1, dividers 6, topic 01: 7, 02: 5, 03: 3, 04: 2, 05: 6, 06: 6, 07: 0.

### 08-autopilot.pptx against demos/06-cowork

None of its 10 topics is a topic of demos/06-cowork, and no module readme in demos/ lists Autopilot or agent accounts. Overlap only:

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 2 | MODULE 8 | demos/readme.md has six modules; no Module 8 | Owner's call, see plan |
| 8 | Four ways to work with Copilot | Overlaps 06-cowork topic 01 "Cowork vs. Copilot Chat" (Copilot Home with the Chat, Cowork, Code toggle) | None |
| 13, 14, 37, 38 | Routines; Approvals and Crosscheck; approval card | Parallel to topics 05 (schedules, triggers) and 07 (approval model), a different product | None |
| 15, 40 | Plugins, skills; Skills and plugins | Parallel to topics 03 (SKILL.md) and 06 (06-plugins/readme.md lists Autopilot as a covered registry surface) | None |
| 17 to 28 | Topics 03, 04, 05 (agent accounts, triggers, shared memory, licensing) | Copilot Studio content, not Cowork: agent accounts appear only in demos/04-cs-autonomous-agentic/03-multi-agent, Agent 365 is demos/05-cs-maintaining/06-agent-365 | Not in this module |
| none | Module 1 readme | demos/01-intro/01-agents-copilots/readme.md says Autopilot is "covered in the optional AI Teammates module"; that module does not exist in demos/ | Owner's call, see plan |

Slides per topic: frame 5 plus takeaways 1, dividers 10, topic 01: 4, 02: 5, 03: 3, 04: 3, 05: 3, 06: 3, 07: 2, 08: 2, 09: 2, 10: 2. Repeats inside the deck: 14 vs. 37 and 38 (Crosscheck), 15 vs. 40 (skills and plugins), 10 vs. 30 and 31 (prerequisites, credits), 32 vs. 43 and 44 (identity, audit), 9 vs. 34 (routing).

## 5. Timing

Schedule rows of Module 6 (Day 3) against the decks and the module. Demo length: "Each demo runs about 15 minutes" (demos/06-cowork/readme.md).

| Clock | Minutes | Schedule says | Deck and module contain | Fits? |
|---|---|---|---|---|
| 09:35 to 10:30 | 55 | Topics 01 and 02, 3 demos | Slides 1 to 19: 12 content slides plus 7 frame and divider slides; demos Q3 review, scheduling, market brief = 45 min | No: 10 min for 12 content slides |
| 10:45 to 11:35 | 50 | Topics 03 and 04, 3 demos | Slides 20 to 26: 5 content slides; demos product pitch, meeting prep, Q3 close project = 45 min | No: 5 min for 5 content slides |
| 11:35 to 12:50 | 75 | Topics 05, 06, 07, 3 demos | Slides 27 to 41: 12 content slides plus takeaways; demos automation, plugins, follow-up = 45 min | Minutes fit (30 min for 13 slides), but topic 07 has no slides of its own |
| 13:50 to 14:20 | 30 | Lab 1 | Lab 1, 30 min | Yes; no lab slide |
| 14:20 to 14:55 | 35 | Lab 2 | Lab 2, 35 min | Yes; no lab slide |
| 15:10 to 16:25 | 75 | Lab 4 | Lab 4, 75 min | Yes; no lab slide |
| none | 0 | Lab 3 not scheduled | Lab 3 Organize Work with Cowork Projects, 30 min; topic 04 is taught | No: labs 140 of 170 min |
| none | 0 | No row | 08-autopilot.pptx, 29 content slides in 10 topics | No: Day 3 ends 16:25 with no slot |

Why the timing is not correct: the slot minutes are sized for the nine demos (135 of 180 min) and leave 45 min for 29 content slides; the split is uneven (55 min for 12 slides and 3 demos, 75 min for 12 slides and 3 demos); topic 07 is listed in a slot but has no slides; Lab 3 has no slot; the 08-autopilot deck has no slot at all.

## Plan for this module's deck

1. 07-cowork.pptx: rewrite the 20 slides of check 1 without demos, samples and class tenant; replace 19 with a generic Deep Research slide; rewrite 36 and 37 generic; neutral names in the diagrams of 25, 26 and 40.
2. Retitle the 10 slides of check 2 to technical terms.
3. Fix the frame: "MODULE 6", the class title footer, seven topics on slides 3 and 5, the topic numbers in the notes of 13.
4. Topic 07: divider and agenda entry, slides 33 and 10 moved in, one admin governance slide from 07-03-admin-governance.svg.
5. Merge repeats: 15 and 18, 29 and 30, 32 into 30, 39 and 40; delete 17 (contradicts the skill path). The deck drops from 29 to 25 content slides.
6. One lab slide per lab after the theory (Labs 1 to 4), no other lab mention.
7. Timing: re-time the three Cowork rows from slides plus demos, at 2 min per content slide after steps 4 and 5 and 15 min per demo: row 1 about 70 min (9 slides, 3 demos, frame), row 2 about 55 min (5 slides, 3 demos), row 3 about 70 min (11 slides with topic 07, 3 demos, takeaways); and decide Lab 3. CLAUDE.md allows no schedule change in this repo, so the owner decides where the timing is fixed.
8. 08-autopilot.pptx: not part of Module 6; no topic, lab or schedule row covers it. If the owner keeps it, apply the 8 fixes of check 1 and the titles of check 2 and give it a module number that exists.
