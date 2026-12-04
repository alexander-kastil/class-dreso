---
slide: "07-04"
topic: 07-mcp
title: "Own server with the C# MCP SDK"
subtitle: "The food catalog server and its parts"
layout: split-code
media-source: existing
media-file: demos/03-cs-tools/pptx/images/07-04-food-catalog-server-crop.png
order: 22
source: demos/03-cs-tools/07-mcp/01-own-mcp-server/readme.md
crop-of: demos/03-cs-tools/07-mcp/02-mcp-apps/_images/food-catalog-mcp-apps-overview.svg
---

# Own server with the C# MCP SDK

## Content

- A tool is a method with two attributes; its `[Description]` is what the model reads

```csharp
builder.Services.AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true)
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithMcpApps()
    .WithTasks(taskStore, ...);
```

## Speaker Notes

The Food Catalog MCP server in src/food-catalog-mcp is a .NET 10 web app on the official C# MCP SDK 2.4.0, with ModelContextProtocol.Extensions.Apps and ModelContextProtocol.Extensions.Tasks beside ModelContextProtocol.AspNetCore.

One app: it serves its REST controllers and the MCP endpoint /api/mcp, which is the facade pattern from the REST topic in practice.

The parts: seven catalog tools in FoodCatalogTools.cs, McpAppUi in CatalogTools.cs and DemandTools.cs, the view HTML under Resources, submit_demand with the elicitation form and its fallback, run_reorder_check in ReorderTools.cs as a task.

Program.cs: AddMcpServer with the HTTP transport, tools, resources, apps and tasks, and MapMcp at /api/mcp. Only run_reorder_check gets the optional task mode.

The HR MCP server in src/hr-mcp-server is the smallest version of the same idea: six tools, no views, no tasks.
