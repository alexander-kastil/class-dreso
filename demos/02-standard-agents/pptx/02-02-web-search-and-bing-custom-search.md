---
slide: "02-02"
topic: 02-knowledge
title: "Web Search and Bing Custom Search"
subtitle: "Public website sources, Bing Custom Search and Web Search"
layout: diagram
media-source: opus-svg
media-file: demos/02-standard-agents/pptx/images/02-02-web-search-scopes.svg
order: 7
source: demos/02-standard-agents/02-knowledge/readme.md
---

# Web Search and Bing Custom Search

## Content

- A **public website** source searches Bing within your URL
- **Bing Custom Search** includes or excludes sites you choose
- **Web Search** covers every public site Bing indexes
- Bing queries leave the **enterprise boundary**

## Speaker Notes

Three settings let an agent answer from the public web, and they differ in how much of it they search.

Public website: the source searches Bing restricted to the URL you add, at most two levels deep. A query over 2,048 characters skips the search, and Learn asks you to confirm which websites your organization owns.

Bing Custom Search: you build a search instance that includes or excludes sites and pins answers, then add its Configuration ID under Add knowledge, Advanced. It turns off your public website sources, and with generative orchestration it works only inside a generative answers node.

Web Search: the setting searches all public websites Bing indexes and needs generative orchestration. Its results are interleaved with your public website sources.

Boundary: Bing queries leave your enterprise boundary under Bing's own terms. Administrators can turn Bing search off in the Power Platform admin center.
