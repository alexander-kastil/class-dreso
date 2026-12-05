---
slide: "07-02"
topic: 07-mcp
title: "MCP Apps: Interfaces in the Chat"
subtitle: "A tool result the user acts on"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-02-mcp-apps-in-chat.svg
order: 19
source: demos/03-cs-tools/07-mcp/02-mcp-apps/readme.md
---

# MCP Apps: Interfaces in the Chat

## Content

- The server returns a **UI resource** with the tool result
- The chat renders a **picker, table or form**
- Renders in **Microsoft 365 Copilot** and the Copilot Studio preview chat
- Teams and the web chat show the **text answer** only

## Speaker Notes

A tool result is usually text the agent turns into an answer. An MCP app adds a small interface to the result, so the user picks, sorts or fills in place and the outcome returns to the agent.

Where it renders: Microsoft 365 Copilot and the Copilot Studio preview chat show the interface. Teams and the web chat show the text answer, so plan the channel before an agent depends on the interface.

A server ships its apps as resources beside its tools, for example a table view and an input form.
