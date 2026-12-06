# Present: Answer Return Requests from a Shared Mailbox with an Autonomous Agent

**Guide:** [Answer Return Requests from a Shared Mailbox with an Autonomous Agent](01-autonomous-agent-mail-standard-demo.md)

**Agents:** [CS-Returns Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ef2c30e4-83cd-f111-a05a-7c1e528616d5/overview)

Return requests wait in a shared mailbox until someone reads each one and types a reply. You rebuild CS-Returns Agent so it wakes for every new email, checks the request against the returns policy and replies by mail, with nobody in the chat.

1. Create [CS-Returns Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ef2c30e4-83cd-f111-a05a-7c1e528616d5/overview) and set its boundaries

```text
Can you help me book a flight to Rome next week?
```

2. Ground the answers in the returns policy in the [returns-policy.docx](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ef2c30e4-83cd-f111-a05a-7c1e528616d5/knowledge) knowledge source

```text
I bought wireless headphones 20 days ago and the left earbud stopped charging. Can I return them for a refund?
```

3. Give the agent a [CS-Work IQ Mail](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ef2c30e4-83cd-f111-a05a-7c1e528616d5/actions-adaptive/ec3dca86-aa8b-44df-83fe-76f60a3fb4ef/details) tool that works without a user

```text

8. Start a new test conversation and send this message.
```

4. Wake the agent for every new email in the shared mailbox in the [When a new email arrives in a shared mailbox (V2)](https://make.powerautomate.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/flows/c23745d7-90d7-f111-a05b-7c1e528616d5) trigger
5. Replay a real email and read the plan

```text
Subject: Return request for order 10482

Hello, I bought wireless headphones in your web shop 20 days ago. The left earbud stopped charging. Can I return them for a refund?

Kind regards,
Maria Huber
```

6. Look behind the [When a new email arrives in a shared mailbox (V2)](https://make.powerautomate.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/flows/c23745d7-90d7-f111-a05b-7c1e528616d5) trigger, publish and watch it work alone
