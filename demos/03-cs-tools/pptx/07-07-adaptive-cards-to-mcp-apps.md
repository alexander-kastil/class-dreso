---
slide: "07-07"
topic: 07-mcp
title: "Adaptive Cards to MCP apps"
subtitle: "The form moves from the topic into the server"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/07-mcp/02-mcp-apps/_images/food-catalog-mcp-apps-overview.svg
order: 25
source: demos/03-cs-tools/07-mcp/02-mcp-apps/readme.md
---

# Adaptive Cards to MCP apps

## Content

- The Copilot harness has **no topics**, so no Adaptive Card form
- Card: nine fixed `Input.Number` fields in a topic
- App: `open_demand_form` with a stepper per dish and a total
- The view books through `submit_demand` and answers with `ui/message`
- Preview chat and Microsoft 365 Copilot **yes**, Teams **no**

## Speaker Notes

Module 2 teaches Adaptive Cards that collect input in a Standard agent's topic. On the Microsoft Copilot harness there are no topics and no card for forms, so MCP apps are the way across: the form moves into the MCP server as a view.

Plugin world: in Microsoft 365 Copilot, Adaptive Cards remain response templates in a plugin manifest, for API plugins and MCP plugins with a pinned tool set. They are not something an MCP server returns.

Compared: the card is several hundred lines of JSON in the topic Submit Demand, and Power Fx keeps the rows above 0. The app is one HTML file; the agent picks open_demand_form from its description, the view calls submit_demand, the server drops zero quantities and assigns an id.

Channels: the demand form shows in the preview chat and in Microsoft 365 Copilot Chat, not in Teams. Test a generated form in the MCP Inspector before attaching it to an agent.
