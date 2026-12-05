# Publishing & Maintaining Copilot Studio Agents

These labs test and maintain an agent. A test set scores the HR agent from the Basics labs, and a diagnosed fix is proven by a second run. In the optional lab, from the terminal, Claude Code with the Copilot Studio plugins clones the Grey Logistics IT Help Desk agent, reviews it, adds a validated topic, publishes and tests it, then migrates it to the Microsoft Copilot harness. The theory and demos for each topic are in [demos/05-maintaining](../../demos/05-maintaining/readme.md).

| Lab | Deutsch | Focus | Minutes |
|-----|---------|-------|---------|
| [Evaluate the HR Agent with a Test Set](02-evaluations/lab-01-evaluate-the-hr-agent.md) | [Den HR Agent mit einem Test Set evaluieren](02-evaluations/lab-01-evaluate-the-hr-agent-de.md) | The HR agent from the Basics labs scored against ten HR questions with Meaning match and a Custom scope grader, one diagnosed fix, and a second run that proves it | 90 |
| [Build and Migrate an Agent from the Terminal](05-agentic-building/lab-01-build-and-migrate-from-the-terminal.md) (optional) | [Einen Agent aus dem Terminal bauen und migrieren](05-agentic-building/lab-01-build-and-migrate-from-the-terminal-de.md) | Clone, review, author, validate, push, publish and point test a Standard agent with the `copilot-studio` plugin, then migrate it with `mcs-assistant` while the original stays unchanged | 60 |
| **Total** | | | **150** |
