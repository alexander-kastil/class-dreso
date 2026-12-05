---
slide: "03-01"
topic: 03-publishing-environments-alm
title: "Publishing and Authentication"
subtitle: "Draft, live version and who can sign in"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/02-01-publish-channels.svg
order: 9
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Publishing and Authentication

## Content

- You edit a **draft**; users talk to the **published** version
- One publish updates every connected channel
- New behavior reaches a user in a new session
- **Authenticate with Microsoft** is the default for both harnesses
- **Manual authentication** exists for Standard agents only

## Speaker Notes

Publishing creates the live version, and channels put it where users already work.

Publish: it copies the draft to every connected channel within a few minutes. A Copilot harness agent shows the channels in the publish dialog first, and channels blocked by a data policy cannot be selected.

Authenticate with Microsoft: users of the tenant sign in with Microsoft Entra ID, which opens Teams, Microsoft 365 Copilot and SharePoint and lets knowledge apply each user's permissions.

Authenticate manually: an identity provider you configure, available for Standard agents. No authentication lets anyone with the link chat and stops tools that act with the user's credentials.
