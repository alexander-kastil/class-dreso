---
slide: "03-02"
topic: 03-multi-agent
title: "Descriptions the planner routes on"
subtitle: "What it does, for whom, and what it does not do"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/03-02-descriptions-the-planner-routes-on.png
order: 8
source: demos/04-agents-in-depth/03-multi-agent/readme.md
---

# Descriptions the planner routes on

## Content

- The planner matches intent to **descriptions**, not phrases
- One or two sentences, active voice, the user's own words
- Name what is **out of scope** so neighbors don't overlap
- Overlap makes the pick random; nobody asks the user

## Speaker Notes

Under generative orchestration you don't predict every phrasing a user might type. You describe what each topic, tool and agent does, and the planner matches the request to those descriptions.

Descriptions: Learn names the description as the most important factor in the planner's choice, followed by the name and by the names and descriptions of inputs and outputs.

Writing one: active voice, one or two sentences, the keywords a user would actually type, and a distinct name that is a short phrase. "Answer Question: this tool can answer questions" routes at random.

Out of scope: "Current Weather: provides the current temperature and conditions for any location; forecasts for future days are out of scope" routes precisely, because it claims a territory and says where it ends.

Overlap: when two descriptions sound alike, the planner picks one and the choice becomes unpredictable. The generative planner doesn't call the Multiple Topics Matched system topic, so nobody asks the user. Rewrite until each description claims its own territory, then test with the phrasing real users use.
