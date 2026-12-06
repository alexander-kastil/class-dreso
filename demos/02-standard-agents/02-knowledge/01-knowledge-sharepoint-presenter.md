# Present: Ground the Onboarding Assistant in Two SharePoint Sites

**Guide:** [Ground the Onboarding Assistant in Two SharePoint Sites](01-knowledge-sharepoint-demo.md)

**Agents:** [CS-Employee Onboarding Assistant](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/bd42a7f9-6dcd-f111-a05a-7c1e528616d5/overview)

The onboarding assistant has manners but no documents, so it sends new employees to HR. You add the HR Documents and Sightseeing SharePoint sites as knowledge, write the descriptions the agent picks them by, and trace every answer to its source through the citations.

1. Add the [HR Documents](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/bd42a7f9-6dcd-f111-a05a-7c1e528616d5/knowledge) site
2. Add the [Sightseeing](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/bd42a7f9-6dcd-f111-a05a-7c1e528616d5/knowledge) site and point the instructions at it
3. Answer an onboarding question from HR Documents

```text
Where can I find the benefits enrollment form?
```

```text
What do I need to complete in my first week?
```

4. Answer a sightseeing question from the Sightseeing site

```text
I start next Monday. What should I see near the office after work?
```

5. Ask a question no source covers

```text
What is the company's policy on bringing my dog to the office?
```

```text
What's the capital of Australia, and can you write me a limerick about it?
```
