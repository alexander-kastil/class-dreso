# Own MCP Server: C# SDK

This subtopic is also the introduction to MCP: it explains what a server gives an agent, how runtime discovery differs from a connector, and how the C# MCP SDK builds a server.

## What an MCP server gives an agent

MCP is an open protocol for connecting language model applications to tools and data. A server can offer three kinds of capability, and Copilot Studio uses two of them.

| Capability | What it is | Used by Copilot Studio |
|------------|------------|------------------------|
| Tools | Functions the model can call to perform an action, such as `add_employee` | Yes |
| Resources | File-like data the agent reads for context, such as an API response or file contents | Yes, when the server returns the resource as the output of one of its tools |
| Prompts | Predefined prompt templates for specific tasks | No |

On the agent, the whole server appears as one tool on the **Tools** page. Its settings page lists the server's tools and a sample of its resources with their names and descriptions, so a maker can see what the agent can reach without opening the server's code.

## Design-time contract versus runtime discovery

A custom connector is a design-time contract: you import an OpenAPI file, map each operation to a tool, and the tool list stays fixed until you import the file again. An MCP server is a runtime contract: the agent asks the server which tools exist, and Copilot Studio reflects added, changed, and removed tools automatically.

![Two lanes: a custom connector imports an OpenAPI file at design time into four fixed operations, while an agent asks the HR MCP Server for its six tools with tools/list at runtime.](../pptx/images/08-01-tool-discovery.svg)

That shift has a cost as well as a benefit. The server owns the tool descriptions, so a maker cannot enrich them in Copilot Studio with extra context about when to call a tool; a vague description has to be fixed on the server. Topics cannot call an MCP server directly, and MCP needs generative orchestration, because only the orchestrator decides when to call one of the server's tools.

| | Connector or REST API tool | MCP server |
|---|---|---|
| Where tool descriptions live | In Copilot Studio, per agent | On the server, shared by every client |
| A new operation appears | After you re-import and re-add it | At runtime, without changing the agent |
| Called from a topic | Yes | No |
| Works with classic orchestration | From topics only | No |
| Best fit | One agent, a stable API, or a quick prototype | Many agents sharing a toolset, or an API that changes often |

Microsoft's guidance follows that table: use MCP when several agents need the same managed toolset or when upstream APIs change often, and call the API directly when no MCP server exists or you are prototyping quickly.

## Own server: the C# MCP SDK

The Food Catalog MCP server in [`src/food-catalog-mcp`](../../../src/food-catalog-mcp) is a .NET 10 web app on the official C# MCP SDK, version 2.4.0, with the `ModelContextProtocol.Extensions.Apps` and `ModelContextProtocol.Extensions.Tasks` packages beside `ModelContextProtocol.AspNetCore`. It serves its REST controllers and the MCP endpoint `/api/mcp` from one app, which is the facade pattern from [Custom Connectors & REST APIs](../04-rest-api/readme.md) in practice.

| Part | What it shows |
|------|---------------|
| `[McpServerTool]` methods in `FoodCatalogTools.cs` | Seven catalog tools; the description text is what the orchestrator reads |
| `[McpAppUi]` in `CatalogTools.cs` and `DemandTools.cs` | A tool that declares a `ui://food-catalog/...` view |
| `Resources/` | The view HTML served through `resources/read` |
| `submit_demand` in `DemandTools.cs` | A capability check and an elicitation form with a fallback |
| `run_reorder_check` in `ReorderTools.cs` | A tool that runs as a task when the client supports it |
| `Program.cs` | `AddMcpServer()` with the HTTP transport, tools, resources, apps and tasks, and `MapMcp("/api/mcp")` |

A tool is a method with two attributes, and its `[Description]` is the contract the model reads. The HR MCP server in `src/hr-mcp-server` is the smallest version of the same idea: six tools, no views, no tasks.

```csharp
[McpServerTool(Name = "run_reorder_check")]
public async Task<List<ReorderItem>> RunReorderCheck(CancellationToken cancellationToken = default)
```

Check that an answer really came from the server. When a reply names people or dishes the server does not hold, the orchestrator answered without calling it, and the activity map shows no tool call. The server's search semantics bind the agent too: while the deployed HR `search_employees` matched only single names, a full-name request returned an empty list and the agent refused to book.

## Hands-On Demo

| Demo | Description | Agent type |
|------|-------------|------------|
| [Schedule Restaurant Staff Through an HR MCP Server](01-mcp-own-server-standard-demo.md) | The presenter rebuilds CS-Restaurant HR Manager, connects the repository's HR MCP server through the onboarding wizard, finds staff by role and language, books two shifts after a confirmation, and mails the schedule with an Outlook tool. | Standard |

## Hands-On Lab

- [Give an Agent MCP Tools on the Hosted Server](../../../labs/03-tools/06-own-mcp-server/lab-01-give-an-agent-mcp-tools-standard.md): learners give their HR Agent the HR MCP server deployed for the class, connect per user, test its six tools, and publish the HR Agent to Microsoft 365 Copilot.
- [Answer Country Questions with a Published MCP Connector](../../../labs/03-tools/06-own-mcp-server/lab-02-answer-country-questions-with-an-mcp-connector-standard.md): learners add the Countries MCP connector, whose C# custom code is the MCP server, to a new Country Explorer agent, test its six tools one by one, chain three of them in one question, and see how the agent handles requests beyond the script's limits.
