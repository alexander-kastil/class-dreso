# Copilot Studio MCP: Runtime Discovery

This subtopic connects an existing MCP server to a Copilot Studio agent: the ways to connect, the transports and sign-in options, and how to limit what the agent may call.

## Three ways to connect a server

Copilot Studio offers a catalog, a wizard, and a manual path. The catalog under **Add a tool** > **Model Context Protocol** lists prebuilt Microsoft and partner MCP connectors, such as the Microsoft Learn Docs MCP Server and the Dataverse MCP Server; you select one, authorize the connection, and select **Add and configure**. For any other server, the MCP onboarding wizard under **Add a tool** > **New tool** > **Model Context Protocol** asks for a server name, a server description, the server URL, and the authentication type.

The server description in the wizard does the same job as a tool description: the orchestrator reads it to decide whether to call the server at all. The third path, a custom connector created in Power Apps from an OpenAPI schema that describes the MCP endpoint, exists for teams that manage connectors centrally. Organizations can also register their own servers through Agent 365 so administrators approve them before makers see them.

| Path | You provide | Fits |
|------|-------------|------|
| Catalog | A connection | Microsoft and partner servers, such as Microsoft Learn Docs or Dataverse |
| MCP onboarding wizard | Name, description, URL, authentication | Your own or a third-party server, recommended by Learn |
| Custom connector | An OpenAPI schema file for the server | Connectors managed and certified centrally |

## Transport and authentication

Copilot Studio supports the Streamable HTTP transport only. Servers that offer only the older Server-Sent Events (SSE) transport no longer work: Learn states that Copilot Studio stopped supporting SSE for MCP after August 2025. A server that runs only over standard input and output on a developer's machine has to be hosted behind an HTTPS URL before an agent can use it.

The wizard offers three authentication types. None suits public, read-only servers. API key sends a key in a header or a query parameter, and the user of the agent provides the key.

OAuth 2.0 lets each user sign in and grant consent; it comes in three variants: dynamic discovery (dynamic client registration with a discovery endpoint, the simplest), dynamic (registration without discovery, endpoints entered manually), and manual. For dynamic and manual OAuth, Copilot Studio shows a callback URL that you add to the app registration at your identity provider.

## Controlling what the agent may call

All tools on a server are on by default, with the **Allow all** toggle on. Turn it off to switch individual tools on and off, so an agent that only reads can never call a server's delete tool. With **Allow all** off, tools the server adds later stay off until you turn them on, which keeps runtime discovery from widening the agent's reach silently. With it on, a redeploy widens the agent at once: the HR agent offered `assign_shift` as soon as the server added it, so turn **Allow all** off and disable tools the agent has no reason to call, such as `remove_employee` for a scheduling agent.

Governance comes from the connector layer. Copilot Studio reaches MCP servers through Power Platform connectors, so a data policy that blocks a connector also blocks the server and its tools. Each user also needs a connection the first time the agent calls a server that requires sign-in, in the test pane and in every channel. A tool that asks the user for confirmation needs a **Message to display**; without one the call fails with `This tool requires user confirmation, but no confirmation message has been set.`

![One MCP tool registration used from the Copilot Studio test panel and from Microsoft 365 Copilot, each with its own per-user connection to the same HR MCP Server.](../../../labs/03-tools/06-own-mcp-server/_images/mcp-registration-and-connections.svg)

## Hands-On Demo

| Demo | Description | Agent type |
|------|-------------|------------|
| [Connect the Help Desk Agent to the Microsoft Learn MCP Server](01-mcp-connect-server-standard-demo.md) (optional) | The presenter adds the Microsoft Learn Docs MCP Server from the catalog, inspects its tools, restricts them with **Allow all**, routes Microsoft how-to questions to it in the instructions, and connects the same server a second time through the onboarding wizard. | Standard |

## Hands-On Lab

- [Manage a Software Project with the GitHub MCP Server](../../../labs/03-tools/09-mcp-in-copilot-studio/lab-01-manage-a-software-project-with-the-github-mcp-server-standard.md) (optional): learners register the remote GitHub MCP server with a per-user sign-in and let an agent read, create, comment on and close issues.
- [Ground an Agent with the HR MCP Server and Route Staff Questions to It](../../../labs/03-tools/09-mcp-in-copilot-studio/lab-02-ground-with-the-hr-mcp-server-copilot.md): learners add the class HR MCP server to a Microsoft Copilot harness agent, write Instructions that route staff questions to it, and read the Preview step list. An optional step adds Foundry IQ or Fabric IQ when the resources exist.
