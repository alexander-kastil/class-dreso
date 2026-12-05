---
slide: "07-01"
topic: 07-mcp
title: "Building an MCP Server with the C# SDK"
subtitle: "Tools, resources, apps and tasks"
layout: split-code
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-01-mcp-server-building-blocks.svg
order: 18
source: demos/03-cs-tools/07-mcp/01-own-mcp-server/readme.md
---

# Building an MCP Server with the C# SDK

## Content

```csharp
builder.Services.AddMcpServer()
    .WithHttpTransport(o => o.Stateless = true)
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithMcpApps()
    .WithTasks(taskStore, ...);
```

- An MCP server publishes **tools, resources, apps** and **tasks**
- **Streamable HTTP** transport behind an HTTPS URL
- Descriptions come from the server code
- A new tool is a **method plus a restart**

## Speaker Notes

The Model Context Protocol moves the description of tools to the service: an MCP server publishes its own tools with names, descriptions, inputs and outputs, and every agent that connects discovers them when it runs.

With the official C# MCP SDK a server is an ASP.NET Core app that registers the transport and the parts it offers: tools and resources found by assembly scanning, apps for views in the chat and a task store for long-running calls. Each tool is a method marked with an attribute, and its description attribute becomes what the orchestrator reads.

Copilot Studio supports the Streamable HTTP transport only, so a server has to sit behind an HTTPS URL. One app can serve REST controllers and the MCP endpoint side by side, which is the facade pattern in practice.
