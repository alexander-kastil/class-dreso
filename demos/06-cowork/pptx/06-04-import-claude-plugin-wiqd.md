---
slide: "06-04"
topic: 06-plugins
title: "Importing a Claude plugin with WIQD"
subtitle: "One command turns a Claude plugin into a Microsoft 365 plugin"
layout: diagram
media-source: opus-svg
media-file: demos/06-cowork/pptx/images/06-04-import-a-claude-plugin.svg
order: 27
source: demos/06-cowork/06-plugins/readme.md
---

# Importing a Claude plugin with WIQD

## Content

- **wiqd plugin import** reads a Claude, Cursor or Open Plugin folder and creates a Microsoft 365 plugin project
- **Skills** are copied as they are, and MCP servers from .mcp.json become **connectors**
- Slash commands, sub-agents and hooks are **not converted**
- The first import needs your organization's privacy, terms and website links

## Speaker Notes

Most teams that build agents today already have Claude Code plugins. This slide shows how one command brings such a plugin into Microsoft 365, so it can run in Cowork next to the plugins from Discover.

wiqd plugin import: WIQD is Microsoft's preview command-line tool for Microsoft 365 plugins. Its import reads a Claude, Cursor or Open Plugin folder and writes a plugin project that WIQD validates, provisions, packages and shares like one it created itself.

Skills and connectors: skills use the same SKILL.md format on both sides, so they are copied unchanged. The MCP servers listed in .mcp.json become the plugin's connectors.

Not converted: slash commands, sub-agents and hooks have no place in the Microsoft 365 manifest yet, so the import leaves them behind. A harness built mostly from commands, agents and hooks arrives in Cowork as its skills and connectors only.

Links: the Microsoft 365 manifest requires privacy and terms links, and the website link is needed when plugin.json names no homepage or author.
