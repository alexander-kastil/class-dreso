---
slide: "03-01"
topic: 03-multi-agent
title: "Generative orchestration"
subtitle: "How the planner turns a request into a multi-step plan"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/03-01-generative-orchestration.jpg
order: 7
source: demos/04-agents-in-depth/03-multi-agent/readme.md
---

# Generative orchestration

## Content

- The planner reads a request and picks **topics, tools, knowledge and other agents** to answer it
- The **description** weighs most in that choice, then the name
- One plan can chain **several steps** and writes one reply from what they returned
- Event triggers, deep reasoning and other agents all need **generative orchestration**

## Speaker Notes

Every topic of this module sits on one planning layer, and this one opens it up: what the planner reads when it chooses, and how agents that call other agents follow from it.

How it chooses: Learn names the description as the most important factor, followed by the name and the names and descriptions of inputs and outputs. You describe what each component does instead of predicting every phrasing.

Several steps: "I need store hours and the nearest store" chains two topics in one turn. The planner asks for any required input it can't fill from context, then writes one answer from everything the steps returned.

Classic or generative: you switch under Settings, Generative AI, Orchestration. Classic picks one topic per turn by trigger phrases and keeps scripted voice agents predictable; triggers, MCP servers and other agents need generative orchestration.

Overlap: two similar descriptions make the choice unpredictable, and Learn's rule of thumb says one agent gets confused at about 30 to 40 choices. Sharpen the descriptions first, then split work into child or connected agents.
