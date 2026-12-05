# Manage and Secure your AI Agents at Enterprise Scale with Agent 365

Session: https://ignite.microsoft.com/en-US/sessions/1787856605482001EkbC-1791588233878001Cuo7
Video: https://medius.microsoft.com/Embed/video-nc/4526348e-5ea3-4183-a9a7-9d0f54c7c103
Transcript: https://medius.microsoft.com/video/asset/Transcript/4526348e-5ea3-4183-a9a7-9d0f54c7c103

Microsoft IgniteNovember 17-20, 2026Session: BRK214Speakers: Caroline Stanford, David Meyer, Nirav Shah, Ray Smith

Nirav Shah: All right.

We're on. Awesome. Well, good afternoon, everyone, and thank you for spending a part of your Ignite with us.

I think I'm supposed to insert some sort of obligatory rain or water joke right here, so just take the favorite one you had today and insert it here. I'm Nirav Shah, Corporate Vice President for Agent 365, and I'm going to be joined up here by Caroline Stanford and Ray Smith. We're going to walk you through some of the latest and greatest innovations that we've had inside of Agent 365 building on a lot of what you saw at the keynote yesterday as well as the innovation session that you just probably joined us from Charles and Hayete a little earlier here today.

Let's go ahead and get started. It was just one year ago here at Ignite where we announced Agent 365 as part of the Microsoft Frontier Program. I know it feels like it's been a lot longer than that, but it's really just been a year, and the idea back then was pretty simple, right? If agents and people were going to work alongside one another, then you're going to need a place to go manage and really see what those agents are up to.

The response after that announcement was incredible. Thousands of you joined the Frontier Program and really started getting a better sense of what Agent 365 could do for all of you. We quickly iterated on a lot of the feedback that we were getting from all of you that were in the Frontier Program

and just a few months later in May Agent 365 became generally available giving you all a control plane to manage your agents directly inside the tools that you're already using to manage work.

Since GA, we haven't slowed down one bit. There's been a continuous set of innovations that's been expanding the breadth and depth of what Agent 365 could provide all of you supporting all of you on that Frontier journey that you've all been on the path of. Along the way, Gartner named Microsoft the leader in its first-ever Magic Quadrant for AI Agent Management Platforms.

I know it's a mouthful, but we're super-excited about it. We love the recognition (applause), and it really just proved that there was a need in the market that Agent 365 could support. Ultimately, at the same time, we knew that our success really depends on your success utilizing the product.

I think the results there speak for themselves. Tens of thousands of customers are using Agent 365 today to manage over 50 million agents. That last number, that's the one I keep coming back to because that proves that this isn't just a pilot; it's not just tire-kicking. This is true enterprise scale in action with customers using Agent 365. That brings us to today, one year later, the industry, let's be honest, hasn't stood still for a single week of that. One of the biggest learnings that we've had through the year is that all of you need more from us. You need Agent 365 to go beyond agents to your whole AI enterprise estate.

Why is this? Well, it's because of the complexity and breadth of what agents are doing just continues to grow. IDC expects that there's going to be over a billion agents by 2029, taking over 200 billion actions every single day, and that's not just prompts and answers.

Those are actions that are going to run critical business processes, and let's be honest, no one's reviewing that by hand, not even the most enthusiastic of your admins, and I do love those enthusiastic admins. But the crux of this, what is really the change that we're seeing, is in the AI operating model. For the last few years, we've all been using AI, right? But it's always been really one person, one prompt, one answer at a time.

Now we're shifting that. We're starting to move to a world where we're managing AI. An agent starts planning the work.

It calls your tools. It hands off to other agents. It takes actions for you, and when AI is acting instead of just answering, someone, ultimately, has to be accountable for what those agents are doing. That accountability actually spans multiple, different roles across your organization: IT, security, business leaders, developers, because they're all involved in managing AI. It's ultimately a team sport, but they're all struggling with the same types of questions. They're all asking, "What agents exist across my organization?

What's being used and who's using them? What are all these agents ultimately doing?" Perhaps more importantly, "What should these agents really be allowed to go do? What are they putting at risk inside of my organization? What should I be doing to go manage and mitigate those risks to keep my organization safe and compliant at all times?" More recently, the conversations have actually shifted.

"What is all of this costing me, and what is it actually returning back to my business? Is it worth the investment in dollars that I'm putting into it?" Those discussions, they've helped us shape where Agent 365 needed to go next. A year ago, we established that agents, they need to be treated like an enterprise resource and have that same rigor, so they need an identity.

They need access control. They need a lifecycle that can be managed end-to-end, but to answer those questions, we need to acknowledge that agents aren't operating in isolation. Their plugins, the models, the data and tools that they use, have to be managed too. Every team across the organization that plays a role in managing your agents, they need to be operating from the same picture.

