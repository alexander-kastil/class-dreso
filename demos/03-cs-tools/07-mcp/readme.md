# MCP Servers as Agent Tools

Every connector and REST API tool you add is described by hand, per agent, and stays frozen until someone edits it. The Model Context Protocol (MCP) moves that description to the service: an MCP server publishes its own tools, with names, descriptions, inputs, and outputs, and every agent that connects discovers them when it runs. Change a tool on the server and every connected agent sees the change without being republished.

This topic starts with MCP in Copilot Studio's Standard agents (Learn: standard harness). You learn what a server can expose, how runtime discovery differs from a connector's design-time contract, the three ways to connect a server, which transport and authentication options Copilot Studio supports, and how to limit what an agent may call. It then goes beyond tool calls to what a server can show and ask, with MCP apps, elicitation and tasks, builds one with the food catalog server, and ends with the servers Microsoft hosts: Work IQ and the Microsoft IQ family. The Microsoft Copilot harness agent counterpart is part of Tools, MCP, and the New Workflows Designer.

## What an MCP server gives an agent

MCP is an open protocol for connecting language model applications to tools and data. A server can offer three kinds of capability, and Copilot Studio uses two of them.

| Capability | What it is | Used by Copilot Studio |
|------------|------------|------------------------|
| Tools | Functions the model can call to perform an action, such as `add_employee` | Yes |
| Resources | File-like data the agent reads for context, such as an API response or file contents | Yes, when the server returns the resource as the output of one of its tools |
| Prompts | Predefined prompt templates for specific tasks | No |

On the agent, the whole server appears as one tool on the **Tools** page. Its settings page lists the server's tools and a sample of its resources with their names and descriptions, so a maker can see what the agent can reach without opening the server's code.

## Design-time contract versus runtime discovery

A custom connector is a design-time contract: you import an OpenAPI file, map each operation to a tool, and the tool list stays fixed until you import the file again. An MCP server is a runtime contract: the agent asks the server which tools exist, and Copilot Studio reflects added, changed, and removed tools automatically.

![Two lanes: a custom connector imports an OpenAPI file at design time into four fixed operations, while an agent asks the HR MCP Server for its six tools with tools/list at runtime.](../pptx/images/06-01-tool-discovery.svg)

That shift has a cost as well as a benefit. The server owns the tool descriptions, so a maker cannot enrich them in Copilot Studio with extra context about when to call a tool; a vague description has to be fixed on the server. Topics cannot call an MCP server directly, and MCP needs generative orchestration, because only the orchestrator decides when to call one of the server's tools.

| | Connector or REST API tool | MCP server |
|---|---|---|
| Where tool descriptions live | In Copilot Studio, per agent | On the server, shared by every client |
| A new operation appears | After you re-import and re-add it | At runtime, without changing the agent |
| Called from a topic | Yes | No |
| Works with classic orchestration | From topics only | No |
| Best fit | One agent, a stable API, or a quick prototype | Many agents sharing a toolset, or an API that changes often |

Microsoft's guidance follows that table: use MCP when several agents need the same managed toolset or when upstream APIs change often, and call the API directly when no MCP server exists or you are prototyping quickly.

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

![One MCP tool registration used from the Copilot Studio test panel and from Microsoft 365 Copilot, each with its own per-user connection to the same HR MCP Server.](../../../labs/03-cs-tools/07-mcp/_images/mcp-registration-and-connections.svg)

## MCP apps: views in the chat

A tool result is usually text the agent turns into an answer. An MCP app goes further: the tool brings a small interface with it, such as a table, a picker or a form, and the chat shows it beside the result so the user acts in place. An app has three parts: a tool, a view address that starts with `ui://`, and the HTML behind that address.

When the agent calls the tool, the host reads the tool's declared `ui://` address, fetches the HTML from the server with `resources/read`, and renders it in a sandboxed, cross-origin iframe. The view can call the server's tools itself, read resources, send a message into the conversation with `ui/message`, and add context for the agent with `ui/update-model-context`. A view never has direct access to the host page or the user's credentials.

