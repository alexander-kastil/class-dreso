---
slide: "07-05"
topic: 06-mcp
title: "Elicitation: Asking in the Middle of a Task"
subtitle: "Form mode and URL mode"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-05-mcp-elicitation.svg
order: 22
source: demos/03-cs-tools/06-mcp/03-elicitation-and-tasks/readme.md
---

# Elicitation: Asking in the Middle of a Task

## Content

- The server **pauses** a tool call and asks the user
- **Form mode** for structured data, **URL mode** for secrets and payments
- Answers: **accept, decline or cancel**
- No elicitation support: fall back to an **app view**

## Speaker Notes

Elicitation is the standard way for a server to stop in the middle of a tool call and ask the user for input or approval. The server checks the client's declared capabilities first.

Two modes: form mode for structured, non-sensitive data; URL mode for passwords, keys or payments, where the user goes to an external page and the answers never pass through the client.

Answers: accept with data, decline or cancel, and the server decides what each means; for example only an accepted confirmation books anything. A server can also hand the request back and resume later with the state it was given.

Copilot Cowork supports form mode only: flat forms of strings, numbers, booleans and enums, no secrets, five to seven fields at most, one pending form at a time. For nested data or a preview, use an MCP app.
