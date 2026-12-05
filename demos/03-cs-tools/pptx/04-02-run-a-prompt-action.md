---
slide: "04-02"
topic: 04-agent-flows
title: "Run a Prompt Action in an Agent Flow"
subtitle: "One bounded model call at a fixed point"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/04-02-run-a-prompt-action.svg
order: 11
source: demos/03-cs-tools/04-agent-flows/readme.md
---

# Run a Prompt Action in an Agent Flow

## Content

- **Run a prompt** makes one model call at a fixed point
- It reads only its **instructions and its inputs**
- **Respond to the agent** returns the text as an output
- The topic **branches** on the returned text

## Speaker Notes

A flow can still use a model, as long as the model does one bounded job at a fixed point. The Run a prompt action sits in the AI capabilities section and returns text or structured output for the next action.

It makes a single model call with no tools and no knowledge search. It never searches SharePoint or reads mail on its own, so an earlier step must pass the data in, for example the trigger inputs.

Respond to the agent returns the prompt's text response as an output, and a condition in the topic branches on it. Design the branch on a stable marker in the text, because the wording around it varies from run to run, and return the prompt's output, not the trigger body.
