# Advanced Training on Microsoft 365 Copilot, Copilot Cowork and Copilot Studio

Embark on a three-day, hands-on journey through low-code Agentic AI development with Copilot Studio and Copilot Cowork, designed for Software Engineers, Solution Architects, and Power Platform Makers. You progress from foundational concepts through tools, orchestration, and ALM, and build agents that solve real business challenges.

You start with the essentials: what agents and Copilots are, how agents work with knowledge, prompts, tools, and the Model Context Protocol (MCP), which harness runs an agent in Copilot Studio, where to build an agent and how Copilot Credits pay for it, and the ready-to-use agents in Copilot: Researcher and Analyst, SharePoint Agents, and Agent Builder. The Copilot Chat basics are pre-class homework.

Copilot Cowork, the agentic experience for everyday knowledge workers, follows. With built-in skills, custom SKILL.md skills, scheduled and event-driven prompts, and plugins, anyone on your team automates recurring workflows without writing code, while human-in-the-loop approvals keep every step under control.

Copilot Studio Basics teaches you to create and configure Standard agents, ground them with knowledge, and build conversations with topics, entities, variables, Power Fx, and Adaptive Cards before you publish to Teams and Copilot. You then give agents tools: prompts with Code Interpreter, Dataverse, connectors, Agent Flows, REST APIs, MCP servers, and Computer Use for apps without an API. Advanced topics add autonomous agents with event triggers, deep reasoning, multi-agent routing, and Microsoft Foundry agents.

Microsoft Copilot harness agents come next, built side by side with the Standard agents of the earlier modules: the unified Build surface and its orchestrator, Agent Skills in the open SKILL.md format, tools, MCP, and the Workflows designer, grounding with Work IQ, Foundry IQ, and Fabric IQ, testing agents with evaluations, and building apps. 

You then publish and maintain what you build: environments and solutions, Microsoft channels, ALM, and source control. Finally you hand the authoring itself to a coding agent: Claude Code with the Copilot Studio plugins clones an agent to `.mcs.yml` files, adds and validates a topic, publishes and tests it, and migrates a Standard agent to the Microsoft Copilot harness, all from the terminal and every change a file you can diff.

## Duration

3 Days

## Audience

- IT colleagues

## Prerequisites & Requirements

