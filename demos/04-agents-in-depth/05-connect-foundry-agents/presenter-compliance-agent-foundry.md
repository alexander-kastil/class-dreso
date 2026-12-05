# Present: Run a New Hire Background Check Through a Foundry Agent

**Guide:** [Run a New Hire Background Check Through a Foundry Agent](demo-compliance-agent-foundry.md)

**Agents:** [CS-Compliance Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/23bdf5f8-83cd-f111-a05a-7c1e528616d5/overview) plus the Foundry agent `social-profiler`

- Instructions fix the order: explain, collect, confirm.
- An external model (Claude Sonnet 4.6) follows long instructions.
- The Foundry agent is connected, not copied.
- One instruction step says when to hand off; the Foundry call runs only after confirmation.
