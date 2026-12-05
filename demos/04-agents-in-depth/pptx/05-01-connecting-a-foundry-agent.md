---
slide: "05-01"
topic: 05-connect-foundry-agents
title: "Connecting a Foundry agent"
subtitle: "Activity Protocol on the Foundry side, a connection in Copilot Studio"
layout: split-code
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/05-01-connecting-a-foundry-agent.svg
order: 19
source: demos/04-agents-in-depth/05-connect-foundry-agents/readme.md
---

# Connecting a Foundry agent

## Content

```json
{
  "agent_endpoint": {
    "protocol_configuration": {
      "responses": {},
      "activity": {},
      "a2a": {}
    },
    "authorization_schemes": [
      { "type": "Entra" },
      { "type": "BotServiceRbac" }
    ]
  }
}
```

## Speaker Notes

Connecting a Foundry agent keeps one source of truth: the maker owns the conversation, the channels and the routing in Copilot Studio, and the developer team keeps the specialist. Learn marks the connection as preview.

Foundry side: Copilot Studio talks to the agent over the Activity Protocol, which a new agent doesn't have. Without it you can still add the connection, but every call fails with an HTTP 400 error.

The update: this body goes to the agent with a PATCH and the content type application/merge-patch+json. It replaces the whole list, so it names responses and Entra as well; the portal keeps showing only Responses and A2A, which Learn calls expected.

Copilot Studio side: on the Agents page, Add, Connect to an external agent, Microsoft Foundry. Create a connection with Microsoft Entra ID User Login and the project endpoint, then enter a name, a description and the Agent Id.

Routing: the planner picks the Foundry agent by the description entered here, like any other agent. An agent created in the previous Foundry portal fails with 404 - Version not found.
