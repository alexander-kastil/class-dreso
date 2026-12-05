# Find What the Agent Estate Costs in Agent 365

Between Thursday 3 December and Saturday 5 December 2026 the class agents were rebuilt: three new Copilot Studio agents, two new Foundry agents, a help desk that grew from two demos to sixteen, and new Azure resources behind them. Someone will ask what that cost and who can see it. In this demo you open the figures where Microsoft keeps them and find out which page answers which question, and which question no single page answers.

What you practice here: reading the Agent 365 registry and an agent's activity, the Cost management page of the Microsoft 365 admin center, the Copilot Credits report of the Power Platform admin center, and Azure Cost analysis, each with a direct link.

Duration: about 10 minutes.

## The refactor in figures

As of Saturday 5 December 2026, about 20:45. On the day of the class the figures are higher; read them live from the links below.

| What | Figure | Where it comes from |
| --- | --- | --- |
| Copilot Studio agents created | 3: Meeting Prep Buddy, Sourcing Desk, Grey Logistics Software Licensing | Agent 365 registry |
| Foundry agents created | 2: grey-logistics-device-specialist, social-profiler-class | Agent 365 registry (platform Microsoft Foundry) |
| Conversation transcripts since 3 Dec | 115 in total, 54 of them on CS-Grey Logistics IT Help Desk | Dataverse table `conversationtranscript`, test chats included |
| Sessions of CS-Grey Logistics IT Help Desk | 41 (cumulative), 1 active user, 0.09 hours run-time | Agent 365 > agent details > **Activity** |
| Production runs of CS-Grey Logistics IT Help Desk | 2, 100% success, 0 credits | Copilot Studio **Monitor**, published channels only |
| Copilot Credits, pay-as-you-go | 29.02 month to date, refreshed 4 Dec | Power Platform admin center > Licensing > Copilot Studio |
| Copilot Credits per agent (top) | CH-Food Stock Buddy 92.54, Onboarding Buddy 54.74, Health Agent v2 5.97 | Power Platform admin center > agents list |
| Credits in Microsoft 365 Cost management | 0, $0.00 | Microsoft 365 admin center > Copilot > Cost management |
| Azure billed since 3 Dec | 0.86 EUR, all for the App Service plan that already existed; the resources created on 5 Dec have no cost row yet | Azure Cost analysis per resource group |
| New Azure run-rate (list price) | 71.85 EUR a month fixed: Azure AI Search Basic 67.23 EUR, container registry 4.62 EUR; the rest is usage-based or free | Azure public price list |
| Foundry model tokens on 5 Dec | gpt-5.4-mini 55,237 prompt and 9,636 generated, gpt-5-mini 10,214 and 8,164, gpt-4.1 6,820 and 302, text-embedding-3-small 1,059 prompt | Foundry account metrics |

Three things stand out. The 54 test chats on the help desk appear in Dataverse and in the registry's session count, but not on the agent's **Monitor** page, which counts published channels only. The Power Platform report lags by about a day, so Saturday's work is not in it yet, and its agent list (99.16) does not add up to its own summary (29.02). And the Microsoft 365 Cost management page shows 0 because it governs Microsoft 365 Copilot spending policies, not the pay-as-you-go credits of Copilot Studio agents. On the Azure side, resources created today show no cost until the next billing refresh, so the run-rate is the figure to quote.

## Prerequisites

- A Global Administrator, AI Administrator or Global Reader account for the Microsoft 365 admin center, and Power Platform administrator rights for the Power Platform admin center.
- Read access to the Azure subscription for Cost analysis.
- Sign in to all three admin centers before you start, so every link below opens directly.

## Exercise 1: Read the estate at a glance

The Overview answers how many agents there are and which ones need an admin's attention.

