---
slide: "04-01"
topic: 04-power-fx
title: "Where Power Fx Runs in a Topic"
subtitle: "Set variable value, Condition and Question nodes"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/04-01-where-formulas-run.svg
order: 13
source: demos/02-standard-agents/04-power-fx/readme.md
---

# Where Power Fx Runs in a Topic

## Content

- Formulas run wherever a node takes a value
- Name each variable with its **scope prefix**
- **US-style numbers**: a comma separates arguments
- One calculation per node, one variable per result

## Speaker Notes

Topics collect values, and Power Fx adds logic on top of them without leaving the authoring canvas.

Where formulas run: the Formula tab sits next to the variable picker in a Set variable value node. A Condition node switches with Change to formula, and a Question node takes a formula under Additional entity validation.

Scope prefix: a formula names every variable with its prefix, such as Topic., Global. or System. A name without its prefix doesn't resolve.

Number format: Copilot Studio uses US-style numbers, so the period is the decimal separator. The comma separates arguments whatever the browser language.

Readability: one calculation per node, stored in a variable whose name says what it holds, keeps the canvas readable.
