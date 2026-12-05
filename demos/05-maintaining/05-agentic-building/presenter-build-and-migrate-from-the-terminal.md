# Present: Build and Migrate an Agent from the Terminal

**Guide:** [Build and Migrate an Agent from the Terminal](demo-build-and-migrate-from-the-terminal.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview) (Standard), migrated to [GH-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d3b8dc10-e2a6-410d-8a40-abc6d56eeccf/overview) (Microsoft Copilot harness), driven by Claude Code with the `copilot-studio` and `mcs-assistant` plugins

- Clone the agent into `.mcs.yml` files: every change is a file you can diff.
- The Advisor reviews the agent and ranks findings High, Medium, Low.
- The Author writes a VPN topic from plain words; validation shows 0 errors.
- Push makes a draft, publish makes it live, a point test proves it.
- `/mcs-assistant:migrate` describes the source, asks you to approve a plan, then builds the GH- copy and leaves the original untouched.