IT, security, and business leaders, they can't be operating from their independent spreadsheets and assume that they're going to be able to connect the dots on what's actually happening across the organization. That's why Agent 365 has to operate across that entire AI stack. That changes what Agent 365 is.

Last year, we announced it with three pillars, and they were mostly oriented around what IT needed, but if we're really going to support the entire organization to address all of those needs, that's not enough. That's why Agent 365 is shifting to become the observability platform for AI. Now there's a fourth pillar, business value, to support the newest member of that team, the business leader. To make this leap, I'm sorry to say, I have to make a small confession to all of you: A year ago, we gave you a control plane. That's what Agent 365 was, right, a control plane for all your agents. Over the year, control planes have emerged across the industry as a popular construct for what it means to manage AI. But we learned something important. Most of these control planes, they're great at one thing. That's helping everyone say no. They help you block it tap it stifle the innovation that's happening across your organization

constraining the value that you can get but at a time when technology is moving so fast and the opportunity is so vast for all of you what everyone's really working towards is

how do I get to a yes? That's the catch, right? You can't manage what you can't see.

You can't say yes to what you can't see. Observability is what allows the entire organization to get to a yes. Observability, it's not just about seeing things.

It's about reasoning, understanding, and acting based on what you're seeing too. That's what we're going to talk about for the next 40 minutes or so, how observability in Agent 365 is powering all those pillars and helping you get the most value from your AI. Let's dive into management and see how Agent 365 is evolving on that front first. If we look at control planes, they typically only see where you register, right? Don't get me wrong, that can be useful, but it's only the agents someone remembers to tell you about, which is, ultimately, what leads to all those nos that we were talking about earlier.

What you need is to see everything that you run. Observability gives you a view of every platform and every tool across every device and every user. It even sees the agents that no one registered, like the ones that just showed up on someone's PC over the weekend when they were experimenting with some new capabilities.

That's the bar that all of you need to make an informed yes or no decision. How do you see every one of them? Well, first, you have to inventory everything, regardless of the platform or infrastructure that they run on, Microsoft or not, cloud or local. Then you have to see how each one operates and the people that they work with, the data and tools and models that they touch. Finally, you need to assign accountability and know what issues need your focus.

How do we make that real? Well, first, we have to get all the agents, regardless of where they were built or where they run. That's why we're introducing two new capabilities: Connected Platforms and Local Agent Discovery inside of Agent 365. Connected Platforms is a whole new capability inside of Agent 365 that gets your agents from those other platforms into the same registry as the ones that you built with Microsoft. Local Agent Discovery makes sure that those agents running on someone's laptop or PCs are visible there too. Second is giving you a registry of your tools and your models, so every MCP server and model maps back to the agents that are ultimately using it. Finally, Shadow AI, to give you a view into the agents that were discovered, that weren't being managed by your policies or rules, so that you have that full inventory. Let's spend a moment talking a little bit more about Connected Platforms. You told us you needed an easier way to bring Agent 365 to the AI running on other platforms.

That's what Connected Platforms gives you. It connects agents running on non-Microsoft platforms with Agent 365. Every agent we find gets a record in the registry and its own agent ID. So it's governed and audited just like any other agent being managed by Agent 365.

Connecting, it's not just adding rows to a registry. Those Connected Agents get wired into all of what Agent 365 can provide that those other underlying platforms support. The ecosystem there continues to grow -- 11 partner platforms connected today, from Amazon Bedrock to ServiceNow, Databricks, OpenAI, and many more. Rather than me just continuing to do a feature tour, let's actually watch how one company is putting Agent 365 to the test. Let's meet Caldova, a fast-growing retailer that I know everyone loves. They said yes to AI early on. Its agents, they run on Microsoft, Databricks, Salesforce and more, and its CEO, just set the bar. Next year, agents are going to work inside of every single team. Can we do it? Answering that is going to take three colleagues. Caroline from our IT and Security team, Ray in Business and Finance, and yours truly. For the next few minutes, I'm taking on a new role. I run data and AI at Caldova.

Honestly, I think it might be a nice little break for me, so I'm excited. My team's agents, they do real work inside of Databricks, but they don't show up next to everything else inside of Agent 365. So how do I bring them in? Let's go ahead and see how we're going to do that.

I'm going to have Ray come up briefly and unlock the machine for me, because that is one thing Agent 365 cannot do for us.

[ Laughter ]

Those Business and Finance folks, always giving you trouble.

Ray Smith: Security is top notch.

Nirav Shah: Yes, you can see we had our security run in. Here I am inside of Agent 365, inside of the Admin portal. The Overview page, as you can see, has gotten a little bit of a remake, some cosmetic surgery here, and a lot of that is because we've expanded what Agent 365 can cover. You still have your agent registry, but now you also have a view of the models and tools that are available within this organization as well. Let's go ahead and dive into the agent registry and see a little bit more of what that looks like. For folks that have worked with Agent 365 before, you know and are familiar with this registry. I open up one of the agents. You can see lots of details around it, and one of the key things here is this Entra Agent ID. That is key to how a lot of the security, governance, and lifecycle management capabilities that we have inside of Agent 365 ultimately are supported. You can see, obviously, anything built on the Microsoft platform has that, but you can also see here, inside of the registry, we have agents from a number of other providers as well: Amazon Bedrock, Snowflake, ServiceNow, et cetera.

