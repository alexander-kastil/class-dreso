# Build a Foundry IQ Knowledge Base and Connect It to an Agent

![Two Aurora Provisions documents in the Blob container aurora-sourcing are indexed into the Foundry IQ knowledge base aurora-sourcing-kb on Azure AI Search, which the Copilot Studio agent Sourcing Desk reaches as its one Foundry IQ tool next to Work IQ, to name Harbor Leaf Trading and Lowfield Commodity Group as ineligible under R3 and to say the on-time delivery figures are not in the knowledge base.](_images/foundry-iq-knowledge-base-overview.svg)

A sourcing team keeps its policy in one document and its incident log in another, and every question about a supplier needs both. An agent that answers from one file at a time says a supplier is eligible while its open recall sits in the other file. In this demo the documents become one Foundry IQ knowledge base that plans the search across both, and a Copilot Studio agent uses it as a tool.

What you practice here: building a knowledge base in the Foundry portal, connecting it to a Microsoft Copilot harness agent, describing the tool so the agent picks it, and reading the retrieval step in the activity trace.

Duration: about 25 minutes.

## What you'll build

- A Blob container with the Aurora Provisions sourcing policy SP-14 and the supplier incident log.
- A Foundry IQ knowledge base named `aurora-sourcing-kb` over that container.
- A Microsoft Copilot harness agent named Sourcing Desk with the knowledge base as its Foundry IQ tool.
- An answer that combines a policy rule with the incident log, and a question the knowledge base cannot answer.

## Prerequisites

