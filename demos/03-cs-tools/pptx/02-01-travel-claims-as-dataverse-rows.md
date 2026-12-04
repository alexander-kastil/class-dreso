---
slide: "02-01"
topic: 03-cs-tools
title: "Travel claims as Dataverse rows"
subtitle: "Business records the agent reads and writes"
layout: diagram
media-source: none
order: 5
source: demos/03-cs-tools/readme.md
deck-slide: 10
---

# Travel claims as Dataverse rows

## Content

- A claim that stays in the chat can't be approved, paid or reported on, so **CS-Travel Expense Refund** writes each one as a row in a Dataverse table

## Speaker Notes

Most business answers live in table rows, and Microsoft Dataverse is often where those rows already sit. This topic uses Dataverse in both directions an agent can.

Writing: today someone copies each travel claim from the conversation into a list by hand. In the demo the agent writes every submitted claim to the CS-Travel Expense Claims table through an agent flow.

Reading: a Dataverse knowledge source answers questions over up to 15 tables, searching as the signed-in user. Two people asking the same question can get different answers, because nobody sees a row they could not open in a Dataverse app.

Two decisions: reading and writing need separate design and separate permissions. Knowledge answers questions, tools change rows, and each tool runs with the credentials it is configured for.
