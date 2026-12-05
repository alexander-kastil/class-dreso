---
slide: "05-05"
topic: 05-connect-foundry-agents
title: "External agent calls in the activity map"
subtitle: "The node shows when the specialist ran and what it received"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/05-05-external-agent-calls-in-the-activity-map.svg
order: 23
source: demos/04-agents-in-depth/05-connect-foundry-agents/readme.md
---

# External agent calls in the activity map

## Content

- The agent node appears only after the confirmation
- Its input carries the **Agent Id** of the Foundry agent
- The reply returns to the main agent, which answers the user
- Each hop runs its own model: more **latency**, citations may drop

## Speaker Notes

The activity map proves the order of the instructions: the questions, the confirmation, and only then the call to Microsoft Foundry.

The node: after the confirmation, the map shows the connected Foundry agent with Interpreting tool intent, Preparing tool inputs and Executing tool action. The input is the Agent Id, the value that selects the agent inside the project.

The answer: the specialist's reply comes back to the main agent, which stays the only voice the user hears and presents the result.

Limits: every call adds a hop with its own model run, and Learn notes that citations aren't always kept when an answer comes back from another agent.

Responsibility: Learn puts a connected external agent on the maker. Check what data reaches Foundry and agree with the developer team whether your agent relies on a pinned version or on the latest one.
