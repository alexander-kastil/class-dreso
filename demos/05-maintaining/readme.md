# Publishing & Maintaining Copilot Studio Agents

Building an agent is only half the job; this module covers everything that happens after it works on your screen. You watch a published agent in production and trace a bad session to its cause, prove each fix with an evaluation, publish to the channels where people already work, give every stage its own environment, move the agent between them with solutions, pipelines and Git, and govern the whole agent estate in the Microsoft 365 admin center. Topics 1 to 5 cover Standard agents and Microsoft Copilot harness agents side by side; the last topic, advanced channels for Standard agents, is optional.

## Topics

| # | Topic | What you learn |
|---|-------|----------------|
| 1 | [Monitoring: Monitor Tab, Transcripts & Application Insights](01-monitoring/readme.md) | The Monitor tab of both harnesses, diagnosing from transcripts and the activity trace, turning session patterns into test cases, environment-level telemetry in Application Insights, and a value story from the numbers |
| 2 | [Agent Evaluation: Test Sets & Test Methods](02-evaluations/readme.md) | Test sets and their CSV template, the test methods, the user profile, reading a run and its activity, tracing a failing case to the component behind it, and the Evaluate tab of a Copilot harness agent |
| 3 | [Publishing, Environments & ALM](03-publishing-environments-alm/readme.md) | The publish action, authentication and the channels of each harness, the organization's catalog, environment types and strategy, what each harness needs from its environment, routing, environment groups and advanced connector policies, custom solutions, managed versus unmanaged, pipelines, Dataverse Git integration and the Copilot Studio CLI |
| 4 | [Agent 365: Agent Registry & Governance](04-agent-365/readme.md) | The Agents pages of the Microsoft 365 admin center: registry, requests and approvals, agent identity, the tools registry, automations, spend and the security integrations |
| 5 | [Agentic Building: Copilot Studio Plugins for Coding Agents](05-agentic-building/readme.md) | Authoring, validating, pushing and testing agents from Claude Code with the `copilot-studio` and `mcs-assistant` plugins, and migrating a Standard agent to the Microsoft Copilot harness |
| 6 | Using Advanced Channels: WhatsApp, Web & Direct Line (optional) | The demo and live website, web channel security, Direct Line for custom apps, and WhatsApp with its limits |

## The Lifecycle at a Glance

A healthy setup uses at least three environments: development where makers build, test where changes are validated, and production where agents reach real users. Solutions are the containers that carry an agent and its components between those environments, and Dataverse stores both the solutions and the deployment pipelines. Once an agent is live, its Monitor tab and evaluations decide what changes next, and the Microsoft 365 admin center decides who may use it.

![Development, test and production environments, each with Dataverse holding a solution that carries the agent and its components, linked by deployment pipelines and published to Microsoft channels such as Teams, Microsoft 365 Copilot and SharePoint. Numbered pills map the parts to topic 03.](pptx/images/00-02-module-lifecycle.svg)

## Links & Resources

- [Analytics overview](https://learn.microsoft.com/microsoft-copilot-studio/analytics-overview)
- [About agent evaluation](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-intro)
- [Application lifecycle management with Power Platform](https://learn.microsoft.com/power-platform/alm/overview-alm)
- [Establish an ALM strategy for Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/guidance/alm)
- [Power Platform admin documentation](https://learn.microsoft.com/power-platform/admin/admin-documentation)
- [Microsoft Agent 365 documentation](https://learn.microsoft.com/microsoft-agent-365/)
