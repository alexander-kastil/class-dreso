# Present: Post Trip Summaries to Teams with a Connector Tool

**Guide:** [Post Trip Summaries to Teams with a Connector Tool](01-connector-teams-post-standard-demo.md)

**Agents:** [CS-Travel Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/overview)

Trip requests that stay in the chat never reach the travel desk, which works in a Teams channel. You rebuild CS-Travel Agent, let it collect a booking with the Book Trip topic, and give it a Teams connector tool that posts the trip summary to the channel on its own.

1. Create [CS-Travel Agent](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/overview)

```text
What should I pack for three days in Vienna in May?
```

2. Ground the agent in the [Sightseeing](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/knowledge) site

```text
What should I see on a one-day visit?
```

3. Add the [Book Trip](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/adaptive/0393a9b7-feef-4b83-adde-d7d55df2d631) topic from its YAML
4. Add the [CS-Post message in a chat or channel](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/f073f6be-72cd-f111-a05a-7c1e528616d5/actions-adaptive/dbd3e489-aa44-4ebb-866f-639ee9668562/details) tool
5. Post the trip summary to a channel

```text
Post my trip summary to the General channel in the <your-team> team.
```
