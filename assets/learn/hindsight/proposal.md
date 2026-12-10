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
   **Proposed:** **Problem:** The owner asked (owner, 2026-12-04: "Wehen done publish the slides to OneDrive") to publish the module 3 slides. class-dreso does hold the module deck and its specs: `demos/03-tools/pptx/03-tools.pptx`, `.pdf`, `.quality.json` and the `NN-MM-*.md` spec files are tracked in git, so the deck is edited in the repo and delivered to the dreso OneDrive folder. copilot-at-work's `.claude/rules/decks.md` delivers to `Classes\copilot-studio-agents`, not to the dreso folder.

   **Evidence:** 6236a98c, 20:12:32, owner: "Wehen done publish the slides to OneDrive"; `git ls-files demos/03-cs-tools/pptx` lists 33 matching deck and spec files (03-cs-tools.pptx and .pdf among them), and the session's git status at start shows them as M or D. Path updated from `demos/03-cs-tools/pptx` to `demos/03-tools/pptx` for the 2026-12-05 folder rename (4e011a1a, 16:40); the deck file name is not checked here.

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
    **Proposed:** **Pattern:** Lab 02 of `labs/03-tools/06-own-mcp-server/` (both languages, its SVG, the readme row) and the `github-mcp/` sample folder were written straight into class-dreso on 2026-12-04, as the owner's prompt file placed them. class-dreso is published from `copilot-at-work` (commits "class-dreso <version> from copilot-at-work@<sha>"), and `publish.py` deletes every file in the clone the source lacks unless `--keep <path>` names it.

    **Evidence:** f886f41d, 21:52:15, the session's lab files sit under `labs\03-cs-tools\07-mcp\`; disk check 2026-12-05: `labs/03-cs-tools/` holds `07-mcp/` and `06-computer-use/` and no `06-mcp/`. This replaces the earlier proposal of `labs/03-cs-tools/07-mcp/`: the folder was renamed to `labs/03-tools/` later on 2026-12-05 (94250656 disk check: `labs/03-cs-tools` no longer exists, `labs/03-tools` does). The 2026-12-07 port list (tasks/lessons.md, the entry that names lab 02) places it at `labs/03-tools/06-own-mcp-server/`.

12. **Kind:** contradicted
    **Current:** "A slide carries a technical title and explains the concept in general terms (what it is, how it works, when to use it); no exercise badge, sample agent, sample data or demo step."
    **Proposed:** "A slide carries a technical title and explains the concept in general terms (how it works, when to use it), never as a "what is <term>" explanation (owner, 2026-12-05: "No never explain the theory like what is an agent flow"); no exercise badge, sample agent, sample data or demo step."
    **Evidence:** 4e011a1a, 14:30, owner: "No never explain the theory like what is an agent flow ... Youssef the fuck exercises!!!"; the main-thread reply at 14:30 said the slides explain "what an agent flow is", which the owner had just rejected. Ambiguous wording: confirm with the owner before the line is edited.

13. **Kind:** stale
    **Current:** "`.claude/rules/decks.md` carries the rule."
    **Proposed:** "The rule lives in this lessons file until class-dreso has a decks rules file." (the path `.claude/rules/` does not exist in class-dreso; `.claude/` holds settings and scheduled-task files only)
    **Evidence:** 4e011a1a, 14:26 to 14:32, the deck rewrite agents had no rules file to read; ls of D:/git-classes/class-dreso/.claude shows no rules folder. Applies after item 4, which edits the same line.

14. **Kind:** superseded
    **Current:** "Rule: Before the next `publish-class` of class-dreso, port into the copilot-at-work class source (module `04-cs-tools` there ...) ... `demos/03-cs-tools/pptx/` specs and deck"
    **Proposed:** same text with `demos/03-tools/pptx/` in place of `demos/03-cs-tools/pptx/` (owner, 2026-12-05: "in both repos rename D:\git-classes\class-dreso\demos\03-cs-tools to 03-tools"). The lab path in the same rule is item 11.
    **Evidence:** 4e011a1a, 16:40, owner: "in both repos rename D:\git-classes\class-dreso\demos\03-cs-tools to 03-tools"; the 16:49 rename table confirms `03-cs-tools` to `03-tools` in class-dreso. 94250656, session-independent disk check: `ls -d demos/03-cs-tools labs/03-cs-tools` reports "No such file or directory"; `demos/03-tools` and `labs/03-tools` exist.

