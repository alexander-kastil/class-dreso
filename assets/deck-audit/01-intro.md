# Deck audit: 01-intro

Deck: `Classes\dreso\01-intro.pptx` on OneDrive (read only), 23 slides. The repo has no copy of this deck; `demos/01-intro/pptx/` holds only the slide diagrams. Rules applied (owner, 2026-12-05): theory not labs, technical titles, general content, one lab slide per lab, timing must fit.

Deck structure: slide 1 trainer intro, 2 module title, 3 agenda, 4 module title again, 5 overview, 6 divider topic 01, 7-10 topic 01, 11 divider topic 02, 12-17 topic 02, 18 divider topic 03, 19-22 topic 03, 23 takeaways.

## 1. Slides tied to our labs, demos or sample data

| Slide | Title | Finding (exact words) | Proposed fix |
|---|---|---|---|
| 13 | What a harness is | Notes: "the HR agent's rules and three snippets from the HR Documents site", "the HR MCP server's add_employee tool", "a first-week checklist skill", "a recruiter who wants the summary as a table", "the onboarding plan can come back as an Excel workbook" | Keep the six harness parts, drop the HR onboarding examples or replace them with neutral ones ("a policy site", "a create-record tool") |
| 7 | Copilot, agent and assistant | Diagram chip and notes: "Answering HR policy questions" / "answering HR policy questions" | Neutral example ("Answering policy questions"); minor, it echoes the HR agent of the labs |
| 5 | Overview | Notes: "or when a demo stops at its first message for lack of credits" | Delete the sentence (slide is cut anyway, see plan) |
| 17 | Design patterns in agentic AI | Notes: "You build it in the advanced module" | "Covered in Module 4"; no build wording |

Count: 4 slides. The diagrams (checked as images on slides 7, 13, 17, 19) carry no other sample names; "Hotel booking, Flight search, Restaurant" on slide 17 is not a class sample.

## 2. Marketing or story titles

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 2 | Introduction to Copilot Cowork & Copilot Studio | Subtitle "The foundation for the whole course" is a story line | Drop the subtitle or "Agents, Harness, Build Paths, Copilot Credits" |
| 4 | Introduction to Copilot Cowork and Copilot Studio | Repeats slide 2, same story subtitle | Delete the slide |
| 5 | Overview | Bare noun; subtitle "The path through the three topics"; repeats agenda slide 3 | Delete the slide |
| 9 | From Copilot to Cowork | Story line; subtitle "Chat answers your question, Cowork does the work" is a slogan | "Copilot Chat vs. Copilot Cowork: Prompt and Response vs. Delegated Tasks" |
| 10 | Start without code, grow into Copilot Studio | Story line | "Agent Surfaces: Copilot Chat, Cowork, Agent Builder, Copilot Studio" |
| 12 | What makes an AI agentic | Question; subtitle "From answering a question to working toward a goal" | "Agentic Loop: Plan, Act, Observe, Adjust" |
| 13 | What a harness is | Phrase around the term (minor) | "Agent Harness: Context, Tools, Skills, Memory, Orchestration" |
| 15 | What you design in every agent | Phrase, no technical term | "Agent Components: Instructions, Knowledge, Tools" |
| 16 | What Work IQ is | Phrase around the term (minor) | "Work IQ: Context, Tools, Chat, Workspaces" |
| 19 | Where to build an agent | Question; subtitle "The lowest-effort path that meets the need" is advice | "Build Paths: No Code, Low Code, Pro-Code" |
| 20 | What agents cost | Question style | "Copilot Credits: Billing Policy, Billing Plan, Spending Policy" |
| 22 | What the model costs in Cowork | Question style | "Cowork Model Selection & Reasoning Effort" |
| 23 | Takeaways | Bare noun (subtitle "What to carry into Copilot Studio" is fine) | "Summary: Agent, Harness, Build Path, Copilot Credits" |

