---
slide: "06-05"
topic: 06-plugins
title: "Where plugins are stored"
subtitle: "App packages, resolved through the tenant registry"
layout: diagram
media-source: existing
media-file: demos/06-cowork/pptx/images/06-05-where-plugins-are-stored.png
order: 28
source: demos/06-cowork/06-plugins/readme.md
---

# Where plugins are stored

## Content

- A plugin is a **Microsoft 365 app package**, typically a ZIP
- **Installed and org plugins** are registered in your tenant
- Admin center > **Agents** > **Tools** > **Registry** manages them
- **Store plugins** come through the Microsoft 365 App Store
- **Connectors** stay on the provider's MCP server or API

## Speaker Notes

Plugin package: a plugin is stored as a Microsoft 365 app package, typically a ZIP containing manifest.json, the icons color.png and outline.png, a tools folder with the tool description, and skills/<skill-name>/SKILL.md with its references folder.

Installed or organizational plugins: they are registered in your Microsoft 365 tenant and managed through the Microsoft 365 admin center under Agents > Tools > Registry. Store plugins are distributed through the Microsoft 365 App Store.

Connector implementation: it normally remains on the provider's remote MCP server or API service. The plugin package contains the connection and tool description, not the external system's complete data.

Customize: the Skills tab lists personal, built-in and plugin-provided skills; the Plugins tab lists installed, shared and available plugins.

The contrast with Claude Code: unlike Claude Code's .claude/skills/, Cowork does not generally expose installed plugins as a normal local filesystem folder. They are delivered as Microsoft 365 app packages and resolved through the tenant and its app registry.
