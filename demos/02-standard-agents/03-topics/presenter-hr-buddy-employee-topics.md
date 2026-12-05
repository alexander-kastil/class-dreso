# Present: Identify an Employee Once and Reuse It Across HR Topics

**Guide:** [Identify an Employee Once and Reuse It Across HR Topics](demo-hr-buddy-employee-topics.md)

**Agents:** [CS-HR Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/3124d03e-72cd-f111-a05a-7c1e528616d5/overview)

- The behavior lives in topics, not in the agent's instructions.
- A topic description, not trigger phrases, picks the topic.
- `Global.EmployeeIdentified` remembers the employee across topics.
- A condition plus **Redirect** sends unknown employees on a detour that runs once per session.
