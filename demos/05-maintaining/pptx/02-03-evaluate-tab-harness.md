---
slide: "02-03"
topic: 02-evaluations
title: "Evaluate Tab of a Copilot Harness Agent"
subtitle: "The same test method family with tighter limits"
layout: split-code
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/02-03-evaluate-tab-harness.svg
order: 8
source: demos/05-maintaining/02-evaluations/readme.md
---

# Evaluate Tab of a Copilot Harness Agent

## Content

- Up to 20 conversations per set, six question and answer pairs each
- Methods: General quality, Content safety, Compare meaning, Capability use, Keyword match, Text similarity, Exact match, Classification
```csv
conversationNumber,question,response
1,"Which expenses need a receipt?","Every expense above 25 EUR."
1,"And a taxi ride of 18 EUR?","No receipt is needed."
```

## Speaker Notes

Copilot harness agents open with Build, Preview, Evaluate and Monitor, and the Evaluate tab is in preview.

Test sets: a CSV of up to 5 MB, an AI-generated set or cases written by hand. Rows with the same conversation number form one multi-turn case.

Test methods: up to five per evaluation, with General quality as the default. The harness keeps the Learn names, so Compare meaning is the Standard Meaning match.

User profile: runs use the signed-in user only, and agents with manual authentication are not supported.

Cost: the tab estimates credits per run and per case, and evaluation runs appear separately in the credit breakdown of the Monitor tab.
