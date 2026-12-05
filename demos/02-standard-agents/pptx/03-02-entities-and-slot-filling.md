---
slide: "03-02"
topic: 03-topics
title: "Entities and Slot Filling"
subtitle: "Prebuilt, closed list and regular expression entities"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/03-02-entities-slot-filling.svg
order: 11
source: demos/02-standard-agents/03-topics/readme.md
---

# Entities and Slot Filling

## Content

- An **entity** recognizes a type of information in a message
- **Prebuilt** entities cover email, dates, names, numbers, money
- **Closed list** and **regular expression** entities are custom
- **Slot filling** puts a recognized value into a question's variable

## Speaker Notes

Entities let a topic understand values instead of raw text, so a question accepts many ways of writing the same thing.

Prebuilt entities: Copilot Studio ships entities such as Email, Date and time, Person name, Phone number, City, Number and Money. Each one turns the many ways people write a value into one value.

Custom entities: a closed list holds a fixed set of values with synonyms, and Smart matching adds fuzzy matching for misspellings. A regular expression entity matches one format in .NET syntax, case insensitive with the (?i) option.

Slot filling: a recognized value fills the variable of a Question node, and proactive slot filling skips questions the first message already answered. The Skip behavior property chooses between Allow question to be skipped and Ask every time.

Limitation: with generative orchestration, tools and topics don't yet accept closed list or regex entities as input parameters. Collect such values with a Question node inside the topic.
