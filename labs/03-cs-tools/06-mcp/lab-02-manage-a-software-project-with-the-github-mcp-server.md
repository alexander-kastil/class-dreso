# Manage a Software Project with the GitHub MCP Server

[Lab 01](lab-01-give-an-agent-mcp-tools.md) used a server the class hosts, with no authentication, so every participant called the same tools with the same rights. This lab is the alternative for tenants that do not want the custom HR server. You build an agent named GitHub Project Buddy on the remote GitHub MCP server, the vendor server GitHub runs for everyone.

The lesson is who the agent acts as. Every call runs as the GitHub user who signed in, so permissions come from GitHub and not from the agent: if you have no write access to the repository, the agent has none either. The server also decides which tools exist, through toolsets such as `issues` and `projects` that GitHub switches on or off.

You work on a sample room booking app tracked in a GitHub repository: three epics with sub-issues, a bug, a docs task and a CI task. At the end the agent reads, creates, comments on and closes issues, and optionally moves items on the project board.

![The Copilot Studio agent GitHub Project Buddy calls the GitHub MCP server through a connection that is signed in with your own GitHub account; the server then reads and writes the issues and the Room Booking App board of the repository as that user.](_images/github-mcp-per-user-connection.svg)

**Estimated time:** about 45 minutes

## What you will learn

- How a vendor MCP server differs from the class HR server: OAuth sign-in per user and tools that depend on toolsets
- How to register the GitHub MCP server as a tool in Copilot Studio and connect it with your own GitHub account
- How to make an agent ask for confirmation before it changes anything
- How to read and change issues, and optionally the project board, with natural-language prompts

## The moving parts

```mermaid
flowchart LR
    A["Copilot Studio<br/>GitHub Project Buddy"] --> B["MCP tool<br/>registration"]
    B --> C["Your connection<br/>signed in to GitHub"]
    C --> D["GitHub MCP Server<br/>api.githubcopilot.com/mcp"]
    D --> E["Repository<br/>alexander-kastil/class-dreso<br/>(issues)"]
    D --> F["Project board<br/>Room Booking App"]
```

The registration is defined once in your environment. The connection holds your GitHub sign-in, so the server sees your user, not a shared service account. A second participant with a different GitHub account gets a different connection and different permissions on the same repository.

## The sample project

