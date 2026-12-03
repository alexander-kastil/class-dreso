# Present: Build and Migrate an Agent from the Terminal

**Guide:** [Build and Migrate an Agent from the Terminal](demo-build-and-migrate-from-the-terminal.md)

**Agents:** Grey Logistics IT Help Desk (Standard), migrated to GH-Grey Logistics IT Help Desk (Microsoft Copilot harness), driven by Claude Code with the `copilot-studio` and `mcs-assistant` plugins

- Clone the agent into `.mcs.yml` files: every change is a file you can diff.
- The Advisor reviews the agent and ranks findings High, Medium, Low.
- The Author writes a VPN topic from plain words; validation shows 0 errors.
- Push makes a draft, publish makes it live, a point test proves it.
- `/mcs-assistant:migrate` describes the source, asks you to approve a plan, then builds the GH- copy and leaves the original untouched.
