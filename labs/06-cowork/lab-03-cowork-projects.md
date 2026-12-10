# Lab 03: Organize Work with Cowork Projects

**Requirements & Setup:** [Cowork access](../../setup/07-cowork-tenant-setup.md)

> **Proposal: run this lab on a cheaper model.** In the Cowork model picker (**Model and generation settings**), choose **Sonnet 5.5** ("Efficient for everyday tasks") instead of **Auto**, and set the **Effort level** slider to **Light**, its leftmost stop, instead of **Medium (default)**. If your tenant has turned off Anthropic models, choose **GPT 5.5** instead.

In this lab you run a piece of work that spans several Cowork tasks as one project. You are the operations lead at Grey Logistics, and the new Vienna Hub warehouse opens on 07 Dec 2026. Every status brief and decision memo for the launch goes to the same leadership board, uses the same terms and follows the same one-page format, so you set that up once in a project instead of repeating it in every prompt.

The lab stands on its own: it needs a Cowork-ready account and the three files in the [lab-03-cowork-projects](lab-03-cowork-projects) folder, nothing from the other labs.

![A Q3 Close project holds its instructions, the Recent tasks, the Outputs files and the Project context; a new task started from the project page inherits the instructions and the available context, and its file lands in Outputs.](../../demos/06-cowork/pptx/images/04-01-what-a-project-holds.svg)

By the end of this lab you will:

- Create a project and give it a rules file that every task inside it follows
- Start tasks from the project page and find their files under **Outputs**
- Bring an existing chat into the project and take a task out again
- See that the project's rules stop at the project's edge
- Rename, archive and restore the project

## Prerequisites

- A Microsoft 365 account with a Microsoft 365 Copilot license and access to Cowork (a Copilot Credits spending policy that selects **Cowork** covers you)
- The lab files, downloaded to your computer:

| File | What it holds |
| --- | --- |
| [vienna-hub-launch-plan.xlsx](lab-03-cowork-projects/vienna-hub-launch-plan.xlsx) | Sheet **Milestones**: seven launch milestones with owner, due date, status and notes. Sheet **Budget**: six line items, planned and actual to date in EUR thousands |
| [carrier-notes.docx](lab-03-cowork-projects/carrier-notes.docx) | Procurement's notes on the three carriers, the open risks and the decision the board has to make |
| [vienna-hub-project-rules.docx](lab-03-cowork-projects/vienna-hub-project-rules.docx) | The four rules of the launch: audience, site name, money and date format, document shape |

> Each task in this lab consumes Copilot Credits. The lab runs five short tasks.

## Exercise 1: Create the Vienna Hub Launch project

A project groups the tasks of one piece of work. Create it before the first task, so every task of the launch belongs to it from its first message.

### Step 1: Open Cowork

