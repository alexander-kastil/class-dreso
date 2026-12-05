---
slide: "01-02"
topic: 01-intro
title: "Cowork access and the spending policy"
subtitle: "A spending policy that selects Cowork"
layout: diagram
media-source: existing
media-file: demos/06-cowork/pptx/images/01-02-setting-up-cowork-access.jpg
order: 4
source: demos/06-cowork/01-intro/readme.md
---

# Cowork access and the spending policy

## Content

- Every pilot user and the setup admin need a **Microsoft 365 Copilot license**
- Turn on **usage-based billing** under Copilot > Cost Management
- A **spending policy** scoped to the pilot group with Cowork selected grants access; one credit is enough
- **Anthropic models** and **Frontier** are optional for access
- The **discovery** setting controls visibility only

## Speaker Notes

Before anyone opens Cowork, a tenant admin enables a few things, and this is admin work rather than maker work. A user gets Cowork when a spending policy that selects Cowork covers them.

Copilot license: every pilot user, and the admin account doing the setup, needs an active Microsoft 365 Copilot license. Global or Billing administrators create spending policies; AI or License administrators can edit them but not create them.

Usage-based billing: a Global or Billing administrator opens Copilot > Cost Management in the Microsoft 365 admin center and selects Get Started. Cowork is metered in Copilot Credits, not a per-user seat.

Spending policy: scope it to your pilot group and select Cowork under Select agents and services. A one-credit limit grants access, and a per-user limit keeps one person from draining the whole budget.

Optional settings: Anthropic models default to No users in the EU, EFTA and the UK and are excluded from the EU Data Boundary, so route that choice through compliance review. Frontier is needed only for the App skill and GPT 5.5.

Discovery: the AI experiences enabled by usage-based billing setting controls visibility only. If Cowork still does not appear, first check whether the user is in scope of a spending policy that selects Cowork.
