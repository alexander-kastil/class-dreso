---
slide: "00-02"
topic: 03-cs-tools
title: "Overview"
subtitle: "Seven tool types, one demo agent each"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/00-02-overview.svg
order: 2
source: demos/03-cs-tools/readme.md
deck-slide: 5
---

# Overview

## Content

- A **prompt** calculates the canteen order, and a Dataverse table keeps every travel claim
- One Teams action posts a trip summary, and two **agent flows** run the Health Advisor's fixed steps
- The legacy paths: a **REST API** in theory, computer use for apps without one
- **MCP servers** bring runtime discovery, views, questions and Work IQ
- Each tool type has a job it does best, and choosing the right one is the maker skill

## Speaker Notes

This slide walks the seven topics once, in delivery order, with the agent that each demo builds.

Prompt and Dataverse: CS-Food Stock Buddy hands demand and stock to a prompt that returns the order quantities. CS-Travel Expense Refund saves every claim as a row through an agent flow.

Teams action and agent flows: CS-Travel Agent posts a trip summary with one prebuilt Microsoft Teams action. CS-Health Advisor classifies symptoms in one flow and waits for a reviewer in a second one.

REST API and computer use: the legacy paths. REST is theory only and ends with an MCP facade in front of a legacy API. CS-Grey Logistics IT Help Desk reads values from one web app and types records into another, the route for systems that offer no API and no connector.

MCP: CS-Restaurant HR Manager reads staff and books shifts through the repository's HR MCP server. The food catalog server then shows views in the chat, asks for a delivery date with elicitation and runs a reorder check as a task, and Work IQ closes the topic as the work context tool.

Choosing the right tool: a grounded agent can answer questions, a tooled agent can act. Each topic closes with when its tool fits and when another one fits better.