```csharp
[McpServerTool(Name = "show_food_catalog")]
[McpAppUi(ResourceUri = "ui://food-catalog/food-catalog.html", Visibility = [McpUiToolVisibility.Model, McpUiToolVisibility.App])]
public async Task<CallToolResult> ShowFoodCatalog()
```

The Food Catalog MCP server in [`src/food-catalog-mcp`](../../../src/food-catalog-mcp) ships two apps: `show_food_catalog` opens the catalog as a sortable table and `open_demand_form` opens a form with a stepper per dish, which books through `submit_demand`. Connecting a server does not create an app; the server must declare a view for a tool.

A view is never the only way to a function. Clients without app support get the same tools as text, and the plain tools stay in place so the agent, and every client that cannot render a view, still reach the function with one tool call. Spend a view on work that repeats, or where a person approves row by row.

Copilot Studio supports MCP apps on agents powered by the Microsoft Copilot harness, in the Copilot Studio preview chat and in Microsoft Copilot; Teams and web chat are not supported. The host provides a subset of the standard, so check the table before a view relies on a host feature.

| MCP Apps capability | In Microsoft Copilot and the preview chat |
|---------------------|--------------------------------------------|
| `tools/call`, `resources/read`, `ui/message`, `ui/update-model-context` | Supported |
| `ui/open-link` | Supported for HTTP and HTTPS |
| Display modes | Inline, and fullscreen in the side pane |
| Tool cancellation, partial tool input, file download, MCP logging | Not supported |

A view declares the external domains it needs in the resource's `_meta.ui.csp` metadata: `connectDomains` for network requests and `resourceDomains` for scripts, images and styles; anything undeclared is blocked. See [MCP apps in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/mcp-apps) and [MCP Apps in Microsoft 365 Copilot](https://learn.microsoft.com/plugins/plugin-mcp-apps).

## Adaptive Cards to MCP apps

Module 2 teaches Adaptive Cards that collect structured input in a Standard agent's topic. On the Microsoft Copilot harness there are no topics and no card for forms, which stopped every agent that needed one. MCP apps are the way across: the form moves from the agent into the MCP server as a view.

In the Microsoft 365 Copilot plugin world, Adaptive Cards remain response templates in a plugin manifest, for API plugins and for MCP plugins with a pinned tool set. They are not something an MCP server returns. The MCP-native route to a richer interface is the app.

| | Adaptive Card in a Standard agent | MCP app on the server |
|---|---|---|
| Form | Topic **Submit Demand** with nine fixed `Input.Number` fields and a Submit button | Tool `open_demand_form`, chosen by the agent from its description, which loads the dishes with price and stock and shows a stepper per dish and a running total |
| Build | Several hundred lines of JSON in the topic, one column set per dish | One HTML file with its own styles and script |
| Submit | Power Fx keeps the rows with a quantity above 0 and the topic answers | The view calls `submit_demand`; the server drops zero quantities, assigns an id and returns the saved lines; the view then writes a message back to the agent with `ui/message` |

Forms for MCP apps are easy to generate: describe the fields, the behavior (stepper, total, validation) and the tools it calls, then test the view in the MCP Inspector before attaching it to an agent. Plan the channel as well: the demand form shows in the preview chat and in Microsoft 365 Copilot Chat, and not in Teams.

## Elicitation: ask in the middle of a task

Elicitation is the standard way for a server to stop in the middle of a tool call and ask the user for input or approval. The client shows the request, the user answers, and the server continues. The MCP specification defines two modes: form mode for structured, non-sensitive data, and URL mode for sensitive data such as passwords, keys or payments, where the user is sent to an external page and the answers never pass through the client.

The user answers with `accept` (in form mode with data), `decline` or `cancel`, and the server decides what each means. A server that pauses for an answer can also hand the request back to the client and resume later with the state it was given, so a long approval does not hold a connection open. Copilot Cowork supports form mode only; its forms are flat objects of strings, numbers, booleans and enums, with `title` and `description` as labels, and the guidance is no secrets, five to seven fields at most, and one pending form at a time.

Not every host asks yet, so the server checks the client's declared capabilities first and falls back when elicitation is missing. The food catalog does exactly that in `submit_demand`: when the client declares form-mode elicitation and a quantity exceeds that dish's stock, the tool asks for a delivery date and a confirmation before it books.

