- **Copilot Studio agents**
  - `pac copilot init | clone | pull | push | pack | publish | status`. `init --environment` scaffolds, packs, imports and connects in one step. `pack` is local and writes a solution zip. `push` changes the live agent. · https://learn.microsoft.com/power-platform/developer/cli/reference/copilot
  - Pipelines: `pac pipeline list | deploy`. Stages run in order and the same solution artifact moves through them. No preview label on the page. · https://learn.microsoft.com/power-platform/alm/pipelines
  - VS Code extension edits the YAML agent definition and syncs with the cloud. Status: GA. · https://learn.microsoft.com/microsoft-copilot-studio/visual-studio-code-extension-overview
  - Separate CLI `msagent` (`agent create | deploy --publish`, `env select`). Status: preview. · https://learn.microsoft.com/microsoft-365/copilot-managed-runtime/developer/agents/cli/quickstart
  - Agent templates: not found.

- **Environment wiring**
  - `pac solution create-settings --solution-zip <zip> --settings-file <json>` creates the deployment settings for connection references and environment variables. The file is passed at import (Build Tools "Use deployment settings file"). · https://learn.microsoft.com/power-platform/alm/conn-ref-env-variables-build-tools
  - Connections: `pac connection create | update | delete | list`. The code-app CLI has `pa connection create --connector shared_teams`. · https://learn.microsoft.com/power-platform/developer/cli/reference/connection
  - Terraform provider for environments and resources. Status not stated on the page. · https://learn.microsoft.com/business-applications/playbook/enterprise-solutions/power-platform-terraform-provider/

- **Azure**
  - azd: `azure.yaml` with `hooks` (pre/post provision, deploy, down), then `azd up` and `azd down`. Status: GA. · https://learn.microsoft.com/azure/developer/azure-developer-cli/azd-schema
  - Bicep deployment stacks, configured under `infra.deploymentStacks` in `azure.yaml`. Preview with `what-if`. Status not stated. · https://learn.microsoft.com/azure/azure-resource-manager/bicep/deployment-stacks-what-if

- **Foundry agents**
  - Prompt agents: `PromptAgentDefinition` through the SDK, REST, or `azd` in `azure.yaml`. · https://learn.microsoft.com/azure/foundry/agents/quickstarts/prompt-agent
  - REST manifest import: `CreateAgentVersionFromManifestRequest` (`manifest_id`, `parameter_values`). · https://learn.microsoft.com/rest/api/microsoft-foundry/aiproject
  - Hosted agents: `azd ext install azure.ai.agents`, then `azd ai agent init | run | invoke`, `azd deploy`. Status not stated. · https://learn.microsoft.com/azure/foundry/agents/quickstarts/quickstart-hosted-agent
  - Foundry IaC: not found.

- **Agent Framework**
  - Hosted: `azd ai agent init --template <sample azure.yaml>`, `azd provision`, `azd deploy`. Source or container. · https://learn.microsoft.com/azure/foundry/how-to/develop/framework-hosted-agents
  - A2A: NuGet `Microsoft.Agents.AI.Hosting.A2A.AspNetCore --prerelease`. Agent card at `/.well-known/agent.json`. · https://learn.microsoft.com/agent-framework/hosting/self-hosting/a2a/dotnet
  - Container Apps with custom code is the reference architecture. · https://learn.microsoft.com/azure/architecture/ai-ml/idea/multiple-agent-workflow-automation

- **Microsoft 365 Agents Toolkit**
  - `env/.env.<target>` files, `${{VAR}}` placeholders, `atk provision | deploy | publish --env <target>`. Microsoft recommends Work IQ Dev Tools for new declarative agents. · https://learn.microsoft.com/plugins/declarative-agents-multi-environment
  - Agent 365 CLI: `a365 publish` builds `manifest.zip`, then upload in the Microsoft 365 admin center (Global Administrator). · https://learn.microsoft.com/microsoft-agent-365/developer/publish

- **SharePoint and M365 data**
  - PnP remote provisioning: `Connect-PnPOnline -Interactive`, `Invoke-PnPSiteTemplate -Path template.xml`, `Invoke-PnPTenantTemplate`. Open source, no SLA. · https://learn.microsoft.com/sharepoint/dev/solution-guidance/pnp-remote-provisioning
  - Graph seeding of mailboxes: not found.

- **Lab environments**
  - Azure Lab Services: lab templates and VM labs. Retires June 28, 2027, with migration scripts. · https://learn.microsoft.com/azure/lab-services/tutorial-setup-lab
  - Learn sandboxes are per module, with no provisioning manifest. Azure Sandbox is an architecture guide, not for production. · https://learn.microsoft.com/azure/architecture/guide/azure-sandbox/azure-sandbox
  - No Microsoft lab provisioning manifest found.

**Side effects:** none. Only read-only Learn queries were run and no files were changed.

Progress: 8/8 · report