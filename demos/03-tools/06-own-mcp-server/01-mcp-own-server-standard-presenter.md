# Present: Schedule Restaurant Staff Through an HR MCP Server

**Guide:** [Schedule Restaurant Staff Through an HR MCP Server](01-mcp-own-server-standard-demo.md)

**Agents:** [CS-Restaurant HR Manager](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d14ea3dc-72cd-f111-a05a-7c1e528616d5/overview)

A restaurant manager plans shifts from a staff export that is out of date by Friday. You build CS-Restaurant HR Manager, connect the restaurant's own HR MCP server, find staff for a shift, book the shifts after a confirmation and email the schedule.

1. Create the [CS-Restaurant HR Manager](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d14ea3dc-72cd-f111-a05a-7c1e528616d5/overview) agent
2. Connect the HR MCP server with the onboarding wizard in the [CS-HR MCP Server](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d14ea3dc-72cd-f111-a05a-7c1e528616d5/actions-adaptive/c4fd4d0e-8314-4166-9448-90b6a1aaad0a/details) tool
3. Read the tools the server publishes in the [CS-HR MCP Server](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d14ea3dc-72cd-f111-a05a-7c1e528616d5/actions-adaptive/c4fd4d0e-8314-4166-9448-90b6a1aaad0a/details) tool
4. Find staff for a shift

```text
We need a bartender and a waiter for Friday evening. Who on the team can cover those roles, and which languages do they speak?
```

5. Book the shifts after a confirmation

```text
Put Sofia Fernandez on the bar and Luca Rossi on waiter duty on 2026-11-06, both starting at 14:00.
```

```text
Yes, book both shifts.
```

6. Send the schedule with an email tool in the [CS-Send an email](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d14ea3dc-72cd-f111-a05a-7c1e528616d5/actions-adaptive/41716be1-1d23-4772-b9f9-9d6f3bc2465d/details) tool

```text
Send the schedule for 2026-11-06 by email to <your test mailbox address>.
```
