# Extending Copilot Studio Agents with Tools

A grounded agent can answer questions; a tooled agent can act. This module moves a Standard agent (Learn: standard harness) from reading knowledge to calling real systems: running a prompt, invoking connectors and agent flows, reading and writing Dataverse, calling a REST API, and driving a user interface that has no API at all. Each tool type has a job it does best, and the maker skill is choosing the right one.

![A Copilot Studio agent in the centre reaching the tool types of this module, each labelled with what it reaches.](pptx/images/00-01-tool-types.svg)

Adding a tool is a configuration task in the agent's **Tools** area. Two topics use a Microsoft Copilot harness agent instead: Workflows: Deterministic Steps with an Agent Node, the harness counterpart of agent flows, and Hooks: Steps That Run Every Time, which run a workflow on every session, message or tool call.

## Topics

| Topic | Standard | Copilot | What it teaches |
|-------|----------|---------|-----------------|
| [Prompt Tool & Code Interpreter](01-prompts/readme.md) | Supported | Not supported | Prompts as tools, prompt builder, Prompt assistant and the prompt library, typed inputs and outputs, and code interpreter |
| [Connector Tools: Prebuilt Connectors](02-connectors/readme.md) | Supported | Supported | Prebuilt connectors as tools, how the tool name and description drive orchestration, user versus maker credentials, and component collections |
| Dataverse: Knowledge & Business Records | Supported | Supported | Dataverse as a knowledge source and as a read and write target for business records |
| [Custom Connectors & REST APIs](04-rest-api/readme.md) | Preview | Not supported | The legacy integration path in theory: a custom connector secured with Microsoft Entra ID, the REST API tool, the HTTP request node, and an MCP facade in front of a legacy API with its pros and cons |
| [Computer Use: Apps Without APIs](05-computer-use/readme.md) | Supported | Preview | What computer use automates, where it runs, models and credits per step, guardrails, and when an API is the better choice |
| [Agent Flows: Deterministic Automation](03-agent-flows/readme.md) | Supported | Supported | Agent flows built in Copilot Studio, flows as tools with inputs and outputs, AI actions inside a flow, express mode and billing |
| Workflows: Deterministic Steps with an Agent Node | Not supported | Preview | One Tools surface for connectors, MCP servers and workflows, the node-by-node workflows designer, the agent node, node testing and versions |
| Hooks: Steps That Run Every Time | Not supported | Preview | The six hook events, what each workflow receives and returns, the four patterns (session context, a policy gate before a tool, an audit record, error recovery), scoping to tools, and why a hook fails open |

MCP servers follow in their own module, MCP Servers as Agent Tools, and Work IQ in Work IQ: Context, Tools & Automation.

## Choose an Integration Approach

Every tool type in this module solves a different problem, so the work starts with the request. Learn's integration guidance for Microsoft Copilot harness agents asks one question first: what does a good response look like? A passage from a policy is knowledge, a current value or a changed record is a tool, and an assessment only a specialist can make belongs to a connected agent. The first two answers apply to Standard agents just as well.

| Request | What a good response needs | Component |
|---------|----------------------------|-----------|
| "What does the current escalation policy say?" | An answer from content | Knowledge source |
| "What's the status of case 204?" | A current value from another system | Tool |
| "Submit the approved update for case 204." | A change in another system | Tool |
| "Ask the specialist to assess this exception." | Work that another agent owns | Connected agent |

Among the tools, Learn sets an order: a connector first, an MCP server for custom or internal systems, a workflow for a fixed sequence, and an IQ tool when the context already lives in Foundry, Fabric or Microsoft 365. The rule of thumb for the workflow is to leave ambiguous requests to the agent's reasoning and to put steps that never change into a flow.

| Tool | Pick it when | Watch for |
|------|--------------|-----------|
| Connector | The system is a supported service and the agent needs one defined resource and operation | You choose which actions the agent may call |
| MCP server | No connector fits, a team already runs a server, several agents share the tools, or the API changes often | Every tool the server exposes is available until you turn single tools off, and the server author writes the descriptions |
| Agent flow or workflow | A fixed multistep process, such as update, notify and assign in that order | A flow does not reason; a request that needs judgment stays with the agent |
| Foundry IQ, Fabric IQ, Work IQ | A team already maintains a tuned knowledge base in Foundry, the data sits in a Fabric semantic model, or the answer is in the user's mail, meetings and files | See [Work IQ as a Tool](11-work-iq/readme.md) and [Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ](10-microsoft-iq/readme.md) |

Every approach then runs as somebody. With end-user credentials the agent reaches only what the signed-in user may access, and actions are recorded under that user; with maker-provided credentials everyone acts with the maker's access, so those credentials get only the permissions the agent needs. Read access never implies write access, a data policy can block a tool so it shows as disabled, and an admin can turn maker-provided credentials off for an environment, which sends every tool back to the user's own sign-in.

