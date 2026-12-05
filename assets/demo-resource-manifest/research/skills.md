Progress: 3/3 · report

**1. ignite-session** (`C:\Users\AlexanderKastil\.claude\skills\ignite-session\SKILL.md`, `scripts\ignite_session.py`)
- No manifest, data file or playbook. It reads the session page's inline fields `onDemand`, `captionFileLink`, `downloadVideoLink` (SKILL.md:11-15). The catalog is `https://ignite.microsoft.com/api/session/all/en-US` (SKILL.md:21).
- Input: a session or medius URL, `--out` (required), `--lang` (default en-US), `--every` (default 60 s) (ignite_session.py:77-81).
- Outputs in `--out`: `transcript.md` (`[hh:mm:ss]` paragraphs), `transcript-site.md`, `transcript.docx`. It prints JSON with `title`, `embed`, `video_mp4`, `hls`, `caption`, `caption_languages`, `transcript`, `transcript_site`, `site_header`, `duration_min`, `paragraphs` (ignite_session.py:93-111).
- Only command: `python -I <script> <url> --out <dir>` (SKILL.md:25-27). Insights go to a file only on request (SKILL.md:39).
- Batch refresh from the catalog is an ad hoc Python shortlist plus a background loop, with no stored format (SKILL.md:48-55).

**2. Plugin skills** (`D:\git-projects\integrations-marketplace\plugins\`)
- **copilot-studio-sync** (`microsoft-agents/skills/copilot-studio-sync/references/clone-and-sync.md`): files are `agent.mcs.yml`, `settings.mcs.yml`, `topics/`, `actions/`, `knowledge/`, `workflows/`, plus `.mcs/conn.json` (EnvironmentId, AgentId, DataverseEndpoint, AccountEmail), `.mcs/botdefinition.json`, `changetoken.txt` (lines 58, 146-148). Operations are VS Code commands with no CLI: `microsoft-copilot-studio.cloneAgent`, `previewChanges`, `getChanges`, `applyChanges`, `reattachAgent` (lines 9-23). No command named Publish appears; Publish is separate from Apply (line 121).
- **foundry-agents** (`references/foundry-deploy-hosted.md`): hosted agents use one `azure.yaml` with `services:`, each with `host:` set to `azure.ai.project`, `azure.ai.agent`, `azure.ai.connection` or `azure.ai.toolbox` (lines 47-66). `agent.yaml` and `agent.manifest.yaml` are deprecated (line 47). Commands: `azd ext install microsoft.foundry`, `azd ai agent init`, `azd provision`, `azd ai agent run`, `azd deploy`, `azd ai agent invoke`, `azd ai agent monitor`, `azd down` (lines 26-38). Prompt agents use the SDK call `create_version(PromptAgentDefinition(...))` (SKILL.md:45), with no file format.
- **maf-agents** (`SKILL.md`): code-only router with no manifest or CLI. Deploying is routed to foundry-agents (SKILL.md:26).
- **define-requirements** (`references/package-format.md`): a Markdown package, no schema. Files are `readme.md`, `01-accounts-and-permissions.md`, `02-<billing>.md`, and `NN-<module>.md` with `## Requirements` (Requirement | Admin role | Where) and `## Smoke test` steps ending in `Expected:` (lines 7-71). Command: `python -I <skill>/scripts/finish-package.py <folder>` (SKILL.md:38), which builds the zip.
- **create-class-source** (`scripts/catalog.py`): `classes/<slug>/class.yml`, `intro.md`, `publish-state.json`, and `catalog.yml` (SKILL.md:15). `catalog.py` writes `{schema: 1, modules: [{id, path, labs_path, title, labs, labs_de, images}], topics: [{id, module, path, title, demos, labs, labs_de, images}]}` (catalog.py:65-87). Ids are `NN/<slug>` and stay stable through `path` and title (catalog.py:47-55). Command: `python -I scripts/catalog.py [--out F] [--source DIR]`. It reads the JSON block in `.claude/rules/classes.md` (SKILL.md:24).
- **guide-run** (`scripts/receipt.py`): input is a run folder with `storyboard.json`, `takes/<scene>-t<k>/events.jsonl`, `evidence/`, and optional `preflight.json` (receipt.py:5-7, 80-82). Output `receipt.json` has `kind`, `slug`, `title`, `guide`, `written`, `verdict` (verified | failed | preconditions | not-executed), `counts` {ok, fail, owner, not_executed}, `without_evidence`, `without_clicks`, `api_calls`, `waiting_for_owner`, `failed`, `not_executed`, `preflight`, `steps[]` (receipt.py:83-92). Command: `python receipt.py <run-folder>`; exit 0 only for verified.

**3. Other manifest, playbook and provisioning formats**
- `azure.yaml`: the hosted-agent file in foundry-agents only (section 2).
- `m365agents.yml`, `requirements.yaml`, `playbook` files: not found in any plugin.
- `catalog.yml` and `receipt.json`: covered in section 2.
- Hetzner `deploy.json` and `credentials.json` manifests are retired. The secrets store is the source, and only a closed allowlist is written (`deploy-hetzner-box-store/references/deploy-manifest-allowlist.md:3-16`).
- The `manifest` grep hits in other plugins (Outlook `manifest.xml`, `dotnet-mcp-playbooks`) were not opened.

**Not found:** `m365agents.yml`, `requirements.yaml`, a playbook file format.

**Obstacles:** the copilot-studio-sync helper scripts (`scripts/`) and `maf-agents-ops` / `maf-agents-mcp` leaves were not opened. No side effects: nothing was written, run or changed.

Progress: 3/3 · report