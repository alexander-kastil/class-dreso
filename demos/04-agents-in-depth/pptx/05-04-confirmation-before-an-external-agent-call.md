---
slide: "05-04"
topic: 05-connect-foundry-agents
title: "Confirmation before an external agent call"
subtitle: "Collect, confirm, then call the specialist"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/05-04-confirmation-before-an-external-agent-call.svg
order: 22
source: demos/04-agents-in-depth/05-connect-foundry-agents/readme.md
---

# Confirmation before an external agent call

## Content

- Numbered steps: explain, collect, confirm, prepare
- One question per turn, then one confirmation of all details
- The external agent call is the step **after** confirmation
- Invalid input is asked again, so **no call** runs

## Speaker Notes

When an agent hands personal or business data to another agent, the order of the instructions decides what leaves the agent. Collect first, confirm with the user, and only then call the specialist.

Model: a model that follows long, ordered instructions suits a check where skipping the confirmation is the real risk. An external model, such as one from Anthropic, needs an administrator to allow external models first.

Steps: numbered instructions spell out explain, collect, confirm and prepare, so the agent asks one thing per turn and never sends unconfirmed data on.

The call: the step that calls the external agent names it as a reference, typed with a slash, at the one point where the details are confirmed.

Error handling: an instruction to ask again for invalid data, such as a malformed email address, stops the flow before the call. No agent node in the activity map means no data left the agent.
