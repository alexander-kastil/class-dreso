---
slide: "05-02"
topic: 05-connect-foundry-agents
title: "How the planner calls a Foundry agent"
subtitle: "One more choice, picked by the description you write in Copilot Studio"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/05-02-how-the-planner-calls-a-foundry-agent.png
order: 20
source: demos/04-agents-in-depth/05-connect-foundry-agents/readme.md
---

# How the planner calls a Foundry agent

## Content

- A Foundry agent is one more choice for the **planner**
- The **description** written in Copilot Studio is what counts
- The main agent stays the only voice the user hears
- Each call is an extra hop: more latency, citations may drop

## Speaker Notes

Once connected, a Foundry agent sits on the main agent's Agents page next to child agents and connected Copilot Studio agents. The maker keeps the conversation, the channels and the routing; the developer team keeps the specialist's model, tools and versions.

One more choice: the generative orchestrator picks a connected Foundry agent like a tool, a topic or another agent. Under classic orchestration, connected agents aren't available.

Description: the one you enter in Copilot Studio is the one the planner reads. Name the domain, the typical questions and what the specialist doesn't cover, and keep it distinct from every other tool and agent on the main agent.

One voice: the routing rules from the multi-agent topic apply unchanged. The main agent answers the user, the Foundry agent's instructions keep it inside its domain, and tests include questions no specialist covers. Validate the input in Copilot Studio before the external call runs.

Extra hop: each call runs its own model, so expect more latency than for a tool, and Learn's known limitation that citations aren't always kept when an answer comes back from another agent.
