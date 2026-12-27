// HRMS – hạ tầng Production trên Azure (Phase 2 – kiến trúc, Phase 3 – IaC, Phase 4 – triển khai).
// Phạm vi: resource group. Không chứa secret: Jwt-SigningKey / Seed-AdminMatKhau tạo tay trong Key Vault (infra/README.md).
targetScope = 'resourceGroup'

@description('Region chính (App Service, SQL, Key Vault, Log Analytics).')
param location string = 'southeastasia'

@description('Region của Static Web Apps (dịch vụ toàn cầu, chỉ hỗ trợ một số region).')
param swaLocation string = 'eastasia'

@description('Hậu tố để tên global-unique, VD 3–6 ký tự chữ thường/số.')
@minLength(3)
@maxLength(6)
param suffix string

@description('SKU App Service Plan Linux (B1 đợt đầu; S1 nếu cần slot/backup).')
@allowed(['B1', 'B2', 'S1', 'P0v3'])
param appServiceSku string = 'B1'

@description('SKU Azure SQL Database.')
@allowed(['Basic', 'S0', 'S1', 'S2'])
param sqlSku string = 'S0'

@description('Tên hiển thị nhóm/tài khoản Entra làm SQL Entra Admin.')
param sqlAdminLogin string

@description('Object ID của nhóm/tài khoản Entra làm SQL Entra Admin.')
param sqlAdminObjectId string

@description('Loại principal của SQL Entra Admin.')
@allowed(['Group', 'User', 'Application'])
param sqlAdminPrincipalType string = 'Group'

@description('Origin công khai của SPA (SWA hoặc custom domain), dùng cho AllowedHosts. Để trống ở lần chạy đầu.')
param spaHostName string = ''

@description('Bật seed tài khoản admin khi khởi động (lần đầu = true, sau khi đổi mật khẩu admin = false).')
param seedChayKhiKhoiDong bool = true

var tags = { app: 'hotelhr', env: 'prod' }
var appName = 'app-hotelhr-api-prod-sea-${suffix}'
var sqlServerName = 'sql-hotelhr-prod-sea-${suffix}'
var sqlDbName = 'sqldb-hotelhr-prod'
var kvName = 'kv-hotelhr-prod-${suffix}'
var kvSecretsUserRole = subscriptionResourceId('Microsoft.Authorization/roleDefinitions', '4633458b-17de-408a-b874-0445c86b69e6')

resource log 'Microsoft.OperationalInsights/workspaces@2023-09-01' = {
  name: 'log-hotelhr-prod-sea'
  location: location
  tags: tags
  properties: { sku: { name: 'PerGB2018' }, retentionInDays: 30 }
}

resource appi 'Microsoft.Insights/components@2020-02-02' = {
  name: 'appi-hotelhr-prod-sea'
  location: location
  tags: tags
  kind: 'web'
  properties: { Application_Type: 'web', WorkspaceResourceId: log.id }
}

resource plan 'Microsoft.Web/serverfarms@2023-12-01' = {
  name: 'asp-hotelhr-prod-sea'
  location: location
  tags: tags
  kind: 'linux'
  sku: { name: appServiceSku, capacity: 1 } // cố định 1 instance: job nền, KhoTepXuat, IMemoryCache (R1)
  properties: { reserved: true }
}

resource kv 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: kvName
  location: location
  tags: tags
  properties: {
    tenantId: tenant().tenantId
    sku: { family: 'A', name: 'standard' }
    enableRbacAuthorization: true
    enableSoftDelete: true
    softDeleteRetentionInDays: 90
    enablePurgeProtection: true
  }
}

resource sql 'Microsoft.Sql/servers@2023-08-01-preview' = {
  name: sqlServerName
  location: location
  tags: tags
  properties: {
    minimalTlsVersion: '1.2'
    publicNetworkAccess: 'Enabled'
    administrators: {
      administratorType: 'ActiveDirectory'
      azureADOnlyAuthentication: true
      login: sqlAdminLogin
      sid: sqlAdminObjectId
      tenantId: tenant().tenantId
      principalType: sqlAdminPrincipalType
    }
  }
}

