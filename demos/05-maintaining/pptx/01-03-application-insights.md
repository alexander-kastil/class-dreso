---
slide: "01-03"
topic: 01-monitoring
title: "Application Insights: Agent-Level and Environment-Level Telemetry"
subtitle: "Custom queries, alerts and retention beyond the Monitor tab"
layout: split-code
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/01-03-application-insights.svg
order: 5
source: demos/05-maintaining/01-monitoring/readme.md
---

# Application Insights: Agent-Level and Environment-Level Telemetry

## Content

- **Agent-level**: a connection string in the agent, Standard agents only
- **Environment-level** (preview): Data export, App Insights, package Copilot Studio
```kusto
dependencies
| where name has_any ("InvokeAgent", "ExecuteTool")
| summarize runs = count(), failed = countif(success == false) by name
```

## Speaker Notes

The Monitor tab answers questions about one agent; Application Insights adds custom queries, alerts, longer retention and one place for many agents.

Agent-level telemetry: set under Settings, Advanced, with the connection string of an Application Insights resource, for Standard agents.

Environment-level telemetry: a data export package of type Copilot Studio in the Power Platform admin center. It needs a managed environment in the public cloud, authenticated single-tenant agents, and up to 24 hours for the first data.

The data: OpenTelemetry spans in the dependencies table, named InvokeAgent, ExecuteTool and OutputMessages, with gen_ai keys in customDimensions and the Agents blades for runs, tools and models.

Caveats: the admin center marks data export as deprecated, and the Microsoft 365 admin center offers Agent activity sync to Application Insights as a second route. The Learn page lists harness agents as covered and, in a note, says only standard-harness logs are available, so check which agents arrive before you build alerts.
