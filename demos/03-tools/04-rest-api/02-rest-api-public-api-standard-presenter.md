# Present: Call a Public API from a Topic and as a REST API Tool

**Guide:** [Call a Public API from a Topic and as a REST API Tool](02-rest-api-public-api-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

The help desk lands laptop rollouts on public holidays because it has no calendar data. You call a free public holiday API twice, from a topic with an HTTP request node and as a REST API tool built from an OpenAPI description, and compare what each path can do.

1. Call the API from a [Public holidays](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/a7784f36-08af-46fa-aff1-b4d99d2ae7a2) topic
2. Describe the endpoint in OpenAPI
3. Add the [Public Holidays - Public Holidays](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/actions-adaptive/f571cd3a-6dcc-4df0-99d1-907199265123/details) tool
4. Let the orchestrator call the tool

```text
Is 8 December 2026 a public holiday in Austria?
```

```text
Which public holidays does Austria have in December 2026?
```

5. Ask for what only the tool can answer

```text
List the public holidays in Austria for 2027.
```
