# Check Permissions Beyond SharePoint Site Membership

Every class account holds the licenses from [Lizenzen und Postfach](01-lizenzen-und-postfach.md) and is a **Member** of the class team site from [SharePoint Team Site](04-sharepoint-site.md). This page lists, in class order, what a lab needs on top of that. Labs that are not in the table need nothing more than the Power Platform role below.

## Power Platform Role for Every Copilot Studio Lab

Every lab from Copilot Studio Basics to Publishing & Maintaining builds in a Power Platform environment. The account needs the **Environment Maker** security role there. [create-copilot-studio-users.ps1](scripts/create-copilot-studio-users.ps1) assigns it, and in an environment the script creates it also assigns **System Administrator**, **Basic User** and **System Customizer**.

## Labs That Need More

| Lab | Permissions required |
| --- | --- |
| 03-01-[Invoke Prompts from a Copilot Studio Agent](../labs/03-cs-tools/01-prompts/lab-01-build-a-prompt-tool.md) | Power Platform -> Environment Maker |
| 03-03-[Define Tools with Power Platform Connectors](../labs/03-cs-tools/03-connectors/lab-01-connector-and-flow-tools.md) | Power Platform -> Environment Maker<br>SharePoint -> DresoCopilotTraining Members |
| 03-04-[Give the HR Agent Live SharePoint and Excel Data with Connector Tools](../labs/03-cs-tools/03-connectors/lab-02-sharepoint-and-excel-connector-tools.md) | Power Platform -> Environment Maker<br>SharePoint -> Product Support Owners |
| 03-05-[Calculate a Start Date with an Agent Flow](../labs/03-cs-tools/04-agent-flows/lab-01-calculate-a-start-date-with-an-agent-flow.md) | Power Platform -> Environment Maker |
| 03-06-[Call a Hosted REST API from an Agent](../labs/03-cs-tools/05-rest-api/lab-01-call-a-secured-rest-api.md) | Power Platform -> Environment Maker |
| 03-07-[Run a Food Shop Back Office with Computer Use](../labs/03-cs-tools/06-computer-use/lab-01-run-the-food-shop-with-computer-use.md) | Power Platform -> Environment Maker |
| 03-08-[Give an Agent MCP Tools on the Hosted Server](../labs/03-cs-tools/07-mcp/01-own-mcp-server/lab-01-give-an-agent-mcp-tools.md) | Power Platform -> Environment Maker |
| 03-09-[Ground an Agent in the Hosted Foundry IQ Knowledge Base](../labs/03-cs-tools/07-mcp/05-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq.md) | Power Platform -> Environment Maker<br>Azure -> Search Index Data Reader on the class search service |
| 04-01-[Create an Autonomous Agent](../labs/04-cs-autonomous-agentic/01-autonomous-agents/lab-01-create-an-autonomous-agent.md) | Power Platform -> Environment Maker<br>SharePoint -> DresoCopilotTraining Members |
| 04-02-[Route Work from a Parent Agent to a Child Agent](../labs/04-cs-autonomous-agentic/03-multi-agent/lab-01-parent-and-child-agents.md) | Power Platform -> Environment Maker |
| 04-03-[Recommend a Supplier with a Deep Reasoning Agent](../labs/04-cs-autonomous-agentic/02-deep-reasoning/lab-01-supplier-recommendation.md) | Power Platform -> Environment Maker |
| 04-04-[Build an HR Market Researcher with a Toolbox in Microsoft Foundry](../labs/04-cs-autonomous-agentic/04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md) | Azure -> Foundry User on the class Foundry project |
| 04-05-[Connect the HR Market Researcher to the HR Agent](../labs/04-cs-autonomous-agentic/05-connect-foundry-agents/lab-01-connect-the-foundry-agent-to-the-hr-agent.md) | Power Platform -> Environment Maker<br>Azure -> Foundry User on the class Foundry project |
| 05-01-[Evaluate the HR Agent with a Test Set](../labs/05-cs-maintaining/04-evaluations/lab-01-evaluate-the-hr-agent.md) | Power Platform -> Environment Maker<br>SharePoint -> DresoCopilotTraining Members |
| 05-02-[Build and Migrate an Agent from the Terminal](../labs/05-cs-maintaining/05-agentic-building/lab-01-build-and-migrate-from-the-terminal.md) | Power Platform -> Environment Maker<br>Power Platform -> System Customizer<br>Entra ID -> Application Developer |
| 06-01-[Cowork Setup and Extensibility](../labs/06-cowork/lab-01-cowork-setup.md) | Entra ID -> Billing Administrator |
| 06-02-[Build Your First Cowork Skill](../labs/06-cowork/lab-02-cowork-skills.md) | None |
| 06-03-[Organize Work with Cowork Projects](../labs/06-cowork/lab-03-cowork-projects.md) | None |
| 06-04-[Build Your First Cowork Plugin](../labs/06-cowork/lab-04-cowork-plugins.md) | Entra ID -> AI Administrator |
