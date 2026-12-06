# Present: Connect a Containerized HR Agent over A2A

**Guide:** [Connect a Containerized HR Agent over A2A](01-a2a-connect-agent-standard-demo.md)

**Agents:** HR Front Desk plus hr-a2a-agent (container)

**Before the demo:** the container app `hr-a2a-agent` stays stopped until the A2A demo; start it with:

```bash
az rest --method post --url "https://management.azure.com/subscriptions/cd091145-5ea2-4703-ba5d-41063b1d4308/resourceGroups/rg-cowork-copilot-studio/providers/Microsoft.App/containerApps/hr-a2a-agent/start?api-version=2024-03-01"
```

The HR team keeps its agent in code, in a container, while employees ask HR questions in a Copilot Studio front desk agent. You run the HR agent as a container, deploy it to Azure Container Apps, connect it over A2A, and show an HR question cross over while an unrelated question stays.

1. Build and run the container
2. Read the agent card

```bash
curl http://localhost:8088/.well-known/agent-card.json
```

```bash
curl -H "A2A-Version: 1.0" http://localhost:8088/.well-known/agent-card.json
```

3. Send an A2A message

```bash
curl -X POST http://localhost:8088/a2a/hr-agent -H "Content-Type: application/json" -d '{"jsonrpc":"2.0","id":"1","method":"message/send","params":{"message":{"messageId":"m-1","role":"user","parts":[{"kind":"text","text":"Who speaks Spanish?"}]}}}'
```

4. Deploy the container to Azure Container Apps on the [hr-a2a-agent](https://portal.azure.com/#@d92b247e-90e0-4469-a129-6a32866c0d0a/resource/subscriptions/cd091145-5ea2-4703-ba5d-41063b1d4308/resourceGroups/rg-cowork-copilot-studio/providers/Microsoft.App/containerApps/hr-a2a-agent/overview) page
5. Connect the container to the front desk agent
6. Route an HR question and a non-HR question

```text
Which employees speak Spanish, and what is their current role?
```

```text
How do I reset my Outlook password?
```

```text
Put Anna on the bar shift on 2026-12-10 starting at 14:00. Who else works that shift?
```
