---
presents: demo-foundry-iq-knowledge-base.md
budget: 12 min
beats: 5
---

# Present: Build a Foundry IQ Knowledge Base and Connect It to an Agent

**Guide:** [Build a Foundry IQ Knowledge Base and Connect It to an Agent](demo-foundry-iq-knowledge-base.md) · runs in the [Azure portal](https://portal.azure.com), the [Foundry portal](https://ai.azure.com) and [Copilot Studio](https://copilotstudio.microsoft.com) · each beat links the exercise holding its input

**Agent:** Sourcing Desk, a Microsoft Copilot harness agent with the Foundry IQ knowledge base `aurora-sourcing-kb`

**Initial prompt** (sent in Exercise 5, after the tool is described):

```text
Which suppliers are ineligible because of an open incident, and under which rule? Is any open incident not disqualifying?
```

### Beat 1: Two documents, one knowledge base (3 min)

**Navigate:** Azure portal > storage account > **Containers** > `aurora-sourcing` · Foundry portal > **Build** > **Knowledge** · [Exercise 1](demo-foundry-iq-knowledge-base.md#exercise-1-put-the-sourcing-pack-into-blob-storage) · [Exercise 2](demo-foundry-iq-knowledge-base.md#exercise-2-build-the-knowledge-base-in-foundry)
**What is there:** the two files in the container; the knowledge base `aurora-sourcing-kb` with one Blob knowledge source and the retrieval instructions.

### Beat 2: The knowledge base becomes a tool (3 min)

**Navigate:** Copilot Studio > Sourcing Desk > **Build** > **Tools** > **Foundry IQ** > **Create new connection** · [Exercise 3](demo-foundry-iq-knowledge-base.md#exercise-3-connect-the-knowledge-base-to-a-copilot-harness-agent)
**What is there:** the four authentication types; API key with endpoint and admin key; the knowledge base picker; the Foundry IQ connection next to Work IQ.

### Beat 3: The description decides between two document tools (1 min)

**Navigate:** **Tools** > Foundry IQ connection > name and description · [Exercise 4](demo-foundry-iq-knowledge-base.md#exercise-4-describe-the-tool-so-the-agent-picks-it)
**What is there:** the tool renamed to Aurora sourcing policy and incidents, with a description that names what it holds and what it does not.

### Beat 4: An answer from both documents (3 min)

**Navigate:** **Preview** > initial prompt > activity trace · [Exercise 5](demo-foundry-iq-knowledge-base.md#exercise-5-ask-a-question-that-needs-both-documents)
**What is there:** Harbor Leaf Trading and Lowfield Commodity Group out under R3, Kestrel Highland Tea's minor open incident not disqualifying; the Foundry IQ retrieval step with items from both files.

### Beat 5: Where the knowledge base ends (2 min)

**Navigate:** **Preview** > scorecard question · [Exercise 6](demo-foundry-iq-knowledge-base.md#exercise-6-ask-what-the-knowledge-base-does-not-hold)
**What is there:** the agent says the figure is not in the knowledge base; the scorecard needs a tool or Fabric IQ.
