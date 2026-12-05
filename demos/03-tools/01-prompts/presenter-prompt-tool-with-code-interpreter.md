# Present: Triage and Analyze Help Desk Tickets with Prompt Tools

**Guide:** [Triage and Analyze Help Desk Tickets with Prompt Tools](demo-prompt-tool-with-code-interpreter.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

- A recurring task becomes one tested prompt.
- A fixed JSON output: `category`, `priority`, `summary`, `nextStep`.
- The description makes the prompt a tool the orchestrator calls.
- Code interpreter calculates the backlog instead of guessing.
- The orchestrator picks between two prompts per question.
