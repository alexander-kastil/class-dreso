# Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ

Some MCP servers are hosted by Microsoft. This subtopic covers the Microsoft IQ family of Foundry IQ, Fabric IQ and Web IQ; Work IQ as a tool has its own topic, [Work IQ as a Tool](../11-work-iq/readme.md).

## Microsoft IQ: Foundry, Fabric and Web

Microsoft IQ is the intelligence layer that grounds agents in shared context, in four capabilities. Work IQ, the one about how people work in Microsoft 365, has its own module: Work IQ: Memory, Context & Skills and [Work IQ as a Tool](../11-work-iq/readme.md). The other three each answer a different kind of question, each stands alone, and Microsoft says they work best combined.

| IQ | Reasons over | Reaches an agent as | Status and limits |
|----|--------------|---------------------|-------------------|
| Foundry IQ | Policies, authoritative documents and curated knowledge bases across Azure, SharePoint, OneLake and the web | A Copilot Studio tool that connects a knowledge base; in Foundry a connection to the knowledge base's MCP endpoint | Copilot Studio tool on Copilot harness agents, one connection per agent |
| Fabric IQ | Business entities and analytical data in OneLake and Power BI, through an ontology | Fabric IQ MCP with `list_ontology_entity_types` and `search_ontology`; in Foundry the `fabric_iq_preview` tool | Preview; Fabric capacity F2 or higher; the one IQ server documented for Standard agents |
| Web IQ | The public web: search, news, images, videos, places | REST at `https://api.microsoft.ai/v3` and an MCP endpoint at `https://api.microsoft.ai/v3/mcp` | Needs a Web IQ Azure resource in a paid subscription; Learn has no Copilot Studio page for it |

Foundry IQ builds on knowledge sources and a knowledge base that runs agentic retrieval: it plans a query, runs parallel subqueries, reranks and merges the results, and returns citations. Fabric IQ is the semantic layer over business data, with the ontology as its core item. Web IQ is a suite of web grounding APIs, not a model, and it returns ranked, citation-ready context.

An agent picks the IQ by the question it must answer. A question about what the returns policy says is Foundry IQ, one about how revenue per region developed is Fabric IQ, and one about what changed in the vendor's public documentation is Web IQ. See [Microsoft IQ documentation](https://learn.microsoft.com/microsoft-iq), [Foundry IQ](https://learn.microsoft.com/azure/foundry/agents/concepts/what-is-foundry-iq), [Fabric IQ](https://learn.microsoft.com/fabric/iq/overview) and [Web IQ](https://learn.microsoft.com/web-iq/overview).

Learn's guidance reduces the choice to two facts: where the data lives and which workload it belongs to. A tuned knowledge base in Foundry is Foundry IQ, a semantic model in Fabric is Fabric IQ, and the user's mail, meetings and files are Work IQ, which is covered in its own module; a document the agent alone needs stays an ordinary knowledge source. The IQ tools reach an agent as tools, which sets them apart from knowledge sources you upload and from connected agents that do their own work.

## Foundry IQ: a tuned knowledge base as a tool

Foundry IQ pays off when a team already built and tuned a knowledge base for its domain: the agent reuses that team's retrieval setup, and nobody rebuilds it in Copilot Studio. A knowledge base bundles one or more knowledge sources, such as Blob Storage, SharePoint, OneLake or the web, with retrieval and relevance settings, and runs on a search service that supports agentic retrieval. It is built in the Foundry portal on **Build** > **Knowledge**: connect the search service, add the knowledge sources one at a time, then set the retrieval behavior.

In Copilot Studio a Microsoft Copilot harness agent adds it on the **Build** tab with **Tools** > **Foundry IQ** > **Create new connection**. The connection needs the search service endpoint and one of four authentication types, and afterwards you pick the knowledge base from a list of those you have access to.

| Authentication type | What you enter | Fits |
|---------------------|----------------|------|
| API key | Endpoint and key | A presenter sandbox; an admin key opens the whole search service |
| Microsoft Entra ID Integrated | Endpoint only | Each user's own access, for example the **Search Index Data Reader** role |
| Service principal | Endpoint, tenant ID, client ID, client secret | One app identity for every user |
| Client Certificate Auth | Endpoint, tenant ID, client ID, certificate secret and password | An app identity with a certificate |

An agent has one Foundry IQ connection. After saving, rename the tool and describe the content and the questions it answers, because the description drives orchestration and competes with the Work IQ tool every Copilot harness agent has by default. The activity trace of a test answer shows the Foundry IQ retrieval step and the items it returned; when the answers are off, the knowledge base owner tunes sources, retrieval instructions or ranking in Foundry. See [Connect to Foundry IQ from an agent (Microsoft Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/foundry-iq-connect).

## Hands-On Demos

| Demo | Description | Agent type |
|------|-------------|------------|
| [Build a Foundry IQ Knowledge Base and Connect It to an Agent](01-mcp-foundry-iq-copilot-demo.md) | The presenter turns the Aurora Provisions sourcing policy and incident log into a Foundry IQ knowledge base, connects it to a Microsoft Copilot harness agent, and traces an answer that combines both documents. | Copilot |

## Hands-On Lab

- [Ground an Agent in the Hosted Foundry IQ Knowledge Base](../../../labs/03-tools/10-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq-copilot.md): learners connect Food Stock Buddy, their Copilot harness agent from the MCP apps lab, to the class knowledge base with their own identity and check in the trace which IQ tool answered.
