# Ask Mid-Task and Run Long Jobs with the Food Catalog Server

![A booking that exceeds stock makes submit_demand ask Copilot Cowork for a delivery date and a confirmation, while run_reorder_check returns a task ID to Claude Code at once and reports checked n of m items until the reorder list is ready.](_images/elicitation-and-tasks-overview.svg)

A food demand that exceeds the stock needs a human decision before it is booked, and the check that finds every dish below its minimum stock takes longer than a chat wants to wait. The Food Catalog MCP server handles both with two MCP extensions. `submit_demand` asks a question in the middle of the call, and `run_reorder_check` runs as a task that reports progress.

What you practice here: seeing elicitation in a client that supports it, answering with accept, decline and cancel, and watching an MCP task report its status.

Duration: about 30 minutes.

## What you'll build

- A Copilot Cowork plugin with the Food Catalog server as its connector.
- A demand within stock that books at once, and a demand above stock that opens a form for the delivery date and a confirmation.
- The three answers to that form: accept with confirmation, decline, and an unticked confirmation.
- The reorder check as a task in Claude Code, with its status messages and its result.

## Prerequisites

- A Copilot Cowork account in a tenant where the administrator allows advanced package uploads, because a plugin with a connector is an advanced package.
- The `wiqd` command-line tool and Node.js on the presenter machine; the demo is presented, not run by learners.
- Claude Code on the presenter machine, started in the command line.
- Network access to the hosted server `https://food-catalog-mcp-apps.azurewebsites.net/api/mcp`, which needs no sign-in. Open the catalog once before you present, because a cold start slows the first call.

## Exercise 1: Add the server to Cowork as a plugin connector

Cowork reaches MCP servers through plugin connectors. You package one connector that points at the hosted server and upload it for yourself.

1. In an empty folder, create and fill the plugin project:

```bash
wiqd plugin create --name food-catalog
wiqd plugin add connector --name "Food Catalog" --description "The canteen's food catalog: catalog, demand booking and reorder check." --url https://food-catalog-mcp-apps.azurewebsites.net/api/mcp
wiqd plugin validate
wiqd plugin package
```

2. In Cowork, open **Customize**, select **Add** > **Upload**, pick the package zip, and share it with **Only you**.
3. Open the plugin and check that the **Food Catalog** connector lists the server's tools.

Expected: the connector shows `submit_demand`, `run_reorder_check` and the catalog tools; no sign-in prompt appears, because the server is anonymous.

## Exercise 2: A demand within stock books at once

Elicitation is a question the server asks only when it needs one. When every quantity is within stock, `submit_demand` has nothing to ask.

1. In Cowork, send:

```text
Submit a food demand for 1 portion of Wiener Schnitzel.
```

Expected: the tool books the demand and returns a demand number such as `D-0001` with the line `1 x Wiener Schnitzel`; no form appears.

## Exercise 3: A demand above stock asks for a delivery date

The server checks whether the client declared form-mode elicitation and whether a quantity exceeds that dish's stock. Cowork supports form mode, so the tool pauses and Cowork renders a native form.

1. Send:

```text
Submit a food demand for 500 portions of Wiener Schnitzel.
```

2. Read the form. Its message names the dish, the quantity requested and the stock.
3. Enter a delivery date in the form `yyyy-MM-dd`, tick **Book the demand anyway**, and submit.

Expected: a form with a **Delivery date** field and a **Book the demand anyway** checkbox appears in the conversation; after you submit it, the result reads `Demand D-0002 noted: 500 x Wiener Schnitzel, delivery on` followed by your date.

## Exercise 4: Decline and an unticked box book nothing

The server decides what each answer means. Only accept with the box ticked books; every other answer leaves the demand unbooked and says so.

1. Send the 500-portion request from Exercise 3 again and select **Decline** on the form.
2. Send it a third time, enter a date, leave **Book the demand anyway** unticked, and submit.
Expected: after the decline and after the unticked submit the tool answers `Nothing booked: the user did not confirm the delivery date for the dishes that are short on stock.`, and no demand number is issued.

> **Note:** Cowork cancels a pending form when you send a new message, and the server treats a cancel like a decline. Cowork supports form mode only, so a request for a password or a key would have to use a different channel.

## Exercise 5: Run the reorder check as a task

`run_reorder_check` takes no parameters. A client that supports MCP Tasks gets a task ID at once and polls the status while the check compares each dish with its minimum stock.

The seeded catalog has no dish below its minimum stock, so the check would return an empty list. You lower one dish first with `update_food_item_stock`.

1. In a terminal, add the server to Claude Code and start it:

```bash
claude mcp add --transport http food-catalog https://food-catalog-mcp-apps.azurewebsites.net/api/mcp
claude
```

2. Lower the stock of one dish below its minimum:

```text
Use update_food_item_stock to lower the stock of Wiener Schnitzel below its minimum stock, then show me the dish.
```

3. Send:

```text
Run the reorder check on the food catalog and tell me what to reorder.
```

4. While the check runs, open the task list:

```text
/tasks
```

Expected: the call returns control to the chat while the task has the status `working` and the message `checked n of m items`; when it completes, the agent lists every dish whose stock is below its minimum, Wiener Schnitzel among them, with a reorder quantity of `minStock - stock`. The status polls every second and each item takes about half a second.

## Exercise 6: See the same tool without tasks

A client without task support must not lose the tool. The server returns the same result as one synchronous response.

1. In Cowork, send:

```text
Run the reorder check on the food catalog and tell me what to reorder.
```

Expected: the answer arrives when the check finishes, with the same list of dishes and reorder quantities and no status messages in between.

## Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| The connector lists no tools in Cowork | Cowork needs the tool definitions in the package | Add a tool description file with the tools from `tools/list` and run `wiqd plugin add connector` with `--tool-description` |
| No form appears for 500 portions | The client does not declare form-mode elicitation, so the server books as before | Use Cowork, or open the demand form view from [Show the Food Catalog as MCP Apps in the Chat](../07-mcp-apps/01-mcp-apps-copilot-demo.md) |
| The package upload is refused | Advanced package uploads are off for the account | Ask the administrator to allow them |
| Claude Code shows no `working` status | The client or the session runs without MCP Tasks, for example `claude -p` | Run it interactively in the command line; otherwise the result arrives synchronously as in Exercise 6 |
| The tool is missing from the server | The hosted server runs an older build | Continue with the tools it lists |

## Summary

You saw a server ask a question in the middle of a call and run a long job in the background. You can now:

- Explain form-mode elicitation and the three answers accept, decline and cancel
- Describe the server-side capability check and its fallback for clients without elicitation
- Explain how a task ID, a status message and polling replace a start tool and a status tool
- Name the clients that support each extension today

Next, [Give an Agent the Work Context with Work IQ](../11-work-iq/01-work-iq-work-context-copilot-demo.md) adds a tool that Microsoft hosts.
