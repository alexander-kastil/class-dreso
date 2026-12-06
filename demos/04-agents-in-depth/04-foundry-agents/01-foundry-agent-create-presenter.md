# Present: Create a Device Specialist Agent in Microsoft Foundry

**Guide:** [Create a Device Specialist Agent in Microsoft Foundry](01-foundry-agent-create-demo.md)

**Agents:** grey-logistics-device-specialist (Foundry prompt agent on gpt-5-mini)

The device team owns the laptop, warranty and battery rules and wants to manage them in one place. You build the Grey Logistics Device Specialist as a prompt agent in Microsoft Foundry, test it, pin a version, and call its endpoint from outside the portal.

1. Create the specialist from a model and instructions on the [grey-logistics-device-specialist](https://ai.azure.com/nextgen/r/zQkRRV6iRwO6XUEGOx1DCA,rg-integrations,,integrations,integrations/build/agents/grey-logistics-device-specialist/build?tid=d92b247e-90e0-4469-a129-6a32866c0d0a) page
2. Test the rules and the boundary in the [playground](https://ai.azure.com/nextgen/r/zQkRRV6iRwO6XUEGOx1DCA,rg-integrations,,integrations,integrations/build/agents/grey-logistics-device-specialist/build?tid=d92b247e-90e0-4469-a129-6a32866c0d0a)

```text
The battery of my Surface Laptop 7 is bulging. What should I do?
```

```text
And is it still under warranty if I got it 30 months ago?
```

```text
How do I reset my Teams password?
```

3. Change the agent and pin a version on the [Details](https://ai.azure.com/nextgen/r/zQkRRV6iRwO6XUEGOx1DCA,rg-integrations,,integrations,integrations/build/agents/grey-logistics-device-specialist/details?tid=d92b247e-90e0-4469-a129-6a32866c0d0a) page

```text
Can I get a loaner while my laptop is repaired?
```

4. Call the agent's endpoint from outside the portal

```text

3. Run this command, with your project endpoint in place of the placeholder:
```
