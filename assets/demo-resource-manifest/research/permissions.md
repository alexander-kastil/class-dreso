7. **Roles and permissions per demo and lab**

Baseline for every Copilot Studio lab: the **Environment Maker** security role in the class environment (`setup/permissions.md:7`). The user script also assigns System Administrator, Basic User and System Customizer when it creates the environment. Every account needs its licenses (`setup/01-lizenzen-und-postfach.md:11-15`) and Member rights on the class SharePoint site (`setup/04-sharepoint-site.md:12`).

Demos (module 03 to 05)
- 03/01 food-order-prompt, prompt-code-interpreter: Maker, Copilot Credits for prompts, user authentication.
- 03/02 connector-tools: Entra manager set on the account, a colleague in the tenant, Outlook mailbox, connector consent.
- 03/02 travel-agent-teams: read on the SharePoint travel site, post right in a Teams channel.
- 03/03 build-an-agent-flow: Outlook mailbox, connection consent. health-advisor-flows: Teams channel post, reviewer mailbox in own tenant.
- 03/04 food-catalog-rest, rest-api-tool: Maker only (public endpoints, no sign-in).
- 03/05 computer-use: Maker, Copilot Credits, hosted browser or Windows machine with Power Automate for desktop.
- 03/06/01 restaurant-hr-mcp: Maker, Outlook mailbox. 03/06/04 connect-mcp: Maker only.
- 03/06/02 mcp-apps: Microsoft 365 Copilot license and permission to upload custom apps in Teams (Ex 5).
- 03/06/03 elicitation: presenter only; Cowork tenant allows advanced package uploads.
- 03/06/05 foundry-iq: Azure rights to create storage and AI Search, Foundry project, Search Index Data Reader per learner (`setup/foundry-iq-knowledge-base.md:25`).
- 03/07 work-iq: Work IQ enabled once by a Global Administrator (`setup/05-work-iq-aktivieren.md:7-31`); account in a spending policy with the Work IQ API; presenter Entra app registration (Ex 4).
- 04/01 returns-mailbox: full access to the shared mailbox, second mailbox for test mail, read on the returns policy in SharePoint, event triggers allowed by the data policy.
- 04/01 trigger-autonomous: SharePoint Member may create lists (`setup/04-sharepoint-site.md:12`); solution-aware flow sharing on.
- 04/02 deep-reasoning: environment in US or EU, or data moved across regions (`setup/permissions.md:20`).
- 04/03 business-travel-planner: Maker, Dataverse table for the expense agent, read on the gym document in SharePoint. route-to-child: Maker, "let other agents connect" on the licensing agent.
- 04/04 foundry-create: Foundry User at project scope, Azure CLI login (`demo-create-a-foundry-agent.md:20-22`).
- 04/05 connect-foundry: Foundry Agent Consumer at minimum for the Copilot Studio account (`demo-connect-a-foundry-agent.md:22`); Foundry User or Foundry Agent Consumer for the developer's PATCH (`:126`).
- 04/05 compliance-foundry: Foundry Agent Consumer (`demo-compliance-agent-foundry.md:34`).
- 04/06 a2a: Foundry User for the presenter (`demo-connect-an-hr-agent-over-a2a.md:19`); service principal with Foundry User for the local container (`:20`). The deployed managed identity gets AcrPull and Foundry User (`src/hr-a2a-agent/deploy.azcli:32-33`).
- 05/02 evaluations: Maker, Web Search on, SharePoint site Member.
- 05/05 agentic-building: Maker; Dataverse security role for `pac auth create` (`setup/permissions.md:21`); for the Entra chat test, an app registration with public client flows and delegated CopilotStudio.Copilots.Invoke, admin consent if users cannot consent.

Labs (module 03 to 05)
- Power Platform admin settings, not learner roles: computer use with hosted browser (03/05, `permissions.md:18`); solution-aware flow sharing (04/01, `:19`); deep reasoning region or cross-region move (04/02, `:20`).
- Learner roles: 03/02 lab-02 site creation or class-site Member (`:17`); 03/06/05 Search Index Data Reader; 04/04 and 04/05 Foundry User for the class group at project scope, plus Foundry User on the agent identity when a toolbox is used (`setup/foundry-project.md:11,17,20`); 05/05 Dataverse role and app registration as above.
- Hosted apps (03/04, 03/06/01, 04/01) need no sign-in and no app registration (`setup/connectors.md:3`).

Entra roles: Global Administrator once for Work IQ (`setup/05`); Global or Billing Administrator for spending policies (`setup/02`); SharePoint Administrator for the site (`setup/04:5`).

Role assignments from today's build: none are on disk. The three runbooks and `D:\claude-scratch\foundry-demo\` contain no role-assignment command, and no file records Foundry Agent Consumer, Storage Blob Data Contributor or Reader, or Cognitive Services OpenAI User. The only role assignments in the repo are the deploy script's AcrPull and Foundry User (`src/hr-a2a-agent/deploy.azcli:32-33`). I had no Azure CLI here, so the assignments are unverified live.

Progress: 1/1 · report