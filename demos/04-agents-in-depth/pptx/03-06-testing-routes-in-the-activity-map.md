---
slide: "03-06"
topic: 03-multi-agent
title: "Testing routes in the activity map"
subtitle: "One test message per route, and one that no agent covers"
layout: diagram
media-source: opus-svg
media-file: demos/04-agents-in-depth/pptx/images/03-06-testing-routes-in-the-activity-map.svg
order: 12
source: demos/04-agents-in-depth/03-multi-agent/readme.md
---

# Testing routes in the activity map

## Content

- Turn on **Show activity map** while testing
- Send each test message in a **new test conversation**
- Each message shows the **agent node** that answered it
- A request no specialist covers shows **no agent node**

## Speaker Notes

The activity map shows which agent node ran, so a wrong route shows up in testing instead of in production.

One message per route: write one test message for every specialist and the child agent, and send each one in a new test conversation, so earlier turns do not steer the planner.

The node: the map shows the agent node that handled the message, with its inputs and its reply back to the parent. A message that lands in the wrong agent points at a description that overlaps with a neighbor's.

Outside every domain: send a request no specialist covers and check that no agent node runs and the parent handles it, for example with web search or a clear statement that it has no answer. Learn's multi-agent guidance asks for exactly this test.
