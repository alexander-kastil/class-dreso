---
slide: "03-04"
topic: 03-multi-agent
title: "Multi-agent instruction rules"
subtitle: "One voice to the user, subagents that report back"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/03-04-multi-agent-instruction-rules.png
order: 10
source: demos/04-agents-in-depth/03-multi-agent/readme.md
---

# Multi-agent instruction rules

## Content

- Only the parent replies, combining what subagents return
- Each subagent reports back and never replies itself
- Write MUST, NEVER and ONLY; one source per subagent
- Test a question no subagent covers

## Speaker Notes

Most failures in a multi-agent design look alike: two replies to one question, a subagent that talks to the user when it should report back, or a parent that delegates a request no subagent can answer. Learn's multi-agent guidance condenses into a short checklist.

One responder: the parent's instructions say that only the parent communicates with the user, and that it invokes, waits for results, combines them and responds once.

Subagents declare their role: every subagent's instructions say it is a subagent that returns findings and never replies to the user directly. A subagent that needs a follow-up asks a question, so the answer comes back to it.

Directive language and sources: MUST, NEVER and ONLY keep their priority where soft phrasing loses it against system instructions. No two subagents search the same documents, tables or sites, and each description names its domain and what it excludes.

Test outside every domain: ask something no subagent covers and check that the parent handles nothing found. Routing everything through the parent is one valid design; a child that answers directly is fine when it is a deliberate choice.
