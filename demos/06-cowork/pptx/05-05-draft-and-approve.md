---
slide: "05-05"
topic: 05-automation
title: "Draft-and-approve in scheduled runs"
subtitle: "The run works alone; the send waits for you"
layout: diagram
media-source: opus-svg
media-file: demos/06-cowork/pptx/images/05-03-automation-approvals.svg
order: 23
source: demos/06-cowork/05-automation/readme.md
---

# Draft-and-approve in scheduled runs

## Content

- A schedule or trigger fires and Cowork **does the work** on its own
- Sends, posts and changes are **held for your approval**
- New files in Output and saved drafts need **no approval**
- **Pre-authorize** actions at creation to trade control for speed
- Runs use **your permissions**, are rate-limited and loop-guarded

## Speaker Notes

This slide shows what an automated run may do while you are not watching. The diagram follows one run from the moment its schedule or trigger fires.

The run: Cowork does the work on its own and prepares the send, post or change. It reads, searches, writes new files into Output and saves drafts without asking.

The send: by default a scheduled or event-driven task holds any send, post or change for your approval. Scheduling the run does not approve the send.

Pre-authorize: you can pre-authorize actions when you create the task, which trades control for speed. The dashed path in the diagram is that option.

Guardrails: runs use your permissions and see only what you can see. They are rate-limited, guarded against triggering themselves in a loop, and their results go only to you.
