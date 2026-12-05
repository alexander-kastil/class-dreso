---
slide: "02-03"
topic: 02-knowledge
title: "Grounded and Ungrounded Answers"
subtitle: "What Allow ungrounded responses changes"
layout: content
media-source: existing
media-file: demos/02-standard-agents/pptx/images/02-03-grounded-and-ungrounded-answers.jpg
order: 8
source: demos/02-standard-agents/02-knowledge/readme.md
---

# Grounded and Ungrounded Answers

## Content

- An ungrounded answer sounds just as right as a grounded one, so open the **citation**: the cited file proves grounding

## Speaker Notes

One setting decides what happens when no source finds anything: Allow ungrounded responses, in the Knowledge section of the Generative AI settings page. It is on for a new agent.

Setting on: the model may answer from its general knowledge without a citation. Such an answer reads as confidently as a grounded one.

Setting off: a turn that used no source or tool is blocked and the Fallback topic answers. Only an answer with an in-text citation counts as grounded.

Citations: instructions that tell the model to omit sources, or force a rigid format such as JSON, can suppress citations and make answers disappear. An instruction to always cite sources keeps them consistent.

Related settings: content moderation sets the filter from Lowest to Highest, and tenant graph grounding with semantic search improves SharePoint retrieval. Semantic search needs Authenticate with Microsoft and a Microsoft 365 Copilot license in the tenant.
