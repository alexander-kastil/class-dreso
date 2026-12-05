# Show MCP App Views from the Hosted Food Catalog

**Requirements & Setup:** [Copilot Credits](../../../../setup/08-tenant-credit-setup.md) · [Permissions](../../../../setup/permissions.md)

This lab runs against the Food Catalog MCP server already deployed for the class. In [Give an Agent MCP Tools on the Hosted Server](../01-own-mcp-server/lab-01-give-an-agent-mcp-tools.md) the server returned text and the agent turned it into an answer. This server also returns views: a catalog table and a demand form that open inside the chat, so the user works in place instead of typing quantities in sentences.

You connect the server to an agent on the Microsoft Copilot harness, open both views, and book a demand from the form. The agent then reads the booked demand back and calculates what to order.

![The learner's Microsoft Copilot harness agent connects to the hosted Food Catalog MCP server; the catalog table and the demand form come back as views in the Preview chat, the form calls submit_demand and sends a message to the agent, and the agent calls get_all_food_items to calculate the order.](_images/lab-01-show-mcp-app-views.svg)

**Estimated time:** 30 minutes

## What you will learn

- How to add an MCP server to a Microsoft Copilot harness agent by URL
- How a tool with a view opens an interface in the chat
- How a view books through a tool and reports back to the agent
- Why the chat you test in decides whether a view appears

## Prerequisites

- A Microsoft 365 tenant and a Power Platform environment with Copilot Studio, in an environment that is not a Dataverse for Teams environment.
- Your own environment: select the environment name at the bottom of the left navigation (**Switch environment**) and check that **Current environment** shows the environment named after your account. Work through the whole lab in it.

The server is deployed for this class and accepts calls without authentication:

```text
https://food-catalog-mcp-apps.azurewebsites.net/api/mcp
```

The source is in this repository under [`src/food-catalog-mcp`](../../../../src/food-catalog-mcp) if you want to read it.

> The deployed server keeps demands in memory and shares them with the whole class, so expect demand numbers you did not create. Keep every quantity you enter within the stock the form shows.

---

## Exercise 1: Create the agent

### Step 1: Create it

Open [Copilot Studio](https://copilotstudio.microsoft.com) and switch to your own environment. On the home page, select **Agent**; this creates an agent powered by the Microsoft Copilot harness, which renders views in the Preview chat.

Name the agent:

```text
Food Stock Buddy
```

### Step 2: Add the instructions

Add these instructions to the agent:

```text
You assist the canteen team with food orders.
- When the user wants to submit demand, plan an order or buy food, call open_demand_form. Do not ask for the quantities in chat first and do not repeat the dishes of the form in your answer.
- When the user wants to see the catalog or the stock, call show_food_catalog and answer in at most two sentences.
- When the user submits the form, you receive a message such as "Please submit this demand: 3 x Wiener Schnitzel (id 1)". Call submit_demand with those lines, confirm the demand number in one sentence and offer to calculate the quantity to order.
- To calculate the quantity to order, call get_all_food_items and compute orderQuantity = demand + minStock - inStock per dish, at least 0.
```

Notice that the instructions name the tools. A view opens only when the agent calls the tool that declares it, so the instructions say which request goes to which tool.

---

## Exercise 2: Add the Food Catalog MCP server

### Step 1: Register the server as a tool

On the **Build** tab, open **Tools** in the components panel and select **Add tool**. Select **Add** next to the search bar, then **Model Context Protocol (MCP)**, and fill in the **Add MCP server** page:

| Field | Value |
|-------|-------|
| Server name | `Food Catalog` followed by your initials, for example `Food Catalog AK` |
| Server description | `The canteen's food catalog. Shows the catalog as a table, opens the demand form, records demand and manages dishes and stock.` |
| Server URL | `https://food-catalog-mcp-apps.azurewebsites.net/api/mcp` |
| Authentication | None |

Select **Add**.

### Step 2: Read the tool list

Under **Select a connection** the server shows **Not connected**. Select **Create new connection**, then **Create**, then **Add**. Open the tool in the **Tools** section to see the tools it lists.

Expected: the list includes `show_food_catalog`, `open_demand_form`, `submit_demand` and the catalog tools such as `get_all_food_items`. Two of them, `show_food_catalog` and `open_demand_form`, declare a view; connecting the server does not create a view by itself.

---

## Exercise 3: Open the catalog as a view

### Step 1: Ask for the catalog

Open the **Preview** chat and send:

```text
Show me the food catalog.
```

If the chat asks to let the agent use the tool, select **Allow**. If the connection manager appears, select **Connect**, then **Retry**.

### Step 2: Use the table

In the view, select the **In stock** column header, then open a row.

Expected: a table of dishes with name, price, in stock and minimum stock appears in the chat; sorting reorders the rows and a row opens its description. Dishes below their minimum stock are marked. Sorting did not send a message to the agent, because the view works on its own.

---

## Exercise 4: Book a demand from the form

### Step 1: Open the form

Send:

```text
I want to submit demand.
```

Expected: the demand form lists every dish with its price and stock and a stepper per dish.

### Step 2: Submit

Set 2 for Wiener Schnitzel and 1 for Kaiserschmarrn, check that each number is within the stock shown, and select **Submit Demand**.

Expected: the view sends the message `Please submit this demand: 2 x Wiener Schnitzel (id 1), 1 x Kaiserschmarrn` with the dish ids, the agent calls `submit_demand` and answers in one sentence such as `Demand D-0004 is recorded`, with your own number.

---

## Exercise 5: Calculate the order

The view only collected the demand. Calculating what to order is the agent's work, with a normal tool call.

Send:

```text
Yes, calculate the quantity to order.
```

Expected: the agent calls `get_all_food_items` and answers with an order quantity per dish, computed as demand plus minimum stock minus stock, never below 0. The activity map shows the tool call.

---

## Troubleshooting

| Symptom | Cause |
|---------|-------|
| The agent answers in text and no view appears | You are not in the **Preview** chat; Teams and web chat show text only |
| The tool result shows but the frame stays empty | The server could not return the view; retry once, because the hosted app may have been cold |
| The agent asks for quantities in chat | The instructions miss the routing line for `open_demand_form`; add it and start a new conversation |
| `Open connection manager` appears on every test | The connection was created but not submitted; select **Connect**, then **Submit**, then **Retry** |
| The demand number is not the one you expected | Everyone in the class books on the same server; use the number the form shows |

## Views and tools

| | Tool result as text | Tool with a view |
|---|---------------------|------------------|
| What the user sees | The agent's sentence | A table or a form in the chat |
| How the user acts | Types the next message | Clicks in the view, which calls tools itself |
| Where it works | Every MCP client | The Preview chat and Microsoft 365 Copilot; not Teams |
| What stays | The tool | The same tool, so a client without views still reaches the function |

## Reference

- [Use MCP apps in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/mcp-apps)
- [Add an MCP server to your agent as a tool (Microsoft Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/tools-add-mcp-server)
- [MCP Apps overview](https://modelcontextprotocol.github.io/ext-apps/api/documents/Overview.html)
