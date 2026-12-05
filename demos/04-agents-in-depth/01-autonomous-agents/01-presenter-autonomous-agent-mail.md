# Present: Answer Return Requests from a Shared Mailbox with an Autonomous Agent

**Guide:** [Answer Return Requests from a Shared Mailbox with an Autonomous Agent](01-demo-autonomous-agent-mail.md)

**Agents:** [CS-Returns Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/ef2c30e4-83cd-f111-a05a-7c1e528616d5/overview)

Return requests wait in a shared mailbox until someone reads each one and types a reply. You rebuild CS-Returns Agent so it wakes for every new email, checks the request against the returns policy and replies by mail, with nobody in the chat.

1. Create CS-Returns Agent and set its boundaries
2. Ground the answers in the returns policy
3. Give the agent a mail tool that works without a user
4. Wake the agent for every new email in the shared mailbox
5. Replay a real email and read the plan
6. Look behind the trigger, publish and watch it work alone
