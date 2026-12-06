# MCP Apps: Views in Chat

A tool result can bring its own interface. This subtopic shows how MCP apps put a table or a form in the chat, and what that replaces from the Adaptive Cards of module 4.

## MCP apps: views in the chat

A tool result is usually text the agent turns into an answer. An MCP app goes further: the tool brings a small interface with it, such as a table, a picker or a form, and the chat shows it beside the result so the user acts in place. An app has three parts: a tool, a view address that starts with `ui://`, and the HTML behind that address.

When the agent calls the tool, the host reads the tool's declared `ui://` address, fetches the HTML from the server with `resources/read`, and renders it in a sandboxed, cross-origin iframe. The view can call the server's tools itself, read resources, send a message into the conversation with `ui/message`, and add context for the agent with `ui/update-model-context`. A view never has direct access to the host page or the user's credentials.

```csharp
[McpServerTool(Name = "show_food_catalog")]
[McpAppUi(ResourceUri = "ui://food-catalog/food-catalog.html", Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
public async Task<CallToolResult> ShowFoodCatalog()
```

The Food Catalog MCP server in [`src/food-catalog-mcp`](../../../src/food-catalog-mcp) ships two apps: `show_food_catalog` opens the catalog as a sortable table and `open_demand_form` opens a form with a stepper per dish, which books through `submit_demand`. Connecting a server does not create an app; the server must declare a view for a tool.

A view is never the only way to a function. Clients without app support get the same tools as text, and the plain tools stay in place so the agent, and every client that cannot render a view, still reach the function with one tool call. Spend a view on work that repeats, or where a person approves row by row.

Copilot Studio supports MCP apps on agents powered by the Microsoft Copilot harness, in the Copilot Studio preview chat and in Microsoft Copilot; Teams and web chat are not supported. The host provides a subset of the standard, so check the table before a view relies on a host feature.

| MCP Apps capability | In Microsoft Copilot and the preview chat |
|---------------------|--------------------------------------------|
| `tools/call`, `resources/read`, `ui/message`, `ui/update-model-context` | Supported |
| `ui/open-link` | Supported for HTTP and HTTPS |
| Display modes | Inline, and fullscreen in the side pane |
| Tool cancellation, partial tool input, file download, MCP logging | Not supported |

A view declares the external domains it needs in the resource's `_meta.ui.csp` metadata: `connectDomains` for network requests and `resourceDomains` for scripts, images and styles; anything undeclared is blocked. See [MCP apps in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/mcp-apps) and [MCP Apps in Microsoft 365 Copilot](https://learn.microsoft.com/plugins/plugin-mcp-apps).

## Adaptive Cards to MCP apps

Module 4 teaches Adaptive Cards that collect structured input in a Standard agent's topic. On the Microsoft Copilot harness there are no topics and no card for forms, which stopped every agent that needed one. MCP apps are the way across: the form moves from the agent into the MCP server as a view.

In the Microsoft 365 Copilot plugin world, Adaptive Cards remain response templates in a plugin manifest, for API plugins and for MCP plugins with a pinned tool set. They are not something an MCP server returns. The MCP-native route to a richer interface is the app.

| | Adaptive Card in a Standard agent | MCP app on the server |
|---|---|---|
| Form | Topic **Submit Demand** with nine fixed `Input.Number` fields and a Submit button | Tool `open_demand_form`, chosen by the agent from its description, which loads the dishes with price and stock and shows a stepper per dish and a running total |
| Build | Several hundred lines of JSON in the topic, one column set per dish | One HTML file with its own styles and script |
| Submit | Power Fx keeps the rows with a quantity above 0 and the topic answers | The view calls `submit_demand`; the server drops zero quantities, assigns an id and returns the saved lines; the view then writes a message back to the agent with `ui/message` |

Forms for MCP apps are easy to generate: describe the fields, the behavior (stepper, total, validation) and the tools it calls, then test the view in the MCP Inspector before attaching it to an agent. Plan the channel as well: the demand form shows in the preview chat and in Microsoft 365 Copilot Chat, and not in Teams.

## Hands-On Demo

| Demo | Description | Agent type |
|------|-------------|------------|
| [Show the Food Catalog as MCP Apps in the Chat](01-mcp-apps-copilot-demo.md) | The presenter connects the food catalog server to a Microsoft Copilot harness agent, opens the catalog table and the demand form as views in the chat, books a demand from the form, and compares the form with the Adaptive Card it replaces. | Copilot |

## Hands-On Lab

- [Show MCP App Views from the Hosted Food Catalog](../../../labs/03-tools/07-mcp-apps/lab-01-show-mcp-app-views-copilot.md): learners connect the hosted food catalog server to a Microsoft Copilot harness agent, open the catalog table and the demand form in the chat, and book a demand from the view.
