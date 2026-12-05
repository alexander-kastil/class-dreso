---
slide: "02-01"
topic: 02-deep-reasoning
title: "Deep reasoning and the reason keyword"
subtitle: "A reasoning model for the one step that weighs several rules"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/02-01-the-reason-keyword-on-one-step.png
order: 6
source: demos/04-agents-in-depth/02-deep-reasoning/readme.md
---

# Deep reasoning and the reason keyword

## Content

- Switch on **Deep reasoning** in Settings, on generative orchestration
- Write `reason` into the one step that weighs the rules
- The **activity map** shows a deep reasoning node on that step
- Skip it for lookups, FAQs, fixed rules and phone lines

## Speaker Notes

Most agent steps are quick: look something up, call a tool, answer. A few steps weigh several rules at once, such as ranking options under constraints, and a fast model tends to jump to a confident shortcut there. A deep reasoning model works the problem through step by step before it answers.

The switch: deep reasoning sits on top of generative orchestration. Turn that on first, then Deep reasoning (preview) in the agent's Settings; it works only in the United States and in the EU outside the United Kingdom.

The keyword: write reason into the one instruction step that has to weigh the rules, such as use reason to choose the best option. That step runs on the reasoning model, Azure OpenAI o3 in Learn's article, and every other step stays on the fast default model.

The check: the activity map shows a deep reasoning node on the step with reason and nowhere else. Compare answers with and without it while you test.

When not: lookups, FAQs and rules applied the same way every time stay on the fast model, an agent flow or a Power Fx condition, and latency-sensitive conversations such as a phone line put reason on no step. A reasoning step is billed at the normal rate plus 10 Copilot Credits per 1,000 tokens of reasoning.
