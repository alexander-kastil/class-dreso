---
slide: "03-06"
topic: 03-publishing-environments-alm
title: "Pipelines and Dataverse Git Integration"
subtitle: "From development into test and production"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/03-02-solution-deployment.svg
order: 14
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Pipelines and Dataverse Git Integration

## Content

- **Pipelines in Power Platform** deploy with one click, also as a service principal
- **Dataverse Git integration** commits a solution to Azure DevOps Git
- Pro-dev CI/CD runs in **GitHub Actions** or **Azure DevOps**
- **Environment variables** and **connection references** change per environment
- Channels, sharing and Application Insights are set up after import

## Speaker Notes

A healthy setup builds only in development and imports managed solutions into test and production.

Pipelines: one-click deployment inside Copilot Studio and Power Apps, with deployment as a service principal for unattended releases.

Git integration: a solution in development connects to an Azure DevOps Git repository, which keeps the history and the review outside Dataverse.

Per-environment settings: environment variables and connection references let the same agent carry different values without editing it.

Not solution-aware: Application Insights, manual authentication, Direct Line and web channel security, deployed channels, sharing and connections need a step in the target environment.