- GitHub User Account
- Basic Knowledge of the Microsoft 365 Platform
- Pre-class homework: [Manage email efficiently with Microsoft Outlook and Copilot Chat](https://aiskillsnavigator.microsoft.com/explore/search/module-b9259bdd701906b1bc10fd3eddc8505e6302469b923b591afaf7a03432c6fe97) on AI Skills Navigator (16 minutes)

## Modules

| Module | Topics | Optional labs |
| --- | --- | --- |
| [Module 1: Introduction to Copilot Cowork & Copilot Studio](demos/01-intro/readme.md) | [Agents & Copilots for Microsoft 365](demos/01-intro/01-agents-copilots/readme.md)<br>[How Agents Work](demos/01-intro/02-how-agents-work/readme.md)<br>[Where to Build and What It Costs](demos/01-intro/03-where-to-build/readme.md) |  |
| [Module 3: Copilot Studio Basics](demos/02-standard-agents/readme.md) | [Standard Agents: Create & Configure](demos/02-standard-agents/01-standard-agents/readme.md)<br>[Knowledge Sources & Suggested Prompts](demos/02-standard-agents/02-knowledge/readme.md)<br>[Topics, Entities & Variables](demos/02-standard-agents/03-topics/readme.md)<br>[Power Fx: Formulas in Topics](demos/02-standard-agents/04-power-fx/readme.md)<br>[Adaptive Cards: Collect Structured Input](demos/02-standard-agents/05-adaptive-cards/readme.md)<br>[Publishing to Teams & Copilot](demos/02-standard-agents/06-publishing/readme.md) | [Collect Input with Adaptive Cards](labs/02-standard-agents/05-adaptive-cards/lab-01-collect-input-with-adaptive-cards.md) |
| [Module 4: Extending Copilot Studio Agents with Tools](demos/03-tools/readme.md) | [Prompt Tool & Code Interpreter](demos/03-tools/01-prompts/readme.md)<br>[Connector Tools: Prebuilt Connectors](demos/03-tools/02-connectors/readme.md)<br>[Agent Flows: Deterministic Automation](demos/03-tools/03-agent-flows/readme.md)<br>[Custom Connectors & REST APIs](demos/03-tools/04-rest-api/readme.md)<br>[Computer Use: Apps Without APIs](demos/03-tools/05-computer-use/readme.md)<br>[Own MCP Server: C# SDK](demos/03-tools/06-own-mcp-server/readme.md)<br>[MCP Apps: Views in Chat](demos/03-tools/07-mcp-apps/readme.md) (optional)<br>[Elicitation & MCP Tasks](demos/03-tools/08-elicitation-and-tasks/readme.md) (optional)<br>[Copilot Studio MCP: Runtime Discovery](demos/03-tools/09-mcp-in-copilot-studio/readme.md)<br>[Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ](demos/03-tools/10-microsoft-iq/readme.md) (optional)<br>[Work IQ as a Tool](demos/03-tools/11-work-iq/readme.md) (optional) | [Define Tools with Power Platform Connectors](labs/03-tools/02-connectors/lab-01-connector-and-flow-tools.md)<br>[Give the HR Agent Live SharePoint and Excel Data with Connector Tools](labs/03-tools/02-connectors/lab-02-sharepoint-and-excel-connector-tools-standard.md)<br>[Register a New Hire in SharePoint with an Agent Flow](labs/03-tools/03-agent-flows/lab-01-register-a-new-hire-with-an-agent-flow-standard.md)<br>[Run a Food Shop Back Office with Computer Use](labs/03-tools/05-computer-use/lab-01-run-the-food-shop-with-computer-use-standard.md)<br>[Show MCP App Views from the Hosted Food Catalog](labs/03-tools/07-mcp-apps/lab-01-show-mcp-app-views-copilot.md)<br>[Manage a Software Project with the GitHub MCP Server](labs/03-tools/09-mcp-in-copilot-studio/lab-01-manage-a-software-project-with-the-github-mcp-server-standard.md)<br>[Manage a Software Project with the GitHub MCP Server](labs/03-tools/09-mcp-in-copilot-studio/lab-01-manage-a-software-project-with-the-github-mcp-server.md)<br>[Ground an Agent with the HR MCP Server and Route Staff Questions to It](labs/03-tools/09-mcp-in-copilot-studio/lab-02-ground-with-the-hr-mcp-server-copilot.md)<br>[Ground an Agent in the Hosted Foundry IQ Knowledge Base](labs/03-tools/10-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq-copilot.md) |
| [Module 5: Autonomous & Multi-Agent Copilot Studio Agents](demos/04-agents-in-depth/readme.md) | [Autonomous Agents & Event Triggers](demos/04-agents-in-depth/01-autonomous-agents/readme.md)<br>[Deep Reasoning Models](demos/04-agents-in-depth/02-deep-reasoning/readme.md)<br>[Generative Orchestration & Multi-Agent Routing](demos/04-agents-in-depth/03-multi-agent/readme.md)<br>[Microsoft Foundry Agents: Core Concepts](demos/04-agents-in-depth/04-foundry-agents/readme.md) (optional)<br>[Foundry Agents in Copilot Studio](demos/04-agents-in-depth/05-connect-foundry-agents/readme.md) (optional)<br>[Connect a Containerized Agent over A2A](demos/04-agents-in-depth/06-a2a/readme.md) (optional) | [Build an HR Market Researcher with a Toolbox in Microsoft Foundry](labs/04-agents-in-depth/04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md)<br>[Connect the HR Market Researcher to the HR Agent](labs/04-agents-in-depth/05-connect-foundry-agents/lab-01-connect-the-foundry-agent-to-the-hr-agent-standard.md)<br>[Connect the HR A2A Agent to a Front Desk Agent](labs/04-agents-in-depth/06-a2a/lab-01-connect-the-hr-a2a-agent-standard.md) |
| [Module 6 & 7: Test, Publish & Maintain Copilot Studio Agents](demos/05-maintaining/readme.md) | [Monitoring: Monitor Tab, Transcripts & Application Insights](demos/05-maintaining/01-monitoring/readme.md)<br>[Agent Evaluation: Test Sets & Test Methods](demos/05-maintaining/02-evaluations/readme.md)<br>[Publishing, Environments & ALM](demos/05-maintaining/03-publishing-environments-alm/readme.md)<br>[Find Every Agent in the Agent Registry](demos/05-maintaining/04-agent-registry/readme.md) (optional)<br>[Agentic Building: Copilot Studio Plugins for Coding Agents](demos/05-maintaining/05-agentic-building/readme.md) (optional) | [Evaluate a Microsoft Copilot Harness Agent with Test Sets](labs/05-maintaining/02-evaluations/lab-02-evaluate-with-test-sets-copilot.md)<br>[Inventory the Agents in Your Tenant](labs/05-maintaining/04-agent-registry/lab-01-inventory-your-agents.md)<br>[Build and Migrate an Agent from the Terminal](labs/05-maintaining/05-agentic-building/lab-01-build-and-migrate-from-the-terminal.md) |
| [Module 2: Microsoft 365 Copilot Cowork](demos/06-cowork/readme.md) | [Getting Started with Cowork](demos/06-cowork/01-intro/readme.md)<br>[Understanding Skills: Built-in Skills & the Side Panel](demos/06-cowork/02-built-in-skills/readme.md)<br>[Creating Custom Skills with SKILL.md](demos/06-cowork/03-custom-skills/readme.md)<br>[Organizing Work with Projects](demos/06-cowork/04-projects/readme.md)<br>[Scheduled Prompts & Event-Driven Tasks](demos/06-cowork/05-automation/readme.md)<br>[Extending Cowork with Plugins](demos/06-cowork/06-plugins/readme.md)<br>[Human-in-the-Loop: Approving Actions & Staying in Control](demos/06-cowork/07-staying-in-control/readme.md) | [Organize Work with Cowork Projects](labs/06-cowork/lab-03-cowork-projects.md) |
| [Module 8: AI Teammates, Autopilot & Agent Accounts](demos/07-autopilot/readme.md) | [Meet Autopilot](demos/07-autopilot/01-meet-autopilot/readme.md)<br>[Autopilot at Work](demos/07-autopilot/02-autopilot-at-work/readme.md)<br>[Agent Accounts: Give a Copilot Studio Agent Its Own Identity](demos/07-autopilot/03-agent-accounts/readme.md)<br>[Proactive Teammates: Triggers, Email & Teams Mentions](demos/07-autopilot/04-proactive-teammates/readme.md)<br>[Shared Memory, Licensing & Teammate Governance](demos/07-autopilot/05-memory-governance/readme.md) | [Lab: Create Your Autopilot](labs/07-autopilot/01-meet-autopilot/lab-01-create-your-autopilot.md)<br>[Lab: Brief, Schedule, Approve](labs/07-autopilot/02-autopilot-at-work/lab-01-brief-schedule-approve.md) |

## Schedule

### Day 1: Foundations & Copilot Studio Basics

| Time | Item | Type |
| --- | --- | --- |
| 09:00 to 09:25 | Module 1: Introduction to Copilot Cowork & Copilot Studio | theory |
|  | [Agents & Copilots for Microsoft 365](demos/01-intro/01-agents-copilots/readme.md) |  |
|  | [How Agents Work](demos/01-intro/02-how-agents-work/readme.md) |  |
|  | [Where to Build and What It Costs](demos/01-intro/03-where-to-build/readme.md) |  |
| 09:25 to 10:10 | Module 3: Copilot Studio Basics | theory |
|  | [Standard Agents: Create & Configure](demos/02-standard-agents/01-standard-agents/readme.md) |  |
|  | [Knowledge Sources & Suggested Prompts](demos/02-standard-agents/02-knowledge/readme.md) |  |
| 10:10 to 10:30 | [Lab: Create Your First Copilot Studio Agent](labs/02-standard-agents/01-standard-agents/lab-01-create-your-first-agent.md) | lab |
| 10:30 to 10:45 | Break | break |
| 10:45 to 10:55 | [Lab: Ground the HR Agent with SharePoint Knowledge](labs/02-standard-agents/02-knowledge/lab-01-ground-with-sharepoint.md) | lab |
| 10:55 to 12:15 | Module 3 continued: Copilot Studio Basics | theory |
|  | [Topics, Entities & Variables](demos/02-standard-agents/03-topics/readme.md) |  |
|  | [Power Fx: Formulas in Topics](demos/02-standard-agents/04-power-fx/readme.md) |  |
|  | [Adaptive Cards: Collect Structured Input](demos/02-standard-agents/05-adaptive-cards/readme.md) |  |
|  | [Publishing to Teams & Copilot](demos/02-standard-agents/06-publishing/readme.md) |  |
| 12:15 to 13:15 | Lunch | lunch |
| 13:15 to 13:45 | [Lab: Define Topics, Entities, and Variables](labs/02-standard-agents/03-topics/lab-01-build-topics.md) | lab |
| 13:45 to 14:15 | [Lab: Publish the HR Agent to Teams and Microsoft 365 Copilot](labs/02-standard-agents/06-publishing/lab-01-publish-to-teams-and-copilot.md) | lab |
| 14:15 to 14:30 | Break | break |
| 14:30 to 16:10 | Module 4: Extending Copilot Studio Agents with Tools | theory |
|  | [Prompt Tool & Code Interpreter](demos/03-tools/01-prompts/readme.md) |  |
| 16:10 to 16:20 | [Lab: Invoke Prompts from a Copilot Studio Agent](labs/03-tools/01-prompts/lab-01-build-a-prompt-tool-standard.md) | lab |

### Day 2: Integrations, Advanced Agents & Testing

| Time | Item | Type |
| --- | --- | --- |
| 09:00 to 10:10 | Module 4 continued: Extending Copilot Studio Agents with Tools | theory |
|  | [Connector Tools: Prebuilt Connectors](demos/03-tools/02-connectors/readme.md) |  |
|  | [Agent Flows: Deterministic Automation](demos/03-tools/03-agent-flows/readme.md) |  |
|  | [Custom Connectors & REST APIs](demos/03-tools/04-rest-api/readme.md) |  |
|  | [Own MCP Server: C# SDK](demos/03-tools/06-own-mcp-server/readme.md) |  |
|  | [Copilot Studio MCP: Runtime Discovery](demos/03-tools/09-mcp-in-copilot-studio/readme.md) |  |
|  | [Computer Use: Apps Without APIs](demos/03-tools/05-computer-use/readme.md) |  |
| 10:10 to 10:25 | Break | break |
| 10:25 to 10:40 | [Lab: Define Tools with Power Platform Connectors](labs/03-tools/02-connectors/lab-01-connector-and-flow-tools-standard.md) | lab |
| 10:40 to 11:15 | [Lab: Call a Secured REST API from an Agent](labs/03-tools/04-rest-api/lab-01-call-a-secured-rest-api-standard.md) | lab |
| 11:15 to 11:55 | [Lab: Give an Agent MCP Tools](labs/03-tools/06-own-mcp-server/lab-01-give-an-agent-mcp-tools-standard.md) | lab |
| 11:55 to 12:55 | Lunch | lunch |
| 12:55 to 14:05 | Module 5: Autonomous & Multi-Agent Copilot Studio Agents | theory |
|  | [Autonomous Agents & Event Triggers](demos/04-agents-in-depth/01-autonomous-agents/readme.md) |  |
|  | [Deep Reasoning Models](demos/04-agents-in-depth/02-deep-reasoning/readme.md) |  |
|  | [Generative Orchestration & Multi-Agent Routing](demos/04-agents-in-depth/03-multi-agent/readme.md) |  |
| 14:05 to 14:20 | Break | break |
| 14:20 to 15:00 | [Lab: Create an Autonomous Agent](labs/04-agents-in-depth/01-autonomous-agents/lab-01-create-an-autonomous-agent-standard.md) | lab |
| 15:00 to 15:20 | [Lab: Recommend a Supplier with a Deep Reasoning Agent](labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard.md) | lab |
| 15:20 to 15:30 | [Lab: Route Work from a Parent Agent to a Child Agent](labs/04-agents-in-depth/03-multi-agent/lab-01-parent-and-child-agents-standard.md) | lab |
| 15:30 to 16:35 | Module 6: Test and Evaluate Copilot Studio Agents | theory |
|  | [Agent Evaluation: Test Sets & Test Methods](demos/05-maintaining/02-evaluations/readme.md) |  |
|  | [Monitoring: Monitor Tab, Transcripts & Application Insights](demos/05-maintaining/01-monitoring/readme.md) |  |

### Day 3: Operations, AI Teammates & Cowork

| Time | Item | Type |
| --- | --- | --- |
| 09:00 to 09:25 | [Lab: Evaluate a Standard Agent with Test Sets](labs/05-maintaining/02-evaluations/lab-01-evaluate-the-hr-agent-standard.md) | lab |
| 09:25 to 09:35 | Module 7: Publishing & Maintaining Copilot Studio Agents | theory |
|  | [Publishing, Environments & ALM](demos/05-maintaining/03-publishing-environments-alm/readme.md) |  |
| 09:35 to 10:30 | Module 8: AI Teammates, Autopilot & Agent Accounts | theory |
|  | [Meet Autopilot](demos/07-autopilot/01-meet-autopilot/readme.md) |  |
|  | [Autopilot at Work](demos/07-autopilot/02-autopilot-at-work/readme.md) |  |
|  | [Agent Accounts: Give a Copilot Studio Agent Its Own Identity](demos/07-autopilot/03-agent-accounts/readme.md) |  |
|  | [Proactive Teammates: Triggers, Email & Teams Mentions](demos/07-autopilot/04-proactive-teammates/readme.md) |  |
|  | [Shared Memory, Licensing & Teammate Governance](demos/07-autopilot/05-memory-governance/readme.md) |  |
| 10:30 to 10:45 | Break | break |
| 10:45 to 11:35 | Module 2: Microsoft 365 Copilot Cowork | theory |
|  | [Getting Started with Cowork](demos/06-cowork/01-intro/readme.md) |  |
|  | [Understanding Skills: Built-in Skills & the Side Panel](demos/06-cowork/02-built-in-skills/readme.md) |  |
| 11:35 to 12:50 | Module 2 continued: Microsoft 365 Copilot Cowork | theory |
|  | [Creating Custom Skills with SKILL.md](demos/06-cowork/03-custom-skills/readme.md) |  |
|  | [Organizing Work with Projects](demos/06-cowork/04-projects/readme.md) |  |
|  | [Scheduled Prompts & Event-Driven Tasks](demos/06-cowork/05-automation/readme.md) |  |
|  | [Extending Cowork with Plugins](demos/06-cowork/06-plugins/readme.md) |  |
|  | [Human-in-the-Loop: Approving Actions & Staying in Control](demos/06-cowork/07-staying-in-control/readme.md) |  |
| 12:50 to 13:50 | Lunch | lunch |
| 13:50 to 14:20 | [Lab: Copilot Cowork Setup and Extensibility](labs/06-cowork/lab-01-cowork-setup.md) | lab |
| 14:20 to 14:55 | [Lab: Build Your First Cowork Skill](labs/06-cowork/lab-02-cowork-skills.md) | lab |
| 14:55 to 15:10 | Break | break |
| 15:10 to 16:25 | [Lab: Build Your First Cowork Plugin](labs/06-cowork/lab-04-cowork-plugins.md) | lab |

<br>

<p align="center">
  <a href="https://integrations.at/de/#ki-schulung">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset="_images/footer-class-builder-dark.webp">
      <img src="_images/footer-class-builder-light.webp" width="100%" alt="Class Builder by integrations.at, part of the automated learning creation systems">
    </picture>
  </a>
</p>

<p align="center"><a href="https://integrations.at/de/#ki-schulung"><img src="_images/footer-fact-1.webp" width="100%" alt="This class was produced with Class Builder, part of the integrations.at automated learning creation systems."></a><img src="_images/footer-fact-2.webp" width="100%" alt="Any subject, any level: the same systems produce learning content on any subject and at any level."><img src="_images/footer-fact-3.webp" width="100%" alt="From guide to full course: a written guide or narrated slides, up to an on-demand course with quizzes and a final exam."><img src="_images/footer-fact-4.webp" width="100%" alt="Regenerated, not outdated: when the process behind a course changes, the systems regenerate its material."></p>

<p align="center"><a href="https://integrations.at/team-enablement/"><img src="_images/footer-offer-1.webp" width="50%" alt="Learning: Training &amp; Team Enablement"></a><a href="https://integrations.at/team-enablement/in-depth-classes/"><img src="_images/footer-offer-2.webp" width="50%" alt="Learning: Instructor-Led In-Depth Classes"></a><a href="https://integrations.at/team-enablement/course-production/"><img src="_images/footer-offer-3.webp" width="50%" alt="Learning: E-Learning for Any Subject"></a><a href="https://integrations.at/team-enablement/agentic-educational-solutions/"><img src="_images/footer-offer-4.webp" width="50%" alt="Learning: AI Tutors for Courses and Labs"></a><a href="https://integrations.at/knowledge-catalogue/"><img src="_images/footer-offer-5.webp" width="50%" alt="Solutions: What We Build"></a><a href="https://integrations.at/ai-at-work/"><img src="_images/footer-offer-6.webp" width="50%" alt="Solutions: AI at Work"></a><a href="https://integrations.at/agentic-engineering/"><img src="_images/footer-offer-7.webp" width="50%" alt="Solutions: Agentic Engineering"></a><a href="https://integrations.at/enterprise-ai/"><img src="_images/footer-offer-8.webp" width="50%" alt="Solutions: Enterprise AI"></a></p>

<p align="center">
  <br>
  <b>Your onboarding programme, product launch or compliance briefing as a class or course.</b>
  <br><br>
  <a href="https://integrations.at/about/#contact"><img src="_images/footer-send-request.webp" width="260" height="56" alt="Send a request"></a>
</p>
