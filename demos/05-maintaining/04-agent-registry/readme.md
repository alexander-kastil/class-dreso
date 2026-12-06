# Find Every Agent in the Agent Registry

Makers publish Copilot Studio agents, users create Agent Builder agents, developers deploy Foundry agents, and partners ship their own. Without one list, nobody can say how many agents the tenant has or who answers for them. The agent registry in the Microsoft 365 admin center is that list, and it is the starting point for every other topic in this module.

Microsoft Agent 365 is the control plane behind the registry: one list of every agent, an approval step before an agent reaches the organization, rules for owners and tools, and the security signals that say which agent needs attention. Admins work in the **Agents** pages of the Microsoft 365 admin center, and makers meet Agent 365 the moment they submit an agent to the organization. Copilot Studio agents of both harnesses, Standard and Microsoft Copilot harness, arrive in the registry the same way.

## Where the Registry Lives

Open the [Microsoft 365 admin center](https://admin.microsoft.com) and go to **Agents** > **All agents** > **Registry**. Three cards sit above the list: **Total agents**, **Agents at risk** and **Agents without owners**. The list itself stays empty until you search or filter, so start every look-up with a name or a filter.

## The Agents Pages

The registry is one of several pages in the **Agents** navigation.

| Page | What an admin does there |
| --- | --- |
| Overview | Reads the agent count and the cards for pending requests, agents without owners, agents at risk and agents with exceptions, and jumps to each list |
| All agents | Three tabs: **Registry** lists every agent with its status, platform, risks, active users, sessions and sharing, exports to Excel and adds an agent from a ZIP package; **Requests** approves or rejects submitted agents; **Local agents** lists agents that run on devices |
| Agent map | Shows agents and their relationships; the Single Agent Map is in preview |
| Shadow AI | A page of its own in the Agents navigation |
| Tools | **Registry** with the plugins, skills, MCP servers and connectors that agents use |
| Settings | Agent Management Rules, agent and plugin access, security templates, sharing, user access, feedback sharing, tags, and **Agent activity sync** to your own Application Insights resource |

Connected platforms, which bring agents from platforms outside Microsoft into the registry on a schedule or by hand, are documented with the same pages.

## What the Registry Lists

Two filters sort the list. **Publisher type** says who built an agent, and **Platform** says where it was built.

| Filter | Values in the class tenant |
| --- | --- |
| Publisher type | Your org, Your users, Microsoft, Third party |
| Platform | Copilot Studio, Agent Builder in Microsoft 365 Copilot, Microsoft Foundry, SharePoint, Microsoft 365 Agents Toolkit, Other |

Copilot Studio agents carry the platform **Copilot Studio**, and Learn adds a type label for each:

| Label | Kind of agent |
| --- | --- |
| MCS DA | A declarative agent, defined by instructions, knowledge and tools |
| MCS CEA | A custom engine agent |
| MCS BP | A business process agent |

A Copilot Studio agent appears once its maker chooses **See agent in Microsoft 365**; publishing alone may not make it visible. An agent that was never published to Microsoft 365 isn't in the registry at all, which is why topic 5 adds the Defender inventory as a second view.

Search by name before you trust a single hit. In the class tenant the search for the help desk agent returns two agents, CS-Grey Logistics IT Help Desk on the Standard harness and GH-Grey Logistics IT Help Desk on the Microsoft Copilot harness. Learn does not label Standard and Microsoft Copilot harness agents separately, so the name is what tells them apart. The same agent can also be listed twice, once as **Shared by creator** and once as **Published by your org**, because sharing with colleagues and publishing to the organization are separate steps.

## One Agent's Record

An agent's details carry its publisher, platform, channels and owner, and the **Details** tab shows its Entra Agent ID under **Overview** and **Identity**. The registry's **Owner** column can show a dash for an agent whose maker Copilot Studio lists as owner, so compare both places before you call an agent ownerless.

Microsoft Entra Agent ID is the identity layer and the registry sits on top of it. Every agent in the registry has an identity that Entra, Defender and Purview can recognize, so access reviews, conditional access, risk detection and audit apply to agents the way they apply to users. An agent extended with the Agent 365 SDK runs as an agent instance with its own Entra-backed identity.

## The Dashboard Cards

**Agents at risk** points at agents with open risk findings. **Agents without owners** counts agents whose owner left or was never set, and Handle Ownerless Agents works through that card. The counts can lag a few minutes behind a change.

## From a Maker's Submission to the Store

A maker who publishes an agent to the whole tenant creates a request. The request moves through **Pending review**, **Pending update** and **Pending activate**, and the admin reviews the agent's description, owner, data and tools before choosing **Publish to store** or **Reject submission**. Only then do users find the agent in the organization's store in Microsoft 365 Copilot and Teams.

For a maker this changes the definition of done. An agent whose description is vague, whose owner left, or whose tools reach data the reviewer cannot place comes back as Pending update; a clear description and a named owner are part of the build. Agents from third-party publishers are not approved in this flow.

## Actions and Management Rules

Assigning a new owner, blocking and deleting are covered in Handle Ownerless Agents. Two more actions apply to a single agent:

| Action | What it does |
| --- | --- |
| Install, uninstall | Deploys the agent to all users or to chosen groups, or removes it |
| Start, stop | Foundry agents only, with the Azure AI Owner role |

Blocking a SharePoint or Foundry agent stops it in Copilot Chat only.

Management rules in **Settings** apply the same actions in bulk: install agents for a group, reassign ownerless agents, block ownerless agents nobody uses, apply a security template, and reject requests that waited too long. A security template bundles protections an agent gets in one step; the default template turns on Entra ID Protection, SharePoint sharing and access controls, Purview audit and Defender real-time protection (preview).

## Governing Tools

An agent is only as safe as the tools it can call. **Tools** > **Registry** lists the plugins, skills, MCP servers and connectors in the tenant, and an admin blocks or unblocks each one. Blocking a plugin leaves its MCP servers available to other plugins that use them, so a risky server is blocked as a server. Approving an MCP server and the Entra consent for the permissions it requests are two separate steps, and the usage view for Power Platform connectors is in preview.

This is the admin side of the approval path a maker sees when adding an MCP server to an agent, as taught in [Copilot Studio MCP: Runtime Discovery](../../03-tools/09-mcp-in-copilot-studio/readme.md).

## Spend

Spending is governed per identity. In the Microsoft 365 admin center, **Copilot** > **Cost Management** holds spending policies that set a monthly budget and alerts for a user or a group; Learn recommends at least 2,000 Copilot Credits per user per month as the starting budget. The cost of one agent is read on its own **Monitor** tab, as taught in [Monitoring: Monitor Tab, Transcripts & Application Insights](../01-monitoring/readme.md).

## Roles and Licensing

| Role | Can do |
| --- | --- |
| Global Administrator, AI Administrator | Manage agents, approve requests, assign owners, change settings |
| Global Reader, AI Reader, Security roles | View the pages; AI Reader sees tools and settings read-only |

Microsoft 365 E7 includes Agent 365 and Microsoft 365 Copilot, and Agent 365 is also sold as a standalone license.

## The Registry as an API

The registry is also reachable through Microsoft Graph, so an inventory can be exported or checked on a schedule. The Graph API for the registry is in preview.

## Hands-On Demos

| Demo | Description |
|------|-------------|
| [Explore the Agent Registry](01-explore-the-agent-registry-demo.md) | The presenter reads the dashboard cards, filters the list by publisher type and platform, finds both help desk agents and reads one agent's Entra Agent ID. |
| [Find What the Agent Estate Costs in Agent 365](02-agent-365-cost-demo.md) | The presenter reads the estate at a glance, follows one agent from the registry to its activity, checks what waits for approval, and finds the Copilot Credits and the Azure side of the cost. |

## Hands-On Lab

[Inventory the Agents in Your Tenant](../../../labs/05-maintaining/04-agent-registry/lab-01-inventory-your-agents.md): learners build an inventory workbook of the class tenant's agents by platform and owner, and mark the ones that need an owner.

## Links & Resources

- [Agent registry in the Microsoft 365 admin center](https://learn.microsoft.com/microsoft-365/admin/manage/agent-registry)
- [Overview of Microsoft Agent 365](https://learn.microsoft.com/microsoft-agent-365/overview)
- [Microsoft Agent 365 admin overview](https://learn.microsoft.com/microsoft-agent-365/admin/agent-365-overview)
- [Agent registry](https://learn.microsoft.com/microsoft-agent-365/admin/agent-registry-overview)
- [Agent requests](https://learn.microsoft.com/microsoft-agent-365/admin/agent-requests)
- [Agent actions](https://learn.microsoft.com/microsoft-agent-365/admin/agent-actions)
- [Agent settings](https://learn.microsoft.com/microsoft-agent-365/admin/agent-settings)
- [Tools registry](https://learn.microsoft.com/microsoft-agent-365/admin/agent-tools-overview)
- [Connected platforms](https://learn.microsoft.com/microsoft-agent-365/admin/connected-platforms)
- [Roles and permissions](https://learn.microsoft.com/microsoft-agent-365/admin/agent-roles-perms)
- [Agent registry and Microsoft Entra Agent ID](https://learn.microsoft.com/entra/agent-id/agent-registry-convergence)
- [Manage Copilot Credits with spending policies](https://learn.microsoft.com/copilot/implement/usage-based-billing-manage-copilot-credits)
