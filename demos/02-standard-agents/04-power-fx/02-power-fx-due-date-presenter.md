# Present: Calculate a Ticket Due Date with Power Fx

**Guide:** [Calculate a Ticket Due Date with Power Fx](02-power-fx-due-date-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

A ticket's due date depends on its priority and on weekends, which would take a branch for every case. You replace those branches with four Power Fx formulas that validate the request, map the priority to service days, move the date off a weekend and format it for the user.

1. Collect the priority and validate the description in the [Estimate a ticket due date](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f2c97e52-473a-42ec-8f72-29cd7d5ff53d) topic
2. Map the priority to service days with Switch in the [Estimate a ticket due date](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f2c97e52-473a-42ec-8f72-29cd7d5ff53d) topic
3. Calculate the due date and move it off a weekend in the [Estimate a ticket due date](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f2c97e52-473a-42ec-8f72-29cd7d5ff53d) topic
4. Format the date and reply in the [Estimate a ticket due date](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f2c97e52-473a-42ec-8f72-29cd7d5ff53d) topic
5. Test the formulas and watch the variables

```text
When will my ticket be done?
```

```text
broken
```

```text
My docking station stopped charging the laptop after this morning's update.
```
