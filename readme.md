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

## Modules and Schedule

<table>
<thead><tr><th align="left">Time</th><th align="left">Session</th></tr></thead>
<tbody>
<tr><th colspan="2" align="left">Day 1: Foundations &amp; Copilot Studio Basics</th></tr>
<tr><td valign="top">09:00&nbsp;to&nbsp;09:25</td><td valign="top"><b><a href="demos/01-intro/readme.md">Module 1: Introduction to Copilot Cowork &amp; Copilot Studio</a></b><br><a href="demos/01-intro/01-agents-copilots/readme.md">Agents &amp; Copilots for Microsoft 365</a><br><a href="demos/01-intro/02-how-agents-work/readme.md">How Agents Work</a><br><a href="demos/01-intro/03-where-to-build/readme.md">Where to Build and What It Costs</a></td></tr>
<tr><td valign="top">09:25&nbsp;to&nbsp;10:10</td><td valign="top"><b><a href="demos/02-standard-agents/readme.md">Module 3: Copilot Studio Basics</a></b><br><a href="demos/02-standard-agents/01-standard-agents/readme.md">Standard Agents: Create &amp; Configure</a><br><a href="demos/02-standard-agents/02-knowledge/readme.md">Knowledge Sources &amp; Suggested Prompts</a></td></tr>
<tr><td valign="top">10:10&nbsp;to&nbsp;10:30</td><td valign="top"><a href="labs/02-standard-agents/01-standard-agents/lab-01-create-your-first-agent.md">Lab: Create Your First Copilot Studio Agent</a></td></tr>
<tr><td valign="top">10:30&nbsp;to&nbsp;10:45</td><td valign="top"><i>Break</i></td></tr>
<tr><td valign="top">10:45&nbsp;to&nbsp;10:55</td><td valign="top"><a href="labs/02-standard-agents/02-knowledge/lab-01-ground-with-sharepoint.md">Lab: Ground the HR Agent with SharePoint Knowledge</a></td></tr>
<tr><td valign="top">10:55&nbsp;to&nbsp;12:15</td><td valign="top"><b><a href="demos/02-standard-agents/readme.md">Module 3 continued: Copilot Studio Basics</a></b><br><a href="demos/02-standard-agents/03-topics/readme.md">Topics, Entities &amp; Variables</a><br><a href="demos/02-standard-agents/04-power-fx/readme.md">Power Fx: Formulas in Topics</a><br><a href="demos/02-standard-agents/05-adaptive-cards/readme.md">Adaptive Cards: Collect Structured Input</a><br><a href="demos/02-standard-agents/06-publishing/readme.md">Publishing to Teams &amp; Copilot</a><details><summary>Optional: 1 lab</summary><i>Module 3: Copilot Studio Basics</i><br><a href="labs/02-standard-agents/05-adaptive-cards/lab-01-collect-input-with-adaptive-cards.md">Lab: Collect Input with Adaptive Cards</a></details></td></tr>
<tr><td valign="top">12:15&nbsp;to&nbsp;13:15</td><td valign="top"><i>Lunch</i></td></tr>
<tr><td valign="top">13:15&nbsp;to&nbsp;13:45</td><td valign="top"><a href="labs/02-standard-agents/03-topics/lab-01-build-topics.md">Lab: Define Topics, Entities, and Variables</a></td></tr>
<tr><td valign="top">13:45&nbsp;to&nbsp;14:15</td><td valign="top"><a href="labs/02-standard-agents/06-publishing/lab-01-publish-to-teams-and-copilot.md">Lab: Publish the HR Agent to Teams and Microsoft 365 Copilot</a></td></tr>
<tr><td valign="top">14:15&nbsp;to&nbsp;14:30</td><td valign="top"><i>Break</i></td></tr>
<tr><td valign="top">14:30&nbsp;to&nbsp;16:10</td><td valign="top"><b><a href="demos/03-tools/readme.md">Module 4: Extending Copilot Studio Agents with Tools</a></b><br><a href="demos/03-tools/01-prompts/readme.md">Prompt Tool &amp; Code Interpreter</a></td></tr>
<tr><td valign="top">16:10&nbsp;to&nbsp;16:20</td><td valign="top"><a href="labs/03-tools/01-prompts/lab-01-build-a-prompt-tool-standard.md">Lab: Invoke Prompts from a Copilot Studio Agent</a></td></tr>
<tr><th colspan="2" align="left">Day 2: Integrations, Advanced Agents &amp; Testing</th></tr>
<tr><td valign="top">09:00&nbsp;to&nbsp;10:10</td><td valign="top"><b><a href="demos/03-tools/readme.md">Module 4 continued: Extending Copilot Studio Agents with Tools</a></b><br><a href="demos/03-tools/02-connectors/readme.md">Connector Tools: Prebuilt Connectors</a><br><a href="demos/03-tools/03-agent-flows/readme.md">Agent Flows: Deterministic Automation</a><br><a href="demos/03-tools/04-rest-api/readme.md">Custom Connectors &amp; REST APIs</a><br><a href="demos/03-tools/06-own-mcp-server/readme.md">Own MCP Server: C# SDK</a><br><a href="demos/03-tools/09-mcp-in-copilot-studio/readme.md">Copilot Studio MCP: Runtime Discovery</a><br><a href="demos/03-tools/05-computer-use/readme.md">Computer Use: Apps Without APIs</a><details><summary>Optional: 4 topics, 9 labs</summary><i>Module 4: Extending Copilot Studio Agents with Tools</i><br><a href="demos/03-tools/07-mcp-apps/readme.md">MCP Apps: Views in Chat</a><br><a href="demos/03-tools/08-elicitation-and-tasks/readme.md">Elicitation &amp; MCP Tasks</a><br><a href="demos/03-tools/10-microsoft-iq/readme.md">Microsoft IQ: Foundry IQ, Fabric IQ and Web IQ</a><br><a href="demos/03-tools/11-work-iq/readme.md">Work IQ as a Tool</a><br><a href="labs/03-tools/02-connectors/lab-01-connector-and-flow-tools.md">Lab: Define Tools with Power Platform Connectors</a><br><a href="labs/03-tools/02-connectors/lab-02-sharepoint-and-excel-connector-tools-standard.md">Lab: Give the HR Agent Live SharePoint and Excel Data with Connector Tools</a><br><a href="labs/03-tools/03-agent-flows/lab-01-register-a-new-hire-with-an-agent-flow-standard.md">Lab: Register a New Hire in SharePoint with an Agent Flow</a><br><a href="labs/03-tools/05-computer-use/lab-01-run-the-food-shop-with-computer-use-standard.md">Lab: Run a Food Shop Back Office with Computer Use</a><br><a href="labs/03-tools/07-mcp-apps/lab-01-show-mcp-app-views-copilot.md">Lab: Show MCP App Views from the Hosted Food Catalog</a><br><a href="labs/03-tools/09-mcp-in-copilot-studio/lab-01-manage-a-software-project-with-the-github-mcp-server-standard.md">Lab: Manage a Software Project with the GitHub MCP Server</a><br><a href="labs/03-tools/09-mcp-in-copilot-studio/lab-01-manage-a-software-project-with-the-github-mcp-server.md">Lab: Manage a Software Project with the GitHub MCP Server</a><br><a href="labs/03-tools/09-mcp-in-copilot-studio/lab-02-ground-with-the-hr-mcp-server-copilot.md">Lab: Ground an Agent with the HR MCP Server and Route Staff Questions to It</a><br><a href="labs/03-tools/10-microsoft-iq/lab-01-ground-an-agent-with-foundry-iq-copilot.md">Lab: Ground an Agent in the Hosted Foundry IQ Knowledge Base</a></details></td></tr>
<tr><td valign="top">10:10&nbsp;to&nbsp;10:25</td><td valign="top"><i>Break</i></td></tr>
<tr><td valign="top">10:25&nbsp;to&nbsp;10:40</td><td valign="top"><a href="labs/03-tools/02-connectors/lab-01-connector-and-flow-tools-standard.md">Lab: Define Tools with Power Platform Connectors</a></td></tr>
<tr><td valign="top">10:40&nbsp;to&nbsp;11:15</td><td valign="top"><a href="labs/03-tools/04-rest-api/lab-01-call-a-secured-rest-api-standard.md">Lab: Call a Secured REST API from an Agent</a></td></tr>
<tr><td valign="top">11:15&nbsp;to&nbsp;11:55</td><td valign="top"><a href="labs/03-tools/06-own-mcp-server/lab-01-give-an-agent-mcp-tools-standard.md">Lab: Give an Agent MCP Tools</a></td></tr>
<tr><td valign="top">11:55&nbsp;to&nbsp;12:55</td><td valign="top"><i>Lunch</i></td></tr>
<tr><td valign="top">12:55&nbsp;to&nbsp;14:05</td><td valign="top"><b><a href="demos/04-agents-in-depth/readme.md">Module 5: Autonomous &amp; Multi-Agent Copilot Studio Agents</a></b><br><a href="demos/04-agents-in-depth/01-autonomous-agents/readme.md">Autonomous Agents &amp; Event Triggers</a><br><a href="demos/04-agents-in-depth/02-deep-reasoning/readme.md">Deep Reasoning Models</a><br><a href="demos/04-agents-in-depth/03-multi-agent/readme.md">Generative Orchestration &amp; Multi-Agent Routing</a><details><summary>Optional: 3 topics, 3 labs</summary><i>Module 5: Autonomous &amp; Multi-Agent Copilot Studio Agents</i><br><a href="demos/04-agents-in-depth/04-foundry-agents/readme.md">Microsoft Foundry Agents: Core Concepts</a><br><a href="demos/04-agents-in-depth/05-connect-foundry-agents/readme.md">Foundry Agents in Copilot Studio</a><br><a href="demos/04-agents-in-depth/06-a2a/readme.md">Connect a Containerized Agent over A2A</a><br><a href="labs/04-agents-in-depth/04-foundry-agents/lab-01-create-a-foundry-agent-with-a-toolbox.md">Lab: Build an HR Market Researcher with a Toolbox in Microsoft Foundry</a><br><a href="labs/04-agents-in-depth/05-connect-foundry-agents/lab-01-connect-the-foundry-agent-to-the-hr-agent-standard.md">Lab: Connect the HR Market Researcher to the HR Agent</a><br><a href="labs/04-agents-in-depth/06-a2a/lab-01-connect-the-hr-a2a-agent-standard.md">Lab: Connect the HR A2A Agent to a Front Desk Agent</a></details></td></tr>
<tr><td valign="top">14:05&nbsp;to&nbsp;14:20</td><td valign="top"><i>Break</i></td></tr>
<tr><td valign="top">14:20&nbsp;to&nbsp;15:00</td><td valign="top"><a href="labs/04-agents-in-depth/01-autonomous-agents/lab-01-create-an-autonomous-agent-standard.md">Lab: Create an Autonomous Agent</a></td></tr>
<tr><td valign="top">15:00&nbsp;to&nbsp;15:20</td><td valign="top"><a href="labs/04-agents-in-depth/02-deep-reasoning/lab-01-supplier-recommendation-standard.md">Lab: Recommend a Supplier with a Deep Reasoning Agent</a></td></tr>
<tr><td valign="top">15:20&nbsp;to&nbsp;15:30</td><td valign="top"><a href="labs/04-agents-in-depth/03-multi-agent/lab-01-parent-and-child-agents-standard.md">Lab: Route Work from a Parent Agent to a Child Agent</a></td></tr>
<tr><td valign="top">15:30&nbsp;to&nbsp;16:35</td><td valign="top"><b><a href="demos/05-maintaining/readme.md">Module 6: Monitor Copilot Studio Agents</a></b><br><a href="demos/05-maintaining/01-monitoring/readme.md">Monitoring: Monitor Tab, Transcripts &amp; Application Insights</a></td></tr>
<tr><th colspan="2" align="left">Day 3: Operations &amp; Cowork</th></tr>
<tr><td valign="top">09:00&nbsp;to&nbsp;09:10</td><td valign="top"><b><a href="demos/05-maintaining/readme.md">Module 7: Publishing &amp; Maintaining Copilot Studio Agents</a></b><br><a href="demos/05-maintaining/03-publishing-environments-alm/readme.md">Publishing, Environments &amp; ALM</a></td></tr>
<tr><td valign="top">09:10&nbsp;to&nbsp;10:05</td><td valign="top"><b><a href="demos/05-maintaining/readme.md">Module 8: Test and Evaluate Copilot Studio Agents</a></b><br><a href="demos/05-maintaining/02-evaluations/readme.md">Agent Evaluation: Test Sets &amp; Test Methods</a><details><summary>Optional: 2 topics, 3 labs</summary><i>Modules 6 to 8: Monitor, Publish &amp; Evaluate Copilot Studio Agents</i><br><a href="demos/05-maintaining/04-agent-registry/readme.md">Find Every Agent in the Agent Registry</a><br><a href="demos/05-maintaining/05-agentic-building/readme.md">Agentic Building: Copilot Studio Plugins for Coding Agents</a><br><a href="labs/05-maintaining/02-evaluations/lab-02-evaluate-with-test-sets-copilot.md">Lab: Evaluate a Microsoft Copilot Harness Agent with Test Sets</a><br><a href="labs/05-maintaining/04-agent-registry/lab-01-inventory-your-agents.md">Lab: Inventory the Agents in Your Tenant</a><br><a href="labs/05-maintaining/05-agentic-building/lab-01-build-and-migrate-from-the-terminal.md">Lab: Build and Migrate an Agent from the Terminal</a></details></td></tr>
<tr><td valign="top">10:05&nbsp;to&nbsp;10:30</td><td valign="top"><a href="labs/05-maintaining/02-evaluations/lab-01-evaluate-the-hr-agent-standard.md">Lab: Evaluate a Standard Agent with Test Sets</a></td></tr>
<tr><td valign="top">10:30&nbsp;to&nbsp;10:45</td><td valign="top"><i>Break</i></td></tr>
<tr><td valign="top">10:45&nbsp;to&nbsp;11:35</td><td valign="top"><b><a href="demos/06-cowork/readme.md">Module 2: Microsoft 365 Copilot Cowork</a></b><br><a href="demos/06-cowork/01-intro/readme.md">Getting Started with Cowork</a><br><a href="demos/06-cowork/02-built-in-skills/readme.md">Understanding Skills: Built-in Skills &amp; the Side Panel</a></td></tr>
<tr><td valign="top">11:35&nbsp;to&nbsp;12:50</td><td valign="top"><b><a href="demos/06-cowork/readme.md">Module 2 continued: Microsoft 365 Copilot Cowork</a></b><br><a href="demos/06-cowork/03-custom-skills/readme.md">Creating Custom Skills with SKILL.md</a><br><a href="demos/06-cowork/04-projects/readme.md">Organizing Work with Projects</a><br><a href="demos/06-cowork/05-automation/readme.md">Scheduled Prompts &amp; Event-Driven Tasks</a><br><a href="demos/06-cowork/06-plugins/readme.md">Extending Cowork with Plugins</a><br><a href="demos/06-cowork/07-staying-in-control/readme.md">Human-in-the-Loop: Approving Actions &amp; Staying in Control</a><details><summary>Optional: 1 lab</summary><i>Module 2: Microsoft 365 Copilot Cowork</i><br><a href="labs/06-cowork/lab-03-cowork-projects.md">Lab: Organize Work with Cowork Projects</a></details></td></tr>
<tr><td valign="top">12:50&nbsp;to&nbsp;13:50</td><td valign="top"><i>Lunch</i></td></tr>
<tr><td valign="top">13:50&nbsp;to&nbsp;14:20</td><td valign="top"><a href="labs/06-cowork/lab-01-cowork-setup.md">Lab: Copilot Cowork Setup and Extensibility</a></td></tr>
<tr><td valign="top">14:20&nbsp;to&nbsp;14:55</td><td valign="top"><a href="labs/06-cowork/lab-02-cowork-skills.md">Lab: Build Your First Cowork Skill</a></td></tr>
<tr><td valign="top">14:55&nbsp;to&nbsp;15:10</td><td valign="top"><i>Break</i></td></tr>
<tr><td valign="top">15:10&nbsp;to&nbsp;16:25</td><td valign="top"><a href="labs/06-cowork/lab-04-cowork-plugins.md">Lab: Build Your First Cowork Plugin</a></td></tr>
</tbody>
</table>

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
