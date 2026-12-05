---
slide: "08-01"
topic: 03-cs-tools
title: "Matching Tool Types to Jobs"
subtitle: "One tool type per job"
layout: content
media-source: existing
media-file: demos/03-cs-tools/pptx/images/08-01-takeaways.jpg
order: 30
source: demos/03-cs-tools/readme.md
---

# Matching Tool Types to Jobs

## Content

- **Prompt** for a fixed instruction, **agent flow** for fixed steps
- **Connector** or **REST API** for one service, **MCP** for a shared toolset
- **Computer use** only where no API exists
- Write **name and description** in your users' words
- Confirm changes, choose **credentials** on purpose, read the activity map

## Speaker Notes

This closing slide collects one point per tool type.

Tool by job: a prompt gives a fixed instruction and format, a flow runs the same steps every time, a connector or REST API reaches one service, an MCP server suits several agents sharing a toolset or an API that changes often. Computer use is the route for systems that leave no other door; when an API exists, use it.

Name and description carry most of the weight when the orchestrator chooses, and a description can even set the call order. Rename every tool after Add and configure, because wizard names do not carry over.

Confirmation and credentials: Ask the end user before running guards anything that sends, writes or deletes. End user credentials are the default; maker-provided credentials act with the author's access for everyone.

The activity map shows the tool calls and the inputs the agent prepared. A reply with no tool call in the map came from the model alone.
