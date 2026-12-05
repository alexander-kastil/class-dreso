---
slide: "05-03"
topic: 05-automation
title: "Trigger types: schedule and event"
subtitle: "A schedule starts it at a time, an event when something happens"
layout: diagram
media-source: opus-svg
media-file: demos/06-cowork/pptx/images/05-02-trigger-types.svg
order: 21
source: demos/06-cowork/05-automation/readme.md
---

# Trigger types: schedule and event

## Content

- A **schedule** runs daily, weekly, monthly or at a set time
- **Create recurring task?** starts a new conversation for each run
- An **email** trigger fires on a matching email you receive
- **Teams** triggers fire on channel or chat messages
- Teams triggers can react only to messages that **mention you**

## Speaker Notes

Every automation starts from one of two kinds of trigger. A schedule starts the task at a time, an event starts it when something happens in your Microsoft 365 work.

Schedule: describe what and when in chat, for example every Friday at 3 PM, and Cowork proposes a Create recurring task? card with the recurrence, Run in a new conversation for each run, the description every run receives and Run once now. You can have up to 25 scheduled prompts.

Event: describe what to watch for, and Cowork proposes a Set up trigger? card. Its When field offers When you receive an email, When a Teams channel message arrives and When a Teams chat message arrives; the Teams triggers can be limited to messages that mention you. The card also shows Run in, a new conversation or the current one, What it does and the permissions the task needs, and Set up arms it.

Choosing: a schedule fits work whose timing you know, such as the Friday report. An event fits work whose timing someone else sets, such as a supplier delay email. Both land on the Automations page as Active, Draft or Paused, with their last run and run history, and Cowork rate-limits event-driven tasks so they cannot fire too often.
