---
slide: "04-02"
topic: 04-foundry-agents
title: "A prompt agent in Microsoft Foundry"
subtitle: "Model, instructions and tools behind a stable endpoint"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/04-02-a-prompt-agent-in-microsoft-foundry.svg
order: 14
source: demos/04-agents-in-depth/04-foundry-agents/readme.md
---

# A prompt agent in Microsoft Foundry

## Content

- A **Foundry project** groups agents, files and tools in an Azure subscription
- A **prompt agent** is configuration only: model, instructions, tools
- Every saved change is an **immutable version**; you pin one
- The endpoint takes a **Microsoft Entra** sign-in; no API keys

## Speaker Notes

A developer team builds a Foundry agent; knowing what it is made of lets a maker reuse a specialist instead of copying its rules.

Project: everything lives in a Foundry project in the portal at ai.azure.com, inside an Azure subscription, and models come first: an agent uses a model deployed in the project. The Foundry User role lets a person build and invoke agents.

Prompt agent: configuration only, a model, instructions and optional tools. Its name is permanent.

Versions: every saved change creates an immutable version. The endpoint serves the latest one by default, and the Publish dropdown pins the version callers receive.

Endpoint: callers sign in with Microsoft Entra ID and use the Responses protocol; API keys aren't supported. Copilot Studio uses the Activity Protocol on the same endpoint.
