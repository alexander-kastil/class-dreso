# AI Teammates, Autopilot & Agent Accounts

Cowork completes the work you hand it, and a Copilot Studio agent answers when someone asks. A teammate agent goes one step further: it holds its own identity in the tenant, remembers what the team tells it, and keeps a business process moving without waiting for a prompt. This module covers the two ways Microsoft 365 delivers that model today: Autopilot, the persistent personal agent announced on September 25, 2026, and agent accounts, which give a Copilot Studio agent its own Entra ID, mailbox, and Teams presence.

![An assistant such as Chat or Cowork acts as you, keeps memory personal to you, works in your chat or task pane, and starts when you send a prompt. A teammate such as Autopilot or an agent with an account acts as itself, keeps memory shared with the team, reaches people in Teams, Outlook, and documents, and starts from a goal, a schedule, or an incoming signal.](_images/01-01-assistant-teammate.svg)

Both are Frontier previews. Autopilot is available to select eligible Frontier customers in the United States, optimized for English, and rolls out to new Frontier tenants over time; agent accounts need a Frontier-enrolled tenant, an early release environment, and dedicated per-agent licenses. Treat the module as a forward look you can run in a prepared tenant, and plan the prerequisites in [Shared Memory, Licensing & Teammate Governance](05-memory-governance/readme.md) before the class starts.

## How the Two Paths Relate

![A business process that needs an owner leads to the question who builds the teammate: a user describing name, role, and goal leads to Autopilot, a maker configuring instructions, tools, and triggers leads to a Copilot Studio agent with an agent account, and both end in their own identity, memory, Teams and Outlook presence, governed in Agent 365 and Entra.](_images/01-03-two-paths.svg)

Autopilot is the ready-made teammate a user sets up in Copilot, and an agent account is the build path for a maker who needs control over instructions, tools, and triggers. Both end in the same place: an identity that admins govern like any other member of the organization.

## Topics

| Topic | What you learn |
|-------|----------------|
| [Meet Autopilot](01-meet-autopilot/readme.md) | What makes Autopilot a teammate, the four ways to work with Copilot, where you meet it, and what the tenant needs before anyone creates one |
| [Autopilot at Work](02-autopilot-at-work/readme.md) | The brief, routines, Activity, approvals, skills, plugins and browser use, and work with coworkers |
| [Agent Accounts: Give a Copilot Studio Agent Its Own Identity](03-agent-accounts/readme.md) | The maker flow from Agent account to Publish, what the account provisions, tool authentication, and the preview limitations |
| [Proactive Teammates: Triggers, Email & Teams Mentions](04-proactive-teammates/readme.md) | Email and schedule triggers on the Microsoft Copilot harness, @mentions in Teams, Outlook, and Office comments, and the Cadence execution-review agent |
| [Shared Memory, Licensing & Teammate Governance](05-memory-governance/readme.md) | How shared memory works and what it never keeps, the Frontier for AI Teammates license pool, admin activation, and Agent 365 controls |

## Links & Resources

- [Introducing the new Copilot with Home, Code and Autopilot](https://blogs.microsoft.com/blog/2026/09/25/introducing-the-new-copilot-with-home-code-and-autopilot/)
- [Give your agent an account (Frontier)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/authoring-agent-account)
- [FAQ for agent accounts (Frontier)](https://learn.microsoft.com/microsoft-copilot-studio/faq-agent-accounts)
- [Autopilot (Frontier) overview](https://learn.microsoft.com/copilot/autopilot/overview)
- [Configure Autopilot for your organization](https://learn.microsoft.com/copilot/autopilot/admin-configure)
- [Overview of Microsoft Agent 365](https://learn.microsoft.com/microsoft-agent-365/overview)
- [Preview Microsoft Agent 365 features through the Frontier program](https://learn.microsoft.com/microsoft-agent-365/frontier)
