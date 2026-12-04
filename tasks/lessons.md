# Lessons

## Learner permissions page: role and group names only

**Pattern:** The owner asked for "the required permissions for users in order to be able to complete" labs 03 to 07 in `setup/permissions.md`. The first table carried a Granted by column, the rewrite added licenses, tenant and environment settings, credits and explanations because the brief expanded "complete list of permissions" into every prerequisite. The owner: "nobody asked about licenses and i want the group name and noting else", then "maybe prefix with the tenant: PowerPlattform -> Maker".
**Rule:** The Permissions required column lists only the roles and groups a learner account must belong to, one per line (`<br>`), each as `<system> -> <role or group>`: `Power Platform -> Environment Maker`, `Entra ID -> AI Administrator`, `SharePoint -> DresoCopilotTraining Members`; `None` when a lab needs none. No licenses, settings, data policies, credits, explanations or alternatives, and no Granted by column. "Complete" means every role or group the lab steps need, repeated in each row that needs it.
**Replaces:** none

## Material authored in class-dreso is deleted by the next publish from copilot-at-work

**Pattern:** Lab 02 of `labs/03-cs-tools/06-mcp/` (both languages, its SVG, the readme row) and the `github-mcp/` sample folder were written straight into class-dreso on 2026-12-04, as the owner's prompt file placed them. class-dreso is published from `copilot-at-work` (commits "class-dreso <version> from copilot-at-work@<sha>"), and `publish.py` deletes every file in the clone the source lacks unless `--keep <path>` names it.
**Rule:** Before the next `publish-class` of class-dreso, port lab 02, its SVG, the readme row and `github-mcp/` into the copilot-at-work class source, or pass `--keep` for each path; read the dry run's `DELETE` list for them first.
**Replaces:** none

## A lab cited outside its module is numbered by the module readme

**Pattern:** The first brief numbered labs from the folder path (`03-02-01`). The owner: "the lab col should have the following format: module-labno-title .... labs\01-intro\readme.md this should match the module readme".
**Rule:** Cite a lab as `<module>-<labno>-[Title](link)`: module is the module folder number, labno is the lab's position in that module readme's lab table (the way `labs/01-intro/readme.md` writes "Lab 01"), the title is exactly the readme's, and rows follow readme order. Topic folder numbers are not lab numbers: `labs/04-cs-advanced/readme.md` lists 01-autonomous-agents, 03-multi-agent, 02-deep-reasoning as 04-01, 04-02, 04-03.
**Replaces:** none
