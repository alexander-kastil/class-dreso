---
slide: "01-02"
topic: 01-autonomous-agents
title: "Instructions, payload and maker credentials"
subtitle: "Every decision written down before an unattended run"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/01-02-instructions-payload-and-maker-credentials.png
order: 3
source: demos/04-agents-in-depth/01-autonomous-agents/readme.md
---

# Instructions, payload and maker credentials

## Content

- **Agent instructions** hold what applies to every run
- The **payload** says how to react to this one event
- Name the tool, map the fields, handle missing data
- Every tool runs on **maker-provided credentials**

## Speaker Notes

A triggered run has nobody in the chat. There is no one to answer a clarifying question and no one to sign in, so everything the agent needs to decide has to be written down before the event arrives.

Agent instructions: they describe the agent's general behavior and boundaries, the rules that apply to every run. Tone, which data it must never invent, and how it reports a failure belong here.

Payload: each trigger sends a payload with the event's data, and you can add a short instruction to it. The payload says how to react to this one kind of event, which keeps an agent with several triggers readable. The two must never contradict each other, and tool descriptions still help the orchestrator pick a tool and fill its inputs.

Explicit decisions: name the tool to call, say which payload field fills which input, and state what to do when data is missing. Learn adds that fewer than 15 tools or topics in one sequence run more reliably, and that a stubborn tool call can move into an agent flow.

Credentials: a tool that asks the user to sign in stops an autonomous run. On a connector tool, switch Credentials to use from End user credentials to Maker-provided credentials. If an administrator turns maker-provided credentials off for the environment, autonomous runs there fail.
