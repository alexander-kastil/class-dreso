---
slide: "02-02"
topic: 02-how-agents-work
title: "Agent harness: context, tools, skills, memory"
subtitle: "Everything around the model that turns reasoning into work"
layout: diagram-full
media-source: opus-svg
media-file: demos/01-intro/pptx/images/02-02-what-a-harness-is.svg
order: 8
source: demos/01-intro/02-how-agents-work/readme.md
---

# Agent harness: context, tools, skills, memory

## Content

- The **model** reasons, the **harness** equips and directs it

## Speaker Notes
A model on its own only reasons and writes; the harness is the operating layer around it that turns that reasoning into work.

Context and tools: on every call the harness packs the instructions, the conversation and the retrieved knowledge, describes connectors, REST APIs and MCP servers to the model and runs the calls it asks for.

Skills and memory: a skill is a name, a description and Markdown instructions for one task, loaded when a request matches; memory keeps what the agent learned across turns and runs.

Sandbox and orchestration: an isolated container runs code and writes Word, Excel, PowerPoint and PDF files, and the orchestration loop plans, checks each result and decides to continue, retry, hand over or stop.

Guardrails and choice: sign-in, permissions and approvals apply on every step. The model is the same in every product; the harness is what you choose, and each Copilot Studio harness equips the model differently.
