---
slide: "03-03"
topic: 03-topics
title: "Variable Scopes"
subtitle: "Topic, global, system and environment variables"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/03-03-variable-scopes.svg
order: 12
source: demos/02-standard-agents/03-topics/readme.md
---

# Variable Scopes

## Content

- **Topic** variables live while their topic runs
- **Global** variables keep their value for the whole session
- **System** and **Environment** variables come from the platform
- Redirects pass values in and return them to the caller

## Speaker Notes

Every node that returns a value creates a variable, and its prefix tells you how long the value lives.

Topic scope: the default, a variable that lives in the topic that created it. Rename it in the Variable properties panel so a formula says what it holds.

Global scope: a global variable keeps its value for the whole session in every topic, so a value asked once can be reused. It needs a name unique across all topics and resets when the Reset Conversation topic runs.

System and Environment: Copilot Studio creates system variables for every conversation, such as System.User.DisplayName. Environment variables are read-only Power Platform values that differ between development and production.

Redirects: a topic variable marked Receive values from other topics lets the destination skip its question when the value arrives. Return values to original topics sends the value back to the calling topic.
