---
slide: "00-01"
topic: 03-cs-tools
title: "Tools in Copilot Studio"
subtitle: "Grounded agents answer, tooled agents act"
layout: content
media-source: existing
media-file: demos/03-cs-tools/pptx/images/00-01-tools-in-copilot-studio.jpg
order: 1
source: demos/03-cs-tools/readme.md
---

# Tools in Copilot Studio

## Content

- A grounded agent answers questions; a **tooled agent acts** on real systems
- Six tool types: **prompt, connector, agent flow, REST API, computer use, MCP server**
- Dataverse is both a knowledge source and a **write target** for tools
- The orchestrator picks a tool by its **name and description**

## Speaker Notes

A Standard agent that only reads knowledge can answer questions. A tooled agent can also act: it runs a prompt, writes a record, posts a message, calls an API, drives a screen or reaches an MCP server. Adding a tool is a configuration task on the agent's Tools page.

Each tool type has a job it does best, and choosing the right one is the maker skill. A prompt gives a fixed instruction and answer format, a connector reaches one operation of a service, an agent flow runs fixed steps, a REST API tool or custom connector reaches an API, computer use drives interfaces that have no API, and an MCP server publishes a toolset many agents share.

Tools, MCP and workflows return for Microsoft Copilot harness agents, so the concepts carry across both agent types.

The agenda follows the module: prompts, connectors, agent flows, REST and custom connectors, computer use and MCP servers.
