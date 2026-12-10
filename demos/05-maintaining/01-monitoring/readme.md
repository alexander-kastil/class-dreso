# Monitoring: Monitor Tab, Transcripts & Application Insights

A published agent keeps changing after you stop editing it: users ask questions nobody tested, a connector times out, and a knowledge source drifts. Monitoring is how you see that happen in production and decide what to fix next. This topic reads the production signals of a Copilot Studio agent, follows one bad session down to its cause, turns recurring patterns into evaluation cases, and adds Application Insights when the built-in views are not enough.

Both kinds of agent have a **Monitor** tab, but they show different things. Standard agents (Learn: standard harness) keep the analytics model with billing, savings, effectiveness and sentiment views; Microsoft Copilot harness agents show sessions, reactions, credits and the use of triggers and tools.

## Two harnesses, two Monitor tabs

| | Standard agent | Microsoft Copilot harness agent |
| --- | --- | --- |
| Where | **Monitor** page of the agent | **Monitor** tab next to **Build**, **Preview** and **Evaluate** |
| Views | Summary, Overview, Billing, Savings, Effectiveness, Reactions, Sentiment, Use, Tool use, Knowledge source use | Overview (sessions, daily users, average duration, success rate, credits used), Reactions, Sessions, Trigger use, Tool use |
| Retention | Monitor data 360 days, session details and transcripts 28 days | Date filter up to 360 days, session details 28 days |
| What is counted | Published channels only; test-pane activity is excluded | Production sessions; the credit breakdown separates production, Preview and evaluations |
| Session evidence | **See sessions**: transcript with the outcome and **Outcome reasoning** (preview) | **Session transcript** with the outcome; the activity trace sits under **View activity history** |
| Latency | Times shown in UTC | A session appears up to one hour after it ends |

The harness **Monitor** tab opens before the first publish and stays empty until real sessions arrive. Learn calls the credit figures estimated, so treat them as a trend for one agent and reconcile billing in the Power Platform admin center.

## Reading production health

Start at the top and work down. The Overview answers whether the agent is used and whether its runs succeed: a rising fail rate or a jump in average duration points at a tool, a connector or a model that got slower. Reactions show what users thought of the answers they got, and the credits card shows what the agent costs to run.

A signal on the Overview raises a question that only session evidence answers. A drop in success rate can mean a broken connection, a knowledge source that went offline or a new type of question the instructions never covered. The next step is always the evidence of a single session.

## Diagnosing from session evidence

The Sessions list leads to the transcript of one conversation with its outcome. For a harness agent, **View activity history** opens the trace of each run: every reasoning step and tool call with its duration and credits. A Standard agent's transcript adds **Outcome reasoning** (preview), the product's own explanation of why a session ended the way it did. Reading a transcript needs the **Bot Transcript Viewer** security role and the transcript setting of the environment turned on; without them the list shows sessions but no conversation text.

Sort what you find into two kinds of problem. A runtime failure is the platform or an integration letting the agent down: an authentication error, a timeout, a tool that returned nothing. A quality defect is the agent answering badly with everything working: the wrong tool chosen, an answer grounded in the wrong source, or a refusal where an answer was expected. Runtime failures go to whoever owns the connection or the service; quality defects go back into the agent's instructions, tools or knowledge.

## Answers filtered by responsible AI

A third kind of failure looks like a runtime error and is a policy at work. Copilot Studio checks every generative request twice, when the user's message arrives and again before the agent responds, for harmful content, jailbreak and prompt injection attempts and copyrighted material. A hit stops the response, and each harness reports it differently.

| | Standard agent | Microsoft Copilot harness agent |
| --- | --- | --- |
| What the user sees | "The content was filtered due to Responsible AI restrictions." with error code `ContentFiltered`; a generative answers node can also return nothing, with no hint of moderation | Error code `CONTENT_FILTERED`: a content safety policy blocked the request or the response; the agent never says which category triggered it |
| Where to find the message | The downloaded session transcript, or Application Insights when the agent sends telemetry there | The activity trace of the session; an admin investigates further with its conversation ID |
| What to change | The moderation level of the agent or of the one generative answers node that needs it | The instructions on the **Build** tab, or the agent's single moderation level |

```kusto
customEvents
| where timestamp > ago(7d)
| where customDimensions contains "ContentFiltered"
```

