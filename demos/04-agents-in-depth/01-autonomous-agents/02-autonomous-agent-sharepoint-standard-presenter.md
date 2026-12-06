# Present: Trigger an Autonomous Agent from a SharePoint List

**Guide:** [Trigger an Autonomous Agent from a SharePoint List](02-autonomous-agent-sharepoint-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

Requests in a SharePoint list sit untouched until someone on the help desk triages them. The help desk agent reads each new item the moment it is created, sets its priority and writes a triage note back to the list, with nobody in the chat.

1. Set boundaries and a [Update help desk request](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/6fb7768f-3628-4b76-8257-4634fa537df0/details) tool that works without a user
2. Add the [When an item is created: New help desk request](https://make.powerautomate.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/flows/e7274474-d3f0-f111-84e9-7c1e528616d5) trigger and its payload instruction
3. Replay a real event and read the plan

```text
Title: VPN down for the whole Graz office
Description: Since 8:30 nobody in the Graz office can connect to the VPN. About 40 people are affected and cannot reach the finance system.
```

4. Look behind the [New help desk request](https://make.powerautomate.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/flows/e7274474-d3f0-f111-84e9-7c1e528616d5) trigger and publish it

```text
Title: Request for a second monitor
Description: I would like a second monitor for my desk in Vienna, room 4.12.
```
