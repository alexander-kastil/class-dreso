# Present: Build a Device Issue Topic with Custom Entities

**Guide:** [Build a Device Issue Topic with Custom Entities](demo-build-a-slot-filling-topic.md)

**Agents:** Grey Logistics IT Help Desk, switched to classic orchestration

- Custom entities (Device type with synonyms, Asset tag) turn free text into clean values.
- Each **Question** node is bound to an entity.
- Slot filling: one message fills two questions and the topic jumps straight to the email.
- One retry, then a default value instead of a dead end.
