---
slide: "04-03"
topic: 04-agent-flows
title: "A reviewer before the Teams post"
subtitle: "The agent gets its answer first, the post waits for a person"
layout: diagram
media-source: none
order: 13
source: demos/03-cs-tools/04-agent-flows/readme.md
deck-slide: 20
---

# A reviewer before the Teams post

## Content

- **Respond to the agent** sits right below the trigger, so the chat gets its answer at once
- **Request for information** emails the reviewer a Posting Control request through Outlook
- The flow posts to the Teams channel only after the reviewer selects **Submit**
- An agent waits at most 100 seconds for a flow; the review step runs on after the response

## Speaker Notes

A post to a shared channel should not leave the agent unseen, so CS-Post to teams asks a person first. A reviewer can take hours, while an agent waits at most 100 seconds for a flow.

Respond first: Respond to the agent goes directly below the trigger, so the agent answers right away. With the response after the review step, saving to Teams times out with an error.

Request for information: it sends the reviewer an email from Microsoft Power Automate titled "Posting Control" with the advice in it. Its Channel must be set, or publishing fails with missing required property 'RequestForInformationInput/channel'.

Submit: after the reviewer submits, the channel shows a post that starts "A new post with content:". The request has no inputs yet, so any submission posts; a Yes/No input and a condition give the reviewer a real choice.

Credentials: the tool runs with maker-provided credentials, so the flow uses your Teams and Human review connections. With end user credentials, the chat stopped at "Let's get you connected first".
