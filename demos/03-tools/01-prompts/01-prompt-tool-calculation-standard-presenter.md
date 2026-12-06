# Present: Calculate the Canteen Order with a Prompt

**Guide:** [Calculate the Canteen Order with a Prompt](01-prompt-tool-calculation-standard-demo.md)

**Agents:** [CS-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/overview)

CS-Food Stock Buddy knows the demand, but someone still works out what to buy. You give it a prompt that takes demand and stock as JSON and returns the quantity to order per dish, called from a topic without asking the user. The stock is a sample table until the REST API demo swaps in the live catalog.

1. Create the [CS-Calculate food to order](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/actions-adaptive/5a93d28d-ff4a-4d05-b93d-0cef67fa5525/details) prompt
2. Describe the [prompt](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/actions-adaptive/5a93d28d-ff4a-4d05-b93d-0cef67fa5525/details) for the orchestrator
3. Hold the stock in a Set sample stock node in the [Calculate order quantity](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/bc74a1e2-9a96-4517-905c-48004ccaf9a9) topic
4. Call the prompt from the [Calculate order quantity](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/adaptive/bc74a1e2-9a96-4517-905c-48004ccaf9a9) topic
5. Run the order from demand to quantities

```text
I want to submit demand
```

```text
Calculate quantity to order
```

```text
Calculate food to order: we need 10 Pad Ka Prao, we have 5 in stock and keep at least 2.
```
