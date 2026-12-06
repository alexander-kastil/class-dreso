# Present: Extend Cowork with a Community Plugin

**Guide:** [Extend Cowork with a Community Plugin](01-cowork-plugins-demo.md)

**Agents:** Copilot Cowork with the community `dietitian` plugin and the built-in Word skill

You install the community `dietitian` plugin and combine its two clinical skills with Cowork's built-in Word skill to produce a client nutrition packet. The installed skills behave like built-in ones.

1. Load the demo files
2. Install the [dietitian](https://copilot.cloud.microsoft/plugins?pluginsTab=cowork&coworkPage=detail&coworkPluginId=T_8e96f6c9-ecdb-a68d-383c-a3b6249b1e0a) plugin
3. Draft the nutrition assessment

```text
Read client-intake.docx. Using the clinical-nutrition skill, draft a nutrition assessment for this client. Calculate estimated energy and protein needs and show your assumptions. Interpret the labs, including A1C, fasting glucose, the lipid panel, and albumin. Identify the condition-specific considerations for type 2 diabetes and hypertension, and note any priorities a dietitian should weigh first.
```

4. Turn the assessment into a client handout

```text
Using the dietary-communication skill, turn the assessment into a client-facing education handout for this client. Write it at a simplified health-literacy level in plain language. Use weight-neutral, non-judgmental wording, and give food amounts in household measures like cups and spoons rather than grams. Include a simple one-day meal-plan outline that keeps her West African dishes, and finish with two or three SMART goals she can start this week.
```

5. Compile the client nutrition packet

```text
Using the Word skill, compile the nutrition assessment and the client education handout into one Word document titled "Client Nutrition Packet - NUT-2041". Put the clinical assessment first as an internal section, then the client-facing handout. At the top of the document, add this exact line in bold: "DRAFT ONLY. Not medical nutrition therapy. A registered dietitian must review and approve before any client use." Save it as a .docx.
```

6. Watch installed plugin skills behave like built-in ones
