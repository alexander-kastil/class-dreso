---
slide: "06-01"
topic: 06-publishing
title: "Publishing and Authentication"
subtitle: "From the draft to every connected channel"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/06-01-publish-and-authentication.svg
order: 18
source: demos/02-standard-agents/06-publishing/readme.md
---

# Publishing and Authentication

## Content

- **Publish** copies the draft to every connected channel
- **Microsoft 365 and Teams** serves Teams and Copilot Chat
- **Availability options** decide who finds the agent
- **Authentication** decides which channels open

## Speaker Notes

An agent that only answers in the test panel helps nobody. Publishing turns the draft into the version colleagues use.

Publish: selecting Publish copies the current draft to every connected channel, which can take a few minutes. Until you publish again, edits stay in the draft and users keep the old behavior.

Channel: after the first publish, open Channels and the Microsoft 365 and Microsoft Teams tile. Keep Make agent available in Microsoft 365 Copilot selected, so one channel serves Teams and Copilot Chat.

Availability options: a share link needs no approval, Show to my teammates and shared users lists the agent in the Built with Power Platform section, and Show to everyone in my org needs an administrator. The app can also be downloaded as a .zip.

Authentication: new agents use Authenticate with Microsoft, which signs users in with Microsoft Entra ID in Teams, Power Apps and Microsoft 365 Copilot with no setup. Authenticate manually or No authentication open other channels, such as the demo website.
