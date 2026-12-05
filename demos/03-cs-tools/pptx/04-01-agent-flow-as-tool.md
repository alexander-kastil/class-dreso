---
slide: "04-01"
topic: 04-agent-flows
title: "Agent Flows as Tools"
subtitle: "Deterministic automation for an agent"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/04-01-agent-flow-as-tool.svg
order: 10
source: demos/03-cs-tools/04-agent-flows/readme.md
---

# Agent Flows as Tools

## Content

- A flow runs **fixed steps**: same input, same output
- **When an agent calls the flow** in, **Respond to the agent** out
- Published, **Asynchronous response off**, about 100 seconds
- One service operation: connector tool; several steps: **flow**

## Speaker Notes

Logging a ticket or posting advice has to happen the same way every time. Agent flows are the deterministic half of a Standard agent: one trigger, a fixed sequence of actions, the same output for the same input.

A flow becomes a tool with the When an agent calls the flow trigger and the Respond to the agent action. It must be published, keep both, have Asynchronous response off and finish a typical run inside the 100-second action limit. The trigger's inputs are the contract the agent fills, and the outputs are what it gets back.

Flow tool or connector tool: one read or write in one service is a connector tool. Several steps in a fixed order, a condition or a person in the middle belong in a flow, billed at 13 Copilot Credits per 100 actions. Actions after Respond to the agent keep running for up to the 30-day flow run limit.
