---
slide: "05-01"
topic: 05-rest-api
title: "Three Ways to Call a REST API"
subtitle: "Custom connector, REST API tool, HTTP request node"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/05-01-three-ways-to-call-rest.svg
order: 13
source: demos/03-cs-tools/05-rest-api/readme.md
---

# Three Ways to Call a REST API

## Content

- **Custom connector**: OpenAPI 2.0 file, once per environment
- **REST API tool** (preview): tools from one wizard
- **HTTP request node**: an endpoint at a fixed topic step
- Connector and tool: the **orchestrator** chooses; node: the **topic**

## Speaker Notes

REST is the legacy integration path: it shows how the APIs a company already has reach a Standard agent, and the way forward is an MCP facade in front of them.

Custom connector: built from an OpenAPI 2.0 file in Power Apps or Power Automate, it lives in the environment, so agents, flows and apps share it. It carries no authentication, an API key or OAuth 2.0 including Microsoft Entra ID. The import does not support OpenAPI 3.0.

REST API tool: an OpenAPI v2 JSON file uploaded in Copilot Studio, with v3 translated to v2. Five stages: upload, describe the API, authentication, select and describe the operations, review and publish. You expose only the operations you select.

HTTP request node: a URL, a method, headers and a body typed into the node, with the response typed from sample JSON. It runs only when the topic reaches it, while connectors and tools are chosen by the orchestrator from their description.
