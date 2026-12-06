# Present: Collect a Software Request with an Adaptive Card

**Guide:** [Collect a Software Request with an Adaptive Card](02-adaptive-card-form-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

A software request needs a product, a date and a business reason, and three chat turns invite half answers. You build one card from JSON that collects all three, check the variables it returns, personalize it with Power Fx and show what happens when the user types instead.

1. Build the card from JSON in the [Request software](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f0ab669f-5d22-4fcf-822f-cdd95b076703) topic
2. Check the variables the card returns in the [Request software](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f0ab669f-5d22-4fcf-822f-cdd95b076703) topic
3. Confirm the submission in a message in the [Request software](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f0ab669f-5d22-4fcf-822f-cdd95b076703) topic

```text
I need to request software
```

4. Personalize the card with Power Fx in the [Request software](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f0ab669f-5d22-4fcf-822f-cdd95b076703) topic
5. Handle a user who types while the card waits in the [Request software](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f0ab669f-5d22-4fcf-822f-cdd95b076703) topic

```text
asdf
```

```text
How do I fix a OneDrive sync error?
```
