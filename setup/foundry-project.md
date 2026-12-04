# Foundry Project for the Foundry Agent Labs

The optional labs [Build an HR Market Researcher with a Toolbox in Microsoft Foundry](../labs/04-cs-autonomous-agentic/04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md) and [Connect the HR Market Researcher to the HR Agent](../labs/04-cs-autonomous-agentic/05-connect-foundry-agents/lab-01-connect-the-foundry-agent-to-the-hr-agent.md) build in one shared Microsoft Foundry project. Participants work only in the Foundry portal and in Copilot Studio; nothing runs on their machines.

## What to Build

| Item | Value |
| --- | --- |
| Foundry resource and project | A project in the [Foundry portal](https://ai.azure.com) with the **New Foundry** toggle on, in a region where web search and code interpreter are available |
| Model deployment | `gpt-5-mini`, from **Build** > **Models** > **Deploy** > **Deploy a base model** |
| Role for the class accounts | **Foundry User** at project scope, assigned to a security group that holds every class account |

## Steps

1. Create the Foundry resource and the project, or reuse an existing project for the class.
2. Deploy `gpt-5-mini` in the project.
3. In the Azure portal, open the project, select **Access control (IAM)**, and assign **Foundry User** to the class security group. The role covers creating, managing and invoking agents and creating toolbox versions, and it lets the same accounts connect the agents from Copilot Studio.
4. Copy the project endpoint from the project's **Overview** page, in the form `https://<resource>.services.ai.azure.com/api/projects/<project>`, and share it with the participants.

Learn also asks for the **Foundry User** role on the agent's own identity when a prompt agent uses a toolbox. If a participant's toolbox call returns 403, assign the role to that agent's identity.

## Check

Sign in to the Foundry portal with one class account, create a prompt agent with **Web search**, and ask it a salary question. Then publish it with **Publish** > **Teams and Microsoft Copilot** and the scope **Just you**, and add it in Copilot Studio on a Standard agent's **Agents** page under **Microsoft Foundry** with the project endpoint and the agent name as **Agent Id**.

## Cost

Model calls and code interpreter sessions bill to the Azure subscription. Web search costs extra beyond model usage, and its queries leave the Azure compliance boundary. Delete the participants' agents and toolboxes after the class.