15. **Kind:** new
    **Current:** none
    **Proposed:** "`reset the sync tracker` names the class_commit pointers of the source sync only (owner, 2026-12-05: "so now all is fixed and synced? the reset the sync tracker"). The slide delta index rows (`pptx-delta-index.md`) are not cleared by that request; the owner names them separately."
    **Evidence:** 4e011a1a, 16:37 and 16:40, owner's words above; the 16:40 reply reset the dreso tracker to 3b5e97c and copilot-at-work to 892cf1c, and the 16:53 reply then cleared the recorded change rows of all six `pptx-delta-index.md` files, which the owner did not name.

16. **Kind:** CONFLICT
    **Current:** "**Rule:** `NN-demo-<feature>.md` and `NN-presenter-<feature>.md` share one feature slug (`assets/presenter-names/mapping.md`). Whoever renames one half renames the other in the same pass, in this repo and the source, and runs the pair check (every `NN-presenter-*` has an `NN-demo-*` with the same NN and slug, `mismatched 0`) right before reporting done."
    Both proposals keep the one-slug and same-pass rule. They differ on the file-name form.

    **Proposal A (94250656, 2026-12-05 20:53:58):** "**Rule:** A demo's two files share its NN prefix and one feature slug from `assets/presenter-names/mapping.md`, and the feature name stays in the file name (owner, 2026-12-05: "bring back the feature name but with a number prefix"). The disk form is `NN-<feature>-<agent type>-demo.md` and `NN-<feature>-<agent type>-presenter.md`, e.g. `01-mcp-own-server-standard-demo.md`; confirm the agent-type token with the owner before the line is final. Whoever renames one half renames the other in the same pass, in this repo and the source, and runs the pair check (every presenter has a demo with the same NN and slug) right before reporting done."
    **Evidence A:** 94250656, 20:53:58, owner: "bring back the feature name but with a number prefix"; disk `demos/03-tools/06-own-mcp-server/` holds `01-mcp-own-server-standard-demo.md` and `01-mcp-own-server-standard-presenter.md`, not `NN-demo-*`.

    **Proposal B (8cf9be80, 2026-12-05 21:11:15):** "**Rule:** The demo and presenter files of a feature share one feature slug (`assets/presenter-names/mapping.md`) (owner, 2026-12-05: "presenter and demo should have the same slug ... NN-presenter-<feature>.md not different!!!"). The file-name form is open for the owner to confirm: on disk the pairs are `NN-<topic>-<feature>-demo.md` and `NN-<topic>-<feature>-presenter.md`, and no `NN-demo-*` or `NN-presenter-*` file exists, so the pair check quoted here does not match the tree."
    **Evidence B:** 8cf9be80, 21:11:15, the main-thread reply "Every demo and its presenter now share the feature slug ... `01-demo-power-fx-card-inputs.md`" and "49 pairs"; on 2026-12-07 `find demos -name '[0-9][0-9]-demo-*.md'` returned 0 and `find demos -name '*-demo*.md'` returned 50; `demos/02-standard-agents/02-knowledge` is clean at HEAD 09329a3 and carries `02-knowledge-public-website-demo.md`.

    The owner picks the file-name form (Proposal A's agent-type token or Proposal B's topic-feature form). Same conflict as item 27 for CLAUDE.md.

17. **Kind:** superseded
    **Current:** **Rule:** In module 3 the legacy paths (REST APIs, Computer Use) come before MCP; inside MCP the own server opens as the MCP intro, then MCP Apps, elicitation and tasks, then the Copilot Studio connection, then the IQ family. A new MCP subtopic is placed in that order.
    **Proposed:** **Rule:** In module 3 the legacy paths (REST APIs, Computer Use) come before MCP; the MCP topics open with the own server as the MCP intro, then MCP Apps, elicitation and tasks, then the Copilot Studio connection, then Microsoft IQ. Work IQ is its own topic after the MCP topics, not an MCP subtopic (owner, 2026-12-05: "if you dont find one add it to 03-tools after mcp"). A new MCP topic is placed in that order.
    **Evidence:** 050174aa, 17:20:18, owner: "what i am also missing here is a work iq demo topic ... if you dont find one add it to 03-tools after mcp"; disk: demos/03-tools has 10-microsoft-iq and 11-work-iq as module-level topics and no 06-mcp folder.

18. **Kind:** stale
    **Current:** "**Port list of 2026-12-05, afternoon:** the Work IQ split (`demos/03-tools/07-work-iq` here) is in the source already"
    **Proposed:** "**Port list of 2026-12-05, afternoon:** the Work IQ split (`demos/03-tools/11-work-iq` here) is in the source already"
    **Evidence:** 050174aa, 17:25:10, the session moved Work IQ to `demos/03-tools/07-work-iq`; disk now has `demos/03-tools/07-mcp-apps` and `demos/03-tools/11-work-iq`, and no `07-work-iq`. 94250656, 22:xx (session check at the Work IQ move: `demos/03-tools/07-work-iq/presenter-work-iq-tool.md`); disk now has `demos/03-tools/11-work-iq/` and no `07-work-iq`.

