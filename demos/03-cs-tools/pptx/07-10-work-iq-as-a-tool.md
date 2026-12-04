---
slide: "07-10"
topic: 07-mcp
title: "Work IQ as a tool"
subtitle: "The user's work context, scoped by workload"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/07-mcp/05-microsoft-iq/_images/work-iq-tool-overview.svg
order: 28
source: demos/03-cs-tools/07-mcp/05-microsoft-iq/readme.md
---

# Work IQ as a tool

## Content

- A **managed MCP tool**, on by default in Copilot harness agents
- Scoped by **whole workloads**: mail, Teams, calendar, files, people
- Standard agents keep the older **workload tools** only
- Runs as the signed-in user on **Copilot Credits**
- From your own app: **A2A** to the Work IQ endpoint

## Speaker Notes

Work IQ is Microsoft's intelligence layer over how people work in Microsoft 365: mail, meetings, chats, files and people. In Copilot Studio it is a managed MCP tool, generally available on the Microsoft Copilot harness and added by default to every new agent there.

Scope: SharePoint, OneDrive, Outlook mail, Teams, Calendar and People are on by default; Business apps is a preview workload. Selection is whole workloads only. Write operations are on by default within the user's permissions, and admins govern the tool in the Microsoft 365 admin center.

Standard agents: no Work IQ tool, only the older workload tools, which Learn describes as a legacy experience on standard licensing.

Three ways in: the Work IQ tool in a Copilot harness agent, the Work IQ MCP server for a coding agent, and Work IQ over A2A from your own app. The class repository's work-iq-client signs in with MSAL, sends one SendMessage request with A2A version 1.0 and prints the answer with its citations.
