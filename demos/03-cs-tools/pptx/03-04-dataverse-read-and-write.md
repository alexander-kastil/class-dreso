---
slide: "03-04"
topic: 03-connectors
title: "Dataverse: Knowledge Source and Write Target"
subtitle: "Reading and writing business records"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/03-04-dataverse-read-and-write.svg
order: 9
source: demos/03-cs-tools/03-connectors/readme.md
---

# Dataverse: Knowledge Source and Write Target

## Content

- As **knowledge**: up to 15 tables, searched as the signed-in user
- As a **write target**: an agent flow, a connector tool or the Dataverse MCP server
- Reading and writing need **separate design and permissions**
- Writes should **ask the user** before running

## Speaker Notes

Most business answers live in table rows, and Microsoft Dataverse is often where those rows already sit. An agent uses it in two directions.

Reading: a Dataverse knowledge source answers questions over up to 15 tables, searching as the signed-in user. Two people asking the same question can get different answers, because nobody sees a row they could not open in a Dataverse app.

Writing: an agent flow with the Add a new row action, a Dataverse connector tool, or the Dataverse MCP Server (preview) with create and update operations under role-based access control. A connector tool should keep Ask the end user before running on and use end user credentials. Turn off every MCP tool the scenario does not need. The table must sit in the same environment as the agent and the flow.

Knowledge answers questions, tools change rows, and each tool runs with the credentials it is configured for.
