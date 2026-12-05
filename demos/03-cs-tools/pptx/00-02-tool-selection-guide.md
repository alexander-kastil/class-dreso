---
slide: "00-02"
topic: 03-cs-tools
title: "Choosing a Tool Type"
subtitle: "Knowledge source, tool or connected agent"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/00-02-tool-selection-guide.svg
order: 2
source: demos/03-cs-tools/readme.md
---

# Choosing a Tool Type

## Content

- Ask first: what does a **good response** look like?
- Content is a **knowledge source**, a current value or change is a **tool**
- Among tools: connector, MCP server, agent flow, IQ tool
- Every tool runs as somebody: **end user or maker** credentials

## Speaker Notes

Integration guidance starts with the request, not with the tool. A passage from a policy is knowledge. A current value from another system or a changed record is a tool. An assessment only a specialist can make belongs to a connected agent.

Among tools the order of preference is a connector first, an MCP server for custom or internal systems, a workflow or agent flow for a fixed sequence, and an IQ tool when the context already lives in Foundry, Fabric or Microsoft 365. Leave ambiguous requests to the agent's reasoning and put steps that never change into a flow.

Every approach then runs as somebody. With end user credentials the agent reaches only what the signed-in user may access; with maker-provided credentials everyone acts with the maker's access, so give those credentials only the permissions the agent needs. A data policy can block a tool so that it shows as disabled.
