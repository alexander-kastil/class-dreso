---
presents: demo-food-catalog-mcp-apps.md
budget: 8 min
beats: 4
---

# Present: Show the Food Catalog as MCP Apps in the Chat

**Guide:** [Show the Food Catalog as MCP Apps in the Chat](demo-food-catalog-mcp-apps.md) · runs in [Copilot Studio](https://copilotstudio.microsoft.com), Preview chat · each beat links the exercise holding its prompt

**Agent:** Food Stock Buddy, a Microsoft Copilot harness agent with the Food Catalog MCP server from `https://food-catalog-mcp-apps.azurewebsites.net/api/mcp`

**Initial prompt** (attach nothing; sent in Exercise 3, after the server is added):

```text
Show me the food catalog.
```

### Beat 1: A server that brings its own interface (2 min)

**Navigate:** **Build** > **Tools** > **Add tool** > **Add** > **Model Context Protocol (MCP)** > **Add** · [Exercise 2](demo-food-catalog-mcp-apps.md#exercise-2-add-the-food-catalog-mcp-server)
**What is there:** Food Catalog in the **Tools** list with `show_food_catalog`, `open_demand_form` and `submit_demand` beside the catalog tools; connecting alone did not add an app, the two tools declare their views.

### Beat 2: The catalog as a table in the chat (2 min)

**Navigate:** **Preview** · [Exercise 3](demo-food-catalog-mcp-apps.md#exercise-3-open-the-catalog-as-a-view)
**What is there:** a sortable table of dishes in the chat; a click on **In stock** reorders it and a row opens its description with no new message to the agent.

### Beat 3: The form books a demand (2 min)

**Navigate:** **Preview** > **I want to submit demand** > steppers > **Submit Demand** · [Exercise 4](demo-food-catalog-mcp-apps.md#exercise-4-book-a-demand-from-the-form)
**What is there:** the demand form with price, stock and running total; after the submit a demand number appears and the agent confirms in one sentence from the message the view sent.

### Beat 4: What the Adaptive Card was (2 min)

**Navigate:** [SubmitDemand.mcs.yml](../../../../src/cs-schema/cs-agents/CS-Food%20Stock%20Buddy/topics/SubmitDemand.mcs.yml) · [demand form view](../../../../src/food-catalog-mcp/wwwroot/widgets) · Microsoft 365 Copilot Chat > Food Demand Agent · [Exercise 5](demo-food-catalog-mcp-apps.md#exercise-5-compare-the-form-with-the-adaptive-card) · [Exercise 6](demo-food-catalog-mcp-apps.md#exercise-6-open-the-form-in-microsoft-365-copilot)
**What is there:** several hundred lines of card definition in one agent's topic against one HTML file on the server; the same form in Microsoft 365 Copilot Chat, and no view in Teams.