You can see. I can also filter out and go to the local agents. These are those agents that I was talking about with local agent discovery, right? Agents running on people's PCs and laptops.

I can drill into one of these and go ahead and drill in and see what's going on with them. If I open up GitHub Copilot, the app here, I can see all the machines that have run this. I can drill into a specific machine, see the data and tools that it utilized, again, giving you complete visibility and control over what those agents are. I run data and AI inside of Caldova. So I really want to go ahead and get my Databricks agents into the platform. That's where Connected Platforms really comes in. Here I've gone into the Connected Platforms experience, and I'm going to go ahead and add a new connection. That brings up a wizard that's going to help me connect to those other providers that have parts of my AI ecosystem running in them.

You can see here I can connect to a platform, a tool catalog, or a gateway. Again, because we have comprehensive coverage of all of those AI assets that run across the organization, I can connect to any of them. I'm going to go ahead here and connect to the platform because I really want to bring in all of my Databricks assets. Here I am in all of those partner providers that we have inside of Connected Platforms. I'm going to select Databricks, and what you're going to see here is a view of all of the capabilities against those connected platforms that are going to be supported. Again, because we support and build on top of whatever the underlying platforms support, I have a direct view into what all the things are that I'm going to be able to do with Agent 365 on top of the agents that get pulled in from Databricks. I'll continue to walk through the wizard here.

I can sign in with my credentials, and I can go ahead and pick the workspaces I want to connect to. I'll go ahead and just click through that and go ahead and connect and what that's done is created a job that's going to continuously go and monitor the Databricks connection

look for new assets that exist there and bring them into Agent 365 so that it can be managed. I'm going to go ahead and look at the connection.

In the time I was talking, it's already done the work. I can go ahead and drill into the agents that were brought in from Databricks and start taking a look and start managing those inside of Agent 365. If I go ahead and open up one of these agents, here I'm picking the Supplier agent, you'll see that this agent now has an Entra Agent ID as well. It's been assigned dynamically as part of the connection into Agent 365 so that, again, you can start building and utilizing a lot of the breadth of capabilities that Agent 365 has.

I didn't have to go do any work inside of Databricks to go make that connection happen and so that's really the power of what Connected Platforms gives you the simple easy way to bring in agents and assets from other AI providers that you're utilizing across your organization and make them part of Agent 365. Talk to us a little bit more about why this is so important, I'd love to welcome up David Meyer who's going to talk to us a little bit about what motivated Databricks to do this work with Agent 365 and why it's so valuable for us.

[ Music ]

David Meyer: It'll be posted to YouTube, don't worry.

[ Applause ]

Nirav Shah: We were dancing.

David Meyer: I know; I saw.

Nirav Shah: There was a whole different show going on backstage. It was pretty impressive. I had no idea you had moves like that. Not only are you great partners, but a fantastic dancer as well. Well, thank you, David, for joining us and thank you for all the partnership.

David Meyer: I'm so pumped. I mean, we've done so much exciting work over the last year. It's great that we get a chance to share it.

Nirav Shah: Why don't you tell everyone here a little bit about why did it matter to Databricks' customers to have this integration into Agent 365 and have your agents show up there?

David Meyer: Azure Databricks, we've been at it since 2018 as a first-party Microsoft service. The world's largest Azure customers run their data management on Databricks, but also a lot of their AI. Customers like AT&amp;T and Walgreens are building all their AI on Azure Databricks. It works as a first-party system, so all the genie stuff in Databricks just shows up in Copilot.

Charles talked about that earlier. All the AI you build is fully accessible to Foundry, but you need to manage it. All of the agents that are being built here have the same needs for this control plane that we've talked about so far in the session.

Now with this registry sync at the account level sometimes Databricks accounts have hundreds of workspaces

but at the account level any AI MCPs tools agents genies that are organized in Unity Catalog are synced into Agent 365 -- not just their listing but with the observability

all the OTel managed in Databricks -- and with an on-off switch. If you ever can correlate that with broader threats, you know what to do.

Nirav Shah: Great. Once a customer connects Databricks into Agent 365, what really changes for the teams that are running this?

David Meyer: If you think about it, you're unleashing all kinds of business people to create AI, but mostly developers.

In Databricks, you might be in Claude Code, Codex, GitHub Copilot, hopefully, building all of your AI. All of that can run through Unity Gateway and build agents inside of Databricks, and the developer just wants to build, build, build. They're using the toolset that they've chosen that they're building in.

