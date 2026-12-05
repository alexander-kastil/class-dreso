---
slide: "03-03"
topic: 03-multi-agent
title: "Child agent or connected agent"
subtitle: "Two ways to split an agent once sharper descriptions no longer help"
layout: diagram-full
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/03-03-child-agent-or-connected-agent.png
order: 9
source: demos/04-agents-in-depth/03-multi-agent/readme.md
---

# Child agent or connected agent

## Content

- Start with one agent; split when a boundary or a team calls for it

## Speaker Notes

A single agent with many components eventually confuses its own planner. Learn's rule of thumb puts that point at about 30 to 40 choices of tools, topics and agents, earlier when several descriptions sound alike. Sharpen the descriptions first; when that no longer helps, move groups of components into agents of their own.

Child agent: it lives inside the main agent and is published with it. The same maker maintains it, it always receives the parent's context, it has its own tool limits, and it suits one task or intent such as resetting a password.

Connected agent: a separate published Copilot Studio agent in the same environment, often owned by another team with its own lifecycle. It keeps its own settings, model and channels, receives history only while Pass conversation history to this agent stays selected, and can serve several main agents as a shared domain service.

Cost of a hop: every called agent runs its own orchestration, so each hop adds latency, and each extra agent widens what you test and govern. Learn's advice is to start with one agent and split only for a clear need for modularity or a boundary one agent shouldn't cross.

Task agents: the main agent starts one at runtime for a piece of work, guided by instructions or skills, with nothing to publish. They are available only in environments on the early release cycle.
