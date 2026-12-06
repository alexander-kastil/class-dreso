# Autonomous & Multi-Agent Copilot Studio Agents

Basics build a Standard agent that answers, and tools let it act; this module makes it run on its own and work with other agents. You move from an agent a person chats with to one that wakes on an event, routes work to other agents, reasons through a hard problem, and hands specialized work to a Microsoft Foundry agent built by developers.

The shift underneath all of this is generative orchestration: the planning layer that reads a request, picks the right tools, knowledge and agents, and executes a multi-step plan. Autonomous behavior, multi-agent handoffs and deep reasoning all depend on it, and Microsoft Copilot harness agents run the same idea always on (The Unified Build Surface and the New Orchestrator).

![Chat, an event trigger and voice hand a request to generative orchestration, which reads it, picks tools, knowledge and agents, and executes a multi-step plan using tools, knowledge, other agents, a deep reasoning model and agent flows.](pptx/images/00-01-generative-orchestration.svg)

## Topics

| Topic | Standard | Copilot | What it teaches |
|-------|----------|---------|-----------------|
| [Autonomous Agents & Event Triggers](01-autonomous-agents/readme.md) | Supported | Preview | Event triggers and their payload, instructions for unattended runs, guardrails and human review, testing triggers and billing per payload |
| [Generative Orchestration & Multi-Agent Routing](03-multi-agent/readme.md) | Supported | Supported | How the planner reads names and descriptions, classic versus generative orchestration, routing patterns, and child versus connected agents |
| [Deep Reasoning Models](02-deep-reasoning/readme.md) | Preview | Supported | The deep reasoning setting, the `reason` keyword, the models Learn lists, regions, cost and latency, and when not to use it |
| [Microsoft Foundry Agents: Core Concepts](04-foundry-agents/readme.md) | n/a | n/a | What a Microsoft Foundry agent is, prompt and hosted agents, model, instructions and tools, and how it differs from a Copilot Studio agent |
| [Foundry Agents in Copilot Studio](05-connect-foundry-agents/readme.md) | Preview | Preview | Connecting a Foundry agent to a Standard agent, what the connection needs, how orchestration routes to it, authentication and preview limits |
| Customer Conversation Agents: Topic Skills, Sub-Agents, and Escalation | n/a | n/a | The third harness for customers over voice and chat: a primary agent with sub-agents, Generative and Topic skills, events, escalation to a person, and where a fixed flow lives on each harness |

## Hands-On Demos

| Topic | Harness | Description |
|-------|---------|-------------|
| [Autonomous Agents & Event Triggers](01-autonomous-agents/02-autonomous-agent-sharepoint-standard-demo.md) | Standard | The help desk agent triages each new request in a SharePoint list, sets its priority and writes a triage note back, with nobody in the chat |
| [Generative Orchestration & Multi-Agent Routing](03-multi-agent/02-multi-agent-child-connected-standard-demo.md) | Standard | The help desk hands account problems to a child agent and licensing questions to a connected agent |
| [Deep Reasoning Models](02-deep-reasoning/01-deep-reasoning-prioritize-standard-demo.md) (optional) | Standard | Order a ticket backlog twice, once on the default model and once with deep reasoning, and compare the result |
| [Microsoft Foundry Agents: Core Concepts](04-foundry-agents/01-foundry-agent-create-demo.md) | n/a | Build a device specialist as a prompt agent in Microsoft Foundry and test it |
| [Foundry Agents in Copilot Studio](05-connect-foundry-agents/02-foundry-agent-connect-standard-demo.md) | Standard | Connect the device specialist to the help desk, route device questions to it, and watch a rule change in Foundry reach the help desk |
| Customer Conversation Agents: Topic Skills, Sub-Agents, and Escalation | n/a | A Happy Longnose customer service agent recommends dishes with a Generative skill and answers allergen questions with a Topic skill in the same reviewed wording every time |

## Labs

| Lab | Harness | Focus |
|-----|---------|-------|
| [Create an Autonomous Agent](../../labs/04-agents-in-depth/01-autonomous-agents/lab-01-create-an-autonomous-agent-standard.md) | Standard | The HR Agent triggered by SharePoint uploads, writing candidate records through the HR MCP server it already has |
| [Route Work from a Parent Agent to a Child Agent](../../labs/04-agents-in-depth/03-multi-agent/lab-01-parent-and-child-agents-standard.md) | Standard | A parent agent that connects the HR Agent for HR questions and routes basic IT questions to a child agent |
| [Recommend a Supplier with a Deep Reasoning Agent](../../labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard.md) (optional) | Standard | Ten suppliers screened against a sourcing policy with deep reasoning, traced in the activity map |
| [Build an HR Market Researcher with a Toolbox in Microsoft Foundry](../../labs/04-agents-in-depth/04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md) (optional) | n/a | A Foundry prompt agent with web search and a toolbox that holds a code interpreter |
| [Connect the HR Market Researcher to the HR Agent](../../labs/04-agents-in-depth/05-connect-foundry-agents/lab-01-connect-the-foundry-agent-to-the-hr-agent-standard.md) (optional) | Standard | The Foundry agent connected to the HR Agent as a specialist, traced in the activity map |
| Build a Customer Service Agent with Sub-Agents and Topic Skills (optional) | n/a | Build a Customer Conversation agent that routes to a menu specialist with a Generative skill and a catering specialist with a Topic skill and an email escalation, then open it on the demo website |

## Links & Resources

- [Apply generative orchestration capabilities](https://learn.microsoft.com/microsoft-copilot-studio/guidance/generative-orchestration)
- [Add other agents overview](https://learn.microsoft.com/microsoft-copilot-studio/authoring-add-other-agents)
- [Microsoft Foundry documentation](https://learn.microsoft.com/azure/foundry/)
