# Present: Triage and Analyze Help Desk Tickets with Prompt Tools

**Guide:** [Triage and Analyze Help Desk Tickets with Prompt Tools](02-demo-prompt-code-interpreter.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

Free-text triage comes back in a different shape every time, and a backlog average the model guesses is useless. You give the help desk two prompt tools: one returns every triage in the same JSON shape, the other calculates exact backlog figures with code interpreter, and the orchestrator picks between them.

1. Draft a triage prompt with Prompt assistant
2. Lock the output to JSON
3. Add the prompt to the agent and call it from chat
4. Calculate backlog figures with code interpreter
5. Let the orchestrator choose between the two prompts
