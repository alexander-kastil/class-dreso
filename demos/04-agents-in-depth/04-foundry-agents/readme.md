# Microsoft Foundry Agents: Core Concepts

Sooner or later a maker meets an agent that a developer team built somewhere else. In many organizations that place is Microsoft Foundry, the Azure platform where developers pick models from a catalog, wire tools and data into agents, and run them behind a managed endpoint. Copilot Studio can call those agents, so a maker who understands what a Foundry agent is can reuse a specialist the developer team already runs.

This topic explains the building blocks of Foundry Agent Service: the project and the portal, the three agent types, the model, instructions and tools an agent is made of, how conversations and responses carry a dialog, and how versions, endpoints and identities make an agent callable. It closes with a comparison to a Standard Copilot Studio agent (Learn: standard harness), which sets up the next topic, where you connect a Foundry agent to one.

## Foundry, the project and the portal

Foundry Agent Service is Microsoft's managed platform for building, deploying and scaling agents in Azure. Everything you build lives in a Foundry project, which Learn describes as a folder that groups related resources such as agents, files and tools; the project sits inside a Foundry resource in an Azure subscription. You work in the Foundry portal at `ai.azure.com`, where the current documentation assumes the **New Foundry** toggle is on.

Models come first. On the **Build** page you open **Models**, select **Deploy** > **Deploy a base model** and deploy a model such as gpt-5-mini; agents then use that deployment. The project endpoint, shown on the project's welcome screen in the form `https://<resource>.services.ai.azure.com/api/projects/<project>`, is the address code and other services use to reach the project's agents.

Access is Azure role-based access control. The **Foundry User** role on the project lets a person build and invoke agents, and principals that only call agents get the **Foundry Agent Consumer** role. Learn notes that these roles were renamed recently, so older pages may still show the previous names.

## Three agent types

Foundry offers three agent types, and the choice decides how much you build versus how much Foundry runs for you.

| | Prompt agent | Voice-based prompt agent | Hosted agent |
| --- | --- | --- | --- |
| What you supply | Configuration: model, instructions, tools | Configuration plus audio settings and an optional greeting | Your own code in a container image or a .zip file |
| Where you author it | Portal, SDK or REST API | Portal, SDK or REST API | Agent Framework, LangGraph, OpenAI Agents SDK, Anthropic Agent SDK, GitHub Copilot SDK or custom code |
| Runtime code to maintain | None | None for the voice orchestration | Your agent logic |
| How callers reach it | Managed endpoint | Real-time WebSocket through Voice Live | Managed endpoint, plus custom protocols |
| Best for | A fast start and production agents without custom orchestration | Real-time spoken conversations | Agents that call into custom code or need custom orchestration |

A prompt agent can also run on the Microsoft Copilot harness, the runtime behind Copilot Studio's harness agents. It stays a prompt agent (`kind: prompt`) with `harness.type: microsoft_copilot_preview`, the choice is made when the agent is created, and the option is in preview; see [Use tools and skills with the Copilot harness](https://learn.microsoft.com/azure/foundry/agents/how-to/use-tools-skills-copilot-harness).

A prompt agent is the one a maker can create and test entirely in the portal, which is why the demo uses it. A hosted agent runs a team's own code in a per-session sandbox with a dedicated Microsoft Entra identity, and Foundry still handles the endpoint, scaling and observability. Teams that already run agent code elsewhere can also call the Responses API directly and keep the agent definition in their own code.

## The Agents page: agents, routines and workflows

In the portal, **Build** > **Agents** holds everything that runs in the project. Its three tabs answer three different questions: which agents exist, when an agent runs by itself, and how several agents connect.

| Tab | What it holds | Status |
| --- | --- | --- |
| **Agents** | Every agent with its version and status, plus **Type** (such as Prompt), **Interaction type** (such as Text) and **Harness**, which names the Microsoft Copilot harness for a prompt agent created on it and stays empty otherwise | Generally available; the Copilot harness is preview |
| **Routines** | One trigger and one action: a one-time timer, a recurring schedule (every five minutes at most), or an event such as a GitHub issue opened or closed or a message in a Teams channel, which invokes one prompt or hosted agent; every run is recorded with its input, output and trace | Not marked preview; not in UK West, Switzerland West, Japan West, UAE North or Norway East |
| **Workflows** | A visual builder that chains several agents in sequential, group-chat and human-in-the-loop patterns, with Power Fx expressions | Preview; Learn retires the visual designer and in-portal runs on December 1, 2026 |

