---
slide: "03-01"
topic: 03-topics
title: "Topics and Generative Answers"
subtitle: "How orchestration picks a topic or knowledge for each message"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/03-01-topic-or-knowledge.svg
order: 10
source: demos/02-standard-agents/03-topics/readme.md
---

# Topics and Generative Answers

## Content

- A **topic** runs a fixed path of nodes: questions, messages, conditions
- **Generative answers** cover open questions over your knowledge
- Generative orchestration picks a topic by its **description**
- Classic orchestration matches **trigger phrases**

## Speaker Notes

Knowledge answers open questions, but some requests must follow a fixed path every time. Topics carry those conversations.

Topic: a topic asks the questions you wrote in your order, checks each answer and replies with exactly the message you designed. System topics come with every agent, and custom topics are the ones you add.

Generative answers: open-ended questions go to knowledge through a generative answers node. The answer cites the sources it used.

Descriptions: under generative orchestration the Trigger node switches to The agent chooses, and the topic needs a description of its purpose. Overlapping descriptions lead to unpredictable choices, so say what each topic does and doesn't do.

Trigger phrases: classic orchestration matches the user's message against 5 to 10 trigger phrases per topic, by meaning rather than exact words. With no match, Conversational boosting searches knowledge and then the Fallback topic answers.
