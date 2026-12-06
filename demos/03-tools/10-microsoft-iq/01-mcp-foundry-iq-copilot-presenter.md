# Present: Build a Foundry IQ Knowledge Base and Connect It to an Agent

**Guide:** [Build a Foundry IQ Knowledge Base and Connect It to an Agent](01-mcp-foundry-iq-copilot-demo.md)

**Agents:** [Sourcing Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d4a4675b-a1c1-4e0c-b370-b7f148b8445c/overview)

Supplier questions need the sourcing policy and the incident log together, and an answer from one file misses an open recall in the other. You build one Foundry IQ knowledge base over both documents and connect it to a Copilot harness agent as a tool.

1. Put the sourcing pack into Blob Storage on the [aurora-sourcing](https://portal.azure.com/#@d92b247e-90e0-4469-a129-6a32866c0d0a/resource/subscriptions/cd091145-5ea2-4703-ba5d-41063b1d4308/resourceGroups/rg-cowork-copilot-studio/providers/Microsoft.Storage/storageAccounts/auroraiqdemo19400/containersList) page
2. Build the knowledge base in Foundry
3. Connect the knowledge base to a Copilot harness agent in [Sourcing Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/d4a4675b-a1c1-4e0c-b370-b7f148b8445c/overview)
4. See what tells the two document tools apart
5. Ask a question that needs both documents

```text
Which suppliers are ineligible because of an open incident, and under which rule? Is any open incident not disqualifying?
```

6. Ask what the knowledge base does not hold

```text
What is Meridian Tea Co.'s on-time delivery rate?
```
