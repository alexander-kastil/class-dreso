# Work IQ as a Tool

Work IQ puts the user's work context, mail, meetings, chats, files and people, in reach of an agent. This topic covers how Copilot Studio scopes it as a tool, the other ways to reach it, the class .NET client that calls it over A2A, how a live source differs from an uploaded file, and how Work IQ handles untrusted content and events. The other Microsoft IQ servers are in [Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ](../10-microsoft-iq/readme.md).

## The work context as a tool

Work IQ is Microsoft's intelligence layer over how people work in Microsoft 365: mail, meetings, chats, files and people. In Copilot Studio it is a managed MCP tool. It is generally available on the Microsoft Copilot harness and added by default to every new agent there.

You scope it by workload: SharePoint, OneDrive, Outlook mail, Teams, Calendar and People are selected by default, and Business apps (Dynamics 365 and Power Apps) is a preview workload you switch on in the agent's settings. Selection is whole workloads only, not single sites or mailboxes. Write operations are on by default, within the signed-in user's permissions, and admins govern the tool in the Microsoft 365 admin center.

Standard agents have no Work IQ tool. They have the older workload tools, such as Mail, Teams, OneDrive, SharePoint, Calendar and Word, which Learn describes as a legacy experience that is not a rebrand of Work IQ and runs on standard licensing. Work IQ runs on Copilot Credits with consumption billing, and no separate spending policy is required.

| Way in | What it is | Use it for |
|--------|------------|------------|
| Work IQ tool in a Copilot harness agent | A managed MCP tool, scoped by workload | An agent in Copilot Studio that needs the user's work context |
| Work IQ MCP server | Tools such as `search_paths`, `get_schema`, `fetch` and `ask` for a coding agent | Reading work signals from a terminal |
| Work IQ over A2A | Agent-to-agent calls to `https://workiq.svc.cloud.microsoft/a2a/` from your own app | An app of your own that asks Work IQ a question |

The class repository carries a small A2A client in [`src/work-iq-client`](../../../src/work-iq-client). It signs in with the Microsoft Authentication Library, sends one `SendMessage` request with A2A version 1.0, and prints the answer with its citations; every call runs as the signed-in user, so the answer matches what Copilot Chat gives the same person. See [Work IQ in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/add-work-iq) and the [Work IQ A2A overview](https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/a2a/overview).

## Grounding versus uploaded knowledge

Grounding means the agent's answer rests on a source it reads when the question arrives. An uploaded knowledge file works differently: the agent indexes a copy you supplied, and you change what it knows by uploading a new version. An IQ connection points at a source that already exists elsewhere, so the answer reflects that source's current state.

The difference matters most for questions about information that moves, such as a customer email from this morning or a figure refreshed overnight. A file uploaded last week cannot answer those questions. The activity trace also shows which lookups ran, so you can verify grounding without relying on the wording of the reply.

![Two panels compare an uploaded knowledge file, which the agent answers from as an indexed copy, with an IQ connection, which reads the source where it lives when the question arrives. The animation follows a question through each path.](_images/uploaded-copy-versus-live-source.svg)

## Untrusted content and events

Mail, invites and documents can carry hidden instructions. Work IQ sanitization (preview) strips them from what the `ask`, `retrieve` and `fetch` (with `query`) tools return for email, meeting invites and Word documents, before the agent reads it. It narrows the risk without guaranteeing it away, so the agent's instructions still treat retrieved content as data.

Work IQ Listen (public preview) turns the direction around: Work IQ rings a doorbell when one of seven event scenarios happens, such as a new mail or a meeting change, and the agent fetches what it needs. Listen works over the delegated MCP connection only; see [Work IQ Listen](https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/listen).

## Hands-On Demos

| Demo | Description | Agent type |
|------|-------------|------------|
| [Give an Agent the Work Context with Work IQ](01-work-iq-work-context-copilot-demo.md) | The presenter scopes the Work IQ tool of a Microsoft Copilot harness agent by workload, then calls the Work IQ A2A endpoint from the class .NET client and compares the three IQ servers in the tool gallery. | Copilot |

## Key Topics covered in this module

[Work IQ in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/add-work-iq)

[Work IQ A2A overview](https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/a2a/overview)
