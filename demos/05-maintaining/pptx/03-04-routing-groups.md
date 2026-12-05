---
slide: "03-04"
topic: 03-publishing-environments-alm
title: "Environment Routing, Groups and Advanced Connector Policies"
subtitle: "Keep personal builds out of the default environment"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/03-04-routing-groups.svg
order: 12
source: demos/05-maintaining/03-publishing-environments-alm/readme.md
---

# Environment Routing, Groups and Advanced Connector Policies

## Content

- **Environment routing** sends each maker to a personal managed developer environment
- An **environment group** holds rules for all its environments
- **Advanced connector policies** allow connectors and single actions
- A group can run on advanced connector policies alone (preview)

## Speaker Notes

Routing and groups keep experiments out of the shared default environment.

Environment routing: off until an admin turns it on, it sends a maker who opens Copilot Studio or Power Apps to a personal managed developer environment.

Environment groups: Learn recommends a Personal Productivity group for those environments, so one set of rules applies to all of them.

Advanced connector policies: they decide which connectors, and which actions of a connector, makers in the group may use, and a group can follow them in place of the older data policies, in preview.
