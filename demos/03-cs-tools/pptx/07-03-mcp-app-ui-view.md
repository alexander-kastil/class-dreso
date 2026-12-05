---
slide: "07-03"
topic: 07-mcp
title: "How an MCP App Reaches the Chat"
subtitle: "ui:// views in a sandboxed iframe"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-03-mcp-app-ui-view.svg
order: 20
source: demos/03-cs-tools/07-mcp/02-mcp-apps/readme.md
---

# How an MCP App Reaches the Chat

## Content

- A tool declares a **ui:// view** address
- The host fetches the HTML with **resources/read**
- The view runs in a **sandboxed iframe**, never with user credentials
- **ui/message** writes back into the conversation

## Speaker Notes

An MCP app has three parts: a tool, a view address that starts with ui:// and the HTML behind that address. Connecting a server does not create an app; the server must declare a view for a tool.

The flow: when the agent calls the tool, the host fetches the HTML with resources/read and renders it in a sandboxed, cross-origin iframe. The view can call the server's tools, read resources, send a message into the conversation with ui/message, and add context with ui/update-model-context. It never reaches the host page or the user's credentials.

The Copilot harness subset: tools/call, resources/read, ui/message and ui/update-model-context are supported, ui/open-link for HTTP and HTTPS, inline and fullscreen in the side pane. Tool cancellation, partial tool input, file download and MCP logging are not supported.

A view declares what it needs in _meta.ui.csp: connectDomains for requests and resourceDomains for scripts, images and styles. Anything undeclared is blocked.
