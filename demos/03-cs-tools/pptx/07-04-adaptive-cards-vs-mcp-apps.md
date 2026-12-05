---
slide: "07-04"
topic: 07-mcp
title: "From Adaptive Cards to MCP Apps"
subtitle: "Forms move from topics into the server"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-04-adaptive-cards-vs-mcp-apps.svg
order: 21
source: demos/03-cs-tools/07-mcp/02-mcp-apps/readme.md
---

# From Adaptive Cards to MCP Apps

## Content

- Standard agents collect input with **Adaptive Cards in topics**
- The Copilot harness has **no topics**, so no card forms
- An **MCP app** is one HTML view the server provides
- In plugins, cards stay **response templates**

## Speaker Notes

Adaptive Cards that collect input belong to a Standard agent's topics. On the Microsoft Copilot harness there are no topics and no card for forms, so MCP apps are the way across: the form moves into the MCP server as a view.

In Microsoft 365 Copilot, Adaptive Cards remain response templates in a plugin manifest, for API plugins and MCP plugins with a pinned tool set. They are not something an MCP server returns.

Compared: a card is JSON in a topic, with Power Fx for validation. An app is one HTML file; the agent picks it from the tool description, the view calls a server tool and reports back with ui/message. Channels matter: the form shows in the preview chat and in Microsoft 365 Copilot Chat, not in Teams. Test a generated form in the MCP Inspector before attaching it to an agent.
