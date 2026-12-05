# Show the Food Catalog as MCP Apps in the Chat

![A Microsoft Copilot harness agent connects the hosted Food Catalog MCP server; show_food_catalog and open_demand_form return views that the chat renders in a sandbox, and the demand form calls submit_demand and writes a message back to the agent.](_images/food-catalog-mcp-apps-overview.svg)

The canteen team enters its food demand as a number per dish. In a Standard agent that is an Adaptive Card of several hundred lines of JSON, and on the Microsoft Copilot harness there is no such card. In this demo the Food Catalog MCP server brings the interface itself: the catalog as a sortable table and the demand form with a stepper per dish, both rendered as views in the chat.

What you practice here: connecting an MCP server to a Microsoft Copilot harness agent, opening MCP apps in the chat, booking from a view, and comparing a view with the Adaptive Card it replaces.

Duration: about 25 minutes.

## What you'll build

- A Microsoft Copilot harness agent named Food Stock Buddy with the Food Catalog MCP server as a tool.
- The catalog table and the demand form, opened as views in the Copilot Studio preview chat.
- One demand booked from the form, with the message the view writes back to the agent.
- The same server in Microsoft 365 Copilot through the Food Demand Agent package.

## Prerequisites

- Copilot Studio access in an environment that is not a Dataverse for Teams environment, with the Microsoft Copilot harness available.
- Network access to the hosted server `https://food-catalog-mcp-apps.azurewebsites.net/api/mcp`. It needs no sign-in, and its first call can be slow while the app starts, so open the catalog once before you present.
- For Exercise 5: a Microsoft 365 Copilot license and permission to upload a custom app in Teams.

## Exercise 1: Create the agent

The new experience builds agents on the Microsoft Copilot harness, which is where MCP apps render. You create the agent first and add the server second.

