# GitHub MCP sample project: requirements

## Every participant

- A GitHub account (the free plan is enough).
- Write access to the sample repository: accept the collaborator invitation, or be a member of the organization that owns it. In a public repository anyone can read and open issues, but changing labels, milestones, assignees and sub-issues needs write access.
- Write access to the project board: in the project, **Settings > Manage access**, add the participants with the **Write** role. Board access is separate from repository access.
- The agent's GitHub MCP tool connected with the participant's own GitHub account. Each participant signs in once in the Copilot Studio test panel and once more in Microsoft 365 Copilot.

## The tenant

- The data policy of the Power Platform environment allows the GitHub MCP connection.
- Participants and the environment reach `github.com` and `api.githubcopilot.com` over HTTPS.

## Issues and board tools

- The GitHub MCP server offers the issue tools by default (`list_issues`, `search_issues`, `issue_read`, `issue_write`, `sub_issue_write`, `add_issue_comment`).
- The project board tools (`projects_list`, `projects_get`, `projects_write`) are only available when the `projects` toolset is turned on: header `X-MCP-Toolsets: issues,projects`, or the URL `https://api.githubcopilot.com/mcp/x/projects`. The sign-in then needs the `project` scope.

## Running the setup script

- GitHub CLI (`gh`), signed in with `gh auth login`, then `gh auth refresh -s project` for the board.
- `jq`.
- bash: Git Bash or WSL on Windows, the terminal on macOS or Linux.
- Admin access to the repository (to invite collaborators) and permission to create projects for the owner.
- Set `owner` and `repo.name` in `project-seed.json`, add the participants' GitHub user names under `collaborators`, for example `{ "username": "jdoe", "permission": "push" }`, then run:

```bash
bash setup-project.sh project-seed.json
```

The script creates the repository if it does not exist, then labels, milestones, issues, sub-issues, the project board with its fields, and puts every issue on the board with its status, priority, estimate and target date. Running it again creates only what is missing.

## Ready-made repository

https://github.com/alexander-kastil/class-dreso already contains the sample issues (#1 to #14), sub-issues, labels and milestones from `project-seed.json`.
