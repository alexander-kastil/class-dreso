# Present: Connect a Containerized HR Agent over A2A

**Guide:** [Connect a Containerized HR Agent over A2A](01-demo-a2a-connect-agent.md)

**Agents:** HR Front Desk plus hr-a2a-agent (container)

**Before the demo:** the container app `hr-a2a-agent` stays stopped until the A2A demo; start it with:

```bash
az rest --method post --url "https://management.azure.com/subscriptions/cd091145-5ea2-4703-ba5d-41063b1d4308/resourceGroups/rg-cowork-copilot-studio/providers/Microsoft.App/containerApps/hr-a2a-agent/start?api-version=2024-03-01"
```

The HR team keeps its agent in code, in a container, while employees ask HR questions in a Copilot Studio front desk agent. You run the HR agent as a container, deploy it to Azure Container Apps, connect it over A2A, and show an HR question cross over while an unrelated question stays.

1. Build and run the container
2. Read the agent card
3. Send an A2A message
4. Deploy the container to Azure Container Apps
5. Connect the container to the front desk agent
6. Route an HR question and a non-HR question
