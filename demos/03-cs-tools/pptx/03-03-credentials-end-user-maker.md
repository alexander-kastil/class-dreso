---
slide: "03-03"
topic: 03-connectors
title: "End User and Maker-Provided Credentials"
subtitle: "Whose access a tool call uses"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/03-03-credentials-end-user-maker.svg
order: 8
source: demos/03-cs-tools/03-connectors/readme.md
---

# End User and Maker-Provided Credentials

## Content

- **End user credentials** (default): each person connects once
- **Maker-provided**: every call runs with the author's access
- Maker-provided needs an **authenticated channel**
- Admins can **turn it off** per environment

## Speaker Notes

Every connector call runs as someone, and that choice decides what data the agent can reach.

End user credentials: each user connects on first use and the agent can only do what that person could do. Actions are recorded under that user.

Maker-provided credentials: every user acts with the author's access, which suits shared resources every user may read. The risk to manage is oversharing, so grant those credentials only the permissions the agent needs.

Conditions: maker-provided credentials need an authenticated channel, and administrators can turn the option off per environment in the Power Platform admin center. The Publish dialog warns when an agent runs tools with the author's credentials. A tool that stops at a connection prompt for end users may need maker-provided credentials instead.
