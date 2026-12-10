# Lab 05: Automate a Weekly Status Report

**Requirements & Setup:** [Cowork access](../../setup/07-cowork-tenant-setup.md)

> **Proposal: run this lab on a cheaper model.** In the Cowork model picker (**Model and generation settings**), choose **Sonnet 5.5** ("Efficient for everyday tasks") instead of **Auto**, and set the **Effort level** slider to **Light**, its leftmost stop, instead of **Medium (default)**. If your tenant has turned off Anthropic models, choose **GPT 5.5** instead.

In this lab you turn a recurring chore into a scheduled Cowork task. You are the Regional Manager for Northern Europe at Aurora Outdoor, and every Friday you write the same status report for your manager, Elena Varga, from the same sources. You teach Cowork the house format once as a custom skill, run it once by hand, and then put it on a schedule, while the email it prepares still waits for you.

The lab stands on its own: it needs a Cowork-ready account and the three files in the [lab-05-cowork-automation](lab-05-cowork-automation) folder, nothing from the other labs.

![On a timeline, the weekly-status-report skill runs once by hand with nothing sent, a Create recurring task? card schedules it for Weekly, Friday, 3:00 PM under Automations > Active, each Friday run leaves a one-page Word report and a Hi Elena email saved to drafts, and ... > Pause ends it.](../../demos/06-cowork/05-automation/_images/01-automation-overview.svg)

By the end of this lab you will:

- Map a house template to the sources that fill it each week
- Capture that recipe as a custom skill in OneDrive and confirm Cowork finds it
- Run the skill once and check the result before you trust it
- Put the skill on a weekly schedule and manage it on the **Automations** page
- See that a scheduled run prepares the email but never sends it on its own

## Prerequisites

- A Microsoft 365 account with a Microsoft 365 Copilot license and access to Cowork (a Copilot Credits spending policy that selects **Cowork** covers you)
- The lab files, downloaded to your computer:

| File | What it holds |
| --- | --- |
| [weekly-status-template.docx](lab-05-cowork-automation/weekly-status-template.docx) | The house status-report template: the section order and headings every report follows, with bracketed placeholders |
| [q3-sales-by-region.xlsx](lab-05-cowork-automation/q3-sales-by-region.xlsx) | Q3 revenue by country and category in EUR thousands, with Q2 and prior-year columns, plus a **Targets** sheet with target, actual, attainment and headcount per country |
| [q3-regional-notes.docx](lab-05-cowork-automation/q3-regional-notes.docx) | Your notes on what drove the numbers and what needs a decision |

> Each task and every scheduled run consumes Copilot Credits. Exercise 5 pauses the schedule so it stops running after the lab.

## Exercise 1: Map the house template

Before you automate anything, Cowork has to understand what a good report looks like and where its content comes from week to week.

### Step 1: Put the Q3 files in OneDrive

1. Open OneDrive on the web from the Microsoft 365 app launcher and go to **My files** > **Documents**.
2. Choose **Create or upload** > **Files upload** and upload `q3-sales-by-region.xlsx` and `q3-regional-notes.docx`.

**Expected result:** Both files are listed in your **Documents** folder, where Cowork can find them by name in Exercise 3.

### Step 2: Start a Cowork task with the template

