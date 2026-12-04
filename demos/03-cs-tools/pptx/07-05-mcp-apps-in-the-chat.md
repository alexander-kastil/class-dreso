---
slide: "07-05"
topic: 07-mcp
title: "MCP apps in the chat"
subtitle: "A tool result that arrives as an interface the user acts on"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/pptx/images/07-05-mcp-apps-in-the-chat.png
order: 23
source: demos/03-cs-tools/07-mcp/02-mcp-apps/readme.md
deck-slide: 29
---

# MCP apps in the chat

## Content

- The server returns a **UI resource** with the tool result
- The chat renders a picker, table or form the user acts on
- The Food Catalog server ships a **catalog table** and a **demand form**
- Renders in **Microsoft 365 Copilot** and the Copilot Studio preview chat
- Teams and the web chat show the **text answer** only

## Speaker Notes

What changes: a tool result is usually text the agent turns into an answer. An MCP app adds a small interface to the result, so the user picks, sorts or fills in place.

The sample: the Food Catalog MCP server in this repo ships two apps as resources beside its tools, a catalog table and a demand form.

Where it renders: Microsoft 365 Copilot and the Copilot Studio preview chat show the interface. Teams and the web chat show the text answer, so plan the channel before an agent depends on the interface.
