# Route Work from a Parent Agent to a Child Agent

**Requirements & Setup:** [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [Permissions](../../../setup/permissions.md)

## What You’ll Build

- A **Parent** agent (router) that uses **generative orchestration** to decide which agent answers a request.
- Your **HR Agent** from the earlier labs, connected to the parent as a **connected agent**, so every HR question reaches the agent that holds the HR documents, the candidates and the employees.
- A **Child** agent scoped to a narrow domain (basic IT questions) that lives inside the parent. The parent remains the single entry point.

![Generative orchestration, the planning layer, reads each request and picks the right tools, knowledge and agents; child and connected agents sit beside tools and knowledge as things the plan can use.](../../../demos/04-agents-in-depth/pptx/images/00-01-generative-orchestration.svg)

---

## Prerequisites

- Access to **Microsoft Copilot Studio** with rights to create agents in your environment.
- The **HR Agent** from the Basics labs, grounded on the HR documents in [Ground the HR Agent with SharePoint Knowledge](../../02-standard-agents/02-knowledge/lab-01-ground-with-sharepoint.md), in the same environment.

---

## Scenario

- **Parent**: “Grey Logistics Help Hub”: the front door that answers general questions and routes specialized queries.
- **Connected agent**: “HR Agent”: the agent you built and extended through the class, now reused as the HR specialist behind the front door.
- **Child**: “Grey Logistics IT Basics”: answers basic IT questions only (guest Wi-Fi, password resets, laptop requests) and then hands control back to the parent automatically.

---

## Step 1: Let Other Agents Use the HR Agent

A parent can connect only to a published agent that allows connections. The HR Agent keeps its own instructions, knowledge, tools and model; the parent only calls it.

1. In **Copilot Studio**, open **HR Agent** from **Agents**.
2. Open **Settings** and turn on **Let other agents connect to and use this one**, then select **Save**.
3. Select **Publish**.

Expected: the HR Agent is published with the setting on.

## Step 2: Create the Parent Agent

1. Open **Agents** → **More create options** → **Agent (Standard)**. The default **New agent** button creates a different agent type. In **Name your agent**, enter **Grey Logistics Help Hub** and select **Create**.
2. On **Overview**, select **Edit** in **Details** and enter a short **Description**; **Save** turns on only after you type. Then select **Edit** in **Instructions** and paste the instructions below.
3. Under **Settings** → **Generative AI** → **Orchestration**, confirm that **Yes - Responses will be dynamic…** is selected. It is the default.
4. (Optional) Add general **Knowledge** sources. **Web Search** is on by default, so the parent answers general questions from public web results.

**Recommended Parent Instructions:**

```text
You are Grey Logistics Help Hub. Act as a front door:
- If the user asks about HR (benefits, PTO, holidays, leave eligibility, candidates, employees or shifts), delegate to the "HR Agent".
- If the user asks a basic IT question (guest Wi-Fi, password resets, laptop requests), delegate to the "Grey Logistics IT Basics" agent.
- Otherwise, answer directly using your knowledge and tools.
- Only you communicate with the user; combine what the other agents return into one answer.
- Keep answers concise; cite sources when available.
- If unsure, ask a clarifying question rather than guessing.
```

## Step 3: Connect the HR Agent

A connected agent is another published agent with its own lifecycle. You reuse it instead of copying its knowledge into the parent.

1. In Grey Logistics Help Hub, on **Overview**, select **Add agent** in the **Agents** section.
2. Under **Select an agent in your environment**, select **View all** and pick **HR Agent**. (**Connect to an external agent** lists only Fabric, Microsoft Foundry, Microsoft 365 Agents SDK and A2A.)
3. Replace the description with this text. It is a local copy that you control, and it drives when the parent chooses the HR Agent:

```text
Answers HR questions for Grey Logistics: benefits, PTO and leave from the HR documents, open candidates, and current employees with their skills and shifts. Don't use it for IT, finance or travel questions.
```

4. Clear **Pass conversation history to this agent**, so the HR Agent receives only the task and the rest of the conversation stays in the parent. Select **Add**.

Expected: HR Agent appears in the **Agents** section of the parent.

## Step 4: Add a Child Agent inside the Parent

You create child agents directly from the parent. Child agents are lightweight sub-agents that live within the parent and are published with it.

1. In the **Agents** section, select **Add agent**, then **New child agent** under **Create a child agent**.
2. The **Name** field opens prefilled with `Agent`. Clear it, then enter **Grey Logistics IT Basics**.
3. Leave **When will this be used?** as **The agent chooses - Based on description** and write a precise **Description**, which is required:

```text
Only handle basic IT questions such as guest Wi-Fi access, password resets and laptop requests. Don't answer HR, finance, or travel questions.
```

4. In **Instructions** for the child, paste:

```text
You are Grey Logistics IT Basics, a subagent.
- Answer only basic IT questions (guest Wi-Fi, password resets, laptop requests).
- Return your findings to the parent and never reply to the user directly.
- If no internal IT policy covers the question, say so and point to the service desk.
```

5. Leave **After running** under **Completion** at its default, **Don't respond**, and select **Save**.

Expected: the child appears in the **Agents** section next to HR Agent.

## Step 5: Test the Routing

Open the **Test** pane for Grey Logistics Help Hub (the parent) and ask:

```text
How many PTO days do I get?
```

Expected: the parent calls HR Agent, and the answer comes from the HR documents the HR Agent was grounded on. The activity map shows the HR Agent call.

Ask a question for the child:

```text
What's our Wi-Fi guest password policy?
```

Expected: the parent routes to Grey Logistics IT Basics. Without IT documents the child says that no internal policy covers it and points to the service desk.

Ask a question no specialist covers:

```text
How long does the train from Vienna to Munich take?
```

Expected: the parent answers itself from web search, with no agent call in the activity map.

![Grey Logistics Help Hub checks each question, sends "How many PTO days do I get?" out to the connected HR Agent and gets the answer back, routes the Wi-Fi guest password question to its child agent Grey Logistics IT Basics inside it, and answers the Vienna to Munich train question itself from web search.](_images/help-hub-routing.svg)

## Step 6: Make Routing Bullet-Proof

Sharpen the descriptions of HR Agent and IT Basics with phrases like "only invoke when…" or "such as…" so that out-of-scope questions stay with the parent. Keep the parent **Instructions** explicit about when to delegate and when to answer directly: generative orchestration uses both to pick agents and tools.

## Step 7: Compare the Child and the Connected Agent

| | Grey Logistics IT Basics (child) | HR Agent (connected) |
| --- | --- | --- |
| Where it lives | Inside the parent, published with it | A separate published agent in the same environment |
| Who maintains it | The parent's maker | The HR Agent's maker, with its own lifecycle |
| Own knowledge, tools and model | No, it uses the parent's settings | Yes: HR documents, HR MCP server, start date flow |
| Reuse | Only in this parent | Every parent that connects it |

![A child agent lives inside Grey Logistics Help Hub and is published with it; a connected agent is an existing HR agent in another team or environment with its own ALM, reached from the parent.](_images/child-versus-connected-agent.svg)

## Step 8: Publish and Validate

1. Publish the HR Agent first if you changed it, then select **Publish** in the parent and **Publish** in the dialog, which also offers **Force newest version**. The child is published with the parent; changes to the HR Agent reach the parent only after the HR Agent is published again.
2. Expect the **Overview** to show the warning "No evaluation has been run on this agent" until you evaluate it.
3. Test in your target channel (e.g., Teams), and monitor **Analytics** and **Activity** to improve routing and answer quality over time.
