---
slide: "07-08"
topic: 07-mcp
title: "Elicitation: ask in the middle of a task"
subtitle: "The server stops, the user answers, the server continues"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/07-mcp/03-elicitation-and-tasks/_images/elicitation-and-tasks-overview.svg
order: 26
source: demos/03-cs-tools/07-mcp/03-elicitation-and-tasks/readme.md
---

# Elicitation: ask in the middle of a task

## Content

- **Form mode** for structured data, **URL mode** for secrets and payments
- The user answers `accept`, `decline` or `cancel`
- The server checks the client's capabilities first
- Without elicitation the demand form view is the fallback
- Copilot Cowork supports **form mode** only

## Speaker Notes

Elicitation is the standard way for a server to stop in the middle of a tool call and ask the user for input or approval.

Two modes: form mode for structured, non-sensitive data; URL mode for passwords, keys or payments, where the user goes to an external page and the answers never pass through the client.

Answers: accept with data, decline or cancel, and the server decides what each means. A server can also hand the request back and resume later with the state it was given.

The food catalog: when the client declares form-mode elicitation and a quantity exceeds stock, submit_demand asks for a delivery date and a confirmation. Accept with the box ticked books with the date; decline, cancel or an unticked box books nothing.

Copilot Cowork: form mode only, flat forms of strings, numbers, booleans and enums, no secrets, five to seven fields at most, one pending form at a time. For nested data or a preview, use an MCP app.
