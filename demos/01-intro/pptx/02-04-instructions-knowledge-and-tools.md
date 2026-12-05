---
slide: "02-04"
topic: 02-how-agents-work
title: "Instructions, knowledge and tools"
subtitle: "The three parts you design in every agent"
layout: diagram
media-source: existing
media-file: demos/01-intro/pptx/images/02-04-what-you-design-in-every-agent.png
order: 10
source: demos/01-intro/02-how-agents-work/readme.md
---

# Instructions, knowledge and tools

## Content

- **Instructions** decide how the agent behaves: role, tone and scope
- **Knowledge** grounds answers in your content when it needs facts
- **Tools** fetch live data or act, often through an MCP server
- A weak agent is thin in one part: **name which one** to fix it

## Speaker Notes
Every agent is designed from the same three parts; the model and the harness run that design.

Instructions: the system prompt sets role, tone and rules, and naming the scope and what to do when the answer is missing cuts down confident wrong answers.

Knowledge: Retrieval Augmented Generation fetches relevant snippets at question time, and the semantic index finds them by meaning, so a search for time off policy also matches annual leave. Sources are SharePoint sites, uploaded files, Dataverse tables or Bing custom search.

Tools: a REST connector, an MCP server or a Power Automate flow fetches live data or acts. An MCP server describes its tools once, and any MCP-aware host discovers and calls them.

Thin part: confident wrong answers point to knowledge or instructions, off-topic answers to instructions, and missing current data to tools.
