---
slide: "03-05"
topic: 03-publishing-environments-alm
title: "Solutions: Publisher, Prefix, Managed and Unmanaged"
subtitle: "The container that carries an agent between environments"
layout: diagram-full
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/03-05-solutions.svg
order: 13
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Solutions: Publisher, Prefix, Managed and Unmanaged

## Content

- A **custom solution** with its own **publisher prefix** carries the agent: **unmanaged** in development, **managed** in test and production

## Speaker Notes

Solutions are the carrier of application lifecycle management.

Default and custom: the default solution is fine for a quick build. A custom solution set as the preferred solution captures new components as you build, so the agent can be exported.

Publisher and prefix: the custom solution names a publisher whose prefix becomes part of every component name, so a team picks it once and keeps it.

Managed and unmanaged: unmanaged components are edited in place in development; managed solutions lock their components in test and production, and deleting a managed solution removes them.
