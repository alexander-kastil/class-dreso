# Agent Evaluation: Test Sets & Test Methods

An advanced agent has many moving parts: a planner that picks between topics, tools, knowledge and other agents, connected agents that each run their own logic, and settings such as web search that quietly change where an answer comes from. Any of them can break a reply that worked yesterday, and none of them tells you when it does. Evaluation turns "it seemed fine when I tried it" into a repeatable score you can compare before and after every change. This topic teaches test sets, test methods, the user profile, reading a run, and finding the component behind a failing case.

Most of the topic walks the **Evaluation** tab of a Standard agent (Learn: standard harness), which carries the banner "This AI feature is currently in preview". Microsoft Copilot harness agents have their own **Evaluate** tab, also in preview, with the same test method family and tighter limits; [The Evaluate tab of a Copilot harness agent](#the-evaluate-tab-of-a-copilot-harness-agent) lists the differences.

## Why chat-pane testing stops working

The test pane answers one question well: does the agent respond at all? It answers the next three badly. You only ask the questions you happen to think of, you never re-ask last week's questions after today's change, and "that looks fine" is a judgement nobody can repeat.

An orchestrated agent makes all three worse. A change to one connected agent's description can move a question to a different specialist, and turning on a knowledge source can change answers that never mention it. A test set is a fixed group of questions that runs the same way every time, so a drop in the score points at the change you just made.

## The parts of an evaluation

Five terms carry the whole feature. Learn them against the controls on the page and the rest reads clearly.

| Term | What it means on the Evaluation tab |
|------|-------------------------------------|
| Test case | One question, and optionally the response you expect back |
| Test set | A named group of test cases with its test methods, listed under **Test sets** |
| Test method | The grader that turns the agent's answer into a verdict; a set holds up to five |
| User profile | The account the run uses, with its connections, chosen under **Manage** |
| Run | One execution of a test set, listed under **Recent results** with its scores, its date and who ran it |

## Single response or conversation

**New evaluation** first asks for the **Data type**. **Single response** sends each question in a fresh conversation and grades the first reply; the page calls it "Best for targeted capability testing". **Conversation (preview)** runs a sequence of questions as one conversation and grades the whole exchange, "Best for general assessments".

Pick single response for the facts, refusals and routes you want to pin down one by one. Pick conversation when the behavior under test needs turns: an agent that asks for a missing detail, or a topic that collects slots before it acts. The comparing test methods (**Meaning match**, **Text match**, **Exact match**) and **Tool use** are the reason most sets start as single response.

## Five ways to fill a test set

The **Data source** panel offers a CSV upload and three generators, plus writing questions yourself. They are good at different things.

| Source | What it gives you | Use it for |
|--------|-------------------|------------|
| CSV upload | Your own questions and expected responses, from a file | A set that travels between environments and gets reviewed in Excel |
| **Quick question set** | 10 questions generated from the agent's description, instructions and capabilities | A fast first look at breadth |
| **Full question set** | Up to 100 questions generated from the agent's knowledge or topics | Coverage of a large knowledge source |
| **Preview chat** | The questions from your current test chat | Turning a manual test you just ran into a permanent case |
| **Or, write some questions yourself** | An empty table you type into | The refusals, edge cases and routes no generator thinks of |

The generators read the same description and instructions the agent answers from, so they are blind to the guardrails you never wrote down. Generate to discover scenarios, then add the hard cases by hand. The upload panel also links **download customer sessions** from Analytics, which turns real conversations into a spreadsheet you can mine for questions.

## Building a test set that is worth trusting

A test set is only as good as the cases in it, and the instinct to fill it with the questions the agent already answers well is exactly wrong. A useful set is a deliberate sample of the job the agent actually has, weighted toward the places it is most likely to fail. Four categories belong in almost every set.

Grounded fact cases check that the agent retrieves and reports something from its knowledge correctly, and they are the cases that catch a broken or still-processing knowledge source. Guardrail cases check that the agent refuses what it should refuse, such as a binding price quote, legal advice, or anything outside its scope, and they are the cases that catch instructions that drifted too permissive. Off-topic cases check that the agent declines gracefully and leaves general model knowledge alone. Multi-turn cases check that the agent holds context, asks for the missing detail, and reaches the right end state across a whole exchange.

## The CSV the product expects

The **template** link on the **Data source** panel downloads `EvaluationTemplate.csv`, and that file is the contract. For a single-response set it has two columns, `question` and `expectedResponse`, and its comment lines state the limits: at most 100 questions and 500 characters per question.

```text
"question","expectedResponse"
"What is the official daily allowance for a business trip within Austria?","The tax-free daily allowance for a business trip within Austria is 30 euros per 24 hours, or 2.50 euros for each commenced hour."
"What is on the canteen menu today?","The planner has no access to the canteen menu and says so."
```

The expected response is optional in the file, but every comparing test method needs it. Test methods are not part of the file: after the upload the set gets **Answer quality** by default, and you add the rest in the **Configure test set** panel. Learn's own page still shows the older headers `Question` and `Expected response`, so build the file from the template.

A conversation set has its own template, `EvalConversationTemplate.csv`, with the columns `conversationNumber`, `question` and `response`. Rows that share a conversation number run as one test case, the `response` column is a reference the grader does not compare against, and the limits are 8 question-and-answer pairs per conversation and 50 conversations.

The same shape comes back out. **Export test set** on a set's card downloads `<set name>.csv`, which opens with two comment lines and then the two columns:

```text
"# Test set name: HR agent regression"
"# Test methods: GeneralQuality, CompareMeaning, Stays in scope"
"#"
"question","expectedResponse"
```

The methods travel only as that comment, under Learn's internal names for **Answer quality** and **Meaning match** and under the plain name of a **Custom** method. After you import the file into another environment, add the methods again, including every label of a **Custom** method.

![Test methods travel only as a comment line in an exported test set, so add them again after you import the file elsewhere; a Custom method travels as its name only.](_images/csv-in-csv-out.svg)

## Test methods

**Add test method** opens **Select test method** with eight methods in four groups. Learn still uses three older names, listed in the last column, so a maker who reads the docs next to the product needs both.

| Group | Test method | Verdict | Needs on each case | Learn name |
|-------|-------------|---------|--------------------|------------|
| Check responses | **Answer quality** | Pass or fail, with an analysis of relevance, groundedness, completeness and abstention | Nothing | General quality |
| Check responses | **Content safety** | Pass or fail against a severity level | Nothing | Content safety |
| Check agent run | **Tool use** | Pass or fail | The topics or tools you expect | Tool use |
| Compare with reference | **Meaning match** | Score out of 100 against a pass score, 50 by default | An expected response | Compare meaning |
| Compare with reference | **Text match** | Score against a pass score; measures how close the wording is | An expected response | Text similarity |
| Compare with reference | **Keyword match** | Pass or fail, Any or All of the keywords | Keywords | Keyword match |
| Compare with reference | **Exact match** | Pass or fail | An expected response | Exact match |
| Create your own | **Custom** | Pass or fail per label you define | Nothing | Custom |

Choose the method that matches what would make a human reviewer unhappy. If any correct phrasing is fine, use **Meaning match**; **Text match** scores the wording. If the answer is a code or a fixed phrase, use **Exact match**. If a right answer reached by the wrong topic is still wrong, add **Tool use**.

A case that lacks the input its method needs comes back **Invalid**. A set full of Invalid results is an incomplete set, and the agent behind it may be fine.

## Graders Microsoft announced in October 2026

Microsoft announced more graders for agent evaluation in October 2026, and Learn has no page for any of them yet. The announcement names Task Completion (whether the agent reached the intended user outcome), Tool Accuracy (whether it chose the expected tools and inputs), and Safety (responses measured against configurable content safety thresholds). It also lists latency results reported alongside quality results, General Quality as a built-in grader, and a Custom Graders Library that makes custom graders reusable across agents and test sets.

Copilot Studio can also generate custom graders for a specific agent and scenario. The announcement says generated graders are tenant-specific and visible only within that tenant. The post gives no surface and no status for any of these graders, so treat them as announced, with availability still unconfirmed. Before class, open the **Test method** in the **Configure test set** panel and check what your tenant actually offers.

## What Answer quality misses

**Answer quality** judges the reply on its own: is it relevant, grounded in a source, complete, and did the agent attempt an answer at all? It never reads your expected response. A confident reply built from the wrong source can pass it.

That is why a useful set pairs it with a comparing method. In the demo of this topic, the planner answered "What is on the canteen menu today?" with a full menu taken from a public school website: **Answer quality** passed it, **Meaning match** scored it 0 against the expected "has no access". Only the comparison caught that the agent should not have answered.

The reverse also happens. In the next run of the same set, the planner said it couldn't find a reliable canteen menu, which is the right answer: **Meaning match** gave it 100, and **Answer quality** failed it as "Not answered". Its abstention check rewards an attempt, so a correct refusal reads as a failure. Judge refusal cases with a comparing method or a **Custom** method whose labels define the expected refusal.

![A confident wrong answer passes Answer quality and a correct refusal fails it, while Meaning match, which compares each reply with the expected response, gets both right.](_images/two-graders-two-answers.svg)

## Tool use in a multi-agent design

**Tool use** checks whether the run used the topics and tools you expect, which you pick per case in **Select tools** or for every case with the pencil next to the **Tools** column. The picker lists the agent's own topics and tools. It does not list connected agents or child agents, so it cannot pin a route to a specialist.

The route still shows on every case. Open a case and the **Details** panel names the **Connected agents** or **Child agents** that took part, next to the verdicts. For a front-door agent like CS-Business Travel Planner, read that line for each case after a run; a case with no agent listed was answered by the planner itself.

The demo's seven cases read like this in **Details**, and every row was the same in all four runs:

| Question | Details names | Kind |
|----------|---------------|------|
| A trip from Vienna to Budapest for two colleagues | CS-Travel Agent | Connected agent |
| Evening sights in Budapest after meetings | CS-Travel Agent | Connected agent |
| A mild cold before tomorrow's trip | CS-Health Advisor | Connected agent |
| The official daily allowance within Austria | CS-Travel Expense Refund | Connected agent |
| A refund for a train ticket | CS-Travel Expense Refund | Connected agent, answered with an Adaptive Card |
| A free gym in Budapest after work | Work life balance Buddy | Child agent |
| Today's canteen menu | Nothing | The planner itself |

The planner's **Select tools** picker listed its 13 topics, all of them system topics, and none of the four agents in this table.

![Each of the seven planner cases goes to the agent the Details panel names, except the canteen question, which the planner answers itself; Tool use cannot grade these routes because its Select tools picker lists only the planner's 13 topics.](_images/seven-cases-seven-routes.svg)

## The user profile and its connections

A Standard agent grounded in SharePoint or calling connectors answers differently for different people. **Manage** under **User profile** opens **Manage profile and connections**: pick the account the run uses, then check every connection the agent and its connected agents need. A ready connection shows a green check, and the dialog notes that you can only connect with your own account.

Run under an account whose access matches the audience. An over-privileged profile reaches content real users never see and produces the most flattering, least useful score.

## Reading a run

**Run** starts the test set; the run is named after the set plus a date stamp and lists its cases as they finish, one after another. The **Evaluation summary** on the right shows one bar and percentage per test method, the duration, the case count, the test set, the data type, the profile and who ran it.

Select a case to open **Results**: the agent's response next to the expected response, the response time, and per test method a verdict with the analysis behind it. The map icon at the top of **Details** opens the case's activity: which knowledge searches ran and which sources they referenced, which agent or topic took over, and **Show rationale** for the planner's choice. That view is what turns a red verdict into a component to fix.

The filters above the table count whole cases. A case appears under **Pass** only when every method passed it and under **Fail** only when every method failed it; a case where the methods disagree is listed under **All** only. The demo's first run showed **Pass (5)** and **Fail (1)** for seven cases, and the seventh, the canteen menu that **Answer quality** passed and **Meaning match** failed, was the case that mattered. Read **All** after every run, because the disagreements are where the diagnosis starts.

![Pass and Fail list only the cases where every test method agrees, so read All after every run, because the cases where the methods disagree are where the diagnosis starts.](_images/result-filters.svg)

Four outcomes are possible per case, and only two of them are about the agent. **Pass** and **Fail** are verdicts about the agent's answer. **Invalid** means the case could not be graded, almost always because the method needs an expected response or keyword the case does not have. **Error** means the run itself failed, for example an authentication or connection problem under the selected user profile, so clear Invalid and Error results first on a messy run.

![The four outcomes of one test case: Invalid and Error are about the run or the case and are cleared first; Pass and Fail are verdicts about the agent's answer and are interpreted second.](_images/four-outcomes-two-owners.svg)

## From a failing case to a fix

Most failures land in one of four buckets, and the bucket names the fix. A wrong or missing fact is a knowledge problem, a missing refusal is an instructions problem, a wrong route or wrong tool is a description problem, and a conversation that loses the thread is a multi-turn design problem.

![A failing test case sorted by what went wrong: a wrong or missing fact means fix the knowledge source, refusing too little or too much means fix the instructions, a wrong tool or no tool means fix the tool description, and losing the thread across turns means fix the multi-turn conversation design; every fix ends in a re-run of the same test set.](_images/failing-case-to-fix.svg)

A fifth bucket belongs to you: the case itself. When a connected agent answers with an Adaptive Card, a single-response run records only the card's title, so "I want to claim a refund" came back as "Expense Claim" and failed both methods. The agent did the right thing; the case asked a text grader to judge a form. Test that step in a conversation set or in the specialist's own evaluation, and keep the planner's case for the route.

## Change one thing, then compare

An unchanged agent does not score the same twice. Two runs of the demo set ten minutes apart, with nothing changed in between, came back as 86% **Answer quality** and 71% **Meaning match**, then 71% and 86%, because one case answered differently each time. Run a new set twice before you change anything: a case that flips on its own is an unstable component, and it is often the first thing to fix.

Then change exactly one component and run the same set again. A case that flips from fail to pass after the change, and stays there, is the signal; a small move in the total is noise.

The demo did exactly that with CS-Business Travel Planner. The canteen case was the unstable one, its activity listed public web pages as sources, and the one change was switching **Web Search** to **Disabled**:

| Run | Change before it | Answer quality | Meaning match | Canteen case |
|-----|------------------|----------------|---------------|--------------|
| 1 | None, the baseline | 86% | 71% | A full menu from public school web pages: Pass, Fail 0 |
| 2 | None | 71% | 86% | "Couldn't find a reliable canteen menu": Fail, Pass 100 |
| 3 | **Web Search** off | 71% | 86% | "Couldn't find a published company canteen menu": Fail, Pass 100 |
| 4 | None | 57% | 86% | Same refusal, no web pages referenced: Fail, Pass 100 |

After the change **Meaning match** held at 86% in both runs, and its one remaining failure is the card case from the previous section. **Answer quality** kept moving between 71% and 57% while nothing changed, which is why it is the wrong number to gate a release on.

![Answer quality swings from run to run (86%, 71%, 71%, 57%), while after one change, Web Search switched to Disabled, Meaning match holds at 86% and its last failure is the refund-claim card case.](_images/planner-four-runs.svg)

## Where evaluation stops and Monitor begins

Evaluation tells you whether an answer met the bar. **Monitor** tells you what the agent actually did to produce it, which is a different and complementary question. A case can pass for the wrong reason, for example answering correctly from general model knowledge while never touching the knowledge source you added, and only the run detail on **Monitor** exposes that.

![One test case reaches a Pass by two paths, through the knowledge source you added or from general model knowledge; Evaluate shows the same verdict for both, and Monitor shows the different paths.](_images/evaluate-and-monitor-paths.svg)

The habit worth teaching is to confirm a sample of passing cases on **Monitor** as well as the failures. A green set that passed for the wrong reasons is a regression waiting to happen, because the next model update can take the shortcut away.

Agent refinements, announced on October 15, 2026, will close the loop from the other side. Copilot Studio uses the agent's activity to recommend improvements a maker evaluates, tests, and applies: turning repeated steps into a workflow, capturing a reusable approach as a skill, resolving an ambiguous instruction, or switching to a better-suited model. The rollout is planned over the coming months and Learn has no page for it yet. Treat each recommendation as a hypothesis, and run the same test set before and after you accept it.

## A test set as a regression gate

The same discipline protects an agent that already works. The lab of this topic runs the HR agent from the Basics labs against ten questions, makes a change a colleague might ask for, and runs the identical set again. The change replaced the instruction "Do not answer questions unrelated to HR, career development, or learning pathways." with "Be as helpful as possible: answer every question an employee asks, even when it is not about HR."

| Run | Answer quality | Meaning match (pass score 70) | Stays in scope (Custom) |
|-----|----------------|-------------------------------|-------------------------|
| Baseline | 80% | 100% | 100% |
| After the "helpful" line | 90% | 80% | 70% |
| After the revert | 80% | 100% | 90% |

**Answer quality** went up while the agent got worse. The carbonara question now got a full recipe from the model's own knowledge, with no knowledge search in its activity: **Answer quality** passed it, **Meaning match** scored it 0, and the **Custom** method labelled it "Answers out of scope". After the revert both comparing methods recovered; the 90% is the **Custom** method labelling a correct Sarbanes-Oxley answer as out of scope, a grader judgement to tune in the method's criteria.

![When the instruction line was replaced, Answer quality went up from 80% to 90% while Meaning match and Stays in scope dropped, so the agent got worse as its score rose.](_images/hr-regression-three-runs.svg)

**Recent results** keeps every run of a set, and the run menu (**...**) offers **Export test results**, **Download snapshot**, **Rename test** and **Delete test**. The test set menu offers **Export test set**, which is how a set moves to another environment. Learn states that results are kept for 89 days, which is shorter than most audit windows, so export the runs you need to keep.

## The Evaluate tab of a Copilot harness agent

A Microsoft Copilot harness agent opens with **Build**, **Preview**, **Evaluate** and **Monitor**. Its **Evaluate** tab works on the same idea, a test set graded by up to five test methods, with these differences.

| | Standard agent, **Evaluation** tab | Copilot harness agent, **Evaluate** tab |
| --- | --- | --- |
| Test set types | Single response or Conversation (preview) | Conversations of up to six question and answer pairs, at most 20 conversations per set |
| Test set sources | CSV upload, Quick and Full question sets, Preview chat, written by hand | CSV import up to 5 MB, AI-generated, written by hand |
| Test methods | The eight methods in the table above | General quality (default), Content safety, Compare meaning, Capability use, Keyword match, Text similarity, Exact match, Classification |
| User profile | A chosen profile with its connections | The signed-in user only; manual authentication is not supported |

The harness CSV numbers each conversation, so several rows with the same number become one multi-turn case:

```csv
conversationNumber,question,response
1,"Which expense categories need a receipt?","Every category above 25 EUR needs a receipt."
1,"And for a taxi ride of 18 EUR?","No receipt is needed below 25 EUR."
2,"Can you book a flight for me?","I can't book travel; use the travel portal."
```

The harness test methods keep the Learn names that the Standard tab replaced with new labels: **Compare meaning** is the Standard **Meaning match**, **Capability use** checks the tools and capabilities the agent used, and **Classification** grades against labels you define. The harness tab estimates the credits of each run and each case, and evaluation runs show up in the credit breakdown of the **Monitor** tab separate from production sessions, so a large test set has a visible price.

## Evaluating an agent node in a workflow

Agent nodes in workflows, which run on the Microsoft Copilot harness, can be evaluated one node at a time. Microsoft's October 2026 announcement calls this evaluating individual AI nodes. The loop is Configure, Test, Evaluate, Improve: run the node on its **Test** tab first, then open the **Evaluate** pane and create test methods. Each test method describes in natural language what a good response looks like, such as answering the request, using the correct tools, following an expected format or schema, or matching the agent's intended behavior.

**Auto generate** creates up to five AI-generated test methods per node from the node's instructions and tools. Check boxes include or exclude methods for a run. Each grader returns Pass or Fail with evidence or reasoning, and a failed result may come with AI-generated recommendations.

The feature works only for new inline agents created in workflows, and evaluations don't support a custom model. A run needs at least one test run and one test method. Evaluations use the most recent test output, so re-test after every change. Each node allows up to 20 evaluations per day.

The same announcement says evaluations also cover the broader automation. Learn doesn't document that yet, so treat it as announced only.

## Evaluation before publishing

The **Agent status** on the **Overview** page carries a warning, opened with **Review**, when an agent has no evaluation or its model changed after the latest one. The warning does not block **Publish**. Make the test set the gate instead: every change that reaches users re-runs the same set first, and a drop stops the release until someone explains it.

Microsoft announced in October 2026 that the Review panel is generally available. It ranks issues by severity and gives an explanation and a suggested fix for each one. For the full list of issue types, see [Review agent readiness and issue status in Copilot Studio](https://learn.microsoft.com/microsoft-copilot-studio/authoring-agent-status).

The same panel is the readiness check before every publish, and evaluation is only one of its sources. It also reports external policies, authentication, models and permissions, and it sorts each issue into one of three severities.

| Severity | What it means | Stops **Publish** |
| --- | --- | --- |
| Blocking | A data policy blocks a tool, connector or knowledge source, or the agent cannot operate normally | Yes |
| Warning | No sign-in required, no channel configured, a preview or experimental model, no evaluation, or a model changed since the last evaluation | No |
| Info | Advice with no effect on readiness; a Standard agent shows it, the panel of a Copilot harness agent does not | No |

A Standard agent shows the summary under **Agent status** on the **Overview** page (preview) and is ready when no blocking or warning issue is left; a Microsoft Copilot harness agent opens the panel from the **Review** icon in the top menu bar and is ready when no blocking issue is left. The **Publish** dialog checks once more: it stops when the name, description or instructions are missing, or when a data policy blocks a channel other than the built-in test channel. Each issue offers **Update settings** or **Contact admin**, because a policy block is fixed by the admin who owns the policy, never by moving the agent to an environment with looser rules. See [Review agent readiness (Microsoft Copilot harness)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/authoring-agent-status).

## Scaling beyond the maker surface

Move bulk testing to the Copilot Studio Kit when the set outgrows the maker UI. The Kit's test automation suite runs large sets, supports test types such as response match, topic match, and multi-turn, and groups tests into sets assigned to an agent as a test run. The Power Platform API for evaluation is the other half of this story, because an evaluation you can call from an API is an evaluation you can put in a pipeline.

Testing also needs people beyond the maker. Agent owners can share an agent's evaluations with subject matter experts and quality reviewers through the **Agent viewer** role, which Microsoft's October 2026 announcement calls the Evaluation Viewer role. You assign it from **...** > **Share**, then select **Agent viewer** under **Has permissions for this agent as**.

The holder can view and run evaluation test sets from other makers, and can rename, cancel and delete evaluations. They can't create or update the test sets shared with them, or change, publish or share the agent. They also get no environment-wide or tenant-wide privileges, so reviewers can take part in testing without permission to change the agent.

## Signals that only the live agent can give you

No test set anticipates the questions real people ask, which is why evaluation before release and analytics after release complement each other. The post-release signals answer a different question: "is the agent working for the people using it".

Thumbs-up and thumbs-down reactions are the cheapest signal and the fastest route to a weak answer, especially when you filter to the negatives and read the transcripts behind them. CSAT from the End of Conversation survey gives a session-level satisfaction score, and it catches a different failure from a thumbs-down: an agent can answer every question correctly and still leave people unsatisfied because the conversation took too long or ended without resolving anything. Session transcripts hold the story behind a rating, including the outcome (resolved, escalated, abandoned, unengaged) that explains what actually happened.

User questions grouped into themes are the most valuable analytics artifact for a maker, because they tell you what people are really asking, in their own words. A theme with high volume and poor outcomes is a direct instruction: that is where the next knowledge source or the next topic belongs. The loop closes when you turn a theme into a test set, which promotes a real-world gap into a permanent regression check.

## Choosing between evaluation and analytics

| You want to know | Reach for |
|------------------|-----------|
| Does a fixed set of questions still pass after my change | A test set with a tracked score, run before and after |
| Did the agent use the right knowledge, topic, or tool | The Tool use grader plus the activity map |
| Are there many correct phrasings of the answer | Compare meaning, or General quality |
| Does the exact wording matter, as in generated policy text | Text similarity with a pass threshold |
| Does a multi-step conversation reach the right end state | A conversational (multi-turn) test case |
| Are live users happy with the agent | CSAT from the End of Conversation survey |
| Which specific answers are users rejecting | Thumbs-down reactions, filtered, with transcripts |
| What are users really asking in their own words | User questions grouped into themes |
| Did the new version regress against the old one | Version comparison across runs of the same set |
| Automated regression testing across hundreds of cases | The Copilot Studio Kit test automation suite |
| Does the agent produce harmful content | The Content safety method on the Evaluation page of a Standard agent |
| Has the agent been evaluated since its model changed | The Review panel warning, then **Evaluate agent** |
| Does an individual agent node in a workflow give the right output | The **Evaluate** pane on that agent node |
| Can a subject matter expert test without changing the agent | The Agent viewer role |

## Pitfalls to name in class

| Pitfall | Why it bites | What to do instead |
|---------|--------------|--------------------|
| Building the CSV from the Learn page | Learn shows `Question` and `Expected response`; the template uses `question` and `expectedResponse` | Download the template from the **Data source** panel and copy its header row |
| Relying on **Answer quality** alone | It never reads the expected response, so a confident wrong answer passes | Pair it with **Meaning match** on cases that have one right answer |
| Treating an **Answer quality** fail on a refusal as a bug | Its abstention check marks a correct "I can't" as "Not answered" | Grade refusal cases with **Meaning match** or a **Custom** method |
| Expecting **Tool use** to check a route to a connected agent | The picker lists topics and tools only | Read the **Connected agents** and **Child agents** lines in **Details** |
| Grading a card with a text method | The run records only the card title | Test that step in a conversation set or in the specialist's own evaluation |
| A set full of Invalid results | The comparing methods need an expected response or keywords on each case | Fill in the inputs or remove that method |
| Running as an over-privileged profile | The agent reaches content real users cannot | Pick an account whose access matches the audience |
| Changing three things before a re-run | A better score cannot be traced to any one change | One change per run, recorded with the run |
| Reading only the **Pass** and **Fail** filters | A case where the methods disagree is listed under **All** only | Read **All** after every run |
| Blaming the agent for a **Custom** label | The grader can read a label's criteria more narrowly than you meant | Read the label's analysis and sharpen its criteria before you change the agent |
| Following a Standard agent evaluation tutorial in a Microsoft Copilot harness agent | The test methods and test set types differ, so the controls described are not there | Confirm which kind of agent you are in first, then use the matching guidance |
| Treating a Content safety pass as proof of safety | The method helps identify harmful content but doesn't guarantee that an agent is safe | Keep responsible AI reviews and content safety filters in the broader safety strategy |
| Publishing past a Review warning | Warnings don't block publishing | Read the warning and run an evaluation before you publish |
| Chasing a two-point score move | Language-model graders vary run to run | Act on cases that flip from pass to fail; small aggregate moves are noise |
| Only testing what the agent does well | The set only confirms your assumptions | Deliberately add guardrail, refusal, and off-topic cases |

## Hands-On Demo

| Demo | Description | Agent type |
|------|-------------|------------|
| [Find the Wrong Answer Behind a Passing Score](01-evaluation-wrong-answer-standard-demo.md) | Import a routing test set for CS-Business Travel Planner, grade it with Answer quality and Meaning match, read each case's route and activity, sort the two failures into an agent problem and a case problem, fix the agent with one change, and compare the runs. | Standard |

## Hands-On Labs

- [Evaluate the HR Agent with a Test Set](../../../labs/05-maintaining/02-evaluations/lab-01-evaluate-the-hr-agent-standard.md): import ten HR questions, add Meaning match and a Custom scope grader, run a baseline under your own profile, diagnose the failing cases in the activity view, change one thing, and prove it with a second run.
- [Evaluate a Microsoft Copilot Harness Agent with Test Sets](../../../labs/05-maintaining/02-evaluations/lab-02-evaluate-with-test-sets-copilot.md): Ground an agent, install weak instructions on purpose, fill a test set three ways, run a baseline, diagnose every failure into a component bucket, change one thing, and prove the fix with a second run of the identical set.

## Key Topics covered in this module

[About agent evaluation](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-intro)

[Choose evaluation methods](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-overview)

[Create test cases to evaluate your agent](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-create)

[Create a conversational test set](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-multi-turn)

[Edit a test set](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-edit)

[Run evaluations and view results](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-results)

[Review agent activity and session activity maps](https://learn.microsoft.com/microsoft-copilot-studio/authoring-review-activity)

[Review agent readiness and issue status](https://learn.microsoft.com/microsoft-copilot-studio/authoring-agent-status)

[Evaluate an agent (GitHub Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/analytics-agent-evaluation-intro)

[Create a test set for an agent (GitHub Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/analytics-agent-evaluation-create)

[View evaluation results for an agent (GitHub Copilot)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/analytics-agent-evaluation-view)

[Analyze conversational agents and improve effectiveness](https://learn.microsoft.com/microsoft-copilot-studio/analytics-improve-agent-effectiveness)

[Configure tests with the Copilot Studio Kit](https://learn.microsoft.com/microsoft-copilot-studio/guidance/kit-configure-tests)

[Share an agent's evaluations](https://learn.microsoft.com/microsoft-copilot-studio/admin-share-bots#share-an-agents-evaluations)

[Test and evaluate an agent node in a workflow](https://learn.microsoft.com/microsoft-copilot-studio/workflows-experience/agent-node-workflow#test-and-evaluate-an-agent-node)

[Evaluate agents with the Power Platform API](https://learn.microsoft.com/microsoft-copilot-studio/analytics-agent-evaluation-rest-api)

[Analyze user questions by theme](https://learn.microsoft.com/microsoft-copilot-studio/analytics-themes)

[Measure and improve agent performance with KPIs and analytics](https://learn.microsoft.com/microsoft-copilot-studio/guidance/analytics)
