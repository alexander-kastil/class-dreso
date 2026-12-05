---
slide: "01-01"
topic: 01-prompts
title: "Prompt Tool: Inputs, Instructions and Output"
subtitle: "A reusable single-turn instruction"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/01-01-prompt-tool-inputs-output.svg
order: 3
source: demos/03-cs-tools/01-prompts/readme.md
---

# Prompt Tool: Inputs, Instructions and Output

## Content

- A **prompt** is a reusable, single-turn instruction to a model
- **Typed inputs**: Text, or Image or document
- The output is text, or **JSON** a later step can parse
- Called from a **Prompt node** or chosen by the orchestrator

## Speaker Notes

A prompt is a reusable, single-turn instruction that the agent calls like any other tool. It is the right choice when the same instruction and the same answer format are needed every time, such as extracting fields, classifying text or computing a value from structured input.

Every prompt has three parts you design: the instructions, the inputs and the output. Inputs are typed placeholders, either Text or Image or document. The output is plain text or JSON.

In a topic, a node binds the topic's variables to the prompt inputs and reads the output into a variable. In generative orchestration the same prompt can be added as a tool: the model fills the inputs from the conversation or asks for missing values, and chooses the prompt from its name and description.

When binding JSON, pass variables with the JSON function and read the answer from the output's text field directly; wrapping it again escapes it a second time.
