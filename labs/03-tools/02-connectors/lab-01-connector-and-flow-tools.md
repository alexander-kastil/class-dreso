# Define Tools with Power Platform Connectors

**Requirements & Setup:** [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [SharePoint site](../../../setup/04-sharepoint-site.md) · [Permissions](../../../setup/permissions.md)

In this lab, you'll learn how to create Tools in Microsoft Copilot Studio. Tools are another core building block of an agent. With tools you can extend the capabilities of your agent by adding support for external Power Platform connectors (native or custom), external REST APIs, Power Automate flows, MCP (Model Context Protocol) servers, etc.


Tools can be created with a graphical designer. Once you have created a new Tool, you can also edit its definition with a low level code editor, in case you need to apply detailed fine tuning.

In this lab you will learn:

- How to create a tool to invoke a Power Platform connector
- How to create a tool to invoke a Power Automate flow
- How to invoke tools from topics

## Set up the HR Agent

This lab starts from a Standard agent named HR Agent with its description and instructions. If you built it in the Basics labs, for example in [Create Your First Copilot Studio Agent](../../02-standard-agents/01-standard-agents/lab-01-create-your-first-agent.md), open it from **Agents** and skip this section. Otherwise create it now:

1. Go to [Copilot Studio](https://copilotstudio.microsoft.com), on **Home**, under **Explore what else is possible with agents**, select **Agent** with the **Standard** badge.
2. In the **Name your agent** dialog, enter `HR Agent` and select **Create**.
3. Wait until the agent has finished setting up (the **Edit** commands stay disabled for about a minute). On the **Overview** tab, select **Edit** in the **Details** section, paste the following text into **Description** and select **Save**.

```txt
You help employees to find information about HR related policies
```

4. Select **Edit** in the **Instructions** section, paste the following instructions and select **Save**.

```txt
- Provide employees with clear, accurate information about HR policies and procedures.
- Guide users on career improvement strategies and help define personalized learning pathways.
- Emphasize and support team building, inclusion, and the growth mindset in all interactions.
- Maintain a professional tone in every response, ensuring respectful and helpful communication.
- Avoid speculation and only provide information based on available resources or knowledge sources.
- Do not answer questions unrelated to HR, career development, or learning pathways.
- Encourage users to explore training, development, and inclusive practices.
- Respond promptly and clearly to all user queries.
```

Expected: the **Overview** tab of HR Agent shows the description and the instructions.

## Exercise 1 : Creating tools in Microsoft Copilot Studio

In this exercise you are going to enhance the HR Agent to use Excel Online to retrieve a hypotethical list of candidates from an Excel spreadsheet stored in a SharePoint Online document library. Then you will add a tool to consume a Power Automate flow that can add new candidates to the same spreadsheet.

![The HR agent in Copilot Studio with two tools: List HR candidates reads Candidates_Table through Excel Online (Business), and the agent flow behind Insert new candidate for HR adds a row to the same table. Generative orchestration can call both tools; the topic Add a new candidate to Excel calls the insert tool.](_images/hr-agent-excel-tools-overview.svg)

### Step 1: Consuming a Power Platform connector

To create a new tool, in the upper side of the screen select the 1️⃣ **Tools** tab, then select 2️⃣ **+ Add a tool** to start creating a new tool.

![The interface of Microsoft Copilot Studio when creating a new tool. There is the **Tools** tab highlighted, with the **+ Add a tool** command.](_images/create-action-excel-connector-01.png)

A dialog window titled **Add tool** pops up allowing you to choose what kind of tool to create. By default, the **Popular** tab shows tools like those that allow you to interact with Excel Online content or other common services. 

![The interface of Microsoft Copilot Studio when creating a new tool. There is the list of "Featured" tools and the command "+ New tool" to create a new tool.](_images/create-action-excel-connector-02a.png)

You can also create a new tool from scratch with the **Add new** tiles **Computer use**, **Workflows**, **Prompt** and **MCP**; **See more** adds **REST API** and **Custom connector**. The options are:

- Prompt: allows consuming an AI tool built using a prompt written in natural language.
- Workflows: allows consuming a Power Automate agent flow (see [Step 3](#step-3-consuming-an-agent-flow)).
- Computer use: to allow your agent to directly use web and desktop apps.
- Custom connector: allows consuming a Power Platform custom connector.
- REST API: allows consuming an external REST API. You can find additional details [here](https://learn.microsoft.com/en-us/microsoft-copilot-studio/agent-extend-action-rest-api).
- Model Context Protocol: to consume tools from an external Model Context Protocol (MCP) server.

![The dialog to create a new tool with the available options: Prompt, Agent flow, Custom connector, REST API, Model Context Protocol. There is also a "Back" command to go back to the Featured tools.](_images/create-action-excel-connector-02.png)

If you don't find the option you are looking for in the list of popular items, simply switch to the **All** group and search by text what you are looking for.

To complete the current step, choose the tool **Excel** (the Excel Online (Business) connector) and then select **List rows present in a table**. If no connection is preselected, open the **Connection** dropdown, select **Create new connection** and then **Create**. A **Connect to Excel Online (Business)** dialog asks for an optional **Display name**, and then an account picker opens.

![The dialog to connect to the target Power Platform connector with details about the connection, if any, or a button to create a new connection. There is also a back button to start over.](_images/create-action-excel-connector-03.png)

You will need to login with your account and to allow access to Excel Online (Business). Once the connection is configured, select **Add and configure** to add the tool and open its settings.

![The dialog to add the actual tool to the agent. There are commands to **Add to agent** or **Add and configure** the tool. There is also a back button to start over.](_images/create-action-excel-connector-03b.png)

Next, you get a page to configure the actual tool. You need to provide:

- Name: simply a descriptive name for the tools.
- Description: a description in natural language that will be used by generative orchestration to determine when to use your tool. 
- Inputs: to define the input arguments for the tool, if any.
- Completion: defines how the tool handles the request and response to the user.

Before configuring the tool, you need to prepare the Excel spreadsheet with the list of candidates.
Download a sample Excel file by selecting this [link](https://github.com/alexander-kastil/class-dreso/blob/master/src/assets/candidates/Sample-list-of-candidates.xlsx?raw=true).

The whole class shares one library and this lab writes rows into the file, so rename it with your first name as prefix, for example `Anna-Sample-list-of-candidates.xlsx`. If you already uploaded your prefixed copy in [Publish the HR Agent to Teams and Microsoft 365 Copilot](../../02-standard-agents/06-publishing/lab-01-publish-to-teams-and-copilot.md), reuse it. Otherwise upload it to the **Documents** library of the class site [DresoCopilotTraining](https://dreso.sharepoint.com/sites/DresoCopilotTraining). The document was generated by Microsoft 365 Copilot for the sake of having a hypothetical list of candidates.

- The url of the site: `https://dreso.sharepoint.com/sites/DresoCopilotTraining/`.
- The name of the document library: `Documents`
- The name of your file. For example: `Anna-Sample-list-of-candidates.xlsx`

Now go back to Microsoft Copilot Studio and finalize the tool configuration.

![The dialog to configure the tool with the Name, description, inputs, and completion.](_images/create-action-excel-connector-04.png)

Use the following settings:

- Name: List HR candidates
- Description: List candidates for an HR role

Then select **Inputs** in the sections on the left and start configuring the input arguments.
By default, all the mandatory input arguments have been configured so that their value will be `Dynamically fill with AI` as you can notice in the **Fill using** column of each input argument.

![The tab to configure the input arguments of the tool. There is a list of arguments with specific settings for each of them and with "Fill as" with value "Dynamically fill with AI".](_images/create-action-excel-connector-05.png)

**Location**, **Document Library** and **File** already default to `Custom value`; only **Table** starts as `Dynamically fill with AI`. Select its **Fill using** setting and switch it to `Custom value` too, so that all of the input arguments have static values.

Use the following static values:

- Location: pick the class site from the list, shown as **SharePoint Site - DresoCopilotTraining**.
- Document Library: `Documents`.
- File: provide the name of your prefixed Excel file. For example: `Anna-Sample-list-of-candidates.xlsx`. If you pick the file with the file browser, the field shows the file's id instead of its name.
- Table: `Candidates_Table`

You can browse the sites, libraries, files, and tables through the native UI of Microsoft Copilot Studio.

![The tab to configure the input arguments of the tool. There is a list of arguments with specific settings for each of them.](_images/create-action-excel-connector-06.png)

Now select the **Save** button in the upper right corner of the screen to save the updated tool.

> **Note:** If the first **Save** shows **An unexpected error occurred while saving the tool** and the spinner keeps turning, reload the page. The inputs are saved; enter the name and description again if they were lost and select **Save** once more.

### Step 2: Testing the new tool

You are now ready to publish the updated agent and to play with it in the integrated test panel.

Since the agent uses generative orchestration, it is really easy to invoke the just created tool simply providing to the agent a prompt like the following one:

```txt
Show me the list of candidates for an HR role
```

Something really nice of Copilot Studio when using the generative orchestration and invoking prompts within the test panel is that by default you get an Activity map to investigate how the orchestrator works. In the following screenshot you can see the Activity map for the prompt suggested before. The orchestrator indentifies the user's intent, based on the prompt, and triggers the tool that you created in Step 1. You can also validate the manually defined input arguments.

Since the Power Platform connector requires a valid connection in place, the test panel can show a **Connect to continue** card with **Allow** and **Cancel** before the agent consumes the external data source. If it appears, select **Allow**.

![The agent serving the suggested prompt. There is the Activity map in the main body of the page, with all the manually defined input arguments. There is also, in the test panel a prompt to connect to the external connector.](_images/create-action-excel-connector-09.png)

With the connection from Step 1 already in place, **Allow** runs the tool right away and no new browser tab opens.

![The test panel with the output of the tool showing a list of candidates retrieved from the Excel spreadsheet.](_images/create-action-excel-connector-10.png)

Well done, so far! You can now move to the next step.

### Step 3: Consuming an Agent flow

In this step you are going to create a tool to consume a Power Automate flow. Let's say that you want to add new candidates to the Excel spreadsheet, based on the user's input. You can simply create a tool that invokes an external Power Automate flow, which adds a new row to the table in the Excel spreadsheet.

To create such a tool, in the upper side of the screen select the **Tools** tab, then select **+ Add a tool** to start creating a new tool. This time, select the **Add new Workflows** tile. A new page will be opened, navigating to a the **Agent flows** designer and rendering a new flow.

![The initial design of the Agent flow to define a custom tool for an agent. There is a trigger action with name "When an agent calls the flow" and there is a closing action with name "Respond to the agent".](_images/create-action-flow-connector-01.png)

The flow has an initial triggering action with name `When an agent calls the flow` and a final action with name `Respond to the agent`. The overall idea is that you can define your own business process between these two flow actions and the Copilot Studio tool will trigger the business process for you, eventually providing one or more input arguments and providing a response back to the agent. Select the first action to edit it: the trigger expands inline, and **Open panel** on an action shows its parameters and its code view. You can configure a set of input arguments for the flow, so that Copilot Studio will be able to feed the flow through the action upon activation.

![The properties of the trigger action with four input arguments for firstname, lastname, role, and expertise. There is also the list of supported type for input arguments.](_images/create-action-flow-connector-02.png)

For the sake of being able to add new candidates, add four input parameters to the trigger one by one with **Add an input** > **Text**. Each new input arrives named **Text**, **Text 1**, **Text 2** and so on: overwrite that first field with the name below, and give each one a description in the second field, such as `The candidate's first name`, so that the agent fills the right value into each input:

| Name | Type | Description |
| --- | --- | --- |
| `Firstname` | Text | The candidate's first name |
| `Lastname` | Text | The candidate's last name |
| `Role` | Text | The candidate's role |
| `Expertise` | Text | The candidate's expertise |

> **Note:** Name the inputs before you add the flow to the agent. Renaming them afterwards empties the tool's **Inputs**; remove the tool and add the flow again from **Workflows**.

Now add, between the two pre-created actions, a new action of type **Add a row into a table** from the **Excel Online (Business)** connector.
Configure the new flow action in order to target the Excel spreadsheet with the list of candidates. Map the column fields of the row, under **Advanced parameters** > **Show all**, to the actual input parameters defined in the triggering action invoked by Copilot. Each column takes the trigger input of the same name as a token. Behind the names, the designer keys the inputs `text`, `text_1`, `text_2` and `text_3` in the order you added them, so in a column field you can also type `/`, select **Insert expression** and enter the key:

| Column | Expression |
| --- | --- |
| Firstname | `triggerBody()?['text']` |
| Lastname | `triggerBody()?['text_1']` |
| Role | `triggerBody()?['text_2']` |
| Expertise | `triggerBody()?['text_3']` |


You can rename the action to `Add new candidate row`, as in the screenshot below; the rename did not persist in the current designer, and the flow works the same under the default name **Add a row into a table**. In the following screenshot you can see how the action is configured.

![The properties of the flow action to add a new row to the Excel spreadsheet table. There are the coordinates of the target file and the column fields mapping to the input argument of the triggering action invoked by Copilot.](_images/create-action-flow-connector-03.png)

Now select the final action `Respond to the agent`, edit its properties and add an output parameter with **Add an output** > **Text** with name `Result`. Set the value of the output parameter to a formula that renders a message like the following one, and press **Tab** after you enter it, because **Save draft** drops a value that still has the focus:

```text
The candidate @{triggerBody()?['text']} @{triggerBody()?['text_1']} was inserted into the HR Excel spreadsheet as @{triggerBody()?['text_2']} with expertise @{triggerBody()?['text_3']}.
```

![The properties of the flow action `Respond to the agent`. There is an output parameter with a calculated value based on the input parameters provided and confirming that the candidate was inserted into the target list.](_images/create-action-flow-connector-04.png)

Now **Save draft**, update the name of the flow in the **Overview** tab with **Details** > **Edit** (after the first save the flow is still named **Untitled**, and its trigger is named `manual`).

You can use a name like for example `Insert new candidate for HR`. Publish the flow and go back to the agent where you were editing the tool. Open again the dialog window to add a new tool, select **Workflows** as the filter and you will be able to see the new Agent flow that you just created. If not, try searching for its name.

![The list of tools with the new flow available in the group of **Workflows** items.](_images/create-action-flow-connector-05.png)

Select the new tool, in the next dialog window select **Add and configure** to configure its settings as like as you did in Step 1, and play with it. For example, use the following settings:

- Name: Insert new candidate for HR
- Description: Insert new candidate into the Excel spreadsheet for HR

Select the **Save** button and the new tool based on the Agent flow will be ready. If the save shows the unexpected error from Step 1, reload the page the same way.
Now let's trigger the tool with a prompt like the following one:

```txt
Insert a new candidate into the Excel spreadsheet of HR. The candidate firstname is John, 
the lastname is White, the role is "HR Administrator", and the expertise is "Compliance".
```

As like as it was with the previous Step, the first time you use the tool you need to connect to Excel Online in order to consume the connector. If that is the case, select **Allow** on the **Connect to continue** card to execute the actual tool.

![The Activity map while invoking the new tool. The agent is prompting the user to connect and then retry invoking the tool.](_images/create-action-flow-connector-06.png)

After the execution of the tool, you will see the agent replying back to you with the response message that you defined in the Power Automate flow. Moreover, the new candidate will be added to the table in the Excel spreadsheet.

> **Tip:** To learn more about Agent Flows in Microsoft Copilot Studio, you can refer to [Agent Academy - Recruit - Mission 09: Add an agent flow to your Topic for automation](https://microsoft.github.io/agent-academy/recruit/09-add-an-agent-flow/).

## Exercise 2 : Invoking tools from within a topic

In this exercise you are going to consume the tool that you just defined from within a topic.

### Step 1: Invoking a tool from a topic

First of all, create a new topic from blank, give it name `Add a new candidate to Excel`, and follow the same steps defined in [Exercise 1 of Collect Input with Adaptive Cards](../../02-standard-agents/05-adaptive-cards/lab-01-collect-input-with-adaptive-cards.md#exercise-1--using-adaptive-cards).

The triggering description can be something like the following:

```txt
This topic helps users to insert new candidates in the Excel spreadsheet of HR.
Triggering sentences can be: add a new a new row to the persistence storage.
```

For the sake of simplicy, we are not going to cover all of the steps here. However, you can simply refer to [Collect Input with Adaptive Cards](../../02-standard-agents/05-adaptive-cards/lab-01-collect-input-with-adaptive-cards.md) for additional details. 

Here follows the JSON of the adaptive card that you can use to collect the input arguments about the candidate through an action of type **Ask with adaptive card**.

```json
{
    "type": "AdaptiveCard",
    "body": [
        {
            "type": "TextBlock",
            "size": "Medium",
            "weight": "Bolder",
            "text": "New HR Candidate Information"
        },
        {
            "type": "Input.Text",
            "id": "firstname",
            "placeholder": "First Name"
        },
        {
            "type": "Input.Text",
            "id": "lastname",
            "placeholder": "Last Name"
        },
        {
            "type": "Input.Text",
            "id": "current_role",
            "placeholder": "Current Role"
        },
        {
            "type": "Input.Text",
            "id": "expertise",
            "placeholder": "Expertise"
        }
    ],
    "actions": [
        {
            "type": "Action.Submit",
            "title": "Submit"
        }
    ],
    "$schema": "http://adaptivecards.io/schemas/adaptive-card.json",
    "version": "1.5"
}
```

Then add a new tool from the group **Add a tool**, select the tab **Tool**, and select the tool that you just created in [Exercise 1 - Step 3](#step-3-consuming-an-agent-flow).

![The topic designer while adding a new tool from the current agent. There is the list of all the tools defined in the agent, available under the group **Add a tool**.](_images/use-action-in-topic-01.png)

Now you need to map the input arguments of the tool with the variables collected by the user via the adaptive card.

![The tool configuration when setting the values for the input arguments expected by the tool definition. There is a "+ Set value" command and a list of input (text, text_1, text_2, and text_3) mapping to the actual input arguments of the Agent flow.](_images/use-action-in-topic-02a.png)

The tool node starts with **Inputs (0)**. Select **Set value** once per input argument, then **Select variable** for each, as follows:

- text: represents the first name
- text_1: represents the last name
- text_2: represents the current role
- text_3: represents the expertise

![Each candidate value passes through three names: the adaptive card ids firstname, lastname, current_role and expertise feed the tool inputs text, text_1, text_2 and text_3, which reach the flow inputs Firstname, Lastname, Role and Expertise.](_images/topic-to-flow-input-mapping.svg)

Then, using data binding in Copilot Studio, configure every input argument to the corresponding topic level variables, collected by the user through the **Ask with adaptive card** action.
At the end, the tool action will look like in the following image.

![The tool and all of its input arguments configured to match the corresponding topic variables with values collected by the user through an adaptive card.](_images/use-action-in-topic-02b.png)

Add an action to **End current topic** and save it.

Now, disable any other custom topic of the agent in the **Enabled** column, such as **Goodbye**, **Greeting**, **Start Over** and **Thank you** on a new agent or the topics of the Basics labs (one switch at a time: wait until each switch has changed, because fast clicks are ignored), and invoke the new topic to insert a new candidate row into the Excel spreadsheet using the following prompt:

```txt
Add a new a new row to the persistence storage
```

Fill the adaptive card and submit the request. The tool will be triggered via the topic and you will have yet another new candidate in the Excel spreadsheet. The topic has no message node, so the chat shows no reply: the activity map shows the run as **Completed**, and the new row in the spreadsheet is the result.

![The interaction with the topic to create a new candidate row in the Excel spreadsheet and the update table in Excel.](_images/use-action-in-topic-02.png)

Now your agent supports tools. In the next lab you will learn how to use Copilot Studio to create Declarative Agents for Microsoft 365 Copilot Chat.

Continue with [Call a Hosted REST API from an Agent](../04-rest-api/lab-01-call-a-secured-rest-api-standard.md).
