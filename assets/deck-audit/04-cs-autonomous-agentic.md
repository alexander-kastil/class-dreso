# Deck Audit: 04-cs-autonomous-agentic

Deck: `E:\Onedrive\OneDrive - Integrations IT Solutions\Classes\dreso\04-cs-advanced.pptx`, 39 slides, read with python-pptx (titles, body text, speaker notes; text inside pictures not read). Module: [demos/04-cs-autonomous-agentic](../../demos/04-agents-in-depth/readme.md), [labs/04-cs-autonomous-agentic](../../labs/04-agents-in-depth/readme.md), Schedule in [demos/readme.md](../../demos/readme.md#schedule).

Owner's rules, verbatim (2026-12-05): "we present the theory not our labs ... Titles should be about the technical terms not marketing. Content should be presented general and not related to our labs. You can present the lab on one lab slide each. Otherwise you don't mention labs". "timeing is no correct".

Deck map: 1 speaker bio, 2 module title, 3 agenda, 4 module intro, 5 Overview, 6 to 11 topic 01, 12 to 18 topic 02, 19 to 25 topic 03, 26 to 32 topic 04, 33 to 38 topic 05, 39 Takeaways.

## 1. Slides Tied to Our Labs or Demos

14 slides.

| Slide | Title | Finding (exact words) | Proposed fix |
| --- | --- | --- | --- |
| 3, 6 | Agenda, divider 01 | Topic subtitle "Event triggers, unattended runs and a shared returns mailbox" | "Event triggers, payload, unattended runs and maker credentials" |
| 5 | Overview | Body "Start with an agent that wakes on an event and answers by mail"; notes "Each topic has a demo", "CS-Returns Agent", "Grey Logistics IT Help Desk", "CS-Business Travel Planner", "a device specialist in Microsoft Foundry", "the social-profiler Foundry agent to CS-Compliance Agent", "evaluation grades the travel planner's routes" | Delete the slide; agenda slide 3 already lists the topics |
| 7 | Autonomous agents and triggers | Bullet "In the lab, a resume PDF in SharePoint becomes an employee record through the HR MCP server"; notes "The lab: an uploaded resume PDF makes the Autonomous HR Docs Processor call add_employee on the HR MCP server and confirm with SendEmail" | Delete the bullet and the note paragraph; the lab goes on its own lab slide (check 3) |
| 9 | CS-Returns Agent on a shared mailbox | Whole slide is the demo: "returns-policy.docx", "CS-Work IQ Mail", "Send that email to the customer with CS-Work IQ Mail.", "CS-When a new email arrives in a shared mailbox"; notes "The demo turns the concept into a returns desk" | Generalize to a shared-mailbox trigger: one knowledge source, a mail tool on maker-provided credentials, one sentence that names the tool, the trigger; no CS- names, no returns data |
| 10 | Testing and publishing the trigger | Bullet "Email sent citing returns-policy.docx"; notes "the demo tests it", "the 14-day return window has passed", "an email about a billing address" | Keep the test, publish and Activity steps; drop the returns data |
| 24 | One front door for the travel specialists | Subtitle "CS-Business Travel Planner names a specialist for every request"; bullets "CS-Travel Agent, CS-Health Advisor and CS-Travel Expense Refund", "Work life balance Buddy", "a gym document"; notes the same plus "Does not handle health questions, expense claims or gym benefits", "all five routes of the travel planner" | Generalize: parent agent with connected agents (publish specialists first, Let other agents connect), a child agent with private knowledge, out-of-scope descriptions, / references |
| 25 | Proving every route | Bullet "the canteen question shows none"; notes "Castle District and a Danube cruise", "CS-Health Advisor", "€30 per 24 hours and €2.50 per commenced hour", "No Pain - No Gain gym in Budapest", "Canteen" | Generalize: one test message per route, the agent node in the activity map, a request no specialist covers |
| 28 | A prompt agent in Microsoft Foundry | Notes "the demo deploys gpt-5-mini", "The demo builds grey-logistics-device-specialist", "the loaner-laptop line added in the demo", "Dell Precision 5690 with its 4-year cycle" | Notes state the concept only: project, model deployment, immutable name, versions, Entra-only endpoint |
| 34 | Connecting a Foundry agent | Notes "The demo creates the connection CS-Microsoft Foundry ... CS-Social Profiler ... the Agent Id social-profiler" | Notes: connection with Microsoft Entra ID User Login, project endpoint, display name, description, Agent Id |
| 36 | Access and preview responsibilities | Notes "whether the help desk relies on a pinned version" | "whether the main agent relies on a pinned version" |
| 37 | Collect, confirm, then hand off | Subtitle "CS-Compliance Agent calls CS-Social Profiler only after the user confirms"; bullets "Claude Sonnet 4.6 runs CS-Compliance Agent", "New step 5 calls CS-Social Profiler"; notes "HR checks who the person is", "jana.novak(at)example" | Generalize: collect, confirm, then call the external agent; an external model for long ordered instructions; invalid input stops the call |
| 38 | The Foundry call in the activity map | Subtitle "CS-Social Profiler runs once the details are confirmed"; bullets "The CS-Social Profiler node", "Yes, that's correct.", "social-profiler", "five sections, from Person to Notes for the compliance check"; notes "gpt-5.4-mini", "example.com" | Generalize: the external agent node, its Agent Id input, latency per hop, citations may drop |
| 39 | Takeaways | Notes "CS-Returns Agent answered by mail", "the ticket backlog", "the travel planner's descriptions", "a test set with Meaning match caught the answer Answer quality passed" | One general habit per topic, no sample agents |

## 2. Marketing or Story-Line Titles

11 slides.

| Slide | Title | Finding | Proposed fix |
| --- | --- | --- | --- |
| 5 | Overview | Bare noun, duplicates the agenda | Delete (see check 1) |
| 8 | Instructions for a run nobody watches | Story line | Agent Instructions, Trigger Payload & Maker Credentials |
| 9 | CS-Returns Agent on a shared mailbox | Sample agent as title | Shared Mailbox Trigger with a Mail Tool |
| 14 | What deep reasoning brings | Benefit pitch | Merge into one deep reasoning slide (check 4) |
| 15 | Turning it on for one step | Story line | The reason Keyword on One Instruction Step |
| 17 | See where it reasoned | Story line | Deep Reasoning Node in the Activity Map |
| 18 | When it pays off, and when not | Story line | When Not to Use Deep Reasoning |
| 23 | Routing rules that hold up | Story line | Multi-Agent Instructions: One Responder & Subagent Roles |
| 24 | One front door for the travel specialists | Story line and demo | Parent Agent with Connected & Child Agents |
| 25 | Proving every route | Story line | Route Testing in the Activity Map |
| 37 | Collect, confirm, then hand off | Story line and demo | Confirmation Step Before an External Agent Call |

## 3. Lab Slides

The module has 5 labs (2 core, 3 optional); the deck has 0 lab slides, and 1 other slide mentions a lab.

| Slide | Title | Finding | Proposed fix |
| --- | --- | --- | --- |
| none | Lab: Create an Autonomous Agent (40 min) | 0 lab slides | One lab slide at the end of topic 01 |
| none | Lab: Route Work from a Parent Agent to a Child Agent (15 min) | 0 lab slides | One lab slide at the end of topic 03 |
| none | Lab: Recommend a Supplier with a Deep Reasoning Agent (optional, 20 min) | 0 lab slides | One lab slide at the end of topic 02, marked optional |
| none | Lab: Build an HR Market Researcher with a Toolbox in Microsoft Foundry (optional, 20 min) | 0 lab slides | One lab slide at the end of topic 04, marked optional |
| none | Lab: Connect the HR Market Researcher to the HR Agent (optional, 15 min) | 0 lab slides | One lab slide at the end of topic 05, marked optional |
| 7 | Autonomous agents and triggers | Lab bullet and lab note (exact words in check 1) | Remove both |

## 4. Topics

The 5 topic numbers and titles on slides 3, 6, 12, 19, 26 and 33 match [demos/readme.md](../../demos/readme.md#module-4-autonomous--multi-agent-copilot-studio-agents) and the folders 01 to 05: no old topic numbering or titles. 8 findings and the Dataverse count.

| Slide | Title | Finding | Proposed fix |
| --- | --- | --- | --- |
| 2 | Module title | "MODULE 5"; the module is Module 4 | MODULE 4 |
| 2, 4 | Advanced Copilot Studio Agents | Old module name; subtitle "Agents that run on their own and work with other agents" | Autonomous & Multi-Agent Copilot Studio Agents (already open in [pptx-delta-index.md](../../demos/04-agents-in-depth/pptx-delta-index.md)) |
| 2, 3, 6, 12, 19, 26, 33 | Footer | "Automate Business Processes with Copilot Studio and Copilot Cowork" is not the class title | Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio |
| 12 to 18 | Deep Reasoning Models | 7 slides (divider and 6); the delta index says "Present one slide only: the `reason` keyword on one decision step (`02-01-deep-reasoning.svg`) and when not to use it" | Divider and 1 slide; slides 13 to 18 go |
| 26 to 32 | Microsoft Foundry Agents: Core Concepts | Missing the 3 slides the delta index adds (Agents page, Toolboxes, which client uses a toolbox); the readme section "Conversations and responses" has no slide | Add the 3 delta slides |
| 4, 5, 39 | Intro, Overview, Takeaways | Notes still name evaluation as an optional topic of this module ("evaluation follows as an optional topic", "Optional: evaluation grades the travel planner's routes", "a test set with Meaning match"); evaluation is now 05-cs-maintaining/02-evaluations | Remove the evaluation references |
| 5 | Overview | Notes "walks the path through the six topics"; the module has five | Slide deleted (check 1) |
| 39 | Takeaways | Subtitle "What to carry into the Microsoft Copilot harness agents module", notes "Microsoft Copilot harness agents in module 6"; module 6 is Microsoft 365 Copilot Cowork and the class has no harness agents module | Subtitle without a module pointer |
| all | Dataverse | Owner: "dataverse should be max 1-2 slides". 0 slides name Dataverse in title, body or notes, so the deck is within the limit | none |

Slides per topic now and after the fix:

| Topic | Slides now | Content slides | After fix (content and lab slide) |
| --- | --- | --- | --- |
| Opening (bio, title, agenda, intro, Overview) | 1 to 5 | 2 | 1 (Overview gone) |
| 01 Autonomous Agents & Event Triggers | 6 to 11 | 5 | 5 and 1 lab |
| 02 Deep Reasoning Models | 12 to 18 | 6 | 1 and 1 lab (optional) |
| 03 Generative Orchestration & Multi-Agent Routing | 19 to 25 | 6 | 6 and 1 lab |
| 04 Microsoft Foundry Agents: Core Concepts | 26 to 32 | 6 | 9 and 1 lab (optional) |
| 05 Foundry Agents in Copilot Studio | 33 to 38 | 5 | 5 and 1 lab (optional) |
| Takeaways | 39 | 1 | 1 |

## 5. Timing

Schedule rows for the module, Day 2: 13:20 to 14:30, 70m, "5 topics, 8 demos"; 14:45 to 15:25, 40m, Lab: Create an Autonomous Agent; 15:25 to 15:40, 15m, Lab: Route Work from a Parent Agent to a Child Agent. Measured: speaker notes 5,543 words, about 43 min at 130 words per minute (opening 2, topic 01 7.7, 02 7.7, 03 8.7, 04 7.7, 05 7.6, close 1.1); presenter budgets 35 min for all 8 demos, 19 min for the 4 the topic readmes do not mark optional; `class-time-budget.py` puts the topic readmes at 109 min and flags all 8 lab files with a duration mismatch.

| Slide | Title | Finding | Proposed fix |
| --- | --- | --- | --- |
| Schedule row 13:20 | Autonomous & Multi-Agent Copilot Studio Agents | "8 demos" counts both demo sets: topics 01, 03 and 05 each carry a primary demo and an optional Grey Logistics demo, and the deep reasoning demo is optional too; 4 demos are presented | 4 demos (returns mailbox 5, travel planner 5, Foundry prompt agent 4, Foundry connection 5 = 19 min) |
| Schedule row 13:20 | same | 70 min holds 43 min of notes plus 35 min for 8 demos = 78 min: the block overruns by 8 min as counted | After the deck fix: about 40 min of notes (deep reasoning 7.7 down to about 1.5, 3 Foundry slides add about 3.5) plus 19 min demos plus about 5 min for 5 lab slides = about 64 min, inside 70 |
| Schedule row 13:20 | same | Deep Reasoning Models is listed as a presented topic with no "(optional)"; the delta index keeps one slide and makes its demo and lab optional | Keep the topic, mark its demo optional in the row |
| [Module readme](../../demos/04-agents-in-depth/readme.md#hands-on-demos) | Hands-On Demos | Lists the 5 Grey Logistics demos as the module's demos; the topic readmes mark 4 of them optional and name the returns, travel planner and compliance demos as primary; the deck shows the primary set | Module readme table follows the topic readmes (the owner's call; the readme topic lists stay untouched by the CLAUDE.md rule) |
| Module readme | Topics table | Orders 01, 03, 02, 04, 05 (Generative Orchestration before Deep Reasoning); the deck, the outline and the Schedule use 01 to 05 | Owner's call |
| Lab rows | 40m and 15m | Match the lab readme minutes (40, 15); the 3 optional labs (55 min) are not scheduled, which fits optional | none |
| Lab files | lab-01 files | Labs 01 to 03 state no duration, labs 04 and 05 write "Estimated time" instead of the "Duration: about N minutes" line the time script reads, so lab minutes come only from the lab readme | One Duration line per lab |
| Slide 2 vs Schedule | Module numbering | Deck says Module 5, the Schedule places it as the fourth module | MODULE 4 (check 4) |

## Plan for This Module's Deck

1. Record every change below in [pptx-delta-index.md](../../demos/04-agents-in-depth/pptx-delta-index.md) and build the deck with `/class-authoring-plugin:create-repo-pptx`, as the repo's CLAUDE.md requires.
2. Title and dividers: MODULE 4, the title Autonomous & Multi-Agent Copilot Studio Agents, the class title in the footer; delete slide 5.
3. Theory only: rewrite slides 9, 10, 24, 25, 37 and 38 as general concept slides with the technical titles from check 2, and strip the sample agents and data from the notes of 28, 34, 36 and 39; remove the lab bullet and note on slide 7.
4. Deep reasoning: divider and one slide (`02-01-deep-reasoning.svg`), slides 13 to 18 go.
5. Foundry agents: add the 3 open delta slides (Agents page, Toolboxes, toolbox clients).
6. Labs: one lab slide per lab at the end of its topic, 5 in all, the 3 optional ones marked optional.
7. Takeaways: one general habit per topic, no evaluation and no harness-module pointer.
8. Timing: the Schedule row counts 4 presented demos and marks the deep reasoning demo optional; the fixed deck measures about 64 of the 70 minutes. Schedule edits go through `/class-authoring-plugin:create-class`, since CLAUDE.md bars schedule changes in this sourcing repo.