A routine answers "when should this agent run?" and runs with the agent's own identity unless its creator selects creator identity when creating it; it is Foundry's counterpart to the event triggers in [Autonomous Agents & Event Triggers](../01-autonomous-agents/readme.md). Orchestration of several agents moves from the workflow designer to code: Learn names Microsoft Agent Framework (YAML or code, deployed as a hosted agent) as the main path, Azure Logic Apps for a visual designer, and A2A for a simple hand-off between two agents. Exported workflow YAML keeps running when you deploy it as a hosted agent.

The **New agent** menu offers four starts. **Build an agent** opens the playground of a new prompt agent, and **Code an agent** and **With agent template** start from code or a template; Learn does not describe those two menu items yet. **Link external agent** registers an agent that runs elsewhere, on any cloud or on-premises, with a name, a description and its OpenTelemetry ID: Foundry stores only that metadata, shows the agent's traces and runs trace-based evaluations, and never hosts, proxies or calls it.

## What a prompt agent is made of

A prompt agent combines three things: a model from the Foundry catalog, instructions that define its behavior, and tools that let it act beyond generating text. In the portal you create one from **Build** with **New agent** > **Build an agent**, give it a name, and land on the **Playground** tab, whose left pane holds sections such as **Model**, **Instructions**, **Tools** and **Knowledge** while the right pane is a chat for testing. The name is permanent: Learn notes that you can't change it after you create the agent.

Tools are where Foundry agents differ most from a plain chat model.

