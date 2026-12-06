# Connect a Containerized HR Agent over A2A

The HR team keeps its agent in code, in a container, and the people who ask HR questions work in a Copilot Studio front desk agent. Rebuilding the HR logic in Copilot Studio would leave two versions to keep in sync. In this demo you run the HR agent as a container, deploy it to Azure Container Apps, connect it to a Copilot Studio agent over A2A and watch an HR question cross the line while an unrelated question stays.

What you practice here: running an Agent Framework agent as an A2A server in a container, publishing it on Azure Container Apps, and connecting it as an A2A agent.

Duration: about 35 minutes.

## What you'll build

- The `hr-a2a-agent` container image, run locally and answering an A2A message.
- A container app on Azure Container Apps with a public agent card.
- An A2A connection from a Copilot Studio Standard agent to the container.
- A traced HR question and a traced non-HR question.

## Prerequisites

- The [sample project](../../../src/hr-a2a-agent/Program.cs) on your machine, Docker running, and the Azure CLI signed in with `az login`.
- The class Foundry project with a `gpt-5-mini` deployment and the **Foundry User** role for you, as described in [Foundry Project for the Foundry Agent Labs](../../../setup/foundry-project.md); you need its project endpoint, resource group and account name.
- A service principal with the **Foundry User** role on that project for the local container: its tenant ID, client ID and client secret. The deployed container uses a managed identity instead.
- A Standard agent (Learn: standard harness) named HR Front Desk, created from the **New agent** dropdown on the Copilot Studio home page: under **Other ways to build**, select **Agent** with the **Standard** badge. Keep generative orchestration on, and add no HR knowledge or tools to it.

## Exercise 1: Build and run the container

The agent is one ASP.NET Core project. Building it into an image and running it locally proves that the agent works before any cloud or Copilot Studio is involved.

1. In the project folder, build the image:

```bash
docker build -t hr-a2a-agent:local .
```

2. Run it with your Foundry settings and the service principal, replacing each placeholder:

```bash
docker run -d --name hr-a2a-agent -p 8088:8088 \
  -e FOUNDRY_PROJECT_ENDPOINT=<project-endpoint> \
  -e FOUNDRY_MODEL=gpt-5-mini \
  -e HR_MCP_URL=https://lab-human-resource-mcp.azurewebsites.net/mcp \
  -e PUBLIC_BASE_URL=http://localhost:8088 \
  -e AZURE_TENANT_ID=<tenant-id> \
  -e AZURE_CLIENT_ID=<client-id> \
  -e AZURE_CLIENT_SECRET=<client-secret> \
  hr-a2a-agent:local
```

3. Check that the container started:

```bash
docker logs hr-a2a-agent
```

Expected: the log shows ASP.NET Core listening on `http://[::]:8088` and no exception. An exception about `FOUNDRY_PROJECT_ENDPOINT` or `HR_MCP_URL` means a setting is missing.

## Exercise 2: Read the agent card

The card is what a client reads before it sends anything, and Copilot Studio fills in the agent's name and description from it. Reading it yourself shows exactly what the front desk agent will see.

1. Fetch the card:

```bash
curl http://localhost:8088/.well-known/agent-card.json
```

Expected: JSON with the name `HR Agent`, a description about employees, languages, skills and shifts, three skills (`find-employees`, `manage-employees`, `assign-shifts`) and `protocolVersion` 0.3.0, the card a v0.3 client such as Copilot Studio receives.

2. Fetch the v1 card with the version header:

```bash
curl -H "A2A-Version: 1.0" http://localhost:8088/.well-known/agent-card.json
```

Expected: the same agent as a v1 card with two interfaces, JSON-RPC and HTTP+JSON, both with the URL `http://localhost:8088/a2a/hr-agent`.

## Exercise 3: Send an A2A message

An A2A client sends a message to the endpoint and receives the agent's answer. Sending one by hand shows the exchange that Copilot Studio performs on your behalf.

1. Send a JSON-RPC `message/send` request:

```bash
curl -X POST http://localhost:8088/a2a/hr-agent -H "Content-Type: application/json" -d '{"jsonrpc":"2.0","id":"1","method":"message/send","params":{"message":{"messageId":"m-1","role":"user","parts":[{"kind":"text","text":"Who speaks Spanish?"}]}}}'
```

Expected: a JSON-RPC response whose result is a message with a text part that lists the employees the HR MCP server knows who speak Spanish. The answer comes from the HR tools; the agent doesn't invent people.

## Exercise 4: Deploy the container to Azure Container Apps

