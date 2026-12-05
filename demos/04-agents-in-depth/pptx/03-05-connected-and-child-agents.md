---
slide: "03-05"
topic: 03-multi-agent
title: "Connected agents and child agents"
subtitle: "Publish, describe and reference each specialist"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/03-05-connected-and-child-agents.svg
order: 11
source: demos/04-agents-in-depth/03-multi-agent/readme.md
---

# Connected agents and child agents

## Content

- A **connected agent** turns on **Let other agents connect**
- The parent calls its **last published version**
- A **child agent** ships with the parent, with private knowledge
- Type `/` in the instructions to add an agent as a **reference**

## Speaker Notes

A parent agent can own no knowledge of its own and still answer every request, because it names a specialist for each one.

Connected agents: each is a separate published agent in the same environment with Let other agents connect to and use this one turned on. The parent always calls the last published version, so publish the specialists before the parent.

Child agents: a child lives inside the parent and ships with it. It always receives the parent's context, and its knowledge is invisible to every other agent.

Descriptions: the description on the parent side is a local copy you control. End it with what the specialist does not handle, so neighboring requests stay away from it.

References: select an agent name in the instructions, type a slash and pick the agent. The name becomes a chip, a reference the planner resolves to that agent.
