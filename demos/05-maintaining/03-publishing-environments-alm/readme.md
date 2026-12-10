# Publishing, Environments & ALM

Publishing creates the live version of an agent and puts it where users work; environments give development, test and production their own boundaries; application lifecycle management (ALM) moves the agent between them with solutions, pipelines and Git. This topic covers the three in the order an agent meets them, for Standard agents (Learn: standard harness) and Microsoft Copilot harness agents side by side.

The step-by-step connection of a Standard agent to Teams, Microsoft 365 Copilot, SharePoint and the demo website is taught in [Publishing to Teams & Copilot](../../02-standard-agents/06-publishing/readme.md).

## What this topic covers

- The publish action, the draft and the live version, and the publish dialog of a Copilot harness agent
- Authentication options per harness and the channels each harness can reach
- Availability options and the submission to the organization's catalog
- The security policy template an admin applies when activating an agent: custom Microsoft Entra policies and the default protections of Entra, Purview, Defender and SharePoint
- PowerPlatform Admin Center & Architecture: the admin control plane, Dataverse, and how tenants, environments, and security roles relate
- Environment types (default, developer, sandbox, production) and an environment strategy for dev, test, and production
- What each harness needs from its environment: Dataverse, early release, managed environments
- The deprecation of unmanaged developer environments and the Power Apps Developer Plan, and what admins and makers do before it takes effect
- Environment routing, environment groups and advanced connector policies to keep makers out of the default environment
- Zoned governance: placing each agent in Zone 1, 2 or 3 by purpose and risk, and locking each zone's settings with environment group rules
- The three-environment model (dev, test, prod) and the ALM golden rules, such as never customizing outside development and always working in the context of solutions
- Solutions: the default solution, a custom solution with its own publisher and prefix, the preferred solution, and managed versus unmanaged
- Exporting and importing agents between environments, and the items that are not solution-aware
- Deployment pipelines in Power Platform, Dataverse Git integration, environment variables and connection references
- What changes for Copilot harness agents, and the command-line route with the Copilot Studio CLI

## Draft, publish and live version

You edit a draft; users talk to the published version. **Publish** copies the current draft to every connected channel, which can take a few minutes, and a user only gets the new behavior in a new session. Until you publish again, edits stay in the draft.

A Copilot harness agent publishes the same way with one extra review: the publish dialog lists the channels the agent will reach, and you confirm them before the live version changes. A channel that a data policy of the environment blocks cannot be selected in that dialog. After the first publish, the agent offers to share it with people or to add it to the organization's catalog, and every later change needs another publish.

![One publish turns the agent into a live version that reaches every connected channel at once: Teams and Microsoft 365, SharePoint and the customer engagement hub, with the demo website and an app after a change of authentication. The authentication model chosen at publish time is Entra ID by default, manual, or none.](../pptx/images/02-01-publish-channels.svg)

## Authentication decides who can reach the agent

| Option | Standard agent | Copilot harness agent | What it means |
| --- | --- | --- | --- |
| Authenticate with Microsoft | Yes, the default | Yes | Users of your tenant sign in with Microsoft Entra ID; opens Teams, Microsoft 365 Copilot and SharePoint, and lets knowledge apply each user's permissions |
| Authenticate manually | Yes | No | Users sign in through an identity provider you configure; opens channels outside Microsoft 365 while keeping sign-in |
| No authentication | Yes | Yes (anonymous) | Anyone with the link can chat; tools that act with the user's credentials stop working |

The choice is made per agent, under **Settings**, **Security**, **Authentication** for a Standard agent, and it limits the channel list. No authentication fits the demo website and public information, nothing else.

## Channels per harness

| Channel | Standard agent | Copilot harness agent |
| --- | --- | --- |
| Microsoft 365 and Microsoft Teams | Yes | Yes, Teams in personal chats |
| SharePoint | Yes | No |
| Customer engagement hub: Telephony, Genesys, LivePerson, Salesforce, ServiceNow, custom engagement hub | Yes, to hand a chat session to a live agent or another agent | Not listed |
| Demo website | After changing the authentication | Listed, available after changing the authentication |
| App | After changing the authentication | Yes |
| MCP client and A2A client | Not listed | Preview, early release environments only |

