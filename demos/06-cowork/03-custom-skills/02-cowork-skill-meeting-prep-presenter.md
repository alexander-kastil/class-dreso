# Present: Build a Reusable Meeting-Prep Skill

**Guide:** [Build a Reusable Meeting-Prep Skill](02-cowork-skill-meeting-prep-demo.md)

**Agents:** Copilot Cowork with the custom Meeting Prep skill

You author a custom `SKILL.md` that makes Cowork a repeatable meeting-brief writer. Then you tune its description so Cowork discovers it, and run it until every brief comes out in house format.

1. Load the demo files
2. Map the template to its sources

```text
Read meeting-brief-template.docx. This is our house format for a one-page meeting brief. For each section, tell me where that content would come from before a meeting: which calendar entry, which recent emails with the attendee, or which files. Flag any section that needs my judgement rather than data I can pull.
```

3. Author the [meeting-prep](https://copilot.cloud.microsoft/plugins?pluginsTab=cowork&coworkPage=detail&coworkSkillName=meeting-prep) skill
4. Run the skill for a real meeting

```text
Run my Meeting Prep skill for my upcoming Fjallbryggan follow-up with Markus Lind. Use my calendar, my recent emails with Markus, and any related files, then show me the finished one-page brief.
```

5. Tune the [meeting-prep](https://copilot.cloud.microsoft/plugins?pluginsTab=cowork&coworkPage=detail&coworkSkillName=meeting-prep) skill for reliable discovery

```text
Look at my Meeting Prep skill description and instructions. Which meeting requests would fail to trigger it, and which template sections came out weakest in the brief you just wrote? Suggest a tighter description and any instruction changes that would fix both.
```

```text
Apply the suggested description and instruction changes to my Meeting Prep skill file and save it.
```

```text
Prep me for my next Fjallbryggan call. Give me the one-page brief.
```
