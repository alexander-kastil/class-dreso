---
slide: "05-03"
topic: 05-connect-foundry-agents
title: "Access and preview responsibilities"
subtitle: "An Entra sign-in on the way in, the maker's checks before relying on it"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/05-03-access-and-preview-responsibilities.png
order: 21
source: demos/04-agents-in-depth/05-connect-foundry-agents/readme.md
---

# Access and preview responsibilities

## Content

- Callers need the **Foundry Agent Consumer** role or higher
- BotServiceRbac admits only identities with Azure rights
- The connection is **preview**; its behavior can change
- The maker checks data flows, quality, permissions, tracing

## Speaker Notes

A connected Foundry agent crosses a platform boundary, so two questions come before the rollout: who may call the agent, and who answers for what it does once it is called.

Roles: Copilot Studio reaches the agent through the connection created with the project endpoint, and Learn states that it authenticates with the user's Microsoft Entra ID sign-in. Under the Entra scheme a caller needs at least the Foundry Agent Consumer role on the project or agent.

BotServiceRbac: this scheme, added with the Activity Protocol, lets only identities with the Azure permissions to call the agent in Foundry invoke it. API keys aren't supported, so plan with the project owner who signs in to create the connection and whether end users need access of their own.

Preview: Learn lists the connection to Microsoft Foundry agents as public preview, not meant for production, with behavior that can change.

Responsibilities: Learn puts the connected external agent on the maker. Check that the data flows fit your requirements, that the specialist meets your quality bar when called from Copilot Studio, that its tools can't do more than the main agent should allow, and that the activity map and Foundry tracing together follow a request end to end. Agree with the developer team whether the main agent relies on a pinned version or on Always use latest.

Blueprint sign-in: the AgentBlueprint scheme (preview) accepts a token issued for the agent's blueprint. A caller signed in that way needs no Azure RBAC role on the project.
