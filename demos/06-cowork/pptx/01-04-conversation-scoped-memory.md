---
slide: "01-04"
topic: 01-intro
title: "Conversation-scoped memory"
subtitle: ""
layout: diagram
media-source: existing
media-file: demos/06-cowork/pptx/images/01-04-conversation-scoped-memory.png
order: 6
source: demos/06-cowork/01-intro/readme.md
---

# Conversation-scoped memory

## Content

- Cowork remembers for one conversation; preferences that should apply every time go into custom instructions or a custom skill

## Speaker Notes

Cowork's memory lasts for one conversation. Microsoft's application card for Cowork calls it conversation-scoped, and that shapes how you work with it.

Inside a conversation: context carries across the steps and messages, and an approval choice lasts for that session. You can refer back to a file or a decision from earlier in the same task.

The next conversation: nothing carries over, so a new task starts empty. Preferences that should apply every time belong in the custom instructions on the Customize page or in a custom skill, which topic 3 builds.

Copilot Chat works differently: Copilot Memory keeps saved memories, details inferred from your chat history and your custom instructions. Rolling out through October 2026 (MC1492154), it also uses work insights learned from your emails, Teams chats and meeting transcripts. Learn documents Copilot Memory for Copilot Chat and still labels it preview, so do not promise that Cowork reads it.

For admins: the switch is the Enhanced personalization control, on by default and turned off per tenant or group through Microsoft Graph. Memories are discoverable in eDiscovery, but Purview retention does not apply and memory actions write no audit log entries, so route work insights through your privacy review.
