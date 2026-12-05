# Present: Build a Device Issue Topic with Custom Entities

**Guide:** [Build a Device Issue Topic with Custom Entities](demo-build-a-slot-filling-topic.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview), switched to classic orchestration

- Custom entities (Device type with synonyms, Asset tag) turn free text into clean values.
- Each **Question** node is bound to an entity.
- Slot filling: one message fills two questions and the topic jumps straight to the email.
- One retry, then a default value instead of a dead end.
