# Present: Build a Device Issue Topic with Custom Entities

**Guide:** [Build a Device Issue Topic with Custom Entities](02-demo-topic-slot-filling.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview), switched to classic orchestration

A device ticket needs the device, its asset tag and a contact address, and free text delivers them in every spelling. You build a classic topic with a closed list entity and a regular expression entity, show proactive slot filling skip questions already answered, and decide what happens after invalid answers.

1. Create the Device type closed list entity
2. Create the Asset tag regular expression entity
3. Build the Report a device issue topic
4. Watch proactive slot filling fill two answers at once
5. Decide what happens after invalid answers
