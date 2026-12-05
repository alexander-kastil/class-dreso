# Hindsight proposal

## tasks/lessons.md

1. **Kind:** new
   **Current:** none
   **Proposed:** ## Learner permissions page covers labs 03 to 07

   **Pattern:** The owner opened the permissions page with "we have done 01 and 02 and want to continue 03 to 07". The first rewrite kept rows for modules 01 and 02, and the owner's corrections did not ask for them back.
   **Rule:** `setup/permissions.md` lists the labs of modules 03 to 07 only, one row per lab in readme order, and drops modules 01 and 02 (owner, 2026-12-03: "we have done 01 and 02 and want to continue 03 to 07").
   **Replaces:** none

   **Evidence:** 3cc68c12, 15:42, owner: "we have done 01 and 02 and want to continue 03 to 07 ... i asked for the required permissions for users in order to be able to complete these"; the main thread's reply at 15:47 says the table has "one for each of the 17 labs in modules 03 to 07. The module 01 and 02 rows are gone."

2. **Kind:** contradicted
   **Current:** "### Dissolving a module retitles the schedule and never retimes it" and, in its Solution line, "the times stay, then `align-md-tables.py --apply`."
   **Proposed:** "### Dissolving a module retitles the schedule and retimes it only when the owner asks" and, in its Solution line, "the times stay unless the owner asks for a timing table (owner, 2026-12-04: \"create d:\git-classes\class-dreso\demos\readme.md ab updated schedule and timing table\"), then `align-md-tables.py --apply`."

   **Evidence:** 33f30028, 22:04:25, owner: "create d:\git-classes\class-dreso\demos\readme.md ab updated schedule and timing table"; the session then retimed the schedule rows (Parent and Child at 15 minutes) and dissolved 05-cs-evaluations in the same run.

3. **Kind:** contradicted
   **Current:** **Problem:** The owner asked to "publish the slides to OneDrive" for module 3, but class-dreso holds no deck and no slide specs (only `pptx/images/`), and copilot-at-work's `.claude/rules/decks.md` delivers to `Classes\copilot-studio-agents`, not to the dreso folder.
   **Proposed:** **Problem:** The owner asked (owner, 2026-12-04: "Wehen done publish the slides to OneDrive") to publish the module 3 slides. class-dreso does hold the module deck and its specs: `demos/03-cs-tools/pptx/03-cs-tools.pptx`, `.pdf`, `.quality.json` and the `NN-MM-*.md` spec files are tracked in git, so the deck is edited in the repo and delivered to the dreso OneDrive folder. copilot-at-work's `.claude/rules/decks.md` delivers to `Classes\copilot-studio-agents`, not to the dreso folder.

   **Evidence:** 6236a98c, 20:12:32, owner: "Wehen done publish the slides to OneDrive"; `git ls-files demos/03-cs-tools/pptx` lists 33 matching deck and spec files (03-cs-tools.pptx and .pdf among them), and the session's git status at start shows them as M or D.

4. **Kind:** superseded
   **Current:** "...no exercise badge, sample agent, sample data or demo step. Each lab gets exactly one `90-NN` lab slide; no other slide names a lab or a demo. A demo overview diagram stays in its demo guide and never goes onto a slide. Dataverse gets at most two slides. `.claude/rules/decks.md` carries the rule."
   **Proposed:** "...no exercise badge, sample agent, sample data or demo step. Each lab gets exactly one `90-NN` lab slide; no other slide names a lab or a demo. A demo overview diagram stays in its demo guide and never goes onto a slide. `.claude/rules/decks.md` carries the rule." (the Dataverse sentence goes; owner, 2026-12-04: "remove this aspect from the class - [Dataverse: Knowledge & Business Records](./03-cs-tools/02-dataverse/)")

   **Evidence:** 657fdb4b, 19:18, owner: "remove this aspect from the class - [Dataverse: Knowledge & Business Records](./03-cs-tools/02-dataverse/)"; `ls` on disk shows demos/03-cs-tools/02-dataverse and labs/03-cs-tools/02-dataverse gone.

