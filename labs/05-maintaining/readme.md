# Publishing & Maintaining Copilot Studio Agents

These labs test and maintain an agent. A test set scores the HR agent from the Basics labs, and a diagnosed fix is proven by a second run. In the terminal lab, Claude Code with the Copilot Studio plugins clones the Grey Logistics IT Help Desk agent, reviews it, adds a validated topic, publishes and tests it, then migrates it to the Microsoft Copilot harness. The theory and demos for each topic are in [demos/09-maintaining](../../demos/05-maintaining/readme.md).

| Lab | Deutsch | Focus | Minutes |
|-----|---------|-------|---------|
| [Evaluate the HR Agent with a Test Set](02-evaluations/lab-01-evaluate-the-hr-agent-standard.md) | [Den HR Agent mit einem Test Set evaluieren](02-evaluations/lab-01-evaluate-the-hr-agent-standard-de.md) | The HR agent from the Basics labs scored against ten HR questions with Meaning match and a Custom scope grader, one diagnosed fix, and a second run that proves it | 90 |
| [Evaluate a Microsoft Copilot Harness Agent with Test Sets](02-evaluations/lab-02-evaluate-with-test-sets-copilot.md) | [Einen Microsoft Copilot Harness Agent mit Test Sets evaluieren](02-evaluations/lab-02-evaluate-with-test-sets-copilot-de.md) | Fill a conversation test set three ways, run a baseline, diagnose each failure into a component bucket, change one thing, and prove the fix with a second run | 25 |
| [Build and Migrate an Agent from the Terminal](05-agentic-building/lab-01-build-and-migrate-from-the-terminal.md) | [Einen Agent aus dem Terminal bauen und migrieren](05-agentic-building/lab-01-build-and-migrate-from-the-terminal-de.md) | Clone, review, author, validate, push, publish and point test a Standard agent with the `copilot-studio` plugin, then migrate it with `mcs-assistant` while the original stays unchanged | 60 |
| Upgrade the HR Agent and Rebuild Its Topics | Den HR Agent upgraden und seine Topics neu aufbauen | Upgrade the HR agent from module 04, read the upgrade report, map each topic to a skill, a workflow or a hook, rebuild the employee data topic as a workflow tool, and add a session-start hook | 40 |
| **Total** | | | **215** |

## Lab assets

| Lab | Assets |
|-----|--------|
| [Evaluate a Microsoft Copilot Harness Agent with Test Sets](02-evaluations/lab-02-evaluate-with-test-sets-copilot.md) | [`lab-02-evaluate-with-test-sets-copilot/`](02-evaluations/lab-02-evaluate-with-test-sets-copilot): test set CSV, two instruction versions, a knowledge document, and a scorecard |
