# Deck audit: 03-cs-tools

Deck: `demos/03-cs-tools/pptx/03-cs-tools.pptx`, 41 slides. The OneDrive copy (`Classes\dreso\03-cs-tools.pptx`) is byte-identical to the repo deck (`cmp` equal). Rules applied (owner, 2026-12-05): theory not labs, technical titles, general content, one lab slide per lab, Dataverse at most 1-2 slides, timing must fit.

## 1. Slides tied to our labs, demos or sample data

| Slide | Title | Finding (exact words) | Proposed fix |
|---|---|---|---|
| 3 | Topic overview | "A fixed instruction for the canteen order", "Travel claims saved as table rows", "One Teams action, filled from the chat", "Fixed steps with a prompt and a reviewer", "Reading and filling web apps by screen" | Subtitles state the technical scope (for example "Prompt tool: inputs, outputs, testing") |
| 4 | Tools in Copilot Studio | Body: "Each demo gives a CS- agent one real job, starting with the canteen order". Notes: "CS-Food Stock Buddy", "CS-Travel Expense Refund, CS-Travel Agent, CS-Health Advisor, CS-Restaurant HR Manager and CS-Grey Logistics IT Help Desk" | Drop the demo sentence and the agent list; keep the tool-type list |
| 5 | Overview | Title/body "one demo agent each", "A prompt calculates the canteen order", "travel claim", "Health Advisor's fixed steps"; notes name all CS- agents | Replace by "Tool types and when to use which" (one general table) |
| 7 | Calculating the canteen order with a prompt | "CS-Food Stock Buddy", "canteen", `foodDemand`, `Global.orderDemand`, Wiener Schnitzel numbers, "Set sample stock" | General prompt-tool slide; generic binding example |
| 8 | Writing and testing a prompt | Notes: "canteen prompt from the live run", "test returned 16, 8 and 12", `foodDemand`/`foodStock` | Remove sample values |
| 10-12 | Dataverse | "CS-Travel Expense Refund", "CS-Travel Expense Claims", "CS-Save Claim to Dataverse", "Graz claim of 245.5", "Salzburg" | See check 4 |
| 14 | Posting a trip summary to Teams | "CS-Travel Agent", "Vienna, May 12 and 2 people", "CS-Post message", "General channel", "Group ID does not exist" | General connector-tool slide |
| 15, 16 | tool inputs, credentials | Notes: "the live run", "first Teams call of CS-Travel Agent", "another test chat" | Strip live-run narration |
| 18-20 | Agent flows | "Health Advisor's", "Check Symptoms", "CS-Summarize Patient Symptoms", "CS-Post to teams", "34, female", "Posting Control", "cleared for light work" | General flow-tool slides |
| 22 | Three ways to call a REST API | Notes: "The REST demos and the REST lab stay in the repository for self-study" | Delete sentence |
| 24 | MCP facade | Notes: "the food catalog service in this repository ... /api/mcp" | General facade pattern |
| 26, 27 | Computer use | "CS-Look up portfolio", "CS-Register inventory items", "Fourth Coffee", "Yhlas Geldiyew, $190,000,000", "Financial Portfolio Dashboard" | General loop, fencing, credit cost |
| 29 | Tool discovery with MCP | Notes: "puts the two HR labs of this module side by side", "the HR server" | Generic connector vs MCP comparison |
| 30, 31 | HR MCP | "CS-Restaurant HR Manager", "Sofia Fernandez and Luca Rossi", "CS-HR MCP Server", "2026-11-06", `assign_shift`, `remove_employee` | General connect-and-confirm slides |
| 32 | Own server with the C# MCP SDK | Title/notes "The food catalog server", `src/food-catalog-mcp`, "FoodCatalogTools.cs", "run_reorder_check", HR server in `src/hr-mcp-server` | Keep SDK builder code, drop repo and file names |
| 33-37 | MCP apps, elicitation, tasks | "Food Catalog server", `show_food_catalog`, `open_demand_form`, `submit_demand`, "nine fixed Input.Number fields", "delivery date", `run_reorder_check` | Replace with neutral example (item list, order form) |
| 38 | Work IQ as a tool | Notes: "class repository's work-iq-client" | Delete sentence |
| 41 | Takeaways | "A prompt for the canteen order", "Each one came up in a demo of this module", "The canteen order ran on a prompt first" | General selection rules |

Count: 21 slide rows (slides 3-5, 7, 8, 10-12, 14-16, 18-20, 22, 24, 26-27, 29-38, 41 are affected).

## 2. Marketing or story titles

| Slide | Title | Finding | Proposed title |
|---|---|---|---|
| 2 | Extending Copilot Studio Agents with Tools | Subtitle "From answering questions to calling real systems"; label "MODULE 4" is wrong (readme: Module 3) | Tools for Copilot Studio Agents; "Module 3" |
| 3, 6, 9, 13, 17, 21, 25, 28 | divider subtitles | Story lines about samples | Technical scope subtitles |
| 5 | Overview | Generic label, "one demo agent each" | Tool Types and Selection |
| 7 | Calculating the canteen order with a prompt | Story | Prompt Tool: Typed Inputs and Bound Output |
| 8 | Writing and testing a prompt | Procedure | Prompt Builder: Instructions, Inputs, Test |
| 10 | Travel claims as Dataverse rows | Story | Dataverse: Knowledge Source and Row Writes |
| 11 | Saving a claim through an agent flow | Story | Writing a Dataverse Row with an Agent Flow |
| 12 | The saved claim in the test chat | Story | (remove, merge into 10) |
| 14 | Posting a trip summary to Teams | Story | Connector Tools: One Action, One Tool |
| 16 | Whose credentials a tool uses | Informal | End User vs Maker-Provided Credentials |
| 18 | The Health Advisor's two agent flows | Story | Agent Flows as Tools |
| 19 | A prompt step inside an agent flow | Story | Run a Prompt Action in a Flow |
| 20 | A reviewer before the Teams post | Story | Human Review and Respond to the Agent |
| 23 | A custom connector that knows the user | Story | Custom Connector with Entra ID OAuth 2.0 |
| 26 | Computer use on web apps without an API | Acceptable, subtitle names tools | Computer Use: Screenshot Loop and Allowed Sites |
| 27 | A computer use test run | Story | Computer Use: Reasoning, Models and Credit Cost |
| 30 | Finding staff through the HR MCP server | Story | Connecting an MCP Server: Selection by Description |
| 31 | Booking shifts after a confirmation | Story | Write Tools: Confirmation and Tool Enablement |
| 41 | Takeaways | Subtitle "Pick the tool by the job" | Choosing a Tool Type |

