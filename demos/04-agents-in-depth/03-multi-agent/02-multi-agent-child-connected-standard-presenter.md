# Present: Route Requests to Child and Connected Agents

**Guide:** [Route Requests to Child and Connected Agents](02-multi-agent-child-connected-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview) (parent), Account Access (child), [Grey Logistics Software Licensing](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/c63e668e-6992-44c2-aaf0-599e6aca3727/overview) (connected)

A help desk that owns every IT domain grows overlapping topics and starts picking the wrong one. You route account problems to a child agent and licensing questions to a connected agent another team owns, then trace each route in the activity map.

1. Give the parent a routing pattern in [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)
2. Add a child agent for [account access](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/agents/ca5eb09e-71fc-428b-aa95-fbf29bcb1a29/details)

```text
I typed my password wrong too often and now I'm locked out. What can I do?
```

3. Connect a specialist another team owns in [Grey Logistics Software Licensing](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/agents/3a1f576a-478b-473a-a218-7fb31cf4974f/details)

```text
Can I get a Visio license?
```

```text
I'm locked out of my account, and once I'm back in I also need Project for my new role.
```

4. Test outside every domain and switch a specialist off

```text
What is on the canteen menu today?
```
