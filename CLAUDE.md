# CLAUDE.md

Knowledge base for Microsoft at work in low code: Copilot Studio, Copilot Cowork and the tenant setup behind them. The class served from this repo is Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio, a 3-day hands-on class for software engineers, solution architects and Power Platform makers who build agents for business teams, outlined in `demos/readme.md`.

## Layout

```text
demos/readme.md                      outline of the class: Duration, Audience, Prerequisites & Requirements, Modules, one section per module, Schedule
demos/NN-<module>/readme.md          module readme, 6 modules from 01-intro to 06-cowork
demos/NN-<module>/NN-<topic>/        readme.md (teaching), NN-demo-<feature>.md and NN-presenter-<feature>.md per demo (NN = order in the topic readme, one feature slug shared by both, one presenter per demo: H1, Guide, Agents, one paragraph, main steps) where the topic has demos (none in 01-intro and 01, 03 and 04 of 05-maintaining), companion folders, _images/
demos/03-tools/06-mcp/NN-<subtopic>/  the one topic with subtopics (01-own-mcp-server to 05-microsoft-iq): readme.md, NN-demo and NN-presenter pair, _images/; 06-mcp/readme.md links them
demos/NN-<module>/pptx/images/       slide diagrams NN-MM-<slug>.svg, in every module
demos/03-tools/pptx/              also the module deck 03-tools.pptx and .pdf with NN-MM-*.md specs and topics.json, recovered from the OneDrive class folder Classes\dreso
labs/NN-<module>/                    readme.md (one lab table, Deutsch column, none in 01-intro), NN-<topic>/lab-NN-<slug>.md and -de.md where German was asked for, _images/; 01-intro and 06-cowork keep their labs at the module root; every lab opens with a `**Requirements & Setup:**` line under its H1 that links its setup docs
labs/03-tools/06-mcp/NN-<subtopic>/  mirrors the demo subtopics that have a lab (01, 02, 04, 05), lab-01 per subtopic; 06-mcp/readme.md links them
src/cs-schema/                       agents/ (.mcs.yml), cs-agents/ (CS- rebuilds as .mcs.yml), workflows/ (.sync.yaml and .mcs/ json), schema.json, schema-notes.json
src/food-catalog-mcp/                food catalog MCP server (.NET)
src/hr-mcp-server/                   HR MCP server (.NET)
src/parts-inventory-connector/       custom connector API (.NET)
src/food-demand-agent/               declarative agent app package with an MCP plugin (appPackage/)
src/food-shop/                       Angular sample app
src/food-catalog-service/            catalog service of the food shop (.NET)
src/work-iq-client/                  Work IQ A2A console client (.NET)
src/hr-a2a-agent/                    HR agent on Microsoft Agent Framework served over A2A (.NET): Dockerfile, deploy.azcli for Azure Container Apps
src/assets/                          food-api-swagger.json, candidates/, hr-documents/
src/main.bicep, deploy-apis.azcli, deploy-apis.ps1  deployment of the sample projects
src/readme.md                        overview of the sample projects
setup/                               01 to 10 numbered setup docs (licenses, spending policy, billing, SharePoint site, Work IQ, Cowork, credits, Copilot Studio apps), connectors.md, permissions.md, foundry-iq-knowledge-base.md, foundry-project.md, readme.md, scripts/ (PowerShell setup scripts)
assets/                              creative/ (taste files, quotes.jsonl, measures.jsonl), learn/hindsight/
tasks/, .time/                       tasks/lessons.md; .time/ working-time.md and pending-upload.json; both untracked and listed in .gitignore
readme.md                            class overview
CHANGELOG.md                         change log
```

Module and topic numbers are two-digit, in delivery order; do not reorganize them. Copilot Studio spans `02-standard-agents` to `05-maintaining`. Every topic has a teaching readme and a Hands-On Demo, filed inside its `NN-<topic>/` folder, and a Hands-On Lab in the matching `labs/` folder where the topic has one; lab numbering restarts at `lab-01` per topic. A doc that shows a slide diagram embeds that slide's file by relative path; a diagram no slide uses sits in `_images/` beside the doc.

## Harness

Orchestration runs in the installed plugins and the house rules in `~/.claude/CLAUDE.md` apply as they stand; this file repeats neither.

## Hard Rules

- `docs-agent` is banned here, even when a hook or the roster names it: readmes, guides, labs and schedules are written on the main thread, and that work must run through `/class-authoring-plugin:create-class`.
- All pptx work (slide specs, `topics.json`, decks, and the changes listed in a `pptx-delta-index.md`) runs through `/class-authoring-plugin:create-repo-pptx`.
- Internal links are relative; anchors use `#heading-name`.
- Code fences declare a language (`bash`, `python`, `json`, ...).
- If a quality check fails, fix the underlying issue; never bypass with `--no-verify`. When the fix would change what the request did not name (a slide layout, a crop), report the failing check in one line as the owner's call instead.
- No comments of any kind in code under `src/` (`//`, `/* */`, `///`, `#`, JSDoc, `TODO`, commented-out code); delete any you meet in a file you edit, keep prose in `readme.md`.
- No error handling in scripts unless explicitly requested.
- Labs run with no command-line tool on the learner's machine (no PnP PowerShell, `npx`, `dotnet run`, dev tunnels) and build on the hosted class services; presenter demos may use them.
- This repo is built from the class source `D:\git-classes\copilot-at-work` (`classes/dreso/class.yml`, handled with `/class-authoring-plugin:create-class`; `help` lists the commands): no schedule changes and no day plans here, and a new module enters a class only when the owner names that class. A topic added, moved or split here is done in the source too, when the owner says (owner, 2026-12-05: "we have to do this split also in source", "add the a2a demo after is has been checked"); until then it joins the port list in `tasks/lessons.md` in the turn that makes it.
- German lab versions (`-de.md`) are written only when the owner asks for German in that request.
- While the repo turns into a knowledge base, `demos/readme.md` and the topic lists of the module readmes stay untouched, and slide specs are not changed: slide changes are recorded in the module's `pptx-delta-index.md` for a later deck run.

## Working Method

- **Plan first** for anything non-trivial (3+ steps or an architectural decision): write it to `tasks/todo.md`, check in, then track progress there.
- **Verify before reporting done.** Run the check, show the command and its output. A claim is not a receipt.
- **Review `tasks/lessons.md`** at session start; `claude-learn-audit`'s `instruction-audit` gate prunes it and this file.
- **Simplicity first**: minimal diff, root causes over patches, no rewrite to fix a typo.
- **Tutorial over library**: clear explanations and copy-paste examples over reusable abstractions.
- **Lessons lookup**: at session start `grep` `tasks/lessons.md` for the task's topic, never a full read in the opening turn, and read a window (`offset`, `limit`) around a line the owner names instead of the whole file (the lookup guard's 20,000-character budget).