5. **Kind:** new
   **Current:** none
   **Proposed:** "## tasks/ and .time/ stay off GitHub

   **Rule:** `tasks/` and `.time/` are listed in `.gitignore` and are never committed or pushed; the local copies stay as they are (owner, 2026-12-04: \"hide tasks and .time from github\")."

   **Evidence:** 657fdb4b, 19:16, owner: "hide tasks and .time from github"; the gitignore agent added both to `.gitignore` at 19:18 and its reply says the local copies are untouched.

6. **Kind:** new
   **Current:** none
   **Proposed:** "## A removed exercise, topic or tool leaves no trace

   **Rule:** When an exercise, topic or tool is removed from a lab or the class, grep its name across the lab files (both languages), the lab table, the requirements page and the readmes in the same pass, and remove every sentence that still names it (owner, 2026-12-04: \"did we remove the board tool related stuff from the lab? then why are you still mention it\")."

   **Evidence:** 657fdb4b, 19:35, owner: "did we remove the board tool related stuff from the lab? then why are you still mention it"; the Exercise 5 drop at 19:19 left the Exercise 2 Step 3 sentence on the missing board tools, which was removed only at 19:36.

7. **Kind:** new
   **Current:** none
   **Proposed:** "## A lab keeps only the steps the class environment can run

   **Rule:** A lab step the class environment cannot run is removed from the lab, not kept as a TODO, and a TODO for a check the lab does not need is dropped (owner, 2026-12-04: \"we will drop exercise 5 as desso can only work with what is there\"; \"drop it\"; \"is the lab working and adjusted then close the todo\")."

   **Evidence:** 657fdb4b, 19:16, owner: "we will drop exercise 5 as desso can only work with what is there"; 19:31, owner: "drop it"; 19:34, owner: "is the lab working and adjusted then close the todo".

8. **Kind:** new
   **Current:** none
   **Proposed:** "## A "this matches?" check is answered by the fix

   **Rule:** When the owner asks whether a file matches the repo, check each line on disk and correct every mismatch in the file; the reply reports the fixed result, not the list of mismatches (owner, 2026-12-04: "this matches?", then "i dont want repots - fix it")."

   **Evidence:** 657fdb4b, 19:38 to 19:39, owner: "this matches?" then "i dont want repots - fix it"; the main reply at 19:39:09 said the mismatches would be sent when the check reported.

9. **Kind:** new
   **Current:** none
   **Proposed:** "## The teleprompter player is not part of class-dreso

   **Rule:** The teleprompter player (`index.html`, `timing.js`, `screenshot.png`) lives in `D:\git-classes\Build Cloud Native Apps\player\`, not in class-dreso (owner, 2026-12-04: \"actually i just noticed the player should be moved in that repo D:\git-classes\Build Cloud Native Apps\")."

   **Evidence:** 657fdb4b, 13:22, owner: "actually i just noticed the player should be moved in that repo D:\git-classes\Build Cloud Native Apps"; the player had been moved into class-dreso/player at 13:13 and went into the lab commit 461fda5 before the move out in 441cc11.

10. **Kind:** stale
    **Current:** **Rule:** Cite a lab as `<module>-<labno>-[Title](link)`: module is the module folder number, labno is the lab's position in that module readme's lab table (the way `labs/01-intro/readme.md` writes "Lab 01"), the title is exactly the readme's, and rows follow readme order. Topic folder numbers are not lab numbers: `labs/04-cs-advanced/readme.md` lists 01-autonomous-agents, 03-multi-agent, 02-deep-reasoning as 04-01, 04-02, 04-03.
    **Proposed:** **Rule:** Cite a lab as `<module>-<labno>-[Title](link)`: module is the module folder number, labno is the lab's position in that module readme's lab table (the way `labs/01-intro/readme.md` writes "Lab 01"), the title is exactly the readme's, and rows follow readme order. Topic folder numbers are not lab numbers: `labs/04-agents-in-depth/readme.md` lists 01-autonomous-agents, 03-multi-agent, 02-deep-reasoning as 04-01, 04-02, 04-03 (re-read that readme's lab table before quoting its order, since the session added labs to topics 04-foundry-agents and 05-connect-foundry-agents).

    **Evidence:** 8981c129, 22:21, the session renamed Module 4's folder from `04-cs-advanced` (the tool result shows the rename to `04-cs-autonomous-agentic`); on disk `labs/04-cs-advanced` is absent and `labs/04-agents-in-depth/readme.md` lists the same three topics in rows 1 to 3 (the folder is `04-agents-in-depth` now, a later rename than this session). 8981c129 proposes the same repoint without the re-read note. f886f41d, 22:06:01, the session wrote labs under `labs/04-cs-advanced/` (03-multi-agent, 04-foundry-agents, 05-connect-foundry-agents); disk check 2026-12-05: `labs/04-cs-advanced/` is gone and `labs/04-agents-in-depth/` exists. The move happened after this session; the example's topic order was not re-read.

11. **Kind:** stale
    **Current:** **Pattern:** Lab 02 of `labs/03-cs-tools/06-mcp/` (both languages, its SVG, the readme row) and the `github-mcp/` sample folder were written straight into class-dreso on 2026-12-04, as the owner's prompt file placed them. class-dreso is published from `copilot-at-work` (commits "class-dreso <version> from copilot-at-work@<sha>"), and `publish.py` deletes every file in the clone the source lacks unless `--keep <path>` names it.
    **Proposed:** **Pattern:** Lab 02 of `labs/03-cs-tools/07-mcp/` (both languages, its SVG, the readme row) and the `github-mcp/` sample folder were written straight into class-dreso on 2026-12-04, as the owner's prompt file placed them. class-dreso is published from `copilot-at-work` (commits "class-dreso <version> from copilot-at-work@<sha>"), and `publish.py` deletes every file in the clone the source lacks unless `--keep <path>` names it.

    **Evidence:** f886f41d, 21:52:15, the session's lab files sit under `labs\03-cs-tools\07-mcp\`; disk check 2026-12-05: `labs/03-cs-tools/` holds `07-mcp/` and `06-computer-use/` and no `06-mcp/`. Re-check which subtopic folder now holds lab 02 before the next publish.

Counts: 11 open items in 1 file (tasks/lessons.md). Merged: 1 (8981c129 and the second f886f41d finding share item 10). Dropped: 0 (no change already in the file; declined.md absent). Conflicts: 0.