Read the message that triggered the filter before you change anything. If it was harmful, the filter did its job and the fix is guidance for users; if it was a legitimate request, lower the level at the narrowest scope that needs it, and remember that on a Copilot harness agent the narrowest scope is the whole agent. Moderation levels, their scopes and the rest of an agent's guardrails are taught in Design Responsible Agents: Principles, Moderation & Disclosure. See [Resolve responsible AI content filter errors](https://learn.microsoft.com/troubleshoot/power-platform/copilot-studio/generative-answers/agent-response-filtered-by-responsible-ai) and [Error codes of Microsoft Copilot harness agents](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/troubleshooting-error-codes).

## From patterns to evaluation cases

One bad session is an anecdote; the same question failing ten times is a pattern. Download the sessions of a period, group them by the question users asked and the way the agent failed, and keep the groups that repeat. Each group becomes a test case with the response you expected, so the next change to the agent is graded against the questions real users ask.

That closes the loop with [Agent Evaluation: Test Sets & Test Methods](../02-evaluations/readme.md): monitoring finds the cases, evaluation proves the fix before you publish it again.

## Application Insights

The Monitor tab answers questions about one agent, for a limited time. Connecting Application Insights adds what the built-in views cannot do:

- **Longer history.** The Monitor tab keeps session details and transcripts for only 28 days. Application Insights keeps them for as long as you set its retention to.
- **Your own queries and alerts.** You query the telemetry with KQL and get an alert when errors or blocked answers spike, for example with the `ContentFiltered` query in [Answers filtered by responsible AI](#answers-filtered-by-responsible-ai).
- **Finding blocked answers.** For a Standard agent, Application Insights is one of the two places that show which message triggered the content filter; the other is the session transcript, which you have to download.
- **Custom events.** Your topics can log telemetry events of their own, which land in the `customEvents` table next to the built-in events.
- **Several agents in one place.** The Monitor tab shows one agent at a time; a single Application Insights resource collects the telemetry of many agents.

Copilot Studio offers two routes to connect it.

| | Agent-level telemetry | Environment-level telemetry (preview) |
| --- | --- | --- |
| Configured in | The agent: **Settings**, **Advanced**, Application Insights connection string | Power Platform admin center: **Manage**, **Data export**, **App Insights**, **New data export**, package **Copilot Studio (preview)** |
| Covers | Standard agents only | Every agent in the environment, Standard and harness |
| Prerequisites | An Application Insights resource | A managed environment in the public cloud, authenticated single-tenant agents, Local authentication enabled on the Application Insights resource, a Power Platform or Dynamics 365 admin who is also environment admin |
| Delivery | Near real time | Up to 24 hours for the first data |

Environment-level telemetry writes OpenTelemetry spans into the `dependencies` table. The span names `InvokeAgent`, `ExecuteTool` and `OutputMessages` mark one agent run, one tool call and the reply, and the `gen_ai.*` keys in `customDimensions` carry the agent, tool and model details. The **Agents (preview)** blades of Application Insights group the same data into Agent Runs, Tools and Models.

```kusto
dependencies
| where timestamp > ago(7d)
| where name has_any ("InvokeAgent", "ExecuteTool")
| summarize runs = count(), failed = countif(success == false), p95 = percentile(duration, 95) by name
```

The admin center shows a banner that data export is deprecated, and the Microsoft 365 admin center offers a second route under **Agents**, **Settings**, **Agent activity sync**, which sends agent traces to your own Application Insights resource. The Learn page for environment-level telemetry lists harness agents as covered and, in a note on the same page, says only standard-harness logs are available. Check which agents appear in your Application Insights resource before you build alerts on harness data.

## Telling the value story

Monitoring data also answers the question every sponsor asks: is the agent worth what it costs? Pick a baseline before the agent went live, such as time per request or tickets handled by people, and compare it with sessions, success rate and credits after launch. A small scorecard with three or four of those numbers, reviewed every month, carries more weight than a dashboard nobody opens.

## Links & Resources

- [Analytics overview (standard harness)](https://learn.microsoft.com/microsoft-copilot-studio/analytics-overview)
- [Monitor an agent (Microsoft Copilot harness)](https://learn.microsoft.com/microsoft-copilot-studio/agents-experience/analytics-overview)
- [Review agent activity and session activity maps](https://learn.microsoft.com/microsoft-copilot-studio/authoring-review-activity)
- [Environment-level agent telemetry in Application Insights](https://learn.microsoft.com/microsoft-copilot-studio/advanced-environment-level-agent-telemetry)
- [Capture telemetry with Application Insights](https://learn.microsoft.com/microsoft-copilot-studio/advanced-bot-framework-composer-capture-telemetry)
- [Training: Monitor and improve agents in Microsoft Copilot Studio (Microsoft Copilot)](https://learn.microsoft.com/training/modules/monitor-agents-github-copilot/)
