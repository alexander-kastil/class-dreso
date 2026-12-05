# Manage a Software Project with the GitHub MCP Server

**Requirements & Setup:** [Billing plan](../../../../setup/03-billing-plan-power-platform.md) · [Permissions](../../../../setup/permissions.md)

[Lab 01](../01-own-mcp-server/lab-01-give-an-agent-mcp-tools.md) used a server the class hosts, with no authentication, so every participant called the same tools with the same rights. This lab is the alternative for tenants that do not want the custom HR server. You build an agent named GitHub Project Buddy on the remote GitHub MCP server, the vendor server GitHub runs for everyone.

The lesson is who the agent acts as. Every call runs as the GitHub user who signed in, so permissions come from GitHub and not from the agent: if you have no write access to the repository, the agent has none either. The server also decides which tools exist, through toolsets that GitHub switches on or off.

You work on a sample room booking app tracked in a GitHub repository: three epics with sub-issues, a bug, a docs task and a CI task. At the end the agent reads, creates, comments on and closes issues.

![The Copilot Studio agent GitHub Project Buddy calls the GitHub MCP server through a connection that is signed in with your own GitHub account; the server then reads and writes the issues of the repository as that user.](_images/github-mcp-per-user-connection.svg)

**Estimated time:** about 45 minutes

## What you will learn

- How a vendor MCP server differs from the class HR server: OAuth sign-in per user and tools that depend on toolsets
- How to register the GitHub MCP server as a tool in Copilot Studio and connect it with your own GitHub account
- How to make an agent ask for confirmation before it changes anything
- How to read and change issues with natural-language prompts

## The moving parts

```mermaid
flowchart LR
    A["Copilot Studio<br/>GitHub Project Buddy"] --> B["MCP tool<br/>registration"]
    B --> C["Your connection<br/>signed in to GitHub"]
    C --> D["GitHub MCP Server<br/>api.githubcopilot.com/mcp"]
    D --> E["Repository<br/>alexander-kastil/copilot-at-work<br/>(issues)"]
```

The registration is defined once in your environment. The connection holds your GitHub sign-in, so the server sees your user, not a shared service account. A second participant with a different GitHub account gets a different connection and different permissions on the same repository.

## The sample project

