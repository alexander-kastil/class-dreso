# Lab 06: Turn a Partner Meeting into a Follow-Up Package

**Requirements & Setup:** [Cowork access](../../setup/07-cowork-tenant-setup.md)

> **Proposal: run this lab on a cheaper model.** In the Cowork model picker (**Model and generation settings**), choose **Sonnet 5.5** ("Efficient for everyday tasks") instead of **Auto**, and set the **Effort level** slider to **Light**, its leftmost stop, instead of **Medium (default)**. If your tenant has turned off Anthropic models, choose **GPT 5.5** instead.

In this lab you hand Cowork a piece of work that ends outside your workspace: a proposal, an email and a meeting. You have just come off a discovery call with Fjallbryggan Retail, a Nordic chain that wants to stock Aurora Outdoor for the AW26 season, and you promised a revised proposal within a week and a follow-up call. Cowork reconciles your notes with the draft, closes the open terms, drafts the email and books the call, and every action that would leave your mailbox or change your calendar stops for your decision.

The lab stands on its own: it needs a Cowork-ready account and the two files in the [lab-06-cowork-human-in-the-loop](lab-06-cowork-human-in-the-loop) folder, nothing from the other labs.

![partner-meeting-notes.docx and partnership-proposal-draft.docx are reconciled so each [OPEN] term gives way to the agreed position and a fleece quality note is added, producing partnership-proposal-v1.0.docx, an email to Markus Lind saved to drafts and not sent, and the Aurora x Fjallbryggan - proposal review call held at a Create calendar event? card at Medium risk.](../../demos/06-cowork/07-staying-in-control/_images/01-follow-up-overview.svg)

By the end of this lab you will:

- Reconcile meeting notes against a draft and see every open term mapped
- Have Cowork build a finished proposal from the draft without overwriting it
- Get an email saved to your Drafts folder that Cowork never sends without you
- Read the risk level and parameters of an approval card and approve one medium-risk action

## Prerequisites

- A Microsoft 365 account with a Microsoft 365 Copilot license, an Outlook mailbox and access to Cowork (a Copilot Credits spending policy that selects **Cowork** covers you)
- The lab files, downloaded to your computer:

| File | What it holds |
| --- | --- |
| [partner-meeting-notes.docx](lab-06-cowork-human-in-the-loop/partner-meeting-notes.docx) | Notes from the discovery call: what the buyer asked for, the open questions and the action items |
| [partnership-proposal-draft.docx](lab-06-cowork-human-in-the-loop/partnership-proposal-draft.docx) | The pre-call draft proposal, with several commercial terms still marked `[OPEN]` |

> The lab runs in one Cowork task over five turns, and each turn consumes Copilot Credits.

## Exercise 1: Load the meeting files

### Step 1: Start a Cowork task with both files

