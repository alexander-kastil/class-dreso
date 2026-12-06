# Present: Give the Help Desk Agent Connector Tools

**Guide:** [Give the Help Desk Agent Connector Tools](02-connector-tools-chain-standard-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

A cracked laptop screen still needs someone to find the manager and a colleague and to send the email. You give the help desk three prebuilt connector tools, chain them from one sentence with a confirmation before any mail goes out, and package them in a component collection for the next agent.

1. Look up the user's manager with a connector tool
2. Send email only after the user confirms

```text
Email my manager that my laptop screen cracked and I need a loaner laptop until Friday.
```

3. Find a colleague from the conversation

```text
How can I reach <colleague name>?
```

```text
I need to find a colleague's phone number.
```

4. Chain the tools in one request

```text
Let <colleague name> know the projector in meeting room 4 is fixed, and copy my manager.
```

5. Package the tools in a component collection on the [Component collections](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/manage/componentCollections) page
