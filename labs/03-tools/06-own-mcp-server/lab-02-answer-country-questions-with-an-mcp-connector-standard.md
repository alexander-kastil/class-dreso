# Answer Country Questions with a Published MCP Connector

**Requirements & Setup:** [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [Permissions](../../../setup/permissions.md)

In [Give an Agent MCP Tools on the Hosted Server](lab-01-give-an-agent-mcp-tools-standard.md) the MCP server was a web app that someone had to deploy and keep running. The Countries MCP server you use here has no web app at all: it lives inside a custom connector, and a short C# script in the connector answers every MCP call itself. You build a Country Explorer agent, give it the six tools of that connector, and watch the agent pick, fill and chain them.

What you practice here: consuming an MCP server that a custom connector hosts, and reading the activity map to see which tool ran with which arguments.

Duration: about 25 minutes.

## What you will build

- A Standard agent named Country Explorer that answers questions about countries and cities for colleagues preparing projects abroad
- The Countries MCP connector added as one tool, with its six tools discovered at runtime
- Tested prompts that use one tool, chain three tools, and run into the server's own input checks

## The moving parts

```mermaid
flowchart LR
    A["Copilot Studio<br/>Country Explorer"] --> B["MCP tool<br/>Countries MCP"]
    B --> C["Custom connector code<br/>Script : ScriptBase"]
    C --> D["countries.dev<br/>public API"]
```

The connector's OpenAPI definition has a single POST operation marked `x-ms-agentic-protocol: mcp-streamable-1.0`, which tells Copilot Studio to treat the connector as an MCP server. The connector's custom code receives every POST and answers the JSON-RPC message itself: `initialize` returns the server name `Workshop MCP` and version `2.0.0`, `tools/list` returns the six tool descriptions with their input schemas, and `tools/call` runs one tool. Only the tools that need data call `https://countries.dev`, through `this.Context.SendAsync`.

The agent learns the tool list from `tools/list`, so the names, descriptions and limits it works with are the ones written in the script. This is the definition of `search_cities`, which you will test in Exercise 3:

```csharp
Tool("search_cities",
    "Searches cities within a country, sorted by population. Omit query to retrieve the largest cities.",
    new JObject
    {
        ["country_code"] = CountryCodeSchema(),
        ["query"] = new JObject
        {
            ["type"] = "string",
            ["description"] = "Optional full or partial city name."
        },
        ["limit"] = new JObject
        {
            ["type"] = "integer",
            ["minimum"] = 1,
            ["maximum"] = 20,
            ["default"] = 5
        }
    },
    new JArray("country_code"))
```

## The tools on offer

| Tool | Input | What comes back |
| --- | --- | --- |
| `get_workshop_info` | none | A welcome text that proves the server is reachable |
| `get_country_info` | `country_code` | The full country record: capital, population, area, currencies, languages and more |
| `get_population_density` | `country_code` | Population, area in km² and the density rounded to two decimals, in inhabitants per km2 |
| `compare_countries` | `country_codes`, two to five distinct codes | Capital, population, area, currencies, languages and density for each country |
| `get_borders` | `country_name`, the exact English name | The number of neighbours and each neighbour's name, code and capital |
| `search_cities` | `country_code`, optional `query` and `limit` | Cities sorted by population, with population, latitude, longitude and time zone |

Every `country_code` is a two-letter ISO code such as `PL`, `ES` or `DE`. `get_borders` is the one tool that takes a country name instead.

## Prerequisites

- A Microsoft 365 tenant and a Power Platform environment with Copilot Studio.
- Your own environment: select the environment name at the bottom of the left navigation (**Switch environment**) and check that **Current environment** shows the environment named after your account. Work through the whole lab in it, never in the shared Default environment.
- The Countries MCP connector, published for the class. You do not create or edit it; countries.dev needs no API key and no sign-in.

---

## Exercise 1: Create the Country Explorer agent

The agent's instructions decide when it reaches for the tools and how it turns their JSON into an answer. The tool schemas ask for ISO codes, so the instructions also tell the agent to convert country names before it calls a tool.

### Step 1: Create the agent

Open [Copilot Studio](https://copilotstudio.microsoft.com) and switch to your own environment. On the home page, open the dropdown next to **New agent** and, under **Other ways to build**, select **Agent** with the **Standard** badge. In the **Name your agent** dialog enter `Country Explorer` and confirm.

When the agent page opens, select **Edit** in the **Details** section, enter this **Description**, and select **Save**:

```text
Answers questions about countries, their neighbours and their cities with live data from the Countries MCP server
```

Expected: the agent page shows Country Explorer with your description in the **Details** section.

### Step 2: Write the instructions

Select **Edit** in the **Instructions** section, paste this text, and select **Save**:

```text
You are Country Explorer. You answer questions about countries and cities for colleagues who prepare projects abroad.
Use the Countries MCP tools for every fact about a country, its neighbours or its cities. Never answer such facts from memory.
The tools take two-letter ISO country codes such as PL, ES or DE. Convert country names to codes yourself. Only get_borders takes the exact English country name.
When you compare countries, answer with a table: country, capital, population, area in km², population density, currencies, languages.
Give every population density with the unit inhabitants per km².
If a tool returns an error, tell the user what to change, for example fewer countries or a smaller number of cities.
```

Expected: the **Instructions** section shows the six lines.

---

## Exercise 2: Add the Countries MCP connector

One tool registration brings all six tools, because Copilot Studio asks the connector for its tool list instead of importing a fixed set of operations.

### Step 1: Add the tool

Go to **Tools** and select **Add a tool**. Select **Model Context Protocol**: the list of available MCP connectors opens. Select **Countries MCP**.

Copilot Studio asks for a connection. Select **Create a new connection**, then **Create**; there is nothing to enter, because the connector has no authentication. Select **Add and configure** (on some tenants the button reads **Add to agent**).

Expected: Copilot Studio opens the settings page of **Countries MCP**, and the connector appears in the agent's **Tools** list.

### Step 2: Check the discovered tools

On the settings page, look at the **Tools** section. If you closed the page, go to **Tools** and select **Countries MCP** again.

Expected: the section lists the six tools from the table above, `get_workshop_info` to `search_cities`, each with the description the script returns from `tools/list`, and the **Allow all** toggle is on.

> **Note:** If you later add a seventh tool to the script, the agent picks it up from `tools/list` without being changed. A classic custom connector would need its definition imported again.

---

## Exercise 3: Ask questions that use one tool

Each prompt below targets one tool. Keep the activity map open while you test: it shows the tool node, the arguments the agent filled in, and the result the server returned. If the test pane offers **...** > **Show activity map when testing**, check that it is on.

### Step 1: Prove the server answers

```text
Is the workshop MCP server working?
```

Expected: the activity map shows `get_workshop_info` with no arguments, and the reply passes on the server's text: `Welcome to the Drees & Sommer Copilot Studio workshop! Our custom MCP server is working.` If Copilot Studio asks you to **Open connection manager**, connect there and select **Retry**.

### Step 2: Look up one country

```text
What is the capital of Poland, how many people live there, and which currency do they pay with?
```

Expected: `get_country_info` runs with `country_code` set to `PL`, although you wrote Poland. The agent converted the name, as its instructions say, and answers from the returned record.

### Step 3: Let the server calculate

```text
How densely populated is Spain?
```

Expected: `get_population_density` runs with `ES`. The result holds `population`, `area_km2`, `population_density` and `unit`, and the reply gives the density in inhabitants per km². The script divides population by area and rounds to two decimals, so the number is the server's, not the model's.

### Step 4: Compare countries

```text
Compare Poland, Spain and Germany.
```

Expected: one `compare_countries` call with `country_codes` set to `PL`, `ES` and `DE`, and a reply in the table format of the instructions.

### Step 5: Find cities

```text
Which are the five largest cities in Spain?
```

```text
Find Spanish cities whose name contains San.
```

Expected: both prompts call `search_cities` with `ES`. The first sends `limit` 5 or leaves it out, which gives the same default of 5; the second adds `query` set to `San`.

### Step 6: Find neighbours by name

```text
Which countries share a land border with Austria?
```

Expected: `get_borders` runs with `country_name` set to `Austria`, the English name and not `AT`. The result carries `number_of_neighbors` and a `neighbors` list with name, code and capital for each.

---

## Exercise 4: Chain tools and meet the server's limits

The orchestrator can plan several tool calls for one question, feeding the result of one call into the next. The script's schema limits shape that plan, and the script still checks every input it receives.

### Step 1: Chain three tools

```text
We are preparing a project in Poland. Which countries border Poland, which of those neighbours has the highest population density, and what are its three largest cities?
```

Expected: the activity map shows a chain. It starts with `get_borders` for `Poland`, then gets the density of each neighbour, then calls `search_cities` with that neighbour's code and `limit` 3. Poland has more than five neighbours and `compare_countries` takes at most five codes, so the plan depends on the model: it calls `compare_countries` more than once or `get_population_density` once per neighbour. Both are correct uses of the tools.

### Step 2: Ask for more than the schema allows

```text
List the 50 largest cities in Germany.
```

Expected: the reply lists no more than 20 cities. The schema caps `limit` at 20, so the agent usually sends 20 and says so. If it sends 50, the script refuses with `Limit must be an integer from 1 to 20.` and the agent passes that on, as its instructions ask.

### Step 3: Break the comparison rule

```text
Compare Poland, Spain, Germany, France, Italy and Portugal in one table.
```

Expected: six countries are one more than `compare_countries` accepts. Depending on the model, the agent splits the work into two calls and merges the table, or the script answers `Provide two to five country codes.` and the agent asks you to drop a country.

---

## Checkpoint

- [ ] Country Explorer has the **Countries MCP** tool with a live connection
- [ ] The tool's details page lists six tools
- [ ] The agent converts country names to ISO codes on its own
- [ ] One prompt chained `get_borders`, a density tool and `search_cities`
- [ ] You saw how the agent handles a request beyond the script's limits

## Troubleshooting

| Symptom | Cause |
| --- | --- |
| **Countries MCP** is not in the **Add a tool** list | You are not in your own environment, or the connector is not published there yet; switch environment or ask your trainer |
| The agent answers but no tool appears in the activity map | The instructions were not saved, or the connection is missing; connect and select **Retry** |
| `Tool execution failed: Provide a two-letter ISO country code.` | The agent passed a name or a three-letter code; check that the instructions line about ISO codes is there |
| `Tool execution failed: Countries API returned HTTP status` followed by a status code | countries.dev refused the request, for example a `get_borders` call with a name it does not know; use the plain English name, for example `Czechia` |
| `Unknown tool` | The agent called a tool name that is not in the script's list of six |

## Connector code or hosted server

| | Hosted MCP server (lab 01) | MCP in connector code (this lab) |
| --- | --- | --- |
| Where it runs | A web app you deploy and pay for | Inside the custom connector in Power Platform |
| Language | Any MCP SDK, here the MCP C# SDK | One C# script class `Script : ScriptBase` on .NET Standard 2.0, with Newtonsoft.Json |
| Limits | Whatever the host allows | Two minutes per call and one script file of at most 1 MB |
| Who can call it | Any MCP host: Copilot Studio, Claude, VS Code | Power Platform clients such as Copilot Studio |
| Best for | Tools with state, databases and reuse across AI clients | Thin wrappers around public or REST APIs with no hosting at all |

## Reference

- [Write code in a custom connector](https://learn.microsoft.com/connectors/custom-connectors/write-code)
- [Connect your agent to an existing Model Context Protocol (MCP) server](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-existing-server-to-agent)
- [countries.dev API documentation](https://countries.dev/docs)
- [Model Context Protocol specification](https://modelcontextprotocol.io/)
