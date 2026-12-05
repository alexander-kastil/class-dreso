# Present: Calculate the Canteen Order with a Prompt

**Guide:** [Calculate the Canteen Order with a Prompt](01-demo-prompt-tool-calculation.md)

**Agents:** [CS-Food Stock Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/5c717ca7-72cd-f111-a05a-7c1e528616d5/overview)

CS-Food Stock Buddy knows the demand, but someone still works out what to buy. You give it a prompt that takes demand and stock as JSON and returns the quantity to order per dish, called from a topic without asking the user. The stock is a sample table until the REST API demo swaps in the live catalog.

1. Create the CS-Calculate food to order prompt
2. Describe the prompt for the orchestrator
3. Hold the stock in a Set sample stock node
4. Call the prompt from the topic
5. Run the order from demand to quantities
