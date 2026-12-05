---
slide: "04-04"
topic: 04-foundry-agents
title: "Foundry agents and Copilot Studio agents"
subtitle: "Who builds, where it runs and how it reaches users"
layout: diagram
media-source: nano-banana
media-file: demos/04-agents-in-depth/pptx/images/04-04-maker-developer-split.jpg
subject: people-talk
visual-prompt: >
  A Power Platform maker and two software developers stand at a white wall board in a bright modern office, the board split into two halves of blank pastel cards, the maker handing one blank card across the middle line to a developer, laptops closed on a white side table, no writing on the cards, 2:3 portrait, subject centred.
order: 16
source: demos/04-agents-in-depth/04-foundry-agents/readme.md
---

# Foundry agents and Copilot Studio agents

## Content

- The maker keeps the conversation, the channels and the routing; the developer team keeps the specialist's model, tools and versions

## Speaker Notes

Both platforms build agents from instructions, a model and tools, and the shared words confuse mixed teams. The difference is who builds, where it runs and how it reaches users.

Who and where: Foundry agents are built by developers and AI engineers in a Foundry project in an Azure subscription. Standard Copilot Studio agents are built by makers in a Power Platform environment, inside a solution.

Behavior and models: a Foundry agent picks any deployed model from the Foundry catalog, and hosted agents add custom code. A Copilot Studio agent combines instructions, topics, knowledge, tools and agent flows on the models Copilot Studio offers.

Reaching users and paying: Foundry speaks endpoint protocols and bills Azure consumption under Azure RBAC. Copilot Studio publishes to channels such as Teams, websites and telephony, bills Copilot Credits and follows Power Platform security and data policies.

Where they meet: a Copilot Studio agent connects a Foundry agent as a specialist, and each team keeps its own part.
