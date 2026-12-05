---
slide: "02-01"
topic: 02-evaluations
title: "Test Sets and the CSV Template"
subtitle: "Test case, test set, test method, user profile and run"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/02-01-test-sets.svg
order: 6
source: demos/05-maintaining/02-evaluations/readme.md
---

# Test Sets and the CSV Template

## Content

- A **test case** is a question, optionally with the expected response
- A **test set** groups cases with up to five **test methods**
- **Single response** grades the first reply, **conversation** the whole exchange
- Fill a set from a CSV, a generator, the test chat or by hand
- Each **run** uses one **user profile** with its connections

## Speaker Notes

Evaluation turns an impression into a repeatable score you can compare before and after every change.

The parts: a test case, a test set with its test methods, the user profile whose connections the run uses, and the run with its scores and date.

Single response or conversation: single response sends each question in a fresh conversation and suits facts, refusals and routes; conversation grades a multi-turn exchange.

Sources: generators read the same description and instructions as the agent, so they miss the guardrails nobody wrote down. Generate to discover scenarios, then add the hard cases by hand.

The CSV: the template carries question and expected response columns, and test methods travel only as a comment line, so add them again after an import.
