# Copilot facts for the 05-maintaining demos 01-monitoring and 04-agent-365

As of 2026-12-05 about 20:45 (local time of the Chrome session). Tenant Integrations IT Solutions, environment Integrations e. U. (default). Window asked for: since 2026-12-03.

## 1. Conversation transcripts (Dataverse `conversationtranscripts`, createdon >= 2026-12-03)

Source: `pac env fetch` on the `conversationtranscript` table, 115 rows in total. Times are shown by pac in the session's local time zone, not UTC. Test-pane chats are stored too, so the count mixes test and production.

| Agent | Figure | Value | Source page | Date range | As-of |
| --- | --- | --- | --- | --- | --- |
| CS-Grey Logistics IT Help Desk | transcripts | 54 (all on 5 Dec) | Dataverse conversationtranscripts | 2026-12-03 to 12-05 | 12-05 20:45 |
| Grey Logistics Software Licensing | transcripts | 2 (5 Dec) | Dataverse | same | same |
| Meeting Prep Buddy | transcripts | 2 (5 Dec) | Dataverse | same | same |
| Sourcing Desk | transcripts | 2 (5 Dec) | Dataverse | same | same |
| CS-Compliance Agent | transcripts | 4 (5 Dec) | Dataverse | same | same |
| CS-Returns Agent | transcripts | 2 (5 Dec) | Dataverse | same | same |
| CS-Food Stock Buddy | transcripts | 4 (3 Dec: 3, 5 Dec: 1) | Dataverse | same | same |
| CH-Food Stock Buddy | transcripts | 9 (3 Dec: 5, 4 Dec: 3, 5 Dec: 1) | Dataverse | same | same |
| CS-Restaurant HR Manager | transcripts | 1 (5 Dec) | Dataverse | same | same |
| CS-Business Travel Planner | transcripts | 0 under that name; 1 under "Business Travel Planner" (3 Dec) | Dataverse | same | same |
| CS-Travel Agent | transcripts | 0 | Dataverse | same | same |
| CS-Health Advisor | transcripts | 0 under that name; 4 under "Health Advisor" (3 Dec) | Dataverse | same | same |
| CS-Travel Expense Refund | transcripts | 1 (3 Dec) | Dataverse | same | same |
| LAB-Sourcing Advisor | transcripts | 1 (5 Dec) | Dataverse | same | same |
| Other agents in the same table | transcripts | GitHub Project Buddy 12, Food Stock Buddy 3, Publish-Agent 4, CHECK-HR Agent 1, CHECK-mcp-apps 1 | Dataverse | same | same |

## 2. Copilot Credits

| Agent | Figure | Value | Source page | Date range | As-of |
| --- | --- | --- | --- | --- | --- |
| Tenant | Pay-as-you-go credits | 29.02 (prepaid 0.00, 3 billing plans) | PPAC > Licensing > Copilot Studio > Overview (`/billing/licenses/copilotStudio/overview`) | Month to date; trend chart covers 3 Dec to 4 Dec only | Last refreshed 2026-12-04 01:00 |
| CH-Food Stock Buddy | Credits / billed | 92.54 / 92.54 (100% billed, 1 user) | PPAC > Copilot Studio > Agents ("View all agents", `/billing/licenses/agents/CopilotStudio/details`) | Month to date | Refreshed 2026-12-03 |
| Health Agent v2 | Credits | 5.97 | same | same | same |
| Summarize Patient Symtoms | Credits / billed | 0.39 / 0.00 | same | same | same |
| CheckSymptombs | Credits | 0.26 | same | same | same |
| Onboarding Buddy / Onboarding Agent / Post a poem to Teams | Credits | 54.74 / 2.00 / 0.52 | PPAC overview "Top 5 agents by credit usage" | Month to date | 2026-12-04 |
| CS-Grey Logistics IT Help Desk | Copilot credits | 0 (runs 2, success 100%, average 6 sec) | Copilot Studio > Monitor > Overview, "See billing" shows Billing trend and Cost distribution | Last 7 days (11/29 to 12/5) | 12-05 20:31 |
| Meeting Prep Buddy | Total credits used | 0 (sessions 0) | Copilot Studio (harness) > Monitor | Last 7 days | 12-05 20:35 |
| All refactor agents (IT Help Desk, Software Licensing, Meeting Prep Buddy, Sourcing Desk, CS-Compliance, CS-Returns, CS-Restaurant HR, LAB-Sourcing Advisor) | Credits in PPAC | not listed yet | PPAC | n/a | PPAC lags by about a day, no 5 Dec data |
| Tenant | M365 admin Cost management | Credits used this month 0, cost $0.00, active users 0 | M365 admin center > Copilot > Cost management (`#/copilot/costmanagement`, tabs Overview, Configuration, Consumption) | Month to date | 12-05 |
| Policies | Spending policies | All Users Policy 5,000 credits, Autopilot spending policy (group Copilot Users) 2,500 credits, both 0 used, billing Pay-as-you-go (Visual Studio Enterprise Subscription) | Cost management > Consumption > Policies | Month to date | 12-05 |

