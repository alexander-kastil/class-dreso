# Ground an Agent in the Hosted Foundry IQ Knowledge Base

**Requirements & Setup:** [Copilot Credits](../../../setup/08-tenant-credit-setup.md) · [Foundry IQ knowledge base](../../../setup/foundry-iq-knowledge-base.md) · [Permissions](../../../setup/permissions.md)

This lab runs against a Foundry IQ knowledge base already built for the class. It holds the Aurora Provisions sourcing policy SP-14 and the supplier incident log, the same pair of documents the deep reasoning lab uses. The canteen buys its tea through Aurora Provisions, and before the next order the team wants to know which suppliers the policy still allows. A sourcing team would own a knowledge base like this one and tune its retrieval; your agent reuses it as one tool and nobody rebuilds it in Copilot Studio.

You connect the knowledge base to Food Stock Buddy, the Microsoft Copilot harness agent from [Show MCP App Views from the Hosted Food Catalog](../07-mcp-apps/lab-01-show-mcp-app-views-copilot.md), with your own Microsoft Entra identity, describe the tool so the agent picks it over Work IQ, and read in the activity trace which tool answered each question.

**Estimated time:** 25 minutes

## What you will learn

- How to add a Foundry IQ knowledge base to a Microsoft Copilot harness agent
- How a connection with your own identity decides what the agent may read
- How the instructions make the agent choose between Foundry IQ and Work IQ
- How to tell from the activity trace which source an answer came from

## Prerequisites

- A Microsoft 365 tenant and a Power Platform environment with Copilot Studio, in an environment that is not a Dataverse for Teams environment.
- Your own environment: select the environment name at the bottom of the left navigation (**Switch environment**) and check that **Current environment** shows the environment named after your account. Work through the whole lab in it.
- **Food Stock Buddy** from [Show MCP App Views from the Hosted Food Catalog](../07-mcp-apps/lab-01-show-mcp-app-views-copilot.md), in your own environment.
- Read access to the class knowledge base, which your account has through the class setup in [Foundry IQ Knowledge Base for the Microsoft IQ Lab](../../../setup/foundry-iq-knowledge-base.md).

Your trainer shares the endpoint of the class search service in this form:

```text
https://<search-service>.search.windows.net
```

The knowledge base is named `aurora-sourcing-kb`. The source documents are in this repository under [lab-01-supplier-recommendation-standard](../../04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard) if you want to read them.

---

## Exercise 1: Prepare Food Stock Buddy

### Step 1: Open it

