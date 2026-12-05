---
slide: "04-03"
topic: 04-agent-365
title: "Agent Actions, Management Rules and the Tools Registry"
subtitle: "Owners, installs, blocks and the tools agents may call"
layout: content
media-source: nano-banana
media-file: demos/05-maintaining/pptx/images/04-03-agent-actions-tools.jpg
subject: object
visual-prompt: >
  A still life on a smooth matte white laminate surface with no wood grain, planks or wooden floor: a blank sheet with empty table rows, one row marked with a mint highlighter, a pen across it and a white cup of coffee beside it, no printed or handwritten words. A single continuous photograph with no film border, frame edge or any text, 2:3 portrait, subject centred.
order: 18
source: demos/05-maintaining/04-agent-365/readme.md
---

# Agent Actions, Management Rules and the Tools Registry

## Content

- **Install**, **block**, **delete** and **assign new owner** per agent
- **Management rules** apply the same actions in bulk
- **Security templates** bundle Entra, SharePoint, Purview and Defender protections
- The **Tools registry** blocks plugins, skills, MCP servers and connectors

## Speaker Notes

Admins act on single agents and on the whole estate.

Actions: install for all users or groups, block and unblock, delete with a 30-day restore window, and assign a new owner to ownerless Agent Builder or Copilot Studio agents.

Management rules: install for a group, reassign ownerless agents, block ownerless agents nobody uses, apply a template and reject requests that waited too long.

Tools: blocking a plugin leaves its MCP servers available to other plugins, so a risky server is blocked as a server, and MCP approval and Entra consent are two separate steps.

Roles and licensing: Global and AI Administrators manage, readers view, and Agent 365 comes with Microsoft 365 E7 or as a standalone license.