Gaps: PPAC "Month to date" figures are not consistent with each other (the agent list sums to 99.16, the capacity summary says 29.02), the report lags at least a day, and no per-day or per-agent date picker was found. Test-pane, Preview and evaluation credits are not split out in PPAC.

## 3. Monitor tabs in Copilot Studio

| Agent | Figure | Value | Source page | Date range | As-of |
| --- | --- | --- | --- | --- | --- |
| CS-Grey Logistics IT Help Desk (Standard, Published 12/5/2026) | Runs / success / duration | 2 / 100% / 6 sec | Monitor > Summary (`/bots/481983ea.../analytics/summary`) | Last 7 days | 12-05 20:31 |
| same | Connected and child agents | Account Access (child) 0 calls, Grey Logistics Device Specialist (M365) 0, Grey Logistics Software Licensing (Copilot Studio) 0 | Monitor > Agents panel | same | same |
| same | Trigger / tool use | trigger "When an item is created: New help desk request"; tool use 2, success 100%, tool "Update help desk request" | Monitor > Use | same | same |
| same | Test-pane chats | not visible: Standard Monitor counts published channels only, while 54 transcripts exist | n/a | n/a | n/a |
| Meeting Prep Buddy (harness, Draft) | Sessions / credits | 0 / 0; banner "Monitor data starts after you publish. Building with natural language, testing in Preview, and running evaluations may use credits."; tab badge 2 | Monitor (`/agents/a795130e.../analytics`) | Last 7 days | 12-05 20:35 |

## 4. Agent 365 in the Microsoft 365 admin center

Path: admin.cloud.microsoft > Agents > Overview / All agents (Registry, Requests, Local agents). Registry columns: Name, Status, Platform, Risks, Active users, Total sessions, Shared with, Last updated, Last used. Session totals are cumulative, not date-ranged. Overview says "Last updated Dec 5, 2026 (up to 30 days)".

| Agent | Status | Platform | Active users | Total sessions | Last used |
| --- | --- | --- | --- | --- | --- |
| CS-Grey Logistics IT Help Desk | Available | Copilot Studio | 1 | 41 | 5 Dec |
| Grey Logistics Software Licensing | Available | Copilot Studio | 1 | 2 | 5 Dec |
| Meeting Prep Buddy | Draft | Copilot Studio | 1 | 2 | 5 Dec |
| Sourcing Desk | Draft | Copilot Studio | 1 | 2 | 5 Dec |
| CS-Compliance Agent | Available | Copilot Studio | 1 | 4 | 5 Dec |
| CS-Returns Agent | Available | Copilot Studio | 1 | 8 | 3 Nov |
| CS-Food Stock Buddy | Draft | Copilot Studio | 1 | 3 | 5 Dec |
| CH-Food Stock Buddy | Available | Copilot Studio | 1 | 9 | 5 Dec |
| CS-Restaurant HR Manager | Draft | Copilot Studio | 1 | 1 | 5 Dec |
| CS-Business Travel Planner | Draft | Copilot Studio | 1 | 33 | 21 Oct |
| CS-Travel Agent | Available | Copilot Studio | 1 | 15 | 21 Oct |
| CS-Health Advisor | Available | Copilot Studio | 1 | 8 | 21 Oct |
| CS-Travel Expense Refund | Available | Copilot Studio | 1 | 1 | 3 Dec |
| LAB-Sourcing Advisor | Draft | Copilot Studio | 1 | 1 | 5 Dec |
| grey-logistics-device-specialist | Available | Microsoft Foundry | 1 | 4 | 5 Dec |
| social-profiler-class | Available | Microsoft Foundry | 1 | 5 | 5 Dec |
| CHECK-HR Agent | Draft | Copilot Studio | 0 | 0 | Never |

Overview cards (12-05): Total agents 625 (registry list says 625); Active users last 1 day 1; Agent run-time 0.52 hours (-85.56% this week); Connected platforms 0; Tools 1,257; Pending requests 4 (Publish-Agent 3 Dec 2026, Travel Agent, ChatAnalysis, Stock Agent); Agents at risk 0; Agents without owners 15; Agents with exceptions 1 (Cowork 5%, social-profiler-class 0%, Grey Logistics Software Licensing 0%); platforms: Other 504, Copilot Studio 75, Agent Builder 26, Microsoft Foundry 12, SharePoint 5; trending by active users: social-profiler-class, Grey Logistics Software Licensing, Sourcing Desk, Meeting Prep Buddy, grey-logistics-device-specialist (1 each). Banner: the Frontier early access has ended, "Start trial" for Agent 365.

