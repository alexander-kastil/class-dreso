# Present: Run a New Hire Background Check Through a Foundry Agent

**Guide:** [Run a New Hire Background Check Through a Foundry Agent](01-demo-foundry-agent-background-check.md)

**Agents:** [CS-Compliance Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/23bdf5f8-83cd-f111-a05a-7c1e528616d5/overview) plus the Foundry agent `social-profiler-class`

The research behind HR's background check lives in a Foundry agent the data team built. You build CS-Compliance Agent, which collects and confirms the new hire's details and hands them to the social-profiler-class agent in Foundry for the research.

1. Create CS-Compliance Agent with structured instructions
2. Choose Claude Sonnet 4.6 as the primary model
3. Connect the social-profiler-class agent as CS-Social Profiler
4. Hand the confirmed details to CS-Social Profiler
5. Run a background check for a new hire