19. **Kind:** new
    **Current:** none
    **Proposed:** "**Rule:** A presenter's **Agents:** line links the live Copilot Studio agent by its name and its overview URL (`https://copilotstudio.microsoft.com/environments/<env>/bots/<botid>/overview`), found in the environment or the browser when no other route exists; an agent that is in no environment is built or named in the guide, never left as plain text (owner, 2026-12-05: "link the agents use to the actual copilot studio agent on top"; "if you find no other way open the agents in the browser and get the url from there")."
    **Evidence:** 94250656, 16:51:58 and 16:55:59, owner's words as quoted; 17:36:49 owner: "the source repo does not have the linked agents in the presnter-* file ... sync what we have and update missing links in demos".

20. **Kind:** new
    **Current:** none
    **Proposed:** "**Rule:** A feature slug names the question a participant asks, so the owner can pick a demo fast in an ad-hoc question (owner, 2026-12-05: "this helps me for fast decisions when responding to ad-hoc questons to locate a suitable demo"; "can it read my mail?"-style questions). Slugs are chosen in `assets/presenter-names/mapping.md`."
    **Evidence:** 94250656, 17:40:12 owner: "fix to for all demos presenter-returns-agent-mailbox-trigger -> presenter-autonomous-agent-mail"; 17:41:10 owner: "this helps me for fast decisions when responding to ad-hoc questons to locate a suitable demo".

21. **Kind:** new
    **Current:** none
    **Proposed:** "**Rule:** Flow inputs and variables carry names that say what they hold, never generic names such as `text_1` to `text_3` (owner, 2026-12-05: "you have no better var names?")."
    **Evidence:** 94250656, 20:56:54 owner: "you have no better var names?"; the run-director report had listed the inputs as "text, text_1 to text_3" (see the existing entry on portal field claims).

22. **Kind:** new
    **Current:** none
    **Proposed:** "**Rule:** A lab that writes to a SharePoint list gives the list's schema (columns and types) and the steps to create it, because the customer allows participants access to SharePoint only (owner, 2026-12-05: "Make sure participants know the schema of the sharepoint list and how to create it"; "drese (customer) agreed only access tosharepoint for participants")."
    **Evidence:** 94250656, 18:39:47 and 18:46:27, owner's words as quoted.

23. **Kind:** new
    **Current:** none
    **Proposed:** "**Rule:** A result promised to another session is reported as delivered only when the receiving session shows it arrived; a message the server accepted for an inactive session is reported as not delivered, and the owner hears it at once (owner, 2026-12-05: "Why was this not done? The A2A result still needs to reach the \"Work IQ A2A client review\" session, which was inactive")."
    **Evidence:** 94250656, 22:05:21 owner's words; the send result read "accepted by the server for that session, but delivery is not confirmed" (17:22:18 and 17:22:41).

24. **Kind:** contradicted
    **Current:** "**Rule:** Before the next `publish-class` of class-dreso, port into the copilot-at-work class source ... Every later change made here (outline, schedule, a removed topic, a re-layout) joins this list in the turn that makes it"
    **Proposed:** "**Port list of 2026-12-07, session 99dd4382:** the .NET 11 upgrade of the six projects under `src/` (each `*.csproj` targets `net11.0`, `src/hr-mcp-server/Dockerfile` and `src/hr-a2a-agent/Dockerfile` on the `11.0` images, package versions moved to latest) and `.gitignore` (`bin/`, `obj/`) join the port list (owner, 2026-12-07: \"upgrade packages in csproj to dotnet 11 and update this packages also to latest\")."
    **Evidence:** 99dd4382, 07:18:33 owner prompt, reply 07:20:04 "Done ... all six projects under `src`" and the disk shows `TargetFramework` net11.0 in all six csproj files; the 2026-12-07 port list entry names only lab 02, so the src change never joined the list.