Requests tab: 4 items, all "Pending review", request type Publish; only Publish-Agent (owner Alexander Kastil, Copilot Studio, 3 Dec 2026) is from today's work; the other three date from 2025.

Agent details panel (click a registry row): tabs Details, Users, Data & tools, Security, Permissions, Activity, Connected agents. CS-Grey Logistics IT Help Desk, Activity tab: active users 1, sessions 41, exceptions 0, agent run-time 0.09 hrs, charts over time since 7 Nov, per-user table with total sessions. There is no credit or cost figure in the panel.

Cost and consumption in the admin center: Copilot > Cost management (credits used 0, cost $0.00, spending policies, Consumption tab by Policies, Users & groups, Services & agents, Models), plus Billing accounts, Billing notifications and classic Cost Management. The pay-as-you-go credits of Copilot Studio agents (29.02) show only in the Power Platform admin center, not here.

## 5. Left behind by the Foundry publish (scratch agent check-hr-market-researcher, deleted in Foundry)

| Item | Where | Shows |
| --- | --- | --- |
| Azure Bot service `check-hr-market-researcher13115` (type Azure Bot, rg-integrations, location Global) | Azure portal > Bot Services | Yes, still there |
| Microsoft 365 app / app registration | Azure portal > App registrations (owned) shows only 3 "Agent (Microsoft Copilot Studio)" apps from Jan and Mar 2026 | Not found; Agent 365 registry search for "check-hr" shows only CHECK-HR Agent (Copilot Studio), not the Foundry agent; no request was created for the "Just you" scope |

## 6. Direct links (as shown in the address bar, 2026-12-05)

Marked pages matter most for a 10 minute demo: **[1]** to **[6]**. The admin center links are hash routes and open directly when you are signed in as admin. Agent details has no stable short route, so open it through the registry search link, then click the row.

### Microsoft 365 admin center (Agent 365)

| Mark | Page | Full URL | Shows |
| --- | --- | --- | --- |
| [1] | Agents > Overview | https://admin.cloud.microsoft/?#/agents/overview | Cards: 625 agents, active users, run-time, requests, owners, exceptions, platforms |
| [2] | Agents > All agents > Registry | https://admin.cloud.microsoft/?#/agents/all | Status, platform, active users, total sessions, last used |
| [2] | Registry searched for one agent | https://admin.cloud.microsoft/?#/agents/all?search=CS-Grey | One row, click opens details |
| [3] | Agent details of CS-Grey Logistics IT Help Desk (Activity tab: sessions 41, run-time 0.09 hrs) | https://admin.cloud.microsoft/?#/agents/all/:/agentdetails/T_2f6780bc-8310-9923-7022-6c009c3a3e67?search=CS-Grey&agentVersion=1.0.1&multiScopeAgentId=M_07c8ef5a-c684-4a88-b975-6d5b72d11bee&agentDetailSource=AgentInventory | Details, Users, Data & tools, Security, Permissions, Activity, Connected agents |
|  | Registry sorted by active users | https://admin.cloud.microsoft/?#/agents/all?filterAction=replace&sortBy=activeUsersLastPeriod&sortOrder=desc | Overview card link |
|  | Registry sorted by exception rate | https://admin.cloud.microsoft/?#/agents/all?filterAction=replace&sortBy=exceptionRateLastPeriod&sortOrder=desc | Agents with exceptions |
|  | Agents without owners | https://admin.cloud.microsoft/?#/agents/all?filterAction=replace&statCard=ownerless | 15 agents |
| [4] | Requests | https://admin.cloud.microsoft/?#/agents/all/requested | 4 pending publish requests |
|  | Connected platforms | https://admin.cloud.microsoft/?#/agents/all/connected-platforms | 0 connections |
|  | Agent map | https://admin.cloud.microsoft/?#/agents/map | Map of connected agents |
|  | Shadow AI | https://admin.cloud.microsoft/?#/agents/shadow | |
|  | Tools | https://admin.cloud.microsoft/?#/agents/tools | 1,257 tools |
|  | Tools, all | https://admin.cloud.microsoft/?#/agents/tools/all | |
|  | Agents > Settings | https://admin.cloud.microsoft/?#/agents/settings | |
| [5] | Copilot > Cost management > Overview | https://admin.cloud.microsoft/?#/copilot/costmanagement/overview | Credits used and cost this month (0, $0.00) |
| [5] | Cost management > Configuration | https://admin.cloud.microsoft/?#/copilot/costmanagement/configuration | |
| [5] | Cost management > Consumption > Policies (spending policies) | https://admin.cloud.microsoft/?#/copilot/costmanagement/consumption/policies | All Users Policy 5,000 and Autopilot spending policy 2,500 credits |
|  | Billing accounts | https://admin.cloud.microsoft/?#/BillingAccounts | |
|  | Billing notifications | https://admin.cloud.microsoft/?#/BillingNotifications | |
|  | Classic Cost Management | https://admin.cloud.microsoft/?#/CostManagement | |
|  | Copilot > Overview | https://admin.cloud.microsoft/?#/copilot/overview | |

