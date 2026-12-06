# Present: Connect a Foundry Agent to the Help Desk

**Guide:** [Connect a Foundry Agent to the Help Desk](02-foundry-agent-connect-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview) plus grey-logistics-device-specialist

The device rules live in a Foundry agent, and copying them into Copilot Studio would leave two versions. You connect the Device Specialist to the help desk, route device questions to it, and show a rule change in Foundry reach the help desk without touching Copilot Studio.

1. Open the specialist's endpoint to Copilot Studio on the [Project endpoint](https://ai.azure.com/nextgen/r/zQkRRV6iRwO6XUEGOx1DCA,rg-integrations,,integrations,integrations/home) page

```text

3. Read the agent back and note its `id`:
```

2. Connect the specialist to the help desk in the [Grey Logistics Device Specialist](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/dba82902-222f-414e-9f64-6a3ce80c98ec/details) tool
3. Route a device question and a non-device question

```text
The battery on my work laptop is bulging. What do I do, and is a laptop I got four years ago still covered?
```

```text
How do I share my calendar with a colleague in Outlook?
```

4. Change a rule in Foundry and see it reach the help desk on the [grey-logistics-device-specialist](https://ai.azure.com/nextgen/r/zQkRRV6iRwO6XUEGOx1DCA,rg-integrations,,integrations,integrations/build/agents/grey-logistics-device-specialist/build?tid=d92b247e-90e0-4469-a129-6a32866c0d0a) page

```text
Which phone can I get as a Grey Logistics employee?
```
