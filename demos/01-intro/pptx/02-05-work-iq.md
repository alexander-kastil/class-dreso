---
slide: "02-05"
topic: 02-how-agents-work
title: "Work IQ: context, tools, chat, workspaces"
subtitle: "The work context that grounds Copilot and your agents"
layout: diagram
media-source: existing
media-file: demos/01-intro/pptx/images/02-05-what-work-iq-is.png
order: 11
source: demos/01-intro/02-how-agents-work/readme.md
---

# Work IQ: context, tools, chat, workspaces

## Content

- **Work IQ** grounds Copilot and agents in how your team works
- It reads mail, meetings, chats, files, people and business data
- **Context** and **tools** come ready made, no pipeline to build
- It runs as the **signed-in user** and sees only what they may

## Speaker Notes
In Microsoft 365 a large share of knowledge and tools already exists: Work IQ is the intelligence layer that grounds Copilot and agents in how an organization works.

Data: mail, meetings, Teams chats, OneDrive and SharePoint files, Planner, people and business data from Dynamics 365 and Power Platform, kept as an up-to-date semantic understanding.

Four parts: context as grounded input with no pipeline of your own, tools through the Work IQ MCP server, chat that delegates a whole question to Work IQ as a peer agent, and workspaces for the intermediate results of long-running work.

Security and cost: every request runs as the signed-in user and every tool call is logged. Inside Microsoft 365 Copilot experiences Work IQ comes with the license; custom agents and unlicensed users pay per use in Copilot Credits.

Where it appears: Copilot Chat and the Office apps use it built in, Cowork reaches Microsoft 365 data through it, and Copilot Studio adds it by default to new agents on the Microsoft Copilot harness.
