---
slide: "07-09"
topic: 06-mcp
title: "Write Tools: Confirmation and Per-Tool Enablement"
subtitle: "Limiting what an agent may call"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-09-mcp-write-tools-confirmation.svg
order: 26
source: demos/03-cs-tools/06-mcp/04-mcp-in-copilot-studio/readme.md
---

# Write Tools: Confirmation and Per-Tool Enablement

## Content

- Reads are harmless, **writes change a system**
- Add a guideline: **confirm changes before finalizing**
- **Allow all** is on by default; switch it off and enable tools one by one
- A confirmation tool needs a **Message to display**

## Speaker Notes

A read is harmless, a write changes data. An instruction such as always confirm changes before finalizing makes the agent stop before it calls a write tool; before the confirmation the activity map shows no write call.

Allow all: all server tools are on by default. Turn it off and switch off destructive tools, so an agent can never delete records and tools the server adds later stay off until you turn them on.

For tools that send or change something, such as an Outlook tool, keep Ask the end user before running on. It needs a Message to display, or the call fails because no confirmation message has been set.