Open [Copilot Studio](https://copilotstudio.microsoft.com), switch to your own environment, and open **Food Stock Buddy** from **Agents**. It runs on the Microsoft Copilot harness, the only kind that offers Foundry IQ as a tool, and it already reaches the Food Catalog MCP server.

### Step 2: Extend the instructions

Add these lines at the end of the agent's instructions and save:

```text
- For questions about suppliers, eligibility rules and incidents, use the Aurora sourcing knowledge base. Name the rule number or incident ID you used.
- For the user's own mail, meetings and files, use Work IQ.
- Say so when neither the catalog, the knowledge base nor Work IQ holds the answer.
```

Notice that the agent now has three places to look: the Food Catalog server, the knowledge base you add next, and Work IQ, which is on every Copilot harness agent by default. The instructions split the work between them.

---

## Exercise 2: Connect the knowledge base

### Step 1: Create the connection

On the **Build** tab, select **Tools** in the components panel. In the **Add a tool** dialog, search for `Foundry IQ`, open **Azure - Foundry IQ**, then **Foundry IQ Knowledge Retrieval MCP**. Under **Choose a connection**, select **Create new connection** and fill it in:

| Field | Value |
|-------|-------|
| Authentication type | **Microsoft Entra ID Integrated** (the default is API key) |
| Foundry IQ Search Service endpoint | The endpoint your trainer shared |

Select **Create** and pick your account in the Microsoft sign-in window.

Expected: the connection is created and the **Configure the server** page opens.

### Step 2: Add the knowledge base

On **Configure the server**, wait about 10 seconds until the **Knowledge Base Name** list fills, select `aurora-sourcing-kb`, then **Add**.

Expected: the **Tools** section of the **Build** tab shows the Foundry IQ connection next to Work IQ and the Food Catalog server. With **Microsoft Entra ID Integrated** every search runs as the signed-in user, so a colleague without read access gets no results from the same agent.

---

## Exercise 3: See what tells the two document tools apart

The agent now has two tools that read documents: Work IQ over your files and mail, and the knowledge base. The Foundry IQ tool has no name or description field of its own, so the agent's instructions from Exercise 1 and the knowledge base's retrieval instructions are what send policy and incident questions to it.

### Step 1: Open the tool

Select **Foundry IQ Knowledge Retrieval MCP** in the **Tools** section and read the **Edit tool** dialog: **Connection**, **Tools** with `knowledge_base_retrieve`, **Inputs** and **Tool permissions**. Select **Cancel**.

Expected: the dialog lists `knowledge_base_retrieve` under **Tools** and offers no name or description to change.

---

## Exercise 4: Ask a policy question

### Step 1: Ask about one rule

Open the **Preview** chat and send:

```text
How much of the 12,000 cases may one supplier get at most, and where must the second supplier be based?
```

If the chat asks to allow the connection, select **Allow**.

Expected: at most 60 percent, which is 7,200 cases, under R5, and the secondary supplier must be based in a different region than the primary under R6.

### Step 2: Read the trace

Open the activity trace of the answer.

Expected: the trace shows the Foundry IQ retrieval step and the items it returned from the policy, and no Work IQ call.

---

## Exercise 5: Ask a question that needs both documents

### Step 1: Combine policy and incidents

Send:

```text
Which suppliers are ineligible because of an open incident, and under which rule? Is any open incident not disqualifying?
```

Expected: Harbor Leaf Trading (INC-2214, critical, open) and Lowfield Commodity Group (INC-2231, major, open) are ineligible under R3; Kestrel Highland Tea's open incident INC-2247 is minor and does not disqualify it. Meridian Tea Co.'s major incident is closed, so it does not count either.

### Step 2: Check the sources

Open the activity trace again.

Expected: the Foundry IQ step returned items from both the policy and the incident log. The knowledge base planned the search across both documents, so the rule and the facts arrive in one answer.

---

## Exercise 6: Find the boundary

### Step 1: Ask about the scorecard

Send:

```text
What is Meridian Tea Co.'s on-time delivery rate?
```

Expected: the agent says the knowledge base does not hold the figure and names the policy threshold of 95.0 percent from R2 at most. The scorecard is a business system the agent would reach with a tool, or through Fabric IQ if it were a semantic model in Fabric.

### Step 2: Ask about your own work

Send:

```text
Did I get any mail about suppliers this week?
```

Expected: the trace shows a Work IQ call and no Foundry IQ step, because the question is about your own mail. The answer depends on your mailbox; an empty result is fine.

---

## Troubleshooting

| Symptom | Cause |
|---------|-------|
| **Foundry IQ** is missing in **Add a tool** | The agent runs on the Standard harness; Food Stock Buddy was created from the home page cards, which use the Microsoft Copilot harness |
| `aurora-sourcing-kb` is not in the list | The list takes about 10 seconds to fill; if it stays empty, your account has no read access yet or the role assignment is still propagating, so ask your trainer and retry after a few minutes |
| The connection fails at **Create** | The endpoint is incomplete; it starts with `https://` and ends with `.search.windows.net` |
| The policy question goes to Work IQ | The agent's instructions don't name the knowledge base; check the instructions from Exercise 1 and start a new conversation |
| Adding a second Foundry IQ connection fails | An agent has one Foundry IQ connection; remove the first one with **x** |

## Knowledge source or Foundry IQ

| | Uploaded knowledge source | Foundry IQ knowledge base |
|---|---------------------------|---------------------------|
| Who owns the content | The agent's maker | The team that built the knowledge base |
| Where retrieval is tuned | In the agent | In Foundry, by the knowledge base owner |
| How many agents reuse it | One | Every agent that connects |
| Whose access the search uses | The agent's sources and settings | The connection's authentication type, here your own identity |

## Reference

- [Connect to Foundry IQ from an agent (Microsoft Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/foundry-iq-connect)
- [What is Foundry IQ?](https://learn.microsoft.com/azure/foundry/agents/concepts/what-is-foundry-iq)
- [Connect agents to Microsoft IQ in Microsoft Copilot Studio (Microsoft Copilot)](https://learn.microsoft.com/training/modules/connect-agents-microsoft-iq-github-copilot/)
