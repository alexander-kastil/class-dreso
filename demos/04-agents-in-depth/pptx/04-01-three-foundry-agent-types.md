---
slide: "04-01"
topic: 04-foundry-agents
title: "Three Foundry agent types"
subtitle: "How much you build and how much Foundry runs for you"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/04-01-three-foundry-agent-types.png
order: 13
source: demos/04-agents-in-depth/04-foundry-agents/readme.md
---

# Three Foundry agent types

## Content

- A **prompt agent** is configuration: model, instructions, tools
- A **voice-based prompt agent** adds audio over Voice Live
- A **hosted agent** runs your own code in a container
- Foundry runs the endpoint, scaling and observability

## Speaker Notes

Foundry Agent Service offers three agent types, and the choice decides how much a team builds itself and how much Foundry runs for it. Everything lives in a Foundry project inside an Azure subscription.

Prompt agent: pure configuration, a model from the catalog, instructions and optional tools, authored in the portal, the SDK or the REST API. There is no runtime code to maintain, which makes it the fast start and the type a maker can create and test in the portal.

Voice-based prompt agent: the same configuration plus audio settings and an optional greeting, reached over a real-time WebSocket through Voice Live, for spoken conversations.

Hosted agent: the team's own code in a container image or a .zip file, written with Agent Framework, LangGraph, the OpenAI Agents SDK, the Anthropic Agent SDK, the GitHub Copilot SDK or custom code. It runs in a per-session sandbox with a dedicated Microsoft Entra identity.

What Foundry runs: for every type Foundry still handles the endpoint, the scaling and the observability. Teams that already run agent code elsewhere can also call the Responses API directly and keep the definition in their own code.

Copilot harness: a prompt agent can run on the Microsoft Copilot harness, chosen when it is created and in preview. It stays a prompt agent with harness.type microsoft_copilot_preview.
