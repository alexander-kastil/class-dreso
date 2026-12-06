# Present: Ground the Help Desk Agent in Public Content

**Guide:** [Ground the Help Desk Agent in Public Content](02-knowledge-public-website-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

The help desk agent answers VPN questions from the model's general knowledge and cites nothing anyone can check. You add two public websites with descriptions that steer the agent, prove the grounding with citations and the activity map, and decide what happens when no source knows the answer.

1. Add two public websites with distinct descriptions on the [Knowledge](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/knowledge) page
2. Ask questions and read the citations and the activity map

```text
Windows Hello face sign-in stopped working after an update. How do I set it up again?
```

```text
OneDrive shows a red X on some files in File Explorer. What does it mean and how do I fix it?
```

3. Block answers that have no source on the [Generative AI](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/manage/advancedSettings) page

```text
How many vacation days does a new Grey Logistics employee get?
```

4. Turn on web search for questions beyond your sources in [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)

```text
How do I pair a Logitech MX Master 3S mouse with a Windows 11 laptop over Bluetooth?
```

5. Add suggested prompts for Teams and Copilot Chat in [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview)
