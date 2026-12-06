# Agentic Building: Copilot Studio Plugins for Coding Agents

[Publishing, Environments & ALM](../03-publishing-environments-alm/readme.md) put agents under source control; this topic hands the authoring itself to a coding agent. Microsoft publishes two open-source plugins that let Claude Code, GitHub Copilot CLI and VS Code clone a Copilot Studio agent to `.mcs.yml` files, edit it, validate it, push it back and test it from the terminal. The class needs both: one for the Standard agents of modules 04, 06 and 09, one for the Microsoft Copilot harness agents of module 05.

Next to the plugins, Microsoft documents two more ways in: the Copilot Studio MCP server, which any MCP client can call, and the Copilot Studio CLI `msagent`, in preview. This topic is the base for Migrate Standard Agents to Microsoft Copilot Harness Agents: its terminal route and its MCP server option run on the tools taught here.

## What this topic covers

- The December 2026 toolset
- The two plugins and their marketplaces
- How `copilot-studio` is wired
- Local, draft and published
- `pac copilot` under `mcs-assistant`
- Migrating from the terminal
- The Copilot Studio MCP server
- The Copilot Studio CLI `msagent`
- Testing from the terminal
- Installing, switching and updating
- Sharp edges

## The December 2026 toolset

Six tools reach Copilot Studio from outside the portal. They overlap, and each has one job it does best.

| Tool | What it does | Status in December 2026 | Pick it when |
| --- | --- | --- | --- |
| `copilot-studio` plugin | Clones, authors, validates, pushes and tests Standard agents through four sub-agents | Version 1.0.11, experimental research project | You build or change a Standard agent from Claude Code, GitHub Copilot CLI or VS Code |
| `mcs-assistant` plugin | Creates, clones, pushes, publishes and migrates Microsoft Copilot harness agents through `pac copilot` | Version 1.0.2, work in progress | You build a Microsoft Copilot harness agent from a terminal or migrate a Standard one |
| Copilot Studio MCP server | Gives any MCP client tools to discover, create, test, evaluate, publish and monitor agents and workflows | Documented on Learn since October 2026 | Your coding agent is GitHub Copilot in VS Code or GitHub Copilot CLI, or you want one tool surface for agents and workflows |
| Copilot Studio extension for VS Code | Clones an agent, edits its YAML, previews and applies changes | Generally available, Standard agents only | You edit a Standard agent's files by hand or with any coding agent |
| Power Platform CLI, `pac copilot` | Scaffolds, clones, pulls, pushes, packs and publishes agents | Documented on Learn | You script a step, or a plugin calls it for you |
| Copilot Studio CLI, `msagent` | Keeps agent and workflow definitions as local files, deploys them to named environments and runs evaluations | Preview | You develop agents as code with any coding agent and deploy them to dev, test and prod |

## The two plugins

