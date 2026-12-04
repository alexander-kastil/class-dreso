---
slide: "04-01"
topic: 04-agent-flows
title: "The Health Advisor's two agent flows"
subtitle: "A prompt step classifies, a review step guards the post"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/pptx/images/04-01-the-health-advisor-s-two-agent-flows.jpg
order: 11
source: demos/03-cs-tools/04-agent-flows/readme.md
deck-slide: 18
---

# The Health Advisor's two agent flows

## Content

- **Check Symptoms** branches on the Outcome of CS-Summarize Patient Symptoms, and **CS-Post to teams** answers the agent at once, then waits for a reviewer

## Speaker Notes

Logging a ticket or posting advice has to happen the same way every time. Agent flows are the deterministic half of a Standard agent: one trigger, a fixed sequence of actions, the same output for the same input.

Flows as tools: a flow becomes a tool with When an agent calls the flow and Respond to the agent, Asynchronous response off, published, and a typical run inside the 100-second action limit. The trigger's inputs are the contract the agent fills, and the outputs are what it gets back.

The first flow: Check Symptoms collects age, gender and symptoms, and the flow returns an Outcome. A Power Fx condition looks for "cleared for light work" and asks a follow-up question when it is missing.

The second flow: it answers the agent first, then waits for a reviewer before it posts to Teams. Actions after Respond to the agent keep running for up to the 30-day flow run limit.

Flow tool or connector tool: one read or write in one service is a connector tool. Several steps in a fixed order, a condition or a person in the middle belong in a flow, billed at 13 Copilot Credits per 100 actions.
