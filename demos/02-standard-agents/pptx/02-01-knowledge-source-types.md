---
slide: "02-01"
topic: 02-knowledge
title: "Knowledge Source Types"
subtitle: "What the agent searches and who can see the content"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/02-01-knowledge-access.svg
order: 6
source: demos/02-standard-agents/02-knowledge/readme.md
---

# Knowledge Source Types

## Content

- **Add knowledge**: websites, files, SharePoint, Dataverse and more
- SharePoint and Dataverse: the **signed-in user's** permissions
- An **uploaded file** answers everyone who chats with the agent
- A **name and description** per source guide the orchestrator

## Speaker Notes

Without knowledge an agent answers from the model's general training and cites nothing your company wrote. Knowledge sources let it search content you point it at and ground the reply with citations.

Source types: the Add knowledge dialog offers public websites, uploaded files, SharePoint, Dataverse, Azure AI Search, real-time connectors and unstructured data. Every source added at agent level lands in the Conversational boosting system topic, so the agent answers from it without any topic work.

Signed-in user: SharePoint, Dataverse and Copilot connector sources use the user's Microsoft Entra ID sign-in, so two people asking the same question can get different answers. This is the column makers underestimate.

Uploaded files: an uploaded file has no such filter, so every user of the agent can be answered from it. Keep its name short, because a long name fails to sync with PropertyLengthTooLong.

Descriptions and oversharing: generative orchestration uses each source's description to decide which source to search, so make it as detailed as possible. A library shared with everyone answers everyone, so give each source a named data owner.
