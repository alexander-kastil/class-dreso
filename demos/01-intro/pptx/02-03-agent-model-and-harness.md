---
slide: "02-03"
topic: 02-how-agents-work
title: "Agent, model and harness"
subtitle: "What you design, what reasons, what coordinates"
layout: diagram
media-source: existing
media-file: demos/01-intro/pptx/images/02-03-agent-model-and-harness.jpg
order: 9
source: demos/01-intro/02-how-agents-work/readme.md
---

# Agent, model and harness

## Content

- The **agent** is what you design: instructions, knowledge, tools and boundaries
- The **model** reasons and writes, and models differ in speed, cost and depth
- The **harness** coordinates: when to call the model, what to send, which step runs next
- Same model, different harness: **a different agent**

## Speaker Notes
Three parts shape how an agent works, and only one of them is the part you write.

Agent: your design, with its purpose, instructions, knowledge, tools and limits. It defines the job but doesn't run itself.

Model: generates language and makes the decision for one call; picking a model trades speed and cost against reasoning depth.

Harness: the runtime that decides when to call the model, what to send, how to read the reply and whether a topic, a tool, another agent or an answer comes next. That is why two agents on the same model can behave differently.