With Microsoft authentication, the **Channels** page of a Standard agent offers **Microsoft 365 and Microsoft Teams** and **SharePoint** as Microsoft channels, plus the **Customer engagement hub**, which hands a conversation to a live agent or another agent; a banner says that other channels need a different authentication. A Copilot harness agent's **Add a channel** panel lists the channels available with the current authentication: with Microsoft authentication that is **Teams + Microsoft 365** and **App**, while **Demo website** stays greyed out. Other agents can call a harness agent as an MCP server or over the Agent2Agent (A2A) protocol. Agents for customers on a website or a phone line belong to the Customer Conversation harness, a third harness outside this class.

## From one user to the whole organization

Publishing makes an agent available, and a separate step puts it in front of people. In Teams and Microsoft 365 Copilot the agent first reaches you and the people you share it with. **Availability options** lead to **Show to everyone in my org** and **Submit to org catalog**, which sends the agent to an administrator for approval.

That approval happens in the Microsoft 365 admin center, where every agent of the tenant is listed with its owner, its users and its state. [Find Every Agent in the Agent Registry](../04-agent-registry/readme.md) follows the request from there.

## Apply a security policy when the agent is activated

When an admin activates an agent in the Microsoft 365 admin center, for example after approving a catalog submission or uploading an agent package, the **Review Security policy** step asks for an Agent 365 policy template. A template bundles policies and protections from Microsoft Entra, Microsoft Purview, Microsoft Defender and SharePoint Online, so one choice governs the agent from its first day. Microsoft ships two default templates, one for all agents except AI teammates and one for AI teammates (Frontier preview), and admins add their own under **Agents** > **Settings** > **Templates**. A template applies only to new activations: editing it later leaves agents that are already approved unchanged.

The page has two parts: **Custom** policies the admin chooses for this agent, and **Default** protections that come with every template.

### Custom: Entra policies chosen per agent

![The Custom section of Review Security policy: the template dropdown and three Microsoft Entra protections to tick, Conditional Access, Access Package and Custom Security Attribute, each configured in Entra first, with an Add role button where the admin lacks the Attribute Assignment Administrator role.](_images/agent-365-security-policy-custom.png)

| Policy | What it controls |
| --- | --- |
| Conditional Access | The conditions under which the agent may sign in at all, such as sign-in risk, with grant or block controls |
| Access Package | The access rights the agent gets, bundled with their own approval and expiry rules |
| Custom Security Attribute | Organization-defined attributes on the agent identity that drive fine-grained access control |

Each policy is created in the Microsoft Entra admin center first, and a Conditional Access policy appears here only when it targets at least one agent identity. Custom policies apply to agents that authenticate with their Microsoft Entra Agent ID; an agent that signs in another way carries the policy without enforcing it at runtime. Roles decide who can tick what: an AI Administrator can apply access packages, but Conditional Access and custom security attributes need more privileges, and custom security attributes need the **Attribute Assignment Administrator** role, which the **Add role** button assigns.

### Default: protections managed in their own platform

![The Default section lists the protections every template carries: Identity Protection, Network Visibility and Lifecycle Management for Agents from Microsoft Entra; Purview Audit, sensitive information detection (DSPM) and the AI compliance assessment from Microsoft Purview; investigation, advanced hunting and real-time protection from Microsoft Defender; and Restrict content discovery for SharePoint and OneDrive.](_images/agent-365-security-policy-default.png)

| Platform | Default protections | What they do |
| --- | --- | --- |
| Microsoft Entra | Identity Protection, Network Visibility, Lifecycle Management for Agents | Flag anomalous agent activity, show which external resources an agent reaches, govern Agent IDs with lifecycle policies |
| Microsoft Purview | Purview Audit, sensitive information detection (DSPM) in AI interaction, Purview AI compliance assessment | Log every activity, guard against data leaks and oversharing, monitor agents for compliance gaps |
| Microsoft Defender | Investigation and advanced hunting, real-time protection for Agent 365 (preview) | Alert on and investigate agent activity, block suspicious activity at runtime |
| SharePoint Online and OneDrive | Restrict content discovery | Keep Copilot and declarative agents away from chosen SharePoint sites and their content |

