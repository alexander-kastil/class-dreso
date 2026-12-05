---
slide: "01-04"
topic: 01-standard-agents
title: "Instructions, Model and Orchestration"
subtitle: "What the agent does, which model reasons, how it picks a component"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/01-04-orchestration-modes.svg
order: 5
source: demos/02-standard-agents/01-standard-agents/readme.md
---

# Instructions, Model and Orchestration

## Content

- **Instructions** state the job, the scope and the refusals
- Type `/` to reference a tool, topic, variable or formula
- **GPT Chat Latest** follows the current GPT chat model
- **Generative** or **classic** orchestration picks the answer

## Speaker Notes

Three settings decide how a Standard agent behaves before it has any knowledge or tools.

Instructions: they tell the agent its job, its tone and its boundaries. Write scope and refusals explicitly, because generative orchestration uses the instructions to decide which component answers.

References: typing a slash in the instructions editor inserts a reference to a tool, a topic, another agent, a variable or a Power Fx expression. The instruction then names the exact component it means.

Model: the Model dropdown sets the primary model for orchestration, with GPT Chat Latest as the default. A model's retirement date shows under the picker once it is selected, and preview, experimental and external models need an administrator first.

Orchestration: generative orchestration picks topics by description and calls tools and knowledge on its own, while classic orchestration matches trigger phrases and needs authored questions and messages. Choose classic when every path must be scripted, and generative when users phrase requests in ways you can't predict.
