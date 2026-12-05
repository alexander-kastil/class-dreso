# Source repo facts (D:\git-classes\copilot-at-work), from @fact-gatherer-4

1. azure.yaml + infra/
- name `m365-copilot` (azure.yaml:3). Services: food-catalog-api `./src/food-catalog-api` appservice (:8-11); hr-mcp-server `./src/hr-mcp-server` appservice (:13-16); purchasing-service `./src/purchasing-service` appservice (:18-21); food-shop `./src/food-shop` staticwebapp, dist `dist/food-shop/browser` (:23-27).
- No hooks, no parameters block in azure.yaml.
- Paths src/food-catalog-api and src/purchasing-service do not exist. The food-catalog-api csproj is in src/food-catalog-mcp/.
- infra/: main.bicep (subscription scope), storage, app-service-plan, app-service, app-insights, static-web-app .bicep; main.parameters.json maps environmentName=${AZURE_ENV_NAME}, location=${AZURE_LOCATION}.
- main.bicep params (:13-19): storageAccountName, foodCatalogApiName, hrMcpServerName, purchasingServiceName, staticWebAppName, appServicePlanName, appInsightsName='custom-copilots'.
- Resources: rg-${env} (:31); plan B1 Linux (:55-59); App Insights id hard-coded to rg-copilot-studio (:67); 3 dotnetcore 9.0 apps (:77-118); Static Web App Free (:130).
- src/deploy-apis.azcli is a separate manual path: rg-cowork-copilot-studio, westeurope, F1 sku, dotnet:10, SQL connection strings from $SQL_USER/$SQL_PWD (azcli:1-45).

2. catalog.yml and classes/*/class.yml
- catalog.yml: schema 1; modules (id, path, labs_path, title, labs, labs_de, images) at :3-89; topics (id, module, path, title, demos, labs, labs_de, images) at :90-874. Example `- id: work-iq/mcp-and-apis` at :834-843.
- No keys for resources, agents, deployments or requirements. Requirements appear only as free-text prerequisites in classes/dreso/class.yml:14-17.
- class.yml schedule slots carry `ref:` to labs (classes/dreso/class.yml:86).

3. setup/
- 16 manual guides 01-16 (setup/readme.md:9-24), German and English, step by step. 16 is foundry-project.md (manual portal steps, no commands).
- Scripts (setup/scripts/*.ps1, automated): asign-ai-admin (Graph role assignment); create-copilot-studio-users (users, licences, environments via pac); create-food-shop-identity (az group, identity mi-food-shop-deploy, Contributor, federated credential, :8-25); setup-m365-pilot (winget/npm prerequisites); setup-vscode-extensions; setup-azure-python-extensions; get-student-permissions.
- scripts/readme.md:11 lists truncate-history.ps1, which is not in the folder. create-food-shop-identity is not in that readme.
- class.yml exclude lists setup/11 and setup/12 (class.yml:19-20).

4. src/ projects and deploy files
- Projects: food-catalog-mcp (food-catalog-api.csproj), food-catalog-service (catalog-service.csproj), hr-mcp-server (hr-mcp-server.csproj, Dockerfile), parts-inventory-connector (csproj), work-iq-client (csproj), food-shop (Angular, package.json), cs-schema (.mcs.yml agents).
- Dockerfile: only src/hr-mcp-server/Dockerfile.
- Bicep/azcli/ps1 at src root: src/main.bicep, src/deploy-apis.azcli, src/deploy-apis.ps1.
- .github/workflows: food-catalog-api-ci-cd.yml, food-shop-ci-cd.yml, hr-mcp-server-ci-cd.yml, purchasing-service-ci-cd.yml. All are workflow_dispatch; push triggers are commented out (hr-mcp-server-ci-cd.yml:3-9). Deploy via azure/login OIDC secrets and webapps-deploy (hr-mcp-server-ci-cd.yml:44-55). food-shop uses RESOURCE_GROUP rg-copilot-studio (food-shop-ci-cd.yml:24).

5. Per-topic requirement and manifest files
- Lab line `**Requirements & Setup:**`: 53 lab files. Example labs/04-tools/05-rest-api/lab-01-call-a-secured-rest-api.md:3 links billing plan, hosted apps, permissions.
- requirements.md: labs/04-tools/07-mcp/04-mcp-in-copilot-studio/github-mcp/requirements.md (sections per participant, tenant, tools, setup script).
- Other yaml/json in labs: labs/04-tools/05-rest-api/hr-service/src/openapi.yaml and hr-service/package.json.
- demos/: no requirements.md, no yaml or json files found.

6. package.json and CLAUDE.md
- Root package.json: only `scripts.release` = commit-and-tag-version (:3); no deploy script.
- CLAUDE.md:26 "infra/, azure.yaml: deployment of the sample projects". :47 labs run with no CLI on the learner's machine and "build on the hosted class services; presenter demos may use them". The hosted services are not defined in the repo.

7. classes/pl-7008-b/demo-guide.md
- Presenter schedule of one demo per module (table :5-11, times, minutes, links into demos/06-copilot-harness, "Sets up" Lab 00-04). 38 demo minutes (:13). Before-class needs: GH-Grey Logistics help desk, GH-Health Advisor kept to day end, GH-Food Buddy with the hosted food catalog MCP (:15-20).