### Power Platform admin center

| Mark | Page | Full URL | Shows |
| --- | --- | --- | --- |
| [6] | Licensing > Copilot Studio (Copilot Credits capacity, top agents, by environment) | https://admin.powerplatform.microsoft.com/billing/licenses/copilotStudio/overview | 29.02 pay-as-you-go credits, month to date |
| [6] | Copilot Studio > all agents with credits and billed share | https://admin.powerplatform.microsoft.com/billing/licenses/agents/CopilotStudio/details | CH-Food Stock Buddy 92.54 and others |
|  | Licensing > Power Apps overview | https://admin.powerplatform.microsoft.com/billing/licenses/powerApps/overview | |
|  | Monitor > Overview | https://admin.powerplatform.microsoft.com/monitoring/overview | |

### Copilot Studio Monitor (environment Default-d92b247e-90e0-4469-a129-6a32866c0d0a)

Standard agents use `/bots/<botid>/analytics/...`, harness agents use `/agents/<id>/analytics`. The billing trend and cost distribution of a Standard agent open from "See billing" on the summary page, with no separate URL.

| Mark | Agent (type) | Page | Full URL |
| --- | --- | --- | --- |
| [6 alt] | CS-Grey Logistics IT Help Desk (Standard) | Monitor summary, with "See billing" | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Grey Logistics IT Help Desk | Sessions | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/analytics/sessions |
|  | Grey Logistics Software Licensing (Standard) | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/c63e668e-6992-44c2-aaf0-599e6aca3727/analytics/summary |
|  | Meeting Prep Buddy (harness) | Monitor | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/a795130e-5661-480a-ad79-759aa4ccaebd/analytics |
|  | Sourcing Desk (harness) | Monitor | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/d4a4675b-a1c1-4e0c-b370-b7f148b8445c/analytics |
|  | LAB-Sourcing Advisor (Standard) | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ee217048-28d6-f111-a05b-7c1e528616d5/analytics/summary |
|  | CS-Compliance Agent | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/23bdf5f8-83cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Returns Agent | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ef2c30e4-83cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Food Stock Buddy | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CH-Food Stock Buddy | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/aca221f0-21c7-45b5-bbf0-8d80d42658e5/analytics/summary |
|  | CS-Restaurant HR Manager | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d14ea3dc-72cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Business Travel Planner | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/8f9d08ee-83cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Travel Agent | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Health Advisor | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/analytics/summary |
|  | CS-Travel Expense Refund | Monitor summary | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/analytics/summary |

Only the first Standard link, the sessions link and the Meeting Prep Buddy link were opened; the other Standard links follow the same route with that agent's bot id from Dataverse, and the Sourcing Desk link follows the harness route.

### Azure portal (leftovers of the Foundry publish)

| Page | Full URL |
| --- | --- |
| Bot Services | https://portal.azure.com/#view/HubsExtension/BrowseResource/resourceType/Microsoft.BotService%2FbotServices |
| App registrations | https://portal.azure.com/#view/Microsoft_AAD_RegisteredApps/ApplicationsListBlade/quickStartType~/null/sourceType/Microsoft_AAD_IAM |

### Additions (read only, 2026-12-05 20:50)

| Page | Full URL | Note |
| --- | --- | --- |
| Agents > Tools > Registry | https://admin.cloud.microsoft/?#/agents/tools/all | Tools card of the Overview links here |
| Agents > Settings | https://admin.cloud.microsoft/?#/agents/settings | Link read from the left navigation |
| CS-Grey Logistics IT Help Desk Monitor > Use (triggers, tool use, knowledge source use) | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/analytics/summary | Same page as Summary; the "Use" cards are further down and have no own URL |
| CS-Grey Logistics IT Help Desk Monitor > Sessions | https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/analytics/sessions | Shows "0 sessions, No sessions available" for the last 7 days (28-day retention), so no session transcript URL exists; the 54 test transcripts do not appear here |
