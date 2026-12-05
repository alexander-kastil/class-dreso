---
slide: "05-01"
topic: 05-agentic-building
title: "Copilot Studio Plugins for Coding Agents (Optional)"
subtitle: "Agents as files, authored and tested from the terminal"
layout: diagram
media-source: existing
photo-link: "demos/05-maintaining/05-agentic-building/_images/skills-for-copilot-studio-architecture.svg"
media-file: demos/05-maintaining/05-agentic-building/_images/skills-for-copilot-studio-architecture.svg
order: 19
source: demos/05-maintaining/05-agentic-building/readme.md
---

# Copilot Studio Plugins for Coding Agents (Optional)

## Content

- **copilot-studio** works on Standard agents as `.mcs.yml` files
- **mcs-assistant** works on Copilot harness agents and migrates Standard agents
- Clone, edit, validate, push and test from Claude Code or GitHub Copilot CLI
- Local, draft and published are three different states

## Speaker Notes

This topic is optional and hands the authoring itself to a coding agent.

Two plugins: Microsoft publishes copilot-studio for Standard agents and mcs-assistant for Copilot harness agents, each from its own marketplace.

The workflow: a coding agent clones the agent to files, edits and validates them, pushes them back and tests the result.

States: a local edit reaches the environment only when it is pushed, and a pushed draft goes live only when it is published.
