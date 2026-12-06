# Present: Automate a Weekly Status Report

**Guide:** [Automate a Weekly Status Report](01-cowork-scheduled-task-demo.md)

**Agents:** Copilot Cowork with the custom `weekly-status-report` skill and a scheduled task

You teach Cowork the house status-report format once as a custom skill and run it once to check it. Then you put it on a schedule, so the report writes and sends itself every Friday.

1. Load the demo files
2. Turn the template into a recipe

```text
Read weekly-status-template.docx. This is our house format for the weekly regional status report. For each section, tell me where that content would come from in a normal week: which of my emails, meetings, or figures would fill it. Flag any section that needs a judgement call rather than just pulling data.
```

3. Author the [weekly-status-report](https://copilot.cloud.microsoft/plugins?pluginsTab=cowork&coworkPage=detail&coworkSkillName=weekly-status-report) skill
4. Run the skill once before you trust it

```text
Run my Weekly Regional Status Report skill for this week. Show me the finished report and the draft email before sending anything.
```

```text
Build it from the Q3 material: q3-sales-by-region.xlsx and q3-regional-notes.docx in my OneDrive. Elena Varga has no mailbox in this tenant, so address the draft to me instead and hold it for my approval.
```

5. Put it on a schedule on the [Automations](https://copilot.cloud.microsoft/cowork#/scheduled) page

```text
Schedule my Weekly Regional Status Report skill to run every Friday at 3 PM. Each week it should produce the report and prepare the email to Elena, then hold the send for my approval rather than sending on its own. Add this to my scheduled prompts.
```
