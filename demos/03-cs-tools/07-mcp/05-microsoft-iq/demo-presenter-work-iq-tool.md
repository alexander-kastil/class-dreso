---
presents: demo-work-iq-tool.md
budget: 8 min
beats: 4
---

# Present: Give an Agent the Work Context with Work IQ

**Guide:** [Give an Agent the Work Context with Work IQ](demo-work-iq-tool.md) · runs in [Copilot Studio](https://copilotstudio.microsoft.com), Preview chat, and a terminal · each beat links the exercise holding its prompt

**Agent:** Meeting Prep Buddy, a Microsoft Copilot harness agent with Work IQ scoped to Outlook mail and Calendar

**Initial prompt** (attach nothing; sent in Exercise 3, after the scope is set):

```text
What meetings do I have today, and which unread mails from today relate to them?
```

### Beat 1: Work IQ is already on the agent (1 min)

**Navigate:** **Build** > **Tools** > **Work IQ** · [Exercise 1](demo-work-iq-tool.md#exercise-1-find-the-work-iq-tool-on-a-new-agent)
**What is there:** the **Edit tool** dialog with the connection and all workloads selected under **Sources**; a Standard agent would show only the older workload tools.

### Beat 2: Fewer workloads, a narrower agent (2 min)

**Navigate:** **Edit tool** > **Sources** > clear SharePoint, OneDrive, Teams, People > **Done** · **Preview** · [Exercise 2](demo-work-iq-tool.md#exercise-2-scope-the-tool-to-two-workloads) · [Exercise 3](demo-work-iq-tool.md#exercise-3-ask-with-work-context)
**What is there:** today's meetings and related mails in the answer; the Teams question is declined because the workload is gone.

### Beat 3: The same Work IQ from code (3 min)

**Navigate:** [Program.cs](../../../../src/work-iq-client/Program.cs) · terminal > `dotnet run --project src/work-iq-client` · [Exercise 4](demo-work-iq-tool.md#exercise-4-call-work-iq-over-a2a-from-a-net-client)
**What is there:** one `SendMessage` request to the A2A endpoint with the `A2A-Version: 1.0` header; the program prints the answer and its citations, matching what Copilot Chat gives the same account.

### Beat 4: Four IQs, four questions (2 min)

**Navigate:** **Tools** > **Add tool** > **MCP** tab · Foundry IQ and Fabric IQ detail pages · [Exercise 5](demo-work-iq-tool.md#exercise-5-compare-the-iq-servers-in-the-tool-gallery)
**What is there:** Foundry IQ for curated documents, Fabric IQ for an ontology of business data, Web IQ as a web API with an MCP endpoint, Work IQ for how people work.