Now, there's these yes-no people. You want to turn no to yes, as you talked about, and the beautiful part is they see everything that's happening, so no one has to wire someone, phone call someone, and ask for approval to deploy their agents. They can just go with the constraints that have been set up in Unity Catalog, and then the admins can look out for any concerning signs in the telemetry and the cost correlation of the telemetry with the broader system. If there's any issue, they can just let the developer know. They know who the owner of the agent is.

It shows up in Agent 365, and everybody can just do their work and have the systems help them communicate.

Nirav Shah: That's great. Really quick, where does this all pay off, ultimately?

David Meyer: Let's just take a scenario. I'm building a pro-code agent in Databricks. I'm using my favorite new model. I upgrade the agent. Say it's running a support system within Databricks for my company, and I think it's great. I deploy it. I walk away. I'm getting my boba tea, but the new model might have terser responses or something like that and might hurt the NPS score of the broader system, which Agent 365 might see via another mechanism, and all they have to do is let me know, pause it; I can investigate, see where the issue occurred, move back to the previous model, and go. Everybody stays in their lane but moves fast.

Nirav Shah: Perfect. Well, thank you again so much, David, for all the amazing partnership.

David Meyer: Yeah, and turn it on. Turn it on today, all right?

[ Applause ]

Nirav Shah: Going back to my original question, as Caldova's Data and AI Lead, my team builds agents inside of Databricks. Can I bring them into Agent 365? Yes. Every agent, Microsoft or not, cloud or local, in one registry, each with its own agent ID. But seeing everything, that's not the end of it. At Caldova's scale, that's tens of thousands of agents. For now, my governance colleague needs to go figure out how to get comfortable with all of this. That's going to be all done inside of Agent 365. Please welcome up Caroline.

[ Applause ]

Caroline Stanford: Thank you. Just saying, thanks. Make sure that puppy doesn't log out on me again. Thanks, Nirav, and thank you all for being here at the end of the day.

My name is Caroline Stanford. I lead Agent 365 Product Marketing. Nirav said, yes, I have a very high bar for what agents get to run loose in my organization.

When you think about the first step that we just went through knowing what you have being able to see everything across your estate

end to end what comes next really importantly is controlling how they behave.

Once they're in, once you can see them, what can they do? Are you comfortable with how they're behaving? Can you truly govern at scale? Now governance is a very big word, and I'm sure some of you use it differently for different things, so I'm going to define what I mean when I talk about governance in the context of Agent 365. For us, it's really three big things, and they have to be true for every agent.

A piecemeal approach is really just going to get me in trouble, frankly. The first thing is that you know it. Every agent has to have an identity and an accountable owner. The second, that you are proactively shaping it. You have policies and permissions and controls in place that govern how the agent behaves. Then the third piece is that you can watch it at runtime. Full observability about how the agent is actually behaving, activity signal, risk signal, so it's not a set it and forget it with agents, right? They're going to morph over time, and you need to have continued observability across their behavior. What does this look like in Agent 365?

How does governance really come to life? It starts with an approval gate. Someone is saying yes before an agent even reaches these users who might potentially be deploying it. The second big piece is scoped access. You as an admin or the dev, you are determining what that agent has access to in order to do its job, and not a whole bunch of extra stuff that it does not need to have access to. Tools management, so the MCP servers and the plugins and the connectors all the things that an agent uses to do its job, you're governing those too, and then, importantly, policy templates. No one wants to be in the business of making a decision one by one each time you look at an agent about what Entra protections or Purview policies or SharePoint policies you're going to deploy. You need to have a robust way to do that at scale. Think about one of those Databricks agents that Nirav just brought in. It's got lots of stuff to look at, right? It's got an agent ID; it's got an owner; there are a bunch of permissions, all the things that you've done to set up and really understand that agent.

Looking at them one by one, yeah, you can do that, right? One at a time, that's sort of a reasonable thing to do if you had one agent, but none of you have one agent. None of you even have one agent platform. I talk to customers about their agent deployment all the time. You are all running complex heterogeneous environments.

They're the things that you're building, the things that other people are building for you. Even if you're just bringing in agents from SaaS, you have an environment that spans lots of different types of agents. Many of our customers, their agent counts are in the thousands or even tens of thousands. You've heard us say earlier that we now have more than 50 million agents in our collective Agent 365 ecosystem. So even if you really wanted to manage them one by one for whatever reason, the laws of physics are going to kick in at a certain point. That's just not going to work for your workflow or your processes. Nirav was showing you how we help you see anything, every agent, every tool, all in one place.

I call that P0, right? Step one, the most important foundation. Within that list, and you saw Charles talk about this a bit if you were at the innovation session, how do you figure out which ones need your incredibly precious time and attention? You have to make a lot of choices about where you spend your time. Nobody has endless amounts of excess ability to go and search through lists and look for things that matter. How do you find the agents that have just been sitting there for a while with no one using them, or the agents that are being used but no longer have an owner?

