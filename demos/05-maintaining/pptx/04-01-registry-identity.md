---
slide: "04-01"
topic: 04-agent-365
title: "Agent Registry and Entra Agent ID"
subtitle: "One list of every agent, each with an identity"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/04-01-registry-identity.svg
order: 16
source: demos/05-maintaining/04-agent-365/readme.md
---

# Agent Registry and Entra Agent ID

## Content

- **Entra Agent ID** is the identity layer, **Agent 365** the registry
- **All agents** holds the tabs Registry, Requests and Local agents
- Copilot Studio agents show the platform **Copilot Studio**
- The **Overview** shows pending requests, risk and ownerless agents

## Speaker Notes

Agent 365 is the control plane for the agent estate, in the Agents pages of the Microsoft 365 admin center.

Identity: every agent in the registry has an identity that Entra, Defender and Purview recognize, so access reviews, conditional access and audit apply to agents.

Copilot Studio agents: the registry shows them with the platform Copilot Studio, and Learn adds a type label for declarative, custom engine or business process agents; Standard and Copilot harness agents are not told apart.

Pages: Overview, All agents with Registry, Requests and Local agents, Agent map, Shadow AI, Tools and Settings; connected platforms bring agents from outside Microsoft.
