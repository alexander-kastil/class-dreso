# Azure facts for the maintaining demos

Subscription: Visual Studio Enterprise Subscription `cd091145-5ea2-4703-ba5d-41063b1d4308`, tenant `d92b247e-90e0-4469-a129-6a32866c0d0a`.
Range: 2026-12-03 to 2026-12-05. As-of: 2026-12-05, read with the Azure CLI. Cost data lags 8 to 24 hours.

Every resource created since Thursday was created on 2026-12-05 (17:02 to 18:51 UTC), so Cost Management has billed none of them yet. A `0 billed` below means "no cost row yet", not "free".

## Cost to date and run-rate

Run-rate = list price from the public Azure retail prices API (EUR) x 730 hours; usage-based resources have no fixed base price.

| Resource group | Resource | Created (UTC) | Cost to date | Currency | Monthly run-rate | Source | As-of |
| --- | --- | --- | --- | --- | --- | --- | --- |
| rg-foundry-iq-demo | aurora-iq-search-kast (Search Basic, swedencentral) | 2026-12-05 17:03 | no cost row yet | EUR | 67.23 (0.0921 per hour) | Cost query, retail prices | 2026-12-05 |
| rg-foundry-iq-demo | auroraiqdemo19400 (storage, Standard_LRS) | 2026-12-05 17:02 | no cost row yet | EUR | usage-based, cents | Cost query | 2026-12-05 |
| rg-cowork-copilot-studio | acrcoworkcopilot (ACR Basic) | 2026-12-05 18:33 | no cost row yet | EUR | 4.62 (0.1519 per day) plus storage 0.0912 per GB | Cost query, retail prices | 2026-12-05 |
| rg-cowork-copilot-studio | law-cowork-copilot (Log Analytics) | 2026-12-05 18:34 | no cost row yet | EUR | usage-based, per GB ingested | Cost query | 2026-12-05 |
| rg-cowork-copilot-studio | cae-cowork-copilot (Container Apps env) | 2026-12-05 18:35 | no cost row yet | EUR | no base fee (consumption) | Cost query | 2026-12-05 |
| rg-cowork-copilot-studio | id-hr-a2a-agent (managed identity) | 2026-12-05 18:51 | no cost row yet | EUR | 0 | Resource list | 2026-12-05 |
| rg-copilot-studio | lab-hr-service (function app) | 2026-12-05 18:39 | no cost row yet | EUR | 0 extra, runs on plan-copilot-studio | Cost query | 2026-12-05 |
| rg-copilot-studio | lab-hr-service (Application Insights) | 2026-12-05 18:39 | no cost row yet | EUR | usage-based, per GB ingested | Cost query | 2026-12-05 |
| rg-copilot-studio | lab-food-catalog-service (web app) | 2026-12-05 18:45 | no cost row yet | EUR | 0 extra, runs on plan-copilot-studio | Cost query | 2026-12-05 |
| rg-copilot-studio | lab-food-shop (static web app, Free) | 2026-12-05 18:50 | no cost row yet | EUR | 0 | Cost query | 2026-12-05 |
| rg-copilot-studio | labhrservicest01 (storage) | 2026-12-05 18:34 | no cost row yet | EUR | usage-based, cents | Cost query | 2026-12-05 |
| rg-copilot-studio | plan-copilot-studio (B1, existing since 2026-11-12) | 2026-11-12 | 0.8578 | EUR | existing plan, not new | Cost query | 2026-12-05 |
| rg-copilot-studio | food-catalog-mcp-apps, lab-food-catalog-api, lab-human-resource-mcp (existing sites) | 2026-11-12/13 | 0.0000 | EUR | existing, not new | Cost query | 2026-12-05 |
| rg-integrations | check-hr-market-researcher13115 (Azure Bot Service, S1, from the Teams publish) | 2026-12-05 18:36 | no cost row yet | EUR | 0 base; premium channels 0.4558 to 0.5697 per 1,000 messages, standard channels free | Cost query, retail prices | 2026-12-05 |
| rg-integrations | integrations (Foundry account, S0, existing since 2026-11-11) | 2026-11-11 | no cost row yet | EUR | usage-based, see model usage | Cost query | 2026-12-05 |

Billed total for the four resource groups since 2026-12-03: 0.8578 EUR (all of it `plan-copilot-studio`). Fixed monthly run-rate of what is new: about 71.85 EUR (Search 67.23 + ACR 4.62), everything else usage-based or free.

## Foundry model usage, 2026-12-03 to 2026-12-05

Account `integrations`, metrics ProcessedPromptTokens, GeneratedTokens, ModelRequests and FoundryModelEstimatedCost; all of it fell on 2026-12-05 (the two days before show 0). Estimated cost is the metric's own figure, the currency is not stated by the metric, and it is not a billed amount.

| Deployment | ProcessedPromptTokens | GeneratedTokens | Requests | Estimated cost | Source | As-of |
| --- | --- | --- | --- | --- | --- | --- |
| gpt-5-mini | 10,214 | 8,164 | 13 | 0.0189 | az monitor metrics list | 2026-12-05 |
| gpt-4.1 | 6,820 | 302 | 9 | 0.0161 | az monitor metrics list | 2026-12-05 |
| text-embedding-3-small | 1,059 | 0 | 30 | 0.00002 | az monitor metrics list | 2026-12-05 |
| gpt-5.4-mini (also used, not in the brief) | 55,237 | 9,636 | 6 | 0.0709 | az monitor metrics list | 2026-12-05 |

The three requested deployments add up to 18,093 prompt and 8,466 generated tokens. All four deployments together: 73,330 prompt, 18,102 generated, estimated cost 0.1058. Deployments `gpt-5.4` and `gpt-5.5` show no usage. The two agents `grey-logistics-device-specialist` and `social-profiler-class` are not Azure resources of their own; their cost is the model usage above.

## Where each figure is monitored

Cost analysis, scoped to a resource group. Open the link, then Browse all views, Cost by resource; set the date range to Custom, 2026-12-03 to today. The scope is in the link, the date range is not (the portal has no stable URL parameter for it).

| Scope | Link |
| --- | --- |
| rg-foundry-iq-demo | https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-foundry-iq-demo |
| rg-cowork-copilot-studio | https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-cowork-copilot-studio |
| rg-copilot-studio | https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-copilot-studio |
| rg-integrations | https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308%2FresourceGroups%2Frg-integrations |
| Whole subscription | https://portal.azure.com/#view/Microsoft_Azure_CostManagement/Menu/~/costanalysis/scope/%2Fsubscriptions%2Fcd091145-5ea2-4703-ba5d-41063b1d4308 |

Foundry account metrics (add ProcessedPromptTokens and GeneratedTokens, then Apply splitting by ModelDeploymentName):
https://portal.azure.com/#@d92b247e-90e0-4469-a129-6a32866c0d0a/resource/subscriptions/cd091145-5ea2-4703-ba5d-41063b1d4308/resourceGroups/rg-integrations/providers/Microsoft.CognitiveServices/accounts/integrations/metrics

Click path: Azure portal, Cost Management, Cost analysis, Scope, pick the resource group, Browse all views, Cost by resource. Foundry: Azure portal, resource group rg-integrations, `integrations`, Monitoring, Metrics.

The resource group and account names in these links match the live resources. The links themselves were not opened in a browser.
