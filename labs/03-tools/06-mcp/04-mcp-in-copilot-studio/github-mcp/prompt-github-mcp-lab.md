# Prompt: alternative MCP lab with the GitHub MCP server

Use the create-class skills to create an alternative lab for the MCP topic of module `04-cs-tools`, in `labs/04-cs-tools/07-mcp/`. Read the skills first and follow their conventions for structure, naming, language versions and images.

## Context

- The existing lab `labs/04-cs-tools/07-mcp/01-own-mcp-server/lab-01-give-an-agent-mcp-tools.md` (and `-de.md`) registers the class HR MCP server, which needs no authentication. Keep its structure and tone: intro that states the lesson, **Estimated time**, **What you will learn**, **The moving parts** (mermaid), a tools table, **Prerequisites**, exercises with numbered steps and copyable `text` blocks, **Checkpoint**, **Troubleshooting**, **Reference**.
- The new lab is the alternative for tenants that do not want the custom HR server: participants build a Copilot Studio agent named **GitHub Project Buddy** that uses the remote GitHub MCP server (`https://api.githubcopilot.com/mcp/`). Each participant signs in with their own GitHub account, so the lab also teaches per-user OAuth connections, which lab 01 skips.
- Sample data and setup are in `labs/04-cs-tools/07-mcp/04-mcp-in-copilot-studio/github-mcp/`:
  - `project-seed.json`: a room booking app with 3 epics and their sub-issues, a bug, a docs task and a CI task; labels `epic`, `feature`, `bug`, `documentation`, `devops`, `frontend`, `backend`; milestones Sprint 1 to 3; a project board **Room Booking App** with the fields Status, Priority (P0 to P2), Estimate and Target date.
  - `setup-project.sh`: gh CLI + jq script that creates all of it; safe to run again.
  - `requirements.md`: what participants, the tenant and the person running the script need.
- The repository https://github.com/alexander-kastil/class-dreso is already seeded with issues #1 to #14. Use it as the default repository in the lab and explain in one sentence how to point the lab at another repository seeded with the script.

## Files to create or change

1. `labs/04-cs-tools/07-mcp/04-mcp-in-copilot-studio/lab-01-manage-a-software-project-with-the-github-mcp-server.md`
2. The German version with the `-de.md` suffix. German texts use the generic masculine, no gender-inclusive forms.
3. A row for the new lab in the table of `labs/04-cs-tools/readme.md`, with the total minutes updated.
4. One SVG diagram in `labs/04-cs-tools/07-mcp/04-mcp-in-copilot-studio/_images/` in the style of the existing ones, showing the agent, the per-user GitHub connection, the GitHub MCP server and the repository with issues and the board.

## Lab outline

- **Intro:** lab 01 used a server the class hosts without authentication. This lab uses a vendor MCP server where every call runs as the signed-in user, so permissions come from GitHub, not from the agent. The server also decides which tools exist through toolsets.
- **Prerequisites:** GitHub account, write access to the repository and the board, own Power Platform environment, data policy that allows the connection (link `github-mcp/requirements.md`).
- **Exercise 1, create the agent:** name `GitHub Project Buddy`, description and instructions. The instructions say: work on `alexander-kastil/copilot-at-work`, always name issue numbers, confirm with the user before creating, changing or closing anything.
- **Exercise 2, add the GitHub MCP server as a tool and connect:** register the server, create the connection with the participant's GitHub account, open the tool's details and compare the listed tools with lab 01.
- **Exercise 3, read:** prompts such as listing open issues in Sprint 1, showing the sub-issues of epic #4 with their state, finding open bugs, summarising what is still open for the epic "Find and book a room".
- **Exercise 4, write:** create a feature issue under epic #4 with labels and milestone, add a comment to #5, close #13 as completed. Participants put their own name in every title they create because everyone works in the same repository, like the shared database note in lab 01.
- **Exercise 5, optional, the board:** only when the `projects` toolset is on. Move an item to In Progress, set an estimate, list everything with Priority P0.
- **Exercise 6, Microsoft 365 Copilot:** publish, open the agent there and connect again, as in lab 01.
- **Checkpoint**, **Troubleshooting** (sign-in fails, board tools missing because the projects toolset is off, 403 because the participant has no write access, the agent writes without asking because the instructions are missing the confirmation rule), **Reference** (GitHub MCP server repository, Copilot Studio MCP docs).
- **Reset after the class:** re-running `setup-project.sh` recreates missing sample issues but does not delete participants' issues.

## Rules

- Verify every Copilot Studio step and field name against the current Microsoft Learn page on adding an MCP server to an agent, and every tool name against the GitHub MCP server README. Do not invent UI labels. Where a step needs a screenshot or a click path you cannot verify, leave a clearly marked TODO.
- Estimated time: about 45 minutes.
- No em dashes.
- Do not change lab 01.
