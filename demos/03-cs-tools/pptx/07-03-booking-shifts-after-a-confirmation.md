---
slide: "07-03"
topic: 07-mcp
title: "Booking shifts after a confirmation"
subtitle: "The agent reads freely and writes after a yes"
layout: content
media-source: existing
media-file: demos/03-cs-tools/pptx/images/07-03-booking-shifts-after-a-confirmation.jpg
order: 21
source: demos/03-cs-tools/07-mcp/01-own-mcp-server/readme.md
deck-slide: 28
---

# Booking shifts after a confirmation

## Content

- The agent books **Sofia on the bar and Luca on waiter duty** for 2026-11-06 only after you confirm, and the server sets each shift to eight hours

## Speaker Notes

A read is harmless, a write changes the schedule. The guideline "Always confirm changes before finalizing schedules" in the instructions makes the agent stop before it calls assign_shift.

Two calls after the yes: before the confirmation the activity map shows no assign_shift call. After it, two calls run with the date 2026-11-06 and shiftStartHour 14, and the server answers from 14:00 to 22:00.

Allow all: all server tools are on by default. Turn it off and switch off remove_employee, so a scheduling agent can never delete staff and tools the server adds later stay off until you turn them on.

The schedule by email: CS-Send an email, an Office 365 Outlook tool with Ask the end user before running, sends the schedule the instructions promise. It needs a Message to display, or the call fails with "This tool requires user confirmation, but no confirmation message has been set."
