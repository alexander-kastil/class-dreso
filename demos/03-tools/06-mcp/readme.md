# MCP Servers as Agent Tools

Every connector and REST API tool you add is described by hand, per agent, and stays frozen until someone edits it. The Model Context Protocol (MCP) moves that description to the service: an MCP server publishes its own tools, with names, descriptions, inputs, and outputs, and every agent that connects discovers them when it runs. Change a tool on the server and every connected agent sees the change without being republished.

This topic starts with MCP in Copilot Studio's Standard agents (Learn: standard harness). You learn what a server can expose, how runtime discovery differs from a connector's design-time contract, the three ways to connect a server, which transport and authentication options Copilot Studio supports, and how to limit what an agent may call. It then goes beyond tool calls to what a server can show and ask, with MCP apps, elicitation and tasks, builds one with the food catalog server, and ends with the servers Microsoft hosts: Work IQ and the Microsoft IQ family. The Microsoft Copilot harness agent counterpart is part of Tools, MCP, and the New Workflows Designer.

## Subtopics

| Subtopic | What it teaches |
|----------|-----------------|
| [Own MCP Server: C# SDK](01-own-mcp-server/readme.md) | What a server gives an agent, runtime discovery against a connector, and building a server with the C# MCP SDK |
| [MCP Apps: Views in Chat](02-mcp-apps/readme.md) | Tools that bring a table or a form into the chat, and the move from Adaptive Cards to MCP apps |
| [Elicitation & MCP Tasks](03-elicitation-and-tasks/readme.md) | A server that asks in the middle of a call, and long calls that run in the background |
| [Copilot Studio MCP: Runtime Discovery](04-mcp-in-copilot-studio/readme.md) | Connecting a server to an agent: three ways, transport and authentication, and controlling the tools |
| [Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ](05-microsoft-iq/readme.md) | The Microsoft IQ family: Foundry IQ, Fabric IQ and Web IQ |

## Which client supports what

MCP features land in clients at different speeds, so the plan for a feature starts with the client the team uses. The table shows what Microsoft Learn documents on 2026-12-04; "Not documented" means the pages checked do not name the feature, not that it fails.

| Feature | Copilot Studio Standard | Copilot Studio Copilot harness | Microsoft 365 Copilot chat | Copilot Cowork | Microsoft Foundry |
|---------|-------------------------|--------------------------------|----------------------------|----------------|-------------------|
| MCP Apps | Not documented | Preview, preview chat only | Supported | Interactive widgets through plugins | Not documented |
| Elicitation | Not documented | Not documented | Not documented | Form mode; URL mode not yet | Not documented |
| Tasks | Not documented | Not documented | Not documented | Not documented | Preview, background mode |
| Work IQ tool | Workload tools only | Generally available | Built in | Built in | Preview |

## Key Topics covered in this module

[Extend your agent with Model Context Protocol](https://learn.microsoft.com/microsoft-copilot-studio/agent-extend-action-mcp)

[Connect your agent to an existing MCP server](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-existing-server-to-agent)

[Add tools and resources from an MCP server to your agent](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-components-to-agent)

[Create a new MCP server](https://learn.microsoft.com/microsoft-copilot-studio/mcp-create-new-server)

[Use agent tools to extend, automate, and enhance your agents](https://learn.microsoft.com/microsoft-copilot-studio/guidance/agent-tools)

[Get started with Microsoft Learn MCP Server in Microsoft Copilot Studio](https://learn.microsoft.com/training/support/mcp-get-started-copilot-studio)

[Connect to Dataverse with model context protocol in Microsoft Copilot Studio](https://learn.microsoft.com/power-apps/maker/data-platform/data-platform-mcp-copilot-studio)

[Use MCP apps in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/mcp-apps)

[Add an MCP server to your agent as a tool (Microsoft Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/tools-add-mcp-server)

[Collect structured input with elicitation forms in Copilot Cowork](https://learn.microsoft.com/copilot/cowork/cowork-elicitation-forms)

[Work IQ in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/add-work-iq)

[Microsoft IQ documentation](https://learn.microsoft.com/microsoft-iq)
