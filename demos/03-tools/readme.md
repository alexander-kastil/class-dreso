# Extending Copilot Studio Agents with Tools

A grounded agent can answer questions; a tooled agent can act. This module moves a Standard agent (Learn: standard harness) from reading knowledge to calling real systems: running a prompt, invoking connectors and agent flows, reading and writing Dataverse, calling a REST API, driving a user interface that has no API at all, and reaching an MCP server. Each tool type has a job it does best, and the maker skill is choosing the right one.

![A Copilot Studio agent in the centre reaching the tool types of this module, each labelled with what it reaches.](pptx/images/00-01-tool-types.svg)

Adding a tool is a configuration task in the agent's **Tools** area. Tools, MCP and workflows return for Microsoft Copilot harness agents in Tools, MCP, and the New Workflows Designer, so the concepts carry straight across.

## Topics

| Topic | What it teaches |
|-------|-----------------|
| [Prompt Tool & Code Interpreter](01-prompts/readme.md) | Prompts as tools, prompt builder, Prompt assistant and the prompt library, typed inputs and outputs, and code interpreter |
| [Connector Tools: Prebuilt Connectors](02-connectors/readme.md) | Prebuilt connectors as tools, how the tool name and description drive orchestration, user versus maker credentials, and component collections |
| [Agent Flows: Deterministic Automation](03-agent-flows/readme.md) | Agent flows built in Copilot Studio, flows as tools with inputs and outputs, AI actions inside a flow, express mode and billing |
| Dataverse: Knowledge & Business Records | Dataverse as a knowledge source and as a read and write target for business records |
| [Custom Connectors & REST APIs](04-rest-api/readme.md) | The legacy integration path in theory: a custom connector secured with Microsoft Entra ID, the REST API tool, the HTTP request node, and an MCP facade in front of a legacy API with its pros and cons |
| [Computer Use: Apps Without APIs](05-computer-use/readme.md) | What computer use automates, where it runs, models and credits per step, guardrails, and when an API is the better choice |
| [MCP Servers as Agent Tools](06-mcp/readme.md) | MCP servers as tools, runtime discovery, transport and authentication, MCP apps, elicitation and tasks, building a server in C#, Work IQ as a tool, and the Microsoft IQ family |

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
| Foundry IQ, Fabric IQ, Work IQ | A team already maintains a tuned knowledge base in Foundry, the data sits in a Fabric semantic model, or the answer is in the user's mail, meetings and files | See [Work IQ as a Tool](07-work-iq/readme.md) and [Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ](06-mcp/05-microsoft-iq/readme.md) |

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

| Topic | Description |
|-------|-------------|
| [Prompt Tool & Code Interpreter](01-prompts/02-demo-prompt-code-interpreter.md) | Two prompt tools for the help desk agent: one returns every triage in the same JSON shape, one calculates exact backlog figures with code interpreter |
| [Connector Tools: Prebuilt Connectors](02-connectors/02-demo-connector-tools-chain.md) | Three prebuilt connector tools chained from one sentence, then shared in a component collection |
| [Agent Flows: Deterministic Automation](03-agent-flows/02-demo-agent-flow-as-tool.md) | The ticket-logging sequence built once as an agent flow and called by the help desk agent as a tool |
| Dataverse: Knowledge & Business Records | The help desk agent answers supplier offer comparisons from two Dataverse tables and records a new offer after confirmation |
| [Custom Connectors & REST APIs](04-rest-api/02-demo-rest-api-public-api.md) (optional) | A public holiday API called from a topic with an HTTP request node, then as a REST API tool, with the two paths compared |
| [Computer Use: Apps Without APIs](05-computer-use/01-demo-computer-use-legacy-app.md) | The help desk agent reads values from one web app and types records into another inside the boundaries you set |
| [MCP Servers as Agent Tools](06-mcp/04-mcp-in-copilot-studio/01-demo-mcp-connect-server.md) | The help desk agent connected to the Microsoft Learn MCP Server, with control over which of its tools the agent may call |
| [MCP Servers as Agent Tools](06-mcp/02-mcp-apps/01-demo-mcp-apps.md) | The food catalog server connected to a Microsoft Copilot harness agent, with the catalog table and the demand form as views in the chat |
| [MCP Servers as Agent Tools](06-mcp/03-elicitation-and-tasks/01-demo-mcp-elicitation-tasks.md) | A demand above stock that makes the server ask for a delivery date in Copilot Cowork, and a reorder check that runs as an MCP task |
| [MCP Servers as Agent Tools](07-work-iq/01-demo-work-iq-work-context.md) | The Work IQ tool of a Microsoft Copilot harness agent scoped by workload, the Work IQ A2A endpoint called from .NET, and the IQ servers compared |
| [MCP Servers as Agent Tools](06-mcp/05-microsoft-iq/01-demo-mcp-foundry-iq.md) | A sourcing policy and an incident log turned into a Foundry IQ knowledge base, connected to a Microsoft Copilot harness agent, with one answer drawn from both documents |

## Labs

| Lab | Focus |
|-----|-------|
| [Invoke Prompts from a Copilot Studio Agent](../../labs/03-tools/01-prompts/lab-01-build-a-prompt-tool.md) | A prompt built in prompt builder with typed inputs, called from the agent as a tool |
| [Define Tools with Power Platform Connectors](../../labs/03-tools/02-connectors/lab-01-connector-and-flow-tools.md) | Excel Online connector tools and a Power Automate flow tool for the HR agent |
| [Call a Hosted REST API from an Agent](../../labs/03-tools/04-rest-api/lab-01-call-a-secured-rest-api.md) (optional) | The HR API deployed for the class behind a custom connector, called from an agent |
| [Give an Agent MCP Tools on the Hosted Server](../../labs/03-tools/06-mcp/01-own-mcp-server/lab-01-give-an-agent-mcp-tools.md) | The HR MCP server deployed for the class registered as a tool in the HR Agent, with every server tool discovered at runtime |
| [Show MCP App Views from the Hosted Food Catalog](../../labs/03-tools/06-mcp/02-mcp-apps/lab-01-show-mcp-app-views.md) | The hosted food catalog server connected to a Microsoft Copilot harness agent, with the catalog table and the demand form opened as views and a demand booked from the form |
| [Ground an Agent in the Hosted Foundry IQ Knowledge Base](../../labs/03-tools/06-mcp/05-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq.md) | The class Foundry IQ knowledge base connected to Food Stock Buddy with the learner's own identity, with the trace showing which IQ tool answered |

## Links & Resources

- [Use connectors in Copilot Studio agents](https://learn.microsoft.com/microsoft-copilot-studio/advanced-connectors)
- [Agent flows overview](https://learn.microsoft.com/microsoft-copilot-studio/flows-overview)
- [Extend your agent with Model Context Protocol](https://learn.microsoft.com/microsoft-copilot-studio/agent-extend-action-mcp)
- [Integrate agents with enterprise systems in Microsoft Copilot Studio (Microsoft Copilot)](https://learn.microsoft.com/training/paths/integrate-agents-enterprise-systems-github-copilot-copilot-studio/)
