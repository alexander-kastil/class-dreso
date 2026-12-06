# Present: Give an Agent the Work Context with Work IQ

**Guide:** [Give an Agent the Work Context with Work IQ](01-work-iq-work-context-copilot-demo.md)

**Agents:** [Meeting Prep Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/a795130e-5661-480a-ad79-759aa4ccaebd/overview)

Work IQ is a server Microsoft hosts that holds the user's mail, meetings, chats, files and people, and an agent reaches it as one tool. You scope the tool to two workloads, ask with work context, call the same Work IQ over A2A from a .NET client, and compare the IQ servers in the tool gallery.

1. Find the Work IQ tool on a new agent in [Work IQ MCP Server](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/a795130e-5661-480a-ad79-759aa4ccaebd)
2. Scope the tool to two workloads in [Work IQ MCP Server](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/a795130e-5661-480a-ad79-759aa4ccaebd)
3. Ask with work context

```text
What meetings do I have today, and which unread mails from today relate to them?
```

```text
Summarize what my team wrote in Teams chats today.
```

4. Call Work IQ over A2A from a .NET client

```bash
dotnet run --project src/work-iq-client -- --appid <APP_ID> --tenant <TENANT_ID> "What are the three most important things on my plate this week?"
```

5. Compare the IQ servers in the tool gallery
