---
slide: "07-07"
topic: 06-mcp
title: "Tool Discovery: Connector Contract or MCP Runtime"
subtitle: "Design time against runtime"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-07-tool-discovery-runtime.svg
order: 24
source: demos/03-cs-tools/06-mcp/04-mcp-in-copilot-studio/readme.md
---

# Tool Discovery: Connector Contract or MCP Runtime

## Content

- A **custom connector** keeps the operations you imported
- An **MCP server** answers `tools/list` at runtime
- Descriptions come from the **server**, not from the maker
- MCP needs **generative orchestration**; topics cannot call a server

## Speaker Notes

A connector is a design-time contract, an MCP server a runtime one.

Custom connector: you import an OpenAPI file and map each operation to a tool. The tool list stays fixed until you import the file again and re-add the operation.

MCP server: the agent asks the server which tools exist, and Copilot Studio reflects added, changed and removed tools on its own. On the agent the whole server is one tool, and its settings page lists the server's tools. A maker cannot enrich the descriptions in Copilot Studio; the server author writes them.

Only the orchestrator decides when to call one of the server's tools, so MCP does not work with classic orchestration. Use MCP when several agents share a toolset or the upstream API changes often.
