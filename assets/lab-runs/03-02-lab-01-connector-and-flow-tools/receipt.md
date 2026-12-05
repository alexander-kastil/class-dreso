# Receipt: 03-tools/02-connectors lab-01 (run 2026-12-05, owner's Chrome, Default env)

Verdict: verified with deviations (all steps executed; evidence = key screenshots in evidence/, shot-01..08, not one per step).

Created: agent HR Agent (bots/6ac78b20-edf0-f111-84e9-7c1e528616d5), tool List HR candidates, agent flow Insert new candidate for HR (8523ad6b-eef0-f111-84e9-7c1e528616d5, published), tool Insert new candidate for HR, topic Add a new candidate to Excel; topics Goodbye, Greeting, Start Over, Thank you disabled. Excel rows added to LAB-Sample-list-of-candidates-0306.xlsx (Copilot Demo Office > Documents): John White, Mary Black.

| Step | Result |
| --- | --- |
| Setup HR Agent (create, description, instructions) | Verified. Deviation: Home has no "Other ways to build"; use the "Explore what else is possible with agents" row, then Agent (Standard). |
| Ex1 S1 List HR candidates tool | Verified. Deviations: tile is "Excel" (not "Excel Online (Business)"); a LAB Excel connection was preselected; Document Library list loads lazily; no file Sample-list-of-candidates.xlsx on site, used existing LAB-Sample-list-of-candidates-0306.xlsx; first Save shows "unexpected error" banner yet saves inputs, name needs a second Save. |
| Ex1 S2 test prompt | Verified. No "Connect to continue" card appeared (connection existing); 10 candidates listed. |
| Ex1 S3 agent flow | Verified. Deviations: inputs are named text, text_1..text_3 (fixed); the field you type is the description. Column mapping needs "/" > Insert expression `triggerBody()?['text']` etc. Response value typed with @{...} is converted to dynamic tokens. Rename of the Excel action did not persist. Flow Publish then "Go back to agent". |
| Ex1 S3 tool + test prompt | Verified. Reply: "The candidate John White was inserted into the HR Excel spreadsheet as HR Administrator with expertise Compliance."; row visible in later list (12 rows). |
| Ex2 topic + card + tool mapping + End topic | Verified. Card typed minified into Edit adaptive card > payload editor; tool node via + > Add a tool > Tool tab; Set value picker adds all four inputs. |
| Ex2 test | Verified. Mary Black / Recruiter / Onboarding submitted, shows in candidate list. Toggles for disabling topics ignore fast successive clicks; click one at a time. |
