# Read an Agent's Health and Sessions from the Monitor Tab

On Saturday 5 December 2026 the Grey Logistics IT Help Desk answered 54 test chats while it was being built, and two real requests that arrived through its SharePoint trigger. Its **Monitor** summary knows about only two of those conversations, while its **Activity** tab lists them all. In this demo you read the help desk's health, open one conversation's transcript, and see why a Microsoft Copilot harness agent that people tested all day still shows nothing.

What you practice here: reading the Monitor summary of a Standard agent, the tool and trigger use behind it, one conversation's transcript on the Activity tab, and the Monitor tab of an unpublished harness agent, each with a direct link.

Duration: about 10 minutes.

## What you'll see

| Agent | Kind | State on 5 December 2026 |
| --- | --- | --- |
| [CS-Grey Logistics IT Help Desk](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/overview) | Standard, published | 2 production runs, 100% success, 6 seconds average, 0 credits; 54 transcripts in Dataverse |
| [Meeting Prep Buddy](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/a795130e-5661-480a-ad79-759aa4ccaebd/overview) | Microsoft Copilot harness, draft | 0 sessions, 0 credits on Monitor; 2 transcripts in Dataverse |

The figures on the day of the class are higher; read them live.

## Prerequisites

- Maker access to both agents in the environment, and the **Bot Transcript Viewer** security role to open transcripts.
- Sign in to Copilot Studio before you start, so the links open directly.

## Exercise 1: Read the help desk's health

The summary answers whether the agent is used and whether its runs succeed. A Standard agent counts published channels only.

1. Open the help desk's [Monitor summary](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/analytics/summary) and keep the period on **Last 7 days**.
2. Select **See billing**.

Expected: 2 runs, 100% success, about 6 seconds average and 0 credits. The billing view shows the trend and cost distribution of those runs. None of the 54 test chats appears, because the test pane is not a published channel.

## Exercise 2: See what did the work

The same page shows which trigger started the runs and which tools they called, and which connected agents were never reached in production.

1. On the summary, scroll to **Use** and to the **Agents** panel.

Expected: the trigger **When an item is created: New help desk request** started the runs, and the tool **Update help desk request** ran twice with 100% success. Account Access, Grey Logistics Device Specialist and Grey Logistics Software Licensing show 0 calls, because they were called only from the test pane.

## Exercise 3: Read one conversation

A signal on the summary raises a question that only one conversation's evidence answers. The **Sessions** page of a Standard agent counts published-channel sessions only and shows none here; the **Activity** tab lists every conversation, test chats included.

1. Open the help desk's [Activity](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/bots/481983ea-f2cd-f111-a05a-7c1e528616d5/activity).
2. Open a row with the status **Completed** and read its transcript.

Expected: the list mixes the production runs with the test chats, each with a status such as Completed, Working or Submitted. The transcript shows the conversation with its tool calls.

## Exercise 4: See why a tested harness agent shows nothing

A Microsoft Copilot harness agent has its own Monitor tab, which starts counting at the first publish.

1. Open Meeting Prep Buddy's [Monitor](https://copilotstudio.microsoft.com/environments/Default-d92b247e-90e0-4469-a129-6a32866c0d0a/agents/a795130e-5661-480a-ad79-759aa4ccaebd/analytics).

Expected: 0 sessions and 0 credits, with the banner "Monitor data starts after you publish. Building with natural language, testing in Preview, and running evaluations may use credits." The two Preview chats of this week cost credits but are not on this page.

## Where each figure lives

| Question | Page |
| --- | --- |
| Is a published agent used and do its runs succeed | Monitor summary |
| What a published agent's runs cost | Monitor summary > See billing |
| Which trigger, tools and connected agents did the work | Monitor summary > Use and Agents |
| What happened in one conversation | Activity > a row > transcript |
| What test-pane and Preview chats did | Activity tab and Dataverse transcripts; not on the Monitor summary |
| Credits across all agents | [Power Platform admin center](https://admin.powerplatform.microsoft.com/billing/licenses/copilotStudio/overview), refreshed about once a day |

## Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| Monitor shows 0 although the agent was tested | Test-pane and Preview chats are not counted | Publish the agent and use a channel, or show the transcripts |
| A recent conversation is missing from the figures | Session data refreshes every 15 minutes and is kept for 28 days | Wait for the next refresh, or show an older conversation |
| Transcripts don't open | The account lacks the **Bot Transcript Viewer** role | Ask the environment admin to assign it |