Open [Microsoft 365 Copilot Cowork](https://copilot.cloud.microsoft/cowork). Keep the **Home** tab selected at the top of the left navigation. Projects work in Chat and in Cowork; this lab runs its tasks in Cowork, which you pick with the **Chat** / **Cowork** toggle in the message box.

**Expected result:** The Cowork start page is open, and the left navigation shows a **Projects** heading; with no projects yet, the link **Add project here** sits under it.

### Step 2: Create the project

1. In the left navigation, hover the **Projects** heading and select the **+** that appears (tooltip **New project**). With no projects yet, **Add project here** opens the same dialog.
2. In the **New project** dialog, enter `Vienna Hub Launch` as the **Project name**.
3. Choose a color from the color row.
4. Select **Create**.

**Expected result:** Copilot opens the new project. Its page shows the **Ask about this project** input with a **Chat** / **Cowork** toggle and the tabs **Recent**, **Outputs** and **Project context**; **Recent** reads "No chats or tasks yet", and **Vienna Hub Launch** is listed under **Projects** in the left navigation.

## Exercise 2: Give the project its rules

The project's rules hold what every task of this piece of work must respect: the audience, the terms, the format. They travel as a file in the project's context, and Cowork reads that file at the start of every task inside the project. Microsoft Learn still documents an **Edit instructions** entry for projects, but the project's **...** menu no longer shows one (checked on 2026-12-10).

### Step 1: Add the rules file

1. On the project page, open the **Project context** tab, which reads "No context yet" while it is empty.
2. Select **Upload files** (or **Add to project context**, the **+**) and pick `vienna-hub-project-rules.docx`. The file holds these four rules:

```text
This project is the Grey Logistics Vienna Hub launch. Every document goes to the Grey Logistics leadership board.
Call the site "Vienna Hub", never "Vienna warehouse" or "the new site".
Report money in EUR thousands and dates as DD Mon YYYY, for example 07 Dec 2026.
Keep every document to one page, lead with the decision the board has to make, and end with a section titled "Open risks".
```

**Expected result:** **Project context** lists `vienna-hub-project-rules.docx` with the subtitle "File · Now".

## Exercise 3: Run the first task from the project

A task you start on the project page belongs to the project and reads its rules file and the other context available to it.

### Step 1: Ask for the launch status brief

1. On the **Vienna Hub Launch** project page, set the toggle in **Ask about this project** to **Cowork**, then select **+** in the input, choose **Upload images and files**, and pick `vienna-hub-launch-plan.xlsx`.
2. Send this prompt:

```text
Read vienna-hub-launch-plan.xlsx and write the weekly launch status brief as a Word document named vienna-hub-status-brief.docx. Cover every milestone that is at risk with its owner and due date, and compare planned and actual spend for each budget line.
```

**Expected result:** Cowork first checks the project settings and reads `vienna-hub-project-rules.docx` ("The project has a rules document; let me read it before building"), then reads both sheets, names the task along the lines of "Vienna Hub Weekly Launch Status Brief" and creates `vienna-hub-status-brief.docx`. The prompt does not mention the board, the naming or the format, yet the brief follows the project's rules: it opens with a "Decision for the board" section, calls the site "Vienna Hub", gives money in EUR thousands (the warehouse management system line at 291 against 260 planned), writes dates such as 20 Nov 2026, fits one page and ends with **Open risks**.

### Step 2: Find the task and its file in the project

1. Return to the project page by selecting **Vienna Hub Launch** under **Projects** in the left navigation.
2. Look at the **Recent**, **Outputs** and **Project context** tabs.

**Expected result:** **Recent** lists the status brief task with a `vienna-hub-status-brief.docx` chip. **Outputs** shows the file as a thumbnail, with a list view and a search; selecting it opens the document. **Project context** lists the rules file and `vienna-hub-launch-plan.xlsx`, the file you uploaded in the task, with the subtitle "From Vienna Hub Weekly Launch Status Brief".

## Exercise 4: Grow the project

A project collects more than one task. Add a second task from the project page, then bring in a chat that started outside the project.

### Step 1: Write the carrier decision memo

1. On the project page, start a new request with the toggle on **Cowork**: select **+** > **Upload images and files** and pick `carrier-notes.docx`.
2. Send this prompt:

```text
Read carrier-notes.docx and write a decision memo for the Pannonia Express question as a Word document named vienna-hub-carrier-decision.docx. Set out both options, the cost of each and what happens on opening day if no decision is made by the deadline.
```

**Expected result:** `vienna-hub-carrier-decision.docx` opens with a "Decision required" section: approve the Pannonia Express rate, 9 percent above budget, or switch the eastern runs to the AlpenLink Transport fallback with 30 percent more capacity, by the 20 Nov 2026 deadline, with the two options side by side in a table. It again follows the project's rules without being told: one page, "Vienna Hub", an **Open risks** section that names the scanner firmware and the A4 winter restrictions. Back on the project page, **Recent** lists two tasks, **Outputs** lists both files and **Project context** the rules file and both uploaded files.

### Step 2: Start a chat outside the project

1. Select **New** in the left navigation, outside the project, so the task belongs to no project, and set the toggle in the message box to **Cowork**.
2. Send this prompt:

```text
List five questions a logistics operations lead should ask a regional freight carrier before signing a one-year contract.
```

**Expected result:** Cowork answers with five questions in a new task, named along the lines of "Freight Carrier Contract Due Diligence Questions". The task shows under **Recent** in the left navigation, but not inside **Vienna Hub Launch**.

### Step 3: Add the chat to the project

1. Open the **Vienna Hub Launch** project.
2. On the **Recent** tab, select the **+** beside the search icon (tooltip **Add existing chats**). An empty project shows the link **Add existing chats** under "No chats or tasks yet" instead.
3. In the **Add chats to Vienna Hub Launch** dialog, find the carrier questions chat with **Search chats and tasks** if needed, select it (the counter moves from "0 selected" to "1 selected") and select **Add**.

**Expected result:** The carrier questions chat appears in the project's **Recent** tab beside the two earlier tasks and leaves the **Recent** list in the left navigation. A chat that already belongs to another project would not be selectable in the dialog.

### Step 4: Take the chat out again

1. In the project's **Recent** tab, open the **...** menu of the carrier questions chat (**Rename**, **Remove from project**, **Delete**).
2. Select **Remove from project**. It applies at once, without a confirmation.

**Expected result:** The chat leaves the project's **Recent** tab. Its conversation is not deleted: it is back under **Recent** in the left navigation.

## Exercise 5: See where the rules stop

The rules file belongs to the project's context. The same request outside the project never sees it and gets only your personal instructions.

### Step 1: Run the status brief outside the project

1. Select **New** in the left navigation, outside the project, and set the toggle in the message box to **Cowork**.
2. Select **+** > **Upload images and files** and pick `vienna-hub-launch-plan.xlsx`.
3. Send the same prompt as in Exercise 3:

```text
Read vienna-hub-launch-plan.xlsx and write the weekly launch status brief as a Word document named vienna-hub-status-brief.docx. Cover every milestone that is at risk with its owner and due date, and compare planned and actual spend for each budget line.
```

**Expected result:** Cowork writes a brief from the same data, but nothing tells it about the board, the one-page limit or the **Open risks** section, so it follows its own defaults. In the test run it opened with "Summary", wrote dates as "7 December 2026", ran to two pages and ended with "Next steps", without **Open risks**. Put the two documents side by side: only the one from the project leads with the board decision. The new file does not appear under **Outputs** of **Vienna Hub Launch**.

## Exercise 6: Tidy up the project

### Step 1: Rename the project and change its color

1. Open the project, open **More actions** and select **Edit project**.
2. Change the name to `Vienna Hub Launch 2026`, pick another color and select **Save**.

**Expected result:** The project page header shows the new name and color; the left navigation can keep the old name for a while, even after a reload. The rules file in **Project context** is unchanged: **Edit project** changes only how the project looks.

### Step 2: Archive and restore the project

1. Open **More actions** and select **Archive**. The dialog reads "Archive Vienna Hub Launch 2026? The project will be moved to Archived. You can restore it anytime." Confirm with **Archive**.
2. Cowork opens the projects page, with the tabs **Active** and **Archived**. Select **Archived**.
3. Open **Vienna Hub Launch 2026**, open **More actions** and select **Restore**. It applies at once, without a confirmation.

**Expected result:** After **Archive**, the project disappears from the left navigation and is listed under **Archived**, where its page still opens. After **Restore**, it is back under **Active** and in the navigation, with its rules file, its tasks and both files in **Outputs**.

## Summary

You ran a launch that spans several tasks as one Cowork project. The project's rules file set the audience, the terms and the format once, and every task started from the project page followed them, while the same request outside the project did not. **Outputs** collected the files of every task, an outside chat joined and left the project without losing its conversation, and archiving kept the finished work out of the way without deleting it.

Read more in [Organizing Work with Projects](../../demos/06-cowork/04-projects/readme.md) and in [Use projects in Copilot Cowork and Chat](https://learn.microsoft.com/en-us/copilot/cowork/cowork-projects).

Continue with [Lab 04: Build Your First Cowork Plugin](lab-04-cowork-plugins.md).
