---
slide: "01-02"
topic: 01-monitoring
title: "Session Evidence: Transcripts and Activity Trace"
subtitle: "From a signal on the Overview to the cause of one failure"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/01-02-session-evidence.svg
order: 4
source: demos/05-maintaining/01-monitoring/readme.md
---

# Session Evidence: Transcripts and Activity Trace

## Content

- A drop in the success rate starts the search
- The **transcript** shows the outcome, **View activity history** the trace
- **Runtime failure**: an authentication error, a timeout, an empty tool result
- **Quality defect**: the wrong tool, the wrong source, the wrong refusal
- Failures that repeat become **test cases**

## Speaker Notes

A signal on the Overview raises a question, and only the evidence of one session answers it.

Transcript and trace: the Sessions list opens the transcript with its outcome; for a harness agent View activity history shows each reasoning step and tool call with its duration and credits, and a Standard agent adds Outcome reasoning (preview). Reading transcripts needs the Bot Transcript Viewer role and the transcript setting of the environment.

Runtime failure: the platform or an integration let the agent down, so the owner of the connection or service fixes it.

Quality defect: everything worked and the agent still answered badly, so the fix goes into its instructions, tools or knowledge.

Patterns: download the sessions of a period, group the failures that repeat, and keep each group as a test case with the expected response.
