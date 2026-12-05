---
slide: "01-03"
topic: 01-autonomous-agents
title: "Testing and publishing a trigger"
subtitle: "Replay a recorded event before the agent runs on its own"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/01-03-testing-and-publishing-a-trigger.jpg
order: 4
source: demos/04-agents-in-depth/01-autonomous-agents/readme.md
---

# Testing and publishing a trigger

## Content

- Before publishing, events are recorded but not processed
- The **test** icon replays a recorded event in the test pane
- **Publish** flags triggers that use the author's credentials
- Each live run is an **Automated** row on the **Activity** page

## Speaker Notes

A trigger that goes live acts through the author's credentials, so test it on one real event first and publish second.

Safe test loop: until you publish, the trigger still records each event, but the flow run fails at the agent call and nothing happens on its own.

Replay: the test icon next to the trigger lists the recorded events, and Start testing runs the agent on one of them. The test pane shows Trigger detected with the event as JSON, followed by the agent's plan and its result.

Publish: the dialog lists Full Access for Editors and the warning that the trigger uses the author's credentials. Anyone who reaches the published agent might see data through those credentials, so review the trigger's scope and the tools before every publish.

Activity: every run appears as an Automated row with its status. A trigger never backfills, so events from before the trigger existed are never processed.
