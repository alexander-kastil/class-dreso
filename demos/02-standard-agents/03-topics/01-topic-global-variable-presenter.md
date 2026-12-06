# Present: Identify an Employee Once and Reuse It Across HR Topics

**Guide:** [Identify an Employee Once and Reuse It Across HR Topics](01-topic-global-variable-demo.md)

**Agents:** [CS-HR Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/3124d03e-72cd-f111-a05a-7c1e528616d5/overview)

HR Buddy should ask for an employee's details once, not in every conversation. You rebuild two topics in CS-HR Buddy: one collects the data and marks the employee as identified, the other checks that flag and detours unknown employees before it hands out a reward.

1. Create [CS-HR Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/3124d03e-72cd-f111-a05a-7c1e528616d5/overview) with its HR knowledge
2. Build the [Collect Employee Data](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/3124d03e-72cd-f111-a05a-7c1e528616d5/adaptive/fdcbf08f-1946-420c-bad7-c7589270e97d) questions
3. Confirm the leave and mark the employee as identified in the [Collect Employee Data](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/3124d03e-72cd-f111-a05a-7c1e528616d5/adaptive/fdcbf08f-1946-420c-bad7-c7589270e97d) topic

```text
add employee information
```

4. Redirect unknown employees from the [Collect Employee rewards](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/3124d03e-72cd-f111-a05a-7c1e528616d5/adaptive/01f02888-d11b-4142-b914-91639030ee5a) topic
5. Watch the detour run once

```text
claim my employee reward
```

```text
redeem employee points
```
