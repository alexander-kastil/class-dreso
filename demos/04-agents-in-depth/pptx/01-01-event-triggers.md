---
slide: "01-01"
topic: 01-autonomous-agents
title: "Event triggers"
subtitle: "A Power Automate flow prompts the agent when an event happens"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/01-01-event-triggers.svg
order: 2
source: demos/04-agents-in-depth/01-autonomous-agents/readme.md
---

# Event triggers

## Content

- An **event trigger** fires on an event in another system
- It sends the agent a **payload** with the event's data
- The **instructions** decide which tools and topics run
- Behind every trigger sits a **Power Automate flow**

## Speaker Notes

An autonomous agent reacts to an event instead of a typed message: a new list item, an email, a completed Planner task or a set time.

Event trigger: Learn describes it as one part of a three-part workflow. The trigger registers the event, sends a payload, and the agent's instructions choose among the tools and topics the maker gave it; the agent never invents a new action.

Payload: each trigger ships a default, such as Use content from Body. The payload says how to react to this one event, and the agent instructions keep the rules that apply to every run.

The flow: Edit in Power Automate opens the flow behind the trigger, the event followed by an action that prompts the agent. Almost any event Power Automate can listen to can start an agent, and event triggers need generative orchestration.
