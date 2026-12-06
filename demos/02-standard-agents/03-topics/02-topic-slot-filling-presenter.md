# Present: Build a Device Issue Topic with Custom Entities

**Guide:** [Build a Device Issue Topic with Custom Entities](02-topic-slot-filling-demo.md)

**Agents:** [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview), switched to classic orchestration

A device ticket needs the device, its asset tag and a contact address, and free text delivers them in every spelling. You build a classic topic with a closed list entity and a regular expression entity, show proactive slot filling skip questions already answered, and decide what happens after invalid answers.

1. Create the Device type closed list entity on the [Entities](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/manage/entities) page
2. Create the Asset tag regular expression entity on the [Entities](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/manage/entities) page
3. Build the [Report a device issue](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f849d654-68bd-48d0-9fcb-874bdc083980) topic
4. Watch proactive slot filling fill two answers at once

```text
My notebook CT-104233 has a cracked screen
```

5. Decide what happens after invalid answers in the [Report a device issue](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/adaptive/f849d654-68bd-48d0-9fcb-874bdc083980) topic

```text
My monitor stopped working
```

```text
I can't find a sticker
```
