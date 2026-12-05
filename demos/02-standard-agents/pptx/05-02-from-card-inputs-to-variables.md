---
slide: "05-02"
topic: 05-adaptive-cards
title: "From Card Inputs to Variables"
subtitle: "Input id, binding and type must agree"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/05-02-card-inputs-to-variables.svg
order: 16
source: demos/02-standard-agents/05-adaptive-cards/readme.md
---

# From Card Inputs to Variables

## Content

- Each input **id** becomes an output of the node
- The **binding** maps that output to a topic variable
- The **output type** keeps numbers as numbers
- **Edit Schema** fixes a variable with the wrong type

## Speaker Notes

When a user submits a card, every input id becomes an output of the node. Three parts must match for the value to arrive usable.

Contract: the input id in the card JSON, the output binding that maps it to a topic variable and the output type must agree. Numbers have to stay numbers, or later formulas work on text.

Edit Schema: if a generated variable has the wrong type, such as a number read as text, fix it with Edit Schema in the node properties or in the code editor.

Records: several outputs can be stored together as one record in a global variable, so a later topic reads them at once. Convert it to JSON only where the value leaves the agent.