- An Azure subscription where you can create a storage account and an Azure AI Search service in a region that supports agentic retrieval, and a Foundry project in the [Foundry portal](https://ai.azure.com) with the **New Foundry** toggle on.
- The two files [sourcing-policy.docx](../../../labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard/sourcing-policy.docx) and [supplier-incidents.docx](../../../labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard/supplier-incidents.docx) from the deep reasoning lab, downloaded to the presenter machine.
- A Copilot Studio environment with Copilot Credits for Microsoft Copilot harness agents, as described in [Copilot Credits for Microsoft Copilot harness agents and Work IQ](../../../setup/08-tenant-credit-setup.md).

## Exercise 1: Put the sourcing pack into Blob Storage

A knowledge base indexes content where it already lives. The two documents go into one container, so the knowledge source has a single place to read from.

1. In the [Azure portal](https://portal.azure.com), open a storage account or create one with default settings.
2. Under **Data storage** > **Containers**, create a container named `aurora-sourcing`.
3. Open the container, select **Upload**, and upload `sourcing-policy.docx` and `supplier-incidents.docx`.

Expected: the container lists the two files.

## Exercise 2: Build the knowledge base in Foundry

The knowledge base is the asset the sourcing team would own: its sources, its retrieval settings and its search service. You build it once, and every agent that connects reuses it.

1. In the [Foundry portal](https://ai.azure.com), open the project and select **Build** > **Knowledge**.
2. Connect an Azure AI Search service that supports agentic retrieval, or create one from the same page.
3. Create a knowledge base named `aurora-sourcing-kb` and add one knowledge source of the type Azure Blob Storage that points at the container `aurora-sourcing`.
4. Add these retrieval instructions to the knowledge base:

```text
The content is the Aurora Provisions sourcing policy SP-14 for the 2026 organic green tea contract and the supplier incident log. Prefer the policy for rules and the incident log for severity and status. Quote rule numbers such as R3 and incident IDs such as INC-2214.
```

Expected: the knowledge base shows one knowledge source; once indexing finishes, the source reports the two documents as processed.

> **Note:** Indexing runs in the background and can take a few minutes. Start Exercise 3 meanwhile.

## Exercise 3: Connect the knowledge base to a Copilot harness agent

Copilot Studio reaches the knowledge base as a tool. The connection decides whose access the search runs with; for a presenter sandbox the search service's own key is the quickest.

1. Open [Copilot Studio](https://copilotstudio.microsoft.com) and create an agent from the cards above **Other ways to build**, so it runs on the Microsoft Copilot harness. Name it `Sourcing Desk`.
2. Add these instructions:

```text
You answer questions from the Aurora Provisions sourcing team about policy SP-14 and the supplier incident log. Use the Aurora sourcing knowledge base for every answer about rules, suppliers or incidents. Name the rule number or incident ID you used, and say so when the knowledge base does not hold the answer.
```

3. In the [Azure portal](https://portal.azure.com), open the search service, select **Settings** > **Keys**, and copy the URL from **Overview** and the **Primary admin key**.
4. Back in Copilot Studio, on the **Build** tab, select **Tools**, then **Foundry IQ** in the **Add a tool** dialog, and **Create new connection**.
5. Set **Authentication type** to **API key**, paste the endpoint and the key, select **Create**, then **Next**.
6. Select `aurora-sourcing-kb`, then **Add to agent**, then **Save**.

Expected: the **Tools** section of the **Build** tab lists **Foundry IQ Knowledge Retrieval MCP** next to Work IQ.

> **Note:** An admin key opens the whole search service. Keep it to a sandbox; the lab connects with each learner's own Microsoft Entra identity instead.

## Exercise 4: See what tells the two document tools apart

The agent now has two tools that both read documents: Work IQ over the user's files and mail, and the knowledge base. The Foundry IQ tool has no name or description field of its own, so the agent's instructions from Exercise 3 and the knowledge base's retrieval instructions from Exercise 2 are what send rule, supplier and incident questions to it.

1. Select **Foundry IQ Knowledge Retrieval MCP** in the **Tools** section.
2. Read the **Edit tool** dialog: **Connection**, **Tools** with `knowledge_base_retrieve`, **Inputs** and **Tool permissions**.
3. Select **Cancel**.

Expected: the dialog lists `knowledge_base_retrieve` under **Tools** and offers no name or description to change.

## Exercise 5: Ask a question that needs both documents

This is the question a single-file answer gets wrong: the rule is in the policy, the facts are in the incident log.

1. In the **Preview** chat, send:

```text
Which suppliers are ineligible because of an open incident, and under which rule? Is any open incident not disqualifying?
```

2. If the chat asks to allow the connection, select **Allow**.
3. Open the activity trace of the answer.

Expected: the answer names Harbor Leaf Trading (INC-2214, critical, open) and Lowfield Commodity Group (INC-2231, major, open) as ineligible under R3, and says that Kestrel Highland Tea's open incident INC-2247 is minor and does not disqualify it. The trace shows the Foundry IQ retrieval step with items from both documents.

## Exercise 6: Ask what the knowledge base does not hold

A knowledge base answers from its content and nothing else. A question about the scorecard shows the boundary, and the boundary tells you which integration the agent would need next.

1. Send:

```text
What is Meridian Tea Co.'s on-time delivery rate?
```

Expected: the agent says the knowledge base does not hold that figure; the policy only sets the threshold of 95.0 percent in R2. The figures live in the scorecard, a business system the agent would reach with a tool or, as a semantic model, through Fabric IQ.

## Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| The agent has no Foundry IQ entry under **Add a tool** | The agent runs on the Standard harness | Create the agent from the home page cards |
| `aurora-sourcing-kb` is missing from the list | The connection points at another search service, or the knowledge base is not saved | Check the endpoint against the search service **Overview** |
| The answer names no incidents | Indexing has not finished | Wait until the knowledge source reports both documents, then ask again |
| The trace shows Work IQ instead of Foundry IQ | The instructions do not name the knowledge base | Use the instructions from Exercise 3 and start a new conversation |
| The knowledge base list stays empty when you add the tool | The picker takes about 10 seconds to load; typing the name by hand does not work | Wait for the list to fill |
| A second Foundry IQ connection fails | An agent has one Foundry IQ connection | Remove the first one with **x** before adding another |

## Summary

You turned two documents into a knowledge base a team can own and connected it to an agent as one tool. You can now:

- Build a Foundry IQ knowledge base over a Blob container in the Foundry portal
- Connect it to a Microsoft Copilot harness agent and pick the authentication type
- Send the questions the knowledge base owns to it with the agent's instructions, next to Work IQ
- Read the retrieval step in the trace and spot a question that needs another integration

The learners connect the same kind of knowledge base with their own identity in [Ground an Agent in the Hosted Foundry IQ Knowledge Base](../../../labs/03-tools/10-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq-copilot.md).
