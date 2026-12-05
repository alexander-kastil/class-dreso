---
slide: "05-01"
topic: 05-adaptive-cards
title: "Adaptive Card or Question Node"
subtitle: "Several values in one submit, or one value per turn"
layout: content
media-source: existing
media-file: demos/02-standard-agents/pptx/images/05-01-adaptive-card-or-question-node.jpg
order: 15
source: demos/02-standard-agents/05-adaptive-cards/readme.md
---

# Adaptive Card or Question Node

## Content

- An **Adaptive Card** asks for several values at once and returns them as variables after one submit

## Speaker Notes

An Adaptive Card is a JSON form the host renders natively, in Teams, on a website or in Copilot Chat. It changes how a topic asks for input.

Question node: one question per value and one turn each, the better choice for a single conversational value. Many values asked this way take many turns.

Adaptive Card node: Ask with Adaptive Card shows the whole form at once and needs at least one submit button. The values arrive in the topic as variables after one submit.

Display cards: a card attached to a Message or Question node only shows information and needs no submit button. A ticket summary or an order status are typical.

Schema versions: Copilot Studio supports schema 1.6 and earlier, but Teams renders up to 1.5. Design for the lowest version among your channels, which for most internal agents means Teams.
