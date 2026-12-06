# Present: Collect a Canteen Order Demand on an Adaptive Card

**Guide:** [Collect a Canteen Order Demand on an Adaptive Card](01-adaptive-card-number-inputs-demo.md)

**Agents:** [CS-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/overview)

The canteen manager sends the week's demand as chat text that someone retypes. You build CS-Food Stock Buddy with one Adaptive Card that takes a number per dish and keeps the demand as typed variables for the order calculation that follows.

1. Create [CS-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/overview)
2. Create the [Submit Demand](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/2e243885-ae3c-4c26-a48b-3b5ee5eef410) topic
3. Add the nine-dish demand card in the [Submit Demand](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/2e243885-ae3c-4c26-a48b-3b5ee5eef410) topic
4. Bind the card outputs to typed variables in the [Submit Demand](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/2e243885-ae3c-4c26-a48b-3b5ee5eef410) topic
5. Keep the demand for the rest of the agent in the [Submit Demand](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/2e243885-ae3c-4c26-a48b-3b5ee5eef410) topic
6. Submit a demand in the test chat

```text
I want to submit demand
```
