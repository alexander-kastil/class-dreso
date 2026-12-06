# Present: Show the Food Catalog as MCP Apps in the Chat

**Guide:** [Show the Food Catalog as MCP Apps in the Chat](01-mcp-apps-copilot-demo.md)

**Agents:** [CH-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/aca221f0-21c7-45b5-bbf0-8d80d42658e5/overview)

A demand form as an Adaptive Card is hundreds of lines of JSON, and the Microsoft Copilot harness has no such card. The Food Catalog MCP server brings its own interface: the catalog as a sortable table and the demand form with a stepper per dish, both rendered as views in the chat.

1. Create the agent in [CH-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/aca221f0-21c7-45b5-bbf0-8d80d42658e5)
2. Add the Food Catalog MCP server in [Food Catalog MCP Apps](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/aca221f0-21c7-45b5-bbf0-8d80d42658e5)
3. Open the catalog as a view

```text
Show me the food catalog.
```

4. Book a demand from the form

```text
I want to submit demand.
```

5. Compare the form with the Adaptive Card in the [Submit Demand](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/2e243885-ae3c-4c26-a48b-3b5ee5eef410) topic
6. Open the form in Microsoft 365 Copilot