The repository [alexander-kastil/copilot-at-work](https://github.com/alexander-kastil/class-dreso) is already seeded with issues #1 to #14 from [project-seed.json](github-mcp/project-seed.json).

| Issue | Title | Notes |
| --- | --- | --- |
| #1 | Epic: Sign-in and user profile | Sprint 1; sub-issues #2 and #3 |
| #4 | Epic: Find and book a room | Sprint 2; sub-issues #5, #6, #7 and #8 |
| #9 | Epic: Notifications and calendar | Sprint 3; sub-issues #10 and #11 |
| #12 | Bug: Room search ignores the user's time zone | labels `bug`, `backend`; Sprint 1 |
| #13 | Write README with local setup steps | label `documentation`; Sprint 1 |
| #14 | Set up CI build and tests with GitHub Actions | label `devops`; Sprint 1 |

The labels are `epic`, `feature`, `bug`, `documentation`, `devops`, `frontend` and `backend`. The milestones are Sprint 1, Sprint 2 and Sprint 3.

To use another repository instead, run `setup-project.sh` from the [github-mcp](github-mcp/requirements.md) folder against it and replace `alexander-kastil/copilot-at-work` in the agent instructions of Exercise 1; the issue numbers match when the repository is empty before the script runs.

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

## Prerequisites

- A GitHub account with write access to the repository. The full list of what participants, the tenant and the person running the script need is in [requirements.md](github-mcp/requirements.md).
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
An assistant that reads and manages the issues of a GitHub
repository through the GitHub MCP server
```

- **Instructions:**

```text
You are a project assistant for a software team. You work on the GitHub repository
alexander-kastil/copilot-at-work, a room booking app.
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

### Step 2: Connect with your GitHub account

**Connection** shows **Not connected**. Select **Create new connection**; the dialog **Connect to GitHub** opens with an optional **Display name**. Select **Create**: a GitHub sign-in window opens. Sign in with your own GitHub account and authorize the access.

Back in the **Add tool** dialog, the **Add** button in the footer is grey until the connection is connected. Select **Add**: the tool appears in your **Tools** list as "Github MCP Server".

This is the step the lab is about: the connection carries your GitHub identity, so what the agent may do from now on is exactly what your account may do.

### Step 3: Compare the tools with lab 01

Select the new tool in the **Tools** list to open its details page. The **Tools** section lists the tools the server offers, with names and descriptions.

Compare it with lab 01. The HR server listed six tools, all written for one purpose. The GitHub server lists many tools across repositories, issues, pull requests and users, and you can switch off the ones you do not want: turn off **Allow all** to get a toggle per tool, select **Save**, and select **Publish**.

Look for the tools of the table above. The details page lists 50 tools, all switched on under **Allow all**. `list_issues`, `issue_read`, `issue_write`, `sub_issue_write` and `add_issue_comment` are in the list. If the list is empty or incomplete, reload the page.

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

## Exercise 5: Publish to Microsoft 365 Copilot

Select **Channels** (in the overflow menu **+7**), then the **Microsoft 365 and Microsoft Teams** card. **Make agent available in Microsoft 365 Copilot** is already ticked; if it is not, tick it.

Select **Add channel**: the message "The channel was added" appears. **Save** stays grey when nothing changed. Select **Publish** again.

Then select **See agent in Microsoft 365**. A short "Trying to sign you in" page needs no input and opens the agent page "GitHub Project Buddy" in Microsoft 365 Copilot. Select **Add**: the chat with the agent opens, with the box "Message Copilot".

> **Note:** Right after publishing, the link may land on the Microsoft 365 Copilot home page instead of the agent. Wait a few minutes and select **See agent in Microsoft 365** again.

Send this prompt:

```text
List the open issues of the milestone Sprint 1.
```

You are asked to connect again. That is expected: a connection belongs to one context, and Microsoft 365 Copilot is a different one from the maker portal. This time you can reuse the connection you created in Exercise 2, so no new GitHub sign-in is needed.

1. The agent replies "Let's get you connected first" with the buttons **Open connection manager**, **Retry** and **Cancel**. Select **Open connection manager**; the page **Manage your connections** opens in a new tab.
1. The row GitHub shows "Used By 1 tool" and the status **Not Connected**. Select **Connect**.
1. The dialog **Create or pick a connection** already lists your GitHubMCP connection from Exercise 2. Select **Submit**.
1. The row now shows **Connected**. Select **Submit** at the bottom of the page.
1. Go back to the chat and select **Retry** on the agent's reply. The chat may show two identical connect cards, one per attempt.

![The dialog Create or pick a connection in the connection manager lists the connection GitHubMCP from Exercise 2 with a green check, and offers the buttons Submit and Cancel.](_images/m365-copilot-github-connection.png)

Expected: the agent lists #1, #2, #3, #5, #12, #13 and #14, each as a link to the issue, the same issues as in Exercise 3.

---

## Checkpoint

- [ ] The `GitHub MCP Server` tool is registered in the agent with a connection that uses your own GitHub account
- [ ] The agent lists the open issues of Sprint 1 and the sub-issues of epic #4
- [ ] The agent asks for confirmation before it creates an issue, comments and closes #13
- [ ] Your feature issue exists under epic #4 with its labels and milestone
- [ ] The agent answers in Microsoft 365 Copilot after connecting there

## Troubleshooting

| Symptom | Cause |
| --- | --- |
| The GitHub sign-in window does not open or ends in an error | The browser blocks the popup; allow popups for Copilot Studio and select **Create** again |
| A write returns 403 or "Resource not accessible" | Your GitHub account has no write access to the repository; ask the owner to add you as a collaborator |
| The agent creates or closes an issue without asking | The instructions lack the confirmation rule; add it in Exercise 1 and publish again |
| See agent in Microsoft 365 opens the Copilot home page, not the agent | The agent is not yet available there; wait a few minutes after publishing and select the link again |
| In Microsoft 365 Copilot the agent finds the open issues but cannot say which belong to a milestone | Ask the way of Exercise 3, for example "List the open issues of the milestone Sprint 1." |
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
