# Extending Copilot Studio Agents with Tools

These labs give the Standard HR agent tools that act: a prompt, connector and flow tools, and a hosted REST API behind a custom connector. Two labs build on a Microsoft Copilot harness agent instead: the capstone Sales Account Assistant with its workflow, and hooks that guard the HR agent. The theory and demos for each topic are in [demos/06-tools](../../demos/03-tools/readme.md).

| Lab | Agent Type | German Version | Description | Minutes |
|-----|------------|----------------|-------------|---------|
| [Invoke Prompts from a Copilot Studio Agent](01-prompts/lab-01-build-a-prompt-tool-standard.md) | Standard | [Prompts aus einem Copilot Studio Agent aufrufen](01-prompts/lab-01-build-a-prompt-tool-standard-de.md) | A prompt built in prompt builder with typed inputs, called from the agent as a tool | 10 |
| [Define Tools with Power Platform Connectors](02-connectors/lab-01-connector-and-flow-tools-standard.md) | Standard | [Tools mit Power Platform Connectors definieren](02-connectors/lab-01-connector-and-flow-tools-standard-de.md) | Excel Online connector tools and a Power Automate flow tool for the HR agent, called from a topic and by generative orchestration | 15 |
| [Give the HR Agent Live SharePoint and Excel Data with Connector Tools](02-connectors/lab-02-sharepoint-and-excel-connector-tools-standard.md) | Standard | [Dem HR Agent live SharePoint- und Excel-Daten mit Connector Tools geben](02-connectors/lab-02-sharepoint-and-excel-connector-tools-standard-de.md) | SharePoint List folder and Excel List rows tools for the HR agent, with descriptions tuned until generative orchestration picks the right one | 25 |
| Answer and Record Job Openings in Dataverse | Standard | Job Openings in Dataverse beantworten und erfassen | A Dataverse table as knowledge for the HR agent, and a Dataverse connector tool that records a new row after the user confirms | 20 |
| [Call a Hosted REST API from an Agent](04-rest-api/lab-01-call-a-secured-rest-api-standard.md) (optional) | Standard | [Eine gehostete REST API aus einem Agent aufrufen](04-rest-api/lab-01-call-a-secured-rest-api-standard-de.md) | The HR API deployed for the class behind a custom connector, called from the agent; the API source is in [04-connectors-rest/hr-service](04-rest-api/hr-service) | 25 |
| [Run a Food Shop Back Office with Computer Use](05-computer-use/lab-01-run-the-food-shop-with-computer-use-standard.md) | Standard | [Das Back Office eines Food Shops mit Computer Use betreiben](05-computer-use/lab-01-run-the-food-shop-with-computer-use-standard-de.md) | Three computer use tools that read stock, change a dish on its edit page and check out an order in the class food shop; its source is in [src/food-shop](../../src/food-shop) and [src/food-catalog-service](../../src/food-catalog-service) | 65 |
| [Register a New Hire in SharePoint with an Agent Flow](03-agent-flows/lab-01-register-a-new-hire-with-an-agent-flow-standard.md) | Standard | | An agent flow that calculates a new hire's start date, writes the hire and five onboarding tasks to two SharePoint lists, and returns the record link, called by the HR agent as a tool | 25 |
| Build a Sales Account Assistant as a Microsoft Copilot Harness Agent | Microsoft Copilot harness | Einen Sales Account Assistant als Microsoft Copilot Harness Agent bauen | Capstone: build, ground, tool up, skill, and publish a Microsoft Copilot harness agent end to end; the starter files are in lab-01-sales-account-assistant | 30 |
| Guard the HR Agent with Hooks | Microsoft Copilot harness | Den HR Agent mit Hooks absichern | Give an agent on the hosted HR MCP server a Start hook that greets the signed-in user, a Pre tool use hook that blocks adding an employee, and a Post tool use hook that mails a record of every tool call | 30 |
| **Total** | | | | **245** |

![A Copilot Studio agent reaching the tool types of this module, each with what it reaches.](../../demos/03-tools/pptx/images/00-01-tool-types.svg)

## More Practice on Microsoft Learn

- [Use prompts to make your agent perform specific tasks](https://learn.microsoft.com/en-us/microsoft-copilot-studio/nlu-prompt-node)
- [Extend declarative agents with prompt tools in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/extend-declarative-agents-prompt-actions-copilot-studio/)
- [Extend declarative agents with connector tools in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/extend-declarative-agents-connector-actions-copilot-studio)
- [Using Dataverse and integrating data](https://learn.microsoft.com/en-us/training/modules/create-bots-power-virtual-agents-copilot/)
- [Configure the Store Operations agent in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/retail-configure-store-operations-copilot-studio/) (optional)
