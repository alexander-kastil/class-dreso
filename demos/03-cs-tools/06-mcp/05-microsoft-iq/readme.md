# Work IQ & Microsoft IQ

Some MCP servers are hosted by Microsoft. This subtopic covers Work IQ as a tool and the Microsoft IQ family of Foundry IQ, Fabric IQ and Web IQ.

## Work IQ: the work context as a tool

Work IQ is Microsoft's intelligence layer over how people work in Microsoft 365: mail, meetings, chats, files and people. In Copilot Studio it is a managed MCP tool. It is generally available on the Microsoft Copilot harness and added by default to every new agent there.

You scope it by workload: SharePoint, OneDrive, Outlook mail, Teams, Calendar and People are selected by default, and Business apps (Dynamics 365 and Power Apps) is a preview workload you switch on in the agent's settings. Selection is whole workloads only, not single sites or mailboxes. Write operations are on by default, within the signed-in user's permissions, and admins govern the tool in the Microsoft 365 admin center.

Standard agents have no Work IQ tool. They have the older workload tools, such as Mail, Teams, OneDrive, SharePoint, Calendar and Word, which Learn describes as a legacy experience that is not a rebrand of Work IQ and runs on standard licensing. Work IQ runs on Copilot Credits with consumption billing, and no separate spending policy is required.

| Way in | What it is | Use it for |
|--------|------------|------------|
| Work IQ tool in a Copilot harness agent | A managed MCP tool, scoped by workload | An agent in Copilot Studio that needs the user's work context |
| Work IQ MCP server | Tools such as `search_paths`, `get_schema`, `fetch` and `ask` for a coding agent | Reading work signals from a terminal |
| Work IQ over A2A | Agent-to-agent calls to `https://workiq.svc.cloud.microsoft/a2a/` from your own app | An app of your own that asks Work IQ a question |

The class repository carries a small A2A client in [`src/work-iq-client`](../../../../src/work-iq-client). It signs in with the Microsoft Authentication Library, sends one `SendMessage` request with A2A version 1.0, and prints the answer with its citations; every call runs as the signed-in user, so the answer matches what Copilot Chat gives the same person. See [Work IQ in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/add-work-iq) and the [Work IQ A2A overview](https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/a2a/overview).

## Microsoft IQ: Foundry, Fabric and Web

Work IQ is one of four capabilities of Microsoft IQ, the intelligence layer that grounds agents in shared context. Each answers a different kind of question, each stands alone, and Microsoft says they work best combined.

| IQ | Reasons over | Reaches an agent as | Status and limits |
|----|--------------|---------------------|-------------------|
| Work IQ | How people work: mail, meetings, chats, files, people | The Work IQ tool on the Copilot harness | Generally available in Copilot Studio |
| Foundry IQ | Policies, authoritative documents and curated knowledge bases across Azure, SharePoint, OneLake and the web | A Copilot Studio tool that connects a knowledge base; in Foundry a connection to the knowledge base's MCP endpoint | Copilot Studio tool on Copilot harness agents, one connection per agent |
| Fabric IQ | Business entities and analytical data in OneLake and Power BI, through an ontology | Fabric IQ MCP with `list_ontology_entity_types` and `search_ontology`; in Foundry the `fabric_iq_preview` tool | Preview; Fabric capacity F2 or higher; the one IQ server documented for Standard agents |
| Web IQ | The public web: search, news, images, videos, places | REST at `https://api.microsoft.ai/v3` and an MCP endpoint at `https://api.microsoft.ai/v3/mcp` | Needs a Web IQ Azure resource in a paid subscription; Learn has no Copilot Studio page for it |

Foundry IQ builds on knowledge sources and a knowledge base that runs agentic retrieval: it plans a query, runs parallel subqueries, reranks and merges the results, and returns citations. Fabric IQ is the semantic layer over business data, with the ontology as its core item. Web IQ is a suite of web grounding APIs, not a model, and it returns ranked, citation-ready context.

An agent picks the IQ by the question it must answer. "What did the customer ask for in last week's thread?" is Work IQ, "What does our returns policy say?" is Foundry IQ, "How did revenue per region develop?" is Fabric IQ, and "What changed in the vendor's public documentation?" is Web IQ. See [Microsoft IQ documentation](https://learn.microsoft.com/microsoft-iq), [Foundry IQ](https://learn.microsoft.com/azure/foundry/agents/concepts/what-is-foundry-iq), [Fabric IQ](https://learn.microsoft.com/fabric/iq/overview) and [Web IQ](https://learn.microsoft.com/web-iq/overview).

Learn's guidance reduces the choice to two facts: where the data lives and which workload it belongs to. A tuned knowledge base in Foundry is Foundry IQ, a semantic model in Fabric is Fabric IQ, and the user's mail, meetings and files are Work IQ; a document the agent alone needs stays an ordinary knowledge source. All three IQ tools reach an agent as tools, which sets them apart from knowledge sources you upload and from connected agents that do their own work.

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

- [Give an Agent the Work Context with Work IQ](demo-work-iq-tool.md): the presenter scopes the Work IQ tool of a Microsoft Copilot harness agent by workload, then calls the Work IQ A2A endpoint from the class .NET client and compares the three IQ servers in the tool gallery.
- [Build a Foundry IQ Knowledge Base and Connect It to an Agent](demo-foundry-iq-knowledge-base.md): the presenter turns the Aurora Provisions sourcing policy and incident log into a Foundry IQ knowledge base, connects it to a Microsoft Copilot harness agent, and traces an answer that combines both documents.

## Hands-On Lab

- [Ground an Agent in the Hosted Foundry IQ Knowledge Base](../../../../labs/03-cs-tools/06-mcp/05-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq.md): learners connect Food Stock Buddy, their Copilot harness agent from the MCP apps lab, to the class knowledge base with their own identity and check in the trace which IQ tool answered.