That's a fun one. Or the agents that maybe started out in a place you're really comfortable with but now have a pretty high risk? The signals that will help you figure that out are coming from lots of different places, from Defender, from Entra, from Purview, from the 3P tools that are running the agents themselves.

How do you put it all together into one picture? We think that your goal here should really be three big things. The first is that you have one queue. Not seven queues across all of the different places where you're managing agents. One queue that brings the agents that need your attention to you, as opposed to you having to go hunt for them. You also need one risk level.

This is something that I know a lot of you may struggle with. Depending on the thing you're looking at, it has a totally different idea about how risky the agent is. If I happen to have been in this portal, this agent looks great.

Over here, red flag, huge alert. In order to operate at scale effectively, you need to have one aggregate view that combines all of these different important identity and security and compliance signals into one place. Then finally, we think you should increasingly demand of your vendors automation.

I just was telling you the story of not being able to go one by one. You should expect your vendors to support you with tools that let you put things into a rule set put things into a policy that can run for you so you can continue to apply your time and attention and judgment to the ones that really need it.

Traditional control planes, they give you a lot of levers and things that you can switch and things that you can turn on and turn off. We're really focused on helping you see what matters and take steps to be able to manage it at scale. I want to introduce you to what I think will be your new best friend in Agent 365. I will not out them, but there were a couple people I saw in the audience earlier who are not just the product leaders building this feature, but members of the Microsoft IT team. This feature was collaboratively built with our own in-house IT Customer Zero for Agent 365. They told us, they're like, look, all these signals are great. I love all the information, but I'm having to do a lot of tooling on my side to figure out where to go, where to focus. I'm switching back and forth between different parts of your product.

Make this better for me. Action Center is all about making it easier for you to spot what needs your attention and then take action on it, whether that's immediately resolving a situation, setting up an automation. Importantly, it leverages a concept you may have heard us talk about a couple times over the last few days, which is this idea of a dynamic agent risk. Going back to my story earlier about how risky your agent is, the whole idea of dynamic agent risk is that it's combining the runtime signals across identity, access, endpoints, and network.

It's composing that with exposure and blast radius to give you one composite signal that helps you understand, at an aggregate level and a dynamic level, where does the risk for that agent sit? This is not a static thing. It's not, "I've decided it's risk, and I shall never look at it ever again." As the meme might suggest, the whole idea is that this updates dynamically based on the agent's behavior. What is it doing? What are you asking it to do? Did it just get a model update or a new set of instructions?

Has it become a target? The dynamic risk is going to be a really important prioritization vector for you, and it's plumbed throughout Agent 365 so you're always focused on the things that need your most attention. Then finally, Action Center, and you'll see me go into this in a second, is really focused on helping you find those automations that are going to help you run at scale.

Like I said earlier, what are the things you can set and forget? The things that you feel comfortable with the system taking off your plate so you can spend time on the ones that really need your attention. We're designed to govern across the entirety of your AI estate which really means tooling for every agent and I want to talk about this because that includes all of those headless agents the powerful the increasingly autonomous agents that you may be bringing into your environment.

We get this question all the time. Copilot Cowork, does it show up? Yes. Run it like an agent, govern it like an agent. It appears in Agent 365 with all the management and governance controls that you would expect in order to control its behavior. It also needs to support every tenant. You might have heard Charles mention this, a hotly requested feature for many of you. If you're running an environment that leverages multiple tenants or if you are a partner supporting customers you need the ability not to go one by one and do all of these things that I've just described from you.

That is very quickly an unreasonable idea. So multi-tenant management, this is a huge gain again both for customers with complex tenant arrangements, or for our partners, to be able to see, deploy, do tooling across all the tenants that they support. Then finally I want to talk about export agent activity because we know many of you will use additional tools to be able to run analytics.

You want to plug into the systems that you use already to better monitor your systems. With export activity, you can now take all of this richness from Agent 365 into a CSV, into an Excel file. You can also use Microsoft Graph APIs into the tools that you already use or continuously sync your agent traces through Azure Monitor and Application Insights. Nirav got to play the AI lead building and deploying agents. It is my turn to be a slightly terrifying bobblehead.

My hair, unfortunately, does not look like that today because of the previously discussed rain situation. If you know, you know, but I am the IT and Security Admin for Caldova. I think that this seeing all the agents thing, that's a nice start, but what I really care about is whether I can be comfortable with them at runtime and throughout their life cycle. Let's go back into Agent 365, which is still unlocked, fabulously. Let's see what it's got for me.

Okay, so I'm going to get out of this and go back to the new best friend. I mentioned Agent Center, and as I talked about earlier, we really designed this in close collaboration with our own IT team. It was based on the feedback of an organization that's running hundreds of thousands of agents every day, an IT team that gets more than five requests a day. As you can see here, right at the top, it's giving me some key signals about how I can think about improving my agent governance overall.