1. Open [Copilot Studio](https://copilotstudio.microsoft.com) and select your environment.
2. On the home page, start a new agent from the cards above **Other ways to build**; that path creates an agent powered by the Microsoft Copilot harness.
3. Name the agent `Food Stock Buddy`.
4. Add these instructions:

```text
You assist the canteen team with food orders.
- When the user wants to submit demand, plan an order or buy food, call open_demand_form. Do not ask for the quantities in chat first and do not repeat the dishes of the form in your answer.
- When the user wants to see the catalog or the stock, call show_food_catalog and answer in at most two sentences.
- When the user submits the form, you receive a message such as "I submitted demand D-0001: 3 x Wiener Schnitzel". Confirm it in one sentence.
```

Expected: the agent opens with **Build**, **Preview**, **Evaluate** and **Monitor** tabs.

## Exercise 2: Add the Food Catalog MCP server

Connecting a server alone does not create an app; the server declares a view for two of its tools. You add it by URL and read what it publishes.

1. On the **Build** tab, open **Tools** in the components panel and select **Add tool**.
2. Select **Add** next to the search bar, then **Model Context Protocol (MCP)**.
3. Fill in the **Add MCP server** page:

| Field | Value |
|-------|-------|
| Name | `Food Catalog` |
| Description | `The canteen's food catalog. Shows the catalog as a table, opens the demand form, records demand and manages dishes and stock.` |
| Server URL | `https://food-catalog-mcp-apps.azurewebsites.net/api/mcp` |
| Authentication | None |

4. Select **Add**, review the tools the server lists, and select **Save**.

Expected: the **Tools** list shows Food Catalog with its tools, among them `show_food_catalog`, `open_demand_form`, `submit_demand` and the catalog tools such as `get_all_food_items`.

## Exercise 3: Open the catalog as a view

`show_food_catalog` declares the view `ui://food-catalog/food-catalog.html`. The host reads that address after the tool returns and renders the HTML in a sandboxed frame beside the answer.

1. Open the **Preview** chat.
2. Send:

```text
Show me the food catalog.
```

3. If the chat asks to let the agent use the tool, select **Allow**, and connect if the connection manager appears.
4. In the view, select the **In stock** column header, then open a row.

Expected: a table of dishes with name, price, in stock and minimum stock appears in the chat; sorting reorders the rows and opening a row shows its description, without a new message to the agent. The agent's own text is at most two sentences.

## Exercise 4: Book a demand from the form

`open_demand_form` loads the dishes with price and stock into the form. The submit button calls `submit_demand` through the host, and the view then writes a message into the conversation with `ui/message`.

1. Send:

```text
I want to submit demand.
```

2. In the form, set 2 for Wiener Schnitzel and 1 for Kaiserschmarrn, keeping each quantity within the stock the form shows.
3. Select **Submit Demand**.

Expected: the form shows the running total and, after the submit, a demand number such as `D-0001`; the agent then answers in one sentence that confirms the demand, because the view sent it the message `I submitted demand D-0001: 2 x Wiener Schnitzel, 1 x Kaiserschmarrn`.

> **Note:** The server drops quantities of 0 and keeps the demand in memory; the number restarts when the server restarts.

## Exercise 5: Compare the form with the Adaptive Card

The same demand form exists as an Adaptive Card in the Standard agent of [Collect a Canteen Order Demand on an Adaptive Card](../../../02-standard-agents/05-adaptive-cards/01-demo-adaptive-card-number-inputs.md). Put the two side by side to see what moved.

1. Open the topic **Submit Demand** of CS-Food Stock Buddy in the repository: [`SubmitDemand.mcs.yml`](../../../../src/cs-schema/cs-agents/CS-Food%20Stock%20Buddy/topics/SubmitDemand.mcs.yml). Note the nine fixed number inputs, one column set per dish.
2. Open the view file of the server, the demand form HTML in [`src/food-catalog-mcp/wwwroot/widgets`](../../../../src/food-catalog-mcp/wwwroot/widgets), and note that the dishes are loaded when the form opens.

Expected: the card lists nine hard-coded dishes in several hundred lines of JSON inside one agent's topic; the view is one HTML file on the server that every connected client uses and that follows the catalog as dishes change.

## Exercise 6: Open the form in Microsoft 365 Copilot

The Food Demand Agent in [`src/food-demand-agent`](../../../../src/food-demand-agent) is a declarative agent with an MCP plugin for the same server. Microsoft 365 Copilot supports MCP apps, and Teams does not.

1. Compress the files inside `src/food-demand-agent/appPackage` into `food-demand-agent.zip` with `manifest.json` at the root of the zip.
2. In Teams, select **Apps** > **Manage your apps** > **Upload an app** > **Upload a custom app** and pick the zip.
3. Open Microsoft 365 Copilot Chat, select **Food Demand Agent**, and use the starter **Submit demand**.

Expected: the demand form appears inside Microsoft 365 Copilot Chat, and a submitted demand returns as a message to the agent.

## Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| The agent answers in text and no view appears | The chat is not the Copilot Studio preview chat or Microsoft 365 Copilot; Teams and web chat show text only | Test in the **Preview** chat |
| The tool result shows but the frame stays empty | The server did not return the view HTML with the MCP apps MIME type | Open the server in the MCP Inspector and read `ui://food-catalog/food-catalog.html` |
| The first call times out | The hosted app was cold | Retry once; open the catalog before you present |
| The agent does not call `open_demand_form` | The instructions or the tool description do not match the wording | Use the exact starter phrase, or add the routing line from Exercise 1 |
| The tool list misses a tool that the demo names | The hosted server runs an older build | Continue with the tools it lists |

## Summary

You connected a server that ships its own interface and used it from two clients. You can now:

- Add an MCP server to a Microsoft Copilot harness agent by URL
- Open an MCP app as a view in the chat and book from it
- Explain what an MCP app replaces when an Adaptive Card is no longer available
- Plan the channel, because Teams shows no views

Next, [Ask Mid-Task and Run Long Jobs with the Food Catalog Server](../03-elicitation-and-tasks/01-demo-mcp-elicitation-tasks.md) lets the same server ask a question while a tool runs.
