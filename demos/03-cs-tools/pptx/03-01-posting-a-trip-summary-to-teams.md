---
slide: "03-01"
topic: 03-connectors
title: "Posting a trip summary to Teams"
subtitle: "One Microsoft Teams action as a tool of CS-Travel Agent"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/pptx/images/03-01-posting-a-trip-summary-to-teams.jpg
order: 8
source: demos/03-cs-tools/03-connectors/readme.md
deck-slide: 14
---

# Posting a trip summary to Teams

## Content

- Book Trip collects Vienna, May 12 and 2 people, then **CS-Post message in a chat or channel** posts the summary to the General channel

## Speaker Notes

A trip request that stays in the chat helps nobody, because the travel desk works in a Teams channel. This demo gives CS-Travel Agent one prebuilt Teams action it can call on its own.

Connector tools: each action of a Power Platform connector you add becomes one tool, added from Tools, Add a tool, Connector. Standard connectors such as SharePoint come with every Copilot Studio plan, premium ones with select plans.

The plan: the Book Trip topic collects the booking, then the orchestrator picks the tool and writes the message from the trip summary. The activity map shows the prepared messageBody and recipient.

Channel ids: the connector addresses a channel by the team's group id and the channel id, never by names. Without the ids in the instructions, the live run failed with "Group ID does not exist"; with them, the post went through.

One action or several steps: a connector tool runs one action. When a request needs several actions in a fixed order, those steps belong in an agent flow, the next topic.

Copilot connectors: these bring business content into Microsoft 365 for answers, beside the Power Platform connectors that act. A synced connector indexes ahead of time; a federated connector queries the source live over MCP and is an early access preview.
