---
slide: "01-02"
topic: 01-standard-agents
title: "Parts of a Standard Agent"
subtitle: "Environment, model, instructions, knowledge, topics, orchestration"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/01-02-standard-agent-parts.svg
order: 3
source: demos/02-standard-agents/01-standard-agents/readme.md
---

# Parts of a Standard Agent

## Content

- An agent lives in a Power Platform **environment**
- **Instructions** set its identity, tone and scope
- **Knowledge** grounds answers; **topics** run fixed paths
- **Orchestration** decides which part answers a message

## Speaker Notes

This slide is the map of a Standard agent: every later topic of the module adds to one of these parts.

Environment: the agent belongs to the environment selected before you create it, and that environment holds its Dataverse database, solutions and connections. New unmanaged developer environments can't be created from November 15, 2026, so a new tenant uses a trial or sandbox environment.

Model and instructions: the model drives orchestration, GPT Chat Latest by default. Instructions set the agent's identity and tone, and state its scope and refusals.

Knowledge and topics: knowledge sources let the agent answer from real content with citations. A topic runs a fixed path of nodes for the conversations you want to control precisely.

Orchestration and testing: the orchestration setting decides whether generative AI picks between topics, tools and knowledge. The test panel runs the latest draft, and Publish brings the agent to its channels.
