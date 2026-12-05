---
slide: "04-05"
topic: 04-foundry-agents
title: "Governing a Foundry agent"
subtitle: "What it may reach and what it may spend"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/04-05-governing-a-foundry-agent.svg
order: 17
source: demos/04-agents-in-depth/04-foundry-agents/readme.md
---

# Governing a Foundry agent

## Content

- **Egress policy**: default deny turns listed hosts into an allow list
- **Cost controls** cap an agent in dollars or tokens, then alert or block
- **Azure Policy** limits models (GA) and tools (preview)
- **Guardrails** attach to deployments and agents
- Keep an **Azure budget** beside cost controls

## Speaker Notes

Why it matters: a Foundry agent runs in your Azure subscription, so its limits live in Foundry and in Azure Policy. Each control has its own status, and no single one covers reach, tools and spend together.

Egress: an egress policy on a hosted agent with a default deny turns the hosts it lists into an allow list. It is generally available; injecting a credential through a Transform rule is preview.

Cost controls: they cap spending in US dollars or tokens per resource, project, deployment, agent or session, then alert or block, and a blocked call returns HTTP 429 budget_exceeded. They are preview and can overshoot slightly.

Azure Policy and guardrails: a policy for approved models is generally available and checked at deployment; a policy for approved tools is preview. Guardrails are named objects assigned to deployments and agents, and an agent inherits its model's guardrail.
