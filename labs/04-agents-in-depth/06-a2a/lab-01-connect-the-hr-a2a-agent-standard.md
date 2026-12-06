# Connect the HR A2A Agent to a Front Desk Agent

**Requirements & Setup:** [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [Permissions](../../../setup/permissions.md)

Employees ask a front desk agent about everything, and the HR team's own agent lives in a container somewhere else. Without a connection, the front desk agent either guesses about employees or sends people to a second place. In this lab you connect the HR agent your trainer hosts to a new front desk agent over A2A, so employee questions cross to the container and every other question stays at the front desk.

**Estimated time:** 20 minutes

## What you will learn

- How to read an agent card in the browser and find the endpoint it advertises
- How to add an A2A agent to a Standard agent on its **Agents** page
- How to prove in the activity map which questions reach the remote agent
- How a follow-up question reaches the remote agent with its conversation context

## Prerequisites

- The A2A endpoint URL of the hosted HR agent from your trainer, in the form `https://<host>/a2a/hr-agent`. The agent card is at `https://<host>/.well-known/agent-card.json`.
- A Copilot Studio account in your own environment that can create agents.

---

## Exercise 1: Check the hosted agent

### Step 1: Open the agent card

Open the card in your browser, with the host from your trainer:

```text
https://<host>/.well-known/agent-card.json
```

Expected: a JSON document with the name `HR Agent`, a description about employees, languages, skills and shifts, and three skills: `find-employees`, `manage-employees` and `assign-shifts`.

### Step 2: Find the endpoint

In the card, look at `supportedInterfaces`. Both entries carry the same `url`.

Expected: the `url` is `https://<host>/a2a/hr-agent`, the endpoint you enter in Exercise 3. If it shows `localhost`, tell your trainer: the card is wrong and Copilot Studio cannot reach it.

---

## Exercise 2: Create the front desk agent

### Step 1: Create a Standard agent

In [Copilot Studio](https://copilotstudio.microsoft.com), open the **New agent** dropdown on the home page. Under **Other ways to build**, select **Agent** with the **Standard** badge, and create an agent named `Front Desk 01` with your own number.

### Step 2: Set its instructions

Paste these instructions and save. They keep the agent from guessing about people, so any HR answer has to come from the hosted agent:

```text
You are a front desk assistant for employees. Hand questions about employees, their roles, languages, skills and shifts to the HR Agent. Answer general workplace questions yourself, and never invent facts about people.
```

Expected: the agent has instructions and no tools, web search is on (the default) and generative orchestration is on (the default for new agents).

---

## Exercise 3: Connect the HR agent

### Step 1: Add the A2A agent

Open `Front Desk 01`, go to the **Agents** page, select **Add**, then under **Connect to an external agent** select **Agent2Agent**.

### Step 2: Enter the endpoint

Paste the endpoint URL from your trainer into **Agent endpoint URL**. The card address does not belong in this field.

Expected: Copilot Studio shows "We couldn't find an agent card": the browser can't read the card from the class host. Enter the name and the description yourself, copied from the card in Exercise 1. The name must be unique in the environment, so add your account number: `HR Agent 01`.

### Step 3: Set the authentication and save

Set **Authentication** to **None** and select **Create**. Under **Connection**, select **Create new connection**, then **Create**.

### Step 4: Add the agent

Select **Add and configure**.

Expected: `HR Agent 01` appears on the **Agents** page of `Front Desk 01` with the description you entered.

---

## Exercise 4: Route an employee question and a general question

### Step 1: Ask about employees

Open the test pane, turn on **More (…)** > **Show activity map when testing**, and send:

```text
Which employees speak Spanish, and what is their current role?
```

Expected: the activity map shows an HR Agent node, and the reply lists employees with their roles. The names come from the HR system behind the hosted agent.

### Step 2: Ask a general question

In a new test conversation, send:

```text
How do I share my calendar with a colleague in Outlook?
```

Expected: the front desk agent answers on its own, and the activity map shows no HR Agent node.

### Step 3: Ask a follow-up

In the conversation from Step 1, send:

```text
Which of them can also work as a waiter?
```

Expected: the HR Agent answers from the same conversation, so the reply refers to the Spanish speakers from the first question.

---

## Exercise 5: Sharpen the route

### Step 1: Test a borderline question

In a new test conversation, send a question that mixes both worlds:

```text
Who in HR can help me with my laptop, and which shifts is she on this week?
```

Expected: the activity map shows whether the HR Agent was called. Note what the front desk agent answered itself and what it handed over.

### Step 2: Narrow the description

On the **Agents** page, open the HR Agent and replace the description with a narrower one:

```text
Answers questions about employees: who works here, their current roles, spoken languages and skills, and their shift assignments. Does not answer questions about devices, software, accounts or passwords.
```

### Step 3: Ask again

Start a new test conversation and send the borderline question again.

Expected: compare the activity map with the first run. In the class check the planner still sent the whole question to the HR Agent, so a description alone does not always split a mixed question; the name and endpoint did not change, only the description steered the planner.

---

## Troubleshooting

| Symptom | Cause |
|---------|-------|
| Name and description stay empty | The endpoint is wrong or the host is unreachable; check the card in the browser and that the URL ends in `/a2a/hr-agent` |
| The agent card shows `localhost` | The trainer's deployment has no public base URL set; tell your trainer |
| The call fails after the agent was added | The hosted agent is stopped or its model call failed; ask your trainer to check the container log |
| Employee questions never reach the HR Agent | The description overlaps your instructions, or generative orchestration is off; check **Settings** > **Generative AI** |
| The reply lists no employees | The HR system has no matching data; ask for all employees first |

## A2A agent or Foundry agent

| | A2A agent | Foundry agent |
|---|-----------|---------------|
| Where it runs | Anywhere with a public address: a container, App Service, another cloud | A project in Microsoft Foundry |
| What the maker needs | An endpoint URL, or the agent card URL in the Microsoft Copilot harness | The project endpoint and the agent ID |
| Protocol | A2A | Activity Protocol |
| Who changes it | The team that owns the container | The Foundry team |

## Reference

- [Connect a Containerized Agent over A2A](../../../demos/04-agents-in-depth/06-a2a/readme.md)
- [Connect an agent available over the Agent2Agent (A2A) protocol](https://learn.microsoft.com/microsoft-copilot-studio/add-agent-agent-to-agent)
- [A2A Hosting in Agent Framework](https://learn.microsoft.com/agent-framework/hosting/self-hosting/a2a/dotnet)
