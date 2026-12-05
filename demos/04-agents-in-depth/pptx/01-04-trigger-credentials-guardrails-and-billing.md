---
slide: "01-04"
topic: 01-autonomous-agents
title: "Trigger credentials, guardrails and billing"
subtitle: "Triggers run on the author's credentials, and every payload is billed"
layout: diagram
media-source: existing
media-file: demos/04-agents-in-depth/pptx/images/01-04-trigger-credentials-guardrails-and-billing.png
order: 5
source: demos/04-agents-in-depth/01-autonomous-agents/readme.md
---

# Trigger credentials, guardrails and billing

## Content

- Event triggers use the **author's credentials**
- Give the agent only the tools this job needs
- Filter the event, approve risky steps, audit each run
- Every payload is a **message**, every step an **action**

## Speaker Notes

Autonomy changes the security and the billing picture. Nobody watches the run, so the guardrails have to be in place before the trigger goes live, and every event costs something whether or not a person is involved.

Credentials: event triggers can only use the agent author's credentials. Before publishing, Copilot Studio warns about this, and editors get access to the connections embedded in the flows and triggers. Anyone who can reach the published agent might see data through those credentials.

Least privilege: give the agent only the tools and permissions this job needs, read-only where reading is enough. Review the trigger's scope and the agent's tools before every publish.

Filter, approve, audit: narrow the trigger parameters to one list or one folder, check that the event is authentic and expected, route high-stakes steps through an approval in an agent flow, and review the Activity page, whose Last step column names the tool each run used.

Cost: every trigger payload counts as a message. A Recurrence trigger every ten minutes sends 144 messages a day before the agent has done anything useful, and the steps it then takes are billed as agent actions at 5 Copilot Credits each. Frequent triggers also count against quotas, so keep intervals as long as the business allows.
