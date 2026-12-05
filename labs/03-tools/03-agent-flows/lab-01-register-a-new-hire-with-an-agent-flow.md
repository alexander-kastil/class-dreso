# Register a New Hire in SharePoint with an Agent Flow

**Requirements & Setup:** [Billing plan](../../../setup/03-billing-plan-power-platform.md) · [SharePoint site](../../../setup/04-sharepoint-site.md) · [Permissions](../../../setup/permissions.md)

When HR hires someone, three things have to happen every time: the start date is fixed, the hire is recorded, and the onboarding tasks land with the people who prepare the first day. A language model guesses at calendar arithmetic and forgets steps; an agent flow runs the same steps in the same order every time. In this lab the HR agent collects the new hire's details in the chat and hands them to an agent flow that calculates the start date, writes the hire and five onboarding tasks to SharePoint, and returns a link to the record.

Duration: about 25 minutes.

## What you'll build

- Two SharePoint lists on the class site: `New Hires` for the record and `Onboarding Tasks` for the checklist.
- An agent flow named `Register new hire` that calculates the start date as the Monday on or after the end of the notice period, creates the record, loops over five onboarding tasks with due dates, and responds with the start date and the record's link.
- The flow added to the HR agent as a tool, filled by generative orchestration from a normal request.

## Prerequisites

- The HR agent, or any Standard agent with generative orchestration on. If you have none, create one: on **Home**, under **Explore what else is possible with agents**, select **Agent** with the **Standard** badge, and name it `HR Agent`.
- Member access to the class SharePoint site, which lets you create lists. The trainer gives you its URL.
- Add your initials to both list names (for example `New Hires AK`), because everyone in the class works on the same site.

## Task 1: Create the two lists

The flow writes to two lists: one item per hire, and one item per onboarding task that points back to the hire by name. The flow finds each column by the name you give it when you create the column, so type the names exactly as below, without spaces. Renaming a column later changes only its display name, not the name the flow uses.

**List schema**

`New Hires <initials>`, one item per hire:

| Column | Type | Settings | Filled by the flow with |
| --- | --- | --- | --- |
| `Title` | Single line of text | exists in every list, keep it | the new hire's full name |
| `Role` | Single line of text | none | the job title |
| `Department` | Single line of text | none | the department |
| `StartDate` | Date and time | **Include Time**: No (the default) | the Monday on or after the end of the notice period |
| `Status` | Choice | choices `Planned` and `Started`, default `Planned` | `Planned` |

`Onboarding Tasks <initials>`, one item per task:

| Column | Type | Settings | Filled by the flow with |
| --- | --- | --- | --- |
| `Title` | Single line of text | exists in every list, keep it | the task, for example Order laptop |
| `NewHire` | Single line of text | none | the new hire's full name |
| `DueDate` | Date and time | **Include Time**: No (the default) | the start date minus the task's lead time |

**Create the lists**

1. Open the class SharePoint site, select **New** > **List**, then **Create from blank** > **List**. Enter the name `New Hires` followed by your initials, for example `New Hires AK`, and select **Create**.
2. In the empty list, select **Add column** > **Text** > **Next** (the form then shows **Single line of text**), enter `Role` as the **Name**, and select **Save**.
3. Repeat step 2 for `Department`.
4. Select **Add column** > **Date and time** > **Next**, enter `StartDate`, check that **Include Time** is **No** (the default), and select **Save**.
5. Select **Add column** > **Choice** > **Next** and enter `Status`. The sample choices read `Choice 1`, `Choice 2` and `Choice 3`: select the first two and change them to `Planned` and `Started`, delete the third, set **Default value** to `Planned`, and select **Save**.
6. Go back to the site, create a second blank list named `Onboarding Tasks` followed by your initials, and add the column `NewHire` as **Single line of text** and the column `DueDate` as **Date and time** with **Include Time** left on **No**.

Expected: `New Hires <initials>` shows the columns Title, Role, Department, StartDate and Status, and `Onboarding Tasks <initials>` shows Title, NewHire and DueDate, both with no items yet.

## Task 2: Build the flow

The trigger **When an agent calls the flow** makes the flow callable by an agent, and each input's description is what the agent reads when it fills the input. Inputs left on the placeholder text get swapped, so every input gets a real description.

1. In Copilot Studio, go to **Workflows**, select **More create options** (the arrow next to **New workflow**) and select **Agent flows**.
2. Search for `agent calls` and add the **When an agent calls the flow** trigger; the search also lists two Power Virtual Agents triggers, so pick this one by name. Add four inputs with these names, types and descriptions. Each input's second field is its description and comes prefilled with **Please enter your input** or **Please enter a number**, and typing appends to it: select all of it, then type the description.

| Input | Type | Description |
| --- | --- | --- |
| `NewHireName` | Text | Full name of the new hire, for example Lena Gruber |
| `Role` | Text | Job title of the new hire, for example Data Analyst |
| `Department` | Text | Department the new hire joins, for example Finance |
| `NoticeWeeks` | Number | Notice period of the new hire in weeks |