Copilot Studio calls the agent from the public internet, so it needs a public address. [deploy.azcli](../../../src/hr-a2a-agent/deploy.azcli) builds the image in Azure Container Registry and runs it as a container app with external ingress, a managed identity and the same four settings you passed to Docker.

1. Stop the local container:

```bash
docker rm -f hr-a2a-agent
```

2. Set the variables that point the script at your Foundry project, then run the script line by line in the project folder:

```bash
export FOUNDRY_RG=<foundry-resource-group>
export FOUNDRY_ACCOUNT=<foundry-account-name>
export FOUNDRY_PROJECT=<foundry-project-name>
```

3. Run the script's last line again to print the card address, and open it in the browser:

```bash
echo https://$(az containerapp show -n hr-a2a-agent -g rg-cowork-copilot-studio --query properties.configuration.ingress.fqdn -o tsv)/.well-known/agent-card.json
```

Expected: the script ends with the card URL, and the card opens in the browser with `PUBLIC_BASE_URL` in its interfaces: `https://<fqdn>/a2a/hr-agent` and no `localhost`. Note the host name; you need it in Exercise 5.

> **Warning:** The container app has no incoming authentication. Anyone who knows the address can ask the agent about employees, so remove the app after the session.

## Exercise 5: Connect the container to the front desk agent

The connection tells Copilot Studio where to send messages, and the description from the card tells the planner when to do it. The endpoint to enter is the agent's A2A endpoint; the address of the card goes nowhere in this form.

1. Open HR Front Desk, go to the **Agents** page, select **Add**, then under **Connect to an external agent** select **Agent2Agent**.
2. Enter this **Agent endpoint URL**, with your host name:

```text
https://<fqdn>/a2a/hr-agent
```

3. Copilot Studio shows "We couldn't find an agent card": the browser can't read the card because the container sends no CORS header. Enter the name and the card's description yourself. The name must be unique in the environment; a second `HR Agent` fails with "custom connector already exists".
4. Set **Authentication** to **None** and select **Create**.
5. Under **Connection**, select **Create new connection**, then **Create**, and select **Add and configure**.

Expected: HR Agent appears on the **Agents** page of HR Front Desk with the description you entered.

> **Tip:** An agent built with the Microsoft Copilot harness adds the same container under **Build** > **Connected agents** > **Add** > **Add A2A agent**, and asks for the agent card URL instead.

## Exercise 6: Route an HR question and a non-HR question

The front desk agent has no HR tools of its own, so an answer about employees can only come from the container. The activity map shows which agent each question reached.

1. Open the test pane, turn on **More (…)** > **Show activity map when testing**, and send:

```text
Which employees speak Spanish, and what is their current role?
```

2. In a new test conversation, send:

```text
How do I reset my Outlook password?
```

3. In a new test conversation, send a request that changes data and a follow-up that depends on it:

```text
Put Anna on the bar shift on 2026-12-10 starting at 14:00. Who else works that shift?
```

Expected: the first question shows an HR Agent node in the activity map, and the reply lists the Spanish speakers with their roles from the HR MCP server. The second question runs without an HR Agent node, and the front desk agent answers on its own. The third question reaches the HR Agent, which assigns the shift but cannot list who else works it, because the HR tools have no shift roster; the container's log shows the task:

```bash
az containerapp logs show -n hr-a2a-agent -g rg-cowork-copilot-studio --follow false
```

## Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| The card works in the browser but the call fails | The card advertises `localhost` because `PUBLIC_BASE_URL` was not set | Set `PUBLIC_BASE_URL` to `https://<fqdn>` on the container app and restart it |
| The container exits at startup | `FOUNDRY_PROJECT_ENDPOINT` or `HR_MCP_URL` is missing | Pass both settings and read `docker logs` |
| The agent answers with a 401 or 403 from Foundry | The identity lacks the **Foundry User** role on the Foundry resource | Assign the role to the service principal or to the managed identity |
| Name and description don't fill in | The endpoint is wrong, or the host is not reachable from the internet | Open the card in a browser first and check the endpoint ends in `/a2a/hr-agent` |
| HR questions never reach the agent | The description overlaps another tool, or generative orchestration is off | Sharpen the description and check **Settings** > **Generative AI** |

## Summary

You ran an Agent Framework agent as an A2A server in a container, published it on Azure Container Apps and connected it to a Copilot Studio agent. You can now:

- Read an agent card and send an A2A message by hand
- Explain why `PUBLIC_BASE_URL` decides whether a deployed card works
- Add an A2A agent on the **Agents** page with an endpoint URL and the authentication the container enforces
- Prove in the activity map which questions reach the container and which stay with the front desk agent