1. Open [Microsoft 365 Copilot](https://copilot.cloud.microsoft/) and keep the **Home** tab selected at the top of the left navigation.
2. Select **New** and set the toggle in the message box to **Cowork**.
3. Select **+** > **Upload images and files** and add `partner-meeting-notes.docx` and `partnership-proposal-draft.docx`.

**Expected result:** Both files show as Word document chips above the message box and stay listed under **References** in the **Workspace** panel for the rest of the task.

## Exercise 2: Reconcile the notes and close the open terms

The draft proposal was written before the call and is full of open placeholders. The meeting answered most of them.

### Step 1: Line up the notes against the draft

With both files attached, send:

```text
Read partner-meeting-notes.docx and partnership-proposal-draft.docx. The draft was written before the call. For every item marked [OPEN] in the draft, tell me whether the meeting resolved it and what the agreed position is. Then list anything the buyer raised that the draft does not cover at all.
```

**Expected result:** A point-by-point reconciliation. Accessories are included as an impulse add-on at till points, and no category exclusivity is required. Margin, opening order and fixtures come back as one proposed package (45 percent at a 180k opening order in exchange for in-store fixtures) that the notes leave for you to approve, and the fleece quality note still waits on your corrected-fit confirmation. Cowork also lists what the draft never mentions, such as the 41-store footprint across Sweden and Norway, the store-tier list Markus will share and your promise of a revised proposal within one week.

### Step 2: Build the finished proposal

In the same task, send:

```text
Update partnership-proposal-draft.docx into a finished v1.0. Replace every [OPEN] placeholder with the position agreed on the call: 45 percent wholesale margin at a 180,000 euro opening order, conditional on an in-store brand-fixtures commitment; Accessories included as a till-point range; no category exclusivity required. Add a short quality note that the AW26 mid-layer fleece has a corrected fit. Set the heads-of-terms deadline to align with the buyer's range review four weeks out. Change the document title from DRAFT to v1.0 and remove any leftover bracketed text. Save it as a new file so the draft is preserved.
```

**Expected result:** A new `partnership-proposal-v1.0.docx` under **Output** in the **Workspace** panel, and the draft file left untouched. Cowork also lists points to **Check before sending**, such as the fact that the meeting notes never confirm the corrected fleece fit.

### Step 3: Check the proposal before it goes anywhere

1. Open `partnership-proposal-v1.0.docx` from **Output**.
2. Search the document for the word "OPEN" and for square brackets.

**Expected result:** No placeholder or bracketed text is left, the three commercial terms read exactly as agreed and the fleece note is present. If a placeholder survived, tell Cowork which section still has one.

## Exercise 3: Draft the follow-up email

Cowork writes the cover email, attaches the finished document and saves it to your Outlook Drafts folder, so nothing leaves your mailbox until you send it.

### Step 1: Ask for the draft

In the same task, send:

```text
Draft an email to Markus Lind at Fjallbryggan with the finished proposal attached. Keep it to three short paragraphs: thank him for the call, summarise the three headline terms we agreed so he can see them without opening the attachment, and propose we walk through it on a follow-up call next week. Warm and concise. Do not send it; show me the draft.
```

**Expected result:** Cowork runs **Save draft** and **Add attachments** in Outlook and hands back a **Saved to drafts** card. Because you said not to send, no Send approval appears. Markus Lind has no address in your directory, so the To line stays empty and Cowork reminds you to add him before you send.

### Step 2: Compare the email with the attachment

1. Read the summary paragraph of the draft and compare the three terms with the proposal.
2. Check that the attachment is v1.0 and not the old draft.

**Expected result:** The terms in the email match the proposal exactly. When Cowork finds a stale copy on the draft, it asks to remove it with a **Delete this attachment?** card at **Medium risk**, and nothing changes until you decide.

## Exercise 4: Book the follow-up call through an approval card

Creating a calendar event is a medium-risk action, so Cowork prepares it and waits for your approval.

### Step 1: Ask for the invite

In the same task, send:

```text
Set up a 30-minute follow-up call titled "Aurora x Fjallbryggan - proposal review" with Markus Lind for next week. Aim for a mid-morning slot, and in the invite body note that the agenda is to walk through the v1.0 proposal. Show me the invite before you send it.
```

**Expected result:** Cowork runs **View calendar**, picks a free mid-morning slot and shows the invite as text with the time, a Teams meeting and the agenda body. Markus Lind has no address in your directory, so it asks for one before it sends anything.

### Step 2: Book the slot on your own calendar

Reply with:

```text
Markus is not in my directory yet, so book the slot you proposed on my own calendar instead: same title, same time and the same invite body, with me as the only attendee. I will forward it to Markus once I have his address.
```

**Expected result:** The booking stops at a **Create calendar event?** card marked **Medium risk**, with the proposed time, a **Pick custom time** option, the title, an empty **Attendees** line and the invite body.

### Step 3: Approve the action

1. Check that the proposed time does not collide with anything on your calendar and that the body names the v1.0 proposal.
2. Select **Save**.

**Expected result:** Cowork confirms with **Approved 1 action** and **Created event**. A 30-minute mid-morning Teams meeting titled "Aurora x Fjallbryggan - proposal review" is on your calendar next week, with the v1.0 agenda in the body, ready to forward to Markus.

## Summary

You ran a follow-up that ends outside your workspace and stayed in control of every step that would leave it. Cowork reconciled the notes, built v1.0 beside the untouched draft and saved the email to your Drafts folder without sending it. The only action that changed your calendar waited on a medium-risk approval card until you selected **Save**.

Read more in [Human-in-the-Loop: Staying in Control](../../demos/06-cowork/07-staying-in-control/readme.md).
