---
slide: "04-06"
topic: 04-foundry-agents
title: "Evaluating and tuning a Foundry agent"
subtitle: "Score it, watch it, let the optimizer propose changes"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/04-06-evaluating-and-tuning-a-foundry-agent.png
order: 18
source: demos/04-agents-in-depth/04-foundry-agents/readme.md
---

# Evaluating and tuning a Foundry agent

## Content

- Built-in evaluators: **Task Adherence** and **Intent Resolution**
- **Rubric evaluators** written in plain language
- Whole conversations (preview), continuous and scheduled runs
- The **agent optimizer** (preview) proposes tuned versions
- Rerun your own evaluation set before you publish

## Speaker Notes

Evaluators: Foundry scores an agent with built-in agent evaluators such as Task Adherence and Intent Resolution, and with rubric evaluators described in plain language. Safety and task-level rubrics are preview.

Coverage: whole conversations can be evaluated in the portal as Full conversations (preview), and evaluations can run continuously or on a schedule against live traffic.

Optimizer: the agent optimizer (preview) tunes the instructions, skills, tool descriptions and model of a prompt or hosted agent and ranks the candidates by a composite score.

Your gate: treat its winner as a proposal, and rerun your own evaluation set before you publish the change.