3. Add **Get future time** (Date Time) with **Interval** set to the `NoticeWeeks` token and **Time unit** set to **Week** (type it if the list doesn't take your selection).
4. Add a **Compose** action, rename it to `Start date`, and set its input to this expression. It moves the date to the Monday on or after the end of the notice period:

```text
addDays(body('Get_future_time'), mod(sub(8, dayOfWeek(body('Get_future_time'))), 7), 'yyyy-MM-dd')
```

5. Add **Create item** (SharePoint). Set **Site Address** to the class site and **List Name** to your `New Hires` list, select **Show all** under **Advanced parameters** so the list's columns appear, then map **Title** to `NewHireName`, **Role** to `Role`, **Department** to `Department`, **StartDate** to the **Outputs** of `Start date`, and **Status Value** to `Planned`.
6. Add another **Compose** action, rename it to `Tasks`, and paste this array as its input:

```json
[
  { "task": "Order laptop", "daysBefore": 10 },
  { "task": "Create accounts", "daysBefore": 5 },
  { "task": "Prepare badge", "daysBefore": 3 },
  { "task": "Assign a buddy", "daysBefore": 3 },
  { "task": "Plan the first day", "daysBefore": 1 }
]
```

7. Add **Apply to each** over the **Outputs** of `Tasks` (after a save the token can read **Body**). Inside it, add **Create item** (SharePoint) on your `Onboarding Tasks` list; the designer names it **Create item 1**. Select **Show all** under **Advanced parameters**. Set **Title** and **DueDate** to the two expressions below, and **NewHire** to the `NewHireName` token:

```text
items('Apply_to_each')?['task']
```

```text
addDays(outputs('Start_date'), mul(-1, items('Apply_to_each')?['daysBefore']), 'yyyy-MM-dd')
```

After you add the **DueDate** expression, press Tab to move the focus out of the field. The designer drops an expression it still holds in an open field; open **Code view** and check that `DueDate` is in the action's `item`.

8. After the loop, add **Respond to the agent** (under **AI capabilities**) with three outputs: `StartDate` (Text) set to the **Outputs** of `Start date`, `RecordLink` (Text) set to the **Link to item** token of the first **Create item** (open **See more** in its token list to find it), and `TaskCount` (Number) set to this expression:

```text
length(outputs('Tasks'))
```

Press Tab after the last output and check in **Code view** that `TaskCount` is there.

9. Select **Save draft** first, because renaming reloads the last saved draft and discards unsaved edits. Then rename the flow to the name below, open **Flow checker**, fix any red cards, then select **Publish**:

```text
Register new hire
```

Expected: **Flow checker** shows no errors and the flow is published. Create the SharePoint connection when the designer asks for it.

## Task 3: Add the flow to the agent as a tool

The orchestrator knows the flow only by its name, its description and its input descriptions, so the description says what the flow does, what it needs and what it does not do.

1. Open the HR agent, go to **Tools**, select **Add a tool**, open the **Workflows** tab, search for `Register new hire` (listed as an agent flow), select it and select **Add and configure**.
2. The description is prefilled with the flow's name: select all of it, replace it with this text and select **Save**:

```text
Registers a new hire in SharePoint: calculates the start date as the Monday on or after the end of the notice period, creates the New Hires record and five onboarding tasks with due dates, and returns the start date and a link to the record. Needs the new hire's full name, role, department and notice period in weeks; ask for any value that is missing. Does not send mail or create accounts.
```

Expected: **Register new hire** appears in the agent's list of tools; its tool page shows the inputs `NewHireName`, `Role`, `Department` and `NoticeWeeks`.

## Task 4: Register a hire from the chat

1. Open the test pane and turn on **More (…)** > **Show activity map when testing**.
2. Send this message:

```text
Register Lena Gruber as a Data Analyst in Finance. She has a six week notice period.
```

3. Open your `New Hires` and `Onboarding Tasks` lists and refresh them.
4. Start a new test session and send a request with values missing:

```text
Register Tom Berger in Sales.
```

Expected: for the first message, the activity map shows **Register new hire** with each input holding the right value, and the agent answers with a Monday start date and the link to the record. `New Hires` holds Lena Gruber with status Planned, and `Onboarding Tasks` holds five items for her, due 10 to 1 days before her start date. Sent on Saturday 5 December 2026, six weeks' notice gives Monday 18 January 2027, with tasks due on 8, 13, 15, 15 and 17 January. For the second message, the agent asks for the missing values one at a time, the notice period and the role, before it calls the flow.

## Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| The flow isn't listed under **Flow** in **Add a tool** | The **Respond to the agent** action is missing or the flow isn't published | Add the action, run **Flow checker**, then **Publish** |
| The expression editor says **The expression is invalid** for an expression from this lab | The editor validates before the whole expression is typed | Select **Add**; the expression is stored, and **Flow checker** confirms it |
| The record shows the role as the name, or the department as the role | The trigger inputs still carry the placeholder description | Give every input its description from Task 2, publish, and test again |
| **Create item** fails with a 403 error | Your account isn't a member of the class site | Ask the trainer to add you as a member |
| Task due dates are empty | The **DueDate** expression was dropped because the field still had the focus when you moved on | Add it again, press Tab, and check **Code view** for `DueDate` |
| The run fails in the loop | The Compose action isn't named `Start date`, so `outputs('Start_date')` finds nothing | Rename the action or change the expression to its name |
| The agent registers the hire without asking for missing values | The tool description doesn't say to ask | Use the description from Task 3 |