What kind of actions can I take? What are the key things for me to focus on? These recommended actions, I'm going to come back to these, but I want to take you through a tour of some of the key categories. I'm an IT and security admin.

What are the big buckets of stuff I'm interested in? Well, lifecycle. This idea of agents without recent activity I find troublesome. Are they without recent activity because they're a once-a-month kind of agent? Is it without recent activity because that is now an agent that's just sitting there taking up space that no one actually uses anymore?

This is one I'm going to mark for my future investigation. Agents without owners, this feels like what I would describe as low-hanging governance fruit. These are agents that sit within your organization still active, still being used, but for whatever reason, no longer have an owner in that system.

Maybe someone's moved on. In many cases, when we look at data, it could be something like Test 1, 2, 3, 5, 6, 7, for someone who's no longer with the company, and I am not okay with this idea in general. The cool thing about this is I can now see which agents fall within this list. It's surfacing for me all of the agents that meet these parameters, and it's also suggesting some automation to help fix it. If I click "Add Automation," and I'm going to title this, "No owner, no good," and pick what I want it to do.

You see the basic criteria, but this is a criteria engine. I could add other conditions for this rule set that are going to work for me and my organization, and here I'm getting a preview of all of the agents that this new automation is going to apply to. Before I click yes and say go for it, Agent 365, I can go ahead and look and see what the impact is going to be and have a good sense of what's going on. What do I want to do with all these ownerless agents? I'm going to take a step that might be very familiar for you from a content perspective. I'm going to assign them all to the manager.

Somebody leaves. What do you do? Reassign to the previous owner's manager. I like that idea, and here I have the option of whether I want this automation to occur manually. This one, no. I'm very confident with this type of action being a regular automated cycle.

I can pick when I want it to happen. I can review my policy. Again, here, it's always showing me what's about to take place. Before I click "Yes" to this type of guardrail, I have a chance to review what the impact is going to be on my organization's ecosystem and add automation. Now that's 162 ownerless agents that I, as the admin, no longer have to worry about because Agent 365 is taking care of them for me. So back in Action Center, where might I go next? I talked about those inactive agents.

That's a larger population. I want to spend some time there understanding more about who these agents really are what they were accomplishing and all of the rich detail here is going to help me make good decisions about the automation that I then enable. Another thing that caught my eye earlier when I was in here is this cost section. We're going to come back to this because I want my colleague, Ray, to talk about it. Action Center is surfacing, again, not just lifecycle and risk-based information for me to pay attention to but also cost. As an IT and Security Admin, I care not just about how the system is functioning, but what am I spending on it, and am I getting the right value back to the organization? In order to get agents under management, I need to be comfortable with the guardrails that I have in place, the tooling that the system is giving me to really run at scale.

My question is, can I trust it? Can I feel good that I have the right types of capabilities in order to say yes to more and more agents? Based on what I'm seeing, Agent 365, my answer is yes. My bobblehead is an enthusiastic yes-head bobble because I know that I have what I need in order to let the system manage automation where I can and then the information to really focus my attention where it's most important. As you just saw me touch on in addition to knowing whether the agents are behaving whether I have guardrails and to what they do

I'm also really interested in what they coast and whether that's providing value back to my organization. To touch on this, I'm going to turn it over to my colleague, Ray Smith.

[ Applause ]

Ray Smith: Thanks, Caroline. Great to be here, everyone. Other than being a backstage sprint champion, I actually lead Product for Agent 365, and what a year it's been. So far, you've heard from Nirav the importance of bringing all the tools, all the agents into one place. You've heard from Caroline just now talking around how can we govern and secure these agents at scale?

Typically what we hear and what we see from customers is once we get the thumbs up we see the CIOs and CISOs starting to release that handbrake and everyone's going gung-ho in the business to transform at scale. Then what happens is the conversation shifts quite quickly to that monthly bill. It's usually the CFO in the room going, how much is this costing? Really, as you probably heard in Charles's session earlier on, it's not really around the cost. It's around what am I getting back?

What are the outcomes that I'm getting? That's really our fourth pillar that we're just going to discuss, all around business value. Now, let me just level set here. This is a typical scenario we hear from customers. The monthly invoice, the bill comes in. We can see kind of what we're spending, but we don't know what we're getting in return for it. We're seeing that typically concentrated around a few users, a few coding harnesses, a few models, a few groups. When we get questions around what's the value, we're usually getting blank faces or we get lots of good stuff, but it's hard to quantify for those budgeting meetings. Really, how do we get past this question mark for value? That's the key question because we've got usage counted in this situation, but we're not really getting the outcomes, so those budget conversations are really guesswork.

