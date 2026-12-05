# Present: Run a New Hire Background Check Through a Foundry Agent

**Guide:** [Run a New Hire Background Check Through a Foundry Agent](demo-compliance-agent-foundry.md)

**Agents:** CS-Compliance Agent (rebuilt from the original Compliance Agent) plus the Foundry agent `social-profiler`

- Instructions fix the order: explain, collect, confirm.
- An external model (Claude Sonnet 4.6) follows long instructions.
- The Foundry agent is connected, not copied.
- One instruction step says when to hand off; the Foundry call runs only after confirmation.
