# Present: Turn a Market Brief into a Repeatable Product Pitch

**Guide:** [Turn a Market Brief into a Repeatable Product Pitch](01-cowork-skill-pitch-demo.md)

**Agents:** Copilot Cowork with the custom `product-pitch` skill

You author a custom `SKILL.md` that turns a research brief into a partner-ready pitch deck in the house structure. Then you run it and tune it until every claim in the pitch is backed by evidence.

1. Load the demo files
2. Find the pitch hiding in the brief

```text
Read aw26-market-brief.docx. It ends with three prioritised moves for AW26. For each move, tell me whether it could be pitched to a wholesale partner or whether it is purely internal work, and say why. Then tell me which parts of the brief are evidence a partner would find convincing, and which parts we would never put in front of them.
```

3. Map the house structure to its evidence

```text
Now open pitch-deck-structure.pptx. This is our house pitch structure for wholesale partners. For each of the seven cards, tell me which specific content from aw26-market-brief.docx would fill it, and name the source or number you would cite. Flag any card the brief cannot fill on its own and say what else you would need.
```

```text
Write me a short mapping table with one row per card: card number, card name, what fills it, and where that content comes from. Mark any card that needs input from me rather than from the brief.
```

4. Author the [product-pitch](https://copilot.cloud.microsoft/plugins?pluginsTab=cowork&coworkPage=detail&coworkSkillName=product-pitch) skill
5. Run the skill and pressure-test the result

```text
Run my Product Pitch skill against aw26-market-brief.docx. The pitch is for the AW26 trail-running capsule going to our wholesale partners. Build the seven-card deck and show it to me before you save anything.
```

```text
Go through every factual claim on The shift, The gap, and Why Aurora. For each one, quote the line in aw26-market-brief.docx that supports it. Show me any claim you cannot support that way, and tell me whether you carried over anything from the brief that should have stayed internal.
```

6. Tune the [product-pitch](https://copilot.cloud.microsoft/plugins?pluginsTab=cowork&coworkPage=detail&coworkSkillName=product-pitch) skill for discovery and evidence discipline

```text
Look at my Product Pitch skill description and instructions. Which pitch requests phrased the way I actually talk would fail to trigger it? And which instruction let through the weak claims we just found? Suggest a tighter description and the specific instruction changes that would fix both.
```

```text
Yes, make these changes to my Product Pitch skill.
```

```text
I need a partner deck for the AW26 trail-running capsule off the back of this brief. Build it in our usual structure.
```

```text
Approved. Build the deck now and keep placeholders for anything I have not supplied.
```
