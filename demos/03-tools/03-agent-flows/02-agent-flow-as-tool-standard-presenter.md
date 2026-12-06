# Present: Build an Agent Flow and Call It from an Agent

**Guide:** [Build an Agent Flow and Call It from an Agent](02-agent-flow-as-tool-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

Tickets logged by improvisation end up with different priorities and sometimes without a confirmation email. You build the ticket-logging sequence once as an agent flow, hand it to the help desk as a tool, and trace the call from a conversation.

1. Start a [Log help desk ticket](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agent-flows/5ce3f51d-d2f0-f111-84e9-7c1e528616d5/overview) flow that an agent can call
2. Classify, confirm and respond in a fixed order in the [Log help desk ticket](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agent-flows/5ce3f51d-d2f0-f111-84e9-7c1e528616d5/overview) flow
3. Hand the flow to the agent as a [Log help desk ticket](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/7683ce5b-bcab-4415-9310-9f6a6b20b5a4/details) tool
4. Log a ticket from a conversation and trace the call

```text
My laptop won't connect to the VPN, so I can't work at all today. Please log a ticket.
```

```text
Also, could you order me a second monitor?
```
