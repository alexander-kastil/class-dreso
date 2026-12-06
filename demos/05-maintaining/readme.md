# Modules 6 to 8: Monitor, Publish & Evaluate Copilot Studio Agents

Building an agent is only half the job; this module covers everything that happens after it works on your screen. You watch a published agent in production and trace a bad session to its cause, prove each fix with an evaluation, publish to the channels where people already work, give every stage its own environment, and move the agent between them with solutions, pipelines and Git. All five topics cover Standard agents and Microsoft Copilot harness agents side by side.

## The Lifecycle at a Glance

A healthy setup uses at least three environments: development where makers build, test where changes are validated, and production where agents reach real users. Solutions are the containers that carry an agent and its components between those environments, and Dataverse stores both the solutions and the deployment pipelines. Once an agent is live, its Monitor tab and evaluations decide what changes next, and the Microsoft 365 admin center decides who may use it.

![Development, test and production environments, each with Dataverse holding a solution that carries the agent and its components, linked by deployment pipelines and published to Microsoft channels such as Teams, Microsoft 365 Copilot and SharePoint. Numbered pills map the parts to topic 03.](_images/00-02-module-lifecycle.svg)

## Topics

| Topic | Standard | Copilot | What you learn |
|-------|----------|---------|----------------|
| [Monitoring: Monitor Tab, Transcripts & Application Insights](01-monitoring/readme.md) | Supported | Supported | The Monitor tab of both harnesses, diagnosing from transcripts and the activity trace, turning session patterns into test cases, environment-level telemetry in Application Insights, and a value story from the numbers |
| [Agent Evaluation: Test Sets & Test Methods](02-evaluations/readme.md) | Preview | Preview | Test sets and their CSV template, the test methods, the user profile, reading a run and its activity, tracing a failing case to the component behind it, and the Evaluate tab of a Copilot harness agent |
| [Publishing, Environments & ALM](03-publishing-environments-alm/readme.md) | Supported | Supported | The publish action, authentication and the channels of each harness, the organization's catalog, environment types and strategy, what each harness needs from its environment, routing, environment groups and advanced connector policies, custom solutions, managed versus unmanaged, pipelines, Dataverse Git integration and the Copilot Studio CLI |
| [Find Every Agent in the Agent Registry](04-agent-registry/readme.md) (optional) | | | Where the registry lives in the Microsoft 365 admin center, which agents it lists and which it misses, the dashboard cards that point at risk, and the Agent 365 pages for requests, actions, tools, spend and roles |
| [Agentic Building: Copilot Studio Plugins for Coding Agents](05-agentic-building/readme.md) (optional) | Supported | Supported | Authoring, validating, pushing and testing agents from Claude Code with the `copilot-studio` and `mcs-assistant` plugins, and migrating a Standard agent to the Microsoft Copilot harness |

## Links & Resources

- [Analytics overview](https://learn.microsoft.com/microsoft-copilot-studio/analytics-overview)
- [About agent evaluation](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-intro)
- [Application lifecycle management with Power Platform](https://learn.microsoft.com/power-platform/alm/overview-alm)
- [Establish an ALM strategy for Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/guidance/alm)
- [Power Platform admin documentation](https://learn.microsoft.com/power-platform/admin/admin-documentation)
- [Microsoft Agent 365 documentation](https://learn.microsoft.com/microsoft-agent-365/)
- [Agent registry in the Microsoft 365 admin center](https://learn.microsoft.com/microsoft-365/admin/manage/agent-registry)
- [Agent owners, sponsors and managers](https://learn.microsoft.com/entra/agent-id/agent-owners-sponsors-managers)
- [Manage agents in Agent 365](https://learn.microsoft.com/microsoft-agent-365/admin/agent-actions)
- [Microsoft Purview for Agent 365](https://learn.microsoft.com/purview/ai-agent-365)
- [AI agent inventory in Microsoft Defender](https://learn.microsoft.com/defender-xdr/security-for-ai/ai-agent-inventory)
