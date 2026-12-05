---
slide: "07-06"
topic: 07-mcp
title: "MCP Tasks: Long-Running Calls"
subtitle: "A task ID at once, the result when completed"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/07-06-mcp-tasks.svg
order: 23
source: demos/03-cs-tools/07-mcp/03-elicitation-and-tasks/readme.md
---

# MCP Tasks: Long-Running Calls

## Content

- The server returns a **task ID at once** and keeps working
- The client **polls** the status and can cancel
- Statuses: **working, input_required, completed**
- A client without tasks gets the **same result in one response**

## Speaker Notes

Tool calls are built for answers in seconds. Microsoft Foundry ends a non-streaming MCP tool call after 100 seconds, and the usual workaround of a start tool and a status tool makes the model poll.

MCP Tasks: the server accepts the long call, returns a task ID at once like a claim ticket and keeps working. The client polls at the interval the server names, reads a short status, can cancel, and fetches the result when the status is completed.

Statuses: working while the job runs, input_required when it needs a decision from the user, completed when the result is ready. The server stores the task first, so a dropped connection resumes with the same ID.

Support differs: Foundry agents run long MCP calls in background mode (preview) and Claude Code supports tasks in public beta; the Copilot Studio and Microsoft 365 Copilot pages checked do not name tasks.
