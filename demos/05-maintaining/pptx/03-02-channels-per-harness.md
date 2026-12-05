---
slide: "03-02"
topic: 03-publishing-environments-alm
title: "Channels per Harness"
subtitle: "Microsoft channels, the customer engagement hub and agent-to-agent channels"
layout: diagram-full
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/03-02-channels-per-harness.svg
order: 10
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Channels per Harness

## Content

- Standard agents reach **Microsoft 365 and Teams**, **SharePoint** and the **customer engagement hub**; harness agents add **MCP** and **A2A** clients

## Speaker Notes

The channel list decides which harness fits a scenario.

Standard agents: with Microsoft authentication the Channels page offers Microsoft 365 and Microsoft Teams and SharePoint, plus the customer engagement hub with Telephony, Genesys, LivePerson, Salesforce, ServiceNow and a custom engagement hub; other channels need a different authentication.

Copilot harness agents: the Add a channel panel lists what the current authentication allows; with Microsoft authentication that is Teams + Microsoft 365 and App, with the demo website greyed out, and SharePoint is not offered.

MCP and A2A: harness agents can serve other agents as an MCP server or over the Agent2Agent protocol, in preview and in early release environments.

Org catalog: publishing makes an agent available, and Show to everyone in my org or Submit to org catalog sends it to an administrator for approval.
