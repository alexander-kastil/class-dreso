---
slide: "03-02"
topic: 03-connectors
title: "How the agent fills tool inputs"
subtitle: "Dynamically fill with AI or a custom value, per input"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/pptx/images/03-02-how-the-agent-fills-tool-inputs.png
order: 9
source: demos/03-cs-tools/03-connectors/readme.md
deck-slide: 15
---

# How the agent fills tool inputs

## Content

- **Dynamically fill with AI** (the default) takes the value from the conversation or asks for it
- A **custom value** is fixed: a value, a variable or a formula such as `System.User.Email`
- The Teams tool keeps Post as, Post in and Post message request on dynamic filling
- The orchestrator chooses the tool by its **name and description**, so rename it after Add and configure

## Speaker Notes

With generative orchestration, the agent decides which tool answers a request and also fills that tool's inputs. This screenshot is the Teams tool's Inputs section from the live run.

Dynamic filling: the agent pulls the value from the user's message or earlier turns. When it finds none, it generates a question, so you never author a question node for these inputs.

Custom value: use it when a value must never come from the user, such as their own identity or a fixed site address. A Power Fx formula like System.User.Email fills it at runtime.

The Teams inputs: the agent fills who posts, whether it goes to a chat or a channel, and the recipient and text. It asks for anything it can't find.

Name and description: they carry most of the weight when the orchestrator chooses. Names typed in the wizard don't carry over, so rename the tool on its settings page.
