Progress: 6/6 · report

1. **cs-schema**
- `schema.json` top keys: environment, generated, clonedWith, notCloned, sortedOut, harnesses, locations, sources, standardTools (`src/cs-schema/schema.json:1-233`). `locations` maps 16 component kinds (instructions, knowledge, topic, tool.mcp, tool.workflow, trigger, ...) to a disk path per harness and a UI path (`:31-216`). Example, tool.workflow: standard `agents/<agent>/workflows/`, microsoftCopilot `capabilities/tools/*.mcs.yml (WorkflowTool)` (`:161-172`).
- `schema-notes.json`: keys `agents` (name, whatItDoes, maturity, gaps) and `sortedOut`. Example: "Health Advisor" whatItDoes "First responder for health questions...", maturity "mature" (`schema-notes.json:12`). No versions, hosts or resources.
- `src/cs-schema/agents/readme.md` is empty (0 bytes).
- `cs-agents/MIGRATION-PLAN-a7c41e9d.md`: plan to move CS-Grey Logistics IT Help Desk to GH-Grey Logistics IT Help Desk. Status: tools migrated, push done, two computer-use tools manual (`:1-57`). Its paths point to another repo, `copilot-studio-agents`.
- `cs-agents/` holds CS-* agent folders (e.g. CS-Returns Agent). `agents/Returns Agent/` holds agent.mcs.yml, settings.mcs.yml, connectionreferences.mcs.yml, icon.png, topics/, knowledge/, actions/, trigger/, workflows/<name>-<guid>/ (workflow.json, metadata.yml).
- `workflows/` holds 6 standalone flow folders (CheckSymptoms, GetProtein, Posttoteams, SaveClaimtoDataverse, SummarizePatientSymtoms, hello-world), each with .mcs/, agent.sync.yaml, workflow.sync.yaml, infrastructure/connections/.

2. **Azure resources**
- `src/main.bicep` (dev): storage `m365copilotdev` (westeurope, container food, `:10,697`); plans copilot-food/hr/purchasing-plan-dev, F1 (`:48,74,100`); web apps food-catalog-api-dev, hr-mcp-server-dev, purchasing-service-dev at *.azurewebsites.net (`:202,258,314`); Static Web App food-shop-ui (`:126`).
- `deploy-apis.azcli`: rg-cowork-copilot-studio; LAW law-cowork-copilot; App Insights cs-ai-cowork-copilot; storage storagecoworkcopilot, container food; plan process-food-plan (F1); web apps food-catalog-api, human-resource-mcp (`:1-45`); SQL host server-2025.austriaeast.cloudapp.azure.com (`:7`).
- `deploy-apis.ps1`: storage m365copilotdev, plan m365-copilot-plan-dev (F1 Linux), web apps food-catalog-api-dev, hr-mcp-server-dev (`:1-29`). It does not create purchasing-service.
- `hr-a2a-agent/deploy.azcli`: ACR acrcoworkcopilot (Basic), Container Apps env cae-cowork-copilot, app hr-a2a-agent (port 8088), identity id-hr-a2a-agent with AcrPull and Foundry User, HR_MCP_URL lab-human-resource-mcp.azurewebsites.net (`:1-49`).
- `src/readme.md` lists projects only.
- Lab hosts used in demos but created by no script here: lab-food-catalog-api, lab-human-resource-mcp, lab-hr-service (`setup/connectors.md:9`), food-catalog-mcp-apps.azurewebsites.net. Not found: where the lab-* hosts are deployed.

