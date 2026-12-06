# Autonomous & Multi-Agent Copilot Studio Agents

These labs take the Standard agent from answering questions to acting on its own, delegating to other agents and reasoning through a hard decision. The theory and demos for each topic are in [demos/08-agents-in-depth](../../demos/04-agents-in-depth/readme.md).

| Lab | Deutsch | Focus | Minutes |
|-----|---------|-------|---------|
| [Create an Autonomous Agent](01-autonomous-agents/lab-01-create-an-autonomous-agent-standard.md) | [Einen Autonomous Agent erstellen](01-autonomous-agents/lab-01-create-an-autonomous-agent-standard-de.md) | The HR Agent triggered by SharePoint uploads, writing candidate records through the HR MCP server it already has | 40 |
| [Route Work from a Parent Agent to a Child Agent](03-multi-agent/lab-01-parent-and-child-agents-standard.md) | [Arbeit von einem Parent Agent an einen Child Agent routen](03-multi-agent/lab-01-parent-and-child-agents-standard-de.md) | A parent agent that connects the HR Agent for HR questions and routes basic IT questions to a child agent through generative orchestration | 15 |
| [Recommend a Supplier with a Deep Reasoning Agent](02-deep-reasoning/lab-01-supplier-recommendation-standard.md) (optional) | [Mit einem Deep Reasoning Agent einen Lieferanten empfehlen](02-deep-reasoning/lab-01-supplier-recommendation-standard-de.md) | Ten suppliers screened against a sourcing policy and an incident log, with the reason keyword on one instruction step and the deep reasoning node traced in the activity map | 20 |
| [Build an HR Market Researcher with a Toolbox in Microsoft Foundry](04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md) (optional) | | A Foundry prompt agent with web search and a toolbox that holds a code interpreter, in the class Foundry project; the setup is in [Foundry Project for the Foundry Agent Labs](../../setup/foundry-project.md) | 20 |
| [Connect the HR Market Researcher to the HR Agent](05-connect-foundry-agents/lab-01-connect-the-foundry-agent-to-the-hr-agent-standard.md) (optional) | | The Foundry agent published for its maker, connected to the HR Agent as a specialist, with market and policy questions traced in the activity map | 15 |
| Build a Customer Service Agent with Sub-Agents and Topic Skills (optional) | Einen Customer Service Agent mit Sub-Agents und Topic Skills bauen | Build a Customer Conversation agent whose primary agent routes to a menu specialist with a Generative skill on the food catalog and a catering specialist with a Topic skill and an email escalation, then open it on the demo website | 80 |
| **Total** | | | **190** |

![Chat, an event trigger and voice hand a request to generative orchestration, which plans across tools, knowledge, other agents, a deep reasoning model and agent flows: the parts these labs build.](../../demos/04-agents-in-depth/pptx/images/00-01-generative-orchestration.svg)

## More Practice on Microsoft Learn

- [Create your first autonomous agent](https://learn.microsoft.com/en-us/training/modules/autonomous-agent/exercise-create-your-first-autonomous-agent)
- [Use agent flows in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/use-agent-flows/)
