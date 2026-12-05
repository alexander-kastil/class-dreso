---
slide: "05-03"
topic: 04-rest-api
title: "MCP Facade in Front of a Legacy API"
subtitle: "The agent talks MCP, the facade talks REST"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/05-03-mcp-facade-pattern.svg
order: 15
source: demos/03-cs-tools/04-rest-api/readme.md
---

# MCP Facade in Front of a Legacy API

## Content

- A facade exposes a few **MCP tools** and calls the legacy API behind them
- Pro: one server for **every MCP client**, tools found at runtime
- Pro: **task-shaped tools**, apps and elicitation on top
- Con: **another service** to host, secure and monitor
- Con: **per-user sign-in** has to pass through

## Speaker Notes

A legacy API does not have to change to join the MCP world. A facade is a small service that exposes a handful of MCP tools and answers each one by calling the legacy API behind it. It can serve its REST endpoints and an MCP endpoint side by side.

Pros: one server for Copilot Studio, Microsoft 365 Copilot, Copilot Cowork, Microsoft Foundry and other MCP clients. A new operation needs no connector re-import. A few task-shaped tools replace one tool per operation. Descriptions and names live in one place.

Cons: another service to host, secure and monitor. A badly shaped tool set is now your design. Per-user sign-in has to pass through to the legacy API. In the Standard harness MCP tools need generative orchestration and cannot be called from a topic, and governance runs through the custom connector and data policies.

When: choose the facade when several agents or clients need the same managed toolset or the API changes often. Keep the custom connector or REST API tool when one Standard agent needs a stable API once, or a topic must call it at a fixed step.
