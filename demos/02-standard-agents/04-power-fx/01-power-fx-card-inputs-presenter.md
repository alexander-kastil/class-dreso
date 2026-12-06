# Present: Prepare a Travel Expense Claim with Power Fx

**Guide:** [Prepare a Travel Expense Claim with Power Fx](01-power-fx-card-inputs-demo.md)

**Agents:** [CS-Travel Expense Refund](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/overview)

An expense claim collected on a card has no claim number and dates a database column won't take. You rebuild the expense pilot as CS-Travel Expense Refund and let three Power Fx formulas turn the card input into a claim that is ready to save.

1. Create [CS-Travel Expense Refund](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/overview)

```text
Which costs count as travel expenses on a business trip in Austria?
```

2. Add the [Submit Refund Request](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/adaptive/4bcc3614-591d-4963-b68c-cab63e00c05b) topic
3. Give every claim its own ID in the [Submit Refund Request](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/adaptive/4bcc3614-591d-4963-b68c-cab63e00c05b) topic
4. Turn the card dates into timestamps in the [Submit Refund Request](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/adaptive/4bcc3614-591d-4963-b68c-cab63e00c05b) topic
5. Recap the claim and watch the formulas run in the [Submit Refund Request](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/362c599e-72cd-f111-a05a-7c1e528616d5/adaptive/4bcc3614-591d-4963-b68c-cab63e00c05b) topic

```text
I want to submit a travel expense claim
```
