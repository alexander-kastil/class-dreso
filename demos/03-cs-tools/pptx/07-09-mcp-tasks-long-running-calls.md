---
slide: "07-09"
topic: 07-mcp
title: "MCP Tasks: long-running calls"
subtitle: "A task ID at once, the result when it is completed"
layout: diagram-full
media-source: existing
media-file: demos/03-cs-tools/pptx/images/07-09-mcp-tasks-crop.png
order: 27
source: demos/03-cs-tools/07-mcp/03-elicitation-and-tasks/readme.md
crop-of: demos/03-cs-tools/07-mcp/03-elicitation-and-tasks/_images/elicitation-and-tasks-overview.svg
---

# MCP Tasks: long-running calls

## Content

- run_reorder_check returns a task ID at once, reports working, then completed; a client without tasks gets the same list in one response

## Speaker Notes

Tool calls are built for answers in seconds. Microsoft Foundry ends a non-streaming MCP tool call after 100 seconds, and the usual workaround of a start tool and a status tool makes the model poll.

MCP Tasks: the server accepts the long call, returns a task ID at once like a claim ticket and keeps working. The client polls at the interval the server names, reads a short status, can cancel, and fetches the result when the status is completed.

Statuses: working while the job runs, input_required when it needs a decision from the user, completed when the result is ready. The server stores the task first, so a dropped connection resumes with the same ID.

The food catalog: run_reorder_check compares every dish with its minimum stock and returns a reorder quantity of minStock minus stock; as a task it reports checked n of m items. The picture is the lower half of the elicitation and tasks demo overview.

Support: Foundry agents run long MCP calls in background mode (preview); Claude Code supports tasks in public beta; the Copilot Studio and Microsoft 365 Copilot pages checked do not name tasks.
