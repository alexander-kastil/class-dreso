---
slide: "01-01"
topic: 01-standard-agents
title: "Three Harnesses in Copilot Studio"
subtitle: "The runtime between configuration and model, chosen once"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/01-01-three-harnesses.svg
order: 2
source: demos/02-standard-agents/01-standard-agents/readme.md
---

# Three Harnesses in Copilot Studio

## Content

- A **harness** decides when to call the model and which tool runs next
- **Standard harness**: topics, rules and paths you define
- **Microsoft Copilot harness**: multistep goals and Office files
- **Copilot chat harness**: extends Microsoft Copilot Chat

## Speaker Notes

Before creating an agent, a maker chooses the runtime it runs on. Copilot Studio calls that runtime a harness.

Harness: the layer between the agent's configuration and the model. It decides when to call the model, what to send, how to read the reply and which tool to call next.

Standard harness: rule-based agents with structured, repeatable conversations that follow the topics and paths you define. It fits a help desk that answers common questions and routes simple requests.

Microsoft Copilot harness: reasoning-heavy agents that break a goal into steps, recover from failed steps and create Word, Excel, PowerPoint and PDF files. It fits multistep business processes such as matching invoices to purchase orders.

Copilot chat harness and the choice: these agents extend Microsoft Copilot Chat with enterprise knowledge. An agent never moves between harnesses, and Standard agents remain fully supported.
