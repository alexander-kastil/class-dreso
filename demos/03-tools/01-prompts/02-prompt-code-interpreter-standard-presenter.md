# Present: Triage and Analyze Help Desk Tickets with Prompt Tools

**Guide:** [Triage and Analyze Help Desk Tickets with Prompt Tools](02-prompt-code-interpreter-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

Free-text triage comes back in a different shape every time, and a backlog average the model guesses is useless. You give the help desk two prompt tools: one returns every triage in the same JSON shape, the other calculates exact backlog figures with code interpreter, and the orchestrator picks between them.

1. Draft a [Triage help desk ticket](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/a74ba7c4-9717-4403-99f6-cce4107d6374/details) prompt with Prompt assistant
2. Lock the output to JSON in the [Triage help desk ticket](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/a74ba7c4-9717-4403-99f6-cce4107d6374/details) prompt
3. Add the [Triage help desk ticket](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/a74ba7c4-9717-4403-99f6-cce4107d6374/details) prompt to the agent and call it from chat

```text
Please triage this ticket: my monitor stays black after the docking station update, the laptop screen works fine.
```

4. Calculate backlog figures with code interpreter in the [Analyze ticket backlog](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/af6b41d9-5f61-480e-a526-5e8f88982802/details) prompt
5. Let the orchestrator choose between the two prompts

```text
Here is last week's ticket log. Which category takes longest to fix, and how many tickets were high priority?
```

```text
Triage this one: a new hire cannot sign in to Teams, the account was created yesterday.
```
