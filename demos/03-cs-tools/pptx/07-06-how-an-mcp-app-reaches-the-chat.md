---
slide: "07-06"
topic: 07-mcp
title: "How an MCP app reaches the chat"
subtitle: "A tool, a ui:// view and the HTML behind it"
layout: diagram
media-source: existing
media-file: labs/03-cs-tools/07-mcp/02-mcp-apps/_images/lab-01-show-mcp-app-views.svg
order: 24
source: demos/03-cs-tools/07-mcp/02-mcp-apps/readme.md
---

# How an MCP app reaches the chat

## Content

- A tool declares a `ui://` view address
- The host fetches the HTML with `resources/read`
- The view runs in a **sandboxed iframe**, never with the user's credentials
- `ui/message` writes back into the conversation
- Copilot harness: no tool cancellation, file download or logging

## Speaker Notes

An MCP app has three parts: a tool, a view address that starts with ui://, and the HTML behind that address. Connecting a server does not create an app; the server must declare a view for a tool.

The flow: when the agent calls the tool, the host fetches the HTML with resources/read and renders it in a sandboxed, cross-origin iframe. The view can call the server's tools, read resources, send a message into the conversation with ui/message, and add context with ui/update-model-context. It never reaches the host page or the user's credentials.

The diagram: show_food_catalog opens the catalog table, open_demand_form opens the form, and the form books through submit_demand and writes I submitted demand back to the agent.

The Copilot harness subset: tools/call, resources/read, ui/message and ui/update-model-context are supported, ui/open-link for HTTP and HTTPS, inline and fullscreen in the side pane. Tool cancellation, partial tool input, file download and MCP logging are not supported.

Domains: a view declares what it needs in _meta.ui.csp, connectDomains for requests and resourceDomains for scripts, images and styles; anything undeclared is blocked.
