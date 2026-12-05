---
slide: "03-03"
topic: 03-publishing-environments-alm
title: "Environment Types and Strategy"
subtitle: "Default, developer, sandbox and production"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/01-01-environments-admin-center.svg
order: 11
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Environment Types and Strategy

## Content

- An environment is the boundary for **data**, **security** and **policy**
- Separate environments for **development**, **test** and **production**
- Developer environments become **managed only**
- Copilot harness agents need a **Dataverse** environment
- MCP and A2A channels need an **early release** environment

## Speaker Notes

Every Copilot Studio agent lives in a Power Platform environment, and the Power Platform Admin Center creates environments, assigns security and applies policies.

Strategy: makers build in development, changes are validated in test, and real users meet the agent in production.

Developer environments: unmanaged developer environments stop being created on November 15, 2026, are suspended from December 15, 2026 and deleted from January 15, 2027. Admins convert the ones they need to managed environments or move their solutions.

Harness requirements: a Copilot harness agent needs a Dataverse environment, Dataverse for Teams is not supported, and its MCP and A2A channels need early release. A managed environment is needed for environment-level telemetry.
