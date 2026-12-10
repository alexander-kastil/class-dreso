param location string = 'westeurope'
param appServicePlanName string = 'plan-copilot-at-work'
param storageAccountName string = 'm365copilotdev'
param staticWebAppName string = 'lab-food-shop'
param webAppNames array = [
  'food-catalog-mcp'
  'lab-food-catalog-api'
  'lab-food-catalog-service'
  'lab-human-resource-mcp'
]

resource storageAccount 'Microsoft.Storage/storageAccounts@2023-01-01' = {
  name: storageAccountName
  location: location
  sku: {
    name: 'Standard_LRS'
  }
  kind: 'StorageV2'
  properties: {
    allowBlobPublicAccess: true
    minimumTlsVersion: 'TLS1_2'
    supportsHttpsTrafficOnly: true
  }
}

resource blobService 'Microsoft.Storage/storageAccounts/blobServices@2023-01-01' = {
  parent: storageAccount
  name: 'default'
}

resource foodContainer 'Microsoft.Storage/storageAccounts/blobServices/containers@2023-01-01' = {
  parent: blobService
  name: 'food'
  properties: {
    publicAccess: 'Blob'
  }
}

resource appServicePlan 'Microsoft.Web/serverfarms@2023-01-01' = {
  name: appServicePlanName
  location: location
  sku: {
    name: 'B1'
    tier: 'Basic'
  }
  kind: 'linux'
  properties: {
    reserved: true
  }
}

resource webApps 'Microsoft.Web/sites@2023-01-01' = [
  for name in webAppNames: {
    name: name
    location: location
    kind: 'app,linux'
    properties: {
      serverFarmId: appServicePlan.id
      httpsOnly: true
      siteConfig: {
        linuxFxVersion: 'DOTNET|11.0'
        alwaysOn: true
        ftpsState: 'Disabled'
        minTlsVersion: '1.2'
      }
    }
  }
]

resource staticWebApp 'Microsoft.Web/staticSites@2023-01-01' = {
  name: staticWebAppName
  location: location
  sku: {
    name: 'Free'
    tier: 'Free'
  }
  properties: {}
}
