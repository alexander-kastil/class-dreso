# Present: Connect Your Travel Specialists Behind One Front Door

**Guide:** [Connect Your Travel Specialists Behind One Front Door](01-multi-agent-front-door-standard-demo.md)

**Agents:** [CS-Business Travel Planner](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/8f9d08ee-83cd-f111-a05a-7c1e528616d5/overview), connecting [CS-Travel Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/overview), [CS-Health Advisor](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/0092e2cb-83cd-f111-a05a-7c1e528616d5/overview) and [CS-Travel Expense Refund](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/overview), plus the child agent Work life balance Buddy

Employees should not need to know that booking, the health check and the expense claim live in three different agents. You build CS-Business Travel Planner, connect the three specialists, add a gym benefits child agent, and trace every question to the agent that answered it.

1. Create [CS-Business Travel Planner](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/8f9d08ee-83cd-f111-a05a-7c1e528616d5/overview)
2. Make the three specialists connectable on the [Connected Agents](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/manage/connectedAgentSettings) page
3. Connect the specialists with routing descriptions on the [Agents](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/8f9d08ee-83cd-f111-a05a-7c1e528616d5/agents) page
4. Add the gym benefits child agent in [Work life balance Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/8f9d08ee-83cd-f111-a05a-7c1e528616d5/agents/b6456b8b-8cf3-490a-bd94-a214b908728a/details)
5. Write the routing instructions in [CS-Business Travel Planner](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/8f9d08ee-83cd-f111-a05a-7c1e528616d5/overview)
6. Prove every route in the activity map

```text
I need to get from Vienna to Budapest on May 12 for two colleagues. Can you book it, and what can we see there in the evening?
```

```text
I'm 42, male, and I have a mild cold with a sore throat. Should I still travel to Budapest tomorrow?
```

```text
What is the official daily allowance for a business trip within Austria?
```

```text
Is there a gym I can use for free in Budapest after work?
```

```text
What is on the canteen menu today?
```
