# Elicitation & MCP Tasks

A server can ask a question in the middle of a call and can run a long call in the background. This subtopic covers both MCP extensions and the clients that support them.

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

## Hands-On Demo

| Demo | Description |
|------|-------------|
| [Ask Mid-Task and Run Long Jobs with the Food Catalog Server](01-mcp-elicitation-tasks-demo.md) | The presenter books a demand that exceeds stock so the server asks for a delivery date in Copilot Cowork, then runs the reorder check as an MCP task and watches its status in Claude Code. |
