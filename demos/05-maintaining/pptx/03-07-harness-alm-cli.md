---
slide: "03-07"
topic: 03-publishing-environments-alm
title: "Harness Agents in Solutions and the msagent CLI"
subtitle: "Read-only managed agents, upgrade copies and named deployments"
layout: split-code
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/03-07-harness-alm-cli.svg
order: 15
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Harness Agents in Solutions and the msagent CLI

## Content

- A managed harness agent opens **read-only** in the target
- Upgrading a Standard agent creates a **copy** (preview)
```bash
msagent deployment create
msagent agent deploy --publish
msagent agent eval run
```

## Speaker Notes

Copilot harness agents take part in solutions and in the same pipelines.

Managed solutions: the agent opens read-only in the target environment, shown with a lock icon.

Upgrade: upgrading a Standard agent to the Copilot harness creates a copy and leaves the original; knowledge, Power Fx and child agents are not carried over, and the upgrade consumes credits.

Agents as files: the Microsoft Copilot Studio extension for VS Code clones an agent's YAML, and the Copilot Studio CLI, msagent from Microsoft.Agents.Hosting.Cli, clones, deploys, publishes and evaluates it.

Named deployments: msagent deployment create defines dev, test and prod deployments per environment. Deployment from CI/CD as a service principal is not available yet.