```csharp
if (shortages.Count > 0 && server.ClientCapabilities?.Elicitation?.Form is not null)
{
    var answer = await AskAsync(server, context, BuildDeliveryForm(shortages));
    var confirmed = answer.Action == "accept"
        && answer.Content is not null
        && answer.Content.TryGetValue("confirm", out var confirm)
        && confirm.ValueKind == JsonValueKind.True;
    if (!confirmed)
    {
        return new CallToolResult
        {
            Content = [new TextContentBlock { Text = "Nothing booked: the user did not confirm the delivery date for the dishes that are short on stock." }]
        };
    }
}
```

Accept with the confirmation ticked books the demand with the delivery date; decline, cancel or an unticked box books nothing, and the result says so. A client without elicitation gets today's behavior, and there the demand form view is the human in the loop. Elicitation fits short forms; for nested data, searchable lists or a preview, use an MCP app. See [Collect structured input with elicitation forms in Copilot Cowork](https://learn.microsoft.com/copilot/cowork/cowork-elicitation-forms).

## MCP Tasks: long-running calls

Tool calls are built for answers in seconds, and many clients and proxies cut a call off after a short time. Microsoft Foundry ends a non-streaming MCP tool call after 100 seconds. The usual workaround splits a long job into a start tool and a status tool, and makes the model poll, which costs a turn and tokens per check and depends on the prompt.

MCP Tasks is an official extension that replaces the workaround. The server accepts the long call and returns a task ID at once, like a claim ticket, and keeps working in the background. The client polls with that ID at the interval the server names, reads a short status message, can cancel, and fetches the result when the status is `completed`.

| Status | Meaning |
|--------|---------|
| `working` | The server runs the job and reports a status message |
| `input_required` | The job needs a decision from the user |
| `completed` | The result is ready to fetch |

The server stores the task before it returns the ID, so a dropped connection or a restarted client resumes with the same ID. A client without task support gets the same result from the same tool as one synchronous response, so tools move over one at a time and no client is lost. In the food catalog, `run_reorder_check` compares every dish with its minimum stock and returns the dishes that need reordering with a reorder quantity of `minStock - stock`; as a task it reports `checked n of m items` while it works.

```csharp
builder.Services.AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithToolsFromAssembly()
    .WithResourcesFromAssembly()
    .WithMcpApps()
    .WithTasks(taskStore, tasks => tasks.ExecutionModeSelector = context =>
        context.MatchedPrimitive is McpServerTool tool && tool.ProtocolTool.Name == "run_reorder_check"
            ? McpTaskExecutionMode.Optional
            : McpTaskExecutionMode.Synchronous);
```

