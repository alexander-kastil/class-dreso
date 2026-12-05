---
slide: "06-02"
topic: 06-publishing
title: "Channels and Agents for Microsoft Copilot"
subtitle: "Who each channel serves, how users sign in, who rolls it out"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/06-02-channels-compared.svg
order: 19
source: demos/02-standard-agents/06-publishing/readme.md
---

# Channels and Agents for Microsoft Copilot

## Content

- **SharePoint** puts the agent on one site the owner approves
- The **demo website** is for feedback, never for production
- A **custom website** embeds Web Chat behind your security
- **Agents for Microsoft Copilot** extend Copilot Chat

## Speaker Notes

Beyond Teams, the same agent can reach a site, a web page or Copilot Chat itself. Each channel answers who it serves, how users sign in and who controls the rollout.

SharePoint: the channel deploys the agent to a site you can write to, and it appears for the site's users once it is marked Approved in SharePoint. The agent still consumes Copilot Studio capacity there.

Demo website: every published agent gets a prebuilt page for teammates to try it, and Learn is clear it isn't for production. The link appears only with No authentication or Authenticate manually, so keep it to sandbox agents without internal content.

Custom website: an embed snippet with the token endpoint and the Bot Framework Web Chat puts the agent on your own page. Turn on Require secured access under Web channel security, because anyone who knows the agent ID can reach the website channels until then.

Agents for Microsoft Copilot: built on the Copilot chat harness from the Configure tab, they ground Copilot Chat in your organization's knowledge. Publishing doesn't deploy them automatically: you choose the availability options, and an administrator adds them to the catalog.