I want to push everyone to think that there has to be higher bar. Anywhere we're spending on AI, we need to be thinking around what we're getting in return. Now, the goal here is not a smaller bill. At the end of the day, we're all compensated and incentivized to deliver outcomes for the business. Really, what we're hoping for here is a bill that you can explain when to go faster, when to pull back investments in certain areas, all relative to your P&amp;L and your business outcomes.

It takes three things to deliver on this. First of all, it can't be that mundane, that surprise bill, and remember, you're all on multiple platforms, so that's multiple invoices coming from multiple locations. Everyone's trying to consolidate that across various cost centers. You've got to be able to see the bill forming. That's the usage across agents, teams, models, really being able to see the runway.

That bill as it's forming in real time is critical. The second thing is you have to understand value. What are you getting in return, so that you can make the decisions around putting that continued investment where it is paying off?

How you do that is obviously through controls through budget policies so you can shape the investment to the right teams to the right models to the right agents

the right harnesses so that you're getting that maximal return. Now, the biggest thing we've heard from customers, loud and clear, we don't budget in monopoly money or credits or anything of the sort.

We need everything to be in a currency or a single dollar value, both for cost and value. Again, that has to apply across the five, six, multiple platforms that you will have across your organization. Really, it's around getting to the cost and value, and actually, an ROI multiplier, across supplier across all of your agentic estate.

Let's make this real in a bit of an illustration. You heard from Caroline talking about control planes being a series of switches and how observability allowed real insight to know which ones to flip, automations on how to flip them and so on. Actually, Spend behaves very similarly. Look at this screen here, and it has our top seven agents in our department, totaling 135K. The cost is known, but the value, very similar to that invoice, is a big question mark.

Now with observability we get real insights on every session

every event that all of these agents are creating all from that OTel observability trace where we run task adherence task inference where we classify what task it is and effectively associate a value.

Now look at this illustration again. Those top seven agents ranked by cost, but we see the ROI varies across the seven. Our top-most expensive agent is actually delivering a pretty healthy ROI of 4x. If I was under pressure to hit my cost targets for the month, I might inadvertently reduce on that agent, whereas if you look at some of the agents lower down, they're returning cents on the dollar. Control planes will really help you control what you've spent.

Observability will really give you the unlock to know what it's worth. Let's talk about a typical scenario inside an organization. It typically starts with the CFO chatting to the CIO and IT. How do we get budgets?

How do we get guardrails? How do we prevent certain teams from having access to the latest frontier models, and that's our first column. Control is paramount. That's really where we have budgets chargebacks

group to people agents and resources groups and of course the most important is the model profiles and the model policies themselves because that is the biggest lever of cost. One thing we've just introduced here is around this resource scope policies. You can set a budget on an agent or a service and not have that impact the individual's personal spend across the department. It's kind of tied to the resource rather than the people. As part of Monitor, we're able to see the usage, the runway, and see that bill forming so that we can detect the overrun before it even happens.

The last one which Charles touched on in great detail around optimizing the key is shifting our plan to optimize because

really that's where we're going to get the highest ROI focus our energy on those high-cost/low-ROI agents and make decisions make those really tough decisions. If you think about a typical organization, control is really that top-down.

Now when it comes to Monitor and Optimize yeah we're going to show you here in a second in a demo that

yeah IT can monitor and optimize but the reality is that has to be the business day-to-day that are responsible for the outcomes. Now, if we're in the business, we don't have access to an IT admin center. I can assure you, no one at Microsoft would want me to have access to our Admin Center. We really have to unleash the business to manage, to make those kinds of decisions.

Centralized guardrails, top-down, but really, decentralized business decisions around how to achieve those business outcomes. You've seen we've announced the A365 Business Analytics app. So that's the same observability stack, all in dollars, the same scorecards, but now given over to the business for where they sit in the hierarchy for their team, seeing the agents, and seeing the spend. One other thing really important is you can overlay your KPIs for your team, for your business. You can map up the spend, the return on investment from those agents to the actual KPIs that move the business, which is critical. So similar to Caroline, it's time for my bobblehead and this fairly large quiff.

It's actually true to life. The question I have to ask is, can we expand agent usage? Now remember, I'm in business and finance. I lead an R&amp;D operations team. I don't really care about the tech. I should, but I'm kind of trusting Caroline to make sure it's secure, make sure everything is governed and in control.

I've got one goal one ask from the CEO: "You've got to hit some targets and I want you to leverage AI and agents to hit those targets." The question I have is can we expand agent usage for the next quarter? Now, everything we've discussed here today, I'm going to first start off with saying I'm a little bit dubious, maybe even a little bit cynical, on all this cost and value tracking. I want to understand more. So of course, I sit with Caroline. I say, "Caroline, can you explain to me all this cost and value tracking?" She explains that every agent across the registry will have cost, value, and a value-to-cost ratio, so a full list. I'm, "Can you tell me how that's done? I understand cost from Microsoft, but where's the cost for third parties coming from?" Well, it's coming from all this observability data.