Support is uneven. Microsoft Foundry agents run long MCP calls in background mode, which is in preview and needs a model that supports background mode; Claude Code supports tasks in its command line, Agent SDK and GitHub Actions in public beta; the Copilot Studio and Microsoft 365 Copilot pages checked do not name tasks. See [Use Model Context Protocol (MCP) tools in Foundry agents](https://learn.microsoft.com/azure/foundry/agents/how-to/tools/model-context-protocol).

## Own server: the C# MCP SDK

The Food Catalog MCP server in [`src/food-catalog-mcp`](../../../src/food-catalog-mcp) is a .NET 10 web app on the official C# MCP SDK, version 2.4.0, with the `ModelContextProtocol.Extensions.Apps` and `ModelContextProtocol.Extensions.Tasks` packages beside `ModelContextProtocol.AspNetCore`. It serves its REST controllers and the MCP endpoint `/api/mcp` from one app, which is the facade pattern from [Custom Connectors & REST APIs](../05-rest-api/readme.md) in practice.

| Part | What it shows |
|------|---------------|
| `[McpServerTool]` methods in `FoodCatalogTools.cs` | Seven catalog tools; the description text is what the orchestrator reads |
| `[McpAppUi]` in `CatalogTools.cs` and `DemandTools.cs` | A tool that declares a `ui://food-catalog/...` view |
| `Resources/` | The view HTML served through `resources/read` |
| `submit_demand` in `DemandTools.cs` | A capability check and an elicitation form with a fallback |
| `run_reorder_check` in `ReorderTools.cs` | A tool that runs as a task when the client supports it |
| `Program.cs` | `AddMcpServer()` with the HTTP transport, tools, resources, apps and tasks, and `MapMcp("/api/mcp")` |

A tool is a method with two attributes, and its `[Description]` is the contract the model reads. The HR MCP server in `src/hr-mcp-server` is the smallest version of the same idea: six tools, no views, no tasks.

```csharp
[McpServerTool(Name = "run_reorder_check")]
public async Task<List<ReorderItem>> RunReorderCheck(CancellationToken cancellationToken = default)
```

Check that an answer really came from the server. When a reply names people or dishes the server does not hold, the orchestrator answered without calling it, and the activity map shows no tool call. The server's search semantics bind the agent too: while the deployed HR `search_employees` matched only single names, a full-name request returned an empty list and the agent refused to book.

## Work IQ: the work context as a tool

Work IQ is Microsoft's intelligence layer over how people work in Microsoft 365: mail, meetings, chats, files and people. In Copilot Studio it is a managed MCP tool. It is generally available on the Microsoft Copilot harness and added by default to every new agent there.

You scope it by workload: SharePoint, OneDrive, Outlook mail, Teams, Calendar and People are selected by default, and Business apps (Dynamics 365 and Power Apps) is a preview workload you switch on in the agent's settings. Selection is whole workloads only, not single sites or mailboxes. Write operations are on by default, within the signed-in user's permissions, and admins govern the tool in the Microsoft 365 admin center.

Standard agents have no Work IQ tool. They have the older workload tools, such as Mail, Teams, OneDrive, SharePoint, Calendar and Word, which Learn describes as a legacy experience that is not a rebrand of Work IQ and runs on standard licensing. Work IQ runs on Copilot Credits with consumption billing, and no separate spending policy is required.

| Way in | What it is | Use it for |
|--------|------------|------------|
| Work IQ tool in a Copilot harness agent | A managed MCP tool, scoped by workload | An agent in Copilot Studio that needs the user's work context |
| Work IQ MCP server | Tools such as `search_paths`, `get_schema`, `fetch` and `ask` for a coding agent | Reading work signals from a terminal |
| Work IQ over A2A | Agent-to-agent calls to `https://workiq.svc.cloud.microsoft/a2a/` from your own app | An app of your own that asks Work IQ a question |

The class repository carries a small A2A client in [`src/work-iq-client`](../../../src/work-iq-client). It signs in with the Microsoft Authentication Library, sends one `SendMessage` request with A2A version 1.0, and prints the answer with its citations; every call runs as the signed-in user, so the answer matches what Copilot Chat gives the same person. See [Work IQ in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/add-work-iq) and the [Work IQ A2A overview](https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/a2a/overview).

## Microsoft IQ: Foundry, Fabric and Web

Work IQ is one of four capabilities of Microsoft IQ, the intelligence layer that grounds agents in shared context. Each answers a different kind of question, each stands alone, and Microsoft says they work best combined.

| IQ | Reasons over | Reaches an agent as | Status and limits |
|----|--------------|---------------------|-------------------|
| Work IQ | How people work: mail, meetings, chats, files, people | The Work IQ tool on the Copilot harness | Generally available in Copilot Studio |
| Foundry IQ | Policies, authoritative documents and curated knowledge bases across Azure, SharePoint, OneLake and the web | A Copilot Studio tool that connects a knowledge base; in Foundry a connection to the knowledge base's MCP endpoint | Copilot Studio tool in preview on Copilot harness agents, one connection per agent |
| Fabric IQ | Business entities and analytical data in OneLake and Power BI, through an ontology | Fabric IQ MCP with `list_ontology_entity_types` and `search_ontology`; in Foundry the `fabric_iq_preview` tool | Preview; Fabric capacity F2 or higher; the one IQ server documented for Standard agents |
| Web IQ | The public web: search, news, images, videos, places | REST at `https://api.microsoft.ai/v3` and an MCP endpoint at `https://api.microsoft.ai/v3/mcp` | Needs a Web IQ Azure resource in a paid subscription; Learn has no Copilot Studio page for it |

Foundry IQ builds on knowledge sources and a knowledge base that runs agentic retrieval: it plans a query, runs parallel subqueries, reranks and merges the results, and returns citations. Fabric IQ is the semantic layer over business data, with the ontology as its core item. Web IQ is a suite of web grounding APIs, not a model, and it returns ranked, citation-ready context.

An agent picks the IQ by the question it must answer. "What did the customer ask for in last week's thread?" is Work IQ, "What does our returns policy say?" is Foundry IQ, "How did revenue per region develop?" is Fabric IQ, and "What changed in the vendor's public documentation?" is Web IQ. See [Microsoft IQ documentation](https://learn.microsoft.com/microsoft-iq), [Foundry IQ](https://learn.microsoft.com/azure/foundry/agents/concepts/what-is-foundry-iq), [Fabric IQ](https://learn.microsoft.com/fabric/iq/overview) and [Web IQ](https://learn.microsoft.com/web-iq/overview).

## Which client supports what

MCP features land in clients at different speeds, so the plan for a feature starts with the client the team uses. The table shows what Microsoft Learn documents on 2026-12-04; "Not documented" means the pages checked do not name the feature, not that it fails.

| Feature | Copilot Studio Standard | Copilot Studio Copilot harness | Microsoft 365 Copilot chat | Copilot Cowork | Microsoft Foundry |
|---------|-------------------------|--------------------------------|----------------------------|----------------|-------------------|
| MCP Apps | Not documented | Preview, preview chat only | Supported | Interactive widgets through plugins | Not documented |
| Elicitation | Not documented | Not documented | Not documented | Form mode; URL mode not yet | Not documented |
| Tasks | Not documented | Not documented | Not documented | Not documented | Preview, background mode |
| Work IQ tool | Workload tools only | Generally available | Built in | Built in | Preview |

## Hands-On Demos

- [Schedule Restaurant Staff Through an HR MCP Server](demo-restaurant-hr-mcp.md): the presenter rebuilds CS-Restaurant HR Manager, connects the repository's HR MCP server through the onboarding wizard, finds staff by role and language, books two shifts after a confirmation, and mails the schedule with an Outlook tool.
- [Show the Food Catalog as MCP Apps in the Chat](demo-food-catalog-mcp-apps.md): the presenter connects the food catalog server to a Microsoft Copilot harness agent, opens the catalog table and the demand form as views in the chat, books a demand from the form, and compares the form with the Adaptive Card it replaces.
- [Ask Mid-Task and Run Long Jobs with the Food Catalog Server](demo-elicitation-and-tasks.md): the presenter books a demand that exceeds stock so the server asks for a delivery date in Copilot Cowork, then runs the reorder check as an MCP task and watches its status in Claude Code.
- [Give an Agent the Work Context with Work IQ](demo-work-iq-tool.md): the presenter scopes the Work IQ tool of a Microsoft Copilot harness agent by workload, then calls the Work IQ A2A endpoint from the class .NET client and compares the three IQ servers in the tool gallery.
- [Connect the Help Desk Agent to the Microsoft Learn MCP Server](demo-connect-an-mcp-server.md) (optional): the presenter adds the Microsoft Learn Docs MCP Server from the catalog, inspects its tools, restricts them with **Allow all**, routes Microsoft how-to questions to it in the instructions, and connects the same server a second time through the onboarding wizard.

## Hands-On Labs

- [Give an Agent MCP Tools on the Hosted Server](../../../labs/03-cs-tools/07-mcp/lab-01-give-an-agent-mcp-tools.md): learners register the HR MCP server deployed for the class as a tool, connect per user, test its six tools, and publish the agent to Microsoft 365 Copilot.
- [Manage a Software Project with the GitHub MCP Server](../../../labs/03-cs-tools/07-mcp/lab-02-manage-a-software-project-with-the-github-mcp-server.md) (optional): learners register the remote GitHub MCP server with a per-user sign-in and let an agent read, create, comment on and close issues.
- [Show MCP App Views from the Hosted Food Catalog](../../../labs/03-cs-tools/07-mcp/lab-03-show-mcp-app-views.md): learners connect the hosted food catalog server to a Microsoft Copilot harness agent, open the catalog table and the demand form in the chat, and book a demand from the view.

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