1. Open [Agents > Overview](https://admin.cloud.microsoft/?#/agents/overview).

Expected: the cards show the agent count (625 on 5 December), active users, agent run-time, pending requests (4), agents without owners (15), agents with exceptions and the platform split (Copilot Studio 75, Microsoft Foundry 12). The trending list names the agents built this week.

## Exercise 2: Follow one agent from the registry to its activity

The registry lists every agent with its status, platform, users and sessions; the details panel adds the activity over time.

1. Open the [registry filtered on CS-Grey](https://admin.cloud.microsoft/?#/agents/all?search=CS-Grey) and select the row **CS-Grey Logistics IT Help Desk**.
2. Select the **Activity** tab.
3. Open the full [registry](https://admin.cloud.microsoft/?#/agents/all) and find Meeting Prep Buddy and Sourcing Desk.

Expected: the help desk shows status Available, platform Copilot Studio, 1 active user and 41 sessions; **Activity** shows sessions, run-time 0.09 hours and exceptions, but no credit or cost figure. Meeting Prep Buddy and Sourcing Desk show status Draft, because they were never published. The Foundry agents appear with platform Microsoft Foundry.

## Exercise 3: See what waits for approval

A maker's publish to the whole organization lands here before users can find the agent.

1. Open [Requests](https://admin.cloud.microsoft/?#/agents/all/requested).

Expected: four requests in **Pending review**, among them Publish-Agent from 3 December 2026. An agent published to **Just you** creates no request.

## Exercise 4: Find the credits

Two admin centers hold credit figures, and they answer different questions.

1. Open [Copilot > Cost management](https://admin.cloud.microsoft/?#/copilot/costmanagement/overview), then the [spending policies](https://admin.cloud.microsoft/?#/copilot/costmanagement/consumption/policies).
2. Open the Power Platform admin center [Copilot Studio credits overview](https://admin.powerplatform.microsoft.com/billing/licenses/copilotStudio/overview), then the [per-agent list](https://admin.powerplatform.microsoft.com/billing/licenses/agents/CopilotStudio/details).
3. Open the help desk's [Monitor summary](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/analytics/summary) and select **See billing**.

Expected: Cost management shows 0 credits and $0.00 this month, with the spending policies All Users Policy (5,000 credits) and Autopilot spending policy (2,500 credits). The Power Platform report shows 29.02 pay-as-you-go credits month to date and the agents that used them, refreshed a day behind. The help desk's billing view shows the credits of its published runs only.

## Exercise 5: Find the Azure side

Foundry models, AI Search, storage and the hosted class services bill in Azure, not in Copilot Credits.

1. Open Cost analysis for [rg-cowork-copilot-studio](https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-cowork-copilot-studio), select **Browse all views** > **Cost by resource**, and set the date range to **Custom**, 3 December 2026 to today.
2. Open the Foundry account's [metrics](https://portal.azure.com/#@d92b247e-90e0-4469-a129-6a32866c0d0a/resource/subscriptions/cd091145-5ea2-4703-ba5d-41063b1d4308/resourceGroups/rg-integrations/providers/Microsoft.CognitiveServices/accounts/integrations/metrics) and chart the processed prompt tokens and generated tokens.

Expected: the resource group shows its cost by resource for the period, and the metrics chart shows the token use of the Foundry agents. Cost data lags by 8 to 24 hours. Each Azure page takes 20 to 25 seconds to load, so the other resource groups stay outside the 10 minutes: [rg-copilot-studio](https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-copilot-studio) and [rg-integrations](https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-integrations).

## Where each figure lives

| Question | Page |
| --- | --- |
| How many agents, which need attention | Agent 365 Overview |
| Who uses one agent, how often | Agent 365 registry > agent details > Activity |
| What waits for approval | Agent 365 Requests |
| Budgets for Microsoft 365 Copilot users | Microsoft 365 admin center > Copilot > Cost management |
| Copilot Credits of Copilot Studio agents | Power Platform admin center > Licensing > Copilot Studio |
| Credits of one agent's published runs | Copilot Studio > agent > Monitor > See billing |
| Azure, Foundry and hosted services | Azure Cost analysis and the Foundry metrics |

## Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| A link opens the admin center home instead of the page | You were not signed in when you opened it | Sign in, then open the link again |
| Today's credits are missing in the Power Platform report | The report refreshes about once a day | Show the previous day's figures and the refresh time |
| An agent's Monitor shows 0 although people tested it | Test-pane and Preview chats are not counted | Publish the agent and use a channel, or read the transcripts |
| Cost analysis opens with "You haven't opened any views lately" | No view is selected yet | Select **Browse all views** > **Cost by resource**, then set **Custom** dates; allow up to a day for new costs |
