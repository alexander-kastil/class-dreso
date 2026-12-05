---
slide: "01-01"
topic: 01-monitoring
title: "Monitor Tab: Standard vs Copilot Harness"
subtitle: "Two harnesses, two sets of production signals"
layout: diagram
media-source: opus-svg
media-file: demos/05-maintaining/pptx/images/01-01-monitor-tab-harnesses.svg
order: 3
source: demos/05-maintaining/01-monitoring/readme.md
---

# Monitor Tab: Standard vs Copilot Harness

## Content

- Standard: Summary, Overview, **Billing**, **Effectiveness**, **Sentiment**, Use, Tool use
- Copilot harness: sessions, success rate, **credits used**, **Reactions**, Trigger and Tool use
- Standard keeps monitor data 360 days and transcripts 28 days
- A harness session appears up to one hour after it ends
- Test-pane activity is excluded from both

## Speaker Notes

Both kinds of agent have a Monitor tab, and they show different things.

Standard agents: the Monitor page shows Summary, Overview, Billing, Savings, Effectiveness, Reactions, Sentiment, Use, Tool use and Knowledge source use.

Copilot harness agents: the Overview counts sessions, daily users, average duration, success rate and credits used, beside Reactions, Sessions, Trigger use and Tool use.

Retention and latency: Standard monitor data stays 360 days and transcripts 28 days; the harness date filter reaches 360 days, session details stay 28 days, and a session appears up to one hour after it ends.

Credits: Learn calls the credit figures estimated, so they show a trend for one agent and billing is reconciled in the Power Platform admin center.
