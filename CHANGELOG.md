# Changelog

## [Unreleased]

### Added

- The Foundry agents topic explains the Foundry toolbox, how it benefits agents, and whether Copilot and Copilot Studio can use it. The Microsoft IQ topic adds a Foundry IQ knowledge base demo, lab and setup doc.
- Lab 02 of the GitHub MCP module (`labs/03-cs-tools/07-mcp`) manages a software project through the GitHub MCP server, in English and German, with a connection diagram.
- The MCP demos of module 03 cover elicitation and tasks, MCP apps and the food catalog MCP server, with the food catalog server's new elicitation on `submit_demand` and `run_reorder_check` task tool.
- Module 5 gets demos for monitoring sessions and for Agent 365 cost, 10 minutes each, and the demo guide lists the M365 admin links for quick navigation.
- The agent flow lab of module 3 writes its result to a SharePoint list, and participants get the list schema and how to create it.
- A 25-minute lab in the MCP connector topic of module 3 answers country questions with the Countries MCP connector (`labs/03-tools/06-own-mcp-server/lab-02-answer-country-questions-with-an-mcp-connector-standard.md`), built around the connector script the owner supplied.

### Changed

- The readme footer below the Class Builder banner is about half as tall: the four facts sit in one 2x2 panel, and the eight links are slim rows under Learning and Solutions headings.
- The presenter files of the demos link the Copilot Studio agent they use at the top of the file.
- The demo file names carry a number prefix per feature.
- Demo guides are `NN-demo-<feature>.md` and their presenter notes `NN-presenter-<feature>.md`, sharing the feature slug, because the owner said "demos should be demo-<slug>, presenters presenter-<slug>"; the `demo-presenter-` names are gone.
- The module 3 labs table has Description and Minutes columns in place of Focus.

- Module 5 topics are reordered: Monitoring and Evaluations first, then Publishing and Channels for standard and harness agents, then ALM, Solutions and git-based deployment, and Agent 365 last. Their demo readmes (`demos/05-cs-maintaining`) follow the new order.
- Module 5 Test and Evaluate Copilot Studio Agents removed; its topic Test and Evaluate Standard Agents is now topic 04 of Publishing & Maintaining Copilot Studio Agents (demos and labs)
- Modules renumbered to 01-06: Publishing & Maintaining is Module 5 (05-cs-maintaining), Microsoft 365 Copilot Cowork is Module 6 (06-cowork)
- The Module 5 demo folder is renamed `demos/05-maintaining`.
- The Module 3 demo folder is renamed `demos/03-tools`.
- Module 4 renamed Autonomous & Multi-Agent Copilot Studio Agents, folder 04-cs-autonomous-agentic
- The labs are aligned with the demo topics: the MCP labs mirror the MCP demo subtopics, the Foundry and multi-agent labs follow their demos, and deep reasoning is marked optional.
- Every lab opens with a Requirements & Setup line that links its setup doc.
- The permissions table in `setup/permissions.md` covers labs 03 to 07. The Lab column reads `module-labno-title` as in the module readmes, column 2 lists only the roles and groups each lab needs, prefixed with the system (Power Platform, Entra ID, SharePoint), and the Granted by column is removed.
- The MCP demos of module 03 are sorted into one folder per topic (own MCP server, MCP apps, elicitation and tasks, MCP in Copilot Studio, REST API as theory), and Computer Use: Apps Without APIs moves ahead of the MCP tools.
- The readme of `demos/05-cs-evaluations` reflects the module's demos.
- `demos/readme.md` has an updated schedule and timing table.
- The module list names the five MCP subtopics of module 03.
- Module 5 rows of the module list follow the topic order, and the Cowork title drops its stale "Module 2:" prefix.
- Lab download links that pointed to the source repo `copilot-studio-agents` now point to this class repo, because a participant reported them.

### Removed

- The Advanced Channels topic (WhatsApp, Web & Direct Line) is removed from Module 5 with its demos, teaching readme and labs; its slide removals are recorded in `demos/05-cs-maintaining/pptx-delta-index.md`.