Count: 19 titles plus 8 divider subtitles.

## 3. Lab slides

| Slide | Finding | Fix |
|---|---|---|
| none | The deck has 0 lab slides. Labs exist for: 01-prompts (1), 03-connectors (2), 04-agent-flows (1), 05-rest-api (1), 06-computer-use (1), 07-mcp/01 (1), 02 (1), 04 (1), 05 (1) = 10 labs; the Schedule lists 5 (prompts, connectors lab-01, mcp 01, 02, 05) | One lab slide per lab, placed at the end of its topic: 5 for the scheduled labs, plus 5 if the unscheduled labs are kept |
| 22, 29 | Other slides mention labs ("the REST lab", "the two HR labs") | Remove the mentions |

Counts: 0 lab slides now, 5 to 10 needed; 2 stray mentions.

## 4. Topics

| Item | Finding | Fix |
|---|---|---|
| Dataverse (slides 9-12) | `topics.json` and the deck carry a Dataverse topic as topic 02; `demos/03-cs-tools` has no `02-` folder and the readme, schedule and module list do not list it. 4 slides, all on the travel-claim sample | Cut to 1 or 2 general slides: (a) "Dataverse as a knowledge source (up to 15 tables, signed-in user) and as a write target (agent flow or connector tool, credentials)", optional (b) "Reading vs writing: permissions". Delete 11 and 12 |
| Numbering | Slides state Module 4 and `topics.json` has 7 topics numbered 01-07; the repo has 01, 03, 04, 05, 06, 07 | Renumber to Module 3; follow the repo folder numbers |
| MCP | Topic 07 is one divider (28) for 5 repo sub-topics (01 own server, 02 apps, 03 elicitation and tasks, 04 Copilot Studio MCP, 05 Work IQ and IQ). The deck orders 04 first (29-31), then 01, 02, 03, 05 (32-39) | Add one divider per sub-topic or follow the repo order 01, 02, 03, 04, 05 |
| Missing | Code interpreter (topic 01 title), express mode and billing, component collections, "Choose an Integration Approach" tables of the module readme | Add one slide each or reduce topic title |
| Extra | Slide 1 (speaker intro), slide 40 (client matrix, cross-topic), Dataverse | Keep 40 as the MCP wrap-up |
| Slides per topic | Intro 5 (1-5); prompts 3; Dataverse 4; connectors 4; flows 4; REST 4; computer use 3; MCP 13 (28-40); takeaways 1 | Target: prompts 2, Dataverse 1-2, connectors 3, flows 3, REST 4, computer use 2, MCP 11-12 |

## 5. Timing

| Block | Schedule | Deck / module | Finding | Fix |
|---|---|---|---|---|
| Day 1 14:30-15:40 | 70m, 3 topics, 6 demos | Deck slides 2-20 cover 4 topics (Dataverse extra), 19 slides plus 6 demos | About 3.7 min per slide with no time for demos; Dataverse takes 4 slides of an unscheduled topic | Remove Dataverse down to 1-2 slides and cut sample detail; about 13 slides |
| Day 1 labs | 15:40-15:50 prompts 10m; 15:50-16:05 connectors 15m | Labs have no slide | Agent-flows lab (04) is not scheduled although the flows topic is taught | Owner decision: schedule it or skip its slide |
| Day 2 09:00-10:40 | 100m, 8 topics, 9 demos | Deck slides 21-41 = 21 slides, 8 topics | 100m cannot hold 21 slides plus 9 demos (about 11m per demo, none for theory); `readme.md` says REST demos are off the presented path | Cut to about 14 slides, drop REST demos from the count; the owner decides whether the 9 demos stay |
| Day 2 labs | 30m, 30m, 25m (MCP 01, 02, 05) | Computer use lab and MCP-04 lab exist but are not scheduled | No schedule row for 06-computer-use and 07-mcp/04 labs | Owner decision |
| Order | Schedule lists MCP sub-topics 01, 02, 03, 04, 05 | Deck order 04, 01, 02, 03, 05 | Order mismatch | Reorder deck |

Counts: 5 timing findings.

## Plan for this deck

1. Rewrite titles and subtitles technically (check 2), and strip every sample name, agent name, number and live-run narration from body and notes (check 1).
2. Reduce Dataverse to 1-2 general slides; renumber to Module 3 and align `topics.json`.
3. Split MCP into five sub-topic sections in repo order.
4. Add one lab slide per lab (5 scheduled, 10 total).
5. Trim to fit 70m and 100m: Day 1 about 13 slides, Day 2 about 14 slides.
6. Changes go through `/class-authoring-plugin:create-repo-pptx` (the deck and `pptx-delta-index.md` are untouched by this audit).
