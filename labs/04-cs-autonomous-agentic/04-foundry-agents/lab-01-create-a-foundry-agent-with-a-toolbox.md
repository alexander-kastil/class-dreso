# Build an HR Market Researcher with a Toolbox in Microsoft Foundry

**Requirements & Setup:** [Foundry project](../../../setup/foundry-project.md) · [Permissions](../../../setup/permissions.md)

The HR Agent answers from the company's own documents, candidates and employees. When a recruiter asks what the market pays for a role, the answer lives outside the company, on the public web, and it needs a little arithmetic on top. In this lab you build that specialist as a prompt agent in Microsoft Foundry, give it web search, and put a calculation tool into a toolbox that other agents could share.

The next lab connects this agent to your HR Agent in Copilot Studio, so the HR team keeps one front door.

**Estimated time:** 20 minutes

## What you will learn

- How to create a prompt agent in the Foundry portal and test it in the playground
- How to add a built-in tool (web search) to an agent
- How to create a toolbox, put a tool into it, and attach it to an agent
- How a toolbox version becomes the default that every attached agent uses

## Prerequisites

- Access to the class Foundry project in the [Foundry portal](https://ai.azure.com) with the **New Foundry** toggle on, as set up in [Foundry Project for the Foundry Agent Labs](../../../setup/foundry-project.md).
- Your account number from your class account, for example `01` for `copilot-studio-01`. Agent and toolbox names must be unique in the shared project, so every name in this lab ends with it.

---

## Exercise 1: Create the agent

### Step 1: Create it

In the Foundry portal, open the class project and select **Build** > **Agents** > **New agent** > **Build an agent**. Enter the name below with your own number, keep the interaction mode **Text**, and select **Create**. Leave **Use the Microsoft Copilot harness** off.

```text
hr-market-researcher-01
```

Expected: the agent's **Playground** opens, with **Model**, **Instructions**, **Tools** and **Knowledge** on the left and a chat on the right.

### Step 2: Set model and instructions

Under **Model**, select the class deployment `gpt-5-mini`. Paste these instructions:

```text
You research the job market for the HR team of Grey Logistics.
- Use web search for salary ranges, demand and typical requirements of a role in a given city or country.
- Name the sources you used and the year the figures refer to.
- When the user asks for a calculation, use the calculation tool and show the numbers you used.
- Answer in at most six short bullets. Say so when the web gives no reliable figures.
```

Notice that the agent's name is permanent: you can't change it after you create the agent.

---

## Exercise 2: Give it web search

### Step 1: Add the tool

Under **Tools**, select **Add** > **Add tools**, open the **Configured** tab, select **Web search** and **Add tool**. Keep **Search the web with Bing Search** selected, select **Add**, then **Save and start new chat**.

Expected: **Web search** appears under **Tools**, and a new agent version is saved.

> **Note:** Web search costs extra beyond the model, and the query leaves the Azure compliance boundary. Keep company data out of the questions.

### Step 2: Ask a market question

In the playground chat, send:

```text
What is the typical annual gross salary range for a logistics dispatcher in Vienna, Austria?
```

Expected: a short answer with a salary range, the year of the figures and the web sources it used.

---

## Exercise 3: Put a tool into a toolbox

A toolbox holds tools once, behind one endpoint, so several agents use the same configuration. You add a calculation tool to a new toolbox and attach it to your agent.

### Step 1: Create the toolbox

In the **Tools** section, select **Add a toolbox** > **Create a toolbox**. Under **Basic info**, enter:

| Field | Value |
|-------|-------|
| Name | `hr-toolbox-01` with your own number |
| Description | `Shared calculation tools for the HR team: medians, ranges and offer bands from salary figures.` |

### Step 2: Add the tool and publish

Under **Included**, select **Add** > **Add tool**, pick **Code interpreter**, and give it this description:

```text
Calculates medians, ranges and offer bands from salary figures that the agent found.
```

Select **Add**, then **Publish**.

Expected: the toolbox is published as version 1, which becomes its default version, and Foundry attaches it to your agent. It shows under **Tools** next to **Web search**.

### Step 3: Save the agent

Select **Save** for the agent.

Expected: a new agent version that carries the toolbox. Every agent attached to `hr-toolbox-01` uses its default version, so a later toolbox version reaches them once you promote it, without changing the agents.

---

## Exercise 4: Use both tools in one answer

### Step 1: Ask for research and a calculation

Start a new chat and send:

```text
Find three current salary figures for a logistics dispatcher in Vienna, then calculate the median and an offer range of plus or minus 5 percent around it.
```

Expected: the agent searches the web for the figures, then calls the code interpreter from the toolbox for the median and the range, and lists the three figures with their sources.

### Step 2: Check what ran

Open the run details of the answer in the playground.

Expected: one web search call and one tool call that reaches the toolbox. The agent chose both from their descriptions and your instructions.

---

## Troubleshooting

| Symptom | Cause |
|---------|-------|
| **Create** fails with a name conflict | Another learner uses the same name; add your account number |
| `gpt-5-mini` is not in the model list | The class deployment is missing; ask your trainer |
| **Web search** is not on the **Configured** tab | Tool support differs by region; ask your trainer which region the project uses |
| The toolbox call fails with 403 | The agent's identity needs the **Foundry User** role on the project; ask your trainer |
| The agent calculates in its head and never calls the toolbox | The question asks for no calculation, or the tool description is missing; ask for the median explicitly |

## Tool or toolbox

| | Tool on the agent | Tool in a toolbox |
|---|-------------------|-------------------|
| Where it is configured | On one agent | Once, in the toolbox |
| Who else uses it | Nobody | Every agent attached to the toolbox |
| How a change arrives | Edit every agent | Promote a new toolbox version |
| What the model sees | Every tool definition | The tools, or with tool search only `tool_search` and `call_tool` |

## Reference

- [Microsoft Foundry Agents: Core Concepts](../../../demos/04-cs-autonomous-agentic/04-foundry-agents/readme.md)
- [What is Toolbox in Foundry?](https://learn.microsoft.com/azure/foundry/agents/concepts/toolbox-overview)
- [Web search tool](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/web-search)
- [Create and manage a toolbox in Foundry](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/toolbox)
