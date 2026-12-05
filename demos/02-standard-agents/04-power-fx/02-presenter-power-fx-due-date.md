# Present: Calculate a Ticket Due Date with Power Fx

**Guide:** [Calculate a Ticket Due Date with Power Fx](02-demo-power-fx-due-date.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

A ticket's due date depends on its priority and on weekends, which would take a branch for every case. You replace those branches with four Power Fx formulas that validate the request, map the priority to service days, move the date off a weekend and format it for the user.

1. Collect the priority and validate the description
2. Map the priority to service days with Switch
3. Calculate the due date and move it off a weekend
4. Format the date and reply
5. Test the formulas and watch the variables