You can see here it's across multiple platforms. Then I'd ask the question, where are we getting this value calculation from? Well, from that observability data, we track whether the task completed and what type of task it was, and we assign both a task classifier, a cost, a time, to arrive at a calculation of value. Now, is that perfect?

Absolutely not. It's there as a yardstick for our customers to come in and configure and guide it. You will care about your top, most expensive agents, the high-volume ones, and you will tweak and adjust it. You can see here, I can zoom in on any of these to start seeing some of the classifications, but I might just drop in, just to explain this in detail, into one agent that I know is in my department. I'm going to just view the connections behind this agent. Lots of tools, knowledge, and I'm in business. My eyes are rolling because Caroline is clicking away, but the one thing I want Caroline to drill into is just help me validate the cost and value. We see the cost and value tracking, the value-to-cost ratio.

We see that there's no spending policy assigned to this particular agent. So it's probably its usage is tied to the group or the department. Now, I could ask Caroline, hey, come in here and create a spending policy just for this agent alone, but we won't do that here. Now, we see the value. These are the tasks, or the use cases, that the classifier is pulling out every time this agent runs. With a session count, user count, cost, value derivation, and we also see the task completion. I'm just going straight to it. I'm somewhat convinced that there's cost and value tracking across all the agent estate.

Again, not just Microsoft first party, but also, third party. I just say, Caroline, just tell me what my budget is. Tell me what you've got set up, so Caroline explains to me, very obligingly, and says, hey, this is you here. Morgan on your team is the delegate, and we've got three policies set up. We've got three policies set up. Just click in, tell me a bit more. We go through it, and I understand the delegate, the child policies, model profiles, all of the good stuff. I say to Caroline, I want to think about this a little bit longer. I'll come back to you. I might want to make some changes.

Caroline says, "I'm too busy. I've got every other department to run." This is really where the Business Analytics app comes in, because we need everyone in the business to be empowered to make these decisions, make these controls. We see here the same spend being allocated. I can go into a spending policy, and I see the same setup, but I'm just going to now create this SWAT team, a group or policy. Then I'm going to start assigning new policies to it. Now, once I get to the steady state -- so let's say this SWAT team is a mini project. I want to give a dedicated budget and allocation to. Now I want to come back and start tracking against these agents.

I want to see cost and performance. I might want to see the cost and forecast, and I can see the same model kind of mapping across those models to those agents. Now, the biggest one is we talked about an expansive agent registry, every agent across first-party and third-party platforms. Here I can see those agents. I've got views across the team, what they're using, what they're not. I can make game-time decisions, either set new policies, double down on certain agents, allow more budget to certain team members who are maybe part of the SWAT team working on the latest model profile.

I can make all these calls and feel confident around hitting the outcomes. Let's go back to the question. The question we had was -- there we go. The question we had was, can we expand the agent usage for next quarter based on what the CEO asked me? The answer is simply yes.

I can now, IT will still live in the admin center. They will set top-down policies that may or may not have a limit, a budget set, or a model profile. They may leave it all up to me, but if they do, I can stay within that budget, within those constraints, but then I'm fully empowered to make the decisions within that, so within that $350,000 budget.

The key thing is, it's one data foundation; cost and value show up in a single currency; and it's the same across the team and the department. That is really our business value pillar. And I'm going to hand it back to Nirav.

[ Applause ]

Nirav Shah: Awesome. Thank you so much, Caroline and Ray. I guess we know how to control our spend, maybe not our time, but we'll work on that next.

Let's go back to Caldova. Three colleagues, three questions, three yeses, and Caldova, honestly, not that special. These yeses are exactly what Agent 365 was built to give each and every one of you. Yes to interoperability: Your agents come from everywhere, and they still work under one roof. Yes to access control: every agent with an identity, an owner, and can be configured with least access. Yes to real-time visibility: You see what your agents are doing as it happens, not at the next audit.

Yes to security: Risk plans in one queue so that they can be addressed before it becomes an incident. Yes to one agent registry: Microsoft or not, cloud or local, all in one list. Yes to expanding agent usage because now you can see what every agent costs and what it's worth. Yes to third-party connectors: Eleven partner platforms today, with more on the way, ultimately allowing all of you to say yes to scale. We started this session with a control plane that was great at saying no.

That no, it's still there as and when you need it, but what all of you came here today for was how you get to a yes. That's Agent 365, the observability platform that lets you say yes. It's been an amazing year, and we're excited to see what all of you do with Agent 365 next. We've got, if you want to go deeper, there's many more sessions on Agent 365. Each of the pillars has multiple sessions that allow you to go super deep. Please go check them out. Caroline's got one tomorrow on mastering AI spend, because I know that's what's top of mind for all of you. Please go check it out, and thank you for spending part of your Ignite with us. Now go out there and start saying yes. Thank you all.

[ Applause ] [ Music ]

Onscreen URL: aka.ms/ignite/evals
