---
slide: "01-03"
topic: 01-prompts
title: "Code Interpreter: Python for Calculations"
subtitle: "A prompt that writes and runs code"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/01-03-code-interpreter-in-a-prompt.svg
order: 5
source: demos/03-cs-tools/01-prompts/readme.md
---

# Code Interpreter: Python for Calculations

## Content

- Models are weak at **arithmetic and spreadsheet cells**
- With code interpreter the prompt **writes Python, runs it** and answers from the result
- Limits: **one file in, one file out** per run
- Needs **user authentication**; billed as premium

## Speaker Notes

Language models are weak at arithmetic and at reading spreadsheets cell by cell. Code interpreter closes that gap: with it turned on, the prompt writes Python, runs it and answers from the result. Typical uses are counting and averaging rows, processing Excel, Word, PowerPoint and PDF files, and producing charts or files as output.

Plan for its limits. Code interpreter analyzes one uploaded file per prompt run, returns one file per run and does not answer follow-up questions about the file across turns. The agent must use user authentication, so an agent published with no authentication cannot run it. Code generation and execution are billed as premium text and generative AI tools.

Decision rule: counting, averaging or reading spreadsheet cells is a prompt with code interpreter; a fixed text transformation is a plain prompt; a request the orchestrator can answer alone needs no prompt at all.
