# Extending Copilot Studio Agents with Tools

A grounded agent can answer questions; a tooled agent can act. This module moves a Standard agent (Learn: standard harness) from reading knowledge to calling real systems: running a prompt, invoking connectors and agent flows, calling a REST API, driving a user interface that has no API at all, and reaching an MCP server. Each tool type has a job it does best, and the maker skill is choosing the right one.

![A Copilot Studio agent in the centre reaching the tool types of this module, each labelled with what it reaches.](pptx/images/00-01-tool-types.svg)

Adding a tool is a configuration task in the agent's **Tools** area. Tools, MCP and workflows return for Microsoft Copilot harness agents in Tools, MCP, and the New Workflows Designer, so the concepts carry straight across.

## Topics

| Topic | What it teaches |
|-------|-----------------|
| [Prompt Tool & Code Interpreter](01-prompts/readme.md) | Prompts as tools, prompt builder, Prompt assistant and the prompt library, typed inputs and outputs, and code interpreter |
| [Connector Tools: Prebuilt Connectors](03-connectors/readme.md) | Prebuilt connectors as tools, how the tool name and description drive orchestration, user versus maker credentials, and component collections |
| [Agent Flows: Deterministic Automation](04-agent-flows/readme.md) | Agent flows built in Copilot Studio, flows as tools with inputs and outputs, AI actions inside a flow, express mode and billing |
| [Custom Connectors & REST APIs](05-rest-api/readme.md) | The legacy integration path in theory: a custom connector secured with Microsoft Entra ID, the REST API tool, the HTTP request node, and an MCP facade in front of a legacy API with its pros and cons |
| [Computer Use: Apps Without APIs](06-computer-use/readme.md) | What computer use automates, where it runs, models and credits per step, guardrails, and when an API is the better choice |
| [MCP Servers as Agent Tools](07-mcp/readme.md) | MCP servers as tools, runtime discovery, transport and authentication, MCP apps, elicitation and tasks, building a server in C#, Work IQ as a tool, and the Microsoft IQ family |

## Hands-On Demos

| Topic | Description |
|-------|-------------|
| [Prompt Tool & Code Interpreter](01-prompts/demo-prompt-tool-with-code-interpreter.md) | Two prompt tools for the help desk agent: one returns every triage in the same JSON shape, one calculates exact backlog figures with code interpreter |
| [Connector Tools: Prebuilt Connectors](03-connectors/demo-connector-tools.md) | Three prebuilt connector tools chained from one sentence, then shared in a component collection |
| [Agent Flows: Deterministic Automation](04-agent-flows/demo-build-an-agent-flow.md) | The ticket-logging sequence built once as an agent flow and called by the help desk agent as a tool |
| [Custom Connectors & REST APIs](05-rest-api/demo-rest-api-tool.md) (optional) | A public holiday API called from a topic with an HTTP request node, then as a REST API tool, with the two paths compared |
| [Computer Use: Apps Without APIs](06-computer-use/demo-computer-use.md) | The help desk agent reads values from one web app and types records into another inside the boundaries you set |
| [MCP Servers as Agent Tools](07-mcp/demo-connect-an-mcp-server.md) | The help desk agent connected to the Microsoft Learn MCP Server, with control over which of its tools the agent may call |
| [MCP Servers as Agent Tools](07-mcp/demo-food-catalog-mcp-apps.md) | The food catalog server connected to a Microsoft Copilot harness agent, with the catalog table and the demand form as views in the chat |
| [MCP Servers as Agent Tools](07-mcp/demo-elicitation-and-tasks.md) | A demand above stock that makes the server ask for a delivery date in Copilot Cowork, and a reorder check that runs as an MCP task |
| [MCP Servers as Agent Tools](07-mcp/demo-work-iq-tool.md) | The Work IQ tool of a Microsoft Copilot harness agent scoped by workload, the Work IQ A2A endpoint called from .NET, and the IQ servers compared |

## Labs

| Lab | Focus |
|-----|-------|
| [Invoke Prompts from a Copilot Studio Agent](../../labs/03-cs-tools/01-prompts/lab-01-build-a-prompt-tool.md) | A prompt built in prompt builder with typed inputs, called from the agent as a tool |
| [Define Tools with Power Platform Connectors](../../labs/03-cs-tools/03-connectors/lab-01-connector-and-flow-tools.md) | Excel Online connector tools and a Power Automate flow tool for the HR agent |
| [Call a Hosted REST API from an Agent](../../labs/03-cs-tools/05-rest-api/lab-01-call-a-secured-rest-api.md) (optional) | The HR API deployed for the class behind a custom connector, called from an agent |
| [Give an Agent MCP Tools on the Hosted Server](../../labs/03-cs-tools/07-mcp/lab-01-give-an-agent-mcp-tools.md) | The HR MCP server deployed for the class registered as a tool, with every server tool discovered at runtime |
| [Show MCP App Views from the Hosted Food Catalog](../../labs/03-cs-tools/07-mcp/lab-03-show-mcp-app-views.md) | The hosted food catalog server connected to a Microsoft Copilot harness agent, with the catalog table and the demand form opened as views and a demand booked from the form |

## Links & Resources

- [Use connectors in Copilot Studio agents](https://learn.microsoft.com/microsoft-copilot-studio/advanced-connectors)
- [Agent flows overview](https://learn.microsoft.com/microsoft-copilot-studio/flows-overview)
- [Extend your agent with Model Context Protocol](https://learn.microsoft.com/microsoft-copilot-studio/agent-extend-action-mcp)
