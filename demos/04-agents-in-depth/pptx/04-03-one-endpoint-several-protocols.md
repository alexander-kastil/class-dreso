---
slide: "04-03"
topic: 04-foundry-agents
title: "One endpoint, several protocols"
subtitle: "Versions change underneath while the agent's endpoint stays"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/04-03-one-endpoint-several-protocols.png
order: 15
source: demos/04-agents-in-depth/04-foundry-agents/readme.md
---

# One endpoint, several protocols

## Content

- Production pins a version; the default is **Always use latest**
- **Responses** serves apps, the portal and the SDKs
- **Activity Protocol**: Microsoft 365 channels and Copilot Studio
- **A2A** serves other agents, **MCP** (preview) MCP clients

## Speaker Notes

The agent is the stable, consumer-facing object. Every change, even one edited sentence in the instructions, creates a new immutable version underneath, while the agent's identity and endpoint stay the same.

Versions: by default the endpoint serves the latest version, Always use latest. For an agent in production you pin a specific version from the Publish dropdown in the portal, so the next edit doesn't reach users before it is tested.

Responses: the endpoint is live from the moment the agent exists and can speak several protocols at once. Responses is the one applications, the Foundry portal and the SDKs use.

Activity Protocol: Microsoft 365 channels such as Teams and Microsoft Copilot use it, and so does Copilot Studio when it connects the agent. This is the protocol the next topic switches on. Invocations serves custom apps with their own payloads.

A2A and MCP: other agents call over the Agent2Agent protocol, and MCP clients can call the agent as an MCP server in preview. Inbound calls are authorized with Microsoft Entra ID or with Azure Bot Service schemes; API keys aren't supported.