1. Open [Microsoft 365 Copilot](https://copilot.cloud.microsoft/) and keep the **Home** tab selected at the top of the left navigation.
2. Select **New** and set the toggle in the message box to **Cowork**.
3. Select **+** > **Upload images and files** and pick `weekly-status-template.docx`.

**Expected result:** The template shows as a Word document chip above the message box.

### Step 3: Ask Cowork where each section comes from

With the template attached, send this prompt:

```text
Read weekly-status-template.docx. This is our house format for the weekly regional status report. For each section, tell me where that content would come from in a normal week: which of my emails, meetings, or figures would fill it. Flag any section that needs a judgement call rather than just pulling data.
```

**Expected result:** A source map that ties each template section to real sources: revenue versus target to the latest figures, such as the **Targets** sheet of `q3-sales-by-region.xlsx`, in progress and blockers to your notes or escalations in your inbox, and next week to your calendar. Highlights, Blockers, Next week and Asks are flagged as judgement sections, and Cowork says when no weekly feed sits behind the figures. If it only restates the headings, ask which section is hardest to fill automatically and why.

## Exercise 2: Capture the recipe as a custom skill

A `SKILL.md` file lets Cowork discover the recipe by name, so you never explain the format again. You write it once and store it in your OneDrive skills folder.

### Step 1: Create the skill in OneDrive

1. In OneDrive on the web, open **My files** > **Documents** > **Cowork** > **Skills**.
2. Choose **Create or upload** > **Folder** and name it `weekly-status-report`.
3. Open the new folder, choose **Create or upload** > **Markdown document**, replace all of the sample text with the block below and select **Save**.
4. Select the file name `Untitled` in the header and rename it to `SKILL`, so the file reads `SKILL.md`.

```text
---
name: weekly-status-report
description: Writes my Northern Europe weekly status report in the house format from my recent emails, meetings, and latest figures, then prepares it to send to my manager.
---

Produce the weekly regional status report for Northern Europe in the house format defined by weekly-status-template.docx.

Gather my sent emails, meetings, and the latest regional figures from the past seven days.

Fill every section of the template in order:
- Highlights: three to five outcome-led wins from the week.
- Revenue vs target: one line per country, actual versus target and the trend.
- In progress: initiatives underway, with status and owner.
- Blockers and risks: anything escalated or at risk, with the help needed.
- Next week: the top three priorities from my calendar and open work.
- Asks: specific decisions or support I need from leadership.

Keep the report to one page. Replace every bracketed placeholder. Save it as a Word document titled with the week ending date, then draft an email to Elena Varga with the report attached and hold it for my approval.
```

**Expected result:** `Documents/Cowork/Skills/weekly-status-report/SKILL.md` exists in your OneDrive.

### Step 2: Confirm Cowork finds the skill

1. Open **Plugins** in the left navigation of Microsoft 365 Copilot and select the **Cowork** tab. Cowork picks up a skill saved to OneDrive after a short sync, which took about six minutes in testing: reload the page until `weekly-status-report` appears under **Added**.
2. Select **New**, set the toggle to **Cowork**, type `/` in the message box and choose the **Skills** filter.

**Expected result:** `weekly-status-report` is listed under **Added** on the **Plugins** page, its page reads "Created by you", and `/weekly-status-report` appears under **Custom skills** in the new task. If Cowork still does not find it, check that the file is named exactly `SKILL.md` inside its own subfolder.

## Exercise 3: Run the skill once before you trust it

Never put a recipe on a schedule before you have seen it produce a good result once.

### Step 1: Run the skill by name

In a new Cowork task with the effort set to **Light**, send:

```text
Run my Weekly Regional Status Report skill for this week. Show me the finished report and the draft email before sending anything.
```

**Expected result:** Cowork loads the skill (the first step reads "Reviewed custom skill Weekly status report") and checks this week's sent mail, calendar and figures. In a class tenant it finds no weekly figures and no mailbox for Elena Varga, so it stops before writing anything and asks how to go ahead.

### Step 2: Point it at the Q3 material

Reply with:

```text
Build it from the Q3 material: q3-sales-by-region.xlsx and q3-regional-notes.docx in my OneDrive. Elena Varga has no mailbox in this tenant, so address the draft to me instead and hold it for my approval.
```

**Expected result:** A one-page Word report titled with the week ending date and marked as built from the Q3 sources, plus an email card that reads **Saved to drafts**: the draft starts "Hi Elena", is addressed to you, carries the report and waits in your Outlook Drafts folder. Cowork confirms "Nothing has been sent."

### Step 3: Check the report against the template

1. Open the Word document from the **Output** list in the **Workspace** panel and put it beside `weekly-status-template.docx`.
2. Read the Highlights and Asks sections closely, since those were the judgement calls flagged in Exercise 1.

**Expected result:** The sections are in the template's order, no bracketed placeholder is left and the report fits on one page. If a section is thin or a placeholder survived, refine the wording in `SKILL.md` and run the skill again before you move on.

## Exercise 4: Put the skill on a schedule

The recipe works, so take yourself out of the loop. A scheduled prompt runs the skill every week, while the send still waits for you.

### Step 1: Ask for a weekly schedule

1. In the same task, send:

```text
Schedule my Weekly Regional Status Report skill to run every Friday at 3 PM. Each week it should produce the report and prepare the email to Elena, then hold the send for my approval rather than sending on its own. Add this to my scheduled prompts.
```

2. Cowork answers with a **Create recurring task?** card. Check that **Repeat** reads **Weekly**, **Friday**, **3:00 PM**, and read the **Description**: it is the prompt every run receives, including where to address the draft.
3. Clear **Run once now** so the first run lands on Friday, then select **Schedule**.

**Expected result:** Cowork confirms the scheduled task and the date of its first run.

### Step 2: Find the task on the Automations page

1. Open **Automations** in the left navigation.
2. Open the task's **...** menu.

**Expected result:** The task is listed under **Active** with "Every week on Friday at 3:00 PM" and its next run, and its **...** menu offers **Edit**, **Run now**, **Pause** and **Delete**. Scheduling the run does not schedule the send: each run saves the email to your Drafts folder and never sends it on its own.

## Exercise 5: Pause the schedule

### Step 1: Stop the weekly runs

On the **Automations** page, open the task's **...** menu and select **Pause**.

**Expected result:** The task moves under **Paused**, its toggle switches off and no next run is shown. **Delete** in the same menu removes it for good.

## Summary

You turned a weekly report into a custom skill on a schedule. The skill holds the house format, the hand run proved it before you trusted it, and the scheduled prompt now produces the report every Friday while the email waits in your Drafts folder until you send it.

Read more in [Scheduled Prompts & Event-Driven Tasks](../../demos/06-cowork/05-automation/readme.md) and in [Creating Custom Skills with SKILL.md](../../demos/06-cowork/03-custom-skills/readme.md).

Continue with [Lab 06: Turn a Partner Meeting into a Follow-Up Package](lab-06-cowork-human-in-the-loop.md).
