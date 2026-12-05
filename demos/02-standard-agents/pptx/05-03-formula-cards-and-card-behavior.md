---
slide: "05-03"
topic: 05-adaptive-cards
title: "Formula Cards and Card Behavior"
subtitle: "Dynamic cards with Power Fx and cards that wait for input"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/05-03-formula-cards.svg
order: 17
source: demos/02-standard-agents/05-adaptive-cards/readme.md
---

# Formula Cards and Card Behavior

## Content

- **Formula** turns the card JSON into a Power Fx record
- Values come from variables, rows from a **table variable**
- The switch is one way: save the JSON first
- A typed message while a card waits is an **invalid response**

## Speaker Notes

A card written as JSON is static: every user sees the same text. Formula cards make it dynamic.

Formula: switching the node to Formula in the Adaptive Card node properties converts the JSON into a Power Fx record. Any value can then come from a variable, such as a title from Topic.Title or a greeting with System.User.DisplayName.

One way: once you edit in the formula panel you can't return to the original JSON. Save a copy of the JSON first, in your notes or as a comment in the node.

Table rows: the formula form is also how you build display cards whose rows come from a table variable.

Waiting cards: a message typed while a card waits counts as an invalid response unless it triggers an interruption. How many reprompts defaults to Repeat up to 2 times, and Allow switching to another topic sends the card again when the other topic ends.
