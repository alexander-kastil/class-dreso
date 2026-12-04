---
slide: "05-01"
topic: 05-rest-api
title: "Three ways to call a REST API"
subtitle: "The legacy path: who configures the call and who decides when it runs"
layout: diagram
media-source: existing
media-file: demos/03-cs-tools/05-rest-api/_images/rest-api-tool-overview.svg
order: 14
source: demos/03-cs-tools/05-rest-api/readme.md
---

# Three ways to call a REST API

## Content

- A **custom connector** wraps an OpenAPI 2.0 file once for the environment
- The **REST API tool** (preview) builds tools from one wizard
- An **HTTP request node** calls an endpoint at a fixed step of a topic
- Connector and tool are chosen by the orchestrator from their description
- The node runs only when the topic reaches it

## Speaker Notes

This topic is theory only, because REST is the legacy integration path. It shows how the APIs a company already has reach a Standard agent, and it ends with the way forward, an MCP facade in front of them.

Custom connector: built from an OpenAPI 2.0 file in Power Apps or Power Automate, it lives in the environment, so agents, flows and apps share it. It carries none, API key or OAuth 2.0 including Microsoft Entra ID. Learn states that the import does not support OpenAPI 3.0.

REST API tool: an OpenAPI v2 JSON file uploaded in Copilot Studio, with v3 translated to v2. Five stages: upload, describe the API, authentication, select and describe the operations, review and publish. You expose only the operations you select.

HTTP request node: a URL, a method, headers and a body typed into the node, response typed from sample JSON. The diagram shows the topic path on the left and the tool path on the right for the same public holiday API.

The REST demos and the REST lab stay in the repository for self-study and are off the presented path.
