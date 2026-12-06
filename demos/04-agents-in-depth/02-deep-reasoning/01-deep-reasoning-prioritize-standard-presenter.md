# Present: Prioritize a Ticket Backlog with Deep Reasoning

**Guide:** [Prioritize a Ticket Backlog with Deep Reasoning](01-deep-reasoning-prioritize-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview), deep reasoning off at the start

A backlog ranked by priority alone hides an overdue ticket. You give the help desk the ranking job twice, on the default model and with `reason` on the ranking step, and compare both plans in the activity map.

1. Record a baseline on the default model

```text
It is Tuesday 10:00. Put this backlog in the order the team should work on it.
T-101, Tuesday 09:40: Printer on floor 3 jams. The printer on floor 2 works.
T-102, Monday 18:30: A new hire starting Thursday needs a laptop.
T-103, Tuesday 09:15: Board member Anna Berger cannot open Outlook on her laptop. Webmail works.
T-104, Tuesday 07:30: A sales rep cannot sign in to the CRM at all. No workaround.
T-105, Tuesday 09:50: Three people in Finance reported a suspicious email with a link. One of them clicked it.
T-106, Monday 08:00: Request for a Visio license.
T-107, Monday 15:00: The shared drive is slow for the marketing team of 12 people, but they can still use it.
T-108, Tuesday 08:30: A developer's laptop won't boot.
T-109, Monday 09:00: A monitor flickers. The second monitor works.
```

2. Turn on deep reasoning and scope it to one step on the [Generative AI](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/manage/advancedSettings) page
3. Read the reasoning and compare the two answers
4. Prove the fast path is still fast

```text
How do I connect my phone to the guest Wi-Fi?
```
