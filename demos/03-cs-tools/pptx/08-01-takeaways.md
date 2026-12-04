---
slide: "08-01"
topic: 03-cs-tools
title: "Takeaways"
subtitle: "Pick the tool by the job"
layout: content
media-source: existing
media-file: demos/03-cs-tools/pptx/images/08-01-takeaways.jpg
order: 31
source: demos/03-cs-tools/readme.md
deck-slide: 33
---

# Takeaways

## Content

- A **prompt** for the canteen order, an **agent flow** for fixed steps, a connector or REST API for one service
- **MCP** for a toolset many agents share, **computer use** only where no API exists
- The orchestrator chooses by **name and description**, so write them in your users' words
- Rows, posts, shifts and mails go out **after a confirmation**, with credentials you chose on purpose
- The **activity map** shows which tool ran and what it was given

## Speaker Notes

This closing slide collects one point per step of the path. Each one came up in a demo of this module.

Tool by job: a prompt gives a fixed instruction and format, a flow runs the same steps every time, a connector or REST API reaches one service. The canteen order ran on a prompt first and on live stock from the API later.

MCP and computer use: an MCP server suits several agents sharing a toolset or an API that changes often. Computer use is the route for systems that leave no other door; when an API exists, use it.

Name and description: they carry most of the weight when the orchestrator chooses, and a description can even set the call order. Rename every tool after Add and configure, because wizard names don't carry over.

Confirmation and credentials: Ask the end user before running guards anything that sends, writes or deletes. End user credentials are the default; maker-provided credentials act with your access for everyone.

Activity map: it shows the tool calls and the inputs the agent prepared. A reply with no tool call in the map came from the model alone.
