# Present: Rebuild the Health Advisor with Two Agent Flows

**Guide:** [Rebuild the Health Advisor with Two Agent Flows](01-agent-flow-human-approval-standard-demo.md)

**Agents:** [CS-Health Advisor](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/overview)

A health responder that judges symptoms freely gives two employees with the same complaint two different answers, and posts before anyone has checked. You rebuild CS-Health Advisor so one agent flow classifies the symptoms, the topic branches on its outcome, and a second flow waits for a reviewer before it posts to Teams.

1. Create [CS-Health Advisor](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/overview) with its knowledge

```text
What are the benefits of intermittent fasting?
```

2. Collect age, gender and symptoms in a [Check Symptoms](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/adaptive/73be1dd4-424e-4036-b09a-33a9ed6052b5) topic
3. Build the [CS-Summarize Patient Symptoms](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agent-flows/a547f81c-8acd-f111-a05a-7c1e528616d5/overview) flow
4. Call the flow from the [Check Symptoms](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/adaptive/73be1dd4-424e-4036-b09a-33a9ed6052b5) topic and branch on the Outcome
5. Build the [CS-Post to teams](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agent-flows/0afefe22-8acd-f111-a05a-7c1e528616d5/overview) flow with a review step
6. Save the advice to Teams from a [Post to teams](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/adaptive/90cd60bd-68b5-40fc-867c-6c28312ea31e) topic

```text
Can you save this information to my teams
```