// "Allow Azure services and resources to access this server" – không mở 0.0.0.0/0 cho Internet.
resource sqlAllowAzure 'Microsoft.Sql/servers/firewallRules@2023-08-01-preview' = {
  parent: sql
  name: 'AllowAllWindowsAzureIps'
  properties: { startIpAddress: '0.0.0.0', endIpAddress: '0.0.0.0' }
}

resource sqlDb 'Microsoft.Sql/servers/databases@2023-08-01-preview' = {
  parent: sql
  name: sqlDbName
  location: location
  tags: tags
  sku: { name: sqlSku }
  properties: { collation: 'SQL_Latin1_General_CP1_CI_AS', requestedBackupStorageRedundancy: 'Local' }
}

resource app 'Microsoft.Web/sites@2023-12-01' = {
  name: appName
  location: location
  tags: tags
  kind: 'app,linux'
  identity: { type: 'SystemAssigned' }
  properties: {
    serverFarmId: plan.id
    httpsOnly: true
    clientAffinityEnabled: false
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|10.0'
      appCommandLine: 'dotnet HotelHR.Api.dll'
      alwaysOn: true // 5 job nền hằng ngày phải chạy đúng giờ
      http20Enabled: true
      minTlsVersion: '1.2'
      ftpsState: 'Disabled'
      healthCheckPath: '/health/live'
      appSettings: [
        { name: 'ASPNETCORE_ENVIRONMENT', value: 'Production' }
        { name: 'APPLICATIONINSIGHTS_CONNECTION_STRING', value: appi.properties.ConnectionString }
        { name: 'Jwt__SigningKey', value: '@Microsoft.KeyVault(VaultName=${kvName};SecretName=Jwt-SigningKey)' }
        { name: 'Jwt__Issuer', value: 'HotelHR' }
        { name: 'Jwt__Audience', value: 'HotelHR.Web' }
        { name: 'Seed__ChayKhiKhoiDong', value: string(seedChayKhiKhoiDong) }
        { name: 'Seed__AdminTenDangNhap', value: 'admin' }
        { name: 'Seed__AdminMatKhau', value: '@Microsoft.KeyVault(VaultName=${kvName};SecretName=Seed-AdminMatKhau)' }
        { name: 'LuuTruTep__ThuMucGoc', value: '/home/site/App_Data/tep' }
        { name: 'InVanBan__BoChuyenPdf', value: '' }
        {
          name: 'AllowedHosts'
          value: empty(spaHostName) ? '${appName}.azurewebsites.net' : '${spaHostName};${appName}.azurewebsites.net'
        }
      ]
      connectionStrings: [
        {
          name: 'HotelHR'
          type: 'SQLAzure'
          connectionString: 'Server=tcp:${sql.properties.fullyQualifiedDomainName},1433;Database=${sqlDbName};Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=Active Directory Default;'
        }
      ]
    }
  }
}

resource scmBasicAuth 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2023-12-01' = {
  parent: app
  name: 'scm'
  properties: { allow: false } // deploy bằng OIDC, tắt basic auth
}

resource ftpBasicAuth 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2023-12-01' = {
  parent: app
  name: 'ftp'
  properties: { allow: false }
}

resource kvRoleApp 'Microsoft.Authorization/roleAssignments@2022-04-01' = {
  scope: kv
  name: guid(kv.id, app.id, kvSecretsUserRole)
  properties: {
    roleDefinitionId: kvSecretsUserRole
    principalId: app.identity.principalId
    principalType: 'ServicePrincipal'
  }
}

resource swa 'Microsoft.Web/staticSites@2023-12-01' = {
  name: 'swa-hotelhr-prod-sea'
  location: swaLocation
  tags: tags
  sku: { name: 'Standard', tier: 'Standard' } // bắt buộc cho Linked Backend
  properties: {}
}

resource swaBackend 'Microsoft.Web/staticSites/linkedBackends@2023-12-01' = {
  parent: swa
  name: 'api'
  properties: { backendResourceId: app.id, region: location }
}

output webAppName string = app.name
output webAppHostName string = app.properties.defaultHostName
output webAppPrincipalId string = app.identity.principalId
output sqlServerName string = sql.name
output sqlServerFqdn string = sql.properties.fullyQualifiedDomainName
output sqlDatabaseName string = sqlDb.name
output keyVaultName string = kv.name
output swaName string = swa.name
output swaHostName string = swa.properties.defaultHostname
