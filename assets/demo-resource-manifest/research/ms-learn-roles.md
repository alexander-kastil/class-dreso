- **Azure RBAC in Bicep**
  - `Microsoft.Authorization/roleAssignments` with `principalId`, `roleDefinitionId` and `scope`. The principal can be a user, group, service principal or managed identity. Status: GA. https://learn.microsoft.com/azure/templates/microsoft.authorization/2015-07-01/roleassignments
  - Azure Verified Module `br/public:avm/res/authorization/role-assignment/rg-scope` (also `sub-scope`) takes `roleDefinitionIdOrName`. https://raw.githubusercontent.com/Azure/bicep-registry-modules/refs/heads/main/avm/res/authorization/role-assignment/rg-scope/README.md

- **Azure RBAC with azd**
  - The azure.yaml reference excerpts show no role setting. Roles go in the Bicep that `azd provision` deploys. Provisioning needs Contributor plus Role Based Access Control Administrator. https://learn.microsoft.com/azure/foundry/agents/how-to/install-cli-foundry-extensions

- **Azure RBAC in Terraform**
  - AVM module `Azure/avm-res-authorization-roleassignment` takes user, group, app registration and managed identity principals. The deployer needs User Access Administrator on the target. https://raw.githubusercontent.com/Azure/terraform-azurerm-avm-res-authorization-roleassignment/refs/heads/main/README.md

- **Entra groups and app roles in Bicep (Microsoft Graph)**
  - Types: `Microsoft.Graph/groups`, `applications`, `servicePrincipals`, `appRoleAssignedTo`. No group-membership type appears in the v1.0 list. `appRoleAssignedTo` needs AppRoleAssignment.ReadWrite.All and Application.Read.All. Personal Microsoft accounts are not supported. Status: v1.0 Bicep types. https://learn.microsoft.com/graph/templates/bicep/reference/overview?view=graph-bicep-1.0

- **Entra role-assignable groups**
  - Set at creation with "Microsoft Entra roles can be assigned to the group". This cannot be changed later. Needs Privileged Role Administrator. https://learn.microsoft.com/entra/identity/role-based-access-control/groups-create-eligible

- **Entra app roles, CLI**
  - Group to app role: `New-EntraGroupAppRoleAssignment` (Microsoft.Entra.Groups v1.3). Group assignment needs Entra ID P1 or P2, and nested groups are not supported. https://learn.microsoft.com/powershell/module/microsoft.entra.groups/new-entragroupapproleassignment?view=entra-powershell
  - Remove: `DELETE /servicePrincipals/{id}/appRoleAssignedTo/{assignmentId}` (Graph). https://learn.microsoft.com/graph/api/serviceprincipal-delete-approleassignedto?view=graph-rest-1.0

- **Entra directory roles, CLI**
  - `New-MgRoleManagementDirectoryRoleAssignment` in Microsoft Graph PowerShell. Azure CLI is not supported for Entra role assignments. https://learn.microsoft.com/entra/identity/role-based-access-control/manage-roles-portal
  - Entra Terraform: not found.

- **Power Platform, pac CLI**
  - `pac admin assign-user --environment <id> --user <upn or guid> --role "Basic User"`, with optional `--business-unit` and `--application-user`. Also `pac admin list-roles` and `pac admin create-service-principal`. Status: no preview label on the page. https://learn.microsoft.com/power-platform/developer/cli/reference/admin#pac-admin-assign-user
  - `pac user-management apply-admin-role` (system administrator role). Status: preview. https://learn.microsoft.com/power-platform/developer/cli/reference/user-management

- **Power Platform, environment access**
  - Environments can be bound to Entra security groups. Only Entra security or Microsoft 365 groups are supported. Default and developer environments cannot take a group. Users also need a security role, or they get data access denied. https://learn.microsoft.com/power-platform/admin/control-user-access
  - Power Platform Terraform provider: role-assignment resources not found.

- **Foundry project roles**
  - Built-in roles: Foundry User (developer), Foundry Project Manager, Foundry Owner, Foundry Account Owner, and Foundry Agent Consumer (agents only). These were renamed from Azure AI User and similar names. Role IDs are unchanged. https://learn.microsoft.com/azure/foundry/concepts/rbac-foundry
  - Assign with Azure CLI at project or agent scope. The Azure portal supports Foundry Agent Consumer only at account scope. The Foundry portal assigns project users under Manage > Project details > Users. The Python SDK does not manage role assignments. https://learn.microsoft.com/azure/foundry/how-to/create-projects#grant-access-to-team-members

- **SharePoint site permissions**
  - PnP.PowerShell with app-only certificate auth, `Connect-PnPOnline`, and group or role cmdlets (`Add-PnPGroupMember`). These come from a community Q&A answer, not an official page. Not verified in Learn. https://learn.microsoft.com/answers/a/12451595
  - Permissions inside `.pnp` templates: not confirmed. https://learn.microsoft.com/sharepoint/dev/solution-guidance/applying-pnp-templates

**Side effects:** none. Only read-only Learn queries were run.

Progress: 9/9 · report