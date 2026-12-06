# Connect a Containerized Agent over A2A

The HR team has written an agent in code. It runs in a container, uses the Microsoft Agent Framework and answers questions about employees. The front desk agent that people talk to lives in Copilot Studio, and nobody wants to rebuild the HR logic there or hand every maker the HR team's code. The Agent2Agent protocol (A2A) closes that gap: the container publishes an agent card and one endpoint, and Copilot Studio calls it like any other connected agent.

This topic explains what A2A standardizes, how an Agent Framework agent in .NET becomes an A2A server, what the container and its hosting must provide, how a Copilot Studio agent connects to it, and which limits to plan for. It builds on [Generative Orchestration & Multi-Agent Routing](../03-multi-agent/readme.md) for the routing rules and on [Foundry Agents in Copilot Studio](../05-connect-foundry-agents/readme.md) for the other way to reach an agent that developers own.

## What A2A standardizes

The Agent2Agent protocol is an open standard for communication and collaboration between agents. Learn lists what it gives an orchestrator: sending tasks to external agents, receiving rich, structured metadata, and getting responses in a predictable format. Unlike a plain HTTP connector it supports multiturn interactions, so a follow-up question reaches the remote agent with its conversation context.

Two things make a remote agent usable. The first is the agent card, a JSON document at a well-known address that names the agent, describes it, lists its skills and states which endpoints and protocol bindings it speaks. The second is the endpoint itself, which receives a message and returns the agent's answer.

| Part | What it is | Who reads it |
| --- | --- | --- |
| Agent card | JSON at `/.well-known/agent-card.json` with name, description, skills and interfaces | The client, before it sends anything |
| Endpoint | The URL that accepts A2A messages, here `/a2a/hr-agent` | The client, on every call |
| Protocol binding | JSON-RPC over HTTP or HTTP+JSON | The client picks one the card lists |

Learn separates the integration patterns by need. Use A2A when the other side is an agent with its own reasoning, built on an external framework or hosted outside Copilot Studio. Use an MCP server when you only expose tools, and the Activity Protocol for agents built with the Microsoft 365 Agents SDK.

## The HR agent in the container

The sample in [src/hr-a2a-agent](../../../src/hr-a2a-agent/Program.cs) is one ASP.NET Core project with a single `Program.cs`. It connects to the class HR MCP server, lists its tools and hands them to an Agent Framework agent that runs on a model in a Microsoft Foundry project. The agent follows short instructions: use the HR tools for every fact about people, confirm before removing an employee.

```mermaid
flowchart LR
    CS["Copilot Studio<br/>front desk agent"] -->|"A2A message<br/>/a2a/hr-agent"| C["Container<br/>Agent Framework agent"]
    C -->|"model call"| F["Microsoft Foundry<br/>gpt-5-mini"]
    C -->|"MCP tools"| H["HR MCP server"]
    CS -.->|"agent card<br/>/.well-known/agent-card.json"| C
```

Three registrations turn the agent into an A2A server. `AddA2AServer` registers a server for the keyed agent, `MapA2AWithV03Compat` maps the endpoint at `/a2a/hr-agent`, and `MapAgentCardGetWithV03Compat` serves the card. The hosting packages `Microsoft.Agents.AI.Hosting.A2A.AspNetCore` and `Microsoft.Agents.AI.Foundry` are prerelease versions, so the project pins the exact version it was built with.

The Agent Framework documentation shows the basic variant with `MapA2AHttpJson` and `MapWellKnownAgentCard`. The sample maps the `V03Compat` variants from the `A2A.V0_3Compat` package, so one endpoint serves A2A v0.3 and v1.0. Copilot Studio behaves as a v0.3 client in Microsoft's sample: it sends JSON-RPC `message/send` and puts the chat history in the metadata key `copilotstudio.microsoft.com/a2a/chathistory`; Learn doesn't state the protocol version.

The card follows the caller. A request without an `A2A-Version` header gets the v0.3 card with `protocolVersion` 0.3.0, and a request with `A2A-Version: 1.0` gets the v1 card, which lists both the JSON-RPC and the HTTP+JSON interface.

## What goes in the agent card

The card is the first thing Copilot Studio reads, and its description decides when the orchestrator calls the agent. The sample describes what the agent answers and what it can change, and lists three skills with examples: find employees, manage employees and assign shifts. Learn requires a description between 30 and 1,000 characters when the agent is added in the Microsoft Copilot harness, and recommends a specific description with no overlap to the other tools and agents.

The card also carries the public address of the agent. The container reads it from the `PUBLIC_BASE_URL` setting and writes it into both interfaces, so the same image works on localhost and behind a Container Apps hostname. A card that advertises `http://localhost:8088` after deployment is the most common reason a deployed agent answers a browser but not a client.

## Running it in a container