| | Standard agents | Microsoft Copilot harness agents |
| --- | --- | --- |
| Plugin | `copilot-studio@skills-for-copilot-studio` | `mcs-assistant@copilot-studio-plugin` |
| Repo | [microsoft/skills-for-copilot-studio](https://github.com/microsoft/skills-for-copilot-studio) | [microsoft/copilot-studio-plugin](https://github.com/microsoft/copilot-studio-plugin) |
| Agent type | Standard harness (classic orchestration) | Microsoft Copilot harness (agentic loop), plus migration from Standard |
| Reaches Copilot Studio through | The Copilot Studio extension for VS Code, generally available and limited to Standard agents | Power Platform CLI (`pac`) 2.9.3 or later |
| Status, checked 6 Dec 2026 | Version 1.0.11, marked as an experimental research project | Version 1.0.2, work in progress, support through GitHub Issues only; its README calls it the successor to `skills-for-copilot-studio` |
| Used in | [03-standard-agents](../../02-standard-agents/readme.md), [05-tools](../../03-tools/readme.md), [08-agents-in-depth](../../04-agents-in-depth/readme.md) | 04-copilot-harness, 05-agentic-migration |

Both plugins come from the Microsoft Copilot Studio CAT team and are MIT licensed. Each repo is its own marketplace, so you add two marketplaces and install one plugin from each. Both warn that the YAML schema can change without notice, so review generated YAML before you push it to an environment. Both READMEs still use the earlier name GitHub Copilot harness for what Learn now calls the Microsoft Copilot harness.

## How copilot-studio is wired

The plugin ships four sub-agents, 31 skills and 15 design patterns, each pattern marked proven, recommended or experimental. A `SessionStart` hook injects `hooks/system-prompt.md`, which turns the main model into a router: it delegates every request to a sub-agent and never calls a skill directly. Skills hold no logic of their own; they call bundled Node scripts that query the schema, look up connectors, drive the sync and run evaluations.

![Skills for Copilot Studio architecture: Claude Code, GitHub Copilot CLI and VS Code feed one SessionStart hook that routes to the Author, Manage, Test and Advisor sub-agents, which use authoring, ALM, testing and shared skills that run against the local workspace, bundled Node scripts, reference schemas and Copilot Studio.](_images/skills-for-copilot-studio-architecture.svg)

| Sub-agent | Does |
| --- | --- |
| `copilot-studio:Copilot Studio Manage` | Clone, pull, push, publish, list environments and agents |
| `copilot-studio:Copilot Studio Author` | Create and edit topics, nodes, actions, knowledge, child agents, variables, triggers and Adaptive Cards |
| `copilot-studio:Copilot Studio Test` | Evaluations against the draft; point tests and Copilot Studio Kit batch suites against the published agent |
| `copilot-studio:Copilot Studio Advisor` | Design guidance from the pattern library, agent review and troubleshooting; it advises and hands building to the Author |

In Claude Code you reach these sub-agents through the router. You ask in plain language, such as "Clone my Copilot Studio agent Grey Logistics IT Help Desk", and the router picks the sub-agent, or you name one with `@`. The plugin's only slash command is `/copilot-studio:create-eval`; every other skill is called by the model. The README still shows commands such as `/copilot-studio:copilot-studio-manage clone`, which Claude Code doesn't offer.

The skills group into 11 authoring, 2 ALM, 10 testing and 7 shared skills, plus `create-eval`, which writes eval scenarios for the plugin itself. Two testing skills, `chat-with-agent` and `directline-chat`, are deprecated; use `detect-mode` with `chat-directline` or `chat-sdk`. The repo's `evals` folder tests the plugin's own routing, for example that "create a topic for password reset" in an empty folder answers with "clone" and writes no YAML.

## Local, draft and published

Your agent lives in a Power Platform environment. The plugin works on a local copy, and nothing is live until you publish.

| State | Who can see it |
| --- | --- |
| Local | You and the coding agent |
| Pushed (draft) | The Copilot Studio authoring canvas, the Test tab and evaluations |
| Published | End users, Teams, Direct Line and other channels |

- **Clone first.** The `copilot-studio` plugin can't create an agent. Create one in the portal (an empty one is enough), then clone it; in an empty folder the Author refuses and tells you to clone.
- **Pull before you push.** Pushing over stale files fails with `ConcurrencyVersionMismatch`, so the order is pull, change, push.
- **Iterate against the draft.** Edit, push, run an evaluation, read the failures, fix, and publish only when the round is done.
- **No app registration for sync.** Clone, pull and push sign in through the browser with the VS Code client and keep the token for about 90 days. Evaluations and SDK chat need an app registration; the `test-auth` skill lists its settings.

Clone, pull and push run through `LanguageServerHost`, a binary inside the Copilot Studio extension for VS Code. The extension must be installed, but VS Code doesn't have to be running. Because the extension covers Standard agents only, `mcs-assistant` goes through `pac copilot`.

## pac copilot: the CLI under mcs-assistant

The Power Platform CLI's `copilot` command group is documented on Learn, and `mcs-assistant` runs every sync step through it. Knowing the verbs lets you read what the plugin does and repeat a step by hand when a session stops halfway.

| Verb | What it does |
| --- | --- |
| `pac copilot init` | Scaffolds a local agent project; with `--environment` it also packs, imports and connects it, and `--authoring-mode cli-copilot` scaffolds an agent authored from the CLI, the mode `mcs-assistant` passes for every Microsoft Copilot harness agent; the default is `classic` |
| `pac copilot clone` | Copies an agent into an empty folder named after its display name; `--bot` takes the agent's ID or schema name |
| `pac copilot pull` | Brings the environment's changes into the local files; run it before every edit |
| `pac copilot push` | Sends local changes to the draft; it stops on a conflict and asks you to pull |
| `pac copilot pack` | Packs the project without signing in |
| `pac copilot publish` | Publishes the draft to the agent's channels |
| `pac copilot create`, `delete`, `list`, `status` | Create an agent from an extracted template file, delete an agent, list the agents of an environment, poll an agent's deployment status in the environment |

Sign in once with `pac auth create` and give the environment as its Dataverse URL or its bare GUID. The `Default-<guid>` form that the Power Platform admin center shows fails. An older PAC CLI installed with the MSI can shadow the .NET tool, so check the version in the first line `pac` prints.

## mcs-assistant: Microsoft Copilot harness agents

`mcs-assistant` covers the full lifecycle, including creating, publishing and deleting agents. Its skills are `create-agent`, `clone-agent`, `pull-agent`, `push-agent`, `publish-agent`, `delete-agent`, `add-knowledge` and `add-skill`, run by the sub-agents `copilot-studio-architect`, `copilot-studio-describer`, `copilot-studio-init` and `copilot-studio-manage`.

| Command | Does |
| --- | --- |
| `/mcs-assistant:migrate` | Migrates a Standard agent to a Microsoft Copilot harness agent, cloning it first when it isn't local; writes a resumable `MIGRATION-PLAN-<id>.md` next to the agent folder |
| `/mcs-assistant:chat` | Chats with a published Microsoft Copilot harness agent from the terminal to test it |

`chat` signs in with a public client app registration in Microsoft Entra ID: platform **Mobile and desktop applications**, redirect URI `http://localhost`, delegated permission **Power Platform API > CopilotStudio.Copilots.Invoke**. The agent must be published first, otherwise the chat stops with a 404.

### Migrating from the terminal

`/mcs-assistant:migrate` is the terminal route of Migrate Standard Agents to Microsoft Copilot Harness Agents. The plugin is not documented on Learn, so this table is what the command does today, checked against version 1.0.2 and the class runs.

| Step | What happens |
| --- | --- |
| 1. Check the tools | It needs PAC CLI 2.9.3 or later, compares its own version with GitHub and recommends disabling the `copilot-studio` plugin |
| 2. Get the source | It clones the Standard agent when it isn't local |
| 3. Create the target | `pac copilot init` runs at once and creates an empty agent named `<source name> (migrated)` in the same environment, before you approve anything; names stop at 30 characters |
| 4. Ask for a prefix | The publisher prefix has two to eight letters or digits, `catmgr` by default, and must not start with `mscrm` |
| 5. Describe and plan | The Describer reports on the source, and the plan you approve is saved as `MIGRATION-PLAN-<id>.md` beside the project |
| 6. Convert | A converter turns connector, MCP and workflow actions into tools; AI prompts and computer use stay for you to rebuild |
| 7. Build | The Architect writes the YAML; a skill goes into `behaviors/<name>/SKILL.md` with its `skill.mcs.yml` |
| 8. Push | After you confirm a pull, `push-agent` sends the draft; each connector tool needs a connection and its own connection reference, or the first push fails |

The new agent is never published by the command. Test it in **Preview**, compare it with the Standard agent's test set, and publish it yourself.

## The Copilot Studio MCP server

The Copilot Studio MCP server puts Copilot Studio behind the Model Context Protocol, so a coding agent without a Copilot Studio plugin can still build agents and workflows. It runs locally over stdio with `npx -y @microsoft/copilot-studio-mcp@latest`, signs in through the browser with your Microsoft work account and asks for an environment. Learn documents the setup for VS Code with GitHub Copilot and for GitHub Copilot CLI.

| Tool | What it does |
| --- | --- |
| `discover_resources` | Finds connector operations and their schemas, existing connections and attachable resources, and describes the actions of the other tools |
| `manage_agents` | Lists, creates, updates and publishes agents, shares published agents, previews saved drafts and runs evaluation suites |
| `manage_workflows` | Lists, creates, updates and publishes workflows, runs real tests and reads run diagnostics |
| `get_consumption` | Reports Copilot Credit use |
| `get_copilot_studio_skills` | Loads guidance skills: `agent-authoring`, `workflow-authoring`, `workflow-troubleshooting`, `testing-and-credits` |

Every create or update lands as a draft, and publishing is a separate step, so the approval controls of your MCP client stay the boundary for what reaches users. In a FedRAMP High environment the Microsoft Copilot harness agent is turned off at runtime. A talk at Ignite 2026 also named Claude Code and Codex as clients, and Learn has no setup page for them yet.

In VS Code, add the server from the MCP registry by searching for `@mcp copilot-studio`, or describe it in `.vscode/mcp.json`:

```json
{
  "servers": {
    "copilot-studio-mcp": {
      "command": "npx",
      "args": ["-y", "@microsoft/copilot-studio-mcp@latest"]
    }
  }
}
```

In GitHub Copilot CLI, add it with `/mcp add` in a session or from a terminal:

```bash
copilot mcp add copilot-studio-mcp -- npx -y @microsoft/copilot-studio-mcp@latest
```

Learn lists no migrate action for the server. Three Routes to a Migrated Agent says how to use it in a migration.

## The Copilot Studio CLI msagent

Learn files `msagent` under Copilot Managed Runtime and titles it the Copilot Studio CLI, in preview. It keeps agent and workflow definitions as local files that any coding agent can edit, and it covers the lifecycle the plugins split between them: sign in, select an environment, create or open an agent, edit it, set up connections, deploy a draft, evaluate, publish, and test live or in a playground. Deployments go to named environments such as dev, test and prod, and every run costs Copilot Credits.

```bash
dotnet tool install --global Microsoft.Agents.Hosting.Cli --prerelease
```

It needs the .NET 10 SDK on Windows or macOS. A Microsoft talk at Ignite 2026 positioned `msagent` as the developer route for building and evaluating agents from scratch; see [Deploy an agent with the CLI](https://learn.microsoft.com/microsoft-365/copilot-managed-runtime/developer/agents/cli/deploy) and [Agents as files: the VS Code extension and the Copilot Studio CLI](../03-publishing-environments-alm/readme.md#agents-as-files-the-vs-code-extension-and-the-copilot-studio-cli).

## Test from the terminal

A coding agent that edits an agent should also prove the edit. The loop is the one from [Agent Evaluation: Test Sets & Test Methods](../02-evaluations/readme.md), driven from the terminal: edit the files, push the draft, run the same test set, read the failures, fix, and publish only when a round passes. This section is also the base for the benchmark of Plan the Migration in Seven Steps, which runs one test set against the Standard agent and again against the new one.

| Tool | Harness | Agent state | What it runs | Results | Sign-in |
| --- | --- | --- | --- | --- | --- |
| `copilot-studio` plugin, `run-eval` | Standard | Draft, or published on request | An evaluation run of a test set already in the **Evaluation** tab | JSON in the terminal, and the run in the portal | An app registration of your own, set up once with `test-auth` |
| `pac copilot-studio run-maker-evaluation-test-set` (preview) | Standard | Draft or published | The same run through the Power Platform API; `get-maker-evaluation-test-run` reads it back | The terminal, in full with `--json`, and the run in the portal | Your PAC sign-in, no app registration of your own |
| `copilot-studio` plugin, `chat-directline` or `chat-sdk` | Standard | Published | A point test of one utterance; `detect-mode` picks Direct Line for no or manual authentication and the SDK for Microsoft authentication | The terminal | None for Direct Line, the `test-auth` app registration for the SDK |
| `copilot-studio` plugin, `run-tests-kit` | Standard | Published | A batch suite of the Copilot Agent Kit | Kit test result records in Dataverse | The Kit solution in the environment and an app registration with Dataverse permissions |
| `msagent agent eval` | Agents in an `msagent` project | Draft by default, `--published` on request | A test set created from a CSV, generated or reused, and an evaluation run on it | A JSON file, a transcript with `--transcript`, and the run in the portal | `msagent auth login` |
| `msagent test ask` | Any published public-cloud agent; with no project, name it with `--schema-name`, `--environment-id`, `--tenant` and `--deployment-name` | Published | A point test, with a conversation ID for follow-ups | The terminal, as text or JSON | `msagent auth login` |
| `/mcs-assistant:chat` | Microsoft Copilot harness | Published | A point test, with a conversation ID for follow-ups | JSON in the terminal: text, reasoning, steps, attachments | A public client app with **CopilotStudio.Copilots.Invoke** |
| Copilot Studio MCP server, `manage_agents` and `manage_workflows` | The agents and workflows the server manages | Saved drafts | Evaluation suites and runs, draft previews, real workflow tests | The MCP client | Your browser work-account sign-in |

For a Standard agent the plugin writes the test set as a CSV with `create-eval-set`, up to 100 questions, but it can't upload the file: you import it once under **Data source** in the **Evaluation** tab. From then on `run-eval` starts the run on the draft, polls it and returns the totals of passed, failed and errors, and for each failure the test method that failed, and `analyze-evals` reads an exported results CSV and proposes YAML fixes. Before the first run, `run-eval` asks whether the agent uses authenticated knowledge or tools and takes a connection ID; without one the run is anonymous, and the tools and knowledge behind a sign-in aren't used. The `test-auth` app registration is a public client in the agent's tenant with **Allow public client flows** on, the platform **Mobile and desktop applications**, the redirect URI `http://localhost` and delegated Power Platform API permissions with admin consent.

The same Standard run works through the PAC CLI with your own sign-in; without `--mcs-connection-id` it is anonymous too:

```bash
pac copilot-studio list-maker-evaluation-test-sets --bot-id <agent-id>
pac copilot-studio run-maker-evaluation-test-set --bot-id <agent-id> --test-set-id <test-set-id> --mcs-connection-id <connection-id>
pac copilot-studio get-maker-evaluation-test-run --bot-id <agent-id> --test-run-id <run-id> --json
```

For a Microsoft Copilot harness agent `mcs-assistant` has no evaluation command, only `chat` for point tests after publishing. Evaluate it in the **Evaluate** tab, which runs as the signed-in user and shows the credits of each run, or with `msagent agent eval` for an agent in an `msagent` project. Learn doesn't say whether `msagent agent eval` works on an agent cloned with `pac copilot clone` or built by `mcs-assistant`, so check it on one agent before you build a loop on it; `msagent test ask` needs no project.

A benchmark with expected answers needs two files, because a Standard single-response set and a Microsoft Copilot harness set have different headers; a Standard **Conversation (preview)** set shares the harness header, and its comparing test methods don't grade conversations:

| | Standard **Evaluation** tab | Microsoft Copilot harness **Evaluate** tab and `msagent agent eval` |
| --- | --- | --- |
| Header | `question`, `expectedResponse` as the plugin writes it (Learn shows `Question`, `Expected response`) | `conversationNumber`, `question`, `response` |
| Size | Up to 100 questions | Up to 20 conversations of up to 6 question and answer pairs |
| Length | 1,000 characters per question on Learn, 500 in the product's `EvaluationTemplate.csv`; stay under 500 | 1,000 characters per question and per expected response, 5 MB per file |

Write the benchmark set twice, or keep it to the shared subset: single-turn questions with expected answers, at most 20, each its own conversation on the harness side. Every evaluation run uses Copilot Credits, and a run can change data when the agent's tools write, so run the loop in a test environment.


## Prerequisites

- Claude Code, GitHub Copilot CLI or VS Code.
- Git, because Claude Code clones each marketplace with Git.
- Node.js 18 or later: `node --version`. The MCP server needs Node.js and `npx` and nothing else.
- For `copilot-studio`: VS Code with the Copilot Studio extension `ms-copilotstudio.vscode-copilotstudio`, which [setup-vscode-extensions.ps1](../../../setup/scripts/setup-vscode-extensions.ps1) installs.
- For `mcs-assistant`: the .NET SDK and the Power Platform CLI 2.9.3 or later.
- For `msagent`: the .NET 10 SDK on Windows or macOS.

Install or update the Power Platform CLI as a .NET tool, then check the version in the first line `pac` prints:

```powershell
dotnet tool install --global Microsoft.PowerApps.CLI.Tool
dotnet tool update --global Microsoft.PowerApps.CLI.Tool
pac
```

## Install

### Option A: open this repo in Claude Code

The repo's .claude/settings.json registers both marketplaces and enables both plugins:

```json
{
  "extraKnownMarketplaces": {
    "skills-for-copilot-studio": {
      "source": { "source": "github", "repo": "microsoft/skills-for-copilot-studio" },
      "autoUpdate": true
    },
    "copilot-studio-plugin": {
      "source": { "source": "github", "repo": "microsoft/copilot-studio-plugin" },
      "autoUpdate": true
    }
  },
  "enabledPlugins": {
    "copilot-studio@skills-for-copilot-studio": true,
    "mcs-assistant@copilot-studio-plugin": true
  }
}
```

1. Clone the repo and open its folder in Claude Code.
2. Accept the workspace trust dialog. Claude Code applies `extraKnownMarketplaces` only in a trusted folder.
3. Claude Code adds both marketplaces and installs both plugins at the start of the session.

If a headless session doesn't load the plugins from the project settings, install them for the project with `claude plugin install <plugin> --scope project`.

### Option B: add the marketplaces yourself

Use this in any other folder, or in GitHub Copilot CLI. Run it inside an interactive session:

```text
/plugin marketplace add microsoft/skills-for-copilot-studio
/plugin install copilot-studio@skills-for-copilot-studio
/plugin marketplace add microsoft/copilot-studio-plugin
/plugin install mcs-assistant@copilot-studio-plugin
```

The same from a terminal, installed for your user account:

```bash
claude plugin marketplace add microsoft/skills-for-copilot-studio
claude plugin install copilot-studio@skills-for-copilot-studio --scope user
claude plugin marketplace add microsoft/copilot-studio-plugin
claude plugin install mcs-assistant@copilot-studio-plugin --scope user
```

### Option C: VS Code with GitHub Copilot

Open the Extensions view, filter with `@agentPlugins`, search for **Skills for Copilot Studio** and select **Install**. The README of `copilot-studio-plugin` documents only the marketplace commands, so use Option B for it, or connect the Copilot Studio MCP server.

## One plugin per module

`/mcs-assistant:migrate` checks for the Standard plugin before it runs and recommends disabling it, because the two may conflict. Keep both installed and turn off the one the current module doesn't need in `.claude/settings.local.json`, which overrides the project settings and stays out of Git.

Modules 04, 06 and 09, Standard agents:

```json
{
  "enabledPlugins": {
    "mcs-assistant@copilot-studio-plugin": false
  }
}
```

Module 05 and the migration topic, Microsoft Copilot harness agents:

```json
{
  "enabledPlugins": {
    "copilot-studio@skills-for-copilot-studio": false
  }
}
```

Start a new Claude Code session after you change the file.

## Verify and update

1. Run `/plugin`: both marketplaces and both plugins are listed, with the one you turned off shown as disabled.
2. Type `/mcs-assistant:` and check that `migrate` and `chat` appear. Typing `@` lists the sub-agents, such as `copilot-studio:Copilot Studio Manage`.
3. Run `node --version` and `pac`: Node.js 18 or later, PAC CLI 2.9.3 or later.

| Tool | How to update |
| --- | --- |
| Claude Code | `autoUpdate` is on for both marketplaces in this repo; update by hand with `/plugin marketplace update skills-for-copilot-studio` and `/plugin marketplace update copilot-studio-plugin` |
| GitHub Copilot CLI | `/plugin update skills-for-copilot-studio`, or `copilot plugin update skills-for-copilot-studio` from a terminal |
| VS Code | Extension auto-update |
| Copilot Studio MCP server | `npx` fetches `@latest` at every start |

`/mcs-assistant:migrate` also compares its installed version with the latest on GitHub and offers to stop so you can update first.

## Sharp edges

- Both plugins are experimental, and the schema can change without notice. Validate after every change and treat generated YAML as a draft to review.
- Some YAML is invisible in the portal. A `triggerCondition` on a knowledge source is one example, and a later portal edit can remove it silently.
- A few schema entries are dead: `OnOutgoingMessage` exists but never fires.
- The Author doesn't build everything. Autonomous triggers and AI Prompt nodes stay in the portal.
- `/mcs-assistant:migrate` creates its target agent before you approve the plan, so a cancelled run leaves an empty `(migrated)` agent to delete.
- VS Code Copilot Chat support of the plugins is still in progress; the terminal CLIs and the MCP server are the mature paths today.

## Why it matters

Once an agent is a set of files, every change can be diffed, reviewed in a pull request and replayed, which is the source control story of [Publishing, Environments & ALM](../03-publishing-environments-alm/readme.md) applied to authoring. The portal stays the place to publish and to make complex visual edits. For the bulk of authoring, testing and review, a coding agent that knows the schema, follows proven patterns and validates its own output is the faster route.

## Hands-On Demo

| Demo | Description | Agent type |
|------|-------------|------------|
| [Build an agent from the terminal](01-agentic-building-terminal-demo.md) |  | Standard |

## Hands-On Lab

- [Build and Migrate an Agent from the Terminal](../../../labs/05-maintaining/05-agentic-building/lab-01-build-and-migrate-from-the-terminal.md)

## Links & Resources

- [Skills for Copilot Studio](https://github.com/microsoft/skills-for-copilot-studio)
- [Skills for Copilot Studio setup guide](https://github.com/microsoft/skills-for-copilot-studio/blob/main/SETUP_GUIDE.md)
- [Copilot Studio Authoring Plugin](https://github.com/microsoft/copilot-studio-plugin)
- [Copilot Studio MCP server](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/copilot-studio-mcp)
- [Use the Copilot Studio MCP server with VS Code and GitHub Copilot CLI](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/copilot-studio-mcp-vscode-copilot-cli)
- [Copilot Studio extension for Visual Studio Code](https://learn.microsoft.com/microsoft-copilot-studio/visual-studio-code-extension-overview)
- [pac copilot reference](https://learn.microsoft.com/power-platform/developer/cli/reference/copilot)
- [Skills for Copilot Studio: Inside Microsoft's Claude Code Plugin (Wario W. Wario, 30 May 2026)](https://www.wariowario.com/blog/skills-for-copilot-studio-plugin)
- [Install the Power Platform CLI](https://learn.microsoft.com/power-platform/developer/cli/introduction#install-microsoft-power-platform-cli)
- [Claude Code: plugins per repository](https://code.claude.com/docs/en/plugins/org#require-plugins-per-repository)