25. **Kind:** stale
    **Current:** "The guides' host `food-catalog-mcp-apps.azurewebsites.net` is the app `food-catalog-mcp-apps` in `rg-copilot-studio` (Linux, `DOTNETCORE|10.0`, startup `dotnet food-catalog-api.dll`). Publish Release, zip it, then `az webapp deploy ...`"
    **Proposed:** "The guides' host `food-catalog-mcp-apps.azurewebsites.net` is the app `food-catalog-mcp-apps` in `rg-copilot-studio` (Linux, `DOTNETCORE|11.0` once its runtime is set, startup `dotnet food-catalog-api.dll`; `src/food-catalog-mcp/food-catalog-api.csproj` targets `net11.0` since 2026-12-07, so a zip built for 11 does not start on a 10.0 runtime). Publish Release, zip it, then `az webapp deploy ...`"
    **Evidence:** 99dd4382, 07:20:04, `src/food-catalog-mcp/food-catalog-api.csproj:3` reads `<TargetFramework>net11.0</TargetFramework>`; `src/deploy-apis.azcli:30` still passes `-r "dotnet:10"` for the Windows app `food-catalog-api`. The host's current runtime was not checked from disk.

26. **Kind:** new
    **Current:** none
    **Proposed:**
    ## Build output of .NET projects stays out of git status

    **Pattern:** The owner asked to remove the files that should not be in git status; the stray `src/work-iq-client/obj/` folder was deleted and `bin/` and `obj/` were added to `.gitignore`.
    **Rule:** class-dreso's `.gitignore` ignores `bin/` and `obj/` of every .NET project under `src/`; the commit-push grep above applies only to a repo without that rule. (owner, 2026-12-07: "there a some files that should not be in the git status ... remove them")
    **Replaces:** none

    **Evidence:** 99dd4382, 07:18:33, owner: "there a some files that should not be in the git status ... remove them"; reply 07:20:04 "I added `bin/` and `obj/` to .gitignore, and the stray `src/work-iq-client/obj/` folder is gone"; `.gitignore` lines 3-4 read `bin/` and `obj/`.

## CLAUDE.md

27. **Kind:** CONFLICT
    **Current:** "demos/NN-<module>/NN-<topic>/        readme.md (teaching), NN-demo-<feature>.md and NN-presenter-<feature>.md per demo (NN = order in the topic readme, one feature slug shared by both, one presenter per demo: H1, Guide, Agents, one paragraph, main steps) where the topic has demos ..."
    **Proposal A (94250656, 20:53:58):** "demos/NN-<module>/NN-<topic>/        readme.md (teaching), NN-<feature>-<agent type>-demo.md and NN-<feature>-<agent type>-presenter.md per demo (NN = order in the topic readme, one feature slug shared by both, the feature name kept in the file name, one presenter per demo: H1, Guide, Agents, one paragraph, main steps) ..." (owner, 2026-12-05: "bring back the feature name but with a number prefix"). Confirm the agent-type token with the owner.
    **Evidence A:** 94250656, 20:53:58, owner: "bring back the feature name but with a number prefix"; disk lists `NN-<feature>-standard-demo.md` and `NN-<feature>-standard-presenter.md` pairs under `demos/03-tools/`.
    **Proposal B:** no CLAUDE.md text proposed. The form question of item 16 applies here too: 8cf9be80 (21:11:15) found the disk pairs as `NN-<topic>-<feature>-demo.md`. The owner picks the form before this line changes.

28. **Kind:** stale
    **Current:** "demos/03-tools/06-mcp/NN-<subtopic>/  the one topic with subtopics (01-own-mcp-server to 05-microsoft-iq): readme.md, NN-demo and NN-presenter pair, _images/; 06-mcp/readme.md links them"
    **Proposed:** "demos/03-tools/NN-<topic>/  the topics of module 03 (01-prompts to 11-work-iq), one folder per topic, each with its readme.md, NN-<feature> demo and presenter pair, _images/ (no 06-mcp folder on disk)"
    **Evidence:** 94250656, 17:22:18 and 22:xx: session moved Work IQ out of `demos/03-tools/06-mcp/05-microsoft-iq` into its own topic; disk `ls demos/03-tools/06-mcp` returns "No such file or directory" and `demos/03-tools/` lists 01-prompts to 11-work-iq. The organizer's check on 2026-12-07 found the same stale folder on line 15 of CLAUDE.md (`labs/03-tools/06-mcp/NN-<subtopic>/`); the finding gives no text for that line.

Open 28 items in 2 files (tasks/lessons.md 26, CLAUDE.md 2). Merged 5: items 11 (existing 11 with 94250656's lab path), 14 (4e011a1a with 94250656's pptx path), 18 (050174aa with 94250656's Work IQ path), 16 (8cf9be80 with 94250656), 27 (94250656 with 8cf9be80's form). Dropped 0 (no change already in the file; declined.md absent). Conflicts 2 (items 16 and 27, both the file-name form of demo and presenter files; the owner picks).
