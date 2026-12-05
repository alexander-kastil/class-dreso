---
slide: "02-02"
topic: 02-evaluations
title: "Test Methods and Run Outcomes"
subtitle: "Which grader catches which failure"
layout: diagram
media-source: existing
photo-link: "demos/05-maintaining/02-evaluations/_images/four-outcomes-two-owners.svg"
media-file: demos/05-maintaining/02-evaluations/_images/four-outcomes-two-owners.svg
order: 7
source: demos/05-maintaining/02-evaluations/readme.md
---

# Test Methods and Run Outcomes

## Content

- Response checks: **Answer quality** and **Content safety**
- Reference comparisons: **Meaning match**, **Text match**, **Keyword match**, **Exact match**
- **Tool use** checks the route, **Custom** grades your own labels
- **Answer quality** never reads the expected response
- **Invalid** and **Error** are about the run, **Pass** and **Fail** about the agent

## Speaker Notes

Choose the method that matches what would make a human reviewer unhappy.

Comparisons: Meaning match accepts any correct phrasing, Text match scores the wording, Exact match fits codes and fixed phrases, Keyword match checks for required terms.

Answer quality: it judges relevance, groundedness, completeness and abstention on its own, so a confident wrong answer can pass and a correct refusal can fail. Pair it with a comparing method.

Outcomes: Invalid means a case lacks the input its method needs, Error means the run failed, for example on authentication. Clear those before judging the agent.

From a failing case to a fix: a wrong fact points at knowledge, a wrong refusal at instructions, a wrong tool at its description; change one thing and re-run the same set.
