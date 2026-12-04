# Extending Copilot Studio Agents with Tools

These labs give the Standard HR agent tools that act: a prompt, connector and flow tools, a hosted REST API behind a custom connector, and an MCP server. The theory and demos for each topic are in [demos/04-cs-tools](../../demos/03-cs-tools/readme.md).

| Lab | Deutsch | Focus | Minutes |
|-----|---------|-------|---------|
| [Invoke Prompts from a Copilot Studio Agent](01-prompts/lab-01-build-a-prompt-tool.md) | [Prompts aus einem Copilot Studio Agent aufrufen](01-prompts/lab-01-build-a-prompt-tool-de.md) | A prompt built in prompt builder with typed inputs, called from the agent as a tool | 10 |
| [Define Tools with Power Platform Connectors](03-connectors/lab-01-connector-and-flow-tools.md) | [Tools mit Power Platform Connectors definieren](03-connectors/lab-01-connector-and-flow-tools-de.md) | Excel Online connector tools and a Power Automate flow tool for the HR agent, called from a topic and by generative orchestration | 15 |
| [Give the HR Agent Live SharePoint and Excel Data with Connector Tools](03-connectors/lab-02-sharepoint-and-excel-connector-tools.md) | [Dem HR Agent live SharePoint- und Excel-Daten mit Connector Tools geben](03-connectors/lab-02-sharepoint-and-excel-connector-tools-de.md) | SharePoint List folder and Excel List rows tools for the HR agent, with descriptions tuned until generative orchestration picks the right one | 25 |
| [Calculate a Start Date with an Agent Flow](04-agent-flows/lab-01-calculate-a-start-date-with-an-agent-flow.md) | [Ein Startdatum mit einem Agent Flow berechnen](04-agent-flows/lab-01-calculate-a-start-date-with-an-agent-flow-de.md) | An agent flow that calculates a new hire's earliest start date with a built-in date action, called by the HR agent as a tool | 15 |
| [Call a Hosted REST API from an Agent](05-rest-api/lab-01-call-a-secured-rest-api.md) (optional) | [Eine gehostete REST API aus einem Agent aufrufen](05-rest-api/lab-01-call-a-secured-rest-api-de.md) | The HR API deployed for the class behind a custom connector, called from the agent; the API source is in [05-rest-api/hr-service](05-rest-api/hr-service) | 25 |
| [Run a Food Shop Back Office with Computer Use](06-computer-use/lab-01-run-the-food-shop-with-computer-use.md) | [Das Back Office eines Food Shops mit Computer Use betreiben](06-computer-use/lab-01-run-the-food-shop-with-computer-use-de.md) | Three computer use tools that read stock, change a dish on its edit page and check out an order in the class food shop; its source is in [src/food-shop](../../src/food-shop) and [src/food-catalog-service](../../src/food-catalog-service) | 65 |
| [Give an Agent MCP Tools on the Hosted Server](07-mcp/lab-01-give-an-agent-mcp-tools.md) | [Einem Agent MCP Tools auf dem gehosteten Server geben](07-mcp/lab-01-give-an-agent-mcp-tools-de.md) | The HR MCP server deployed for the class registered as a tool, with every server tool discovered at runtime; its source is in [src/hr-mcp-server](../../src/hr-mcp-server) | 30 |
| [Manage a Software Project with the GitHub MCP Server](07-mcp/lab-02-manage-a-software-project-with-the-github-mcp-server.md) (optional) | [Ein Softwareprojekt mit dem GitHub MCP Server verwalten](07-mcp/lab-02-manage-a-software-project-with-the-github-mcp-server-de.md) | The remote GitHub MCP server registered with a per-user GitHub sign-in; the agent reads, creates, comments on and closes issues of a sample repository; the sample data and setup are in [07-mcp/github-mcp](07-mcp/github-mcp/requirements.md) | 45 |
| [Show MCP App Views from the Hosted Food Catalog](07-mcp/lab-03-show-mcp-app-views.md) | | The hosted Food Catalog MCP server connected to a Microsoft Copilot harness agent; the catalog table and the demand form open as views in the chat, and the agent calculates the order from a booked demand; no tool to install | 30 |
| **Total** | | | **260** |

![A Copilot Studio agent reaching the tool types of this module, each with what it reaches.](../../demos/03-cs-tools/pptx/images/00-01-tool-types.svg)

## More Practice on Microsoft Learn

- [Use prompts to make your agent perform specific tasks](https://learn.microsoft.com/en-us/microsoft-copilot-studio/nlu-prompt-node)
- [Extend declarative agents with prompt tools in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/extend-declarative-agents-prompt-actions-copilot-studio/)
- [Extend declarative agents with connector tools in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/extend-declarative-agents-connector-actions-copilot-studio)
- [Configure the Store Operations agent in Copilot Studio](https://learn.microsoft.com/en-us/training/modules/retail-configure-store-operations-copilot-studio/) (optional)
