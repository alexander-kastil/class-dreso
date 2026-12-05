---
slide: "05-04"
topic: 05-automation
title: "Approvals in automated runs"
subtitle: "The run prepares the work, then waits on the card for you"
layout: diagram-full
media-source: existing
media-file: demos/06-cowork/pptx/images/05-03-how-approvals-work-in-a-run.png
order: 22
source: demos/06-cowork/05-automation/readme.md
---

# Approvals in automated runs

## Content

- Always allow lasts one conversation; each new run asks again unless pre-authorized

## Speaker Notes

This slide follows one automated run from the moment its trigger fires to the moment you answer its approval card.

Runs through: the run starts in its own new conversation and does everything that needs no approval on its own. It reads and searches, writes new files into Output and saves drafts.

Approval card: before a send, a post, a meeting or a change to a shared system, Cowork shows a card with a preview of the draft email, message or meeting, or a summary for other actions. Medium and high risk actions carry a risk level indicator, and Show parameters reveals the technical details. The run waits on that card in its own conversation, which you reach from the automation's run history.

Choices: the action button, such as Send, acts this one time. More options approves and skips similar prompts for the rest of this conversation, Only to one recipient, Only to one domain or Always allow, and Approve All clears several pending approvals at once. Cancel skips the action and the task moves on.

Next run: Always allow lasts one conversation, and you can revoke it under Permissions in the side panel. Every scheduled run starts a new conversation, so next Friday asks again; to act without asking, pre-authorize the action when you create the task, which trades control for speed.
