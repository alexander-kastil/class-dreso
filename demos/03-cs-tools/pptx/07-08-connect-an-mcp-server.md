---
slide: "07-08"
topic: 06-mcp
title: "Connecting an MCP Server to an Agent"
subtitle: "Selection by description"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-08-connect-an-mcp-server.svg
order: 25
source: demos/03-cs-tools/06-mcp/04-mcp-in-copilot-studio/readme.md
---

# Connecting an MCP Server to an Agent

## Content

- The onboarding wizard asks for **name, description, URL** and authentication
- The agent **discovers the server's tools**, no tool list needed
- The orchestrator selects a tool by its **description**
- A reply with **no tool call** in the activity map came from the model alone

## Speaker Notes

Connecting a server in Copilot Studio is a short wizard: a name, a description the orchestrator reads, the server URL and the authentication option. The wizard needs no tool list, because the agent discovers the tools from the server.

The orchestrator's choice: the server description and the tool descriptions are what the orchestrator reads, so write them in the users' words. The activity map shows which tool ran and which inputs it received.

The check: when a reply contains facts the server could not know, the orchestrator answered without calling it and the activity map shows no tool call. A server's search semantics bind the agent too: a search that matches single names only returns nothing for a full name.
