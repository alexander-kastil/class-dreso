---
slide: "04-02"
topic: 04-agent-flows
title: "A prompt step inside an agent flow"
subtitle: "CS-Classify Patient Symptoms classifies, the topic branches"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/pptx/images/04-02-a-prompt-step-inside-an-agent-flow.jpg
order: 12
source: demos/03-cs-tools/04-agent-flows/readme.md
deck-slide: 19
---

# A prompt step inside an agent flow

## Content

- **Run a prompt** makes one model call at a fixed point in the flow
- The prompt reads only its **instructions** and the age, gender and symptoms it is given
- With 34, female and mild symptoms, the answer ends "Patient is cleared for light work and movement."
- **Respond to the agent** returns that text as Outcome, and the topic branches on it

## Speaker Notes

A flow can still use a model, as long as the model does one bounded job at a fixed point. This is the classification step of CS-Summarize Patient Symptoms with the test values from the demo.

Run a prompt: the action sits in the AI capabilities section and returns text or structured output for the next action. It makes a single model call with no tools and no knowledge search.

Only its instructions: the prompt node never searches SharePoint or reads mail on its own. An earlier step passes the data in, here the three trigger inputs.

The test: in the live run, 34, female and a slight headache with a runny nose came back with an analysis ending in the cleared-for-light-work sentence. The wording around it varies from run to run.

The Outcome: Respond to the agent returns the prompt's text response, and the Check Symptoms condition asks a follow-up question only when that sentence is missing. The cloned flow returned the trigger body instead, so every check fell into the serious branch.
