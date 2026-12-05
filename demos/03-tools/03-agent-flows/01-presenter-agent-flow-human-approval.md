# Present: Rebuild the Health Advisor with Two Agent Flows

**Guide:** [Rebuild the Health Advisor with Two Agent Flows](01-demo-agent-flow-human-approval.md)

**Agents:** [CS-Health Advisor](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/overview)

A health responder that judges symptoms freely gives two employees with the same complaint two different answers, and posts before anyone has checked. You rebuild CS-Health Advisor so one agent flow classifies the symptoms, the topic branches on its outcome, and a second flow waits for a reviewer before it posts to Teams.

1. Create CS-Health Advisor with its knowledge
2. Collect age, gender and symptoms in a topic
3. Build the CS-Summarize Patient Symptoms flow
4. Call the flow from the topic and branch on the Outcome
5. Build the CS-Post to teams flow with a review step
6. Save the advice to Teams from a topic
