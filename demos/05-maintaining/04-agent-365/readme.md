# Agent 365: Agent Registry & Governance

A tenant that builds agents in Copilot Studio, Agent Builder, SharePoint and Microsoft Foundry soon has more of them than anyone can list from memory. Microsoft Agent 365 is the control plane for that estate: one registry of every agent, an approval step before an agent reaches the organization, rules for owners and tools, and the security signals that say which agent needs attention. Admins work in the **Agents** pages of the Microsoft 365 admin center (admin.cloud.microsoft); makers meet Agent 365 the moment they submit an agent to the organization.

This topic reads those pages from both sides. It covers Copilot Studio agents of both harnesses, Standard (Learn: standard harness) and Microsoft Copilot harness, which arrive in the registry the same way.

## Registry and identity

Microsoft Entra Agent ID is the identity layer and Agent 365 is the registry on top of it. Every agent in the registry has an identity that Entra, Defender and Purview can recognize, so access reviews, conditional access, risk detection and audit apply to agents the way they apply to users. An agent extended with the Agent 365 SDK runs as an agent instance with its own Entra-backed identity.

In the registry, Copilot Studio agents show the platform **Copilot Studio**. Learn adds a type label for each:

| Label | Kind of agent |
| --- | --- |
| MCS DA | A declarative agent, defined by instructions, knowledge and tools |
| MCS CEA | A custom engine agent |
| MCS BP | A business process agent |

Learn does not label Standard and Copilot harness agents separately; both appear as Copilot Studio agents. The same agent can be listed twice, once as **Shared by creator** and once as **Published by your org**, because sharing with colleagues and publishing to the organization are separate steps.

## The Agents pages

| Page | What an admin does there |
| --- | --- |
| Overview | Reads the agent count and the cards for pending requests, agents without owners, agents at risk and agents with exceptions, and jumps to each list |
| All agents | Three tabs: **Registry** lists every agent with its status, platform, risks, active users, sessions and sharing, exports to Excel and adds an agent from a ZIP package; **Requests** approves or rejects submitted agents; **Local agents** lists agents that run on devices |
| Agent map | Shows agents and their relationships; the Single Agent Map is in preview |
| Shadow AI | A page of its own in the Agents navigation |
| Tools | **Registry** with the plugins, skills, MCP servers and connectors that agents use |
| Settings | Agent Management Rules, agent and plugin access, security templates, sharing, user access, feedback sharing, tags, and **Agent activity sync** to your own Application Insights resource |

Connected platforms, which bring agents from platforms outside Microsoft into the registry on a schedule or by hand, are documented with the same pages.

## From a maker's submission to the store

A maker who publishes an agent to the whole tenant creates a request. The request moves through **Pending review**, **Pending update** and **Pending activate**, and the admin reviews the agent's description, owner, data and tools before choosing **Publish to store** or **Reject submission**. Only then do users find the agent in the organization's store in Microsoft 365 Copilot and Teams.

For a maker this changes the definition of done. An agent whose description is vague, whose owner left, or whose tools reach data the reviewer cannot place comes back as Pending update; a clear description and a named owner are part of the build. Agents from third-party publishers are not approved in this flow.

## Acting on one agent

| Action | What it does |
| --- | --- |
| Install, uninstall | Deploys the agent to all users or to chosen groups, or removes it |
| Block, unblock | Stops the agent for everyone; a SharePoint or Foundry agent is blocked in Copilot Chat only |
| Delete | Soft delete for 30 days, then restore or delete permanently |
| Start, stop | Foundry agents only, with the Azure AI Owner role |
| Assign new owner | Ownerless agents and active shared Agent Builder or Copilot Studio agents |

Management rules in **Settings** apply the same actions in bulk: install agents for a group, reassign ownerless agents, block ownerless agents nobody uses, apply a security template, and reject requests that waited too long. A security template bundles protections an agent gets in one step; the default template turns on Entra ID Protection, SharePoint sharing and access controls, Purview audit and Defender real-time protection (preview).

## Governing tools

An agent is only as safe as the tools it can call. **Tools**, **Registry** lists the plugins, skills, MCP servers and connectors in the tenant, and an admin blocks or unblocks each one. Blocking a plugin leaves its MCP servers available to other plugins that use them, so a risky server is blocked as a server. Approving an MCP server and the Entra consent for the permissions it requests are two separate steps, and the usage view for Power Platform connectors is in preview.

This is the admin side of the approval path a maker sees when adding an MCP server to an agent, as taught in [Copilot Studio MCP: Runtime Discovery](../../03-cs-tools/06-mcp/04-mcp-in-copilot-studio/readme.md).

## Risk and security signals

The registry marks agents at risk from Entra, Defender and Purview signals; the risk view needs Microsoft 365 E7 or an Agent 365 license, and its counts can lag by about an hour. Defender threat detection for agents is in preview. Purview adds the agent's activity in Activity explorer and AI observability on the agent's details page, and Conditional Access policies can target agent identities through Entra Agent ID.

## Spend

Spending is governed per identity. In the Microsoft 365 admin center, **Copilot**, **Cost Management** holds spending policies that set a monthly budget and alerts for a user or a group; Learn recommends at least 2,000 Copilot Credits per user per month as the starting budget. The cost of one agent is read on its own **Monitor** tab, as taught in [Monitoring: Monitor Tab, Transcripts & Application Insights](../01-monitoring/readme.md).

## Roles and licensing

| Role | Can do |
| --- | --- |
| Global Administrator, AI Administrator | Manage agents, approve requests, assign owners, change settings |
| Global Reader, AI Reader, Security roles | View the pages; AI Reader sees tools and settings read-only |

Microsoft 365 E7 includes Agent 365 and Microsoft 365 Copilot, and Agent 365 is also sold as a standalone license.

## Links & Resources

- [Microsoft Agent 365 overview](https://learn.microsoft.com/microsoft-agent-365/admin/agent-365-overview)
- [Agent registry](https://learn.microsoft.com/microsoft-agent-365/admin/agent-registry-overview)
- [Agent requests](https://learn.microsoft.com/microsoft-agent-365/admin/agent-requests)
- [Agent actions](https://learn.microsoft.com/microsoft-agent-365/admin/agent-actions)
- [Agent settings](https://learn.microsoft.com/microsoft-agent-365/admin/agent-settings)
- [Tools registry](https://learn.microsoft.com/microsoft-agent-365/admin/agent-tools-overview)
- [Connected platforms](https://learn.microsoft.com/microsoft-agent-365/admin/connected-platforms)
- [Roles and permissions](https://learn.microsoft.com/microsoft-agent-365/admin/agent-roles-perms)
- [Agent registry and Microsoft Entra Agent ID](https://learn.microsoft.com/entra/agent-id/agent-registry-convergence)
- [Manage Copilot Credits with spending policies](https://learn.microsoft.com/copilot/implement/usage-based-billing-manage-copilot-credits)