The repository [alexander-kastil/class-dreso](https://github.com/alexander-kastil/class-dreso) is already seeded with issues #1 to #14 from [project-seed.json](github-mcp/project-seed.json).

| Issue | Title | Notes |
| --- | --- | --- |
| #1 | Epic: Sign-in and user profile | Sprint 1; sub-issues #2 and #3 |
| #4 | Epic: Find and book a room | Sprint 2; sub-issues #5, #6, #7 and #8 |
| #9 | Epic: Notifications and calendar | Sprint 3; sub-issues #10 and #11 |
| #12 | Bug: Room search ignores the user's time zone | labels `bug`, `backend`; Sprint 1 |
| #13 | Write README with local setup steps | label `documentation`; Sprint 1 |
| #14 | Set up CI build and tests with GitHub Actions | label `devops`; Sprint 1 |

The labels are `epic`, `feature`, `bug`, `documentation`, `devops`, `frontend` and `backend`. The milestones are Sprint 1, Sprint 2 and Sprint 3. The project board is named Room Booking App and has the fields Status, Priority (P0 to P2), Estimate and Target date.

To use another repository instead, run `setup-project.sh` from the [github-mcp](github-mcp/requirements.md) folder against it and replace `alexander-kastil/class-dreso` in the agent instructions of Exercise 1; the issue numbers match when the repository is empty before the script runs.

## The tools on offer

The GitHub MCP server offers far more tools than the six of lab 01. This lab uses these:

| Tool | Toolset | What it does |
| --- | --- | --- |
| `list_issues` | `issues` | Lists issues of a repository, filtered by state, labels and more |
| `search_issues` | `issues` | Searches issues with a query |
| `issue_read` | `issues` | Reads one issue; its `method` also returns comments, sub-issues, the parent issue and labels |
| `issue_write` | `issues` | Creates or updates an issue, including state, labels, milestone and parent |
| `sub_issue_write` | `issues` | Adds, removes or reorders sub-issues |
| `add_issue_comment` | `issues` | Adds a comment to an issue |
| `projects_list` | `projects` | Lists projects, fields and items of a project board |
| `projects_get` | `projects` | Reads one project, field or item |
| `projects_write` | `projects` | Adds items to a board and updates their field values |

## Prerequisites

- A GitHub account with write access to the repository and the Room Booking App board. The full list of what participants, the tenant and the person running the script need is in [requirements.md](github-mcp/requirements.md).
- A Microsoft 365 tenant and your own Power Platform environment with Copilot Studio: select the environment name at the bottom of the left navigation (**Switch environment**) and check that **Current environment** shows the environment named after your account. Work through the whole lab in it, never in the shared Default environment.
- A data policy that allows the connection: Copilot Studio reaches MCP servers through Power Platform connectors, so a data policy that blocks the connector also blocks the server and its tools.
- Generative orchestration turned on for the agent, because Copilot Studio uses MCP tools only with it.

> **Warning:** Everyone in the class works in the same repository. Put your own name in the title of every issue you create, and expect to find issues from other participants.

---

## Exercise 1: Create the agent

### Step 1: Create it

Open [Copilot Studio](https://copilotstudio.microsoft.com) and switch to your own environment. On the home page, under **Explore what else is possible with agents**, select **Agent** with the **Standard** badge. The **Name your agent** dialog asks only for the name; enter it and confirm.

- **Name:**

```text
GitHub Project Buddy
```

> **Note:** After you confirm the name, the agent shows "Setting up..." for about 40 seconds before **Edit** works. If a "Can't check the license" banner appears first, select **Try again**.

Then, on the **Overview** page, select **Edit** in **Details** and **Instructions**, fill in the values below, and select **Save** for each:

- **Description:**

```text
An assistant that reads and manages the issues and the project board of a GitHub
repository through the GitHub MCP server
```

- **Instructions:**

```text
You are a project assistant for a software team. You work on the GitHub repository
alexander-kastil/class-dreso, a room booking app.
Always name the issue numbers, for example #5, whenever you mention an issue, and keep the answers short.
Before you create, change or close anything, tell the user exactly what you are about to do and wait for
a clear yes. Never change an issue that the user did not ask about.
When you list issues, show the number, the title, the state and the labels.
```

Select **Publish**.

The confirmation rule belongs in the instructions because the server does not ask: GitHub executes whatever the signed-in user is allowed to do. Notice that the instructions name no tools; orchestration matches your request against the tool descriptions the server publishes.

Generative orchestration is already on for a new agent. To check it, open **Settings > Generative AI > Orchestration**: the question "Use generative AI orchestration for your agent's responses?" has **Yes - Responses will be dynamic, using available tools and knowledge as appropriate** preselected.

---

## Exercise 2: Add the GitHub MCP server as a tool and connect

### Step 1: Find the ready-made server

In your agent, open the overflow menu in the agent header (it shows as **+7**), select **Tools**, then **Add a tool**. Select the **Model Context Protocol** tab, type `GitHub` into the search box and press Enter.

Select **Github MCP Server** (publisher GitHub). It is a ready-made entry: you need no server URL, no client ID and no client secret, and the sign-in in the next step is the whole setup.

> **Note:** The **Add new MCP** tile of the same dialog opens the wizard **Add a Model Context Protocol server** for servers that are not in the list. It asks for Server name, Server description, Server URL and an Authentication of None, API key or OAuth 2.0. You use it only for the fallback in Exercise 5.

### Step 2: Connect with your GitHub account

**Connection** shows **Not connected**. Select **Create new connection**; the dialog **Connect to GitHub** opens with an optional **Display name**. Select **Create**: a GitHub sign-in window opens. Sign in with your own GitHub account and authorize the access.

Back in the **Add tool** dialog, the **Add** button in the footer is grey until the connection is connected. Select **Add**: the tool appears in your **Tools** list as "Github MCP Server".

This is the step the lab is about: the connection carries your GitHub identity, so what the agent may do from now on is exactly what your account may do.

> TODO: check that a second GitHub account gets its own connection, and add a screenshot of the GitHub authorization screen.

### Step 3: Compare the tools with lab 01

Select the new tool in the **Tools** list to open its details page. The **Tools** section lists the tools the server offers, with names and descriptions.

Compare it with lab 01. The HR server listed six tools, all written for one purpose. The GitHub server lists many tools across repositories, issues, pull requests and users, and you can switch off the ones you do not want: turn off **Allow all** to get a toggle per tool, select **Save**, and select **Publish**.

Look for the tools of the table above. The details page lists 50 tools, all switched on under **Allow all**. `list_issues`, `issue_read`, `issue_write`, `sub_issue_write` and `add_issue_comment` are in the list; `projects_list`, `projects_get` and `projects_write` are not, because the `projects` toolset is off. If the list is empty or incomplete, reload the page; Exercise 5 deals with the missing board tools.

> TODO: add a screenshot of the tools list. The captured one shows the profile picture of the signed-in user, so take a new one with a neutral profile.


---

## Exercise 3: Read the project

Select **Publish**, then use the test panel. The agent asks you to connect if the connection is not ready; select **Open connection manager**, connect there and select **Retry**.

> **Note:** The first answers take about 30 seconds each, because the agent first calls the tool and then writes the answer.

The first prompt reads with `list_issues`:

```text
List the open issues of the milestone Sprint 1.
```

Expected: the agent names the issues #1, #2, #3, #5, #12, #13 and #14 with their titles. If a classmate changed one of them, the list differs.

Now follow one epic down to its sub-issues:

```text
Show the sub-issues of epic #4 with their state.
```

Expected: #5 Room search by date, time and capacity, #6 Room list with filters, #7 Book a room and prevent double bookings and #8 Cancel or change a booking, each with its state. The agent uses `issue_read` for this.

```text
Which open issues are bugs?
```

Expected: #12, the time zone bug in the room search.

```text
Summarize what is still open for the epic "Find and book a room".
```

Expected: a short summary that names #4 and its four sub-issues and groups them by milestone Sprint 1 and Sprint 2.

---

## Exercise 4: Change issues, with confirmation

Every write in this exercise runs as you, so the agent needs your confirmation first. Replace `<your name>` in the prompts with your own name.

### Step 1: Create a feature issue under epic #4

```text
Create a feature issue titled "<your name>: Show room photos in the room list" with the labels
feature and frontend and the milestone Sprint 2, as a sub-issue of epic #4.
```

Expected: the agent first repeats what it is about to create and asks you to confirm. Answer `yes`. It then creates the issue with `issue_write` and returns its number and link; open it on GitHub and check the labels, the milestone and the parent.

> **Tip:** If the parent link is missing, ask the agent to "add the new issue as a sub-issue of #4"; that uses `sub_issue_write`.

### Step 2: Comment on an issue

```text
Add a comment to issue #5: "<your name>: Please also return the room's equipment in the search result."
```

Expected: the agent asks for confirmation, then posts the comment with `add_issue_comment`. The comment appears under #5 on GitHub with your GitHub user name as the author, not the agent's.

### Step 3: Close an issue

```text
Close issue #13 as completed.
```

Expected: the agent asks for confirmation, then closes #13 with `issue_write` and the state reason `completed`. The README task is now closed on GitHub.

> **Note:** #13 is closed once for the whole class. If a classmate closed it before you, the agent tells you that it is already closed; ask it to reopen the issue first, or use another issue your trainer names.

---

## Exercise 5 (optional): Work with the project board

The board tools are only available when the `projects` toolset is on. Ask the agent:

```text
Show the project board Room Booking App of alexander-kastil with all its items and fields.
```

With the ready-made server the agent cannot answer this. It replies that it could not retrieve the GitHub Projects board, because the `projects` toolset is off. Add a second tool that serves only that toolset.

1. Select **Add a tool**, then **Add new MCP**. The wizard **Add a Model Context Protocol server** opens.
1. Enter the server name `GitHub MCP Server Projects`, the server description `Reads and manages the project boards of GitHub repositories` and the server URL `https://api.githubcopilot.com/mcp/x/projects`.
1. As Authentication select **OAuth 2.0** and as Type **Dynamic discovery**. This type needs no client ID and no secret. Select **Create**.
1. In the **Add tool** dialog the **Connection** list says "No connections available", because the connection of Exercise 2 is not reused. Select **Create new connection** and sign in with your GitHub account again.

> TODO: this part is not run. Run the new sign-in, check that `projects_list`, `projects_get` and `projects_write` then appear on the details page, run the board prompts below and replace this note. The `X-MCP-Toolsets` header of the GitHub documentation cannot be set in the wizard, so the URL path is the way.

Then move one item, change a field and filter by priority:

```text
Move the item for issue #6 on the project board Room Booking App to In Progress.
```

Expected: the agent confirms, then updates the Status field with `projects_write`. On GitHub the item moves from Todo to In Progress.

```text
Add my issue "<your name>: Show room photos in the room list" to the project board Room Booking App and set its Estimate to 2.
```

Expected: the item appears on the board with Estimate 2.

```text
List all items on the board Room Booking App with Priority P0.
```

Expected: the items for #4, #7 and #12.

---

## Exercise 6: Publish to Microsoft 365 Copilot

Select **Channels** (in the overflow menu **+7**), then the **Microsoft 365 and Microsoft Teams** card. **Make agent available in Microsoft 365 Copilot** is already ticked; if it is not, tick it.

Select **Add channel**: the message "The channel was added" appears. **Save** stays grey when nothing changed. Select **Publish** again.

Then select **See agent in Microsoft 365**. A sign-in opens that needs no input and ends on the Microsoft 365 Copilot home page. Find your agent there; if it shows an **Add** button, select it.

Run a prompt such as:

```text
Which issues are open in milestone Sprint 2?
```

You are asked to connect again. That is expected: the connection you created in the maker portal belongs to that context, and Microsoft 365 Copilot is a different one.

1. The agent replies with a link **Open connection manager**. Select the link.
1. On **Manage your connections**, the GitHub MCP server shows **Not Connected**. Select **Connect**.
1. Sign in with your GitHub account when asked, then select **Submit**.
1. Go back to the chat and select **Retry** on the agent's reply.

Expected: the agent lists #4, #6, #7 and #8.

> TODO: not run. After the last step the agent did not show up under Agents or in a plugin search within a minute and a reload, so the chat could not be tested. Check the agent's availability in Microsoft 365 Copilot, run the prompt, correct the dialog names of the connection steps (they come from lab 01, where the server needs no sign-in) and add a screenshot of the GitHub authorization screen.


---

## Checkpoint

- [ ] The `GitHub MCP Server` tool is registered in the agent with a connection that uses your own GitHub account
- [ ] The agent lists the open issues of Sprint 1 and the sub-issues of epic #4
- [ ] The agent asks for confirmation before it creates an issue, comments and closes #13
- [ ] Your feature issue exists under epic #4 with its labels and milestone
- [ ] Optional: the agent moves an item on the board and lists everything with Priority P0
- [ ] The agent answers in Microsoft 365 Copilot after connecting there

## Troubleshooting

| Symptom | Cause |
| --- | --- |
| The GitHub sign-in window does not open or ends in an error | The browser blocks the popup; allow popups for Copilot Studio and select **Create** again |
| The agent says it has no tool for the project board | The `projects` toolset is off; add the `/x/projects` tool of Exercise 5 |
| A write returns 403 or "Resource not accessible" | Your GitHub account has no write access to the repository or the board; ask the owner to add you as a collaborator, and for the board in **Settings > Manage access** with the Write role |
| The agent creates or closes an issue without asking | The instructions lack the confirmation rule; add it in Exercise 1 and publish again |
| The agent never calls a tool | The agent was not published after adding the tool, generative orchestration is off, or the connection is missing |
| The issue list differs from this lab | Other participants work in the same repository; read the numbers from the agent's answer, not from this text |

## Reset after the class

Running `setup-project.sh` again recreates sample issues that are missing, and it reuses what exists. It does not delete the issues participants created, and it does not reopen #13. Close or delete the participants' issues and reopen #13 by hand.

## Reference

- [GitHub MCP server repository](https://github.com/github/github-mcp-server) (tools and toolsets)
- [Remote GitHub MCP server](https://github.com/github/github-mcp-server/blob/main/docs/remote-server.md) (URL, toolset header and URL paths)
- [Connect your agent to an existing MCP server](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-existing-server-to-agent)
- [Add tools and resources from an MCP server to your agent](https://learn.microsoft.com/microsoft-copilot-studio/mcp-add-components-to-agent)
- [Extend your agent with Model Context Protocol](https://learn.microsoft.com/microsoft-copilot-studio/agent-extend-action-mcp)
- [GitHub MCP sample project: requirements](github-mcp/requirements.md)
