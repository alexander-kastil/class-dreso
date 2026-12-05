---
slide: "06-01"
topic: 06-computer-use
title: "Computer Use: Screenshot Loop and Guardrails"
subtitle: "Agents operating screens without an API"
layout: diagram
media-source: opus-svg
media-file: demos/03-cs-tools/pptx/images/06-01-computer-use-loop.svg
order: 16
source: demos/03-cs-tools/06-computer-use/readme.md
---

# Computer Use: Screenshot Loop and Guardrails

## Content

- The tool **takes a screenshot, decides, acts** and repeats until done
- Runs on a **Windows machine**: hosted browser, Cloud PC pool or your own
- **Only allow specific websites** and apps; HTTPS enforced by default
- Use dedicated machines with **least privilege**

## Speaker Notes

Some systems have no API and no connector, and people still use them every day by looking at the screen. Computer use gives a Standard agent the same ability through a virtual mouse and keyboard, guided by plain-language instructions.

The loop: the tool takes a screenshot, decides the next action, performs it and repeats until the task is done. Because the model reads the screen, it adapts when a button moves, where a recorded script would break.

Where it runs: every run needs a Windows machine, either the hosted browser (preview), a Cloud PC pool (preview) or your own machine registered in Power Automate.

Guardrails: Only allow specific websites and desktop apps limits a tool to named targets, and Enforce HTTPS is on by default. Use dedicated machines with least privilege, and when the app later gains an API or a connector, replace the tool with it.
