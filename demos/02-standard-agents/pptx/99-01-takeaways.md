---
slide: "99-01"
topic: 02-standard-agents
title: "Takeaways"
subtitle: "Key concepts of Standard agents"
layout: content
media-source: existing
media-file: demos/02-standard-agents/pptx/images/99-01-takeaways.jpg
order: 26
source: demos/02-standard-agents/readme.md
---

# Takeaways

## Content

- Write **instructions** that state the job, the limits and how a conversation ends
- Give every knowledge source and topic a **description** the orchestrator can choose by
- Trust an answer once its **citation** opens the source
- Keep fixed paths in **topics**, logic in **Power Fx** and multi-field input on **Adaptive Cards**
- Users chat with the **published** version, and only once you share it

## Speaker Notes

The module closes with the habits that make a Standard agent predictable.

Instructions: a blank agent answers anything. Instructions that state the job, the limits, the steps and how a conversation ends keep it in scope.

Descriptions: generative orchestration reads the description of every source and topic to decide what answers. Each one needs its own.

Citations: with ungrounded answers allowed, a model answer sounds as right as a grounded one. The citation is the proof.

Topics, Power Fx and cards: fixed paths belong in topics, logic in Power Fx and multi-field input on Adaptive Cards. Global variables share values across topics.

Published and shared: the test panel runs the draft, channels run the published version, and sharing decides who may chat. The next module gives these agents tools.
