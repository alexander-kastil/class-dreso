---
slide: "03-01"
topic: 03-connectors
title: "Connector Tools: One Action, One Tool"
subtitle: "Prebuilt Power Platform connectors"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/03-01-connector-action-as-tool.svg
order: 6
source: demos/03-cs-tools/03-connectors/readme.md
---

# Connector Tools: One Action, One Tool

## Content

- Each connector **action** you add becomes **one tool**
- Added from **Tools, Add a tool, Connector**
- **Standard** connectors on every plan, **premium** on select plans
- **Copilot connectors** bring content in; Power Platform connectors act

## Speaker Notes

Connector tools are the first choice when the system is a supported service and the agent needs one defined resource and operation. Each action of a Power Platform connector that you add becomes one tool, and you choose which actions the agent may call.

Standard connectors such as SharePoint come with every Copilot Studio plan; premium connectors come with select plans.

A connector tool runs one action. When a request needs several actions in a fixed order, those steps belong in an agent flow.

Copilot connectors are a different thing: they bring business content into Microsoft 365 for answers, beside the Power Platform connectors that act. A synced connector indexes ahead of time; a federated connector queries the source live over MCP and is an early access preview.
