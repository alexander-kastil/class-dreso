# Slide Delta Index

Slide changes for the module deck `pptx/03-cs-tools.pptx`, applied on 2026-12-04 except where the status says otherwise. Slide image files under `pptx/images` keep their names.

| Slide or image | Change | New content in | Status |
| --- | --- | --- | --- |
| Topic order | Topic 06 is now Computer Use: Apps Without APIs and topic 07 is MCP Servers as Agent Tools; move the Computer Use slides before the MCP slides and renumber the slide specs `06-*` and `07-*` | `06-computer-use/readme.md`, `07-mcp/readme.md` | applied: Computer Use on slides 25 to 27, MCP on slides 28 to 40, specs renumbered `06-*` and `07-*` |
| `00-01-tool-types.svg`, `00-02-tool-selection.svg` | Check the order of the tool types: REST and Computer Use first as the legacy paths, MCP last | `readme.md` | applied: `00-01-tool-types.svg` lists REST API tool, computer use, MCP server; the overview on slide 5 is redrawn as `00-02-overview.svg` |
| `06-01-tool-discovery.svg` | The image now belongs to topic 07 (MCP); the file keeps its name, the slide that embeds it moves to the MCP deck part | `07-mcp/01-own-mcp-server/readme.md` | applied: slide 29, spec `07-01` |
| 05 REST APIs | Shorten to a theory-only topic presented as the legacy integration path; the REST demos and the REST lab are off the presented path | `05-rest-api/readme.md` | applied: slides 22 and 23 (`05-01`, `05-02`); the three REST demo cards left the deck |
| 05 REST APIs, new slide | MCP facade in front of a legacy API: what it is, and a pros and cons table | `05-rest-api/readme.md` | applied: slide 24 (`05-03`) |
| 07 MCP, new slide | MCP apps: tool, `ui://` view, `resources/read`, sandbox iframe, `ui/message`; the Copilot harness capability table | `07-mcp/02-mcp-apps/readme.md` | applied: slide 34 (`07-06`) |
| 07 MCP, new slide | Adaptive Cards to MCP apps: the comparison table and the channel support (preview chat and Microsoft 365 Copilot yes, Teams no) | `07-mcp/02-mcp-apps/readme.md` | applied: slide 35 (`07-07`) |
| 07 MCP, new slide | Elicitation: form mode and URL mode, accept, decline and cancel, the capability check with a fallback | `07-mcp/03-elicitation-and-tasks/readme.md` | applied: slide 36 (`07-08`) |
| 07 MCP, new slide | MCP Tasks: task ID at once, `working`, `input_required` and `completed`, polling, cancel | `07-mcp/03-elicitation-and-tasks/readme.md` | applied: slide 37 (`07-09`) |
| 07 MCP, new slide | Own server with the C# MCP SDK: the food catalog server and its parts | `07-mcp/01-own-mcp-server/readme.md` | applied: slide 32 (`07-04`) |
| 07 MCP, new slide | Work IQ as a tool: workload scoping, Copilot harness only, A2A from your own app | `07-mcp/05-microsoft-iq/readme.md` | applied: slide 38 (`07-10`) |
| 07 MCP, new slide | Microsoft IQ: Work IQ, Foundry IQ, Fabric IQ and Web IQ, with the question each answers | `07-mcp/05-microsoft-iq/readme.md` | applied: slide 39 (`07-11`) |
| 07 MCP, new slide | Which client supports what: MCP apps, elicitation, tasks and the Work IQ tool across the five clients | `07-mcp/readme.md` | applied: slide 40 (`07-12`) |
| Topic 07 subtopics | Reorder the MCP slides for the subtopics 01 Own MCP Server, 02 MCP Apps, 03 Elicitation & MCP Tasks, 04 Copilot Studio MCP, 05 Work IQ & Microsoft IQ: Own server with the C# MCP SDK moves behind Booking shifts after a confirmation; `07-*` specs renumbered, `source:` points at the subtopic readmes, moved overview SVGs at their new `_images` paths | `07-mcp/01-own-mcp-server/` to `07-mcp/05-microsoft-iq/` | applied: own server card is slide 32 (`07-04`) |
| 08 Takeaways, new slide before `08-01` | Choose an integration approach: knowledge for answers, tools for actions, connected agents for owned specialist work; the order connector, MCP server, workflow, IQ tool; identity per approach (end-user or maker credentials, read is not write, data policies); one vague and one clear tool description | `readme.md` | open: next deck run |
| 07 MCP, new slide in `05-microsoft-iq` after `07-11` | Foundry IQ knowledge base as a tool: build the knowledge base in Foundry, connect it to a Copilot harness agent (one connection per agent), rename and describe it, cited answers in the activity map | `07-mcp/05-microsoft-iq/readme.md` | open: next deck run |
