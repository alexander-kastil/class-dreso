---
slide: "01-02"
topic: 01-prompts
title: "Prompt Builder: Instructions, Test and Model Settings"
subtitle: "Test before anyone uses the prompt"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/01-02-prompt-builder-workflow.svg
order: 4
source: demos/03-cs-tools/01-prompts/readme.md
---

# Prompt Builder: Instructions, Test and Model Settings

## Content

- State the **task** and the **answer format** in the instructions
- **Prompt assistant** drafts instructions from a short description
- Type **/** or Add content to insert a typed input
- **Test** with sample values; save when the output has the right shape
- **Temperature 0** and JSON output keep results easy to parse

## Speaker Notes

Prompt builder is where a prompt is authored and tested before an agent uses it. You write the instructions, add inputs and run a test with a sample value per input. The response appears next to the instructions, so you iterate until the output has the right shape.

Prompt assistant can draft the instructions from a short description of your intent, between 4 and 500 characters, and a prompt library offers templates in some regions.

Predictable output: temperature 0 is the default and suits extraction, classification and anything a later step parses. The model wraps JSON in a code fence unless the instructions forbid it, so keep an instruction such as returning no other text, or switch the output to JSON.
