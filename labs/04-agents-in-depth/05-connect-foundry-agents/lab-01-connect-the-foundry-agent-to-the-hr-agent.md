# Connect the HR Market Researcher to the HR Agent

**Requirements & Setup:** [Foundry project](../../../setup/foundry-project.md) · [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [Permissions](../../../setup/permissions.md)

Recruiters already ask the HR Agent about policies, candidates and employees. With the market researcher from the previous lab they would need a second agent for salary questions, and a second place to ask. In this lab you connect the Foundry agent to the HR Agent as a specialist: the HR Agent stays the one front door, and the market questions reach the agent that owns web search and the HR toolbox.

**Estimated time:** 15 minutes

## What you will learn

- How to make a Foundry agent callable from Copilot Studio without a command line
- How to connect a Foundry agent to a Standard agent on its **Agents** page
- How to prove in the activity map which questions reach the specialist
- How a change in Foundry reaches the HR Agent without a change in Copilot Studio

## Prerequisites

- Your `hr-market-researcher-01` agent from [Build an HR Market Researcher with a Toolbox in Microsoft Foundry](../04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md), with your own number.
- Your **HR Agent** from the earlier labs, in your own Copilot Studio environment.
- The class Foundry project endpoint, in the form `https://<resource>.services.ai.azure.com/api/projects/<project>`, from your trainer or from the project's **Overview** page.

---

## Exercise 1: Open the agent to Copilot Studio

Copilot Studio reaches a Foundry agent over the Activity Protocol, which a new agent doesn't speak. Publishing the agent to Teams and Microsoft 365 Copilot turns it on, and the scope **Just you** needs no admin approval.

### Step 1: Publish for yourself

In the Foundry portal, open `hr-market-researcher-01`, select **Publish** > **Teams & Microsoft 365 Copilot**. Fill in **Short description**, **Description**, **Azure bot services** and **Developer**, select **Next: Publish options**, keep the default scope **Just you**, and select **Publish**.

Expected: the publish completes. The agent's **Endpoints** still list only Responses and A2A, which Learn describes as expected; the Activity Protocol is on behind them.

---

## Exercise 2: Connect the specialist to the HR Agent

### Step 1: Add the Foundry agent

In [Copilot Studio](https://copilotstudio.microsoft.com), open **HR Agent**, go to its **Agents** page and select **Add an agent**. Under **Connect to an external agent**, select **Microsoft Foundry**.

### Step 2: Create the connection

Create a new connection with the class project endpoint, sign in with your class account when asked, and select **Next**.

### Step 3: Describe the specialist

Fill in the agent entry and select **Add and configure**:

| Field | Value |
|-------|-------|
| Name | `HR Market Researcher` |
| Description | `Researches the public job market: salary ranges, demand and typical requirements for a role in a city or country, with sources, and calculates medians and offer bands from the figures. Does not answer company policy, candidate or employee questions.` |
| Agent Id | `hr-market-researcher-01` with your own number |

Expected: HR Market Researcher appears on the HR Agent's **Agents** page with its **Enabled** toggle on.

---

## Exercise 3: Route a market question and a policy question

### Step 1: Ask about the market

Open the test pane, select the map icon, and send:

```text
What salary range should we offer a logistics dispatcher in Vienna? Give me the median of the figures you find.
```

Expected: the activity map shows an HR Market Researcher node, and the reply carries a range with sources and a median.

### Step 2: Ask about a policy

In a new test conversation, send:

```text
How many PTO days do I get?
```

Expected: the HR Agent answers from its HR documents, and the activity map shows no HR Market Researcher node.

---

## Exercise 4: Change the specialist in Foundry

The HR team owns the market researcher in Foundry; a change there reaches the HR Agent without anyone publishing in Copilot Studio.

### Step 1: Change the instructions

In the Foundry portal, add this line to the agent's instructions and save the agent:

```text
- State every salary figure in EUR gross per year and round it to the nearest 500.
```

### Step 2: Ask again

In Copilot Studio, start a new test conversation and send the market question from Exercise 3 again.

Expected: the figures now arrive in EUR gross per year, rounded to 500, and nothing changed in Copilot Studio. The agent serves its latest version unless someone pins a version in Foundry.

---

## Troubleshooting

| Symptom | Cause |
|---------|-------|
| The call fails with HTTP 400 saying the endpoint doesn't support activity | The agent was not published; repeat Exercise 1 |
| Adding the agent fails with `404 - Version not found` | The agent was created in the previous Foundry portal; create it with the **New Foundry** toggle on |
| The connection or the call returns 403 | Your account lacks the **Foundry User** role on the class project; ask your trainer |
| Market questions never reach the specialist | The description overlaps the HR Agent's knowledge, or generative orchestration is off; sharpen the description and check **Settings** > **Generative AI** |
| The median is missing | The researcher answered without the toolbox; ask for the median explicitly |

## Connected Copilot Studio agent or Foundry agent

| | Connected Copilot Studio agent | Foundry agent |
|---|-------------------------------|---------------|
| Where it is built | Copilot Studio, same environment | Microsoft Foundry, a project in Azure |
| What it brings | Its knowledge, tools and flows | Any Foundry model, built-in tools and toolboxes |
| How it is reached | The **Agents** page, **Copilot Studio** | The **Agents** page, **Microsoft Foundry**, over the Activity Protocol |
| Who changes it | The other agent's maker, then publishes | The Foundry team; the latest version arrives unless pinned |

## Reference

- [Foundry Agents in Copilot Studio](../../../demos/04-agents-in-depth/05-connect-foundry-agents/readme.md)
- [Connect to a Microsoft Foundry agent](https://learn.microsoft.com/microsoft-copilot-studio/add-agent-foundry-agent)
- [Publish agents to Microsoft 365 Copilot and Microsoft Teams](https://learn.microsoft.com/azure/foundry/agents/how-to/publish-copilot)