3. **setup/** (all German docs except connectors, permissions, foundry, foundry-iq; headings only for 06-10 and permissions)
- 01 licenses and mailbox, 02 M365 spending policy, 03 Power Platform billing plan, 06 Cowork plugin upload, 07 Cowork tenant, 08 credits, 09 apps credits, 10 Work IQ quota: manual admin portal steps.
- 04 SharePoint: manual; team site, members copilot-studio-01..05.
- 05 Work IQ: CLI (`az ad sp create --id fdcc1f02...`) or Graph POST, plus billing.
- foundry-project.md: manual; Foundry project, gpt-5-mini, Foundry User role.
- foundry-iq-knowledge-base.md: manual; blob container aurora-sourcing, AI Search, KB aurora-sourcing-kb.
- connectors.md and permissions.md: checks only.
- `setup/scripts/`: asign-ai-admin.ps1 (Graph role grants), create-copilot-studio-users.ps1 (users, licenses, environments, Dataverse roles), get-student-permissions.ps1 (report), setup-m365-pilot.ps1 (winget and npm installs), setup-vscode-extensions.ps1, setup-azure-python-extensions.ps1. The scripts readme lists truncate-history.ps1, which is not in the folder. create-food-shop-identity.ps1 is not in the readme and was not read.

4. **05-agentic-building** (`demos/05-maintaining/05-agentic-building/readme.md`, demo guide)
- `copilot-studio@skills-for-copilot-studio` (microsoft/skills-for-copilot-studio, v1.0.11): standard agents, through the VS Code extension's language server. Clone, pull, push, publish; 4 sub-agents, 31 skills (`readme.md:16-29`).
- `mcs-assistant@copilot-studio-plugin` (v1.0.2): Microsoft Copilot harness, through pac 2.9.3 or later. Commands `migrate` and `chat` (`readme.md:61-70`).
- Guide: clone to `src/cs-schema/agents` (Ex 2), pull then push, publish and point test (Ex 5), then `pac auth create --environment https://<org>.crm.dynamics.com/` and `/mcs-assistant:migrate` into GH-Grey Logistics IT Help Desk, with a MIGRATION-PLAN file (Ex 6, `demo-build-and-migrate-from-the-terminal.md:147-181`).
- Enabling one plugin per module: `.claude/settings.local.json` (`readme.md:141-165`).

5. **Prerequisites** (demo guides, `## Prerequisites`; labs, `Requirements & Setup` line)
- 03/01 food-order-prompt: CS-Food Stock Buddy with Submit Demand topic, classic. Credits.
- 03/01 prompt-code-interpreter: Standard "Grey Logistics IT Help Desk", user auth.
- 03/02 connector-tools: Standard Help Desk agent; mailbox with manager in Entra; a colleague.
- 03/02 travel-agent-teams: SharePoint travel pages; Teams channel.
- 03/03 agent-flow: Standard Help Desk agent; Outlook mailbox.
- 03/03 health-advisor-flows: Teams channel; reviewer mailbox.
- 03/04 food-catalog-rest: food-catalog-api-dev host returns JSON.
- 03/04 rest-api-tool: Standard agent; public Nager.Date API.
- 03/05 computer-use: Standard agent; hosted browser or Windows PAD 2.61.132.25266+; blob sample apps.
- 03/06/01 restaurant-hr-mcp: HR MCP server at HTTPS (hr-mcp-server-dev); Outlook.
- 03/06/02 mcp-apps: harness env; food-catalog-mcp-apps.azurewebsites.net; M365 Copilot license for Ex 5.
- 03/06/03 elicitation: presenter only; Cowork; wiqd CLI.
- 03/06/04 connect-mcp: Standard agent; learn.microsoft.com/api/mcp.
- 03/06/05 foundry-iq: storage, AI Search, Foundry project; credits.
- 03/07 work-iq: Work IQ enabled (setup 05, 10); presenter .NET 10 and an Entra app for Ex 4.
- 04/01 returns-mailbox: shared mailbox (help@integrations.at per runbook), returns policy docx on SharePoint, event triggers allowed.
- 04/01 trigger-autonomous: SharePoint list "Help Desk Requests" with 3 columns; solution flow sharing.
- 04/02 deep-reasoning: env in US or EU outside UK.
- 04/03 business-travel-planner: CS-Travel Agent, Health Advisor, Travel Expense Refund, Dataverse table, SharePoint gym doc.
- 04/03 route-to-child: Help Desk agent plus connectable Grey Logistics Software Licensing.
- 04/04 foundry-create: Foundry project, Foundry User, gpt-5-mini, az login.
- 04/05 connect-foundry: grey-logistics-device-specialist; Foundry Agent Consumer role.
- 04/05 compliance-foundry: social-profiler-class prompt agent (gpt-5.4-mini, Web search, Activity protocol).
- 04/06 a2a: src/hr-a2a-agent, Docker, service principal with Foundry User, HR Front Desk agent.
- 05/02 evaluations: Travel Planner with 3 connected agents published; CSV.
- 05/05 agentic-building: Standard Help Desk agent; Claude Code, Node 18, VS Code extension, .NET and pac 2.9.3.
- Labs (`Requirements & Setup` line, `labs/`): 03 labs need billing, permissions, plus SharePoint (02, 02), hosted apps (04, 06/01), Credits (06/02, 06/05), Foundry IQ KB (06/05). 04 labs need billing, permissions, SharePoint and hosted apps (01), Foundry project (04, 05). 05 labs: SharePoint (02). 05/05 labs: coding-agent plugins. No setup link lists hosts directly.

6. **Build runbooks**
- `bot-ids/build/runbook.md`: CLI for create, clone, push, publish (`pac copilot`), Dataverse check, Graph list. Portal-only: P1 to P13 (tools, connector consent, flows, MCP, channels). Broke: first push failed until connection reference catmgr_GHGreyLogisticsITHelpDesk.cr.shared_computeroperator existed (`MIGRATION-PLAN-a7c41e9d.md:56`).
- `demo-agents/build/runbook.md`: CLI for pac and Dataverse REST (DELETE botcomponents, PATCH bots). Portal-only: P3 to P6 (Foundry IQ tool). Broke: portal save did not persist (6 Work IQ sources, empty instructions).
- `demo-check/runbook.md`: CLI for pac connector download and update, az rest PATCH on the Foundry agent. Portal-only: checks and wizard steps. Broke: dead hosts cs-food-catalog-api and cs-hr-mcp-server (no DNS), social-profiler HTTP 400 without Activity protocol, a missing harness agent for MCP apps, a duplicate test set, the returns flow live on help@integrations.at (`:6-74`).
- `foundry-demo/`: no runbook. Nine files (agent.json, activity.json, sa.txt, search.txt, ks.json, kb.json, q.json, sp.json, sp2.json), not read.

Obstacles: `Glob` with `*` skips folders, so cs-agents folders were found by a recursive pattern. Not read: setup 06 to 10 and permissions.md in full, labs `hr-service/dev-tunnel-steps.md`, `github-mcp/requirements.md`, `lab-02 setup/readme.md`.

Cut: none