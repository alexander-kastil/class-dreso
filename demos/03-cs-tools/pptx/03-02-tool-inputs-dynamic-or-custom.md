---
slide: "03-02"
topic: 02-connectors
title: "Tool Inputs: Dynamic Fill and Custom Value"
subtitle: "Who supplies each input"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/03-02-tool-inputs-dynamic-or-custom.svg
order: 7
source: demos/03-cs-tools/02-connectors/readme.md
---

# Tool Inputs: Dynamic Fill and Custom Value

## Content

- **Dynamically fill with AI** is the default: value from the conversation
- A **custom value** is fixed: a value, a variable or a formula
- Missing values: the agent **asks the user** itself
- Rename the tool after adding it; **name and description** drive selection

## Speaker Notes

With generative orchestration the agent decides which tool answers a request and also fills the tool's inputs. With dynamic filling the agent pulls the value from the user's message or earlier turns. When it finds none, it generates a question, so you never author a question node for these inputs.

A custom value is for inputs that must never come from the user, such as their own identity or a fixed site address. A Power Fx formula such as System.User.Email fills it at runtime.

Name and description carry most of the weight when the orchestrator chooses a tool. Names typed in the wizard do not carry over, so rename the tool on its settings page.
