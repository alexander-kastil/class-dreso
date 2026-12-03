# Present: Identify an Employee Once and Reuse It Across HR Topics

**Guide:** [Identify an Employee Once and Reuse It Across HR Topics](demo-hr-buddy-employee-topics.md)

**Agents:** CS-HR Buddy (rebuilt from the original HR Buddy)

- The behavior lives in topics, not in the agent's instructions.
- A topic description, not trigger phrases, picks the topic.
- `Global.EmployeeIdentified` remembers the employee across topics.
- A condition plus **Redirect** sends unknown employees on a detour that runs once per session.