| Tool family | Examples | What it adds |
| --- | --- | --- |
| Built-in tools | Web search, file search, code interpreter, memory | Grounding in the web or uploaded files, computation, and remembered context |
| Custom tools | Functions, OpenAPI specifications, MCP servers | Calls into a team's own APIs and services |
| Toolboxes | A curated set of tools behind one managed MCP endpoint | One place to govern, authenticate and version tools that many agents share; see [Toolboxes](#toolboxes-one-governed-endpoint-for-shared-tools) |

File search works over a vector store: uploaded files are chunked, embedded and indexed, and an agent can attach at most one vector store. Remote MCP servers connect with key-based access, Microsoft Entra (the agent's or the project's managed identity), OAuth identity passthrough, or no authentication where that fits.

## Toolboxes: one governed endpoint for shared tools

Without a toolbox, every agent wires its own tools. Learn's onboarding example needs a knowledge base, a REST API, a long-running agent, skills and an MCP server for a single request: five authentication models and five owning teams for one agent. Multiply that by every agent an organization builds, and teams rebuild the same tools, duplicate credentials, and lose sight of which tools exist and who uses them.

A toolbox is a managed Foundry resource that holds a curated set of tools, defined once and exposed through one MCP-compatible endpoint that any number of agents use. You create one under **Build** > **Tools** > **Toolboxes** > **Create toolbox**, or from the **Tools** section of an agent's playground, where the portal offers to combine the agent's tools into a toolbox it can share. The **Tools** page also lists the single tools and, in preview, the **Skills**.

| What it gives an agent | How |
| --- | --- |
| One endpoint | The agent connects to one MCP endpoint and discovers every tool at runtime; tools are added, removed or reconfigured without changing or redeploying the agent |
| Central authentication | The toolbox injects credentials and refreshes tokens with Microsoft Entra ID and OAuth identity passthrough, so the agent holds no secret per tool |
| Governance | A guardrail (a Responsible AI policy) screens every tool input and output at the toolbox, so an untrusted MCP response can't smuggle a prompt injection back into the agent |
| Versioning | Versions are immutable: you test a new version on its own endpoint, promote it to default, and every agent on the toolbox picks it up without a redeploy |
| Tool search | The model sees two meta-tools, `tool_search` and `call_tool`, so one toolbox can hold hundreds of tools without filling the context window, raising token cost or degrading tool choice; critical tools can be pinned, and frequently used ones are pinned automatically |
| Skills (preview) | Versioned multi-step procedures, the "how" beside the tools' "what", which agents load through MCP resources |

The portal's empty **Toolboxes** page sums it up in three figures: 94% fewer tokens with tool search (measured against an open source dataset), no charge beyond the tokens and the tool providers, and one endpoint with a guardrail. Learn's pages document the mechanism behind them but not the figures.

A toolbox can hold MCP servers, web search, Foundry IQ, code interpreter, file search, OpenAPI tools, A2A agents, browser automation, Fabric IQ, Work IQ, skills, tool search and a reminder tool. Function calling, Grounding with Bing, computer use, image generation, SharePoint, the Fabric data agent and Azure Functions stay outside, and an agent attaches those directly. Agents connect to the consumer endpoint `{project_endpoint}/toolboxes/{name}/mcp?api-version=v1`, which always serves the default version, with a Microsoft Entra token for the scope `https://ai.azure.com/.default`.

A toolbox is created and managed in Foundry, and Learn states that any MCP-compatible client can use it. Copilot Studio and Microsoft 365 Copilot are not among the documented clients, so today they reach a toolbox through a Foundry agent that uses it.

| Client | Uses a toolbox | How, per Learn |
| --- | --- | --- |
| Foundry prompt and hosted agents | Yes | The toolbox endpoint attached as an MCP tool |
| Microsoft Agent Framework, LangGraph, own code | Yes | Any MCP-compatible runtime, with Learn's toolbox integrations for Agent Framework and LangChain |
| GitHub Copilot in VS Code | Yes | The endpoint in the workspace's `.mcp.json`, a Microsoft Entra sign-in and the **Foundry User** role |
| Copilot Studio | Not documented | The documented bridge is a Foundry agent with the toolbox, connected as a specialist (next topic); adding the endpoint as an MCP server would need an OAuth connection for the Entra token and is shown on no Learn page |
| Microsoft 365 Copilot | Not documented | A Foundry agent with the toolbox, published to Teams and Microsoft 365 Copilot |

## Conversations and responses

Learn describes the runtime with three components. The agent supplies the reusable model, instructions and tools. A conversation persists the history of a dialog across turns, and a response runs the agent against the input and the conversation and appends output items, including any tool calls.

| Component | Role | Use it when |
| --- | --- | --- |
| Agent | Reusable model, instructions and tools | Many requests need the same behavior |
| Conversation | Server-side history of messages and tool calls | Later turns need earlier context |
| Response | One unit of execution that produces output items | Every interaction, with or without an agent or a conversation |

Older Foundry material, now filed under Foundry (classic), talks about threads and runs. Learn calls that the older thread-based pattern; current agents use conversations and responses, and an application can also carry context forward by referencing a previous response.

## Versions and the stable endpoint

Every change to an agent, even one edited sentence in its instructions, creates a new immutable agent version. The agent itself is the stable, consumer-facing object: its identity and endpoint stay the same while versions change underneath. By default the endpoint serves the latest version (**Always use latest**); for an agent in production you pin it to a specific version from the **Publish** dropdown in the portal.

The endpoint is live from the moment the agent exists, and it can speak several protocols at once.

| Protocol | Used by |
| --- | --- |
| Responses | Applications and the Foundry portal and SDKs |
| Activity Protocol | Microsoft 365 channels such as Teams and Microsoft Copilot, and Copilot Studio when it connects to the agent |
| Invocations | Custom apps and services with their own payloads |
| A2A | Other agents, over the Agent2Agent protocol (v1.0 generally available) |
| MCP (preview) | Clients that call the agent as an MCP server |

Inbound calls are authorized with Microsoft Entra ID, or with Azure Bot Service schemes for Microsoft 365 channels (`BotServiceRbac` for callers with Azure permissions, `BotServiceTenant` for everyone in the tenant). API keys aren't supported on the agent endpoint.

## Foundry agent versus Copilot Studio agent

Both platforms build agents with instructions, a model and tools, and the vocabulary overlaps enough to confuse a mixed team. The difference lies in who builds, where it runs, and how it reaches users.

| Question | Microsoft Foundry agent | Standard Copilot Studio agent |
| --- | --- | --- |
| Typical builder | Developers and AI engineers | Makers and business technologists |
| Where it lives | A Foundry project in an Azure subscription | A Power Platform environment, inside a solution |
| How behavior is defined | Model, instructions and tools; hosted agents add custom code | Instructions, topics, knowledge, tools and agent flows |
| Model choice | Any deployed model from the Foundry catalog | Models offered in Copilot Studio |
| Reaching users | Endpoint protocols, publishing to Teams and Microsoft Copilot, other agents | Channels such as Teams and Microsoft Copilot, websites and telephony |
| Access control | Azure RBAC and Microsoft Entra agent identity | Power Platform security, sharing and data policies |
| Billing | Azure consumption: inference, tool use and, for hosted agents, compute | Copilot Credits |

The two meet when a Copilot Studio agent connects a Foundry agent as a specialist: the maker keeps the conversation, the channels and the routing, and the developer team keeps the specialist's model, tools and versions.

## Governing what an agent may reach and spend

A Foundry agent runs in your Azure subscription, so its limits are set in Foundry and in Azure Policy. Each control below has its own status, and none of them covers all three areas at once.

| Control | What it does | Status |
| --- | --- | --- |
| Egress policy on a hosted agent | An RAI policy (`egressPolicy`, mode Audit or Enforced) with a default deny that turns the listed hosts into an allow list | Generally available; the Transform rule that injects a credential from a managed identity or a secret is preview |
| Cost controls | Cap spending in US dollars or tokens per Foundry resource, project, deployment, agent or session, then send an alert or block usage; blocked calls return HTTP 429 `budget_exceeded` | Preview |
| Azure Policy for models | "Foundry model deployments should only use approved models", checked when a model is deployed | Generally available |
| Azure Policy for tools | Allows only approved tool types, MCP endpoints and MCP connectors when an agent or toolbox is created or updated | Preview |
| Guardrails | Named objects in a project, assigned to model deployments and agents; an agent inherits its model's guardrail unless one is assigned to it | See [Guardrails overview](https://learn.microsoft.com/azure/foundry/guardrails/guardrails-overview) |

Cost controls can overshoot slightly, and their running total isn't reconciled with the bill, so keep an Azure budget beside them.

## Evaluating and improving a Foundry agent

Foundry evaluates an agent with built-in agent evaluators such as **Task Adherence** and **Intent Resolution**, and with rubric evaluators you describe in plain language; safety and task-level rubrics are preview. Whole conversations can be evaluated in the portal as **Full conversations (preview)**, and evaluations can run continuously or on a schedule against live traffic.

The agent optimizer (preview) takes the next step: it tunes the instructions, skills, tool descriptions and model of a prompt or hosted agent and ranks the candidates by a composite score. Treat its winner as a proposal, and rerun your own evaluation set before you publish the change. See [Agent optimizer overview](https://learn.microsoft.com/azure/foundry/agents/concepts/agent-optimizer-overview) and [Continuous and scheduled evaluation](https://learn.microsoft.com/azure/foundry/observability/how-to/continuous-scheduled-evaluation).

## Hands-On Demo

| Demo | Description |
|------|-------------|
| [Create a Device Specialist Agent in Microsoft Foundry](01-foundry-agent-create-demo.md) | The presenter creates the Grey Logistics Device Specialist prompt agent in the Foundry portal, tests it in the playground, pins a version, and calls its endpoint from the command line. |

## Hands-On Lab

- [Build an HR Market Researcher with a Toolbox in Microsoft Foundry](../../../labs/04-agents-in-depth/04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md) (optional): learners create a prompt agent with web search in the class Foundry project and put a code interpreter into a toolbox the agent uses.

## Key Topics covered in this module

[Agents in Microsoft Foundry](https://learn.microsoft.com/azure/foundry/agents/overview)

[Quickstart: Set up Microsoft Foundry resources](https://learn.microsoft.com/azure/foundry/tutorials/quickstart-create-foundry-resources)

[Quickstart: Create a prompt agent](https://learn.microsoft.com/azure/foundry/agents/quickstarts/prompt-agent)

[Build with agents, conversations, and responses](https://learn.microsoft.com/azure/foundry/agents/concepts/runtime-components)

[Agent development lifecycle](https://learn.microsoft.com/azure/foundry/agents/concepts/development-lifecycle)

[What are hosted agents?](https://learn.microsoft.com/azure/foundry/agents/concepts/hosted-agents)

[What is Toolbox in Foundry?](https://learn.microsoft.com/azure/foundry/agents/concepts/toolbox-overview)

[Create and manage a toolbox in Foundry](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/toolbox)

[Tool search](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/tool-search)

[Use a toolbox in Visual Studio Code](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/use-toolbox-vs-code)

[Routines in Foundry Agent Service](https://learn.microsoft.com/azure/foundry/agents/concepts/routines)

[Build a workflow in Microsoft Foundry](https://learn.microsoft.com/azure/foundry/agents/concepts/workflow)

[Register external agents for observability and evaluation](https://learn.microsoft.com/azure/foundry/agents/how-to/register-external-agent)

[Configure and share your agent](https://learn.microsoft.com/azure/foundry/agents/how-to/configure-agent)