The container needs four settings. They are `FOUNDRY_PROJECT_ENDPOINT` and `FOUNDRY_MODEL` for the model, `HR_MCP_URL` for the tools and `PUBLIC_BASE_URL` for the card. The Dockerfile builds the project with the .NET SDK image, copies the result into the ASP.NET image and listens on port 8088.

The model call uses `DefaultAzureCredential`, so no key is stored in the image or the settings. On your machine it picks up the Azure CLI sign-in when you run the project with `dotnet run`. Inside a container the CLI sign-in is not visible, so a local container receives a service principal through environment variables, and the deployed container uses a user-assigned managed identity that holds the **Foundry User** role on the Foundry resource.

## Hosting it on Azure Container Apps

[deploy.azcli](../../../src/hr-a2a-agent/deploy.azcli) builds the image in Azure Container Registry and runs it as a container app with external ingress on port 8088. The app gets a user-assigned managed identity with `AcrPull` on the registry and **Foundry User** on the Foundry resource, so it pulls its image and calls the model without a secret. The script ends by printing the agent card URL.

Copilot Studio calls the agent from the public internet, so the ingress is external and the hostname is public. The sample has no authentication on the incoming side, which suits a class demo; a production agent sits behind an API key or OAuth 2.0, both of which Copilot Studio can send. The default session store of the Agent Framework keeps conversations in memory, so a restart or a second replica loses them, which is why the script runs a single replica.

## Connecting it in Copilot Studio

A Standard agent (Learn: standard harness) adds the container on its **Agents** page: **Add agent** > **A2A agent**. You enter the endpoint URL of the agent, which is what Learn asks for in this experience. Copilot Studio then looks for a card on the well-known address and fills in name and description; when it cannot, you type them.

| Field | What to enter | Why it matters |
| --- | --- | --- |
| Endpoint URL | `https://<host>/a2a/hr-agent` | Where Copilot Studio sends messages |
| Name and description | Filled in from the agent card | The planner's signal for when to call the agent |
| Authentication | **None**, **API key** or **OAuth 2.0** | Must match what the container enforces |
| Connection | An existing or new connection | A2A connections use the custom connector infrastructure |

An agent built with the Microsoft Copilot harness takes the same container under **Build** > **Connected agents** > **Add** > **Add A2A agent**. There the wizard asks for the agent card URL, `https://<host>/.well-known/agent-card.json`, and enforces the 30 to 1,000 character description. The harness bills Copilot Credits by usage.

After the connection exists, generative orchestration decides per message whether to delegate. Its signals are the connected agent's name and description, the user's message and the primary agent's instructions. Each A2A request carries a `contextId`, message IDs, locale information and the full chat history in the message metadata, so the remote agent can use more than the last sentence.

## Testing the route

Test in two directions. Send a question inside the agent's domain, such as who speaks Spanish, and confirm that the answer comes from the container and that the activity map shows the connected agent. Then send a question outside its domain and confirm that the primary agent handles it without calling the container.

A failed call is easiest to read from the container's own log, because the agent receives every task Copilot Studio delegates. Learn lists the checks for a card that does not fill in: the agent card URL, a card at a different address, and the reachability of the host from the public internet.

## Responsibilities and limits

Connecting an agent outside Copilot Studio makes you responsible for how it is used. Learn names four checks: data flows between the agents, the quality and security of the remote agent, the permissions and approvals it is given, and observability and human oversight.

| Check | In this sample |
| --- | --- |
| Data flows | The conversation reaches the container, the model in Foundry and the HR MCP server |
| Permissions | The agent can add, update and remove employees; its instructions ask for confirmation before a removal |
| Observability | The container app log shows each task; the activity map shows each route |
| Responses | The default hosting returns an A2A message and never an A2A task, so long-running work is not modelled |

## Hands-On Demos

| Demo | Description | Agent type |
|------|-------------|------------|
| [Connect a Containerized HR Agent over A2A](01-a2a-connect-agent-standard-demo.md) | The presenter builds and runs the Agent Framework container, deploys it to Azure Container Apps, adds it to a Copilot Studio agent as an A2A agent and traces an HR question and a non-HR question. | Standard |

## Hands-On Lab

- [Connect the HR A2A Agent to a Front Desk Agent](../../../labs/04-agents-in-depth/06-a2a/lab-01-connect-the-hr-a2a-agent-standard.md): learners connect the trainer's hosted HR agent to a new front desk agent and trace which questions reach it.

## Key Topics covered in this module

[Connect an agent available over the Agent2Agent (A2A) protocol](https://learn.microsoft.com/microsoft-copilot-studio/add-agent-agent-to-agent)

[Add an A2A agent as a connected agent (Microsoft Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/add-agent-to-agent)

[A2A Hosting in Agent Framework](https://learn.microsoft.com/agent-framework/hosting/self-hosting/a2a/dotnet)

[Agent2Agent protocol](https://a2a-protocol.org/)

[Add other agents overview](https://learn.microsoft.com/microsoft-copilot-studio/authoring-add-other-agents)