Default protections are locked in the template and are switched on in their own platform, never on this page, which warns that each one may not be enabled yet. Check each in its admin center before you rely on it: restricting content discovery, for example, is set in the SharePoint admin center and needs a Microsoft 365 Copilot license. See [Policy templates](https://learn.microsoft.com/microsoft-agent-365/admin/policy-template).

![The Power Platform Admin Center creates environments, assigns security and applies policies for a tenant with default, managed developer, sandbox and production environments. Inside an environment, Dataverse stores the default solution, a custom preferred solution with its own publisher and prefix, environment variables and in-product pipelines.](../pptx/images/01-01-environments-admin-center.svg)

## Why environments matter

An environment is the boundary for data, security and policy: who can build, which connectors an agent may use, and where its Dataverse tables live. A tenant where every maker builds in the default environment ends up with agents nobody owns, connectors nobody approved and no clean path to production. Separate environments for development, test and production give each stage its own rules, and they are the precondition for every deployment later in this topic.

## What each harness needs from its environment

| Requirement | Standard agent | Microsoft Copilot harness agent |
| --- | --- | --- |
| Dataverse | A Dataverse environment, or Dataverse for Teams for agents built in Teams | A Dataverse environment; Dataverse for Teams is not supported |
| Early release environment | Not needed | Needed for the MCP client and A2A client channels (preview) |
| Managed environment | Needed for environment-level telemetry to Application Insights and for environment groups | The same |

Check these before a project starts, because the environment decides which harness features and channels its agents can use.

## Developer environments become managed only

Microsoft is retiring unmanaged developer environments, including the ones the free Power Apps Developer Plan creates on sign-up. The developer environment type stays, but only as a [managed environment](https://learn.microsoft.com/power-platform/admin/managed-environment-overview), and each user can create one. Developer environments that are already managed, including the personal ones that default environment routing creates, are not affected, and neither are production, sandbox, trial and default environments.

| Phase | Date | What happens |
| --- | --- | --- |
| Creation ends | November 15, 2026 | Signing up for the Power Apps Developer Plan no longer creates a developer environment, and Power Apps, the admin center, PowerShell and the Power Platform CLI can no longer create an unmanaged one |
| Suspension starts | December 15, 2026 | Existing unmanaged developer environments are suspended, and their apps, flows, agents and data are unavailable |
| Deletion starts | January 15, 2027 | Suspended unmanaged developer environments are deleted |

Admins find the affected environments in the Power Platform Admin Center under **Manage** > **Environments**, filtered to **Type** Developer and **Managed** No, and use the **Last activity** column to spot the ones still in use. For each one they still need, they either [enable Managed Environments](https://learn.microsoft.com/power-platform/admin/managed-environment-enable) on it or move its solutions to a sandbox before December 15, 2026. Converting needs premium licensing, such as a standalone Copilot Studio, Power Apps or Power Automate license, because the Developer Plan carries no Managed Environments use rights. To give every maker a personal space to build, admins turn on [default environment routing](https://learn.microsoft.com/power-platform/admin/default-environment-routing), which creates a managed developer environment for each maker.

Makers export the solutions from their developer environment before December 15, 2026, so their agents survive the suspension. This is one more reason to build in a custom solution from the start: an agent inside a solution moves to any other environment with one export and one import. To try premium capabilities without a license, a [standard trial environment](https://learn.microsoft.com/power-platform/admin/trial-environments) remains available.

## Keep makers out of the default environment

Environment routing, off until an admin turns it on, sends a maker who opens Copilot Studio or Power Apps to a personal managed developer environment, so personal experiments stop landing in the shared default environment. Learn recommends collecting those environments in a dedicated **Personal Productivity** environment group.

A group carries rules for all its environments at once, and an advanced connector policy is one of them: it decides which connectors, and which actions of a connector, makers in the group may use. A group can also run on advanced connector policies alone (preview), in place of the older data policies. See [Environment groups](https://learn.microsoft.com/power-platform/admin/environment-groups) and [Advanced connector policies](https://learn.microsoft.com/power-platform/admin/advanced-connector-policies).

## Zoned governance: match control to purpose and risk

Not every agent needs the same control. Microsoft's guidance sorts agents into three zones by purpose and risk, and a zone takes effect through the environment the agent lives in and the rules on that environment.

| Zone | Who builds, for whom | Typical tools | Controls |
| --- | --- | --- | --- |
| Zone 1, citizen development | Any employee, for personal and team productivity on content they can already open; read-only and private | Agent Builder in Microsoft 365 Copilot, SharePoint agents | Microsoft 365 and Power Platform connectors only, the user's own context, developer environments through environment routing, sharing off |
| Zone 2, partnered development | IT-approved makers with a coach, for other teams and departments | Copilot Studio | Advanced connector policies per zone, approved shared data, environment groups and rules, admin-approved environments, scoped sharing, ALM pipelines, IT approval before publishing |
| Zone 3, professional development | Professional developers and IT, for the whole organization and mission-critical work that can carry service-level agreements | Microsoft Foundry Agent Service, Copilot Studio | Standard ALM, the strongest policies in the Power Platform admin center and Microsoft Purview, sharing through Integrated Apps in the Microsoft 365 admin center |

Place an agent by asking who builds it, who uses it, what data it reaches and how critical it is. An onboarding agent that one HR maker builds for every new employee, grounded on approved HR documents, lands in Zone 2: its maker works in an admin-provisioned environment of a Zone 2 group, and it reaches users only through a pipeline and an approval.

Environment groups make a zone enforceable. A rule that a tenant admin publishes on a group, such as sharing agents with editor or viewer permissions, preview and experimental AI models, external models, knowledge sources for agents or cost controls, becomes read-only in every environment of the group. No environment gets an exception, and only a tenant admin with edit rights on the group can change the rule.

An environment removed from the group keeps its last settings but is no longer locked, so moving an agent's environment out of its group is a governance decision, never a workaround. See [Implement a zoned governance strategy](https://learn.microsoft.com/microsoft-copilot-studio/guidance/sec-gov-phase2) and [Rules for environment groups](https://learn.microsoft.com/power-platform/admin/environment-groups-rules).

## Solutions carry the agent

Agents created in Copilot Studio land in the default solution automatically, which is fine for a quick build and wrong for anything you plan to promote. To export, import, and manage agents across environments you create a custom solution and set it as your preferred solution, so new components are captured as you build. The custom solution names a publisher, and the publisher's prefix becomes part of every component's name, so pick it once per team and keep it.

| | Unmanaged solution | Managed solution |
| --- | --- | --- |
| Used in | Development | Test and production |
| Editable | Yes, components are changed in place | No, components are locked; changes come from a new version of the solution |
| Removal | Deleting the solution leaves its components behind | Deleting the solution removes its components |

Dataverse stores the solutions, the environment variables that hold per-environment values such as a URL or a site, and the in-product deployment pipelines.

## The deployment story

A healthy setup builds only in development, exports the solution as managed, and imports it into test and production. Environment variables and connection references let the same agent carry different settings in each environment without editing the agent itself.

![A deployment pipeline carries the custom solution (agent, required objects, environment variables, connection references) from development, backed by Git, into test and production. There the same agent runs with that environment's settings, and deployed channels, authentication settings, sharing and Application Insights are set up after deployment.](../pptx/images/03-02-solution-deployment.svg)

Some Copilot Studio settings are not solution-aware and need a post-deployment step in the target environment: Application Insights, manual authentication, Direct Line and web channel security, deployed channels, sharing, and connections. Write them into the release checklist, because the import succeeds without them and the agent fails later.

## Pipelines and Git integration

| Route | What it does | Fits |
| --- | --- | --- |
| Pipelines in Power Platform | One-click deployment (**Deploy here**) from development to test and production inside Copilot Studio and Power Apps; target environments must be managed environments; can deploy as a service principal | Maker teams without a build server |
| Dataverse Git integration | Connects a solution in a development environment to an Azure DevOps Git repository and commits its components as files | A history of every change and pull request review |
| GitHub Actions or Azure DevOps pipelines | Export, unpack, check in, build and import solutions from a pro-dev pipeline with the Power Platform Build Tools | Organizations that already run CI/CD |

Git integration works at the solution level, from the **Git connection** button on the Solutions page: each maker commits the solution's changes from the environment, and the repository becomes the source of truth outside Dataverse. Pipelines and Git complement each other, Git for history and review, pipelines for the promotion into the next environment.

## Copilot harness agents in solutions

Copilot harness agents take part in solutions and the same pipelines. Two differences matter. In a managed solution the agent opens read-only in the target environment, shown with a lock icon. Upgrading a Standard agent to the Copilot harness (preview) creates a copy in the same environment and leaves the original unchanged; knowledge, Power Fx and child agents are not carried over, and the upgrade consumes credits.

## Agents as files: the VS Code extension and the Copilot Studio CLI

The **Microsoft Copilot Studio extension** for Visual Studio Code clones an agent's YAML definition to a folder, so it can be edited, diffed and pushed back; its documentation describes Standard agents.

The Copilot Studio CLI (preview), documented with Copilot Managed Runtime, is the `msagent` command from the `Microsoft.Agents.Hosting.Cli` package. It clones, edits, deploys, publishes and evaluates an agent from the terminal, and `msagent deployment create` defines named deployments of type dev, test or prod per environment, kept in `.config/agent.config.json`. Learn tells you to keep that file out of Git, deployment from CI/CD as a service principal is not available yet, and the CLI rejects read-only managed agents. See [Deploy an agent with the CLI](https://learn.microsoft.com/microsoft-365/copilot-managed-runtime/developer/agents/cli/deploy).

```bash
msagent deployment create
msagent agent deploy --publish
msagent agent eval run
```

## Why ALM matters

Without ALM, promoting an agent means rebuilding it by hand and hoping nothing drifts between environments. Solutions plus environment variables let the same agent carry different settings in dev, test, and production, and pipelines and source control turn that from a careful manual ritual into an automated, auditable release.

## Links & Resources

- [Key concepts: publish and deploy your agent](https://learn.microsoft.com/microsoft-copilot-studio/publication-fundamentals-publish-channels)
- [Publish an agent (Microsoft Copilot harness)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/publication-publish-agent)
- [Publication channels (Microsoft Copilot harness)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/publication-channels-overview)
- [Publish an agent to Microsoft Teams](https://learn.microsoft.com/microsoft-copilot-studio/publication-add-bot-to-microsoft-teams)
- [Configure user authentication](https://learn.microsoft.com/microsoft-copilot-studio/configuration-end-user-authentication)
- [Agent 365 policy templates](https://learn.microsoft.com/microsoft-agent-365/admin/policy-template)
- [Harnesses overview](https://learn.microsoft.com/microsoft-copilot-studio/harnesses-overview)
- [Deprecation of unmanaged developer environments and the Power Apps Developer Plan](https://learn.microsoft.com/power-platform/important-changes-coming#deprecation-of-unmanaged-developer-environments-and-the-power-apps-developer-plan)
- [Environments overview](https://learn.microsoft.com/power-platform/admin/environments-overview)
- [Default environment routing](https://learn.microsoft.com/power-platform/admin/default-environment-routing)
- [Plan an environment strategy for ALM](https://learn.microsoft.com/power-platform/alm/environment-strategy-alm)
- [Power Platform admin documentation](https://learn.microsoft.com/power-platform/admin/admin-documentation)
- [Establish an ALM strategy for Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/guidance/alm)
- [Create and manage solutions in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/authoring-solutions-overview)
- [Export and import agents using solutions](https://learn.microsoft.com/microsoft-copilot-studio/authoring-solutions-import-export)
- [Solution concepts for ALM](https://learn.microsoft.com/power-platform/alm/solution-concepts-alm)
- [Set up pipelines in Power Platform](https://learn.microsoft.com/power-platform/alm/set-up-pipelines)
- [Git integration overview](https://learn.microsoft.com/power-platform/alm/git-integration/overview)
- [Upgrade a Standard agent to the Microsoft Copilot harness](https://learn.microsoft.com/microsoft-copilot-studio/upgrade-to-microsoft-copilot-from-standard-harness)
- [ALM overview with Power Platform](https://learn.microsoft.com/power-platform/alm/overview-alm)
