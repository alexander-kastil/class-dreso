---
slide: "04-03"
topic: 04-agent-flows
title: "Human Review and Respond to the Agent"
subtitle: "Answering first, waiting for a person"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/04-03-flow-human-review.svg
order: 12
source: demos/03-cs-tools/04-agent-flows/readme.md
---

# Human Review and Respond to the Agent

## Content

- Place **Respond to the agent** right below the trigger
- **Request for information** asks a reviewer by email
- The action after the review runs only once the reviewer **submits**
- An agent waits at most **100 seconds**; the flow can run up to 30 days

## Speaker Notes

A post to a shared channel or a change to a record should not leave the agent unseen, so a flow can ask a person first. A reviewer can take hours, while an agent waits at most 100 seconds for a flow.

Respond first: Respond to the agent goes directly below the trigger, so the agent answers right away. With the response after the review step, the call times out with an error.

Request for information sends the reviewer an email with the content to approve. Its channel or recipient must be set, or publishing fails with a missing required property. The request needs inputs, such as a Yes or No choice and a condition, to give the reviewer a real decision; without them any submission continues the flow.

Credentials: the tool uses the flow's own connections, so decide whether it runs with maker-provided or end user credentials.