Count: 13 slides (11 clear, 2 minor). The topic title "Where to Build and What It Costs" (slides 3, 18) is also question style, but it is the repo TOC title; changing it means changing `demos/readme.md` and the module readme, which stay untouched for now (owner's call).

## 3. Lab slides

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| none | Lab 01: Build Your First Agent with Agent Builder | 0 slides (rule: exactly 1) | Add 1 lab slide after slide 22 |
| none | Lab 02: Build and Share a SharePoint Agent | 0 slides (rule: exactly 1) | Add 1 lab slide after the Lab 01 slide |
| none | Lab 03: Analyze Data with the Analyst Agent (optional) | 0 slides | Add 1 lab slide marked optional |
| none | Lab 04: Examine the Researcher Agent (optional) | 0 slides | Add 1 lab slide marked optional |
| none | Lab 05: Share and Use SharePoint Agents (optional) | 0 slides | Add 1 lab slide marked optional |

Count: 0 lab slides for 5 labs (2 essential, 3 optional). No slide uses the word "lab"; slide 5 notes mention a demo and slide 13 notes use lab sample data (check 1).

## 4. Topics against `demos/01-intro`

Current topics (folders and `demos/readme.md`): 01 Agents & Copilots for Microsoft 365, 02 How Agents Work, 03 Where to Build and What It Costs. The deck has the same three, same numbers and titles. Slides per topic: 01 = 4 (7-10), 02 = 6 (12-17), 03 = 4 (19-22), frame = 6 (1-5, 23), dividers = 3.

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 2, 3, 6, 11, 18 | footer | "Automate Business Processes with Copilot Studio and Copilot Cowork" is not the class title | "Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio" |
| 4 | Introduction to Copilot Cowork and Copilot Studio | Notes follow an old six-topic module: "the third topic compares the four harnesses", "the fourth places the build paths", "the fifth topic tours Copilot Chat", "An optional sixth topic prepares the class tenant" | Slide deleted (plan); else rewrite to three topics |
| 5 | Overview | Notes: "topic three compares the four harnesses", "Topic four", "topic five covers Copilot Chat, Researcher, Analyst", "topic six is optional" | Slide deleted (plan) |
| 12 | What makes an AI agentic | Topic 02 readme teaches the control line Proceed / Confirm / Escalate; the slide shows only "a person approves" | Add the three control levels to the slide body |
| 14 | Agent, model and harness | Notes: "why the next topic treats the harness as the first decision you make"; no harness topic follows | Delete the clause |
| 15 | What you design in every agent | Topic 02 sections "Knowledge: Semantic Index and RAG" and "Tools: The Model Context Protocol" have diagrams (`02-03-semantic-index.svg`, `02-04-mcp-server.svg`) but no slide; folded into the notes | Keep folded (timing) or add 2 slides; owner's call |
| 16 | What Work IQ is | Notes: "on the Microsoft Copilot harness in module 6"; Module 6 is Cowork | Drop the module number |
| 19 | Where to build an agent | Diagram badges "Module 1", "Module 2" (Cowork is Module 6); notes "Both come in the first two modules", "the previous topic compared the four harnesses" | Badges "Module 1" / "Module 6" or none; delete the harness clause |
| 23 | Takeaways | Notes: "Harness first: the standard, Microsoft Copilot, Copilot chat and Customer Conversation harnesses ..." (not taught in this module); "the Cowork module builds on this next" (next is Copilot Studio Basics) | Drop the harness paragraph; "Copilot Studio Basics builds on this next" |
| repo | module readme | `demos/01-intro/readme.md` lists 6 topics (Agent Harnesses, Copilot Chat & Productivity Agents, Prepare the Tenant without folders), a harness demo with no folder, and "a four-day" course (class is 3 days) | Owner's call: the module topic list stays untouched for now (repo rule) |
| repo | labs readme | `labs/01-intro/readme.md`: "The essential labs follow Copilot Chat & Productivity Agents", a topic the module no longer has | Labs follow topic 03 in the deck |
| 15 | What you design in every agent | Dataverse (owner: "dataverse should be max 1-2 slides"): 0 slides about Dataverse; one mention in the notes, "Sources are SharePoint sites, uploaded files, Dataverse tables or Bing custom search" | None, within the cap |

Count: 12 rows (9 deck rows on 13 slides, 2 repo rows, 1 Dataverse row). Dataverse: 0 slides, none beyond two.

## 5. Timing

Schedule row (`demos/readme.md`): Day 1, 09:00 to 09:25, 25m, "3 topics, 0 demos". No lab row for Module 1.

| Slide | Title | Finding | Proposed fix |
|---|---|---|---|
| 1-23 | whole deck | Speaker notes total 2,789 words, about 21.5 minutes at 130 words a minute, before slide 1 (trainer intro), the course opening at 09:00 on day 1, and questions; realistic run 30 to 35 minutes, 25m does not fit | Cut slides 4 and 5 (308 note words) and trim the longest notes (13: 276, 16: 280, 22: 209, 15: 206 words), or give the row 35m |
| none | Lab 01 + Lab 02 | `labs/01-intro/readme.md` gives 15 minutes for Lab 01 and Lab 02 together; the schedule has no row for them, so the essential labs have no time | Add a 15m lab row after the module row |
| none | Lab 03-05 (optional) | "not scheduled" in the labs readme; consistent with the schedule | No change |
| repo | module readme | Module readme claims 5 topics + 1 optional and 1 demo; the schedule counts 3 topics and 0 demos, which matches the folders | Schedule is right; module readme is stale (check 4) |

Recommended timing (owner's call; this repo makes no schedule changes, it runs through `/class-authoring-plugin:create-class`): Module 1 09:00 to 09:35 (35m: 5m opening, about 30m for 14 teaching slides), Lab 01 + Lab 02 09:35 to 09:50 (15m); the rest of day 1 shifts by 25 minutes and ends 16:30.

## Plan for the 01-intro deck

1. Frame: keep 1, 2 (drop subtitle) and 3; delete 4 and 5; replace the footer with the class title.
2. Topic 01 (4 slides): retitle 9 and 10; neutral example on slide 7.
3. Topic 02 (6 slides): retitle 12, 13, 15, 16; add Proceed / Confirm / Escalate to 12; strip the HR onboarding examples from the notes of 13; fix the cross-references in 14, 16, 17; semantic index and MCP stay in the notes of 15 unless the owner wants 2 more slides.
4. Topic 03 (4 slides): retitle 19, 20, 22; fix the module badges and notes of 19.
5. Labs: one lab slide each for Lab 01 and Lab 02 after slide 22, then one each for Labs 03-05 marked optional.
6. Takeaways (23): retitle; drop the harness paragraph and the Cowork pointer from the notes.
7. Timing: 35m module row plus a 15m lab row, or trim the notes to fit 25m.
8. Result: 26 slides (23 - 2 + 5 lab slides). Changes are recorded in `demos/01-intro/pptx-delta-index.md` and built with `/class-authoring-plugin:create-repo-pptx`.