| Approach | What the connection needs |
|----------|---------------------------|
| Connector | A sign-in or credentials when you add it, and the actions you need on the connector |
| MCP server | A reachable endpoint and the server's own authentication: none, an API key, or OAuth with a client ID and secret |
| Foundry IQ | Access to the knowledge base granted in Microsoft Foundry; one Foundry IQ connection per agent |
| Fabric IQ | Access to the Fabric workspace and its semantic model |
| Work IQ | Work IQ turned on for the tenant; each user signs in and allows the connection |
| Connected agent | A published agent in the same environment that allows connections, owned by you or shared with you |

The agent then chooses among everything you added by name and description, so a vague description sends requests to the wrong place. Say what the tool does, when to use it, what it returns and what it does not do, and remove the MCP tools the agent never needs. A description guides the choice; it never controls access.

| Name | Vague | Clear |
|------|-------|-------|
| Get case status | Works with cases. | Retrieve the current status and owner of a case by case ID. Use for status or ownership questions. Returns the case ID, status, and owner. Doesn't change the case. |
| Submit case update | Handles case requests. | Submit an approved change to a case by case ID. Use only when the requester asks to update a case and approval is recorded. Returns the submission result. Don't use for status questions. |

Test the choice in the Preview chat: send one request each capability should take and one it should refuse, and read the activity map for the source or tool that ran, with its inputs and outputs. [Connector Tools: Prebuilt Connectors](02-connectors/readme.md) goes deeper into descriptions and credentials, and [Generative Orchestration & Multi-Agent Routing](../04-agents-in-depth/03-multi-agent/readme.md) into connected agents.

## Hands-On Demos

| Topic | Harness | Description |
|-------|---------|-------------|
| [Prompt Tool & Code Interpreter](01-prompts/02-prompt-code-interpreter-standard-demo.md) | Standard | Two prompt tools for the help desk agent: one returns every triage in the same JSON shape, one calculates exact backlog figures with code interpreter |
| [Connector Tools: Prebuilt Connectors](02-connectors/02-connector-tools-chain-standard-demo.md) | Standard | Three prebuilt connector tools chained from one sentence, then shared in a component collection |
| Dataverse: Knowledge & Business Records | Standard | The help desk agent answers supplier offer comparisons from two Dataverse tables and records a new offer after confirmation |
| [Custom Connectors & REST APIs](04-rest-api/02-rest-api-public-api-standard-demo.md) (optional) | Standard | A public holiday API called from a topic with an HTTP request node, then as a REST API tool, with the two paths compared |
| [Computer Use: Apps Without APIs](05-computer-use/01-computer-use-legacy-app-standard-demo.md) | Standard | The help desk agent reads values from one web app and types records into another inside the boundaries you set |
| [Agent Flows: Deterministic Automation](03-agent-flows/02-agent-flow-as-tool-standard-demo.md) | Standard | The ticket-logging sequence built once as an agent flow and called by the help desk agent as a tool |
| Workflows: Deterministic Steps with an Agent Node | Copilot | The Northwind Sales Assistant reads live Dataverse records through a prebuilt MCP server, and a workflow hands the drafting step of a post-call follow-up to it through an agent node |
| Hooks: Steps That Run Every Time | Copilot | A purchasing agent loads the approval limit with a Start hook, holds orders above it with a Pre tool use hook, and logs failed calls with an After tool failure hook |

## Labs

| Lab | Harness | Focus |
|-----|---------|-------|
| [Invoke Prompts from a Copilot Studio Agent](../../labs/03-tools/01-prompts/lab-01-build-a-prompt-tool-standard.md) | Standard | A prompt built in prompt builder with typed inputs, called from the agent as a tool |
| [Define Tools with Power Platform Connectors](../../labs/03-tools/02-connectors/lab-01-connector-and-flow-tools-standard.md) | Standard | Excel Online connector tools and a Power Automate flow tool for the HR agent |
| [Call a Hosted REST API from an Agent](../../labs/03-tools/04-rest-api/lab-01-call-a-secured-rest-api-standard.md) (optional) | Standard | The HR API deployed for the class behind a custom connector, called from an agent |
| Build a Sales Account Assistant as a Microsoft Copilot Harness Agent | Copilot | Capstone: build, ground, tool up, skill, and publish a Microsoft Copilot harness agent end to end |
| Guard the HR Agent with Hooks | Copilot | Give an agent on the hosted HR MCP server a Start hook that greets the signed-in user, a Pre tool use hook that refuses to remove employees, and a Post tool use hook that records every tool call |

## Links & Resources

- [Use connectors in Copilot Studio agents](https://learn.microsoft.com/microsoft-copilot-studio/advanced-connectors)
- [Agent flows overview](https://learn.microsoft.com/microsoft-copilot-studio/flows-overview)
- [Extend your agent with Model Context Protocol](https://learn.microsoft.com/microsoft-copilot-studio/agent-extend-action-mcp)
- [Integrate agents with enterprise systems in Microsoft Copilot Studio (Microsoft Copilot)](https://learn.microsoft.com/training/paths/integrate-agents-enterprise-systems-github-copilot-copilot-studio/)
