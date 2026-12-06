# Explore the Agent Registry

Ask an admin how many agents the tenant runs and who owns them, and most can't answer without a day of emails. The agent registry answers it in one page. In this demo you read the registry from its dashboard cards down to the record of the Grey Logistics IT Help Desk agent.

What you practice here: reading an inventory from the totals down to one record, and checking a record before you trust it.

Duration: about 40 minutes.

## What you'll build

- A registry view filtered by publisher type and platform
- The record of the Grey Logistics IT Help Desk agent with its Entra Agent ID
- A note of where the registry and Copilot Studio disagree about the agent's owner

## Prerequisites

- An admin role that opens **Agents** in the Microsoft 365 admin center
- The Grey Logistics IT Help Desk agent published in the class tenant, with **See agent in Microsoft 365** chosen by its maker

## Exercise 1: Read the totals

The dashboard cards are the registry's summary. Read them before you look at any single agent.

1. Open the [Microsoft 365 admin center](https://admin.microsoft.com).
2. Select **Agents** > **All agents** > **Registry**.
3. Note the counts on **Total agents**, **Agents at risk** and **Agents without owners**.

Expected: three cards with the tenant's totals; in the class tenant on 2026-11-21 they read 545 agents and 15 without owners. The list below them stays empty until you search or filter.

## Exercise 2: Sort by who built it

**Publisher type** tells you who built an agent and who governs it.

1. Open the **Publisher type** filter and select **Your users**, then read the count.
2. Repeat for **Your org**, **Microsoft** and **Third party**.

Expected: one count per publisher type. Agents your makers shared sit under **Your users**.

## Exercise 3: Find one agent

1. Clear the filter and search:

```text
Grey Logistics IT Help Desk
```

2. Filter **Platform** to Copilot Studio.

Expected: two results, CS-Grey Logistics IT Help Desk and GH-Grey Logistics IT Help Desk, one per harness.

> **Tip:** The other platforms work the same way: Agent Builder in Microsoft 365 Copilot, Microsoft Foundry, SharePoint, Microsoft 365 Agents Toolkit and Other.

## Exercise 4: Read the agent's record

1. Open CS-Grey Logistics IT Help Desk.
2. Open the **Details** tab and copy the Entra Agent ID from **Overview** or **Identity**.
3. Note the **Owner** the registry shows.

Expected: the agent's publisher, platform and channels, and an Entra Agent ID you use again in Name an Owner and Sponsors for Every Agent.

## Exercise 5: Compare with Copilot Studio

1. Open the same agent in [Copilot Studio](https://copilotstudio.microsoft.com) and note who it lists as owner.
2. Back in the registry, select the **Agents without owners** card and check whether the agent is on it.

Expected: Copilot Studio names the maker, while the registry's **Owner** column can show a dash. Write down which one you trust and why before you act on the card in topic 3.

## Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| The list is empty | The registry shows agents only after a search or filter | Search by name or set a filter |
| The help desk agent isn't found | Its maker published it without **See agent in Microsoft 365** | Ask the maker to choose it, then search again |
| A card count doesn't change after an action | The cards refresh with a delay | Refresh the page after a few minutes |

## Summary

You read the tenant's agent inventory from its totals down to one record. You can now:

- Find any agent in the registry by name, publisher type and platform
- Read an agent's Entra Agent ID in its **Details** tab
- Check an owner in two places before you trust the card

Next, give the agent an owner and sponsors in Assign an Owner and a Sponsor.
