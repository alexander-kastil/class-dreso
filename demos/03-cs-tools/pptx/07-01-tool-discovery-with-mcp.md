---
slide: "07-01"
topic: 07-mcp
title: "Tool discovery with MCP"
subtitle: "A connector is fixed at import, an MCP server lists its tools at runtime"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/pptx/images/07-01-tool-discovery-with-mcp.jpg
order: 19
source: demos/03-cs-tools/07-mcp/01-own-mcp-server/readme.md
deck-slide: 26
---

# Tool discovery with MCP

## Content

- A **custom connector** keeps the operations of the OpenAPI file you imported
- An **MCP server** answers `tools/list` at runtime with its current tools
- Tool descriptions come from the server's `[Description]` attributes, so a vague one is fixed there
- **Adding a tool** means adding a method and restarting the server
- MCP needs **generative orchestration**, and topics cannot call a server directly

## Speaker Notes

A connector is a design-time contract, an MCP server a runtime one. The diagram puts the two HR labs of this module side by side: the REST API lab's connector on top, the MCP lab's server below.

Custom connector: you import an OpenAPI file and map each operation to a tool. The tool list stays fixed until you import the file again and re-add the operation.

MCP server: the agent asks the server which tools exist, and Copilot Studio reflects added, changed and removed tools on its own. On the agent the whole server is one tool, and its settings page lists the server's tools.

Descriptions: in the HR server each tool is a C# method marked [McpServerTool], and its [Description] attributes become what the orchestrator reads. A maker cannot enrich them in Copilot Studio.

Adding a tool: a new method plus a restart, and connected agents discover it the next time they list the tools. Copilot Studio supports the Streamable HTTP transport only, so a server has to sit behind an HTTPS URL.

Orchestration: only the orchestrator decides when to call one of the server's tools, so MCP does not work with classic orchestration. Learn's guidance: use MCP when several agents share a toolset or the upstream API changes often.
