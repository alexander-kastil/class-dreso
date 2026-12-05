# Give an Agent the Work Context with Work IQ

![A Microsoft Copilot harness agent reaches Work IQ as a managed tool scoped to Outlook mail and Calendar, the class .NET client reaches the same Work IQ over the A2A endpoint, and the tool gallery lists the Foundry IQ and Fabric IQ servers next to it.](_images/work-iq-tool-overview.svg)

Most MCP servers an agent uses belong to a system a team built. Work IQ is a server Microsoft hosts: it holds the user's mail, meetings, chats, files and people, and an agent reaches it as one tool. In this demo you scope that tool to the workloads an agent needs, ask it questions, call the same Work IQ from a .NET program, and look at the other IQ servers in the tool gallery.

What you practice here: scoping the Work IQ tool of a Microsoft Copilot harness agent, checking an answer against the workloads, calling Work IQ over A2A from your own code, and telling the IQ servers apart.

Duration: about 25 minutes.

## What you'll build

- A Microsoft Copilot harness agent named Meeting Prep Buddy with the Work IQ tool scoped to Outlook mail and Calendar.
- Answers grounded in the signed-in user's mail and meetings, and a question the scoped tool cannot answer.
- One answer with citations from the class .NET client, which calls the Work IQ A2A endpoint.
- A look at the Foundry IQ and Fabric IQ entries in the tool gallery.

## Prerequisites

- A class-tenant account with mail and meetings from the last week, and Copilot Studio access.
- Work IQ turned on for the tenant and a Copilot Credits source for it, as described in [Work IQ aktivieren](../../../../setup/05-work-iq-aktivieren.md) and [Work IQ Credit Quota](../../../../setup/10-work-iq-credit-quota.md). Work IQ uses consumption billing, and no separate spending policy is required.
- For Exercise 4, on the presenter machine: the .NET 10 SDK and the right to register an application in the Microsoft Entra admin center. The learners do not run this exercise.

## Exercise 1: Find the Work IQ tool on a new agent

Work IQ is added by default to every new agent on the Microsoft Copilot harness, so you find it instead of adding it.

1. Open [Copilot Studio](https://copilotstudio.microsoft.com) and create an agent from the cards above **Other ways to build**. Name it `Meeting Prep Buddy`.
2. Add these instructions:

```text
You help the user prepare for the day. Use Work IQ to read the user's mail and calendar, and answer in at most five short bullets. Say so when a question needs data the tool cannot reach.
```

3. On the **Build** tab, open **Tools** and select **Work IQ**.

Expected: the **Edit tool** dialog shows the connection and, under **Sources**, the workloads SharePoint, OneDrive, Outlook mail, Teams, Calendar and People, all selected.

## Exercise 2: Scope the tool to two workloads

An agent that prepares meetings needs the calendar and the mail, not every file and chat. Scoping is by whole workload; you cannot pick single sites or mailboxes.

1. In the **Edit tool** dialog, clear SharePoint, OneDrive, Teams and People.
2. Keep **Outlook mail** and **Calendar** selected and select **Done**.

Expected: the agent's tool list shows Work IQ with two sources.

## Exercise 3: Ask with work context

The tool runs as the signed-in user, so the answers draw on that user's own mail and calendar.

1. In the **Preview** chat, send:

```text
What meetings do I have today, and which unread mails from today relate to them?
```

2. If the chat asks to let Work IQ connect, select **Allow**.
3. Send a question that needs a workload you removed:

```text
Summarize what my team wrote in Teams chats today.
```

Expected: the first answer lists today's meetings and related mails; the second answer says it cannot reach Teams, because the Teams workload is not selected.

> **Note:** Write operations are on by default, within the user's permissions. Selecting fewer workloads is how you limit what the agent can touch.

## Exercise 4: Call Work IQ over A2A from a .NET client

The tool in Copilot Studio is a managed MCP tool. Your own application reaches the same Work IQ over the Agent-to-Agent protocol, signed in as the user. The client in [`src/work-iq-client`](../../../../src/work-iq-client) sends one `SendMessage` request to `https://workiq.svc.cloud.microsoft/a2a/` and prints the answer with its citations.

1. In the [Microsoft Entra admin center](https://entra.microsoft.com), register a single-tenant application following the registration steps in the [Work IQ A2A quickstart](https://learn.microsoft.com/microsoft-365/copilot/extensibility/work-iq/a2a/quickstart).
2. Under **Authentication**, add the platform **Mobile and desktop applications** with these redirect URIs, replacing `<APP_ID>` with the application (client) ID, and set **Allow public client flows** to **Yes**:

```text
https://login.microsoftonline.com/common/oauth2/nativeclient
http://localhost
ms-appx-web://microsoft.aad.brokerplugin/<APP_ID>
```

3. Under **API permissions**, add the delegated permission `WorkIQAgent.Ask` and grant admin consent. Copy the tenant ID and the application ID.
4. In a terminal at the repository root, run:

```bash
dotnet run --project src/work-iq-client -- --appid <APP_ID> --tenant <TENANT_ID> "What are the three most important things on my plate this week?"
```

5. Sign in with the class account when Windows or the browser asks.

Expected: the program prints the HTTP status, the answer and a list of citations; the answer matches what Copilot Chat gives the same account, because both run as that user.

## Exercise 5: Compare the IQ servers in the tool gallery

Work IQ is one of four IQs. Two of the others appear as MCP servers next to it in the gallery, and the fourth has an endpoint of its own.

1. Open the agent's **Build** tab, select **Tools** > **Add tool**, and open the **MCP** tab.
2. Open the detail pages of Foundry IQ and Fabric IQ without adding them, and read each description.

Expected: the gallery lists the Microsoft 365 servers, Foundry IQ and Fabric IQ; Foundry IQ connects a knowledge base of curated documents, Fabric IQ connects an ontology of business entities and needs a Fabric workspace and ontology ID. Web IQ is not in the gallery: it is a web grounding API with an MCP endpoint at `https://api.microsoft.ai/v3/mcp`, which you would add through **Model Context Protocol (MCP)** by URL.

## Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| The agent has no Work IQ tool | The agent was created in the Standard harness, or the tool was removed | Create the agent from the home page cards, or add Work IQ from **Add tool** |
| The answers are empty or an error mentions credits | The tenant has no Copilot Credits source for Work IQ | Follow [Work IQ Credit Quota](../../../../setup/10-work-iq-credit-quota.md) |
| The client fails with a consent error | `WorkIQAgent.Ask` is not consented | Grant admin consent on the app registration |
| The Teams question is answered anyway | The Teams workload is still selected | Reopen **Work IQ** and clear Teams |
| Foundry IQ or Fabric IQ is missing from the gallery | The servers are not published for the organization | Continue with the entries that are listed |

## Summary

You gave an agent the user's work context through a tool Microsoft hosts and reached the same Work IQ from code. You can now:

- Scope the Work IQ tool by workload and test the scope with a question it cannot answer
- Explain why Standard agents have only the older workload tools
- Call the Work IQ A2A endpoint from your own application
- Pick the right IQ for a question: work, documents, business data or the web

This closes the topic: the lab shows the food catalog views yourself in [Show MCP App Views from the Hosted Food Catalog](../../../../labs/03-cs-tools/06-mcp/02-mcp-apps/lab-01-show-mcp-app-views.md).
